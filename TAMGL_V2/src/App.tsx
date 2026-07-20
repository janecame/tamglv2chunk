import { TooltipProvider } from "./components/ui/tooltip";
import Page from "./views/dashboard/page";

const App = () => {
    return (
        <>
            <TooltipProvider>
                <Page />
            </TooltipProvider>
        </>
    );
};

export default App;
