const SUBMIT_BUTTONS = 'button[type="submit"]';
const BUSY_ATTRIBUTES = ['aria-busy', 'aria-disabled'];

function setBusy(form, busy) {
  form.querySelectorAll(SUBMIT_BUTTONS).forEach((button) => {
    BUSY_ATTRIBUTES.forEach((name) => {
      if (busy) button.setAttribute(name, 'true');
      else button.removeAttribute(name);
    });
  });
}

export function wireSubmitBusy(form, win) {
  form.addEventListener('submit', () => setBusy(form, true));
  win.addEventListener('pageshow', (event) => {
    if (event.persisted) setBusy(form, false);
  });
}
