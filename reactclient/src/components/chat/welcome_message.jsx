import styles from './welcome_message.module.css';

import PokeBall from '../poke_ball';

function WelcomeMessage({ onSend }) {
    return (
        <div className={styles.row}>
            <div className={styles.avatar}>
                <PokeBall size={26} />
            </div>

            <div className={styles.card}>
                <div className={styles.banner}>
                    <span className={styles.kicker}>Gotta reserve 'em all!</span>
                    <h2 className={styles.title}>Welkom bij HoloHold</h2>
                </div>

                <div className={styles.body}>
                    <p>
                        Zoek kaarten op naam, set of conditie, bekijk prijs en voorraad,
                        en reserveer om af te halen in de winkel.
                    </p>

                    <div className={styles.buttons}>
                        <button className={styles.primary} onClick={() => onSend('Ik wil een kaart zoeken')}>
                            <i className="bi bi-search" /> Zoek een kaart
                        </button>
                        <button className={styles.secondary} onClick={() => onSend('Toon mijn reservaties')}>
                            <i className="bi bi-bookmark-star" /> Mijn reservaties
                        </button>
                        <button className={styles.secondary} onClick={() => onSend('Welke sets hebben jullie in voorraad?')}>
                            <i className="bi bi-collection" /> Sets in voorraad
                        </button>
                    </div>
                </div>
            </div>
        </div>
    );
}

export default WelcomeMessage;
