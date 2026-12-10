<script lang="ts">
    let {
        text
    }: {
        text: string
    } = $props();
</script>

<style>
    input {
        color: red;
        background: var(--color-white) var(--background-position-default);
        opacity: 1;
        font-size: var(--font-size-tiny);
        text-align: center;
    }
</style>

<input class="form-warning" readonly value={text}>