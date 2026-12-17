<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Accounting Consulting Services</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="q-pt-none q-mb-xl">
              <img src="~assets\logo\logo2.png" style="float: left; width: 200px; margin-right: 35px; margin-bottom: 20px;">

              <p class="page-heading">
                Your success and profitability is the key driver of our Accounting Consulting Services
              </p>
            </q-card-section>

            <q-card-section>
              <p class="page-body">
                Accounting Consulting ServicesIt is as simple as that. We eliminate the
              </p>

              <div class="bulb-image">
                <img src="~assets\consulting\bulb.jpg" style="float: right; max-width: 100%; margin-right: 10px;">
              </div>

              <p class="page-body">
                Accounting Consulting ServicesIt is as simple as that. We eliminate the frustrations and the day-to-day grind of business ownership that deals with accounting or consulting services. While most business owners and new entrepreneurs see today’s economy as a challenge or even an outright threat, the professionals at Balog + Tamburri, CPA’s see it in the same light as the top American business entrepreneurs – a unique opportunity to enhance their profits by building on what made them great in the first place. If you are truly committed to gaining ground in this period of opportunity while others are running for the hills, do what your competition is not doing. <br><br>

                This is what differentiates Balog + Tamburri, CPA’s (B+T) from the rest of the pack. We work with you and your key people to create a portrait of the total company and show you how to INCREASE PROFITS while your competition is just cutting costs. Using our unique ProfitPlus Framework, we create a profit-focused business plan that is custom-designed for your business, your environment, and your market. At B+T we understand that being unique is what makes you successful. Cookie-Cutter solutions are for the “also-ran” companies. We look at each business as a unique opportunity to become the foremost provider of your specific product. <br><br>

                For the past 25 years, we at B+T have consistently sought unique solutions to companies in an ever-changing business environment. Like snowflakes, no two companies are alike. That is also what differentiates us from the pack – we have no allegiances to any “Solutions” vendor. We look for the environment that is right for you, not us. <br><br>

                If you strive to become one of America’s best small and medium-sized businesses, now is the time to take action and maximize the return of your investment in Economic, Intellectual and Human Capital. Let’s work together to maximize the benefits of your company’s synergies and take full advantage of today’s new opportunities. <br><br>
              </p>

              <div class="page-heading">
                Our Approach to Client Service
              </div>

              <p class="page-body">
                We jointly endeavor to arrive at workable and integrated solutions to the issues you face today, while never losing sight of the dynamic issues of tomorrow. We work to transfer our know-how and experiences to your staff. Unlike other firms that propose a long-term, capital-draining relationship, we strive to arrive at innovative solutions on a control-based, profit-oriented basis. <br><br>

                While most firms use your organization to train their professional staff, every B+T professional brings more than ten years of direct experience in their respective field of specialization. They are known for their accomplishments as industry leaders, educators, and consultants. Together, we provide our clients with consultative services that exceed your expectations. <br><br>

                All our Consulting Practice services employ a proprietary, structured Ten-Step Process that ensures that our “profit-enhancement” focus is an integral aspect of every engagement. This Process focuses on the development of control-based, cost effective solutions that identify and eliminate the root causes of our client’s challenges, not just a “Quick Fix.” Past successes, range of clients and longevity in the market stands to prove that our approach continues to result in long-lasting, systemic, solutions to our client’s immediate challenge, as well as an effective prevention against future similar challenges. <br><br>

                For More Information call Rob Tamburri, CPA/PFS, Managing Partner at 770-853-0074.
              </p>

              <!-- <div class="page-subheading">
                Consulting Services Links:
              </div>

              <div class="page-body">
                <ul>
                  <a href="#" class="link-orange">
                    <li>
                      Total Back Office Support Practice
                    </li>
                  </a>
                  <a href="#" class="link-orange">
                    <li>
                      What is a Virtual CFO?
                    </li>
                  </a>
                  <a href="#" class="link-orange">
                    <li>
                      Forensic Accounting + Forensic Auditing Practice
                    </li>
                  </a>
                  <a href="#" class="link-orange">
                    <li>
                      Litigation Support Practice
                    </li>
                  </a>
                  <a href="#" class="link-orange">
                    <li>
                      “Distressed Business” Recovery Practice
                    </li>
                  </a>
                  <a href="#" class="link-orange">
                    <li>
                      Product Cost System Development Practice
                    </li>
                  </a>
                  <a href="#" class="link-orange">
                    <li>
                      Administrative Support Practice
                    </li>
                  </a>
                </ul>
              </div> -->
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
