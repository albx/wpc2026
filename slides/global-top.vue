<script setup lang="ts">
import { useNav } from '@slidev/client'
import { computed } from 'vue'

const { currentPage, total, currentSlideRoute, isPrintMode } = useNav()

// `progress: false` nel frontmatter nasconde la barra (slide della gag).
const visible = computed(() =>
  !isPrintMode.value && currentSlideRoute.value?.meta?.slide?.frontmatter?.progress !== false)
const percent = computed(() => total.value > 1 ? (currentPage.value - 1) / (total.value - 1) * 100 : 0)
</script>

<template>
  <div v-if="visible" class="progress" role="progressbar" :aria-valuenow="Math.round(percent)">
    <div class="fill" :style="{ width: `${percent}%` }" />
  </div>
</template>

<style scoped>
.progress {
  position: absolute;
  right: 0;
  bottom: 0;
  left: 0;
  z-index: 100;
  height: 7px;
  background: rgba(128, 128, 140, 0.22);
}
.fill {
  height: 100%;
  overflow: hidden;
  border-radius: 0 4px 4px 0;
  background: linear-gradient(90deg, #2fdcc0, #4f9df2 45%, #6f5cf6 80%, #c77dff);
  background-size: 1280px 100%;
  transition: width 0.45s ease;
}
</style>
