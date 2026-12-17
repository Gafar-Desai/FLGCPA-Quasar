<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Tax Problems Solved Quickly</div>
            </q-card-section>

            <q-card-section class="q-pt-none">

              <div class="float-box">
                <img src="~assets/tax-services/tax-services.jpg" class="about-image">
                <div class="image-caption">Tax Prep</div>
              </div>

              <p class="page-body">
                Our tax resolution area helps individuals and businesses in greater Atlanta, Jacksonville and St Augustine markets solve their tax troubles. <br><br>

                <a href="#" class="link-orange">Balog+Tamburri</a> CPAs can help you find the right solution to your tax debt problems including an offer in compromise, tax payment options and innocent spouse relief. We can also support payroll tax problems, non-filed tax returns, back taxes owed, and other issues with the IRS. <br><br>

                We work with Attorneys and CPAs experienced in resolving the most complex IRS challenges. If you owe back taxes or have been delinquent in filing your taxes, we can resolve your challenge.
              </p>

            </q-card-section>

            <q-card-section>
              <div class="page-subheading">
                Resolution services regarding tax problems include:
              </div>

              <p class="page-body">
                <ul>
                  <li>
                    IRS Audit Assistance
                  </li>

                  <li>
                    Back Taxes & Delinquent Tax Returns
                  </li>

                  <li>
                    IRS Liens and Levies
                  </li>

                  <li>
                    Wage Garnishment
                  </li>
                </ul>
              </p>

              <p>
                Prepare accurate tax returns that are filed on time
                Calculate estimated taxes for self-employed small business owners
                Develop tax planning strategies that reflect individual financial goals
                Electronic filing
                File Extensions and calculate estimated tax to avoid interest and penalties
                Flat Fee Pricing
              </p>

              <div class="page-subheading">
                Tax Settlement Options
              </div>

              <p class="page-body">
                <ul>
                  <li>
                    Offer In Compromise
                  </li>

                  <li>
                    Installment Agreements
                  </li>

                  <li>
                    Currently-Not-Collectible Status
                  </li>
                </ul>
                <br>
                We are committed to helping people get rid of their IRS and local tax nightmares. Call Balog + Tamburri, CPAs at 833 354 2272 for peace of mind.
              </p>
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
.float-box {
  float: right;
  width: 300px;
  margin: 0 0 10px 20px;
  text-align: center;
}

.about-image {
  width: 100%;
}

.image-caption {
  font-size: 12px;
  color: #666;
  margin-top: 4px;
}

/* clear float properly */
.page-body::after {
  content: "";
  display: block;
  clear: both;
}
</style>
