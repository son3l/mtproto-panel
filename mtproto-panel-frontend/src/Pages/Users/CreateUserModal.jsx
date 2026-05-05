import { Modal, Input, InputNumber, Switch, DatePicker } from "antd";
import { useState } from "react";
import { api } from "../../api";
import "../Styles/modal.css";

export default function CreateUserModal({ open, onClose, onCreated }) {
    const [form, setForm] = useState({
        name: "",
        maxIps: 5,
        expireAt: null,
        isActive: true
    });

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