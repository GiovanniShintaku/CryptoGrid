import { useParams, useNavigate } from "react-router-dom";
import { useEffect, useState, useMemo } from "react";
import Header from "@components/Header";
import Footer from "@components/Footer";
import CoinScreenPlaceholder from "@components/CoinScreenPlaceholder";
import { getCoinById, getCoinHistory } from "@/api/api";
import TradingChart from "@components/TradingChart";
import type { PricePoint } from "@/api/api";
import type { CoinData } from "@/types/coin";
import "@/styles/global.css";
import "@/styles/CoinScreen.css"; 

export default function CoinScreen() {
  const { id } = useParams<{ id?: string }>();
  const navigate = useNavigate();
  const [coin, setCoin] = useState<CoinData | null>(null);
  const [loading, setLoading] = useState(true);
  const [history, setHistory] = useState<PricePoint[]>([]);
  const[timeframe, setTimeframe] = useState("7");

  const chartData = history;

  useEffect(() => {
      const fetchCoin = async () => {
          if (!id) return;

          try {
              console.log(`📡 Buscando dados para ${id}`);

              // pega a coin la do backend
              const data = await getCoinById(id);
              setCoin(data);

              // pega o historico la do coingecko
              const historyData = await getCoinHistory(id, timeframe);
              setHistory(historyData);


          } catch (error) {
              console.error("Erro ao buscar coin:", error);
              setCoin(null);
          } finally {
              setLoading(false);
          }
      };

    fetchCoin();
  }, [id, timeframe]);

  return (
    <>
      <Header />
      <main className="min-h-screen text-white p-6 flex flex-col items-center wrap">
        {loading ? (
          <p className="mt-32 text-gray-400 animate-pulse">
            Carregando dados...
          </p>
        ) : coin ? (
          <>
            <CoinScreenPlaceholder coin={coin} />
          </>
        ) : (
          <p>Coin não encontrada.</p>

              )}
          <section className="priceChart"> 
             <div className="chartBtnRow">

                 <button className="chartBtn" onClick={() => { setTimeframe("7"); console.log("timeframe: 7d") }}>7D</button>
                 <button className="chartBtn" onClick={() => setTimeframe("30")}>30D</button>
                 <button className="chartBtn" onClick={() => setTimeframe("90")}>90D</button>
                 <button className="chartBtn" onClick={() => setTimeframe("365")}>1Y</button>
             </div>          
             {history.length > 0 && (
             <div className="chartContent">
                 <h2>Histórico de preços</h2>
                 <TradingChart data={chartData} />
             </div>
             )}
          </section>
      </main>
      <Footer />
    </>
  );
}