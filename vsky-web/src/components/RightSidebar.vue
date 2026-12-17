<template>
  <div>
    <!-- Search -->
    <q-card flat class="sidebar-card q-mb-md q-pa-md">
      <q-card-section>
        <div class="sidebar-title">SEARCH OUR SITE</div>
        <div class="orange-divider" />
        <q-input outlined dense placeholder="Search ..." class="q-mt-sm search-input">
          <template #append>
            <q-icon name="search" size="xs" />
          </template>
        </q-input>
      </q-card-section>
    </q-card>

    <!-- Contact Form -->
    <q-card flat class="sidebar-card q-mb-md q-pa-md">
      <q-card-section>
        <div class="text-grey-7 fs-12">Name <span class="text-red">*</span></div>
        <q-input outlined dense class="q-mb-sm form-input" />

        <div class="text-grey-7 fs-12">Email <span class="text-red">*</span></div>
        <q-input outlined dense class="q-mb-sm form-input" />

        <div class="text-grey-7 fs-12">Phone</div>
        <q-input outlined dense class="q-mb-sm form-input" />

        <div class="checkbox-label q-mb-xs">Checkbox</div>
        <q-checkbox v-model="form.audit" dense label="Audit and Accounting" class="checkbox-item" />
        <q-checkbox v-model="form.forensic" dense label="Forensic Accounting" class="checkbox-item" />
        <q-checkbox v-model="form.tax" dense label="Tax Services" class="checkbox-item" />
        <q-checkbox v-model="form.consulting" dense label="Consulting Services" class="checkbox-item" />
        <q-checkbox v-model="form.bookkeeping" dense label="Bookkeeping" class="checkbox-item" />
        <q-btn label="Send" class="send-btn" unelevated />
      </q-card-section>
    </q-card>

    <!-- Pages -->
    <q-card flat class="sidebar-card q-mb-md">
      <q-card-section>
        <div class="sidebar-title">PAGES</div>
        <div class="orange-divider" />

        <div class="pages-list q-mt-sm">
          <router-link
            v-for="page in pages"
            :key="page.path"
            :to="page.path"
            class="page-link"
          >
            {{ page.name }}
          </router-link>
        </div>
      </q-card-section>
    </q-card>

    <!-- Social -->
    <div class="social-row q-mb-md">
      <q-btn round size="sm" color="blue-6" icon="fa-brands fa-facebook-f" class="q-mr-xs" />
      <q-btn round size="sm" color="blue-9" icon="fa-brands fa-linkedin" class="q-mr-xs" />
      <q-btn round size="sm" color="grey-10" icon="fa-brands fa-x-twitter" />
    </div>

    <!-- Newsletter -->
    <q-card flat class="sidebar-card">
      <q-card-section>
        <div class="sidebar-title">THE BALOG + TAMBURRI NEWSLETTER</div>
        <div class="orange-divider" />
        <q-input
          outlined dense placeholder="Enter your email address"
          class="q-mt-sm q-mb-sm newsletter-input"
        />
        <div class="row justify-end">
          <q-btn label="Subscribe" class="subscribe-btn" unelevated />
        </div>
        <div class="feedburner-text q-mt-xs">
          Delivered by <a href="#" class="link-orange">FeedBurner</a>
        </div>
      </q-card-section>
    </q-card>

  </div>
</template>

<script setup>
import { ref } from "vue";

const form = ref({
  audit: false,
  forensic: false,
  tax: false,
  consulting: false,
  bookkeeping: false
});

const pages = [
  { name: "\"Distressed Business\" Recovery Practice", path: "/consulting-services/distressed-business" },
  { name: "About Us", path: "/about" },
  { name: "Accounting Consulting Services", path: "/consulting-services" },
  { name: "Audit and Accounting", path: "/accounting" },
  { name: "Business Plan Development", path: "/consulting-services/business-plan-development" },
  { name: "Business Startup", path: "/consulting-services/business-plan-development" },
  { name: "Business Tax Services", path: "/tax-services/business-tax-services" },
  { name: "Circle Of Services", path: "/about/circle-of-services" },
  { name: "Contact Your CPA", path: "/contact" },
  { name: "Divorce Taxation", path: "/tax-services/divorce-taxation" },
  { name: "Exit Strategy", path: "/exit-strategy" },
  { name: "Forensic Accounting + Forensic Auditing", path: "/forensic-accounting" },
  { name: "Formation and Ownership Options", path: "/formation-and-ownership-options" },
  { name: "Funding and Cash Flow Management", path: "/funding-and-cash-flow-management" },
  { name: "get in touch", path: "/phone" },
  { name: "Individual Tax Services", path: "/tax-services/individual-tax-services" },
  { name: "Kate Balog, MBA, CMA (1954 – 2020) In Memorial", path: "kate-balog" },
  { name: "Key Performance Metrics", path: "/key-performance-metrics" },
  { name: "Litigation Support Practice", path: "/litigation-support" },
  { name: "Market Assessment and Planning", path: "/market-assessment" },
  { name: "Partners & Principals", path: "/partners" },
  { name: "Product Cost System Development Practice", path: "/consulting-services/product-cost-system-development-practice" },
  { name: "Professional Development Services", path: "/consulting-services/professional-development" },
  { name: "Professional Staff", path: "/about/professional-staff" },
  { name: "ProfitPlus Total Back Office Support Services", path: "/consulting-services/profit-plus-total-back" },
  { name: "Strategic Partners", path: "/about/strategic-partners" },
  { name: "Strategic Planning and Implementation", path: "strategic-planning-and-implementation" },
  { name: "Succession Planning", path: "/succession-planning" },
  { name: "Tax Planning", path: "/tax-services/tax-planning" },
  { name: "Tax Problems Solved Quickly", path: "/tax-services/tax-problem" },
  { name: "Video Gallery", path: "/videos" }, // todo
  { name: "Virtual CFO", path: "/consulting-services/virtual-cfo" },
  { name: "White Papers", path: "/white-papers" } // todo
];
</script>

<style scoped>
.sidebar-card {
  background-color: #ffffff;
  border-radius: 0;
  box-shadow: none;
  border: 1px solid #e0e0e0;
}

.sidebar-title {
  font-size: 15px;
  font-weight: 700;
  color: #222;
  letter-spacing: 0.5px;
}

.orange-divider {
  height: 3px;
  background-color: var(--q-primary);
  margin: 15px 0 15px 0;
  width: 100%;
}

.search-input :deep(.q-field__control) {
  border-radius: 0;
  font-size: 12px;
}

.form-input :deep(.q-field__control) {
  border-radius: 0;
  font-size: 12px;
  margin-bottom: 10px;
  background: #ededed;
}

.checkbox-label {
  font-size: 11px;
  color: #666;
  margin-top: 8px;
  margin-bottom: 10px;
}

.checkbox-item {
  margin-bottom: 10px;
  display: flex;
  align-items: center;
}

.checkbox-item :deep(.q-checkbox__label) {
  font-size: 12px;
}

.send-btn {
  background-color: var(--q-primary);
  color: #fff;
  font-size: 12px;
  padding: 4px 18px;
  border-radius: 2px;
  text-transform: none;
}

/* Pages list */
.pages-list {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.page-link {
  display: block;
  font-size: 12px;
  color: #e07b2a;
  cursor: pointer;
  padding: 1px 0;
  text-decoration: none;       /* remove default link underline */
}

.page-link:hover {
  text-decoration: underline;
}

/* Social */
.social-row {
  padding: 4px 0;
}

/* Newsletter */
.newsletter-input :deep(.q-field__control) {
  border-radius: 0;
  font-size: 12px;
}

.subscribe-btn {
  background-color: var(--q-primary);
  color: #fff;
  font-size: 12px;
  padding: 4px 16px;
  border-radius: 2px;
  text-transform: none;
}

.feedburner-text {
  font-size: 11px;
  color: #666;
}
</style>
