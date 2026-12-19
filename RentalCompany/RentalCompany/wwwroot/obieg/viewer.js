// Jeden kontekst WebGL dla wszystkich modeli. Katalog pobiera Three.js dopiero po otwarciu podglądu.
let scene;
const canvas = document.createElement('canvas');
canvas.tabIndex = 0;
canvas.setAttribute('role', 'img');
canvas.setAttribute('aria-label', 'Model 3D. Przeciągnij lub obróć strzałkami.');
const motion = matchMedia('(prefers-reduced-motion: reduce)');

class ObiegViewer extends HTMLElement {
    connectedCallback() {
        // Blazor wstawia element nadrzędny przed jego zawartością.
        // W katalogu dialogu szukamy dopiero po kliknięciu.
        if (this.classList.contains('studio')) {
            this.start();
            return;
        }
        this.onclick = event => {
            if (!event.target.closest('.preview')) return;
            const dialog = this.querySelector('dialog');
            dialog.onclose = () => this.stop();
            dialog.showModal();
            this.start();
        };
    }

    disconnectedCallback() { this.stop(); }

    stop() {
        this.events?.abort();
        this.resize?.disconnect();
        cancelAnimationFrame(this.frame);
        if (this.contains(canvas)) {
            canvas.onpointerdown = canvas.onpointermove = canvas.onkeydown = null;
            canvas.remove();
        }
    }

    async start() {
        this.stop();
        const stage = this.querySelector('.turntable');
        const image = stage.querySelector('img');
        const toggle = this.querySelector('.spin');
        toggle.hidden = true;
        image.hidden = false;
        this.events = new AbortController();
        const {signal} = this.events;
        const fallback = () => {
            this.stop();
            toggle.hidden = true;
            image.hidden = false;
            scene = null;
        };
        try {
            const {createScene} = await import('./models.js');
            if (signal.aborted) return;
            stage.append(canvas);
            scene ??= createScene(canvas, stage);
            scene.change(Number(this.dataset.model));
            const fit = () => {
                if (signal.aborted || !stage.clientWidth || !stage.clientHeight) return;
                scene.size(stage.clientWidth, stage.clientHeight);
                scene.paint(0);
            };
            fit();
            this.resize = new ResizeObserver(fit);
            this.resize.observe(stage);
            canvas.addEventListener('webglcontextlost', fallback, {signal});
            image.hidden = true;
            toggle.hidden = false;

            let paused = motion.matches;
            let last = 0;
            const tick = time => {
                if (signal.aborted || paused || document.hidden) return;
                if (time - last > 38) {
                    scene.drag(Math.min(70, time - last) * .00034, 0);
                    scene.paint(time / 1000);
                    last = time;
                }
                this.frame = requestAnimationFrame(tick);
            };
            const pause = value => {
                paused = value;
                toggle.textContent = paused ? 'Wznów obrót' : 'Wstrzymaj obrót';
                cancelAnimationFrame(this.frame);
                if (!paused) this.frame = requestAnimationFrame(tick);
            };
            toggle.onclick = () => pause(!paused);
            motion.addEventListener('change', () => pause(motion.matches), {signal});
            document.addEventListener('visibilitychange', () => pause(paused), {signal});
            let x, y;
            canvas.onpointerdown = e => {
                pause(true);
                canvas.setPointerCapture(e.pointerId);
                x = e.clientX;
                y = e.clientY;
            };
            canvas.onpointermove = e => {
                if (!canvas.hasPointerCapture(e.pointerId)) return;
                scene.drag((e.clientX - x) * .01, (e.clientY - y) * .008);
                x = e.clientX;
                y = e.clientY;
                scene.paint(0);
            };
            canvas.onkeydown = e => {
                if (!e.key.startsWith('Arrow')) return;
                e.preventDefault();
                pause(true);
                scene.drag(e.key === 'ArrowLeft' ? -.2 : e.key === 'ArrowRight' ? .2 : 0,
                    e.key === 'ArrowUp' ? -.15 : e.key === 'ArrowDown' ? .15 : 0);
                scene.paint(0);
            };
            pause(paused);
        } catch {
            if (!signal.aborted) fallback();
        }
    }
}
customElements.define('obieg-viewer', ObiegViewer);
