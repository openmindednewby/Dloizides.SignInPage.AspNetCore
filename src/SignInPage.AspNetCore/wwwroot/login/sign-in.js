import { wireDemoRows } from './demo-rows.js';
import { wireFieldValidation } from './field-validation.js';
import { wireCodeInput } from './code-input.js';
import { wireMfaPage } from './mfa-page.js';
import { wireSubmitBusy } from './submit-busy.js';

const form = document.querySelector('form.card');
if (form !== null) {
  wireFieldValidation(form, document);
  wireSubmitBusy(form, window);
}

wireDemoRows(document);
document.querySelectorAll('[data-code-input]').forEach((group) => wireCodeInput(group));
wireMfaPage(document, window);

const slot = document.getElementById('login-logo');
if (slot !== null && slot.dataset.intro !== undefined) {
  import('./login-motion.js')
    .then((module) => module.mountLoginLogo(document, window))
    .catch((error) => console.error(error));
}
