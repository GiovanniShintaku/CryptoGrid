import { createChart, CrosshairMode, AreaSeries } from "lightweight-charts";
import { useEffect, useRef } from "react";
import "@/styles/TradingChart.css";

type Props = {
    data: { time: number; value: number }[];
};

export default function TradingChart({ data }: Props) {

    const chartContainerRef = useRef<HTMLDivElement>(null);
    const chartRef = useRef<any>(null);
    const seriesRef = useRef<any>(null);
    const tooltipRef = useRef<HTMLDivElement>(null);

    // cria o grafico
    useEffect(() => {

        if (!chartContainerRef.current) return;

        chartRef.current = createChart(chartContainerRef.current, {
            width: chartContainerRef.current.clientWidth,
            height: chartContainerRef.current.clientHeight,

            layout: {
                background: { color: "#0f172a" },
                textColor: "#d1d5db"
            },

            crosshair: {
                mode: CrosshairMode.Normal
            }

        });

        seriesRef.current = chartRef.current.addSeries(AreaSeries, {
            lineColor: "#00e0ff",
            topColor: "rgba(0,224,255,0.4)",
            bottomColor: "rgba(0,224,255,0.05)",
            lineWidth: 2
        });

        return () => chartRef.current.remove();

    }, []);

    // atualiza apenas so os dados do grafico dai é menos pesado
    useEffect(() => {
        if (!seriesRef.current) return;
        if (data.length === 0) return;

        const first = data[0]?.value;
        const last = data[data.length - 1]?.value;
        const positive = last >= first;

        seriesRef.current.setData(data);
        seriesRef.current.applyOptions({
            lineColor: positive ? "#00e0ff" : "#FF2BD1",
            topColor: positive
                ? "rgba(0,224,255,0.4)"
                : "rgba(255,43,209,0.4)",
            bottomColor: positive
                ? "rgba(0,224,255,0.05)"
                : "rgba(255,43,209,0.05)"
        });

    }, [data]);

    return (
        <div className="chartWrapper">

            <div ref={chartContainerRef} className="chartContainer" />

            <div ref={tooltipRef} className="chartTooltip" />

        </div>
    );
}