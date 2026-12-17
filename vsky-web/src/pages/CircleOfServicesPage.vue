<template>
  <q-page class="bg-color">
    <div class="page-container container">
      <div class="row q-col-gutter-md">
        <!-- Left Column -->
        <div class="col-12 col-md-8">
          <q-card flat class="page-card">
            <q-card-section class="q-pb-none">
              <div class="page-title">Circle Of Services</div>
            </q-card-section>

            <q-card-section class="q-pt-md">
              <p class="page-body">
                Balog & Tamburri CPA's, LLC is uniquely qualified to deploy its experienced and deeply qualified professional resources on your behalf and align them at any stage of your business from inception through exit strategy. Please refer to the Circle of Services diagram below. Our ProfitPlus Framework allows our clients to focus on the Future while never losing sight of the bottom line.
              </p>

              <div class="image-wrapper q-my-md">
                <div class="circle-container">
                  <img
                    src="~assets/circle-of-services/Round-Chart.png"
                    alt="Circle of Services"
                    class="about-image"
                  >

                  <svg viewBox="0 0 100 100" class="overlay-svg">
                    <path
                      d="M50,50
                        L50,0
                        A50,50 0 0,1 100,50
                        Z"
                      class="slice-begin"
                      @click="handleClick('begin')"
                    />
                  </svg>
                </div>
              </div>

              <!-- RIGHT: LIST -->
              <div class="about-right">
                <ul class="about-list">
                  <li>Formation & Ownership Options</li>
                  <li>Sustainable Competitive Advantage</li>
                  <li>Strategic Planning & Implementation</li>
                  <li>Market Assessment & Planning</li>
                  <li><b>Budgeting & Forecasting</b></li>
                  <li><b>Finance & Accounting Analysis</b></li>
                  <li><b>Virtual CFO</b></li>
                  <li><b>Tax Strategy & Compliance</b></li>
                  <li>Key Performance Metrics</li>
                  <li>Forensic Accounting</li>
                  <li>Funding & Cash Flow Management</li>
                  <li>Succession Planning</li>
                  <li>Exit Strategy</li>
                </ul>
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
import { useRouter } from "vue-router";
const router = useRouter();
const handleClick = (type) => {
  console.log("Clicked:", type);
  router.push("/exit-strategy");
};
</script>

<style scoped>

.circle-container,
.overlay-svg,
.slice-begin,
.about-image {
  user-select: none;
  -webkit-user-select: none;
}

.about-card,
.sidebar-card {
  background-color: #ffffff;
  border-radius: 0;
  box-shadow: none;
  border: 1px solid #e0e0e0;
}

.image-wrapper {
  background: #fff;
}

.about-image {
  width: 100%;
  object-fit: contain;
}

.image-caption {
  text-align: center;
  font-size: 12px;
  color: #666;
  margin-top: 4px;
}

.about-row {
  display: flex;
  gap: 40px;
  align-items: flex-start;
}

.about-left {
  flex: 1;
}

.about-right {
  flex: 1;
}

.about-list {
  padding-left: 20px;
  line-height: 1.6;
  color: #444;
}

@media (max-width: 768px) {
  .about-row {
    flex-direction: column;
  }
}

.about-list li {
  margin-bottom: 8px;
}

.circle-container {
  position: relative;
  width: 100%;
  margin: auto;
  padding: 10px;
}

.about-image {
  width: 100%;
  display: block;
}

.overlay-svg {
  position: absolute;
  padding: 9.5px;
  inset: 0;
  width: 100%;
  height: 100%;

}

.slice-begin {
  fill: rgba(255, 255, 255, 0);
  cursor: pointer;
  transition: 0.3s;
  stroke: transparent;
  stroke-width: 0.1;
}

.slice-begin:hover {
  fill: rgba(138, 75, 56, 0.35);
  stroke: #ff501f;
}
</style>
