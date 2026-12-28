import {RequestMethod} from "#lib/enums/request-method.ts";
import {apiBaseUrl} from "#lib/constants/endpoints.ts";

async function fetchResource<TBody = never>(
    endpoint: string,
    method: RequestMethod,
    body?: TBody
): Promise<Response> {
    const response = await fetch(`${apiBaseUrl}${endpoint}`, {
        method,
        mode: "cors",
        ...(body !== undefined
            ? {
                body: JSON.stringify(body),
                headers: { "Content-Type": "application/json" }
            }
            : {})
    });

    if (!response.ok) {
        throw new Error(
            `API ${method} ${endpoint} failed: ${response.status} ${response.statusText}`
        );
    }

    return response;
}

async function request<TResponse, TBody = never>(
    endpoint: string,
    method: RequestMethod,
    body?: TBody
): Promise<TResponse> {
    const response = await fetchResource(endpoint, method, body);

    if (response.status === 204) {
        return undefined as TResponse;
    }

    return await response.json() as TResponse;
}

export const getResource = <TResponse>(endpoint: string) =>
    request<TResponse>(endpoint, RequestMethod.GET);

export const getBlobResource = async (endpoint: string): Promise<Blob> => {
    const response = await fetchResource(endpoint, RequestMethod.GET);
    return response.blob();
};

export const postResource = <TResponse, TBody>(endpoint: string, body: TBody) =>
    request<TResponse, TBody>(endpoint, RequestMethod.POST, body);

export const putResource = <TResponse, TBody>(endpoint: string, body: TBody) =>
    request<TResponse, TBody>(endpoint, RequestMethod.PUT, body);

export const deleteResource = (endpoint: string) =>
    request<void>(endpoint, RequestMethod.DELETE);
