import type {PostAsset} from "#lib/requests/assets/post-asset.ts";
import {assetEndpoint} from "#lib/constants/endpoints.ts";
import {getResource, postResource} from "#lib/api/base.ts";
import type {Asset} from "#lib/types/asset.ts";
import type {EntityId} from "#lib/types/entity-id.ts";

export const getAsset = (id: string) =>
    getResource<Asset>(`${assetEndpoint}/${id}`);

export const getAllAssets = () =>
    getResource<Asset[]>(assetEndpoint);

export const postAsset = (body: PostAsset) =>
    postResource<EntityId, PostAsset>(assetEndpoint, body);