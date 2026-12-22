<script lang="ts">
    import type { Asset } from "#lib/types/asset.ts";

    let assets: Asset[] = [];
</script>

<div class="asset-editor-grid">
    <div class="asset-list">
    </div>
    <div class="asset-editor">
    </div>
</div>

<style>
    .asset-editor-grid {
        display: grid;
        grid-template-columns: var(--button-large-width) minmax(0, 1fr);
        gap: var(--font-size-tiny);
        height: 100%;
        min-height: 0;
    }
</style>