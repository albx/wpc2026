<script setup lang="ts">
import { useSlideContext } from '@slidev/client'

defineProps<{ strip?: boolean }>()
const { $page } = useSlideContext()
</script>

<template>
  <div class="light-frame">
    <div v-if="strip" class="strip" />
    <slot />
    <ReviewMarker />
    <img class="wpc" src="/images/wpc2026.png" alt="WPC 2026">
    <footer>
      <img src="/images/overnet-color.png" alt="Overnet">
      <span class="copy">©2026 WPC. All rights reserved.</span>
      <span class="page">{{ $page }}</span>
    </footer>
  </div>
</template>

<style scoped>
.light-frame {
  position: absolute;
  inset: 0;
  background: #fff;
  color: #000;
}
.strip {
  position: absolute;
  top: 0;
  bottom: 60px;
  left: 0;
  width: 33px;
  background: #00052b url('/images/bg-2026.png') 0 0 / auto 100% no-repeat;
}
.wpc {
  position: absolute;
  top: 28px;
  right: 28px;
  width: 186px;
  padding: 8px 12px;
  border-radius: 10px;
  background: #00052b;
}
footer {
  position: absolute;
  right: 0;
  bottom: 0;
  left: 0;
  height: 60px;
  background: #fff;
  border-top: 2px solid #eee;
}
footer img {
  position: absolute;
  top: 18px;
  left: 20px;
  width: 114px;
}
.copy {
  position: absolute;
  top: 19px;
  left: 0;
  right: 0;
  text-align: center;
  font-size: 12px;
}
.page {
  position: absolute;
  top: 12px;
  right: 20px;
  width: 34px;
  height: 34px;
  border-radius: 50%;
  background: var(--wpc-red);
  color: #fff;
  font-size: 15px;
  font-weight: 700;
  line-height: 34px;
  text-align: center;
}
</style>
