import { useEffect, useRef, useState } from "react";
import { Spin, Tag, Button, Space } from "antd";
import { ReloadOutlined } from "@ant-design/icons";

import { api } from "../../api";
import { formatDuration, formatDateFromEpoch } from "../../formatDuration";
import { MetricCard } from "./MetricCard";
import { DashboardSection } from "./DashboardSection";

import "./dashboard.css";

export default function UpstreamDashboard() {

    const [loading, setLoading] = useState(true);

    const [summary, setSummary] = useState(null);
    const [upstreams, setUpstreams] = useState(null);
    const [systemInfo, setSystemInfo] = useState(null);
    const [mePoolState, setMePool] = useState(null);

    const didLoad = useRef(false);

    const load = async () => {

        setLoading(true);

        try {

            const [s1, s2, s3, s4] = await Promise.all([
                api("/api/proxydata/summary"),
                api("/api/proxydata/upstreams"),
                api("/api/proxydata/system-info"),
                api("/api/proxydata/me-pool-state")
            ]);

            setSummary(s1.ok ? await s1.json() : null);
            setUpstreams(s2.ok ? await s2.json() : null);
            setSystemInfo(s3.ok ? await s3.json() : null);
            setMePool(s4.ok ? await s4.json() : null);

        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {

        if (didLoad.current) {
            return;
        }

        didLoad.current = true;

        load();

    }, []);

    if (loading) {
        return (
            <div className="dashboard-loading">
                <Spin size="large" />
            </div>
        );
    }

    const zero = upstreams?.zero;
    const upsSummary = upstreams?.summary;

    return (
        <div className="dashboard">
            <div style={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center",
                marginBottom: 12
            }}>

                <h2 style={{ margin: 0 }}>
                    Dashboard
                </h2>

                <Space>

                    <Button
                        icon={<ReloadOutlined />}
                        onClick={load}
                        loading={loading}
                    >
                        Refresh
                    </Button>

                </Space>

            </div>
            {/* TOP GRID */}

            <div className="dashboard-grid dashboard-grid-top">

                {/* SYSTEM */}

                <DashboardSection title="SYSTEM">

                    <div className="metrics-grid">

                        <MetricCard
                            title="Version"
                            value={systemInfo?.version}
                        />

                        <MetricCard
                            title="Uptime"
                            value={formatDuration(systemInfo?.uptime_seconds)}
                        />

                        <MetricCard
                            title="Reloads"
                            value={systemInfo?.reload_count}
                        />

                        <MetricCard
                            title="Config"
                            value={systemInfo?.config_hash?.slice(0, 8)}
                        />

                    </div>

                </DashboardSection>

                {/* SUMMARY */}

                <DashboardSection title="TRAFFIC">

                    <div className="metrics-grid">

                        <MetricCard
                            title="Connections"
                            value={summary?.connections_total}
                        />

                        <MetricCard
                            title="Bad"
                            value={summary?.connections_bad_total}
                            status="error"
                        />

                        <MetricCard
                            title="Timeouts"
                            value={summary?.handshake_timeouts_total}
                            status="warning"
                        />

                        <MetricCard
                            title="Users"
                            value={summary?.configured_users}
                        />

                    </div>

                </DashboardSection>

            </div>

            {/* UPSTREAMS */}

            <DashboardSection
                title="UPSTREAMS"
                extra={
                    <Tag color={upstreams?.enabled ? "green" : "red"}>
                        {upstreams?.enabled ? "ENABLED" : "DISABLED"}
                    </Tag>
                }
            >

                <div className="metrics-grid">

                    <MetricCard
                        title="Configured"
                        value={upsSummary?.configured_total}
                    />

                    <MetricCard
                        title="Healthy"
                        value={upsSummary?.healthy_total}
                        status="success"
                    />

                    <MetricCard
                        title="Unhealthy"
                        value={upsSummary?.unhealthy_total}
                        status="error"
                    />

                    <MetricCard
                        title="Direct"
                        value={upsSummary?.direct_total}
                    />

                    <MetricCard
                        title="SOCKS4"
                        value={upsSummary?.socks4_total}
                    />

                    <MetricCard
                        title="SOCKS5"
                        value={upsSummary?.socks5_total}
                    />

                    <MetricCard
                        title="Shadowsocks"
                        value={upsSummary?.shadowsocks_total}
                    />

                    <MetricCard
                        title="Updated"
                        value={formatDateFromEpoch(upstreams?.generated_at_epoch_secs)}
                    />

                </div>

            </DashboardSection>

            {/* LOWER GRID */}

            <div className="dashboard-grid dashboard-grid-bottom">

                {/* ZERO */}

                <DashboardSection title="ZERO LAYER">

                    <div className="metrics-grid">

                        <MetricCard
                            title="Attempts"
                            value={zero?.connect_attempt_total}
                        />

                        <MetricCard
                            title="Success"
                            value={zero?.connect_success_total}
                            status="success"
                        />

                        <MetricCard
                            title="Fail"
                            value={zero?.connect_fail_total}
                            status="error"
                        />

                        <MetricCard
                            title="Hard Errors"
                            value={zero?.connect_failfast_hard_error_total}
                            status="error"
                        />

                    </div>

                </DashboardSection>

                {/* ME POOL */}

                <DashboardSection
                    title="ME POOL"
                    extra={
                        <div style={{ display: "flex", gap: 8 }}>

                            <Tag
                                color={
                                    mePoolState?.hardswap?.enabled
                                        ? "green"
                                        : "default"
                                }
                            >
                                HARD SWAP
                            </Tag>

                            {mePoolState?.hardswap?.pending && (
                                <Tag color="orange">
                                    PENDING
                                </Tag>
                            )}

                        </div>
                    }
                >

                    <div className="metrics-grid">

                        <MetricCard
                            title="Active Gen"
                            value={mePoolState?.generations?.active_generation}
                        />

                        <MetricCard
                            title="Warm Gen"
                            value={mePoolState?.generations?.warm_generation}
                        />

                        <MetricCard
                            title="Writers"
                            value={mePoolState?.writers?.total}
                        />

                        <MetricCard
                            title="Alive"
                            value={mePoolState?.writers?.alive_non_draining}
                            status="success"
                        />

                        <MetricCard
                            title="Degraded"
                            value={mePoolState?.writers?.degraded}
                            status="warning"
                        />

                        <MetricCard
                            title="Draining"
                            value={mePoolState?.writers?.draining}
                            status="error"
                        />

                        <MetricCard
                            title="Healthy"
                            value={mePoolState?.writers?.health?.healthy}
                            status="success"
                        />

                        <MetricCard
                            title="Inflight EP"
                            value={mePoolState?.refill?.inflight_endpoints_total}
                        />

                    </div>

                </DashboardSection>

            </div>

        </div>
    );
}