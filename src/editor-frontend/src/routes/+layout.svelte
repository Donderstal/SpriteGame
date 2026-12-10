<script lang="ts">
	import '../global.css'
	import favicon from '/assets/favicon.svg';
	import type { LayoutProps } from './$types';
	import Header from "#lib/components/Header.svelte";

	let { children }: LayoutProps = $props();
</script>

<svelte:head>
	<link rel="icon" href={favicon} />
</svelte:head>

<div class="main-container" >
	<div>
		<Header text={"Sprite and Map Editor"}/>
	</div>
	
	{@render children()}
</div>

<style>
	.main-container {
		display: flex;
		flex-direction: column;
		background-color: var(--color-secondary-dark) var(--background-position-default);
		z-index:0;
	}

	div {
		background-color: transparent;
	}
</style>