import {
    Modal,
    Form,
    Input,
    InputNumber,
    DatePicker,
    Button,
    Space,
    Tooltip,
    message
} from "antd";

import { ReloadOutlined } from "@ant-design/icons";
import { useState } from "react";

import { api } from "../../api";

const GB = 1024 * 1024 * 1024;

export default function CreateUserModal({
    open,
    onClose,
    onCreated
}) {

    const [form] = Form.useForm();

    const [loadingSecret, setLoadingSecret] = useState(false);
    const [loadingCreate, setLoadingCreate] = useState(false);

    const generateSecret = async () => {

        setLoadingSecret(true);

        try {

            const res = await api("/api/users/generate-secret");

            if (!res.ok) {
                message.error("Failed to generate secret");
                return;
            }

            const data = await res.json();

            form.setFieldValue("secret", data.secret);

        } catch {

            message.error("Generation error");

        } finally {

            setLoadingSecret(false);
        }
    };

    const reset = () => {
        form.resetFields();
    };

    const create = async () => {

        try {

            const values = await form.validateFields();

            setLoadingCreate(true);

            const payload = {
                ...values,
                expireAt: values.expireAt
                    ? values.expireAt.toISOString()
                    : null
            };

            const res = await api("/api/users", {
                method: "POST",
                body: JSON.stringify(payload)
            });

            if (!res.ok) {
                message.error("Failed to create user");
                return;
            }

            message.success("User created");

            reset();

            onClose();
            onCreated();

        } finally {
            setLoadingCreate(false);
        }
    };

    return (
        <Modal
            open={open}
            onOk={create}
            onCancel={onClose}
            title="Create user"
            width={420}
            okText="Create"
            confirmLoading={loadingCreate}
            destroyOnHidden
        >

            <Form
                form={form}
                layout="vertical"
                initialValues={{
                    name: "",
                    secret: "",
                    maxIps: 5,
                    expireAt: null,
                    dataQuotaBytes: null
                }}
            >

                <Form.Item
                    label="Username"
                    name="name"
                    rules={[
                        { required: true, message: "Enter username" }
                    ]}
                >
                    <Input placeholder="Username" />
                </Form.Item>

                <Form.Item label="Secret" required>
                    <Space.Compact style={{ width: "100%" }}>

                        <Form.Item
                            name="secret"
                            noStyle
                        >
                            <Input placeholder="Secret" />
                        </Form.Item>

                        <Tooltip title="Generate secret">
                            <Button
                                icon={<ReloadOutlined />}
                                loading={loadingSecret}
                                onClick={generateSecret}
                            />
                        </Tooltip>

                    </Space.Compact>
                </Form.Item>

                <Form.Item
                    label="Max IPs"
                    name="maxIps"
                    rules={[
                        { required: false }
                    ]}
                >
                    <InputNumber
                        style={{ width: "100%" }}
                        min={0}
                    />
                </Form.Item>

                <Form.Item
                    label="Expire At"
                    name="expireAt"
                >
                    <DatePicker
                        style={{ width: "100%" }}
                        showTime={false}
                    />
                </Form.Item>

                <Form.Item
                    label="Data Quota (GB)"
                    name="dataQuotaBytes"
                    getValueProps={(value) => ({
                        value: value != null
                            ? value / GB
                            : null
                    })}
                    getValueFromEvent={(v) =>
                        v == null
                            ? null
                            : Math.round(v * GB)
                    }
                >
                    <InputNumber
                        style={{ width: "100%" }}
                        min={0}
                        placeholder="Unlimited"
                    />
                </Form.Item>

            </Form>

        </Modal>
    );
}