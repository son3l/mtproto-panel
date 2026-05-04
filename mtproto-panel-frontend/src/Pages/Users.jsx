import { useEffect, useState } from "react";
import { Table, Button, Modal, Input, Switch, DatePicker, InputNumber } from "antd";
import { api } from "../api.js";

export default function Users() {
    const [users, setUsers] = useState([]);
    const [open, setOpen] = useState(false);
    const [form, setForm] = useState({
        name: "",
        maxIps: 5,
        expireAt: null,
        isActive: true
    });
  const load = async () => {
    const res = await api("/api/users");
    if (res.status === 204) {
          setUsers([]);
          return;
    }
    const data = await res.json();
    setUsers(data);
  };

  useEffect(() => {
      (async () => load())();
  }, []);

  const remove = async (id) => {
    await api(`/api/users/${id}`, { method: "DELETE" });
    load();
  };

    const create = async () => {
        await api("/api/users", {
            method: "POST",
            body: JSON.stringify({
                name: form.name,
                maxIps: form.maxIps,
                expireAt: form.expireAt,
                isActive: form.isActive
            })
        });
        setOpen(false);
        setForm({ name: "", maxIps: 5, expireAt: null, isActive: true });
        load();
  };

    return (
        <div>
            <Button type="primary" onClick={() => setOpen(true)}>
                Add user
            </Button>

            <Table
                style={{ marginTop: 20 }}
                dataSource={users}
                rowKey="id"
                columns={[
                    { title: "ID", dataIndex: "id" },
                    { title: "Name", dataIndex: "name" },
                    { title: "Secret", dataIndex: "secret" },
                    { title: "Max IPs", dataIndex: "maxIps" },
                    {
                        title: "Expire",
                        dataIndex: "expireAt",
                        render: (v) => v ? new Date(v).toLocaleString() : "∞"
                    },
                    {
                        title: "Active",
                        dataIndex: "isActive",
                        render: (v) => v ? "Yes" : "No"
                    },
                    {
                        title: "Actions",
                        render: (_, u) => (
                            <Button danger onClick={() => remove(u.id)}>
                                Delete
                            </Button>
                        )
                    }
                ]}
            />

            <Modal
                title="Create user"
                open={open}
                onOk={create}
                onCancel={() => setOpen(false)}
            >
                <Input
                    placeholder="Name"
                    value={form.name}
                    onChange={(e) => setForm({ ...form, name: e.target.value })}
                />

                <InputNumber
                    style={{ width: "100%", marginTop: 10 }}
                    min={1}
                    value={form.maxIps}
                    onChange={(v) => setForm({ ...form, maxIps: v })}
                />

                <DatePicker
                    style={{ width: "100%", marginTop: 10 }}
                    showTime
                    onChange={(date) =>
                        setForm({
                            ...form,
                            expireAt: date ? date.toISOString() : null
                        })
                    }
                />
                <div style={{ marginTop: 12 }}>
                <label style={{ display: "flex", alignItems: "center", gap: 10 }}>
                    Active:
                    <Switch
                        checked={form.isActive}
                        onChange={(v) => setForm({ ...form, isActive: v })}
                    />
                    </label>
                </div>
            </Modal>
        </div>
    );
}