// Ett steg i taget. Servern rättar både direktåterkopplingen och den slutliga inskickningen.
(() => {
    const form = document.querySelector('[data-quiz-run]');
    if (!form || !window.fetch || !form.requestSubmit) return;
    const stages = [...form.querySelectorAll('[data-question]')];
    if (!stages.length) return;
    const discoveries = [...form.querySelectorAll('[data-learn-step]')];
    const finish = form.parentElement.querySelector('[data-speaking-finish]');
    const button = form.querySelector('[data-quiz-action]');
    const submit = form.querySelector('[data-quiz-submit]');
    const progress = form.querySelector('[data-quiz-progress]');
    const feedback = form.querySelector('[data-feedback]');
    const title = form.querySelector('[data-feedback-title]');
    const detail = form.querySelector('[data-feedback-detail]');
    const soundToggle = form.querySelector('[data-answer-sound]');
    const AudioEngine = window.AudioContext || window.webkitAudioContext;
    const soundKey = 'tigrinyalingo.answerSound';
    let soundEnabled = true;
    let soundContext;
    let streak = 0;
    try { soundEnabled = localStorage.getItem(soundKey) !== 'off'; } catch { /* Privat läge. */ }

    function updateSoundToggle() {
        soundToggle.setAttribute('aria-pressed', String(soundEnabled));
        soundToggle.querySelector('[data-sound-state]').textContent = soundEnabled ? 'på' : 'av';
    }

    // Lås upp ljudet i klicket. Spela först när servern har rättat svaret.
    function prepareSound() {
        if (!AudioEngine || !soundEnabled) return;
        try {
            soundContext ??= new AudioEngine();
            if (soundContext.state !== 'running') soundContext.resume().catch(() => {});
        } catch { /* Quizet fungerar även när webbläsaren blockerar ljud. */ }
    }

    function playSuccess() {
        if (!soundEnabled || soundContext?.state !== 'running') return;
        try {
            const start = soundContext.currentTime;
            for (const [offset, hz] of [[0, 660], [.105, 880]]) {
                const tone = soundContext.createOscillator();
                const volume = soundContext.createGain();
                const at = start + offset;
                tone.frequency.value = hz;
                volume.gain.setValueAtTime(0.0001, at);
                volume.gain.exponentialRampToValueAtTime(.075, at + .015);
                volume.gain.exponentialRampToValueAtTime(.0001, at + .23);
                tone.connect(volume).connect(soundContext.destination);
                tone.onended = () => { tone.disconnect(); volume.disconnect(); };
                tone.start(at);
                tone.stop(at + .24);
            }
        } catch { /* Ljud är frivillig återkoppling. */ }
    }

    if (AudioEngine) {
        updateSoundToggle();
        soundToggle.hidden = false;
        soundToggle.addEventListener('click', () => {
            soundEnabled = !soundEnabled;
            updateSoundToggle();
            try { localStorage.setItem(soundKey, soundEnabled ? 'on' : 'off'); } catch { /* Lokal inställning för omgången. */ }
            if (soundEnabled) prepareSound();
        });
    }
    let current = 0, checked = false, busy = false, correctCount = 0, readyToSubmit = false, learning = false, finishing = false;
    form.noValidate = true;
    form.classList.add('quiz-enhanced');
    form.querySelector('[data-quiz-hud]').hidden = false;
    form.querySelector('[data-quiz-controls]').hidden = false;
    submit.hidden = true;

    function pauseAudio() {
        for (const audio of form.querySelectorAll('audio')) audio.pause();
    }
    function focusTitle(selector, parent) {
        const heading = parent.querySelector(selector);
        if (heading) { heading.tabIndex = -1; heading.focus(); }
    }
    function showStage(study = true) {
        pauseAudio();
        learning = study && discoveries.length === stages.length;
        stages.forEach((stage, i) => { stage.hidden = i !== current || learning; });
        discoveries.forEach((step, i) => { step.hidden = i !== current || !learning; });
        checked = false;
        feedback.className = 'quiz-feedback';
        title.textContent = learning ? 'Lär dig uttrycket' : 'Välj ett alternativ';
        detail.textContent = learning ? 'Ta den tid du behöver. Sedan får du prova själv.' : 'Du kan också använda tangenterna 1–4.';
        button.textContent = learning ? 'Öva på uttrycket' : 'Kontrollera';
        button.disabled = !learning && !stages[current].querySelector('input[type="radio"]:checked');
        form.querySelector('[data-step-label]').textContent = learning
            ? `Uttryck ${current + 1} av ${stages.length} · Lär dig`
            : `Fråga ${current + 1} av ${stages.length}`;
    }
    function saveLesson() {
        if (busy) return;
        busy = true;
        readyToSubmit = true;
        button.disabled = true;
        button.textContent = 'Sparar…';
        const finishButton = finish?.querySelector('[data-finish-lesson]');
        if (finishButton) { finishButton.disabled = true; finishButton.textContent = 'Sparar…'; }
        form.requestSubmit(submit);
    }
    if (finish) {
        const record = finish.querySelector('[data-record-practice]');
        const status = finish.querySelector('[data-record-status]');
        const player = finish.querySelector('[data-record-playback]');
        let recorder;
        let stream;
        let recordingUrl;
        let active = true;

        function releaseMicrophone() {
            stream?.getTracks().forEach(track => track.stop());
            stream = null;
        }
        function clearPlayback() {
            player.pause();
            player.removeAttribute('src');
            player.load();
            player.hidden = true;
            if (recordingUrl) URL.revokeObjectURL(recordingUrl);
            recordingUrl = null;
        }
        function leavePractice() {
            active = false;
            if (recorder?.state === 'recording') recorder.stop();
            releaseMicrophone();
            clearPlayback();
        }

        if (navigator.mediaDevices?.getUserMedia && window.MediaRecorder) {
            record.hidden = false;
            record.addEventListener('click', async () => {
                if (recorder?.state === 'recording') {
                    record.disabled = true;
                    recorder.stop();
                    return;
                }
                record.disabled = true;
                player.pause();
                status.textContent = 'Väntar på tillåtelse att använda mikrofonen…';
                try {
                    stream = await navigator.mediaDevices.getUserMedia({audio: true});
                    if (!active) { releaseMicrophone(); return; }
                    recorder = new MediaRecorder(stream);
                    const chunks = [];
                    recorder.ondataavailable = event => {
                        if (event.data.size) chunks.push(event.data);
                    };
                    recorder.onerror = () => {
                        chunks.length = 0;
                        recorder.ondataavailable = null;
                        releaseMicrophone();
                    };
                    recorder.onstop = () => {
                        releaseMicrophone();
                        if (!active) return;
                        if (chunks.length) {
                            clearPlayback();
                            recordingUrl = URL.createObjectURL(new Blob(chunks, {type: recorder.mimeType}));
                            player.src = recordingUrl;
                            player.hidden = false;
                            status.textContent = 'Lyssna på din inspelning eller prova igen.';
                        } else {
                            status.textContent = 'Inget ljud kunde sparas. Prova igen.';
                        }
                        record.textContent = 'Spela in igen';
                        record.disabled = false;
                    };
                    recorder.start();
                    clearPlayback();
                    record.textContent = 'Stoppa inspelningen';
                    status.textContent = 'Mikrofonen är på. Säg ditt svar högt.';
                } catch (error) {
                    releaseMicrophone();
                    status.textContent = error.name === 'NotAllowedError'
                        ? 'För att spela in behöver du tillåta mikrofonen i webbläsaren. Du kan också öva högt för dig själv.'
                        : 'Mikrofonen gick inte att starta. Kontrollera att den är ansluten och prova igen.';
                } finally {
                    if (active) record.disabled = false;
                }
            });
            finish.querySelector('[data-finish-lesson]').addEventListener('click', leavePractice);
            window.addEventListener('pagehide', leavePractice);
        } else {
            status.textContent = 'Inspelning kräver en webbläsare med mikrofonstöd och HTTPS eller localhost. Du kan också öva högt för dig själv.';
        }
    }
    finish?.querySelector('[data-finish-lesson]')?.addEventListener('click', saveLesson);
    showStage();
    form.addEventListener('change', () => {
        if (!busy && !checked && !learning) button.disabled = !stages[current].querySelector('input[type="radio"]:checked');
    });
    async function advance() {
        if (busy || finishing) return;
        if (learning) {
            showStage(false);
            focusTitle('[data-stage-title]', stages[current]);
            return;
        }
        if (checked) {
            if (current === stages.length - 1) {
                if (finish) {
                    finishing = true;
                    pauseAudio();
                    form.hidden = true;
                    finish.hidden = false;
                    focusTitle('h2', finish);
                } else saveLesson();
            } else {
                current++;
                showStage();
                focusTitle(learning ? '[data-learn-title]' : '[data-stage-title]', learning ? discoveries[current] : stages[current]);
            }
            return;
        }
        const stage = stages[current];
        const selected = stage.querySelector('input[type="radio"]:checked');
        if (!selected) {
            title.textContent = 'Välj ett svar först';
            return;
        }
        busy = true;
        prepareSound();
        const options = stage.querySelectorAll('input[type="radio"]');
        options.forEach(radio => { radio.disabled = true; });
        button.disabled = true;
        button.textContent = 'Kontrollerar…';
        try {
            const body = new URLSearchParams({
                SessionToken: form.querySelector('[name="SessionToken"]')?.value ?? '',
                QuestionId: stage.dataset.questionId,
                ChoiceId: selected.value,
                Kind: stage.dataset.kind,
                __RequestVerificationToken: form.querySelector('[name="__RequestVerificationToken"]').value
            });
            const response = await fetch(form.dataset.checkUrl, {
                method: 'POST', credentials: 'same-origin',
                headers: {'Content-Type': 'application/x-www-form-urlencoded'}, body
            });
            if (!response.ok || response.redirected) throw new Error('Kunde inte rätta svaret');
            const result = await response.json();
            if (typeof result.isCorrect !== 'boolean' || typeof result.correctChoiceId !== 'number') throw new Error('Ogiltigt svar');
            // Lås det valda svaret, men behåll en dold kopia till den slutliga rättningen.
            const saved = document.createElement('input');
            saved.type = 'hidden';
            saved.name = selected.name;
            saved.value = selected.value;
            stage.append(saved);
            for (const radio of options) {
                if (Number(radio.value) === result.correctChoiceId) radio.closest('.quiz-option').classList.add('answer-correct');
            }
            if (result.isCorrect) {
                correctCount++;
                streak++;
                playSuccess();
            } else {
                streak = 0;
                selected.closest('.quiz-option').classList.add('answer-wrong');
            }
            feedback.classList.add(result.isCorrect ? 'feedback-correct' : 'feedback-wrong');
            title.textContent = result.isCorrect ? (streak >= 2 ? `${streak} rätt i rad!` : 'Rätt svar!') : 'Inte riktigt';
            detail.textContent = result.isCorrect ? result.correctAnswer : `Rätt svar: ${result.correctAnswer}`;
            if (result.explanation) detail.textContent += ' ' + result.explanation;
            progress.value = current + 1;
            form.querySelector('[data-correct-label]').textContent = `${correctCount} rätt`;
            checked = true;
            button.textContent = current === stages.length - 1 ? (finish ? 'Öva högt' : 'Visa resultat') : 'Fortsätt';
        } catch {
            options.forEach(radio => { radio.disabled = false; });
            title.textContent = 'Svaret kunde inte kontrolleras';
            detail.textContent = 'Försök igen. Om sessionen har gått ut behöver du ladda om sidan och logga in.';
            button.textContent = 'Försök igen';
        } finally {
            busy = false;
            button.disabled = false;
        }
    }
    button.addEventListener('click', advance);
    form.addEventListener('submit', event => {
        if (!readyToSubmit) {
            event.preventDefault();
            advance();
        }
    });
    form.addEventListener('keydown', event => {
        if (!busy && !checked && !learning && !finishing && /^[1-4]$/.test(event.key) && !event.ctrlKey && !event.altKey && !event.metaKey) {
            event.preventDefault();
            const radio = stages[current].querySelectorAll('input[type="radio"]')[Number(event.key) - 1];
            radio?.click();
            radio?.focus();
        }
    });
})();