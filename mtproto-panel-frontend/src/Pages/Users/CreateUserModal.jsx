import { Modal, Input, Space, InputNumber, Switch, DatePicker, Button, message, Tooltip } from "antd";
import { useState } from "react";
import { ReloadOutlined } from "@ant-design/icons";
import { api } from "../../api";
import "../Styles/modal.css";

export default function CreateUserModal({ open, onClose, onCreated }) {
    const [form, setForm] = useState({
        name: "",
        secret: "",
        maxIps: 5,
        expireAt: null,
        isActive: true
    });

    const [loadingSecret, setLoadingSecret] = useState(false);

    const generateSecret = async () => {
        setLoadingSecret(true);

        try {
            const res = await api("/api/users/generate-secret");

            if (!res.ok) {
                message.error("Не удалось сгенерировать секрет");
                return;
            }

            const data = await res.json();

            setForm(prev => ({
                ...prev,
                secret: data.secret
            }));
        } catch {
            message.error("Ошибка генерации");
        } finally {
            setLoadingSecret(false);
        }
    };

    const create = async () => {
        await api("/api/users", {
            method: "POST",
            body: JSON.stringify(form)
        });

        onClose();
        onCreated();
    };

    return (
        <Modal
            open={open}
            onOk={create}
            onCancel={onClose}
            title="Create user"
            width={420}
            className="clean-modal"
            okText="Create"
        >
            <Input
                className="modal-field"
                placeholder="Name"
                value={form.name}
                onChange={(e) =>
                    setForm({ ...form, name: e.target.value })
                }
            />

            <Space.Compact
                style={{ width: "100%" }}
                className="modal-field">
                <Input
                    style={{ width: "calc(100% - 40px)" }}
                    placeholder="Secret"
                    value={form.secret}
                    onChange={(e) =>
                        setForm({ ...form, secret: e.target.value })
                    }
                />

                <Tooltip title="Generate secret">
                    <Button
                        style={{ width: 40 }}
                        icon={<ReloadOutlined />}
                        onClick={generateSecret}
                        loading={loadingSecret}
                    />
                </Tooltip>
            </Space.Compact>

            <InputNumber
                className="modal-field"
                style={{ width: "100%" }}
                value={form.maxIps}
                onChange={(v) =>
                    setForm({ ...form, maxIps: v })
                }
            />

            <DatePicker
                className="modal-field"
                style={{ width: "100%" }}
                onChange={(d) =>
                    setForm({
                        ...form,
                        expireAt: d ? d.toISOString() : null
                    })
                }
            />

            <div style={{ display: "flex", justifyContent: "space-between" }}>
                <span>Active</span>
                <Switch
                    checked={form.isActive}
                    onChange={(v) =>
                        setForm({ ...form, isActive: v })
                    }
                />
            </div>
        </Modal>
    );
}