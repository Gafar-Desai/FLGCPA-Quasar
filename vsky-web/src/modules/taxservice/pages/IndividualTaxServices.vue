<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Individual Tax Services</div>
            </q-card-section>

            <q-card-section class="q-pt-none">
              <div class="page-subheading">
                Individual Tax Services
              </div>

              <p class="page-body">
                At 75,000 pages and growing, there’s no doubt that the federal tax code is complex. Even the IRS thinks that it’s the most serious problem facing taxpayers today. For many individual taxpayers, the increasingly complex federal and state tax codes translates into complicated tax returns that require more forms to be filled out with every passing year–and even more time to complete <br><br>

                Unfortunately, tax returns are a fact of life. And whether you enjoy doing your taxes or not, most people are required to file a tax return every year. <br><br>

                While it may be tempting to use on-line tax preparation software, it’s not always the best choice. You could be missing out on a deduction just because you don’t understand the question. Or, you might not realize that there was is a mistake on your tax return and that your refund is larger than what is proper.  In essence, you don’t know what you don’t know. If that’s the case, you’ll be hearing from the IRS. And the IRS is unforgiving!
              </p>

              <div class="page-subheading">
                We’re on Your Side.
              </div>

              <p class="page-body">
                As your trusted advisor, we evaluate your <a href="#" class="link-orange">individual tax</a> situation and guide you through any tax challenges that develop. Our goal is to minimize your tax liability so that you can keep more of your hard-earned money. It’s also our job to stay up-to-date on current federal and state tax laws through continuing education and we use our in-depth knowledge of tax codes when we prepare your individual tax returns–so you don’t miss out on any tax credits and deductions that you are entitled to take. Here’s what else we do for you:
              </p>

              <div class="page-subheading">
                Tax Preparation Services for Individuals
              </div>

              <p class="page-body">
                <ul>
                  <li>
                    Prepare accurate tax returns that are filed on time
                  </li>
                  <li>
                    Calculate estimated taxes for self-employed small business owners
                  </li>
                  <li>
                    Develop tax planning strategies that reflect individual financial goals
                  </li>
                  <li>
                    Electronic filing
                  </li>
                  <li>
                    File Extensions and calculate estimated tax to avoid interest and penalties
                  </li>
                  <li>
                    Flat Fee Pricing
                  </li>
                </ul>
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
