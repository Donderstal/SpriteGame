export enum AssetType {
    AnimatedSprite,
    StaticSprite,
    BackgroundSprite,
    AnimatedEffect,
    TileSheet,
    MapBackground,
    UiSprite,
    Music,
    SoundEffect
}
export const assetTypeLabel = (type: AssetType) =>
    AssetType[type].replace(/([a-z])([A-Z])/g, "$1 $2").replace(/^Ui /, "UI ");
