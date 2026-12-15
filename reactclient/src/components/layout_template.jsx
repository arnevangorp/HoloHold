import styles from './layout_template.module.css';

import logo from '../assets/logo.png';

function Layout({ children, onNewChat }) {
    return (
        <>
            {/* Header */}
            <header className={styles.header}>
                <div className={styles.brand}>
                    <img src={logo} alt="HoloHold logo" className={styles.logo} />
                    <div>
                        <div className={styles.title}>HoloHold-assistent</div>
                        <div className={styles.status}>
                            <span className={styles.dot} /> Online
                        </div>
                    </div>
                </div>

                <div className={styles.actions}>
                    <span className={styles.openInfo}>
                        <i className="bi bi-shop" /> Winkel open tot 18:00
                    </span>
                    <button className={styles.newChat} onClick={onNewChat}>
                        <i className="bi bi-plus-lg" /> Nieuw gesprek
                    </button>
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
