<script setup lang="ts">
import { useNav, useSlideContext } from '@slidev/client'
import { computed, onBeforeUnmount, ref, watch } from 'vue'

const { $clicks, $renderContext } = useSlideContext()
const { isPrintMode } = useNav()

const prompt = 'migra la mia solution da mvc a blazor'
const typed = ref(0)
let timer: ReturnType<typeof setTimeout> | undefined

// Solo nella slide live c'è l'animazione: export e panoramica mostrano la frase intera.
const isLive = computed(() => !isPrintMode.value && ['slide', 'presenter'].includes($renderContext.value))
const text = computed(() => prompt.slice(0, isLive.value ? typed.value : prompt.length))

function typeNext() {
  if (typed.value >= prompt.length)
    return
  typed.value++
  timer = setTimeout(typeNext, 45 + Math.random() * 60)
}

watch($clicks, (clicks) => {
  clearTimeout(timer)
  if (clicks >= 1)
    typeNext()
  else
    typed.value = 0
}, { immediate: true })

onBeforeUnmount(() => clearTimeout(timer))
</script>

<template>
  <div class="terminal">
    <div class="titlebar">
      <i class="red" /><i class="yellow" /><i class="green" />
      <span>Conference.Web — claude</span>
    </div>
    <div class="screen">
      <div class="header">
        <svg class="mascot" viewBox="0 0 18 12" role="img" aria-label="Claude Code" shape-rendering="crispEdges">
          <path fill="#d77757" d="M3 0h12v2h-12zM3 2h2v2h-2zM6 2h6v2h-6zM13 2h2v2h-2zM1 4h16v2h-16zM3 6h12v2h-12zM4 8h1v2h-1zM6 8h1v2h-1zM11 8h1v2h-1zM13 8h1v2h-1z" />
        </svg>
        <div>
          <div><b>Claude Code</b> <span class="dim">v2.1.319</span></div>
          <div class="dim">Opus 5.5</div>
          <div class="dim">~/repos/Conference.Web</div>
        </div>
      </div>
      <div class="input">
        <span class="chevron">&gt;</span>
        <span class="text">{{ text }}</span><span class="cursor" />
      </div>
      <div class="hint dim">? for shortcuts</div>
    </div>
  </div>
</template>

<style scoped>
.terminal {
  position: absolute;
  inset: 0;
  display: flex;
  flex-direction: column;
  background: #fbfbfa;
  color: #1f1f1f;
  font-family: 'JetBrains Mono', monospace;
  font-size: 28px;
  line-height: 1.35;
}
.titlebar {
  position: relative;
  display: flex;
  flex: none;
  align-items: center;
  gap: 9px;
  height: 44px;
  padding: 0 16px;
  background: #ececea;
  border-bottom: 1px solid #d6d6d3;
}
.titlebar i {
  width: 14px;
  height: 14px;
  border-radius: 50%;
}
.red { background: #ff5f57; }
.yellow { background: #febc2e; }
.green { background: #28c840; }
.titlebar span {
  position: absolute;
  right: 0;
  left: 0;
  color: #555;
  font-family: Carlito, Calibri, sans-serif;
  font-size: 18px;
  text-align: center;
}
.screen {
  padding: 34px 40px;
}
.header {
  display: flex;
  align-items: center;
  gap: 28px;
}
.mascot {
  flex: none;
  width: 151px;
  height: 101px;
}
.dim {
  color: #77777a;
}
.input {
  display: flex;
  align-items: center;
  min-height: 74px;
  margin-top: 48px;
  padding: 0 20px;
  border: 2px solid #b5b5b2;
  border-radius: 10px;
  white-space: pre;
}
.chevron {
  margin-right: 18px;
}
.cursor {
  width: 15px;
  height: 34px;
  margin-left: 2px;
  background: #1f1f1f;
  animation: blink 1.1s steps(1) infinite;
}
.hint {
  margin: 12px 0 0 22px;
  font-size: 20px;
}
@keyframes blink {
  50% { opacity: 0; }
}
</style>
