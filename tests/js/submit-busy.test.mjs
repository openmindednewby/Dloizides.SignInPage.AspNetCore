import { test } from 'node:test';
import assert from 'node:assert/strict';
import { wireSubmitBusy } from '../../src/SignInPage.AspNetCore/wwwroot/login/submit-busy.js';

function fakeButton(type) {
  const attributes = { type };
  return {
    attributes,
    setAttribute: (name, value) => { attributes[name] = value; },
    removeAttribute: (name) => { delete attributes[name]; },
  };
}

function fakePage() {
  const submit = fakeButton('submit');
  const tab = fakeButton('button');
  const form = { listeners: {} };
  form.addEventListener = (type, listener) => { form.listeners[type] = listener; };
  form.querySelectorAll = (selector) => (selector === 'button[type="submit"]' ? [submit] : []);
  const win = { listeners: {} };
  win.addEventListener = (type, listener) => { win.listeners[type] = listener; };
  wireSubmitBusy(form, win);
  return { form, win, submit, tab };
}

test('wireSubmitBusy when the form submits, marks its submit button busy and disabled', () => {
  const page = fakePage();

  page.form.listeners.submit({});

  assert.equal(page.submit.attributes['aria-busy'], 'true');
  assert.equal(page.submit.attributes['aria-disabled'], 'true');
});

test('wireSubmitBusy without a submit, leaves the submit button idle', () => {
  const page = fakePage();

  assert.equal(page.submit.attributes['aria-busy'], undefined);
  assert.equal(page.tab.attributes['aria-busy'], undefined);
});

test('wireSubmitBusy when the page comes back from the back-forward cache, clears the busy state', () => {
  const page = fakePage();
  page.form.listeners.submit({});

  page.win.listeners.pageshow({ persisted: true });

  assert.equal(page.submit.attributes['aria-busy'], undefined);
  assert.equal(page.submit.attributes['aria-disabled'], undefined);
});

test('wireSubmitBusy when the page shows fresh, keeps the busy state', () => {
  const page = fakePage();
  page.form.listeners.submit({});

  page.win.listeners.pageshow({ persisted: false });

  assert.equal(page.submit.attributes['aria-busy'], 'true');
});
