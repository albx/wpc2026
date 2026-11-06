<script setup lang="ts">
defineProps<{ n: string, title: string }>()
</script>

<template>
  <div class="item">
    <span class="n">{{ n }}</span>
    <div class="body">
      <strong>{{ title }}</strong>
      <div class="text"><slot /></div>
    </div>
  </div>
</template>

<style scoped>
.item {
  display: flex;
  gap: 20px;
}
.n {
  flex: none;
  width: 52px;
  height: 52px;
  border-radius: 50%;
  background: var(--wpc-red);
  color: #fff;
  font-size: 22px;
  font-weight: 700;
  line-height: 52px;
  text-align: center;
}
strong {
  display: block;
  font-size: 28px;
  line-height: 1.2;
}
.text {
  margin-top: 4px;
  font-size: 22px;
  line-height: 1.3;
}
</style>
