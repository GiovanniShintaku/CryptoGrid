import type { CoinData } from "@/types/coin";

export type PricePoint = {
    time: string
    value: number
}

const base = import.meta.env.VITE_API_BASE_URL ?? "/api";
console.log("🌐 Base URL =", base);

async function fetchJson<T>(url: string): Promise<T> {
    try {
        const res = await fetch(url);

        if (!res.ok) {
            const mes = `erro da api ${res.status} aqui ${url}`
            console.error(mes);
            throw new Error(`erro HTTP ${res.status}`);
        }

        return res.json();
    } catch (err) {
        console.error("erro de rede:", err);
        throw err;
    }
}

export async function getCoins(): Promise<CoinData[]> {
    const url = `${base}/PublicData`;
    console.log("📡 Chamando:", url);

    return fetchJson<CoinData[]>(url);
}


export async function getCoinById(id: string): Promise<CoinData> {
    const url = `${base}/PublicData/${id}`;
    console.log("📡 Chamando:", url);

    return fetchJson<CoinData>(url);
}

export async function getCoinHistory(
    id: string,
    days: string
): Promise<PricePoint[]> {

    const url = `${base}/History/${id}/${days}`;
    console.log("📡 Chamando histórico:", url);

    return fetchJson<PricePoint[]>(url); //json via vir direro do backend agr 
}


export async function getMarketCoins() {
    const url = `${base}/Market`;
    console.log("📡 Market:", url);

    return fetchJson(url);
}
