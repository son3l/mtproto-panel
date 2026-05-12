import { useEffect, useState, useRef } from "react";
import { Button, Card } from "antd";
import { api } from "../../api";
import "../Styles/Users.css";
import UsersTable from "./UsersTable";
import CreateUserModal from "./CreateUserModal";
import EditUserModal from "./EditUserModal";
import {
    ReloadOutlined
} from "@ant-design/icons";
export default function UsersPage() {
    const [users, setUsers] = useState([]);

    const [createOpen, setCreateOpen] = useState(false);
    const [editOpen, setEditOpen] = useState(false);
    const [editingUser, setEditingUser] = useState(null);
    const [loading, setLoading] = useState(false);

    const load = async () => {
        setLoading(true);
        try {
            const res = await api("/api/users");
            if (res.status === 204) {
                setUsers([]);
                return;
            }
            const data = await res.json();
            setUsers(data);
        } finally {
            setLoading(false);
        }
    };
    const didLoad = useRef(false);

    useEffect(() => {
        if (didLoad.current) return;
        didLoad.current = true;

        load();
    }, []);

    const remove = async (id) => {
        await api(`/api/users/${id}`, { method: "DELETE" });
        load();
    };

    const openEdit = (user) => {
        setEditingUser(user);
        setEditOpen(true);
    };

    return (
        <div className="users-page">

            <div className="users-header">

                <h2 style={{ margin: 0, color: "#1f2937" }}>
                    Users
                </h2>

                <div
                    style={{
                        display: "flex",
                        gap: 10
                    }}>

                    <Button
                        type="primary"
                        ghost
                        className="users-add-btn"
                        icon={<ReloadOutlined />}
                        onClick={load}
                        loading={loading}>
                        Refresh
                    </Button>

                    <Button
                        type="primary"
                        className="users-add-btn"
                        onClick={() => setCreateOpen(true)}
                    >
                        Add user
                    </Button>

                </div>

            </div>

            <Card className="users-card" variant="borderless">
                <UsersTable
                    loading={loading}
                    users={users}
                    onDelete={remove}
                    onEdit={openEdit}
                />
            </Card>

            <CreateUserModal
                open={createOpen}
                onClose={() => setCreateOpen(false)}
                onCreated={load}
            />

            <EditUserModal
                open={editOpen}
                user={editingUser}
                onClose={() => setEditOpen(false)}
                onUpdated={load}
            />
        </div>
    );
}