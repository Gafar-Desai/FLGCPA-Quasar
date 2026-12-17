<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Exit Strategy</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="page-body">
                All businesses are formed to be sold. That is the root of Capitalism. The Gambler said “You need to know when to hold ‘em and know when to fold ‘em.”  The key is to have a set of strategies to use when it time to fold ‘em. Options include:

                <ul>
                  <li>Merger</li>
                  <li>Acquisition</li>
                  <li>Sale</li>
                  <li>Close</li>
                  <li>Go public</li>
                </ul>

                Every business is different and ever business owner’s needs and wishes are different.  Let us help you on your journey toward you exit from your creation. The decisions are difficult and can be emotional.  We can help ensure the key decisions are objective and realistic. For a true assessment of the business and an objective perspective on your exit options, call Rick Balog at 904-945-1220 or email at <a href="mailto:rick@flgacpa.com" class="link-orange">rick@flgacpa.com</a>. For more information <a href="" class="link-orange">CLICK HERE</a>.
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
