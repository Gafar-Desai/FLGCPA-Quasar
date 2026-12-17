<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">GET IN TOUCH</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="page-body">
                <!--  -->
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
