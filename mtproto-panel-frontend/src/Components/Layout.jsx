import { Layout } from "antd";
import Sidebar from "./Sidebar.jsx";
import HeaderBar from "./Header.jsx";

const { Sider, Content } = Layout;

export default function AppLayout({ children }) {
    return (
        <Layout style={{ minHeight: "100vh" }}>
            <Sider theme="dark">
                <Sidebar />
            </Sider>

            <Layout>
                <HeaderBar />
                <Content style={{ margin: 0, padding: 16, width: "100%" }}>
                    {children}
                </Content>
            </Layout>
        </Layout>
    );
}