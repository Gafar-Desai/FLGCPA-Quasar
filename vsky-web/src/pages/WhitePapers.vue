<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">White Papers</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="row q-col-gutter-md">
                <div class="col-8">
                  <img src="~assets/consulting/professional-development-services.jpg" alt="white paper image" class="image">
                </div>
                <div class="col-4">
                  <div class="page-body">
                    Please see our list of <br>
                    dowanloadable white paper <br><br>

                    <div class="pdf-links">
                      <a href="pdf/TaxBestPracticesBT.pdf" target="_blank" class="link-orange"><b>Tax Best Practices</b></a>

                      <a href="pdf/HowtofireyourcustomerBT.pdf" target="_blank" class="link-orange"><b>How to Fire Your Customer</b></a>

                      <a href="pdf/GettingBacktoBusinessBT.pdf" target="_blank" class="link-orange"><b>Getting Back to Business</b></a>

                      <a href="pdf/CreatingtheFraudResistantCompanyBT.pdf" target="_blank" class="link-orange">
                        <b>Creating the Fraud Resistant Company</b>
                      </a>
                    </div>
                  </div>
                </div>
              </div>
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
.image{
  width: 100%;
  max-width: 100%;
  height: auto;
  display: block;
}

.pdf-links {
  display: flex;
  flex-direction: column;
  gap: 25px;
}

</style>
