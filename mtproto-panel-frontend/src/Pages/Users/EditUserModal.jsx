import { Modal, InputNumber, Switch, DatePicker } from "antd";
import { useState } from "react";
import { api } from "../../api";
import dayjs from "dayjs";
import "../Styles/modal.css";
export default function EditUserModal({ open, onClose, user, onUpdated }) {
    const [form, setForm] = useState(() => ({
        maxIps: user?.maxIps ?? 5,
        isActive: user?.isActive ?? true,
        expireAt: user?.expireAt ?? null
    }));

    const update = async () => {
        await api(`/api/users/${user.id}`, {
            method: "PUT",
            body: JSON.stringify(form)
        });

        onClose();
        onUpdated();
    };

    return (
        <Modal
            open={open}
            onOk={update}
            onCancel={onClose}
            title="Edit user"
            width={420}
            className="clean-modal"
            okText="Save"
        >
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
                value={form.expireAt ? dayjs(form.expireAt) : null}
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