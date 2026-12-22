import type { AssetType } from "#lib/enums/asset-type.ts";

export interface PostAsset {
    file: File;
    name: string;
    type: AssetType;
}