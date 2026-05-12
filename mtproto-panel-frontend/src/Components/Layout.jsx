import { Layout } from "antd";
import { Outlet } from "react-router-dom";

import Sidebar from "./Sidebar.jsx";
import HeaderBar from "./Header.jsx";

import "./Styles/layout.css";

const { Sider, Content } = Layout;

export default function AppLayout() {
    return (
        <Layout className="app-layout">

            <Sider
                width={240}
                className="app-sider"
                theme="light"
                collapsible
            >
                <div className="app-logo">
                    Telemt Panel
                </div>

                <Sidebar />

            </Sider>

            <Layout className="app-main">

                <HeaderBar />

                <Content className="app-content">
                    <Outlet />
                </Content>

            </Layout>

        </Layout>
    );
}