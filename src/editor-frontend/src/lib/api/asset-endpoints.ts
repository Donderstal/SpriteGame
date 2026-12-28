import type {PostAsset} from "#lib/requests/assets/post-asset.ts";
import {assetEndpoint} from "#lib/constants/endpoints.ts";
import {deleteResource, getResource, postResource} from "#lib/api/base.ts";
import type {Asset} from "#lib/types/asset.ts";
import type {EntityId} from "#lib/types/entity-id.ts";
import type {GetAssetsByType} from "#lib/requests/assets/get-assets-by-type.ts";

export const deleteAsset = (id: string) =>
    deleteResource(`${assetEndpoint}/${id}`);

export const getAllAssets = () =>
    getResource<Asset[]>(assetEndpoint);

export const getAsset = (id: string) =>
    getResource<Asset>(`${assetEndpoint}/${id}`);

export const getAssetsByType = (body: GetAssetsByType) =>
    postResource<Asset[], GetAssetsByType>(`${assetEndpoint}/by-type`, body);

export const postAsset = (body: PostAsset) =>
    postResource<EntityId, PostAsset>(assetEndpoint, body);