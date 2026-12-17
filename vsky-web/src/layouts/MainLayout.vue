<template>
  <q-layout view="hHh lpR lFf">

    <q-header class="bg-white text-black">

      <q-toolbar class="header-row container cursor-pointer">
        <div class="logo-section" @click="goHome">
          <img src="~assets/logo/logo.png" alt="logo">
        </div>

        <q-tabs
          v-if="!isMobile"
          v-model="activeTab"
          dense
          align="left"
          class="nav-tabs"
          active-color="primary"
          indicator-color="primary"
        >

          <!-- ABOUT -->
          <q-tab
            name="about"
            @mouseenter="aboutMenu = true"
            @mouseleave="aboutMenu = false"
            @click="router.push('/about')"
          >
            <div class="tab-with-icon" @click="router.push('/about')">
              ABOUT
              <q-icon name="keyboard_arrow_down" size="16px" />
            </div>
            <q-menu
              v-model="aboutMenu"
              anchor="bottom left"
              self="top left"
              class="menu-dropdown"
              @mouseenter="aboutMenu = true"
              @mouseleave="aboutMenu = false"
            >
              <q-list class="menu-list accounting-menu">
                <q-item v-ripple clickable @click="router.push('/about/circle-of-services')"><q-item-section>Circle Of Services</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/about/professional-staff')"><q-item-section>Professional Staff</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/about/strategic-partners')"><q-item-section>Strategic Partners</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/about/blog')"><q-item-section>Blog</q-item-section></q-item>
              </q-list>
            </q-menu>
          </q-tab>

          <!-- PARTNERS -->
          <q-tab
            name="partners"
            @mouseenter="partnersMenu = true"
            @mouseleave="partnersMenu = false"
          >

            <div class="tab-with-icon" @click="router.push('/partners')">
              PARTNERS
              <q-icon name="keyboard_arrow_down" size="16px" />
            </div>
            <q-menu
              v-model="partnersMenu"
              anchor="bottom left"
              self="top left"
              class="menu-dropdown"
              @mouseenter="partnersMenu = true"
              @mouseleave="partnersMenu = false"
            >
              <q-list class="menu-list accounting-menu">
                <q-item v-ripple clickable @click="goTo({ path: '/partners', hash: '#rickbalog' })"><q-item-section>Rick Balog</q-item-section></q-item>
                <q-item v-ripple clickable @click="goTo({ path: '/partners', hash: '#robtamburri' })"><q-item-section>Rob Tumburri</q-item-section></q-item>
                <q-item v-ripple clickable @click="goTo({ path: '/partners', hash: '#katebalog' })"><q-item-section>Kate Balog</q-item-section></q-item>
              </q-list>
            </q-menu>
          </q-tab>

          <!-- ACCOUNTING -->
          <q-tab
            name="accounting"
            @mouseenter="accountingMenu = true"
            @mouseleave="accountingMenu = false"
          >
            <div class="tab-with-icon" @click="router.push('/accounting')">
              ACCOUNTING
              <q-icon name="keyboard_arrow_down" size="16px" />
            </div>
            <q-menu
              v-model="accountingMenu"
              anchor="bottom left"
              self="top left"
              class="menu-dropdown"
              @mouseenter="accountingMenu = true"
              @mouseleave="accountingMenu = false"
            >
              <q-list class="menu-list accounting-menu">
                <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#accountingandfinancialstatementprep' })"><q-item-section>Accounting + Financial Statement Preparation</q-item-section></q-item>
                <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#auditsandreviews' })"><q-item-section>Audits, Compilations + Reviews</q-item-section></q-item>
                <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#virtualcfo' })"><q-item-section>Virtual CFO Services</q-item-section></q-item>
                <q-item v-ripple clickable @click="goTo('/accounting')"><q-item-section>Bookkeeping</q-item-section></q-item>
                <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#asyourcpafirmweprovidehelp' })"><q-item-section>Financial Analysis, Forecasts, Budgets and Projections</q-item-section></q-item>
              </q-list>
            </q-menu>
          </q-tab>

          <!-- FORENSIC ACCOUNTING -->
          <q-tab
            name="forensic-accounting"
            @mouseenter="forensicMenu = true"
            @mouseleave="forensicMenu = false"
          >
            <div class="tab-with-icon" @click="router.push('/forensic-accounting')">
              FORENSIC ACCOUNTING
              <q-icon name="keyboard_arrow_down" size="16px" />
            </div>
            <q-menu
              v-model="forensicMenu"
              anchor="bottom left"
              self="top left"
              class="menu-dropdown"
              @mouseenter="forensicMenu = true"
              @mouseleave="forensicMenu = false"
            >
              <q-list class="menu-list forensic-menu">
                <q-item v-ripple clickable @click="router.push({ path: '/forensic-accounting', hash: '#forensicaccounting' })"><q-item-section>Forensic Accounting Services</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push({ path: '/forensic-accounting', hash: '#litigationsupport' })"><q-item-section>Litigation Support</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push({ path: '/forensic-accounting', hash: '#fraudresistant' })"><q-item-section>Creating the Fraud Resistant Organization</q-item-section></q-item>
              </q-list>
            </q-menu>
          </q-tab>

          <!-- TAX SERVICES -->
          <q-tab
            name="tax-services"
            @mouseenter="taxMenu = true"
            @mouseleave="taxMenu = false"
          >
            <div class="tab-with-icon" @click="router.push('/tax-services')">
              TAX SERVICES
              <q-icon name="keyboard_arrow_down" size="16px" />
            </div>
            <q-menu
              v-model="taxMenu"
              anchor="bottom left"
              self="top left"
              class="menu-dropdown"
              @mouseenter="taxMenu = true"
              @mouseleave="taxMenu = false"
            >
              <q-list class="menu-list tax-menu">
                <q-item v-ripple clickable @click="router.push('/tax-services/business-tax-services')"><q-item-section>Business Tax Services</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/tax-services/divorce-taxation')"><q-item-section>Divorce Taxation</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/tax-services/individual-tax-services')"><q-item-section>Individual Tax Services</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/tax-services/tax-planning')"><q-item-section>Tax Planning</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/tax-services/tax-problem')"><q-item-section>Tax Problems</q-item-section></q-item>
              </q-list>
            </q-menu>
          </q-tab>

          <!-- CONSULTING -->
          <q-tab
            name="consulting-services"
            @mouseenter="consultingMenu = true"
            @mouseleave="consultingMenu = false"
          >
            <div class="tab-with-icon" @click="router.push('/consulting-services')">
              CONSULTING
              <q-icon name="keyboard_arrow_down" size="16px" />
            </div>
            <q-menu
              v-model="consultingMenu"
              anchor="bottom left"
              self="top left"
              class="menu-dropdown"
              @mouseenter="consultingMenu = true"
              @mouseleave="consultingMenu = false"
            >
              <q-list class="menu-list consulting-menu">
                <!-- <q-item v-ripple clickable @click="router.push('/consulting-services/profit-plus')"><q-item-section>Profit Plus Framework</q-item-section></q-item> -->
                <q-item v-ripple clickable><q-item-section>Profit Plus Framework</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/profit-plus-total-back')"><q-item-section>ProfitPlus Total Back Office Support Services</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/virtual-cfo')"><q-item-section>Virtual CFO</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/litigation-support')"><q-item-section>Litigation Support Practice</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/professional-development')"><q-item-section>Professional Development</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/distressed-business')"><q-item-section>"Distressed Business" Recovery Practice</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/product-cost-system-development-practice')"><q-item-section>Product Cost System Development Practice</q-item-section></q-item>
                <!-- <q-item v-ripple clickable @click="router.push('/consulting-services/client-service')"><q-item-section>Our Approach to Client Service</q-item-section></q-item> -->
                <q-item v-ripple clickable><q-item-section>Our Approach to Client Service</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/business-plan-development')"><q-item-section>Business Plan Development</q-item-section></q-item>
                <q-item v-ripple clickable @click="router.push('/consulting-services/business-start-up')"><q-item-section>Business Startup</q-item-section></q-item>
              </q-list>
            </q-menu>
          </q-tab>

          <!-- CONTACT -->
          <q-tab name="contact" @click="router.push('/contact')">CONTACT</q-tab>

        </q-tabs>

        <!-- Mobile Hamburger Button (< 1400px) -->
        <q-btn
          v-if="isMobile"
          round
          color="primary"
          icon="menu"
          size="md"
          class="hamburger-btn"
          @click="drawer = !drawer"
        />
      </q-toolbar>

      <div class="container q-pb-sm">
        <div class="contact-info">
          <div>
            <strong>Atlanta, GA</strong><br>
            Five Concourse Parkway - Suite 3000<br>
            Atlanta, GA 30328<br>
            Phone: 770-804-6403
          </div>
          <div>
            <strong>St. Augustine, FL</strong><br>
            100 Center Creek Road, Suite 108<br>
            St Augustine, FL 32084<br>
            Phone: 904-671-7098
          </div>
        </div>
      </div>

      <div class="header-divider" />
    </q-header>

    <!-- Mobile Drawer -->
    <q-drawer
      v-model="drawer"
      side="right"
      overlay
      bordered
      :width="300"
      class="mobile-drawer"
    >
      <q-scroll-area class="fit">
        <q-list padding>

          <div class="drawer-header">
            <div class="drawer-title">Menu</div>
            <q-btn flat round icon="close" size="sm" @click="drawer = false" />
          </div>

          <!-- ABOUT -->
          <div class="drawer-item-row">
            <q-item v-ripple clickable class="drawer-label" @click="goTo('/about')">
              <q-item-section class="drawer-header-text">ABOUT</q-item-section>
            </q-item>
            <q-btn flat round :icon="aboutOpen ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" color="primary" size="sm" @click="aboutOpen = !aboutOpen" />
          </div>
          <q-slide-transition>
            <q-list v-if="aboutOpen" class="drawer-submenu">
              <q-item v-ripple clickable @click="goTo('/about/circle-of-services')"><q-item-section>Circle Of Services</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/about/professional-staff')"><q-item-section>Professional Staff</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/about/strategic-partners')"><q-item-section>Strategic Partners</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/about/blog')"><q-item-section>Blog</q-item-section></q-item>
            </q-list>
          </q-slide-transition>
          <div class="drawer-divider" />

          <!-- PARTNERS -->
          <div class="drawer-item-row">
            <q-item v-ripple clickable class="drawer-label" @click="goTo('/partners')">
              <q-item-section class="drawer-header-text">PARTNERS</q-item-section>
            </q-item>
            <q-btn flat round :icon="partnersOpen ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" color="primary" size="sm" @click="partnersOpen = !partnersOpen" />
          </div>
          <q-slide-transition>
            <q-list v-if="partnersOpen" class="drawer-submenu">
              <q-item v-ripple clickable @click="goTo({ path: '/partners', hash: '#rickbalog' })"><q-item-section>Rick Balog</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo({ path: '/partners', hash: '#robtamburri' })"><q-item-section>Rob Tumburri</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo({ path: '/partners', hash: '#katebalog' })"><q-item-section>Kate Balog</q-item-section></q-item>
            </q-list>
          </q-slide-transition>
          <div class="drawer-divider" />

          <!-- ACCOUNTING -->
          <div class="drawer-item-row">
            <q-item v-ripple clickable class="drawer-label" @click="goTo('/accounting')">
              <q-item-section class="drawer-header-text">ACCOUNTING</q-item-section>
            </q-item>
            <q-btn flat round :icon="accountingOpen ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" color="primary" size="sm" @click="accountingOpen = !accountingOpen" />
          </div>
          <q-slide-transition>
            <q-list v-if="accountingOpen" class="drawer-submenu">
              <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#accountingandfinancialstatementprep' })"><q-item-section>Accounting + Financial Statement Preparation</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#auditsandreviews' })"><q-item-section>Audits, Compilations + Reviews</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#virtualcfo' })"><q-item-section>Virtual CFO Services</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/accounting')"><q-item-section>Bookkeeping</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo({ path: '/accounting', hash: '#asyourcpafirmweprovidehelp' })"><q-item-section>Financial Analysis, Forecasts, Budgets and Projections</q-item-section></q-item>
            </q-list>
          </q-slide-transition>
          <div class="drawer-divider" />

          <!-- FORENSIC ACCOUNTING -->
          <div class="drawer-item-row">
            <q-item v-ripple clickable class="drawer-label" @click="goTo('/forensic-accounting')">
              <q-item-section class="drawer-header-text">FORENSIC ACCOUNTING</q-item-section>
            </q-item>
            <q-btn flat round :icon="forensicOpen ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" color="primary" size="sm" @click="forensicOpen = !forensicOpen" />
          </div>
          <q-slide-transition>
            <q-list v-if="forensicOpen" class="drawer-submenu">
              <q-item v-ripple clickable @click="goTo('/forensic-accounting/services')"><q-item-section>Forensic Accounting Services</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/forensic-accounting/litigation-support')"><q-item-section>Litigation Support</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/forensic-accounting/fraud-resistant')"><q-item-section>Creating the Fraud Resistant Organization</q-item-section></q-item>
            </q-list>
          </q-slide-transition>
          <div class="drawer-divider" />

          <!-- TAX SERVICES -->
          <div class="drawer-item-row">
            <q-item v-ripple clickable class="drawer-label" @click="goTo('/tax-services')">
              <q-item-section class="drawer-header-text">TAX SERVICES</q-item-section>
            </q-item>
            <q-btn flat round :icon="taxOpen ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" color="primary" size="sm" @click="taxOpen = !taxOpen" />
          </div>

          <q-slide-transition>
            <q-list v-if="taxOpen" class="drawer-submenu">
              <q-item v-ripple clickable @click="goTo('/tax-services/business-tax-services')"><q-item-section>Business Tax Services</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/tax-services/divorce-taxation')"><q-item-section>Divorce Taxation</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/tax-services/individual-tax-services')"><q-item-section>Individual Tax Services</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/tax-services/tax-planning')"><q-item-section>Tax Planning</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/tax-services/tax-problem')"><q-item-section>Tax Problems</q-item-section></q-item>
            </q-list>
          </q-slide-transition>
          <div class="drawer-divider" />

          <!-- CONSULTING -->
          <div class="drawer-item-row">
            <q-item v-ripple clickable class="drawer-label" @click="goTo('/consulting-services')">
              <q-item-section class="drawer-header-text">CONSULTING</q-item-section>
            </q-item>
            <q-btn flat round :icon="consultingOpen ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" color="primary" size="sm" @click="consultingOpen = !consultingOpen" />
          </div>
          <q-slide-transition>
            <q-list v-if="consultingOpen" class="drawer-submenu">
              <!-- <q-item v-ripple clickable @click="goTo('/consulting-services/profit-plus')"><q-item-section>Profit Plus Framework</q-item-section></q-item> -->
              <q-item v-ripple clickable><q-item-section>Profit Plus Framework</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/profit-plus-total-back')"><q-item-section>ProfitPlus Total Back Office Support Services</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/virtual-cfo')"><q-item-section>Virtual CFO</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/litigation-support')"><q-item-section>Litigation Support Practice</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/professional-development')"><q-item-section>Professional Development</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/distressed-business')"><q-item-section>"Distressed Business" Recovery Practice</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/product-cost-system-development-practice')"><q-item-section>Product Cost System Development Practice</q-item-section></q-item>
              <!-- <q-item v-ripple clickable @click="goTo('/consulting-services/client-service')"><q-item-section>Our Approach to Client Service</q-item-section></q-item> -->
              <q-item v-ripple clickable><q-item-section>Our Approach to Client Service</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/business-plan-development')"><q-item-section>Business Plan Development</q-item-section></q-item>
              <q-item v-ripple clickable @click="goTo('/consulting-services/business-start-up')"><q-item-section>Business Startup</q-item-section></q-item>
            </q-list>
          </q-slide-transition>
          <div class="drawer-divider" />

          <!-- CONTACT -->
          <q-item v-ripple clickable class="drawer-label" @click="goTo('/contact')">
            <q-item-section class="drawer-header-text">CONTACT</q-item-section>
          </q-item>
          <div class="drawer-divider" />

        </q-list>
      </q-scroll-area>
    </q-drawer>

    <q-page-container>
      <router-view />
    </q-page-container>

    <!-- FOOTER -->
    <footer class="main-footer">

      <!-- TOP -->
      <div class="container footer-top">

        <!-- LEFT -->
        <div class="footer-left">
          <input
            type="text"
            placeholder="Search ..."
            class="footer-search"
          >

          <div class="social-icons">
            <div class="icon">f</div>
            <div class="icon">in</div>
            <div class="icon">t</div>
          </div>
        </div>

        <!-- RIGHT -->
        <div class="footer-right">
          <h4>Balog + Tamburri, CPAs</h4>
          <p>
            Trusted advisors in audit, accounting, tax, and financial management
          </p>
        </div>

      </div>

      <!-- BOTTOM -->
      <div class="footer-bottom">
        <div class="container footer-bottom-content">
          <span>© 2026 Balog + Tamburri - CPAs</span>
        </div>
      </div>

    </footer>

    <!-- SCROLL TO TOP BUTTON -->
    <q-btn
      v-show="showScrollTop"
      fab
      icon="keyboard_arrow_up"
      color="primary"
      class="scroll-top-btn"
      @click="scrollToTop"
    />
  </q-layout>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from "vue";
import { useRouter, useRoute } from "vue-router"; // ← ADD useRoute
import { useQuasar } from "quasar";

const showScrollTop = ref(false);

const handleScroll = () => {
  showScrollTop.value = window.scrollY > 300;
};

const scrollToTop = () => {
  window.scrollTo({
    top: 0,
    behavior: "smooth"
  });
};

onMounted(() => {
  window.addEventListener("scroll", handleScroll);
});

onUnmounted(() => {
  window.removeEventListener("scroll", handleScroll);
});

const router = useRouter();
const route = useRoute();

const $q = useQuasar();

const goHome = () => router.push("/");
const goTo = async (target) => {
  drawer.value = false;
  await router.push(target).catch(() => {});
};

const isMobile = computed(() => $q.screen.width < 1400);

const activeTab = computed({
  get () {
    const segment = route.path.split("/")[1];
    const tabMap = {
      about: "about",
      partners: "partners",
      accounting: "accounting",
      "forensic-accounting": "forensic-accounting",
      "tax-services": "tax-services",
      "consulting-services": "consulting-services",
      contact: "contact"
    };
    return tabMap[segment] ?? null;
  },
  set (val) {
    const currentBase = route.path.split("/")[1];

    // Only navigate if switching main tab
    if (val && val !== currentBase) {
      router.push(`/${val}`);
    }
  }
});

// Desktop hover menus
const aboutMenu = ref(false);
const partnersMenu = ref(false);
const accountingMenu = ref(false);
const forensicMenu = ref(false);
const taxMenu = ref(false);
const consultingMenu = ref(false);

// Mobile drawer toggle
const drawer = ref(false);

// Mobile accordion open states
const aboutOpen = ref(false);
const partnersOpen = ref(false);
const accountingOpen = ref(false);
const forensicOpen = ref(false);
const taxOpen = ref(false);
const consultingOpen = ref(false);
</script>

<style scoped>
.scroll-top-btn {
  position: fixed;
  bottom: 30px;
  right: 30px;
  left: auto;
  z-index: 9999;
}

.header-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.logo-section {
  width: 239px;
  min-width: 239px;
  flex-shrink: 0;
}

.logo-section img {
  width: 100%;
  height: auto;
  display: block;
}

.nav-tabs {
  flex: unset;
}

.contact-info {
  display: flex;
  justify-content: flex-end;
  gap: 40px;
  font-size: 12px;
  line-height: 1.4;
  text-align: left;
  color: #585858;
}

.header-divider {
  width: 100%;
  height: 3px;
  background-color: #e25b2a;
}

.hamburger-btn {
  margin-left: auto;
}

/* Desktop dropdown menus */
.menu-dropdown .q-item {
  border-bottom: 1px solid #ddd;
}
.menu-dropdown .q-item:last-child {
  border-bottom: none;
}

:deep(.q-tab__indicator) {
  display: none;
}
:deep(.q-tab) {
  font-size: 12px;
}

.accounting-menu { width: 260px; }
.accounting-menu .q-item__section {
  white-space: normal;
  word-break: break-word;
  line-height: 1.3;
}
.forensic-menu { width: 250px; }
.forensic-menu .q-item__section {
  white-space: normal;
  word-break: break-word;
  line-height: 1.3;
}
.consulting-menu { width: 260px; }
.consulting-menu .q-item__section {
  white-space: normal;
  word-break: break-word;
  line-height: 1.3;
}

/* Mobile Drawer */
.mobile-drawer {
  background: #fff;
}

.drawer-item-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding-right: 8px;
}

.drawer-label {
  flex: 1;
  padding: 12px 16px;
}

.drawer-header-text {
  font-size: 12px;
  font-weight: 700;
  letter-spacing: 0.08em;
  color: #222;
}

.drawer-submenu {
  background: #fafafa;
}

.drawer-submenu .q-item {
  font-size: 13px;
  color: #444;
  padding-left: 28px;
  border-bottom: 1px solid #efefef;
  min-height: 40px;
}

.drawer-submenu .q-item:last-child {
  border-bottom: none;
}

.drawer-divider {
  height: 1px;
  background: #f0f0f0;
}

.drawer-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 14px 16px;
}

.drawer-title {
  font-size: 16px;
  font-weight: 600;
  letter-spacing: 0.05em;
}

.main-footer {
  background: #2b2b2b;
  color: #fff;
}

/* top */
.footer-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 40px 0;
}

/* left */
.footer-left {
  display: flex;
  flex-direction: column;
  gap: 15px;
}

.footer-search {
  width: 220px;
  padding: 8px;
  border: none;
  outline: none;
}

/* icons */
.social-icons {
  display: flex;
  gap: 10px;
}

.icon {
  width: 35px;
  height: 35px;
  background: #3b5998; /* default blue */
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 50%;
  font-size: 14px;
  cursor: pointer;
}

.icon:nth-child(2) { background: #0077b5; } /* linkedin */
.icon:nth-child(3) { background: #1da1f2; } /* twitter */

/* right */
.footer-right h4 {
  margin-bottom: 10px;
  font-weight: 600;
}

.footer-right p {
  font-size: 14px;
  color: #ccc;
}

/* bottom bar */
.footer-bottom {
  background: #000;
  padding: 12px 0;
  font-size: 13px;
}

.footer-bottom-content {
  display: flex;
  justify-content: space-between;
}

.scroll-top-btn {
  box-shadow: 0 4px 12px rgba(0,0,0,0.2);
  transition: all 0.25s ease;
}

.scroll-top-btn:hover {
  transform: translateY(-3px);
}
</style>
