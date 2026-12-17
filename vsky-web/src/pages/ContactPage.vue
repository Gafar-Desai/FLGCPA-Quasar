<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Contact Your CPA</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="q-pt-none">

              <div class="page-body">
                Balog + Tamburri is committed to be more than your typical CPA Firm. Our Partners are always available to speak with you. Please feel free to call us direct.
              </div>

              <div class="page-subheading">
                Rob Tamburri, CPA/PFS, Managing Partner – Georgia, 770-853-0074
              </div>

              <div class="page-body">
                Please feel free to call us to assist you in any way. <br><br>

                Balog + Tamburri <a href="#" class="link-orange">CPA’s</a> currently has offices in Florida and Georgia:
              </div>

              <div class="page-body">
                <strong>FLORIDA LOCATIONS <br>
                  Executive Office – St. Augustine, FL <br><br>
                </strong>

                100 Center Creek Road – Suite 108
                St Augustine, FL. 32084 <br>
                Phone: 904-671-7098 <br>
                Cell: 770-853-0074 <br> <br>

                <a href="mailto:rob@flgacpa.com" class="link-orange">
                  rob@flgacpa.com
                </a>
              </div>
            </q-card-section>

            <q-card-section>
              <div class="row q-col-gutter-md items-start">

                <!-- LEFT TEXT -->
                <div class="col-12 col-sm-6">
                  <div class="page-subheading">
                    GEORGIA LOCATION <br><br>
                    Operating Office - Atlanta, GA
                  </div>

                  <div class="page-body">
                    Balog + Tamburri, CPA’s <br>
                    Five Concourse Parkway – Suite 3000 <br>
                    Atlanta, GA 30328 <br>
                    <strong>Phone:</strong> 770-804-6403 <br>
                    <strong>Cell:</strong> 770-853-0074 <br><br>

                    <a href="mailto:rob@flgacpa.com" class="link-orange">
                      rob@flgacpa.com
                    </a>
                  </div>
                </div>

                <!-- RIGHT IMAGE -->
                <div class="col-12 col-sm-6">
                  <img
                    src="~assets\contact\contact-funny.jpg"
                    alt="Team"
                    style="width: 100%;"
                  >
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
