import type {AssetType} from "#lib/enums/asset-type.ts";

export interface Asset {
    id: string;
    name: string;
    type: AssetType;
}