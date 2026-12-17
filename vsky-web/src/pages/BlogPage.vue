<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">

          <q-card flat class="page-card q-mb-xl">
            <q-card-section>
              <div class="page-title">Category: Blog</div>
            </q-card-section>
          </q-card>

          <!-- Blog Cards -->
          <div>
            <q-card
              v-for="blog in paginatedBlogs"
              :key="blog.id"
              flat
              bordered
              class="blog-card q-mb-lg"
            >
              <!-- Image block (only if imagepath exists) -->
              <div v-if="blog.imagepath" class="image-wrapper">
                <div class="date-badge date-badge--overlay">
                  <span class="date-day">{{ blog.dateDay }}</span>
                  <span class="date-month">{{ blog.dateMonth }}</span>
                </div>
                <q-img
                  :src="blog.imagepath"
                  class="blog-img"
                  fit="cover"
                  style="height: 220px"
                />
              </div>

              <!-- Card Body -->
              <q-card-section>

                <!-- TOP ROW (no image) -->
                <div v-if="!blog.imagepath" class="top-row">
                  <div class="date-badge date-badge--inline">
                    <span class="date-day">{{ blog.dateDay }}</span>
                    <span class="date-month">{{ blog.dateMonth }}</span>
                  </div>
                  <div class="top-text">
                    <div class="blog-by">By {{ blog.blogby }}</div>
                    <div class="blog-title">{{ blog.title }}</div>
                  </div>
                </div>

                <!-- With image -->
                <div v-if="blog.imagepath" class="text-block">
                  <div class="blog-by">By {{ blog.blogby }}</div>
                  <div class="blog-title">{{ blog.title }}</div>
                </div>

                <!-- FULL WIDTH CONTENT -->
                <div class="full-content">
                  <div class="blog-description">{{ blog.description }}</div>
                  <div class="continue-reading">
                    Continue Reading
                    <q-icon name="arrow_forward" size="13px" class="q-ml-xs" />
                  </div>
                </div>

              </q-card-section>

              <!-- Footer -->
              <q-separator />
              <q-card-section class="card-footer">
                <q-icon name="folder_open" size="15px" color="grey-6" />
                <span class="footer-text">Posted in Blog</span>
              </q-card-section>

            </q-card>
          </div>

          <!-- Pagination -->
          <div class="pagination-wrapper">
            <q-pagination
              v-model="currentPage"
              :max="totalPages"
              :max-pages="6"
              boundary-numbers
              direction-links
              color="orange-8"
              active-color="orange-8"
              @update:model-value="onPageChange"
            />
          </div>

        </div>

        <!-- Right Column -->
        <div class="col-12 col-md-4">
          <RightSidebar />
        </div>

      </div>
    </div>
  </q-page>
</template>

<script setup>
import RightSidebar from "src/components/RightSidebar.vue";
import { ref, computed } from "vue";

const BLOGS_PER_PAGE = 5;
const currentPage = ref(1);

const blogs = ref([
  {
    id: "1",
    dateDay: "21",
    dateMonth: "JAN",
    imagepath: "",
    blogby: "Rob Tamburri",
    title: "Child Tax Credit Reminder",
    description:
      "Seems like many of our younger clients had children last year — under the current tax law (2020) babies bring $2,000 child credits to your tax return. This is a significant benefit that many new parents overlook when filing their taxes."
  },
  {
    id: "2",
    dateDay: "09",
    dateMonth: "FEB",
    imagepath: "https://images.unsplash.com/photo-1556761175-5973dc0f32e7?w=800&q=80",
    blogby: "Rob Tamburri",
    title: "Corporations and Pass-Through Entities: Entity Selection: Fifth in a Series",
    description:
      "The current tax reform has made business entity selection for new and existing businesses quite complicated for C corporations, and other pass-through entities like S corporations, partnerships, and sole proprietors."
  },
  {
    id: "3",
    dateDay: "15",
    dateMonth: "MAR",
    imagepath: "",
    blogby: "Rob Tamburri",
    title: "Tax Planning Tips for Small Business Owners in 2024",
    description:
      "As a small business owner, tax planning should be a year-round activity, not just something you scramble to address in April. There are numerous deductions and strategies available that can significantly reduce your tax burden."
  },
  {
    id: "4",
    dateDay: "02",
    dateMonth: "APR",
    imagepath: "https://images.unsplash.com/photo-1454165804606-c3d57bc86b40?w=800&q=80",
    blogby: "Rob Tamburri",
    title: "Understanding the New IRS Guidelines for Remote Work Deductions",
    description:
      "With remote work becoming a permanent fixture for millions of Americans, the IRS has updated its guidelines around home office deductions and related expenses. This article breaks down who qualifies and what you can deduct."
  },
  {
    id: "5",
    dateDay: "18",
    dateMonth: "MAY",
    imagepath: "",
    blogby: "Sarah Mitchell",
    title: "Retirement Account Contribution Limits for 2024",
    description:
      "The IRS has announced updated contribution limits for 401(k), IRA, and Roth IRA accounts in 2024. Knowing these limits can help you maximize your tax-advantaged savings and plan more effectively for retirement."
  },
  {
    id: "6",
    dateDay: "30",
    dateMonth: "MAY",
    imagepath: "https://images.unsplash.com/photo-1579621970563-ebec7560ff3e?w=800&q=80",
    blogby: "Sarah Mitchell",
    title: "How to Handle Cryptocurrency Gains and Losses on Your Tax Return",
    description:
      "Crypto is now firmly in the IRS's crosshairs. Whether you traded Bitcoin, received NFT royalties, or earned staking rewards, each event may be a taxable transaction. Here's what you need to report and how to calculate your basis."
  },
  {
    id: "7",
    dateDay: "12",
    dateMonth: "JUN",
    imagepath: "",
    blogby: "Rob Tamburri",
    title: "Estate Planning Basics: Why Every Adult Needs a Will",
    description:
      "Many people put off estate planning, assuming it's only for the wealthy or elderly. But dying without a will — known as dying intestate — means the state decides how your assets are distributed, often against your wishes."
  },
  {
    id: "8",
    dateDay: "25",
    dateMonth: "JUN",
    imagepath: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=800&q=80",
    blogby: "Sarah Mitchell",
    title: "Mid-Year Tax Checkup: Are You on Track to Avoid a Big Bill in April?",
    description:
      "Don't wait until tax season to discover you owe thousands. A mid-year tax checkup lets you review your withholding, estimated payments, and deductions so you can make adjustments while there's still time to act."
  },
  {
    id: "9",
    dateDay: "08",
    dateMonth: "JUL",
    imagepath: "",
    blogby: "Rob Tamburri",
    title: "The Qualified Business Income (QBI) Deduction Explained",
    description:
      "Self-employed individuals and pass-through entity owners may qualify for the 20% QBI deduction introduced by the Tax Cuts and Jobs Act. Learn who qualifies, how to calculate it, and the income thresholds that apply."
  },
  {
    id: "10",
    dateDay: "22",
    dateMonth: "AUG",
    imagepath: "https://images.unsplash.com/photo-1563986768609-322da13575f3?w=800&q=80",
    blogby: "Sarah Mitchell",
    title: "Back-to-School Tax Breaks: Education Credits and Deductions You May Be Missing",
    description:
      "From the American Opportunity Credit to the Lifetime Learning Credit and student loan interest deductions, there are several education-related tax breaks available. Find out which ones apply to your situation and how to claim them."
  }
]);

const totalPages = computed(() =>
  Math.ceil(blogs.value.length / BLOGS_PER_PAGE)
);

const paginatedBlogs = computed(() => {
  const start = (currentPage.value - 1) * BLOGS_PER_PAGE;
  return blogs.value.slice(start, start + BLOGS_PER_PAGE);
});

function onPageChange () {
  window.scrollTo({ top: 0, behavior: "smooth" });
}
</script>

<style scoped>
.page-container {
  margin: 0 auto;
  padding: 20px 16px;
}

/* ── Card shell ── */
.blog-card {
  width: 100%;
  border-radius: 4px !important;
  background: #ffffff;
  border: 1px solid #e0e0e0 !important;
  overflow: hidden;
}

/* ── Image block ── */
.image-wrapper {
  position: relative;
  width: 100%;
}

.blog-img {
  width: 100%;
  display: block;
}

/* ── Shared badge shape ── */
.date-badge {
  width: 52px;
  flex-shrink: 0;
  background-color: #d9512c;
  color: #fff;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 6px 0 16px;
  clip-path: polygon(0 0, 100% 0, 100% 78%, 50% 100%, 0 78%);
}

.date-badge--inline {
  margin-top: -16px;
  margin-left: -17px;
  margin-right: 16px;
  position: static;
  align-self: flex-start;
}

.date-badge--overlay {
  position: absolute;
  top: 0;
  left: 0;
  z-index: 3;
}

.date-day {
  font-size: 20px;
  font-weight: 700;
  line-height: 1.1;
}

.date-month {
  font-size: 10px;
  font-weight: 700;
  letter-spacing: 0.8px;
  text-transform: uppercase;
}

/* ── Card body ── */
.card-body {
  flex-direction: row;
  align-items: flex-start;
}

/* ── Text block ── */
.text-block {
  flex: 1;
  min-width: 0;
  text-align: left;
}

/* ── Typography ── */
.blog-by {
  font-style: italic;
  color: #666;
  font-size: 12.5px;
  margin-bottom: 4px;
}

.blog-title {
  font-weight: 700;
  font-size: 17px;
  color: #1a1a1a;
  line-height: 1.45;
  margin-bottom: 10px;
}

.blog-description {
  font-size: 15px;
  color: #444;
  line-height: 1.65;
  margin-bottom: 12px;
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

/* ── Continue reading ── */
.continue-reading {
  display: inline-flex;
  align-items: center;
  color: #d9512c;
  font-size: 13px;
  font-weight: 500;
  cursor: pointer;
  transition: opacity 0.18s;
}

.continue-reading:hover {
  opacity: 0.7;
}

/* ── Footer ── */
.card-footer {
  padding: 10px 20px !important;
  display: flex;
  align-items: center;
  gap: 6px;
}

.footer-text {
  font-size: 12.5px;
  color: #777;
}

.top-row {
  display: flex;
  align-items: flex-start;
  margin-bottom: 10px;
}

/* ── Pagination ── */
.pagination-wrapper {
  display: flex;
  justify-content: center;
  padding: 24px 0 32px;
}
</style>
