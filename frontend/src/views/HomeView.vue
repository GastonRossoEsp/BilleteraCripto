<template>
  <section class="inicio">
    <div class="inicio-encabezado">
      <span class="etiqueta">SISTEMA DE GESTIÓN</span>
      <h2>Billetera de Criptomonedas</h2>
      <p class="subtitulo">Bienvenidos al sistema de gestión de clientes y operaciones con criptomonedas.</p>
      <p>Desde esta plataforma podés administrar clientes, registrar compras y ventas, consultar historiales y revisar el estado de las carteras.</p>
    </div>
    <div class="inicio-tarjetas">
      <div class="tarjeta-inicio">
        <span class="tarjeta-icono">👥</span>
        <h3>Clientes</h3>
        <p>Registrá nuevos clientes, modificá sus datos y administrá sus saldos disponibles.</p>
      </div>
      <div class="tarjeta-inicio">
        <span class="tarjeta-icono">↔</span>
        <h3>Transacciones</h3>
        <p>Gestioná operaciones de compra y venta de criptomonedas de manera sencilla.</p>
      </div>
      <div class="tarjeta-inicio">
        <span class="tarjeta-icono">📊</span>
        <h3>Cartera</h3>
        <p>Consultá las criptomonedas disponibles y su valoración actual en pesos argentinos.</p>
      </div>
    </div>
  </section>
</template>

<style scoped>
.inicio {
  background: white;
  padding: 35px;
  border: 1px solid #dce5ed;
  border-radius: 14px;
  box-shadow: 0 4px 14px rgba(36, 54, 75, 0.06);
}

.inicio-encabezado {
  border-left: 5px solid #16a085;
  padding-left: 22px;
  margin-bottom: 30px;
}

.etiqueta {
  display: inline-block;
  color: #12806b;
  background: #e3f5f0;
  padding: 5px 12px;
  border-radius: 20px;
  font-size: 12px;
  font-weight: bold;
  letter-spacing: 1px;
  margin-bottom: 12px;
}

.inicio h2 {
  font-size: 29px;
  margin-bottom: 12px;
  color: #24364b;
}

.inicio p {
  color: #64748b;
  line-height: 1.7;
  max-width: 800px;
}

.inicio .subtitulo {
  font-size: 17px;
  color: #334155;
  font-weight: 600;
}

.inicio-tarjetas {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 18px;
}

.tarjeta-inicio {
  background: #f7fafc;
  border: 1px solid #e0e8ef;
  border-radius: 12px;
  padding: 22px;
  transition: 0.2s;
}

.tarjeta-inicio:hover {
  transform: translateY(-4px);
  border-color: #16a085;
  box-shadow: 0 5px 15px rgba(22, 160, 133, 0.10);
}

.tarjeta-icono {
  display: inline-flex;
  width: 45px;
  height: 45px;
  align-items: center;
  justify-content: center;
  background: #e3f5f0;
  border-radius: 10px;
  font-size: 23px;
  margin-bottom: 12px;
}

.tarjeta-inicio h3 {
  color: #24364b;
  margin: 0 0 10px;
  font-size: 18px;
}

.tarjeta-inicio p {
  font-size: 14px;
  margin: 0;
}

@media (max-width: 750px) {
  .inicio-tarjetas {
    grid-template-columns: 1fr;
  }

  .inicio {
    padding: 22px;
  }
}
</style>