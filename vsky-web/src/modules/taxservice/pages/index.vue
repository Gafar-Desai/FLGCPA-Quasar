<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Tax Services</div>
            </q-card-section>

            <q-card-section>
              <q-img
                src="~assets/tax-services/tax-services.jpg"
                class="about-image"
              />
            </q-card-section>

            <q-card-section class="q-pt-none">
              <div class="page-heading">
                Tax Services
              </div>

              <p class="page-body">
                Balog+Tamburri CPAs provides a team of talented and experienced tax professionals, who are knowledgeable of the constantly changing, and complex trends, in tax services and regulations. Read below to find out how Balog + Tamburri CPAs can assist you
              </p>

              <div class="page-subheading">
                Tax Preparation & Consulting
              </div>

              <p class="page-body">
                Balog+Tamburri CPAs provides a team of talented, experienced tax professionals dedicated to helping you navigate through the constantly changing and complex trends in tax regulation. We assist businesses, individuals and non-profit organizations, with tax planning, strategy and to ensure compliance. Our demonstrated experience in a vast number of industries makes us uniquely qualified to ensure entity remains competitive and compliant.
                <br><br>

                At Balog+Tamburri CPAs, tax planning is an essential function that contributes enormously to the success of your company. We understand that sound, cost-effective tax advice is a critical component of your overall company strategy. Our professionals ensure the integration of the most current and effective tax <a href="" class="link-orange">strategies</a> into your overall business plans, never losing sight of your short- and long-term goals.
                <br><br>

                Our Services Include:
                <ul>
                  <li>
                    Federal, state and local tax compliance, review and preparation
                  </li>
                  <li>
                    Business and individual tax planning and preparation
                  </li>
                  <li>
                    Projecting the tax impact of changes in accounting methods, legal organization and financial reporting
                  </li>
                  <li>
                    Constant updates on new tax laws and regulations
                  </li>
                  <li>
                    Professional representation during tax audits
                  </li>
                </ul>
              </p>

              <div class="page-subheading">
                Tax Problems
              </div>

              <p class="page-body">
                We are sensitive to the struggles of small businesses today. If you or your business can’t pay what it owes we can handle the resolution of controversies with the federal and state revenue authorities when an audit letter arrives.
              </p>

              <div class="page-subheading">
                International Tax
              </div>

              <p class="page-body">
                Whether you're a U.S. corporation with overseas operations or a business or individual needing tax assistance for U.S. residents working abroad (including foreign citizens working in the U.S.A.) Balog + Tamburri CPA's can help you plot a course through cross-border taxation issues.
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
