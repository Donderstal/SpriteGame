<script lang="ts">
    import {ButtonSize} from "#lib/constants/enums/button-size.ts";
    import NavButton from "#lib/components/NavButton.svelte";
    import SubHeader from "#lib/components/SubHeader.svelte";
    import Button from "#lib/components/Button.svelte";
    
    import { page } from '$app/state';
    import type { LayoutProps } from '../$types';

    let { children }: LayoutProps = $props();
    
    const urlSplit = page.url.href.split('/')
    const title = urlSplit[urlSplit.length - 1];
</script>

<div class="page">
    <div class="main-grid">        
        <div class="left-column top-row">
            <div class="left-float">
                <NavButton buttonSize={ButtonSize.wrapText} text={"[<]"} href={"/"} />
            </div>
            <SubHeader text={title} />
        </div>

        <div class="left-column middle-row">
            <div class="editor-wrapper">
                {@render children()}
            </div>
        </div>

        <div class="right-column middle-row">
            <div class="button-wrapper">
                <Button buttonSize={ButtonSize.small} text={"Add"} action={()=>{alert("Add")}} />
                <Button buttonSize={ButtonSize.small} text={"Delete"} action={()=>{alert("Delete")}} />
                <Button buttonSize={ButtonSize.small} text={"Revert"} action={()=>{alert("Revert")}} />
                <Button buttonSize={ButtonSize.small} text={"Save"} action={()=>{alert("Save")}} />
            </div>
        </div>
    </div>
</div>

<style>
    .page {
        height: 100%;
        min-height: 0;
    }

    .main-grid {
        display: grid;
        grid-template-columns: minmax(0, 1fr) calc(var(--button-small-width) + 1vw);
        grid-template-rows: calc(var(--font-size-large) + 1vh) minmax(0, 1fr) var(--font-size-tiny);
        gap: var(--font-size-tiny);
        height: 100%;
        min-height: 0;
    }

    .top-row {
        grid-row: 1;
    }
    
    .left-column {
        grid-column: 1;
        min-height: 0;
    }
    
    .middle-row {
        grid-row: 2;
    }
    
    .right-column {
        grid-column: 2;
    }

    .editor-wrapper {
        box-sizing: border-box;
        height: 100%;
        min-height: 0;
        border: 0.5vh solid var(--color-white);
        border-radius: var(--font-size-small);
        margin-left: var(--font-size-tiny);
    }
    
    .button-wrapper {
        display: flex;
        flex-direction: column;
        justify-content: flex-end;
        height: 100%;
        min-height: 0;
    }
    
    .left-float {
        float: left;
        padding-left: var(--font-size-tiny);
    }
</style>
