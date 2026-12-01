<template>
    <main class="cartera-view">
        <div class="vista-encabezado">
            <h2>Estado de cartera</h2>
            <p>Consulta las criptomonedas que posee cada cliente y su valoración actual en pesos argentinos.</p>
        </div>

        <div class="selector-panel">
            <label for="clienteCartera">Seleccionar cliente</label>
            <div class="selector-contenido">
            <select id="clienteCartera" v-model.number="clienteId" @change="carteraStore.limpiarCartera()">
                <option :value="0" disabled>-- Seleccione un cliente --</option>
                <option v-for="cliente in clientes" :key="cliente.id" :value="cliente.id">{{ cliente.nombre }} - #{{ cliente.id }}</option>
            </select>

            <button @click="consultarCartera" :disabled="cargando || !clienteId">{{ cargando ? "Consultando..." : "Consultar cartera" }}</button>
        </div>
        </div>
        <p v-if="cargando">Consultando cotizaciones y calculando cartera...</p>
        <p v-else-if="error" role="alert">{{ error }}</p>
        <template v-else-if="cartera">
            <h3>Cliente: {{ cartera.clienteNombre }}</h3>
            <div class="cartera-resumen">
                <div class="resumen-card cripto">
                    <span>Valor de criptomonedas</span>
                    <strong>{{ formatearDinero(cartera.total) }}</strong>
                </div>
                <div class="resumen-card saldo">
                    <span>Saldo disponible</span>
                    <strong>{{ formatearDinero(cartera.saldoDisponible) }}</strong>
                </div>
                <div class="resumen-card patrimonio">
                    <span>Patrimonio total</span>
                    <strong>{{ formatearDinero(cartera.patrimonioTotal) }}</strong>
                </div>
            </div>
            <CarteraGrafico :criptomonedas="cartera.criptomonedas" />
            <template v-if="cartera.criptomonedas.length > 0">
                <table>
                    <thead>
                        <tr>
                            <th>Criptomoneda</th>
                            <th>Cantidad disponible</th>
                            <th>Valor actual (ARS)</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="cripto in cartera.criptomonedas" :key="cripto.codigoCripto">
                            <td>{{ cripto.codigoCripto.toUpperCase() }}</td>
                            <td>{{ formatearCantidad(cripto.cantidad) }}</td>
                            <td>{{ formatearDinero(cripto.dinero) }}</td>
                        </tr>
                    </tbody>
                </table>
            </template>
            <p v-else>El cliente no posee criptomonedas en su cartera.</p>
        </template>
        <p v-else-if="!cargando && clientes.length === 0">No hay clientes registrados para consultar.</p>
    </main>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import { useClientesStore } from '@/stores/clientes.store'
import { useCarteraStore } from '@/stores/cartera.store'
import CarteraGrafico from '@/components/CarteraGrafico.vue'

const clientesStore = useClientesStore()
const carteraStore = useCarteraStore()
const clienteId = ref(0)
const errorLocal = ref("")

const clientes = computed(() => clientesStore.clientes)
const cartera = computed(() => carteraStore.cartera)
const cargando = computed(() => carteraStore.loading)
const error = computed(() => errorLocal.value || carteraStore.error)

const formatearDinero = (valor) => {
    return Number(valor ?? 0).toLocaleString("es-AR", { style: "currency", currency: "ARS" })
}

const formatearCantidad = (cantidad) => {
    return Number(cantidad ?? 0).toLocaleString("es-AR", { minimumFractionDigits: 2, maximumFractionDigits: 8 })
}

const consultarCartera = async () => {
    errorLocal.value = ""
    if (!clienteId.value){
        errorLocal.value = "Debe seleccionar un cliente."
        return
    }
    await carteraStore.obtenerCartera(Number(clienteId.value))
}

onMounted(async () => {
    try {
        await clientesStore.obtenerTodos()
        if (clientes.value.length > 0) {
            clienteId.value = clientes.value[0].id
            await consultarCartera()
        }
    } catch (err) {
        console.error("Error inicializando cartera:", err)
        errorLocal.value = "Ocurrió un error al obtener los clientes."
    }
})
</script>

<style scoped>
.cartera-view {
  width: 100%;
}

.vista-encabezado {
  margin-bottom: 25px;
}

.vista-encabezado p {
  color: #64748b;
}

.selector-panel {
  background: white;
  padding: 24px;
  border: 1px solid #dce6ed;
  border-left: 5px solid #16a085;
  border-radius: 12px;
  margin-bottom: 25px;
  box-shadow: 0 4px 14px rgba(36, 54, 75, 0.06);
}

.selector-panel label {
  display: block;
  font-weight: 700;
  margin-bottom: 10px;
  color: #334155;
}

.selector-contenido {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}

.selector-contenido select {
  margin: 0;
}

.selector-contenido button {
  margin: 0;
  border-radius: 8px;
  background: #16a085;
  font-weight: 600;
}

.cartera-view h3 {
  margin-bottom: 18px;
}

.cartera-resumen {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 18px;
  margin: 20px 0 28px;
}

.resumen-card {
  background: white;
  padding: 22px;
  border-radius: 12px;
  border: 1px solid #dce6ed;
  box-shadow: 0 4px 14px rgba(36, 54, 75, 0.06);
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.resumen-card span {
  color: #64748b;
  font-size: 14px;
  font-weight: 600;
}

.resumen-card strong {
  font-size: 22px;
  color: #24364b;
}

.resumen-card.cripto {
  border-top: 4px solid #315b83;
}

.resumen-card.saldo {
  border-top: 4px solid #16a085;
}

.resumen-card.patrimonio {
  border-top: 4px solid #d99b32;
}

.cartera-view table {
  margin-top: 20px;
}

.cartera-view th {
  background: #eaf2f8;
}

.cartera-view td,
.cartera-view th {
  padding: 13px;
}

@media (max-width: 700px) {
  .cartera-resumen {
    grid-template-columns: 1fr;
  }

  .selector-contenido {
    align-items: stretch;
    flex-direction: column;
  }

  .selector-contenido select {
    max-width: 100%;
  }

  .selector-contenido button {
    width: 100%;
  }
}
</style>