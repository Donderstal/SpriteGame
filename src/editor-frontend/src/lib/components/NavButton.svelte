<script lang="ts">
    import type { ButtonSize } from "#lib/constants/enums/button-size.ts";

    let {
        buttonSize,
        text,
        href
    }: {
        buttonSize: ButtonSize,
        text: string,
        href?: string
    } = $props();
    
</script>

<style>
    div {
        width: fit-content;
        display: inline-block;
    }

    a {
        color: var(--color-primary-light);
        font-family: var(--font-retro);
        font-size: var(--font-size-medium);
        margin: 1vh auto;
        border: none;
        text-align: center;
        display: flex;
        align-items: center;
        justify-content: center;
    }

    .btn-wrap-text {
        height: var(--button-small-height);
        font-size: var(--font-size-small);
    }
    
    .btn-small {
        width: var(--button-small-width);
        height: var(--button-small-height);
        font-size: var(--font-size-small);
    }

    .btn-medium {
        width: var(--button-medium-width);
        height: var(--button-medium-height);
        font-size: var(--font-size-small);
    }

    .btn-large {
        width: var(--button-large-width);
        height: var(--button-large-height);
        font-size: var(--font-size-medium);
    }

    .active {
        background: var(--color-secondary-light) var(--background-position-default);
        box-shadow: var(--box-shadow-default) var(--color-secondary-dark);
        transition: transform .3s ease-out;
    }
    .active:hover {
        cursor: pointer;
        transition: transform .3s ease-out;
        transform: translateY(-.5vh) translateX(-.5vh);
        box-shadow: var(--box-shadow-active)  var(--color-secondary-dark);
    }

    .inactive {
        background: var(--color-disabled-dark) var(--background-position-default);
        box-shadow: var(--box-shadow-default) var(--color-disabled-light);
    }
</style>

<div>
    <a href={href} class="btn-{buttonSize} {href != null ? 'active' : 'inactive'}">
        {text}
    </a>
</div>