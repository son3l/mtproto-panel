import { Table, Button, Space, Popconfirm, message } from "antd";
import { EditOutlined, DeleteOutlined, LinkOutlined } from "@ant-design/icons";
import { api } from "../../api"; 
export default function UsersTable({ users, onDelete, onEdit }) {
    const getUrl = async (username) => {
        try {
            const res = await api(`/api/users/get-url/${username}`);

            if (!res.ok) {
                message.error("Failed to get URL");
                return;
            }

            const data = await res.json();

            await navigator.clipboard.writeText(data.link);

            message.success("URL copied to clipboard");
        } catch (e) {
            message.error("Error getting URL");
            console.log(e);
        }
    };

    return (
        <Table
            dataSource={users}
            rowKey="id"
            pagination={{ pageSize: 10 }}
            columns={[
                { title: "ID", dataIndex: "id", width: 80 },
                { title: "Name", dataIndex: "name" },
                { title: "Secret", dataIndex: "secret" },
                { title: "Max IPs", dataIndex: "maxIps", width: 100 },
                {
                    title: "Expire",
                    dataIndex: "expireAt",
                    render: (v) => v ? new Date(v).toLocaleString() : "∞"
                },
                {
                    title: "Active",
                    dataIndex: "isActive",
                    width: 100,
                    render: (v) => (
                        <span style={{ color: v ? "#16a34a" : "#dc2626" }}>
                            {v ? "Active" : "Disabled"}
                        </span>
                    )
                },
                {
                    title: "Actions",
                    width: 120,
                    render: (_, u) => (
                        <Space>
                            <Button
                                type="text"
                                icon={<LinkOutlined />}
                                onClick={() => getUrl(u.name)}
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
                                onConfirm={() => onDelete(u.id)}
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