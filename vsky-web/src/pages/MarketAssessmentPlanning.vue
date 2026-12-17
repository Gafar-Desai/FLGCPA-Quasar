<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Market Assessment and Planning</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="page-body">
                A Market Assessment allows your business venture to understand the true size and nature of your potential customer base of allows you to answer the following questions:

                <ul>
                  <li>
                    What is the potential size of my market?
                  </li>

                  <li>
                    What are the key drivers that create my market potential?
                  </li>

                  <li>
                    What drives my potential customers to buy my product?
                  </li>

                  <li>
                    What factors do I need to know to forecast my potential sales?
                  </li>

                  <li>
                    How does my market size and share impact my ability to access capital?
                  </li>

                  <li>
                    What strategies can I employ to achieve my business objectives; short and long term?
                  </li>

                  <li>
                    What is my potential price Point?
                  </li>
                </ul>
                <br>

                Let us help you answer these and many more questions BEFORE you venture out.  Call Rick Balog at 904-945-1220 or email at <a href="mailto:rick@flgacpa.com" class="link-orange">rick@flgacpa.com</a>. For more information <strong>CLICK HERE</strong>.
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
