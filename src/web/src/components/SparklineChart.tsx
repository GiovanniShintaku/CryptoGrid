import { LineChart, Line, ResponsiveContainer } from "recharts";

type Point = {
    price: number;
};

type Props = {
    data: Point[];
    positive: boolean;
};

export default function SparklineChart({ data, positive }: Props) {

    const color = positive ? "#22c55e" : "#ef4444";

    return (
        <ResponsiveContainer width={100} height={40}>
            <LineChart data={data}>
                <Line
                    type="monotone"
                    dataKey="price"
                    stroke={color}
                    strokeWidth={2}
                    dot={false}
                    isAnimationActive={false}
                />
            </LineChart>
        </ResponsiveContainer>
    );
}