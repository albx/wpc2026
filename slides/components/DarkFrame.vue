<template>
  <div class="dark-frame">
    <img class="overnet" src="/images/overnet-white.png" alt="Overnet">
    <img class="wpc" src="/images/wpc2026.png" alt="WPC 2026">
    <slot />
    <ReviewMarker />
  </div>
</template>

<style scoped>
.dark-frame {
  position: absolute;
  inset: 0;
  color: #fff;
  background: #00052b url('/images/bg-2026.png') center / cover no-repeat;
}
.overnet {
  position: absolute;
  top: 45px;
  left: 41px;
  width: 143px;
}
.wpc {
  position: absolute;
  top: 28px;
  right: 34px;
  width: 174px;
}
</style>
