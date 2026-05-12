import {
    Modal,
    Form,
    InputNumber,
    DatePicker,
} from "antd";

import { api } from "../../api";
import dayjs from "dayjs";

export default function EditUserModal({
    open,
    onClose,
    user,
    onUpdated
}) {

    const [form] = Form.useForm();

    const GB = 1024 * 1024 * 1024;

    const update = async () => {

        const values = await form.validateFields();

        await api(`/api/users/${user.name}`, {
            method: "PUT",
            body: JSON.stringify({
                ...values,
                expireAt: values.expireAt
                    ? values.expireAt.toISOString()
                    : null
            })
        });

        onClose();
        onUpdated();
    };

    return (
        <Modal
            open={open}
            onOk={update}
            onCancel={onClose}
            title={`Edit user: ${user?.name}`}
            width={420}
            okText="Save"
            destroyOnHidden
        >
            <Form
                form={form}
                layout="vertical"
                initialValues={{
                    maxIps: user?.maxIps ?? 0,
                    expireAt: user?.expireAt
                        ? dayjs(user.expireAt)
                        : null,
                    dataQuotaBytes: user?.dataQuotaBytes ?? null
                }}
            >

                <Form.Item
                    label="Max IPs"
                    name="maxIps"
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
                    name="dataQuotaGB"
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