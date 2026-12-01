<template>
  <div id="app">
    <header class="header">
      <div class="header-content">
        <div class="marca">
          <div class="marca-icono">₿</div>
          <div>
            <h1>Billetera Cripto</h1>
            <p>Gestión de clientes y criptomonedas</p>
          </div>
        </div>
        <nav>
          <router-link to="/">Inicio</router-link>
          <router-link to="/clientes">Clientes</router-link>
          <router-link to="/transacciones">Transacciones</router-link>
          <router-link to="/cartera">Cartera</router-link>
        </nav>
      </div>
    </header>
    <main class="main-content">
      <router-view />
    </main>
  </div>
</template>
