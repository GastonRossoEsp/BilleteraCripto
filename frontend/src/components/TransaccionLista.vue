<template>
  <div class="historial-wrapper">
    <button class="btn-historial" @click="historialVisible  = true">Ver historial de transacciones</button>
    <Modal v-if="historialVisible" class="historial-modal" title="Historial de transacciones" type="info" @close="historialVisible = false">
  <section class="lista-container">

    <div class="filtro">
      <label>Cliente</label>
      <select v-model.number="clienteId">
        <option :value="0">Seleccionar cliente</option>
        <option v-for="cliente in clientes" :key="cliente.id" :value="cliente.id">{{ cliente.nombre }}</option>
      </select>

      <button @click="actualizar">Actualizar</button>
    </div>

    <p v-if="error" class="error">{{ error }}</p>
    <p v-if="transaccionesStore.loading">Cargando transacciones...</p>
    <p v-else-if="!clienteId">Selecciona un cliente para consultar sus movimientos.</p>
    <p v-else-if="transaccionesFiltradas.length === 0">El cliente no tiene transacciones registradas.</p>

    <table v-else>
      <thead>
        <tr>
          <th>ID</th>
          <th>Operacion</th>
          <th>Cripto</th>
          <th>Cantidad</th>
          <th>Dinero</th>
          <th>Fecha</th>
          <th>Acciones</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="transaccion in transaccionesFiltradas" :key="transaccion.id">
          <td>{{ transaccion.id }}</td>
          <td>{{ transaccion.metodo === "purchase" || transaccion.metodo === "compra" ?"compra" :"venta"}}</td>
          <td>{{ transaccion.codigoCripto.toUpperCase() }}</td>
          <td>{{ formatearCantidad(transaccion.cantCripto) }}</td>
          <td>{{ formatearDinero(transaccion.dinero) }}</td>
          <td>{{ formatearFecha(transaccion.datetime) }}</td>

          <td class="acciones">
            <button @click="verTransaccion(transaccion.id)">Ver</button>
            <button @click="editarTransaccion(transaccion.id)">Editar</button>
            <button @click="eliminarTransaccion(transaccion.id)">Eliminar</button>
          </td>
        </tr>
      </tbody>
    </table>

    <div v-if="transaccionVista" class="detalle">
      <h3>Detalle de transaccion</h3>

      <p><strong>ID:</strong> {{ transaccionVista.id }}</p>
      <p><strong>Cliente:</strong> {{ transaccionVista.clienteNombre }}</p>
      <p><strong>Criptomoneda:</strong>{{ transaccionVista.codigoCripto.toUpperCase() }}</p>
      <p><strong>Operacion:</strong> {{ transaccionVista.metodo === "purchase" || transaccionVista.metodo === "compra" ?"compra" :"venta"}}</p>
      <p><strong>Cantidad:</strong> {{ formatearCantidad(transaccionVista.cantCripto) }}</p>
      <p><strong>Dinero:</strong> {{ formatearDinero(transaccionVista.dinero) }}</p>
      <p><strong>Fecha:</strong> {{ formatearFecha(transaccionVista.datetime) }}</p>

      <button @click="transaccionVista = null">Cerrar</button>
    </div>
  </section>
  </Modal>
   <Modal v-if="confirmarEliminarVisible" title="Confirmar eliminación" type="warning" @close="confirmarEliminarVisible = false">
    ¿Estás seguro de que deseas eliminar esta transacción?
    <template #actions>
        <button class="btn-secundario" @click="confirmarEliminarVisible = false">Cancelar</button>
        <button class="btn-peligro" @click="confirmarEliminacion">Eliminar</button>
    </template>
   </Modal>
   <Modal v-if="resultadoVisible" :title="modalTitulo" :type="modalTipo" @close="resultadoVisible = false">{{ modalMensaje }}</Modal>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useTransaccionesStore } from '@/stores/transacciones.store'
import { useClientesStore } from '@/stores/clientes.store'
import Modal from '@/components/Modal.vue'

const emit = defineEmits(["editar"])
const transaccionesStore = useTransaccionesStore()
const clientesStore = useClientesStore()

const clienteId = ref(0)
const transaccionVista = ref(null)
const error = ref("")

const historialVisible = ref(false)
const confirmarEliminarVisible = ref(false)
const resultadoVisible = ref(false)

const idEliminar = ref(null)
const modalTipo = ref("success")
const modalTitulo = ref("")
const modalMensaje = ref("")
const clientes = computed(() => clientesStore.clientes)

const transaccionesFiltradas = computed(() => {
  if (!clienteId.value) {
    return []
  }
  return transaccionesStore.transacciones.filter(transaccion => Number(transaccion.clienteId) === Number(clienteId.value))
})

const cargarTransacciones = async () => {
  error.value = ""
  try {
    await transaccionesStore.obtenerTodas()
    console.log("Transacciones cargadas:", transaccionesStore.transacciones)
  }catch (err) {
    console.error("Error cargando transacciones:", err)
    error.value = err.response?.data?.mensaje || err.message || "Ocurrió un error al cargar las transacciones."
  }
}

const actualizar = async () => {
  await transaccionesStore.obtenerTodas()
}

const verTransaccion = async (id) => {
  try {
    error.value = ""
    transaccionVista.value = await transaccionesStore.obtenerPorId(id)
  } catch (err) {
    console.error(err)
    error.value = "No se pudo obtener la transaccion"
  }
}

const editarTransaccion = async (id) => {
  try {
    error.value = ""
    const transaccion = await transaccionesStore.obtenerPorId(id)
    if (transaccion) {
      historialVisible.value = false
      transaccionVista.value = null
      emit("editar", transaccion)
    }
  } catch (err) {
    console.error(err)
    error.value = "No se pudo obtener la transaccion"
  }
}

const eliminarTransaccion = (id) => {
  idEliminar.value = id
  confirmarEliminarVisible.value = true
}

const confirmarEliminacion = async () => {
  const id = idEliminar.value
  confirmarEliminarVisible.value = false

  try {
    error.value = ""
    await transaccionesStore.eliminar(id)
    if (transaccionVista.value?.id === id) transaccionVista.value = null

    modalTipo.value = "success"
    modalTitulo.value = "Transaccion eliminada"
    modalMensaje.value = "La transacción se eliminó correctamente"
    resultadoVisible.value = true
  } catch (err) {
    console.error(err)

    modalTipo.value = "error"
    modalTitulo.value = "Error al eliminar"
    modalMensaje.value = "No se pudo eliminar la transacción."
    resultadoVisible.value = true
  }
}

const formatearCantidad = (cantidad) => {
  return Number(cantidad).toLocaleString("es-AR", {maximumFractionDigits: 8})
}

const formatearDinero = (dinero) => {
  return Number(dinero).toLocaleString("es-AR", {style: "currency", currency: "ARS"})
}

const formatearFecha = (fecha) => {
  if (!fecha) {return "Sin fecha"}

  const fechaConvertida = new Date(fecha)
  if (Number.isNaN(fechaConvertida.getTime())) {return "Fecha inválida"}

  return fechaConvertida.toLocaleString("es-AR", {day: "2-digit", month: "2-digit", year: "numeric", hour: "2-digit", minute: "2-digit"})
}

onMounted(async() =>{
  try {
  await clientesStore.obtenerTodos()
  await cargarTransacciones()
  if (clientes.value.length > 0) {clienteId.value = clientes.value[0].id}
  } catch (err) {
    console.error(err)
  }
})
</script>

<style scoped>
.lista-container {
  background: white;
  padding: 20px;
  border: 1px solid #e0e8ef;
  border-radius: 12px;
  margin-top: 5px;
  width: 100%;
  box-sizing: border-box;
}

.encabezado {
  margin-bottom: 15px;
}

.filtro {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  flex-wrap: wrap;
  margin-bottom: 18px;
  background: #f7fafc;
  border: 1px solid #e0e8ef;
  border-radius: 10px;
  padding: 18px;
}

.filtro label {
  margin: 0;
  color: #334155;
  font-weight: 600;
}

.filtro select {
  margin: 0;
  max-width: 300px;
}

.filtro button {
  margin: 0;
  background: #315b83;
  border-radius: 8px;
}

.lista-container table {
  width: 100%;
  max-width: 100%;
  margin: 15px auto 0;
  table-layout: auto;
  border-collapse: separate;
  font-size: 13px;
  border-spacing: 0;
  overflow: hidden;
}

.lista-container th, .lista-container td {
  padding: 12px 9px;
  text-align: center;
  vertical-align: middle;
  white-space: nowrap;
}

.lista-container th {
  background: #24364b;
  color: white;
  border: none;
}

.lista-container td {
  border-bottom: 1px solid #e5eaf0;
}

.lista-container tbody tr:hover {
  background: #f0faf7;
}

.lista-container .acciones {
  min-width: 0;
  white-space: nowrap;
}

.lista-container .acciones button {
  padding: 7px 10px;
  margin: 2px;
  font-size: 12px;
  border-radius: 6px;
}

.lista-container .acciones button:last-child {
  background-color: #b94444;
}

.lista-container .acciones button:last-child:hover {
  background-color: #873936;
}

.detalle {
  background: #f7fafc;
  border: 1px solid #dce5ed;
  border-left: 4px solid #16a085;
  border-radius: 10px;
  padding: 20px;
  margin-top: 22px;
}

.detalle h3 {
  margin-top: 0;
  color: #24364b;
  font-size: 19px;
}

.detalle p {
  margin-bottom: 9px;
  color: #475569;
}

.error {
  color: #b42318;
  background: #fee2e2;
  border-radius: 7px;
  padding: 10px;
}

.historial-wrapper {
  text-align: center;
  background: white;
  padding: 20px;
  border: 1px solid #dce5ed;
  border-radius: 14px;
  box-shadow: 0 4px 14px rgba(36, 54, 75, 0.06);
}

.btn-historial {
  margin: 5px auto;
  padding: 13px 25px;
  border-radius: 9px;
  background: #16a085;
  color: white;
  font-weight: 600;
  border: none;
  cursor: pointer;
  transition: 0.2s;
}

.btn-historial:hover {
  background: #12806b;
  transform: translateY(-2px);
}

.btn-secundario {
  background: #64748b;
  color: white;
  padding: 10px 18px;
  border: none;
  border-radius: 8px;
  cursor: pointer;
}

.btn-peligro {
  background: #b94444;
  color: white;
  padding: 10px 18px;
  border: none;
  border-radius: 8px;
  cursor: pointer;
}

.btn-peligro:hover {
  background: #873936;
}

@media (max-width: 700px){
  .lista-container {
    overflow-x: auto;
  }
  
  .lista-container table {
    font-size: 11px;
  }

  .lista-container th, .lista-container td {
    padding: 7px 5px;
  }

  .lista-container .acciones button {
    padding: 5px 6px;
    font-size: 11px;
  }
}
</style>