<script lang="ts">
    let {
        text
    }: { 
        text: string 
    } = $props();
</script>

<style>
    label {
        color: var(--color-white) ;
        font-size: var(--font-size-small)
    }
</style>

<label for="text">{text}</label>