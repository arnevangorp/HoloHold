// Small Poké Ball drawn in SVG, used as logo and bot avatar
function PokeBall({ size = 32, spinning = false }) {
    return (
        <svg
            width={size}
            height={size}
            viewBox="0 0 64 64"
            style={spinning ? { animation: 'hh-spin 1s linear infinite', transformOrigin: '50% 50%' } : undefined}
            aria-hidden="true"
        >
            <circle cx="32" cy="32" r="30" fill="#fff" stroke="#1a1f33" strokeWidth="4" />
            <path d="M2 32a30 30 0 0 1 60 0z" fill="#ee1515" stroke="#1a1f33" strokeWidth="4" />
            <rect x="2" y="29" width="60" height="6" fill="#1a1f33" />
            <circle cx="32" cy="32" r="9" fill="#fff" stroke="#1a1f33" strokeWidth="4" />
            <circle cx="32" cy="32" r="4" fill="#fff" stroke="#1a1f33" strokeWidth="2" />
            <style>{`@keyframes hh-spin { to { transform: rotate(360deg); } }`}</style>
        </svg>
    );
}

export default PokeBall;
