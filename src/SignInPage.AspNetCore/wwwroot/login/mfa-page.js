export function wireTabs(doc) {
  doc.querySelectorAll('[data-tabs]').forEach((list) => {
    const tabs = [...list.querySelectorAll('[role="tab"]')];
    const select = (chosen) => tabs.forEach((tab) => {
      const on = tab === chosen;
      tab.setAttribute('aria-selected', String(on));
      tab.classList.toggle('on', on);
      const panel = doc.getElementById(tab.getAttribute('aria-controls'));
      if (panel !== null) panel.hidden = !on;
    });
    tabs.forEach((tab) => tab.addEventListener('click', () => select(tab)));
  });
}

export function wireCopyButtons(doc, clipboard) {
  doc.querySelectorAll('[data-copy]').forEach((button) => {
    button.addEventListener('click', () => {
      if (clipboard === undefined || clipboard === null) return Promise.resolve();
      return clipboard.writeText(button.dataset.copy).catch((error) => console.error(error));
    });
  });
}

export function wireDownloads(doc, win) {
  doc.querySelectorAll('[data-download]').forEach((button) => {
    button.addEventListener('click', () => {
      const url = win.URL.createObjectURL(new win.Blob([button.dataset.download], { type: 'text/plain' }));
      const link = doc.createElement('a');
      link.href = url;
      link.download = button.dataset.downloadName;
      link.click();
      win.URL.revokeObjectURL(url);
    });
  });
}

export function wireSavedGates(doc) {
  doc.querySelectorAll('[data-unlocks]').forEach((tick) => {
    const target = doc.getElementById(tick.dataset.unlocks);
    if (target === null) return;
    const sync = () => { target.disabled = !tick.checked; };
    sync();
    tick.addEventListener('change', sync);
  });
}

export function wireMfaPage(doc, win) {
  wireTabs(doc);
  wireCopyButtons(doc, win.navigator.clipboard);
  wireDownloads(doc, win);
  wireSavedGates(doc);
}
