import { applyBackspace, applyEntry } from './code-digits.js';

function submitOnce(form) {
  if (typeof form.requestSubmit === 'function') form.requestSubmit();
  else form.submit();
}

export function wireCodeInput(group) {
  const boxes = [...group.querySelectorAll('[data-code-digit]')];
  const hidden = group.querySelector('[data-code-value]');
  const form = group.closest('form');
  let digits = boxes.map(() => '');
  let completed = '';
  let submitted = false;

  const show = () => {
    boxes.forEach((box, index) => { box.value = digits[index]; });
    if (hidden !== null) hidden.value = digits.join('');
  };

  const commit = (entry) => {
    if (entry === null) {
      show();
      return;
    }
    digits = entry.digits;
    show();
    boxes[entry.focusIndex].focus();
    const code = digits.join('');
    if (code.length < boxes.length) {
      completed = '';
      return;
    }
    if (completed === code || form === null || submitted) return;
    completed = code;
    submitOnce(form);
  };

  form?.addEventListener('submit', (event) => {
    if (submitted) {
      event.preventDefault();
      return;
    }
    submitted = true;
    show();
  });

  boxes.forEach((box, index) => {
    box.addEventListener('input', () => commit(applyEntry(digits, index, box.value ?? '')));
    box.addEventListener('keydown', (event) => {
      if (event.key !== 'Backspace') return;
      const entry = applyBackspace(digits, index);
      if (entry === null) return;
      event.preventDefault();
      commit(entry);
    });
    box.addEventListener('paste', (event) => {
      event.preventDefault();
      commit(applyEntry(digits, index, event.clipboardData?.getData('text') ?? ''));
    });
    box.addEventListener('focus', () => box.select());
  });
}
