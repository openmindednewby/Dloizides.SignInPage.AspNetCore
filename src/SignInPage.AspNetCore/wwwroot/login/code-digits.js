const DIGIT = /\d/g;
const TYPED_OVER_LENGTH = 2;

export function digitsOf(text) {
  return (text.match(DIGIT) ?? []).join('');
}

function enteredDigits(previous, text) {
  const digits = digitsOf(text);
  if (previous === '' || digits.length !== TYPED_OVER_LENGTH) return digits;
  if (digits.startsWith(previous)) return digits.slice(1);
  if (digits.endsWith(previous)) return digits.slice(0, 1);
  return digits;
}

export function applyEntry(digits, index, text) {
  const previous = digits[index] ?? '';
  const entry = enteredDigits(previous, text);
  if (entry === previous) return null;
  const next = [...digits];
  if (entry === '') {
    next[index] = '';
    return { digits: next, focusIndex: index };
  }
  const start = entry.length >= digits.length ? 0 : index;
  const chars = entry.slice(0, digits.length - start).split('');
  chars.forEach((char, offset) => {
    next[start + offset] = char;
  });
  return { digits: next, focusIndex: Math.min(start + chars.length, digits.length - 1) };
}

export function applyBackspace(digits, index) {
  if (index === 0 || digits[index] !== '') return null;
  const next = [...digits];
  next[index - 1] = '';
  return { digits: next, focusIndex: index - 1 };
}
