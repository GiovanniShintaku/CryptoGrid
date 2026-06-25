import PriceChart from "@components/PriceChart";
import { useEffect, useState } from "react";
import type { PricePoint } from "@/api/api"; 
import type { CoinData } from "@/types/coin";
import "@/styles/CoinScreen.css";
import "@/styles/global.css";

interface Props {
  coin: CoinData;
}

export default function CoinScreenPlaceholder({ coin }: Props) {
  return (
   <>
   <section
      className="coinContainer"
    >
     
          <div className="coinHeader">
              <img src={coin.image} className="coinImage" />

              <div className="coinName">
                  <h1>{coin.name}</h1>
                  <span>{coin.symbol?.toUpperCase()}</span>
              </div>
          </div>


          <div className="price">
              ${coin.current_price?.toLocaleString()}
          </div>


          <div className="coinStats">

              <div className="stat">
                  <span>24h Change</span>
                  <p className={
                      coin.price_change_percentage_24h >= 0
                          ? "text-accent"
                          : "text-accent-pink"
                  }>
                      {coin.price_change_percentage_24h?.toFixed(2)}%
                  </p>
              </div>

              <div className="stat">
                  <span>Market Cap</span>
                  <p>
                      ${coin.market_cap?.toLocaleString()}
                  </p>
              </div>

              <div className="stat">
                  <span>Volume</span>
                  <p>
                      {coin.total_volume
                          ? `$${coin.total_volume.toLocaleString()}`
                          : "No data"}
                  </p>
              </div>

              <div className="stat">
                  <span>Rank</span>
                  <p>#{coin.market_cap_rank}</p>
              </div>

          </div>
    </section>
    </>
  );
}