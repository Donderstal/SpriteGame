import {fileEndpoint} from "#lib/constants/endpoints.ts";
import {getBlobResource} from "#lib/api/base.ts";

export const downloadFile = (id: string) =>
    getBlobResource(`${fileEndpoint}/${id}`);
