<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Litigation Support Practice</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="q-pt-none">
              <div class="page-heading">
                Litigation Support Practice
              </div>

              <div class="page-body">
                With business more complex than ever before and the risk of litigation increasing, you need an expert on your side to help resolve any dispute quickly, while delivering the best possible outcome for you. B+T’s Forensic Accountants has extensive forensic accounting expertise and provides a range of investigative services for contractual and commercial disputes, forensic investigations, valuations, individual and family disputes. Our Litigation Support Practice can help your business today. <br><br>

                <a href="#" class="link-orange">Click Here for Fact Sheet</a><br>
                For More Information call Rick Balog, CPA/CFF, Managing Partner at 904-945-1220 <br>

                <!-- <div class="page-subheading">
                  Consulting Services Links:
                </div>

                <ul>
                  <li>
                    <a href="#" class="link-orange">Total Back Office Support Practice</a>
                  </li>
                  <li>
                    <a href="#" class="link-orange">What is a Virtual CFO?</a>
                  </li>
                  <li>
                    <a href="#" class="link-orange">Forensic Accounting + Forensic Auditing Practice</a>
                  </li>
                  <li>
                    <a href="#" class="link-orange">Litigation Support Practice</a>
                  </li>
                  <li>
                    <a href="#" class="link-orange">Litigation Support Practice</a>
                  </li>
                  <li>
                    <a href="#" class="link-orange">Product Cost System Development Practice</a>
                  </li>
                  <li>
                    <a href="#" class="link-orange">Administrative Support Practice</a>
                  </li>
                </ul> -->
                <ConsultingServicesLinks />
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
import ConsultingServicesLinks from "src/components/ConsultingServicesLinks.vue";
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
