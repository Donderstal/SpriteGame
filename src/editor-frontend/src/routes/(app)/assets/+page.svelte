<script lang="ts">
    import { onMount } from "svelte";
    import { getAllAssets } from "#lib/api/asset-endpoints.ts";
    import { downloadFile } from "#lib/api/file-endpoints.ts";
    import AssetListItem from "#lib/components/AssetListItem.svelte";
    import { AssetType, assetTypeLabel } from "#lib/enums/asset-type.ts";
    import type { Asset } from "#lib/types/asset.ts";

    const types = Object.values(AssetType).filter((value): value is AssetType => typeof value === "number");
    const previews = new Map<string, Promise<string>>();
    let assets = $state.raw<Asset[]>([]);
    let status = $state<"loading" | "ready" | "error">("loading");
    let filter = $state<AssetType | null>(null);
    let selected = $state.raw<Asset | null>(null);
    let visibleAssets = $derived(filter === null ? assets : assets.filter(asset => asset.type === filter));

    async function loadAssets() {
        status = "loading";
        try {
            assets = await getAllAssets();
            status = "ready";
        } catch {
            status = "error";
        }
    }

    function changeFilter(type: AssetType | null) {
        filter = type;
        if (type !== null && selected?.type !== type) selected = null;
    }

    function previewUrl(id: string) {
        let url = previews.get(id);
        if (!url) {
            url = downloadFile(id).then(blob => URL.createObjectURL(blob));
            previews.set(id, url);
        }
        return url;
    }

    onMount(() => {
        void loadAssets();
        return () => {
            for (const url of previews.values()) {
                void url.then(value => URL.revokeObjectURL(value), () => {});
            }
        };
    });
</script>

{#snippet preview(asset: Asset)}
    {#if asset.type !== AssetType.Music && asset.type !== AssetType.SoundEffect}
        {#await previewUrl(asset.id)}
            <small>Loading image...</small>
        {:then url}
            <img src={url} alt="" />
        {:catch}
            <small>Preview unavailable</small>
        {/await}
    {/if}
{/snippet}

<div class="asset-editor-grid">
    <div class="asset-list">
        <select aria-label="Filter by asset type" bind:value={() => filter, changeFilter}>
            <option value={null}>All types</option>
            {#each types as type (type)}
                <option value={type}>{assetTypeLabel(type)}</option>
            {/each}
        </select>
        {#if status === "loading"}
            <p role="status">Loading assets...</p>
        {:else if status === "error"}
            <p role="alert">Could not load assets.</p>
            <button type="button" onclick={loadAssets}>Retry</button>
        {:else}
            <ul>
                {#each visibleAssets as asset (asset.id)}
                    <li>
                        <AssetListItem {asset} {preview} selected={selected?.id === asset.id}
                            onselect={item => selected = item} />
                    </li>
                {:else}
                    <li>{assets.length ? "No assets of this type." : "No assets yet."}</li>
                {/each}
            </ul>
        {/if}
    </div>
    <div class="asset-editor" aria-live="polite">
        {#if selected}
            <h2>{selected.name}</h2>
            <p>{assetTypeLabel(selected.type)}</p>
            <p class="identifier">ID: {selected.id}</p>
            {@render preview(selected)}
        {:else}
            <p>Select an asset to view its details.</p>
        {/if}
    </div>
</div>

<style>
    .asset-editor-grid {
        display: grid;
        grid-template-columns: max(14rem, var(--button-large-width)) minmax(0, 1fr);
        grid-template-rows: minmax(0, 1fr);
        gap: var(--font-size-tiny);
        padding: var(--font-size-tiny);
        box-sizing: border-box;
        height: 100%;
        font: .9rem var(--font-retro);
        overflow-wrap: anywhere;
    }

    .asset-list {
        display: flex;
        flex-direction: column;
        gap: .75rem;
        min-height: 0;
    }

    select, button {
        padding: .6rem;
        border-radius: .4rem;
        font: inherit;
        background: var(--color-primary-light);
        color: var(--color-tertiary);
    }

    ul {
        overflow-y: auto;
        list-style: none;
        margin: 0;
        padding: .25rem;
    }

    li + li {
        margin-top: .5rem;
    }

    img {
        width: 3rem;
        height: 3rem;
        object-fit: contain;
        image-rendering: pixelated;
    }

    .asset-editor {
        overflow: auto;
    }

    .asset-editor img {
        width: 100%;
        height: 60%;
    }

    .identifier {
        font-family: var(--font-lucida);
    }

    @media (max-width: 700px) {
        .asset-editor-grid {
            grid-template-columns: minmax(0, 1fr);
            grid-template-rows: 1fr 1fr;
        }
    }
</style>
