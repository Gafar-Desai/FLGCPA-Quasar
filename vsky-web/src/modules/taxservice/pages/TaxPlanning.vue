<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Tax Planning</div>
            </q-card-section>

            <q-card-section class="q-pt-none">
              <div class="page-subheading">
                Tax Planning
              </div>

              <p class="page-body">
                Balog+Tamburri CPAs provides a team of talented, experienced tax planning professionals dedicated to helping you navigate through the constantly changing and complex trends in tax regulation. We assist businesses, individuals and non-profit organizations, with tax planning, strategy and to ensure compliance. Our demonstrated experience in a vast number of industries makes us uniquely qualified to ensure entity remains competitive and compliant. <br><br>

                At Balog+Tamburri CPAs, tax planning is an essential function that contributes enormously to the success of your company. We understand that sound, cost-effective tax advice is a critical component of your overall company strategy. Our professionals ensure the integration of the most current and effective tax strategies into your overall business plans, never losing sight of your short- and long-term goals. <br><br>

                True tax preparation is much more than filling out forms; it is a year-long planning process that includes financial decisions large and small, and includes your tax history, your current situation and your goals for the future. Remember, we work for you not the IRS – careful planning and legitimate tax strategies help ensure we work to reduce your potential tax liabilities at the Federal and State level. <br><br>

                At Balog + Tamburri, CPAs, we make the numbers count for you! <br><br>

                <a href="#" class="link-orange">Contact us today for more information.</a>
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
