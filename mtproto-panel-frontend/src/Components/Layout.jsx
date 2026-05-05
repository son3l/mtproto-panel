import { Layout } from "antd";
import Sidebar from "./Sidebar.jsx";
import HeaderBar from "./Header.jsx";
import "./Styles/layout.css";

const { Sider, Content } = Layout;

export default function AppLayout({ children }) {
    return (
        <Layout className="app-layout">
            <Sider
                width={220}
                className="app-sider"
                theme="light"
            >
                <div className="app-logo">
                    Admin Panel
                </div>

                <Sidebar />
            </Sider>

            <Layout>
                <HeaderBar />

                <Content className="app-content">
                    {children}
                </Content>
            </Layout>
        </Layout>
    );
}