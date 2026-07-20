const NotFound = () => {
    return (
        <div className="min-h-screen bg-gray-50 flex flex-col justify-center items-center px-6 py-12">
            <div className="text-center">
                {/* Error Code */}
                <p className="text-base font-semibold text-indigo-600">404</p>

                {/* Heading */}
                <h1 className="mt-4 text-3xl font-bold tracking-tight text-gray-900 sm:text-5xl">
                    Page not found
                </h1>

                {/* Description */}
                <p className="mt-6 text-base leading-7 text-gray-600 max-w-md mx-auto">
                    Sorry, we couldn’t find the page you’re looking for. Check
                    the URL or head back to our homepage.
                </p>

                {/* Action Buttons */}
                <div className="mt-10 flex flex-col sm:flex-row items-center justify-center gap-4">
                    <a
                        href="/"
                        className="w-full sm:w-auto rounded-md bg-indigo-600 px-6 py-3 text-sm font-semibold text-white shadow-sm hover:bg-indigo-500  focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600 transition-colors"
                    >
                        Go back home
                    </a>
                    <a
                        href="/support"
                        className="text-sm font-semibold text-gray-900 hover:text-indigo-600 transition-colors"
                    >
                        Contact support <span aria-hidden="true">&rarr;</span>
                    </a>
                </div>
            </div>

            {/* Optional: Simple Illustration or SVG Placeholder */}
            <div className="mt-16 w-full max-w-sm opacity-20">
                <svg
                    viewBox="0 0 200 200"
                    xmlns="http://www.w3.org/2000/svg"
                    className="w-full h-auto"
                >
                    <path
                        fill="#4F46E5"
                        d="M44.7,-76.4C58.8,-69.2,71.8,-59.1,79.6,-45.8C87.4,-32.5,90,-16.3,88.5,-0.9C86.9,14.5,81.2,29,72.4,41.4C63.6,53.8,51.7,64.1,38.1,71.5C24.5,78.9,9.2,83.4,-5.2,82.4C-19.6,81.4,-33.2,74.9,-45.1,66.1C57.1,57.3,-67.4,46.2,-73.9,33C-80.4,19.8,-83.1,4.5,-80.7,-9.9C-78.3,-24.3,-70.8,-37.8,-60.1,-48C-49.4,-58.2,-35.5,-65.1,-21.8,-72.5C-8.1,-79.9,5.4,-87.8,20.2,-86.7C35,-85.6,44.7,-76.4,44.7,-76.4Z"
                        transform="translate(100 100)"
                    />
                </svg>
            </div>
        </div>
    );
};

export default NotFound;
