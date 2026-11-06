<script setup lang="ts">
import { alberto, fabio } from '../components/speakers'
</script>

<template>
  <DarkFrame>
    <div class="title"><slot /></div>
    <div class="speakers">
      <div v-for="s in [alberto, fabio]" :key="s.name" class="card">
        <div class="info">
          <b>{{ s.name }}</b>
          <i>{{ s.role }}</i>
          <span>{{ s.company }}</span>
        </div>
        <img :src="s.photo" :alt="s.name">
      </div>
    </div>
  </DarkFrame>
</template>

<style scoped>
.title {
  position: absolute;
  top: 165px;
  left: 98px;
  right: 98px;
}
.title :deep(h1) {
  color: #fff;
  font-size: 66px;
  font-weight: 700;
  line-height: 1.12;
}
.title :deep(p) {
  margin-top: 14px;
  font-size: 34px;
  opacity: 0.9;
}
.speakers {
  position: absolute;
  top: 408px;
  left: 88px;
  display: flex;
  gap: 70px;
}
.card {
  position: relative;
  width: 468px;
  height: 127px;
  padding: 16px 18px;
  background: #fff;
  border-radius: 10px;
  color: #222;
}
.info > * {
  display: block;
  line-height: 1.25;
}
.info b { font-size: 28px; }
.info i { font-size: 24px; font-weight: 700; }
.info span { font-size: 21px; }
.card img {
  position: absolute;
  top: -27px;
  right: 0;
  width: 182px;
  height: 182px;
  border: 3px solid #fff;
  border-radius: 50%;
  object-fit: cover;
}
</style>
