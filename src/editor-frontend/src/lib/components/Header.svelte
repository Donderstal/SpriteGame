<script lang="ts">
    let {
        text
    }: {
        text: string
    } = $props();
</script>

<div>{text}</div>

<style>
    div {
        font-family: var(--font-retro), sans-serif;
        font-size: var(--font-size-header);
        text-align: center;
        color: var(--color-primary-light);
        margin: 1vh auto;
    }
</style>