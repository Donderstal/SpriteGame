<script lang="ts">
    import type { Snippet } from "svelte";
    import type { Asset } from "#lib/types/asset.ts";
    import { assetTypeLabel } from "#lib/enums/asset-type.ts";

    interface Props {
        asset: Asset;
        selected: boolean;
        onselect: (asset: Asset) => void;
        preview?: Snippet<[Asset]>;
    }

    let { asset, selected, onselect, preview }: Props = $props();
</script>

<button type="button" aria-pressed={selected} onclick={() => onselect(asset)}>
    {@render preview?.(asset)}
    <span>
        <strong>{asset.name}</strong>
        <small>{assetTypeLabel(asset.type)}</small>
    </span>
</button>

<style>
    button {
        display: flex;
        align-items: center;
        gap: .75rem;
        width: 100%;
        padding: .65rem;
        border: 2px solid var(--color-primary-light);
        border-radius: .5rem;
        color: var(--color-white);
        background: var(--color-tertiary);
        font: inherit;
        text-align: left;
        cursor: pointer;
    }

    button:hover {
        border-color: var(--color-primary-dark);
    }

    button[aria-pressed="true"] {
        background: var(--color-primary-light);
        color: var(--color-tertiary);
        border-color: var(--color-primary-dark);
    }

    button:focus-visible {
        outline: 2px solid var(--color-secondary-light);
        outline-offset: 1px;
    }

    span {
        overflow-wrap: anywhere;
    }

    small {
        display: block;
        margin-top: .35rem;
        font-family: var(--font-lucida);
    }
</style>
