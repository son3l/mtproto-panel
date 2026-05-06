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
    if (!user) return null;
    return (
        <Modal
            open={open}
            onOk={update}
            onCancel={onClose}
            title={`Edit user: ${user.id}`}
            width={420}
            okText="Save"
            destroyOnHidden={true}
        >
            <div className="modal-content" style={{ display: 'flex', flexDirection: 'column', gap: '15px' }}>
                <InputNumber
                    style={{ width: "100%" }}
                    value={form.maxIps}
                    placeholder="Max IPs"
                    onChange={(v) => setForm(prev => ({ ...prev, maxIps: v }))}
                />

                <DatePicker
                    style={{ width: "100%" }}
                    value={form.expireAt ? dayjs(form.expireAt) : null}
                    onChange={(d) => setForm(prev => ({
                        ...prev,
                        expireAt: d ? d.toISOString() : null
                    }))}
                />

                <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
                    <span>Active Status</span>
                    <Switch
                        checked={form.isActive}
                        onChange={(v) => setForm(prev => ({ ...prev, isActive: v }))}
                    />
                </div>
            </div>
        </Modal>
    );
}