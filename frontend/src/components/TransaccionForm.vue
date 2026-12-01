<template>
  <section class="form-container">
    <h2>
      {{ editando ? 'Editar Transacción' : 'Nueva Transacción' }}
    </h2>
    <p v-if="editando" class="info">
      La edición es directa: el backend no recalcula el dinero de la operación.
    </p>

    <form @submit.prevent="guardar">
      <div class="campo">
        <label>Cliente</label>
        <select v-model.number="transaccion.clienteId" :disabled="editando || cargandoClientes" required>
          <option :value="0" disabled>{{ cargandoClientes ? "Cargando clientes..." : "Seleccionar cliente" }}</option>
          <option v-for="cliente in clientes" :key="cliente.id" :value="cliente.id">{{ cliente.nombre }}</option>
        </select>
      </div>

      <div class="campo">
        <label>Criptomoneda</label>

        <select v-model="transaccion.codigoCripto" required>
          <option value="btc">Bitcoin (BTC)</option>
          <option value="eth">Ethereum (ETH)</option>
          <option value="usdt">USD Tether (USDT)</option>
        </select>
      </div>

      <div class="campo">
        <label>Operación</label>
        <select v-model="transaccion.metodo" required>
          <option value="purchase">Compra</option>
          <option value="sale">Venta</option>
        </select>
      </div>

      <div class="campo">
        <label>Cantidad</label>
        <input v-model.number="transaccion.cantCripto" type="number" step="0.00000001" min="0.00000001" required />
      </div>

      <div class="campo">
        <label>Fecha y hora</label>
        <input v-model="transaccion.datetime" type="datetime-local" required />
      </div>

      <p v-if="error" class="error">{{ error }}</p>

      <div class="botones">
        <button type="submit">{{ editando ? "Guardar cambios" : "Registrar transaccion"}}</button>
        <button v-if="editando" type="button" @click="cancelar">Cancelar</button>
      </div>

    </form>
    <Modal v-if="modalVisible" :title="modalTitulo" :type="modalTipo" @close="modalVisible = false">
      {{ modalMensaje }}
    </Modal>
  </section>
</template>

<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { useClientesStore } from '@/stores/clientes.store'
import { useTransaccionesStore } from '@/stores/transacciones.store'
import Modal from '@/components/Modal.vue'

const props = defineProps({
  transaccionEditar: {
    type: Object,
    default: null
  }
})

const emit = defineEmits(["guardada", "cancelar"])
const clientesStore = useClientesStore()
const transaccionesStore = useTransaccionesStore()
const clientes = computed(() => clientesStore.clientes)
const error = ref("")

const modalVisible = ref(false)
const modalTipo = ref("success")
const modalTitulo = ref("")
const modalMensaje = ref("")

const cargandoClientes = ref(false)

const obtenerFechaActual = () => {
  const ahora = new Date()
  const anio = ahora.getFullYear()
  const mes = String(ahora.getMonth() + 1).padStart(2, '0')
  const dia = String(ahora.getDate()).padStart(2, '0')
  const hora = String(ahora.getHours()).padStart(2, '0')
  const minutos = String(ahora.getMinutes()).padStart(2, '0')
  return `${anio}-${mes}-${dia}T${hora}:${minutos}`
}

const estadoInicial = () => ({
  clienteId: 0,
  codigoCripto: 'btc',
  metodo: 'purchase',
  cantCripto: 0,
  datetime: obtenerFechaActual()
})

const transaccion = ref(estadoInicial())
const editando = computed(() => {
  return props.transaccionEditar !== null})

const cargarTransaccion = (datos) => {
  transaccion.value = {
    clienteId: datos.clienteId,
    codigoCripto: datos.codigoCripto,
    metodo: datos.metodo === "compra" ? "purchase" : datos.metodo === "venta" ? "sale" : datos.metodo,
    cantCripto: datos.cantCripto,
    datetime: datos.datetime ? datos.datetime.substring(0, 16) : obtenerFechaActual()
  }
}

const limpiarFormulario = () => {
  transaccion.value = estadoInicial()
  error.value = ""
}

watch(() => props.transaccionEditar,(nuevaTransaccion) => {
  if(nuevaTransaccion) { cargarTransaccion(nuevaTransaccion) }
  else { limpiarFormulario() }
},
{ immediate: true })

const obtenerMensajeError = (err) => {
  const data = err.response?.data
  if (typeof data === "string") {
    return data
  }
  if (data && typeof data === "object") {
    return (data.mensaje || data.message || data.title || "Ocurrió un error al guardar la transacción.")
  }
  return err.message || "Ocurrió un error al guardar la transacción."
}

const guardar = async () => {
  error.value = ""

  if (!transaccion.value.clienteId) {
    error.value = "Debe seleccionar un cliente."
    return
  }

  if (!transaccion.value.codigoCripto) {
    error.value = "Debe seleccionar una criptomoneda."
    return
  }

  if (!transaccion.value.metodo) {
    error.value = "Debe seleccionar un metodo de operacion."
    return
  }
   if (transaccion.value.cantCripto <= 0) {
    error.value = "Debe ingresar una cantidad de criptomoneda mayor a cero."
    return
  }

  try {
    if (editando.value) {
      await transaccionesStore.actualizar(props.transaccionEditar.id,{
        codigoCripto: transaccion.value.codigoCripto,
        metodo: transaccion.value.metodo,
        cantCripto: transaccion.value.cantCripto,
        datetime: transaccion.value.datetime
      })
    } else {
      await transaccionesStore.crear({
        clienteId: transaccion.value.clienteId,
        codigoCripto: transaccion.value.codigoCripto,
        metodo: transaccion.value.metodo,
        cantCripto: transaccion.value.cantCripto,
        datetime: transaccion.value.datetime
      })
    }

    modalTipo.value = "success"
    modalTitulo.value = editando.value ? "Transacción actualizada" : "Transacción registrada"
    modalMensaje.value = editando.value ? "Los cambios se guardaron correctamente." : "La transacción se registró correctamente."
    modalVisible.value = true
    limpiarFormulario()
    emit("guardada")
  } catch (err) {
    console.error("Error al guardar la transaccion:" ,err)
    error.value = obtenerMensajeError(err)
    modalTipo.value = "error"
    modalTitulo.value = "Error al guardar la transacción"
    modalMensaje.value = error.value
    modalVisible.value = true
  }
}

const cancelar = () => {
  limpiarFormulario()
  emit("cancelar")
}

const cargarClientes = async () => {
  cargandoClientes.value = true
  error.value=""

  try{
    await clientesStore.obtenerTodos()
    console.log("Clientes cargados:",clientesStore.clientes)
    if(!editando.value && clientesStore.clientes.length > 0 && !transaccion.value.clienteId){
      transaccion.value.clienteId = clientesStore.clientes[0].id
    }
  } catch (err){
    console.error("Error cargando clientes:", err)
    error.value = "No se pudieron cargar los clientes."
  } finally {cargandoClientes.value = false}
}

onMounted(() => {
  cargarClientes()
})
</script>

<style scoped>
.form-container {
  background: white;
  padding: 28px;
  border: 1px solid #dce5ed;
  border-radius: 14px;
  margin-bottom: 25px;
  box-shadow: 0 4px 14px rgba(36, 54, 75, 0.06);
}

.form-container h2 {
  color: #24364b;
  font-size: 25px;
  font-weight: 700;
  margin-bottom: 22px;
  padding-bottom: 12px;
  border-bottom: 2px solid #e3f5f0;
}

.form-container .campo {
  margin-bottom: 17px;
}

.form-container .campo label {
  display: block;
  font-weight: 600;
  color: #334155;
  margin-bottom: 5px;
}

.form-container .campo input,
.form-container .campo select {
  display: block;
  max-width: 100%;
  width: 100%;
  padding: 11px 13px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  background: #f8fafc;
  transition: 0.2s;
}

.form-container .campo input:focus,
.form-container .campo select:focus {
  outline: none;
  border-color: #16a085;
  box-shadow: 0 0 0 3px rgba(22, 160, 133, 0.12);
  background: white;
}

.form-container .info {
  color: #475569;
  font-size: 13px;
  background: #eaf4fb;
  padding: 12px;
  border-left: 4px solid #315b83;
  border-radius: 7px;
  margin-bottom: 18px;
}

.form-container .error {
  color: #b42318;
  background: #fee2e2;
  border-radius: 7px;
  padding: 10px 12px;
  margin: 12px 0;
}

.form-container .botones {
  margin-top: 20px;
}

.form-container .botones button {
  border-radius: 8px;
  padding: 10px 18px;
  font-weight: 600;
  transition: 0.2s;
}

.form-container .botones button:first-child {
  background: #16a085;
}

.form-container .botones button:first-child:hover {
  background: #12806b;
}

.form-container .botones button + button {
  background-color: #64748b;
}

.form-container .botones button + button:hover {
  background-color: #475569;
}
</style>