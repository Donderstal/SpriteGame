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
        font-family: var(--font-stormfaze), sans-serif;
        font-size: var(--font-size-large);
        text-align: center;
        color: var(--color-primary-light);
        margin: 1vh auto;
    }
</style>