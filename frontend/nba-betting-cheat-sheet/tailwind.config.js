/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        surface: {
          DEFAULT: '#1a1d26',
          elevated: '#222633',
        },
        background: '#0f1117',
        accent: '#54f63b',
      },
    },
  },
  plugins: [],
};
