<script lang="ts">    
    let {
        inputName,
        type,
        placeholder,
        onChange
    }: {
        inputName: string,
        type: string,
        placeholder: string,
        onChange: (e: Event) => void
    } = $props();
</script>

<style>
    input {
        color: var(--color-secondary-light);
        background: var(--color-white) var(--background-position-default);
        border: 4px solid var(--color-secondary-light);
        font-size: var(--font-size-small)
    }
</style>

<input type={type} placeholder={placeholder} name={inputName} oninput={onChange}/>