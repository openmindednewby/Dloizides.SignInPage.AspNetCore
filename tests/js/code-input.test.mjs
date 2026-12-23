import { test } from 'node:test';
import assert from 'node:assert/strict';
import { wireCodeInput } from '../../src/SignInPage.AspNetCore/wwwroot/login/code-input.js';

function fakeBox(doc) {
  const box = { value: '', listeners: {} };
  box.addEventListener = (type, listener) => { box.listeners[type] = listener; };
  box.focus = () => { doc.activeElement = box; };
  box.select = () => {};
  return box;
}

function fakeCodeStep(count = 6) {
  const doc = { activeElement: null };
  const boxes = Array.from({ length: count }, () => fakeBox(doc));
  const hidden = { value: '' };
  const form = { posts: [], listeners: {} };
  form.addEventListener = (type, listener) => { form.listeners[type] = listener; };
  form.requestSubmit = () => {
    const event = { defaultPrevented: false, preventDefault() { this.defaultPrevented = true; } };
    form.listeners.submit?.(event);
    if (!event.defaultPrevented) form.posts.push(hidden.value);
  };
  const group = {
    querySelectorAll: (selector) => (selector === '[data-code-digit]' ? boxes : []),
    querySelector: (selector) => (selector === '[data-code-value]' ? hidden : null),
    closest: (selector) => (selector === 'form' ? form : null),
  };
  wireCodeInput(group);
  return { doc, boxes, form };
}

function type(step, text) {
  [...text].forEach((char) => {
    const box = step.doc.activeElement;
    box.value += char;
    box.listeners.input();
  });
}

function paste(box, text) {
  const event = { prevented: false, clipboardData: { getData: () => text }, preventDefault() { this.prevented = true; } };
  box.listeners.paste(event);
  return event;
}

function backspace(box) {
  const event = { key: 'Backspace', prevented: false, preventDefault() { this.prevented = true; } };
  box.listeners.keydown(event);
  return event;
}

const values = (boxes) => boxes.map((box) => box.value).join('');

test('wireCodeInput typing a digit in a box, fills it and moves focus to the next box', () => {
  const step = fakeCodeStep();
  step.boxes[0].focus();

  type(step, '4');

  assert.equal(step.boxes[0].value, '4');
  assert.equal(step.doc.activeElement, step.boxes[1]);
});

test('wireCodeInput Backspace in an empty box, clears and focuses the previous box', () => {
  const step = fakeCodeStep();
  step.boxes[0].focus();
  type(step, '12');

  const event = backspace(step.boxes[2]);

  assert.equal(values(step.boxes), '1');
  assert.equal(step.doc.activeElement, step.boxes[1]);
  assert.equal(event.prevented, true);
});

test('wireCodeInput typing the sixth digit, submits the code exactly once', () => {
  const step = fakeCodeStep();
  step.boxes[0].focus();
  type(step, '123456');

  step.boxes[5].value = '6';
  step.boxes[5].listeners.input();

  assert.deepEqual(step.form.posts, ['123456']);
});

for (const pasted of ['123456', '123 456', '12-34-56']) {
  test(`wireCodeInput pasting "${pasted}" into the first box, fills all six and submits once`, () => {
    const step = fakeCodeStep();

    const event = paste(step.boxes[0], pasted);

    assert.equal(values(step.boxes), '123456');
    assert.deepEqual(step.form.posts, ['123456']);
    assert.equal(event.prevented, true);
  });
}

test('wireCodeInput typing letters, a dash or a space, leaves the box empty and focus in place', () => {
  const step = fakeCodeStep();
  step.boxes[0].focus();

  type(step, 'a- ');

  assert.equal(step.boxes[0].value, '');
  assert.equal(step.doc.activeElement, step.boxes[0]);
  assert.deepEqual(step.form.posts, []);
});

test('wireCodeInput pasting a shorter run into a middle box, fills from that box', () => {
  const step = fakeCodeStep();

  paste(step.boxes[2], '7-8');

  assert.deepEqual(step.boxes.map((box) => box.value), ['', '', '7', '8', '', '']);
  assert.equal(step.doc.activeElement, step.boxes[4]);
});

test('wireCodeInput typing over a filled box, keeps the new digit only', () => {
  const step = fakeCodeStep();
  step.boxes[0].focus();
  type(step, '1');
  step.boxes[0].focus();

  type(step, '9');

  assert.equal(step.boxes[0].value, '9');
});

test('wireCodeInput autofill of the whole code into the first box, fills all six and submits once', () => {
  const step = fakeCodeStep();

  step.boxes[0].value = '654321';
  step.boxes[0].listeners.input();

  assert.equal(values(step.boxes), '654321');
  assert.deepEqual(step.form.posts, ['654321']);
});

test('wireCodeInput with four boxes, submits after the fourth digit', () => {
  const step = fakeCodeStep(4);
  step.boxes[0].focus();

  type(step, '2468');

  assert.deepEqual(step.form.posts, ['2468']);
});
