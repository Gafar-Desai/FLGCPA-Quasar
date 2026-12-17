<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Formation and Ownership Options</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">
              <div class="page-subheading">
                Formation and Ownership Options
              </div>

              <div class="page-body">
                The most important part of any journey is the first step. The decisions you make at the onset of your new business formation can have a significant impact on profit sharing, taxation, and the eventual sale or dissolution of the business.  Our Business Start-up Services can make that first step the right one.  Whether it be a simple LLC, or Sub-S formation, or Partnership, each option has its advantages and pitfalls.  Let our 40+ years of experience as business accountants AND business owners help you make the right choice.  Call Rick Balog at 904-945-1220 or email at <a class="link-orange" href="mailto:rick@flgacpa.com">rick@flgacpa.com</a>. For more information <strong>CLICK HERE</strong>.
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

.page-container {
  margin: 0 auto;
  padding: 20px 16px;
}

.bulb-image {
  float: right;
  max-width: 480px;
  margin-left: 15px;
  margin-bottom: 10px;
  border-radius: 6px;
}

.float-image {
  float: right;
  width: 350px;
  margin-left: 20px;
  margin-bottom: 10px;
  border-radius: 6px;
}

.clear-fix {
  clear: both;
}

</style>
