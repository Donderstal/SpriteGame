<script lang="ts">
    import Button from "#lib/components/Button.svelte";
    import {ButtonSize} from "#lib/constants/enums/button-size.ts";
</script>

<div class="main-grid">
    <div>
        <Button buttonSize={ButtonSize.large} text={"Animations"} action={() => {alert('Animations')}}/>
    </div>
    <div>
        <Button buttonSize={ButtonSize.large} text={"Assets"} action={() => {alert('Assets')}}/>
    </div>
    <div>
        <Button buttonSize={ButtonSize.large} text={"Maps"} action={null}/>
    </div>
    <div>
        <Button buttonSize={ButtonSize.large} text={"Sprites"} action={() => {alert('Sprites')}}/>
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
