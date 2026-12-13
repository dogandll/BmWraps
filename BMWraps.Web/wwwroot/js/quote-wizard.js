(function () {
  const state = {
    step: 1,
    vehicleTypeId: null,
    vehicleName: null,
    ppfPackageId: null,
    packageName: null,
    coatingAreaIds: [],
    windowFilmOptionId: null,
    filmName: null,
    preferredDate: null,
    preferredTimeSlot: null,
    preferredLabel: null,
    calendar: [],
    selectedDayIndex: -1,
    calViewYear: null,
    calViewMonth: null,
    calcTimer: null
  };

  const WEEKDAYS = ['Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt', 'Paz'];
  const MONTHS_TR = [
    'Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran',
    'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'
  ];

  const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
  const steps = document.querySelectorAll('.quote-step');
  const panels = document.querySelectorAll('.quote-panel');
  const btnPrev = document.getElementById('btnPrev');
  const btnNext = document.getElementById('btnNext');
  const btnCreate = document.getElementById('btnCreate');

  function money(n) {
    return (Number(n) || 0).toLocaleString('tr-TR', { maximumFractionDigits: 0 }) + ' TL';
  }

  function setStep(step) {
    state.step = step;
    steps.forEach(s => {
      const n = Number(s.dataset.step);
      s.classList.toggle('active', n === step);
      s.classList.toggle('done', n < step);
    });
    panels.forEach(p => p.classList.toggle('active', Number(p.dataset.panel) === step));
    btnPrev.style.visibility = step === 1 ? 'hidden' : 'visible';
    btnNext.classList.toggle('d-none', step === 5);
    btnCreate.classList.toggle('d-none', step !== 5);
    if (step === 5 && state.calendar.length === 0) loadSchedule();
  }

  function selectSingle(containerSelector, type, card) {
    document.querySelectorAll(`${containerSelector} .select-card`).forEach(c => c.classList.remove('selected'));
    card.classList.add('selected');
    if (type === 'vehicle') {
      state.vehicleTypeId = Number(card.dataset.id);
      state.vehicleName = card.dataset.name;
      state.coatingAreaIds = [];
      loadAreas(state.vehicleTypeId);
    } else if (type === 'package') {
      state.ppfPackageId = Number(card.dataset.id);
      state.packageName = card.dataset.name;
    } else if (type === 'film') {
      state.windowFilmOptionId = Number(card.dataset.id);
      state.filmName = card.dataset.name;
    }
    scheduleCalculate();
  }

  async function loadAreas(vehicleTypeId) {
    const grid = document.getElementById('areaGrid');
    grid.innerHTML = '<p class="opacity-75">Yükleniyor...</p>';
    const res = await fetch(`${window.bmQuoteUrls.areas}?vehicleTypeId=${vehicleTypeId}`);
    const areas = await res.json();
    grid.innerHTML = '';
    areas.forEach(a => {
      const el = document.createElement('div');
      el.className = 'select-card';
      el.dataset.id = a.id;
      el.dataset.name = a.name;
      el.innerHTML = `<span class="check">✓</span><strong>${a.name}</strong><span class="price-tag">${money(a.priceForSelectedVehicle)}</span>`;
      el.addEventListener('click', () => {
        el.classList.toggle('selected');
        const id = Number(el.dataset.id);
        if (el.classList.contains('selected')) {
          if (!state.coatingAreaIds.includes(id)) state.coatingAreaIds.push(id);
        } else {
          state.coatingAreaIds = state.coatingAreaIds.filter(x => x !== id);
        }
        scheduleCalculate();
      });
      grid.appendChild(el);
    });
  }

  async function loadSchedule() {
    const loader = document.getElementById('scheduleLoader');
    const picker = document.getElementById('schedulePicker');
    loader.classList.remove('d-none');
    picker.classList.add('d-none');
    loader.textContent = 'Çizelge yükleniyor...';
    try {
      const res = await fetch(window.bmQuoteUrls.schedule);
      state.calendar = await res.json();
      loader.classList.add('d-none');
      if (!state.calendar.length) {
        loader.classList.remove('d-none');
        loader.textContent = 'Yakın tarihlerde müsait gün bulunamadı.';
        return;
      }
      picker.classList.remove('d-none');
      initCalendarView();
      renderCalendar();
      renderSlots(state.selectedDayIndex);
    } catch {
      loader.textContent = 'Çizelge yüklenemedi. Sayfayı yenileyin.';
    }
  }

  function parseDayDate(iso) {
    const [y, m, d] = iso.split('-').map(Number);
    return new Date(y, m - 1, d);
  }

  function initCalendarView() {
    const first = state.calendar[0];
    if (!first) return;
    const d = parseDayDate(first.date);
    state.calViewYear = d.getFullYear();
    state.calViewMonth = d.getMonth();
    if (state.selectedDayIndex < 0) {
      const firstOpen = state.calendar.findIndex(day =>
        (day.availableCount ?? (day.slots || []).filter(s => s.isSelectable).length) > 0
      );
      state.selectedDayIndex = firstOpen >= 0 ? firstOpen : 0;
    }
  }

  function getMonthBounds() {
    const months = [];
    state.calendar.forEach(day => {
      const d = parseDayDate(day.date);
      const key = `${d.getFullYear()}-${d.getMonth()}`;
      if (!months.some(m => m.key === key)) {
        months.push({ key, year: d.getFullYear(), month: d.getMonth() });
      }
    });
    return months;
  }

  function renderCalendar() {
    const root = document.getElementById('scheduleCalendar');
    if (!root || state.calViewYear == null) return;

    const year = state.calViewYear;
    const month = state.calViewMonth;
    const months = getMonthBounds();
    const idx = months.findIndex(m => m.year === year && m.month === month);
    const canPrev = idx > 0;
    const canNext = idx >= 0 && idx < months.length - 1;

    const byDate = new Map(state.calendar.map((day, i) => [day.date, { day, i }]));
    const firstDow = (new Date(year, month, 1).getDay() + 6) % 7; // Mon=0
    const daysInMonth = new Date(year, month + 1, 0).getDate();

    let html = `
      <div class="cal-header">
        <button type="button" class="cal-nav" id="calPrev" ${canPrev ? '' : 'disabled'} aria-label="Önceki ay">‹</button>
        <div class="cal-title">${MONTHS_TR[month]} ${year}</div>
        <button type="button" class="cal-nav" id="calNext" ${canNext ? '' : 'disabled'} aria-label="Sonraki ay">›</button>
      </div>
      <div class="cal-weekdays">${WEEKDAYS.map(w => `<div class="cal-weekday">${w}</div>`).join('')}</div>
      <div class="cal-grid">`;

    for (let i = 0; i < firstDow; i++) {
      html += `<button type="button" class="cal-day other-month" tabindex="-1" disabled></button>`;
    }

    for (let dayNum = 1; dayNum <= daysInMonth; dayNum++) {
      const iso = `${year}-${String(month + 1).padStart(2, '0')}-${String(dayNum).padStart(2, '0')}`;
      const hit = byDate.get(iso);
      if (!hit) {
        html += `<button type="button" class="cal-day" disabled>${dayNum}</button>`;
        continue;
      }
      const available = hit.day.availableCount
        ?? (hit.day.slots || []).filter(s => s.isSelectable).length;
      const classes = ['cal-day', 'in-range'];
      if (available === 0) classes.push('full');
      if (hit.i === state.selectedDayIndex) classes.push('selected');
      html += `<button type="button" class="${classes.join(' ')}" data-day-index="${hit.i}" title="${hit.day.dateLabel}">
        <span>${dayNum}</span><span class="dot" aria-hidden="true"></span>
      </button>`;
    }

    html += `</div>`;
    root.innerHTML = html;

    document.getElementById('calPrev')?.addEventListener('click', () => {
      if (!canPrev) return;
      const prev = months[idx - 1];
      state.calViewYear = prev.year;
      state.calViewMonth = prev.month;
      renderCalendar();
    });
    document.getElementById('calNext')?.addEventListener('click', () => {
      if (!canNext) return;
      const next = months[idx + 1];
      state.calViewYear = next.year;
      state.calViewMonth = next.month;
      renderCalendar();
    });

    root.querySelectorAll('.cal-day.in-range').forEach(btn => {
      btn.addEventListener('click', () => {
        const dayIndex = Number(btn.dataset.dayIndex);
        if (dayIndex === state.selectedDayIndex) {
          renderSlots(dayIndex);
          return;
        }
        state.selectedDayIndex = dayIndex;
        state.preferredDate = null;
        state.preferredTimeSlot = null;
        state.preferredLabel = null;
        document.getElementById('sumAppointment').textContent = '-';
        document.getElementById('selectedSlotLabel').classList.add('d-none');
        renderCalendar();
        renderSlots(dayIndex);
      });
    });

    updateDayHint();
  }

  function updateDayHint() {
    const hint = document.getElementById('scheduleDayHint');
    const day = state.calendar[state.selectedDayIndex];
    if (!hint || !day) {
      hint?.classList.add('d-none');
      return;
    }
    const available = day.availableCount
      ?? (day.slots || []).filter(s => s.isSelectable).length;
    hint.textContent = `${day.dateLabel} · ${day.dayName} — ${available} müsait saat`;
    hint.classList.remove('d-none');
  }

  function renderSlots(dayIndex) {
    const day = state.calendar[dayIndex];
    const wrap = document.getElementById('scheduleSlots');
    wrap.innerHTML = '';
    updateDayHint();
    if (!day) return;

    (day.slots || []).forEach(slot => {
      const btn = document.createElement('button');
      btn.type = 'button';
      const busy = !slot.isSelectable;
      btn.className = 'slot-chip' + (busy ? ' busy' : '');
      if (!busy && state.preferredDate === slot.date && state.preferredTimeSlot === slot.timeSlot) {
        btn.classList.add('selected');
      }
      btn.innerHTML = `${slot.timeSlot}<small>${slot.statusLabel}</small>`;
      if (!busy) {
        btn.addEventListener('click', () => {
          state.preferredDate = slot.date;
          state.preferredTimeSlot = slot.timeSlot;
          state.preferredLabel = `${slot.dateLabel} · ${slot.timeSlot}`;
          document.getElementById('sumAppointment').textContent = state.preferredLabel;
          const label = document.getElementById('selectedSlotLabel');
          label.textContent = `Seçilen randevu: ${state.preferredLabel}`;
          label.classList.remove('d-none');
          renderSlots(dayIndex);
        });
      }
      wrap.appendChild(btn);
    });
  }

  document.getElementById('btnSelectAllAreas')?.addEventListener('click', () => {
    const cards = document.querySelectorAll('#areaGrid .select-card');
    state.coatingAreaIds = [];
    cards.forEach(c => {
      c.classList.add('selected');
      state.coatingAreaIds.push(Number(c.dataset.id));
    });
    scheduleCalculate();
  });

  document.querySelectorAll('#vehicleGrid .select-card').forEach(c => {
    c.addEventListener('click', () => selectSingle('#vehicleGrid', 'vehicle', c));
  });
  document.querySelectorAll('#packageGrid .select-card').forEach(c => {
    c.addEventListener('click', () => selectSingle('#packageGrid', 'package', c));
  });
  document.querySelectorAll('#filmGrid .select-card').forEach(c => {
    c.addEventListener('click', () => selectSingle('#filmGrid', 'film', c));
  });

  function scheduleCalculate() {
    clearTimeout(state.calcTimer);
    state.calcTimer = setTimeout(calculate, 250);
  }

  async function calculate() {
    document.getElementById('sumVehicle').textContent = state.vehicleName || '-';
    document.getElementById('sumPackage').textContent = state.packageName || '-';
    document.getElementById('sumFilm').textContent = state.filmName || '-';
    document.getElementById('sumAppointment').textContent = state.preferredLabel || '-';

    if (!state.vehicleTypeId || !state.ppfPackageId || state.coatingAreaIds.length === 0) {
      document.getElementById('sumAreas').innerHTML = '';
      document.getElementById('sumSub').textContent = '0 TL';
      document.getElementById('sumTotal').innerHTML = '0 TL <small class="fs-6">(KDV Dahil)</small>';
      return;
    }

    const res = await fetch(window.bmQuoteUrls.calculate, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'RequestVerificationToken': token
      },
      body: JSON.stringify({
        vehicleTypeId: state.vehicleTypeId,
        ppfPackageId: state.ppfPackageId,
        coatingAreaIds: state.coatingAreaIds,
        windowFilmOptionId: state.windowFilmOptionId
      })
    });

    const data = await res.json();
    if (!data.success) {
      document.getElementById('sumAreas').innerHTML = `<div class="text-warning small">${data.errorMessage || 'Hesaplanamadı'}</div>`;
      return;
    }

    const areaLines = (data.lines || []).filter(l => l.itemType === 'CoatingArea');
    document.getElementById('sumAreas').innerHTML = areaLines.map(l =>
      `<div class="summary-line"><span>${l.name}</span><strong>${money(l.lineTotal)}</strong></div>`
    ).join('');
    document.getElementById('sumPackage').textContent = `${data.ppfPackageName} (${money(data.packagePrice)})`;
    document.getElementById('sumFilm').textContent = data.windowFilmName
      ? `${data.windowFilmName} (${money(data.windowFilmPrice)})`
      : '-';
    document.getElementById('sumSub').textContent = money(data.subTotal);
    document.getElementById('sumTotal').innerHTML = `${money(data.total)} <small class="fs-6">(KDV Dahil)</small>`;
  }

  function canGoNext() {
    if (state.step === 1 && !state.vehicleTypeId) return alert('Araç tipi seçiniz.'), false;
    if (state.step === 2 && !state.ppfPackageId) return alert('PPF paketi seçiniz.'), false;
    if (state.step === 3 && state.coatingAreaIds.length === 0) return alert('En az bir kaplama alanı seçiniz.'), false;
    return true;
  }

  btnNext.addEventListener('click', () => {
    if (!canGoNext()) return;
    setStep(Math.min(5, state.step + 1));
  });
  btnPrev.addEventListener('click', () => setStep(Math.max(1, state.step - 1)));

  btnCreate.addEventListener('click', async () => {
    const err = document.getElementById('createError');
    err.classList.add('d-none');

    if (!state.preferredDate || !state.preferredTimeSlot) {
      err.textContent = 'Lütfen takvimden bir gün ve müsait bir saat seçin.';
      err.classList.remove('d-none');
      return;
    }

    const payload = {
      vehicleTypeId: state.vehicleTypeId,
      ppfPackageId: state.ppfPackageId,
      coatingAreaIds: state.coatingAreaIds,
      windowFilmOptionId: state.windowFilmOptionId,
      customerName: document.getElementById('customerName').value.trim(),
      customerEmail: document.getElementById('customerEmail').value.trim(),
      customerPhone: document.getElementById('customerPhone').value.trim(),
      customerNotes: document.getElementById('customerNotes').value.trim(),
      preferredDate: state.preferredDate,
      preferredTimeSlot: state.preferredTimeSlot
    };

    const res = await fetch(window.bmQuoteUrls.create, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'RequestVerificationToken': token
      },
      body: JSON.stringify(payload)
    });
    const data = await res.json();
    if (!data.success) {
      err.textContent = data.errorMessage || 'Teklif oluşturulamadı.';
      err.classList.remove('d-none');
      await loadSchedule();
      return;
    }
    window.location.href = `${window.bmQuoteUrls.success}?quoteNumber=${encodeURIComponent(data.quoteNumber)}&total=${data.total}`;
  });

  setStep(1);
})();
