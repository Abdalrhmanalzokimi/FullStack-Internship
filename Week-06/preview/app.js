const loginForm = document.getElementById('loginForm');
const emailInput = document.getElementById('email');
const passwordInput = document.getElementById('password');
const emailError = document.getElementById('emailError');
const passwordError = document.getElementById('passwordError');
const formStatus = document.getElementById('formStatus');

const loginView = document.getElementById('loginView');
const dashboardView = document.getElementById('dashboardView');
const showLoginBtn = document.getElementById('showLoginBtn');
const showDashBtn = document.getElementById('showDashBtn');
const logoutBtn = document.getElementById('logoutBtn');

const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

function setView(view) {
  const isDash = view === 'dashboard';
  loginView.classList.toggle('hidden', isDash);
  dashboardView.classList.toggle('hidden', !isDash);
  showLoginBtn.classList.toggle('active', !isDash);
  showDashBtn.classList.toggle('active', isDash);
}

function validateLogin() {
  const email = emailInput.value.trim();
  const password = passwordInput.value;
  let valid = true;

  emailError.textContent = '';
  passwordError.textContent = '';
  emailInput.classList.remove('invalid');
  passwordInput.classList.remove('invalid');

  if (!email) {
    emailError.textContent = 'البريد الإلكتروني مطلوب.';
    emailInput.classList.add('invalid');
    valid = false;
  } else if (!emailPattern.test(email)) {
    emailError.textContent = 'صيغة البريد الإلكتروني غير صحيحة.';
    emailInput.classList.add('invalid');
    valid = false;
  }

  if (!password) {
    passwordError.textContent = 'كلمة المرور مطلوبة.';
    passwordInput.classList.add('invalid');
    valid = false;
  } else if (password.length < 6) {
    passwordError.textContent = 'كلمة المرور يجب أن تكون 6 أحرف على الأقل.';
    passwordInput.classList.add('invalid');
    valid = false;
  }

  return valid;
}

loginForm.addEventListener('submit', (event) => {
  event.preventDefault();
  formStatus.textContent = '';

  if (!validateLogin()) return;

  formStatus.textContent = 'تم التحقق محلياً، جاري الانتقال...';
  setView('dashboard');
});

showLoginBtn.addEventListener('click', () => setView('login'));
showDashBtn.addEventListener('click', () => setView('dashboard'));
logoutBtn.addEventListener('click', () => {
  loginForm.reset();
  formStatus.textContent = '';
  setView('login');
});
