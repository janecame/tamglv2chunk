interface HeaderLayoutProps {
    children: React.ReactNode;
}

const HeaderLayout = ({ children }: HeaderLayoutProps) => {
    return (
        <div className="min-h-screen p-4 md:p-8">
            <div className="mx-auto  space-y-6">{children}</div>
        </div>
    );
};

export default HeaderLayout;
