<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Product Cost System Development Practice</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="q-pt-none">
              <div class="page-heading">
                Product Cost System Development
              </div>

              <div class="page-body">
                Our Product Cost System Development Team defines your true service delivery or manufacturing process flows. We identify the unique events that make you spend money. We are committed to “Profit Enhancement”, not just rampant cost cutting. We analyze the causes of overhead; how your conversion processes consume overhead; and the benefit each product receives. Then, rather than just allocating it better, we envision changes to eliminate the need for overhead. We provide you with future-looking, profit enhancing recommendations that your team can implement. <br> <br>

                <a href="#" class="link-orange">Click Here for Fact Sheet</a> <br>
                For More Information call Rick Balog, CPA/CFF, Managing Partner at 904-945-1220
              </div>
            </q-card-section>

            <q-card-section>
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
