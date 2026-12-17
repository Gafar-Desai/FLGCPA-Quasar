<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Succession Planning</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="page-body">
                The long-term sustainability of any business is the strategies it employs to develop leadership within the ranks to enable it to hand down leadership roles as people phase out of the business.  Succession planning ensures that businesses continue to run smoothly and without interruption, after important people move on to new opportunities, retire, or pass away. We can direct you to the right resources to ensure that your people have the skills and know-how to maintain the grow the company toward they long-term strategic vision. Call Rick Balog at 904-945-1220 or email at <a href="mailto:rick@flgacpa.com" class="link-orange">rick@flgacpa.com</a>. For more information <strong>CLICK HERE</strong>.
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
