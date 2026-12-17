<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Virtual CFO</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="q-pt-none">
              <div class="page-heading">
                What is a Virtual CFO?
              </div>

              <div class="page-body">
                Our Virtual CFO Practice provides a symphony of concepts, methods and processes to help arrive at the right business decision. Using information from multiple sources and applying experience and assumptions, we help you develop an accurate understanding of business dynamics as they impact your unique circumstances. We gather, manage and analyze data to produce information that is distributed to your management group throughout the organization to improve strategic and tactical decisions. <br><br>

                <ul>
                  <li>
                    <strong>What if you had access to a highly-skilled, financial specialist – available when, and only when you need one to help grow your business and increase profits without the additional overhead of a full-time employee?</strong>
                  </li>

                  <li>
                    <strong>
                      What if you had someone to provide the right Business Intelligence to help you arrive at the right decision at the right time?
                    </strong>
                  </li>
                </ul>
              </div>
            </q-card-section>

            <q-card-section>
              <q-img
                src="~assets\consulting\Virtual-CFO.jpg"
                class="about-image"
              />
            </q-card-section>

            <q-card-section>
              <div class="page-body">
                As your Virtual CFO, we provide you the right information to help you make the difficult decisions. <br><br>

                We will:

                <ul>
                  <li>
                    Help manage your cash flow to ensure your company has adequate working capital for growth.
                  </li>

                  <li>
                    Attend key meetings with bankers, insurance brokers, and others.
                  </li>

                  <li>
                    Provide you with budgets, analyses, and forecasts on demand.
                  </li>

                  <li>
                    Be your Financial Support Team to eliminate business challenges.
                  </li>

                  <li>
                    Help you design, install and manage the accounting policies, procedures, and job descriptions essential for your company’s smooth financial operation.
                  </li>

                  <li>
                    Help develop your strategic growth plans.
                  </li>
                  <li>
                    Be your accounting function, or supervise your own bookkeepers.
                  </li>

                  <li>
                    Attend Board Meetings, meet with your outside investors while remaining objective and independent.
                  </li>
                </ul>

                All for a monthly Fixed Fee. No hourly billings for phone calls, no “Nickel-Dime” tricks. Just professional services at a reasonable cost. <a href="#" class="link-orange">Click Here for Fact Sheet</a> <br>
                For More Information call Rob Tamburri, CPA/PFS, Managing Partner at 770-853-0074
              </div>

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
