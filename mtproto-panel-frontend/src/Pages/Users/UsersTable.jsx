import { Table, Button, Space, Popconfirm, message, Tag, Tooltip } from "antd";
import {
    EditOutlined,
    DeleteOutlined,
    CopyOutlined
} from "@ant-design/icons";

export default function UsersTable({ users, onDelete, onEdit, loading }) {

    const copyLink = async (link) => {
        try {
            await navigator.clipboard.writeText(link);

            message.success("TLS link copied");
        } catch (e) {
            console.log(e);
            message.error("Failed to copy link");
        }
    };

    const formatBytes = (bytes) => {
        if (bytes == null)
            return "∞";

        const sizes = ["B", "KB", "MB", "GB", "TB"];

        if (bytes === 0)
            return "0 B";

        const i = Math.floor(Math.log(bytes) / Math.log(1024));

        return `${(bytes / Math.pow(1024, i)).toFixed(2)} ${sizes[i]}`;
    };

    return (
        <Table
            loading={loading}
            dataSource={users}
            rowKey="id"
            pagination={{ pageSize: 10 }}
            tableLayout="fixed"
            columns={[
                {
                    title: "Name",
                    dataIndex: "name",
                    width: 180,
                    ellipsis: true
                },

                {
                    title: "Max IPs",
                    dataIndex: "maxIps",
                    width: 110,
                    render: (v) => (
                        v === 0
                            ? <Tag color="green">∞</Tag>
                            : v
                    )
                },

                {
                    title: "Sessions",
                    dataIndex: "activeSessions",
                    width: 110,
                    render: (v) => {

                        let color = "green";

                        if (v > 10)
                            color = "orange";

                        if (v > 25)
                            color = "red";

                        return (
                            <Tag color={color}>
                                {v}
                            </Tag>
                        );
                    }
                },
                {
                    title: "Active IPs",
                    dataIndex: "activeUniqueIps",
                    width: 120,
                    render: (v, u) => {

                        const unlimited = u.maxIps === 0;

                        return (
                            <Tag
                                color={
                                    unlimited
                                        ? "green"
                                        : v > u.maxIps
                                            ? "red"
                                            : "green"
                                }
                            >
                                {v}
                            </Tag>
                        );
                    }
                },
                {
                    title: "Quota",
                    dataIndex: "dataQuotaBytes",
                    width: 140,
                    render: (v) => formatBytes(v)
                },

                {
                    title: "Expire",
                    dataIndex: "expireAt",
                    width: 140,
                    render: (value) => {

                        if (!value)
                            return <Tag color="green">Never</Tag>;

                        const expireDate = new Date(value);
                        const now = new Date();

                        const diffMs = expireDate - now;

                        if (diffMs <= 0)
                            return <Tag color="red">Expired</Tag>;

                        const diffDays = Math.floor(diffMs / (1000 * 60 * 60 * 24));
                        const diffHours = Math.floor(diffMs / (1000 * 60 * 60));

                        let text;

                        if (diffDays > 0)
                            text = `${diffDays} day${diffDays > 1 ? "s" : ""}`;
                        else
                            text = `${diffHours} hour${diffHours > 1 ? "s" : ""}`;

                        return (
                            <Tooltip title={expireDate.toLocaleString()}>
                                <Tag color="blue" style={{ cursor: "pointer" }}>
                                    {text}
                                </Tag>
                            </Tooltip>
                        );
                    }
                },

                {
                    title: "Actions",
                    width: 120,
                    render: (_, u) => (
                        <Space>
                            <Button
                                type="text"
                                icon={<CopyOutlined />}
                                onClick={() => copyLink(u.tlsLink)}
                            />

                            <Button
                                type="text"
                                icon={<EditOutlined />}
                                onClick={() => onEdit(u)}
                            />

                            <Popconfirm
                                title="Delete user"
                                description="Are you sure you want to delete this user?"
                                okText="Delete"
                                cancelText="Cancel"
                                okButtonProps={{ danger: true }}
                                onConfirm={() => onDelete(u.name)}
                            >
                                <Button
                                    type="text"
                                    danger
                                    icon={<DeleteOutlined />}
                                />
                            </Popconfirm>
                        </Space>
                    )
                }
            ]}
        />
    );
}