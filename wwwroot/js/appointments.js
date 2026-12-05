(() => {
    const service = document.getElementById('ServiceId');
    const date = document.getElementById('appointment-date');
    const vet = document.getElementById('VeterinarianId');
    const time = document.getElementById('StartTime');
    const status = document.getElementById('slot-status');
    const save = document.getElementById('save-appointment');
    let slots = [], generation = 0;
    function reset(select, label) { select.replaceChildren(new Option(label, '')); }
    function times() {
        reset(time, 'Saat seçin'); save.disabled = true;
        for (const slot of slots.filter(x => String(x.veterinarianId) === vet.value)) {
            const label = `${slot.startTime.substring(11, 16)} · ${slot.durationMinutes} dk · ${slot.price.toLocaleString('tr-TR')} TL`;
            time.add(new Option(label, slot.startTime));
        }
        if ([...time.options].some(x => x.value === time.dataset.selected)) time.value = time.dataset.selected;
        save.disabled = !time.value;
    }
    async function load() {
        const current = ++generation;
        reset(vet, 'Veteriner seçin'); reset(time, 'Saat seçin'); save.disabled = true; slots = [];
        if (!service.value || !date.value) return;
        status.textContent = 'Uygun saatler yükleniyor…';
        try {
            const params = new URLSearchParams({ serviceId: service.value, date: date.value });
            const id = document.getElementById('Id').value;
            if (id !== '0') params.set('appointmentId', id);
            const [slotResponse, vetResponse] = await Promise.all([fetch(`/api/appointments/available?${params}`), fetch(`/api/veterinarians?serviceId=${service.value}`)]);
            if (current !== generation) return;
            if (!slotResponse.ok || !vetResponse.ok) throw new Error('Uygun saatler alınamadı. Tarihi kontrol edip tekrar deneyin.');
            const [available, veterinarians] = await Promise.all([slotResponse.json(), vetResponse.json()]);
            if (current !== generation) return;
            slots = available;
            for (const item of veterinarians.filter(x => slots.some(s => s.veterinarianId === x.id))) vet.add(new Option(item.name, item.id));
            if ([...vet.options].some(x => x.value === vet.dataset.selected)) vet.value = vet.dataset.selected;
            status.textContent = slots.length ? 'Saatler Türkiye yerel saatidir. Kayıt sırasında uygunluk tekrar kontrol edilir.' : 'Seçilen gün için uygun saat yok.';
            times();
        } catch (error) { if (current === generation) status.textContent = error.message; }
    }
    service.addEventListener('change', load); date.addEventListener('change', load);
    vet.addEventListener('change', times); time.addEventListener('change', () => { save.disabled = !time.value; });
    load();
})();
