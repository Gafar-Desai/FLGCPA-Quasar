<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">

        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">

            <!-- TITLE -->
            <q-card-section class="q-pb-none">
              <div class="page-title">Key Performance Metrics</div>
            </q-card-section>

            <!-- CONTENT -->
            <q-card-section class="">

              <div class="page-body">
                The basis on which you measure your success is known as Performance metrics or Key Performance Indicators (KPIs).  Just as your venture needs a target, your interim progress toward that target and the effectiveness of your actions to achieve that target must be measurable through objective indicators.  “Increase sales” is not measurable, “Increase Sales by 12%” is measurable.  We can assist in developing both a set of KPIs and mechanisms to objectively measure your journey toward the target. Call Rick Balog at 904-945-1220 or email at <a class="link-orange" href="mailto:rick@flgacpa.com">rick@flgacpa.com</a>. For more information <strong>CLICK HERE</strong>.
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
