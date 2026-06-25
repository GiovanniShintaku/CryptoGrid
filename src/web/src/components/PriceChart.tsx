import {
    LineChart,
    Line,
    XAxis,
    YAxis,
    Tooltip,
    ResponsiveContainer,
    CartesianGrid
} from "recharts";
import "@/styles/global.css";

type PricePoint = {
    date: string
    price: number
}

type Props = {
    data: PricePoint[]
}

export default function PriceChart({ data }: Props) {

    if (!data || data.length === 0) return null;

    const firstPrice = data[0].price;
    const lastPrice = data[data.length - 1].price;

    const positive = lastPrice >= firstPrice;

    const lineColor = positive ? "#00e0ff" : "#FF2BD1";

    return (
        <div style={{ width: "100%", height: 400 }}>

            <ResponsiveContainer>

                <LineChart data={data}>

                    <CartesianGrid strokeDasharray="3 3" stroke="#333" />

                    <XAxis
                        dataKey="date"
                        stroke="#aaa"
                    />

                    <YAxis
                        stroke="#aaa"
                        domain={["auto", "auto"]}
                        tickFormatter={(value) => `$${value}`}
                    />

                    <Tooltip
                        contentStyle={{
                            backgroundColor: "#111",
                            border: "1px solid #333"
                        }}
                        formatter={(value) => {
                            const price = typeof value === "number"
                                ? value
                                : Number(value ?? 0)

                            return [
                                `$${price.toLocaleString(undefined, { maximumFractionDigits: 2 })}`,
                                "Price"
                            ]
                        }}
                    />

                    <Line
                        type="monotone"
                        dataKey="price"
                        stroke={lineColor}
                        strokeWidth={3}
                        dot={false}
                        isAnimationActive={true}
                        animationDuration={800}
                    />

                </LineChart>

            </ResponsiveContainer>

        </div>
    );
}