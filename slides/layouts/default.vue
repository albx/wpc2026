<template>
  <LightFrame strip>
    <div class="content"><slot /></div>
  </LightFrame>
</template>

<style scoped>
.content {
  position: absolute;
  top: 56px;
  bottom: 76px;
  left: 58px;
  right: 40px;
}
</style>
