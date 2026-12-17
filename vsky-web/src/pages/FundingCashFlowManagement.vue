<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Funding and Cash Flow Management</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="page-body">
                Access to capital and investors is the lifeblood of every new venture.  In addition, the effective management of that capital is critical in every stage of business development.  We have over 40 years of experience assisting our clients I the effective management of capital and cash.  We can offer our Total Back Office Support, Fractional CFO Services, our connections with investors and capital markets, just to make a few.  Let us assist you in obtaining the capital for you new venture or maintaining that life blood through lines of credit and other capital vehicles.  Call Rick Balog at 904-945-1220 or email at <a href="mailto:rick@flgacpa.com" class="link-orange">rick@flgacpa.com</a>. For more information <strong>CLICK HERE</strong>.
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
