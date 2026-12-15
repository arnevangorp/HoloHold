import styles from './layout_template.module.css';

import logo from '../assets/logo.png';

// Quick buttons in the header: each one sends a question to the bot
const quickActions = [
    { icon: 'bi-search', label: 'Zoek kaart', message: 'Ik wil een kaart zoeken' },
    { icon: 'bi-bookmark-star', label: 'Mijn reservaties', message: 'Toon mijn reservaties' },
    { icon: 'bi-collection', label: 'Sets', message: 'Welke sets hebben jullie in voorraad?' }
];

function Layout({ children, onNewChat, onSend, busy }) {
    return (
        <>
            {/* Header: full width, logo left and quick buttons right */}
            <header className={styles.header}>
                <div className={styles.inner}>
                    <div className={styles.brand}>
                        <img src={logo} alt="HoloHold logo" className={styles.logo} />
                        <div>
                            <div className={styles.title}>
                                HoloHold <span className={styles.titleLight}>assistent</span>
                            </div>
                            <div className={styles.subtitle}>
                                <span className={styles.status}>
                                    <span className={styles.dot} /> Online
                                </span>
                                <span className={styles.tagline}>· Pokémon-kaarten reserveren</span>
                            </div>
                        </div>
                    </div>

                    <nav className={styles.actions} aria-label="Snelknoppen">
                        {quickActions.map((action) => (
                            <button
                                key={action.label}
                                className={styles.quick}
                                onClick={() => onSend?.(action.message)}
                                disabled={busy}
                                title={action.label}
                            >
                                <i className={`bi ${action.icon}`} />
                                <span className={styles.quickLabel}>{action.label}</span>
                            </button>
                        ))}

                        <button
                            className={styles.newChat}
                            onClick={onNewChat}
                            title="Nieuw gesprek"
                            aria-label="Nieuw gesprek"
                        >
                            <i className="bi bi-arrow-counterclockwise" />
                        </button>
                    </nav>
                </div>
            </header>

            {/* Main Content */}
            <main role="main" className={styles.main}>
                {children}
            </main>
        </>
    );
};

export default Layout;
