import { test } from 'node:test';
import assert from 'node:assert/strict';
import { wireCopyButtons, wireSavedGates, wireTabs } from '../../src/SignInPage.AspNetCore/wwwroot/login/mfa-page.js';

function fakeElement(attributes = {}) {
  const element = { attributes: { ...attributes }, listeners: {}, hidden: false, disabled: false, checked: false, dataset: {} };
  element.getAttribute = (name) => element.attributes[name] ?? null;
  element.setAttribute = (name, value) => { element.attributes[name] = value; };
  element.addEventListener = (type, listener) => { element.listeners[type] = listener; };
  element.classList = { toggle: (name, on) => { element.attributes[`class:${name}`] = on; } };
  return element;
}

function fakeDocument(byId, bySelector) {
  return {
    getElementById: (id) => byId[id] ?? null,
    querySelectorAll: (selector) => bySelector[selector] ?? [],
  };
}

test('wireSavedGates before the tick, disables the continue button until it is ticked', () => {
  const button = fakeElement();
  const tick = fakeElement();
  tick.dataset.unlocks = 'mfa-continue';
  const doc = fakeDocument({ 'mfa-continue': button }, { '[data-unlocks]': [tick] });
  wireSavedGates(doc);
  const before = button.disabled;

  tick.checked = true;
  tick.listeners.change();

  assert.deepEqual([before, button.disabled], [true, false]);
});

test('wireTabs when the second tab is clicked, shows its panel and hides the first', () => {
  const scanPanel = fakeElement();
  const keyPanel = fakeElement();
  keyPanel.hidden = true;
  const scan = fakeElement({ 'aria-controls': 'mfa-scan', 'aria-selected': 'true' });
  const key = fakeElement({ 'aria-controls': 'mfa-key', 'aria-selected': 'false' });
  const list = { querySelectorAll: (selector) => (selector === '[role="tab"]' ? [scan, key] : []) };
  const doc = fakeDocument({ 'mfa-scan': scanPanel, 'mfa-key': keyPanel }, { '[data-tabs]': [list] });
  wireTabs(doc);

  key.listeners.click();

  assert.deepEqual([scanPanel.hidden, keyPanel.hidden], [true, false]);
  assert.deepEqual([scan.getAttribute('aria-selected'), key.getAttribute('aria-selected')], ['false', 'true']);
});

test('wireCopyButtons when a copy button is clicked, writes its text to the clipboard', async () => {
  const button = fakeElement();
  button.dataset.copy = 'K7QF2MXA';
  const written = [];
  const clipboard = { writeText: async (text) => { written.push(text); } };
  wireCopyButtons(fakeDocument({}, { '[data-copy]': [button] }), clipboard);

  await button.listeners.click();

  assert.deepEqual(written, ['K7QF2MXA']);
});
