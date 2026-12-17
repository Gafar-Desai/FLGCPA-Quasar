<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">About Us</div>
            </q-card-section>

            <q-card-section>
              <q-img
                src="~assets/about-us/about-us-pic.jpg"
                class="about-image"
              />
              <div class="image-caption t">Virtual CFO Accounting services</div>
            </q-card-section>

            <q-card-section class="q-pt-none">
              <h2 class="page-heading">
                A CPA Firm that brings you over 30 years of experience in Virtual CFO,
                bookkeeping, accounting, tax, and financial management
              </h2>

              <p class="page-body">
                While many CPA firms talk about serving clients, we do more than that. Our CPA professionals provide the
                catalyst that helps make your company grow and good things happen. Our 30+ years of CPA experience
                allows us to create solutions to the challenges you face today while always keeping our eye on the future.
                As you strive to move your business to the next level, we hope you will think of Balog + Tamburri CPAs as
                your <a href="#" class="link-orange">Virtual CFO</a>.
              </p>

              <h2 class="page-subheading">
                As your CPA, we establish a relationship as your "Partner in Success."
              </h2>

              <p class="page-body">
                Relationships and ideas don't grow by chance — they flourish as a result of hard work and mindful
                nurturing. Balog + Tamburri CPAs strive to create an environment where professional relationships can
                prosper together. As your "Partner in Success," our CPAs guide you toward your long-term goals, while
                always focusing on your short-term needs. We help you meet the challenges presented by your specialized
                accounting needs. Our ProfitPlus Total Back Office Support services everything from on site or remote
                bookkeeping services, QuickBooks Advisory services, total business and income tax planning and tax
                preparation, to or Virtual CFO Accounting services. We work with your "circle of experts," including your
                staff, attorneys, bankers, and financial advisors. As your CPA Firm, Balog + Tamburri gives you total peace
                of mind.
              </p>

              <h3 class="page-subheading">
                Your CPA's relationship with your "Circle of Advisors" is the key to financial success
              </h3>

              <p class="page-body">
                Legislative and economic changes are inevitable and unavoidably tied to our personal, business, and
                financial lives. Now, more than ever, it is critical to have a CPA Firm like Balog + Tamburri to bring clarity to
                complicated rules, innovation to help eliminate tax traps and the experience to help you do what you do
                best — grow your business and profits.
              </p>

              <p class="page-body">
                All client matters are handled with the strictest confidence and the highest ethical standards. Ethics remain
                the core of who we are.
              </p>
            </q-card-section>
          </q-card>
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
</script>

<style scoped>

.page-container {
  margin: 0 auto;
  padding: 20px 16px;
}

/* keep */
.about-image {
  width: 100%;
  max-height: 320px;
  object-fit: cover;
}

/* keep */
.image-caption {
  text-align: center;
  font-size: 12px;
  color: #666;
  margin-top: 4px;
}
</style>
