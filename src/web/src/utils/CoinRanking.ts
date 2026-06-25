import type { CoinData } from "@/types/coin";

export function getTopMovers(coins: CoinData[]) {

    const sorted = [...coins].sort(
        (a, b) =>
            b.price_change_percentage_24h -
            a.price_change_percentage_24h
    );

    return {
        gainers: sorted.slice(0, 5),
        losers: sorted.slice(-5).reverse()
    };
}