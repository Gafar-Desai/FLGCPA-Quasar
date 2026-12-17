<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Strategic Partners</div>
            </q-card-section>

            <q-card-section class="q-pt-none">
              <div class="page-heading">
                Balog + Tamburri Strategic Partners
              </div>

              <p class="page-body">
                At Balog + Tamburri, CPAs, we have created strategic partners and alliances with several knowledgeable and reputable companies in our industry. Here are a few of those businesses and groups.
              </p>

              <div class="partner-block">

                <!-- IMAGE -->
                <img
                  src="~assets/strategic-partners/ArcLogo.jpg"
                  class="partner-img"
                  alt="ARC Consulting"
                >

                <!-- TEXT -->
                <a href="https://www.arcconsultinggroup.com/" class="link-orange">The ARC Consulting Group, Inc.</a>

                <p class="page-body q-mt">
                  The ARC Consulting Group, Inc. is an operating unit of Balog + Tamburri, CPAs.
                  Through ARC, we provide professional development programs to our international client base.
                  ARC has over 30 years of professional development program development and presentation experience.
                  We provide customized training and continuing education for groups of 1 to 100 at your location or at one of our training centers in Florida and Georgia.
                </p>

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

.partner-img {
  float: left;
  width: 330px;
  margin: 0 20px 10px 0;
}

.partner-title {
  color: #e25b2a;
  font-size: 16px;
  margin-bottom: 10px;
}

.partner-block::after {
  content: "";
  display: block;
  clear: both;
}

</style>
