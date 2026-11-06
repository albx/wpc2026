<template>
  <DarkFrame>
    <div class="content"><slot /></div>
  </DarkFrame>
</template>

<style scoped>
.content {
  position: absolute;
  top: 0;
  bottom: 0;
  left: 98px;
  right: 180px;
  display: flex;
  flex-direction: column;
  justify-content: center;
}
.content :deep(h1) {
  color: #fff;
  font-size: 66px;
  font-weight: 700;
  line-height: 1.12;
}
.content :deep(p) {
  margin-top: 18px;
  font-size: 32px;
  line-height: 1.25;
}
</style>
