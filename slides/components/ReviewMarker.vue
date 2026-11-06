<script setup lang="ts">
import { useSlideContext } from '@slidev/client'

// `review: Nome` nel frontmatter segna la slide da rivedere.
const { $frontmatter } = useSlideContext()
</script>

<template>
  <div v-if="$frontmatter.review" class="review">
    <span>DA RIVEDERE: {{ String($frontmatter.review).toUpperCase() }}</span>
  </div>
</template>

<style scoped>
.review {
  position: absolute;
  inset: 0;
  z-index: 50;
  border: 12px solid #e00000;
  pointer-events: none;
}
.review span {
  position: absolute;
  top: -12px;
  left: 50%;
  padding: 8px 28px;
  background: #e00000;
  border-radius: 0 0 10px 10px;
  color: #fff;
  font-size: 30px;
  font-weight: 700;
  line-height: 1.1;
  transform: translateX(-50%);
  white-space: nowrap;
}
</style>
