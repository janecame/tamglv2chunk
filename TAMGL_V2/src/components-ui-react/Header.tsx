type HeaderProps = {
    firstParagraph: string;
    secondParagraph: string;
};
const Header = ({ firstParagraph, secondParagraph }: HeaderProps) => {
    return (
        <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
            <div>
                <h1 className="text-2xl font-bold tracking-tight">
                    {firstParagraph}
                </h1>
                <p className="text-sm text-gray-500">{secondParagraph}</p>
            </div>
        </div>
    );
};

export default Header;
