export function MetricCard({
    title,
    value,
    status = "default",
    subtitle
}) {
    const statusClass = {
        success: "metric-success",
        warning: "metric-warning",
        error: "metric-error",
        default: ""
    };

    return (
        <div className="metric-card">

            <div className="metric-title">
                {title}
            </div>

            <div className={`metric-value ${statusClass[status]}`}>
                {value ?? "-"}
            </div>

            {subtitle && (
                <div className="metric-subtitle">
                    {subtitle}
                </div>
            )}

        </div>
    );
}