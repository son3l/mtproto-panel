export function DashboardSection({
    title,
    extra,
    children
}) {

    return (
        <div className="dashboard-section">

            <div className="dashboard-section-header">

                <div className="dashboard-section-title">
                    {title}
                </div>

                {extra && (
                    <div>
                        {extra}
                    </div>
                )}

            </div>

            {children}

        </div>
    );
}