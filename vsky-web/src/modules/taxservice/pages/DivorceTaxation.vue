<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Divorce Taxation</div>
            </q-card-section>

            <q-card-section class="q-pt-none">
              <div class="page-subheading">
                Divorce Taxation
              </div>

              <p class="page-body">
                Divorce is an exhausting and complicated process. Unfortunately, taxes are a major part of this major transition – in addition to being emotionally painful and exhausting. Divorce taxation can present several complicated accounting, business and tax-related issues. The process presents many disputes which can require extensive valuation or forensic accounting to uncover hidden or missing assets. Balog+Tamburri CPAs marital dissolution specialists can work closely with family law attorneys to examine all financial aspects of your divorce situation. <br><br>

                Here are some key tax tips to keep in mind if you get divorced or separated:
              </p>

              <div class="page-subheading">
                Child Support
              </div>

              <p class="page-body">
                If you pay child support, you can’t deduct it on your tax return. If you receive child support, the amount you receive is not taxable.
              </p>

              <div class="page-subheading">
                Alimony
              </div>

              <p class="page-body">
                Taxation of alimony on federal returns changed because of the Tax Cuts and Job Act of 2017. Today alimony or separate maintenance agreements dated January 1, 2019 or later are not tax-deductible by the person paying alimony. The person receiving alimony does not have to report the alimony received as taxable income. This is a major change from prior law, which required the recipient to include such income and allowed an above-the-line deduction to the payor.
                Alterations to divorce agreements signed before January 1, 2019 may have new tax implications and could fall under these new rules.
              </p>

              <div class="page-subheading">
                Spousal IRA
              </div>

              <p class="page-body">
                If you get a final decree of divorce or separate maintenance by the end of your tax year, you can’t deduct contributions you make to your former spouse’s traditional IRA. You may be able to deduct contributions you make to your own traditional IRA.
              </p>

              <div class="page-subheading">
                Name Changes
              </div>

              <p class="page-body">
                If you change your name after your divorce, notify the Social Security Administration of the change. The name on your tax return must match SSA records. A name mismatch can delay your refund.
              </p>

              <div class="page-subheading">
                Who Claims the Children?
              </div>

              <p class="page-body">
                Be sure to work out who will claim the children as dependents and for which years. Your lawyer can help you come up with a reasonable agreement ahead of time. Beware that if each ex-spouse claims the same dependents on his or her returns, it can delay filing and refunds.
              </p>

              <div class="page-subheading">
                Filing Status
              </div>

              <p class="page-body">
                Depending on when you separated or divorced, your filing status may be married or single. It’s important to speak with Balog+Tamburri CPAs to figure which is the most advantageous for tax purposes. After the divorce is finalized, you may qualify to file as Head of Household depending on a number of factors. <br><br>

                Being proactive and understanding your tax situation can possibly save you substantial taxes during and long after your divorce is final.
                <br><br>

                <a href="https://divorce911.com/" target="_blank">
                  <img src="~assets\divorce-taxation\divorce-911-logo.jpg" alt="Divorce911" style="max-width: 300px; max-height: 100px;">
                </a> <br>

                <a href="#" class="link-orange">
                  Balog + Tamburri
                </a>
                is proud to be a part of the group Divorce911, located in Atlanta, GA. For more information, please click on the logo.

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

.page-container {
  margin: 0 auto;
  padding: 20px 16px;
}

/* keep */
.about-image {
  width: 100%;
  max-height: 320px;
  object-fit: cover;
}

/* keep */
.image-caption {
  text-align: center;
  font-size: 12px;
  color: #666;
  margin-top: 4px;
}
</style>
