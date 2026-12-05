(async () => {
    const status = document.getElementById('report-status');
    try {
        const response = await fetch('/api/reports/services');
        if (!response.ok) throw new Error('Rapor alınamadı.');
        const rows = await response.json();
        let total = 0;
        for (const row of rows) {
            const tr = document.createElement('tr');
            for (const value of [row.serviceName, row.appointmentCount, row.completedCount, row.revenue.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' })]) {
                const td = document.createElement('td'); td.textContent = value; tr.append(td);
            }
            document.getElementById('report-rows').append(tr); total += row.revenue;
        }
        status.textContent = `Toplam ciro: ${total.toLocaleString('tr-TR', { style: 'currency', currency: 'TRY' })}`;
    } catch (error) { status.textContent = error.message; status.className = 'text-danger'; }
})();
