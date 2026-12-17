<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">
                Professional Staff
              </div>
            </q-card-section>

            <q-card-section class="q-pt-none">
              <h2 class="page-heading">
                Balog + Tamburri Professional Staff
              </h2>

              <p class="page-body">
                Balog and Hodges, CPAs is an operating entity within the Firm, and serves the Firm by providing <strong>Tax Preparation services</strong>, <router-link to="/accounting" class="link-orange">
                  Bookkeeping
                </router-link>, Payroll, Payroll Tax processing and Sales Tax processing for the Firm's ever-expanding client base in our Cross City, FL Operating Office.
              </p>

              <p class="page-body">
                The key to our excellence in Client Service is our professional staff. Our accountants, Bookkeepers and Administrative Professionals provide our clients with an unparrelled degree of client dedication and care. They are always available to answer questions, provide information and support
              </p>

              <div class="page-subheading">
                Anne G. Hodges, CPA/MBA Tax Manager
              </div>

              <p class="page-body">
                Ann serves as Tax Manager for the Cross City and Jacksonville Offices of Balog + Tamburri, CPAs. Anne’s experience in accounting and taxes spans more than 40 years. Anne was the founder of Anne G. Hodges, CPAs prior to merging with our Firm in 2019. She has served a variety of nonprofits, individuals and small businesses.
              </p>

              <p class="page-body">
                Anne's passion is helping clients grow their business by understanding their business and providing them with the key information to assist in their decision-making process. Her focus is on the business’ outlook for the future and her client’s success. Anne works to customize the individual tax situation and their accounting procedures and systems to each client’s specific needs and demands. As an experienced tax professional she can take the anxiety out of taxes for your business and provide insights into your unique situation. This allows our owners to do what they do best and leave the number headaches to someone else.
              </p>

              <div class="page-subheading">
                Melanie Pence serves the Firm as Office Manager of the Cross city, FL Operating Office.
              </div>

              <p class="page-body">
                Melanie has been with the Firm for over 25 years, including 23 years with Anne G. Hodges, CPA prior to the merger. Ms. Pence is responsible for the Administrative Management of the Cross City Operating Office. Ms. Pence is the Firm’s Senior Payroll Advisor serving the Payroll, Payroll Tax and Sales Tax needs of our clients throughout all four offices of the Firm.
              </p>

              <div class="page-subheading">
                Felicia Smith <br>
                Senior Accountant / Tax Accountant
              </div>

              <p class="page-body">
                Felicia has seven years experience working in the accounting field and is a senior accountant at Balog + Hodges, CPA. Felicia performs direct interface with our client base in the maintenance of their accounting records. She is also a Senior Tax Accountant, specializing in personal and Small Business taxation. A graduate of Saint Leo University. Felicia holds a Master’s Degree in Accounting. Felicia is currently working on obtaining her Certified Public Accountant (CPA) license and expanding her knowledge and experience in both the accounting and personal/business taxation fields. Felicia lives at home with her husband and three children.
              </p>

              <div class="page-subheading">
                Teresa Cecil Senior Accountant
              </div>

              <p class="page-body">
                Teresa is a seasoned bookkeeper and former customer service manager. Teresa has been with the Firm for more than 10 years and is responsible for the total financial management of many of our client’s operations. From day to day payroll and invoice processing to bookkeeping and financial analysis, Teresa plays an integral role in our Profit Plus total back office solutions.
              </p>

              <div class="page-subheading">
                Jan Gordon
              </div>

              <p class="page-body">
                Jan serves the Firm as Receptionist and also performs bookkeeping duties as required. Jan has been with the Firm for over 15 years and key to our commitment to first quality client service.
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
