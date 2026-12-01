<template>
  <section class="table-panel">
    <h2>Clientes registrados</h2>
    <p v-if="store.loading">Cargando clientes...</p>
    <p v-else-if="store.clientes.length === 0">Todavía no hay clientes registrados.</p>
    <p v-if="error" role="alert">{{ error }}</p>

    <table v-if="store.clientes.length > 0">
      <thead>
        <tr>
          <th>ID</th>
          <th>Nombre</th>
          <th>Email</th>
          <th>Saldo disponible</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="cliente in store.clientes" :key="cliente.id">
          <td>{{ cliente.id }}</td>
          <td>{{ cliente.nombre }}</td>
          <td>{{ cliente.email }}</td>
          <td>{{ formatearSaldo(cliente.saldo) }}</td>
          <td class="acciones">
            <button @click="emitirEdicion(cliente)">Editar</button>
            <button @click="eliminar(cliente)" :disabled="eliminandoId === cliente.id">{{ eliminandoId === cliente.id ? "Eliminando..." : "Eliminar" }}</button>
            <button @click="cargarSaldo(cliente)">Cargar saldo</button>
          </td>
        </tr>
      </tbody>
    </table>
    <!-- modal para confirmar eliminacion de cliente -->
    <Modal v-if="modalVisible && modalTipo === 'confirmar-eliminar'" title="¿Eliminar cliente?" type="warning" @close="cerrarModal">
      ¿Estás seguro que deseas eliminar a <strong>{{ clienteSeleccionado?.nombre }}</strong>?
      Esta accion no se puede deshacer.
      <template #actions>
        <button class="btn-secundario" @click="cerrarModal">Cancelar</button>
        <button class="btn-peligro" @click="confirmarEliminacion" :disabled="eliminandoId !== null">{{ eliminandoId !== null ? "Eliminando..." : "Sí, eliminar" }}</button>
      </template>
    </Modal>
    <!-- modal para cargar saldo al cliente -->
    <Modal v-if="modalVisible && modalTipo === 'cargar-saldo'" title="Cargar saldo" type="info" @close="cerrarModal">
      <p>Cliente: <strong>{{ clienteSeleccionado?.nombre }}</strong></p>
      <p>Ingresá el importe en pesos argentinos</p>
      <input v-model="monto" class="input-monto" type="number" min="0.01" step="0.01" placeholder="Ejemplo: 50000" @keyup.enter="confirmarCargaSaldo"/>
      <p v-if="errorModal" class="error-modal">{{ errorModal }}</p>
      <template #actions>
        <button class="btn-secundario" @click="cerrarModal">Cancelar</button>
        <button class="btn-principal" @click="confirmarCargaSaldo" :disabled="cargandoSaldo">{{ cargandoSaldo ? "Cargando..." : "Confirmar carga" }}</button>
      </template>
    </Modal>
    <!-- modal para mostrar resultado de la accion -->
    <Modal v-if="modalVisible && (modalTipo === 'resultado' || modalTipo ==='error')" :title="tituloModal" type="modalTipo === 'resultado' ? 'success' : 'error'" @close="cerrarModal">
      {{ mensajeModal }}
    </Modal>
  </section>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { useClientesStore } from '@/stores/clientes.store'
import Modal from '@/components/Modal.vue'

const emit = defineEmits(["editar"])
const store = useClientesStore()
const error = ref("")
const eliminandoId = ref(null)
const modalVisible = ref(false)
const modalTipo = ref("")
const clienteSeleccionado = ref(null)
const monto = ref("")
const errorModal = ref("")
const mensajeModal = ref("")
const tituloModal = ref("")
const cargandoSaldo = ref(false)

const formatearSaldo = (saldo) => {
  return Number(saldo ?? 0).toLocaleString("es-AR", { style: "currency", currency: "ARS" })
}

const emitirEdicion = (cliente) => {
  error.value = ""
  emit("editar", cliente)
}

const eliminar = async (cliente) => {
  clienteSeleccionado.value = cliente
  modalTipo.value = "confirmar-eliminar"
  modalVisible.value = true
}

const confirmarEliminacion = async () => {
  const cliente = clienteSeleccionado.value
  if (!cliente) return
  eliminandoId.value = cliente.id
  try {
    await store.eliminar(cliente.id)
    mostrarResultado("¡Cliente eliminado!", "El cliente se eliminó correctamente.")
  } catch (err) {
    console.error("Error eliminando cliente:", err)
    const data = err.response?.data
    const mensaje = typeof data === "string" ? data : data?.mensaje || data?.message || data?.title || (!err.response ? "Error de red" : "Ocurrió un error al eliminar el cliente.")
    mostrarResultado("Error al eliminar cliente", mensaje, "error")
  } finally {
    eliminandoId.value = null
  }
}

const cargarSaldo = async (cliente) => {
  clienteSeleccionado.value = cliente
  modalTipo.value = "cargar-saldo"
  monto.value = ""
  errorModal.value = ""
  modalVisible.value = true
}

const confirmarCargaSaldo = async () => {
  errorModal.value = ""
  const importe = Number(String(monto.value).trim().replace(",", "."))

  if (!Number.isFinite(importe) || importe <= 0) {
    errorModal.value = "Ingrese un monto válido mayor a cero."
    return
  }

  const cliente = clienteSeleccionado.value
  if (!cliente) return

  cargandoSaldo.value = true
  try {
    await store.cargarSaldo(cliente.id, importe)
    mostrarResultado("¡Saldo cargado!", `Se cargaron ${formatearSaldo(importe)} correctamente al cliente ${cliente.nombre}.`)
    monto.value = ""
  } catch (err) {
    console.error("Error cargando saldo:", err)
    const data = err.response?.data
    errorModal.value = typeof data === "string" ? data : data?.mensaje || data?.message || data?.title || (!err.response ? "Error de red" : "Ocurrió un error al cargar el saldo.")
  } finally {
    cargandoSaldo.value = false
  }
}

const mostrarResultado = (titulo, mensaje, tipo = "resultado") => {
  tituloModal.value = titulo
  mensajeModal.value = mensaje
  modalTipo.value = tipo
  modalVisible.value = true
}

const cerrarModal = () => {
  if (eliminandoId.value !== null || cargandoSaldo.value) return
  modalVisible.value = false
  modalTipo.value = ""
  clienteSeleccionado.value = null
  monto.value = ""
  errorModal.value = ""
}

onMounted(async () => {
  try {
    await store.obtenerTodos()
  } catch (err) {
    error.value = "Ocurrió un error al obtener los clientes."
  }
})
</script>

<style scoped>
.table-panel {
  background: white;
  padding: 28px;
  border: 1px solid #dce6ed;
  border-left: 5px solid #315b83;
  border-radius: 12px;
  overflow-x: auto;
  box-shadow: 0 4px 14px rgba(36, 54, 75, 0.06);
}

.table-panel h2{
  font-size: 22px;
  font-weight: 700;
  margin-bottom: 20px;
  color: #24364b;
}

.table-panel table {
  margin-bottom: 0;
}

.table-panel th {
  background: #eaf2f8;
  color: #24364b;
}

.table-panel td {
  vertical-align: middle;
}

.table-panel tbody tr:hover {
  background: #f1f8f7;
}

.acciones {
  min-width: 270px;
  white-space: nowrap;
}

.acciones button {
  margin: 3px 3px 3px 0;
  border-radius: 6px;
  font-size: 13px;
}

.acciones button:nth-child(2) {
  background-color: #a94442;
}

.acciones button:nth-child(2):hover {
  background-color: #873936;
}

.table-panel [role="alert"] {
  color: #b42318;
}

.btn-principal, .btn-secundario, .btn-peligro {
  padding: 10px 16px;
  border: none;
  border-radius: 8px;
  color: white;
  cursor: pointer;
  font-weight: 600;
}

.btn-principal {
  background-color: #16a085;
}

.btn-secundario {
  background-color: #64748b;
}

.btn-peligro {
  background-color: #dc3545;
}

.input-monto {
  width: 100%;
  box-sizing: border-box;
  padding: 12px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  margin-top: 10px;
}

.input-monto:focus {
  outline: none;
  border-color: #16a085;
}

.error-modal {
  color: #b42318;
  margin-top: 10px;
}
</style>