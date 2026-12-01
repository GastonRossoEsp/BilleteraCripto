<script setup>
import { onMounted, onUnmounted} from 'vue'
const props = defineProps({
    title: {
        type: String,
        default: "Notificación"
    }, 
    type: {
        type: String,
        default: "info"
    },
    closable: {
        type: Boolean,
        default: true
    }
})

const emit = defineEmits(['close'])

function cerrarConEscape(event) {
    if (event.key === 'Escape' && props.closable) {
        emit('close')
    }
}

onMounted(() => {
    window.addEventListener('keydown', cerrarConEscape)
})
onUnmounted(() => {
    window.removeEventListener('keydown', cerrarConEscape)
})

const iconos = {
    success: '✓',
    error: '✕',
    warning: '!',
    info: 'i'
}
</script>

<template>
    <div class="modal-overlay" @click.self="closable && emit('close')">
        <div class="modal-container">
            <button v-if="closable" class="modal-close" @click="emit('close')">&times;</button>
            <div class="modal-icon" :class="type">{{ iconos[type] || iconos.info }}</div>
            <h2 class="modal-title">{{ title }}</h2>

            <div class="modal-content"> <slot /> </div>
            <div class="modal-actions">
                <slot name="actions">
                    <button class="modal-btn-primary" @click="emit('close')">Aceptar</button>
                </slot>
            </div>
        </div>
    </div>
</template>

<style scoped>
.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(8, 13, 25, 0.72);
  backdrop-filter: blur(5px);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 9999;
  padding: 24px;
  box-sizing: border-box;
}

.modal-container {
  background: #ffffff;
  color: #1e293b;
  width: 100%;
  max-width: 900px;
  max-height: 90vh;
  overflow-y: auto;
  padding: 32px 28px;
  border-radius: 18px;
  text-align: center;
  position: relative;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.25);
  animation: modalAppear 0.2s ease;
  box-sizing: border-box;
}

.modal-close {
  position: absolute;
  top: 12px;
  right: 16px;
  background: transparent;
  border: none;
  font-size: 28px;
  color: #64748b;
  cursor: pointer;
}

.modal-icon {
  width: 58px;
  height: 58px;
  border-radius: 50%;
  display: flex;
  justify-content: center;
  align-items: center;
  margin: 0 auto 16px;
  font-size: 28px;
  font-weight: bold;
}

.modal-icon.success {
  background: #dcfce7;
  color: #16a34a;
}

.modal-icon.error {
  background: #fee2e2;
  color: #dc2626;
}

.modal-icon.warning {
  background: #fef3c7;
  color: #d97706;
}

.modal-icon.info {
  background: #dbeafe;
  color: #2563eb;
}

.modal-title {
  font-size: 22px;
  margin-bottom: 12px;
}

.modal-content {
  color: #64748b;
  font-size: 15px;
  line-height: 1.6;
}

.modal-actions {
  display: flex;
  justify-content: center;
  gap: 10px;
  margin-top: 24px;
}

.modal-btn-primary {
  padding: 11px 24px;
  border: none;
  border-radius: 9px;
  background: #16a085;
  color: white;
  font-weight: 600;
  cursor: pointer;
  transition: 0.2s;
}

.modal-btn-primary:hover {
  background: #12806b;
  transform: translateY(-1px);
}

@keyframes modalAppear {
  from {
    opacity: 0;
    transform: scale(0.95) translateY(10px);
  }
  to {
    opacity: 1;
    transform: scale(1) translateY(0);
  }
}
</style>