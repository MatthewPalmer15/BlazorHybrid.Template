/** @type {import('tailwindcss').Config} */
module.exports = {
    darkMode: 'class',
    purge: ['../Components/**/*.{razor,cshtml}'],
    content: ['../Components/**/*.{razor,cshtml}'],
    theme: {},
    plugins: [
        require('@tailwindcss/forms'),
        require('@tailwindcss/typography'),
        require('@tailwindcss/aspect-ratio'),
        require('preline/plugin'),
    ],
}

