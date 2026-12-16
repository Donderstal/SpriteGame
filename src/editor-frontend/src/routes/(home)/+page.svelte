<script lang="ts">
    import Button from "#lib/components/Button.svelte";
    import {ButtonSize} from "#lib/constants/enums/button-size.ts";
    import NavButton from "#lib/components/NavButton.svelte";
    import Header from "#lib/components/Header.svelte";
</script>

<div>
    <div>
        <Header text={"Sprite and Map Editor"}/>
    </div>
    <div class="main-grid">
        <div>
            <NavButton buttonSize={ButtonSize.large} text={"Animations"}/>
        </div>
        <div>
            <NavButton buttonSize={ButtonSize.large} text={"Assets"} href="/assets"/>
        </div>
        <div>
            <Button buttonSize={ButtonSize.large} text={"Maps"} action={null}/>
        </div>
        <div>
            <Button buttonSize={ButtonSize.large} text={"Sprites"} action={() => {alert('Sprites')}}/>
        </div>
    </div>
</div>

<style>
    .main-grid {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        grid-template-rows: repeat(4, auto);
    }

    .main-grid > div {
        grid-column: 1;
    }
</style>
