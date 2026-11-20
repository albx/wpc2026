<script setup lang="ts">
import { alberto, fabio } from '../components/speakers'
</script>

<template>
  <LightFrame strip>
    <div class="content">
      <slot />
      <div class="people">
        <a v-for="s in [alberto, fabio]" :key="s.name" class="person" :href="s.linkedin" target="_blank">
          <img class="qr" :src="s.qr" :alt="`LinkedIn di ${s.name}`">
          <div class="who">
            <img class="photo" :src="s.photo" :alt="s.name">
            <div class="info">
              <b>{{ s.name }}</b>
              <i>{{ s.role }} @ {{ s.companyShort }}</i>
              <i>Microsoft MVP</i>
              <img class="mvp" src="/images/mvp.png" alt="Microsoft MVP">
            </div>
          </div>
        </a>
      </div>
    </div>
  </LightFrame>
</template>

<style scoped>
.content {
  position: absolute;
  top: 56px;
  bottom: 60px;
  left: 58px;
  right: 40px;
}
.people {
  display: grid;
  grid-template-columns: 1fr 1fr;
  margin-top: 26px;
}
.person {
  display: block;
  color: inherit;
  text-decoration: none;
}
.qr {
  display: block;
  width: 262px;
  height: 262px;
  margin: 0 auto 22px;
}
.who {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 30px;
}
.photo {
  width: 160px;
  height: 160px;
  border-radius: 50%;
  object-fit: cover;
}
.info {
  width: 330px;
  white-space: nowrap;
  line-height: 1.2;
}
.info > * {
  display: block;
}
.info b {
  font-size: 28px;
  font-weight: 400;
}
.info i {
  font-size: 19px;
}
.mvp {
  width: 48px;
  margin: 6px 0 0 0;
}
</style>
