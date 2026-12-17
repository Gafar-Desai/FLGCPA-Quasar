<template>
  <q-page>

    <q-carousel
      v-model="slide"
      animated
      infinite
      autoplay
      navigation
      :autoplay-interval="10000"
      transition-prev="fade"
      transition-next="fade"
      height="550px"
      class="hero-carousel"
    >
      <!-- Slide 1 -->
      <q-carousel-slide name="1" class="slide slide-1">
        <div class="overlay" />

        <div class="content">
          <h2>OUR APPROACH</h2>
          <p>To develop and implement integrated analytic solutions that integrate data from across an
            entire organization and deliver it to decision management in analysis ready form We want to
            be your company's GPS.</p>
        </div>
      </q-carousel-slide>

      <!-- Slide 2 -->
      <q-carousel-slide name="2" class="slide slide-2">
        <div class="overlay" />

        <div class="content">
          <h2>PROVIDING CLARITY, EXPERIENCE AND
            INNOVATIVE THINKING</h2>
          <p>Our experience and ownership mentality" makes us uniquely qualified to help you maximize
            your profits while also minimizing your potential tax liability.</p>
        </div>
      </q-carousel-slide>

      <!-- Slide 3 -->
      <q-carousel-slide name="3" class="slide slide-3">
        <div class="overlay" />

        <div class="content">
          <h2>OUR VISION</h2>
          <p>To provide our clients with a scalable, high performance integrated tax, accounting and
            business management solution By bringing together information from Finance, Customer
            Management Human Resource Management and Technology we strive to shorten the time-
            span between knowledge & action</p>
        </div>
      </q-carousel-slide>

      <!-- Arrows -->
      <template #control>
        <div class="custom-arrows">
          <button @click="prev">&#10094;</button>
          <button @click="next">&#10095;</button>
        </div>
      </template>

      <!-- Dots -->
      <template #navigation-icon="{ active, onClick }">
        <div
          class="nav-dot"
          :class="{ active }"
          @click="onClick"
        />
      </template>
    </q-carousel>

    <section class="services-section">
      <div class="container text-center">
        <h2 class="title">SERVICES</h2>
        <div class="underline" />
        <p class="subtitle">
          Our experience and "ownership mentality" makes us uniquely qualified to help you
          maximize your profits while also minimizing your potential tax liability.
        </p>
      </div>

      <div class="services-grid">
        <!-- Accounting -->
        <div class="service-card left" data-aos="fade-right">
          <div class="icon-box">
            <q-icon name="menu_book" size="36px" />
          </div>
          <div class="card-text">
            <h3>Accounting</h3>
            <p>The key building block of financial health start with your financial statements.</p>
          </div>
        </div>

        <!-- Tax Services -->
        <div class="service-card right" data-aos="fade-left">
          <div class="icon-box">
            <q-icon name="description" size="36px" />
          </div>
          <div class="card-text">
            <h3>Tax Services</h3>
            <p>Balog+Tamburri CPAs provides a team of talented, experienced tax professionals dedicated
              to helping you navigate through the constantly changing and complex trends in tax regulation.</p>
            <a href="#" class="learn-more">Learn More.</a>
          </div>
        </div>

        <!-- Professional Development -->
        <div class="service-card left" data-aos="fade-right" data-aos-delay="200">
          <div class="icon-box">
            <q-icon name="edit_note" size="36px" />
          </div>
          <div class="card-text">
            <h3>Professional Development</h3>
            <p>Balog + Tamburri, CPA's can provide professional development and CPE programs to your staff.</p>
          </div>
        </div>

        <!-- Consulting Services -->
        <div class="service-card right" data-aos="fade-left" data-aos-delay="200">
          <div class="icon-box">
            <q-icon name="lightbulb" size="36px" />
          </div>
          <div class="card-text">
            <h3>Consulting Services</h3>
            <p>Your success and profitability is the key driver of our Consulting Services! It is as simple as that.</p>
          </div>
        </div>
      </div>
    </section>

    <section class="team-section">
      <div class="container">
        <h2 class="team-title">OUR TEAM</h2>
        <div class="team-underline" />
        <p class="team-subtitle">
          Our 30+ years of experience within our team allows us to create solutions
          to the challenges you face today while always keeping our eye on the future.
        </p>
      </div>

      <!-- Avatar Tabs -->
      <div class="avatar-row container q-mb-lg">
        <div
          v-for="(member, i) in teamMembers"
          :key="i"
          class="avatar-thumb"
          :class="{ active: activeIndex === i }"
          @click="activeIndex = i"
        >
          <q-avatar size="140px">
            <img v-if="member.photo" :src="member.photo">
            <span v-else>{{ member.initials }}</span>
          </q-avatar>
        </div>
      </div>

      <!-- Detail Panel -->
      <Transition name="team-fade" mode="out-in">
        <div :key="activeIndex" class="team-detail container">
          <div class="team-photo">
            <q-avatar size="400px" class="main-avatar">
              <img v-if="current.photo" :src="current.photo">
              <span v-else class="initials-large">{{ current.initials }}</span>
            </q-avatar>
          </div>
          <div class="team-bio">
            <h3>{{ current.name }}</h3>
            <p class="role">{{ current.role }}</p>
            <p v-if="current.memorial" class="memorial fs-18">{{ current.memorial }}</p>
            <p v-for="(para, j) in current.paras" :key="j" class="fs-17">{{ para }}</p>
            <a href="#" class="learn-more">{{ current.link }}</a>
          </div>
        </div>
      </Transition>
    </section>

    <section class="blog-section">
      <div class="blog-bg">
        <div class="blog-overlay" />

        <div class="blog-content">
          <!-- Header -->
          <div class="blog-header">
            <h2 class="team-title text-white">BLOG</h2>
            <div class="blog-underline" />
          </div>

          <!-- Cards -->
          <div class="blog-grid">

            <div class="blog-card" data-aos="fade-down">
              <div class="blog-img no-img">NO IMAGE</div>
              <div class="blog-body">
                <h4>CHILD TAX CREDIT REMINDER</h4>
                <p class="date"><span class="cal-icon"><q-icon name="calendar_month" /></span> January 21, 2021</p>
                <p class="desc">
                  Seems like many of our younger clients had children last year- under the current tax law
                  (2020) babies bring $2,000 child credits to your tax returns (credits reduce the bill dollar-for-dollar) ...
                </p>
                <button class="read-btn">Read More ›</button>
              </div>
            </div>

            <div class="blog-card" data-aos="fade-down" data-aos-delay="400">
              <div class="blog-img no-img">NO IMAGE</div>
              <div class="blog-body">
                <h4>KNOW YOUR PAYROLL COMPANY!</h4>
                <p class="date"><span class="cal-icon"><q-icon name="calendar_month" /></span> September 11, 2019</p>
                <p class="desc">
                  These stories are becoming more frequent. Clients are ultimately responsible for the tax
                  dollars which are due, along with the reporting and filing requirements...
                </p>
                <button class="read-btn">Read More ›</button>
              </div>
            </div>

            <div class="blog-card" data-aos="fade-down" data-aos-delay="800">
              <div class="blog-img">
                <img src="~assets/blog_thumbnail/Coss-City-Office.jpg">
              </div>
              <div class="blog-body">
                <h4>BALOG + TAMBURRI, CPAS EXPANDS TO DIXIE COUNTY, FL – CROSS CITY OFFICE OPENS</h4>
                <p class="date"><span class="cal-icon"><q-icon name="calendar_month" /></span> July 3, 2019</p>
                <p class="desc">
                  The Florida practice of Balog + Tamburri, CPAs has acquired another accounting practice
                  in Cross City, Dixie County, Florida. The new office will practice as Balog + Hodges, CPAs. This exp...
                </p>
                <button class="read-btn">Read More ›</button>
              </div>
            </div>

          </div>

          <!-- Read All -->
          <div class="read-all-wrap">
            <button class="read-all-btn">Read All</button>
          </div>
        </div>
      </div>
    </section>

    <section class="contact-parallax-section">

      <div class="contact-bg">

        <div class="contact-content container">

          <h2 class="team-title">CONTACT</h2>
          <div class="team-underline" />

          <div class="contact-grid">

            <div class="contact-form">

              <label>Your Name *</label>
              <input type="text">

              <label>Email Address *</label>
              <input type="email">

              <label>Subject</label>
              <input type="text">

              <label>Message</label>
              <textarea rows="5" />

              <button class="send-btn">Send Message</button>

            </div>

            <div class="contact-side-info">
              <h4>Contact Your CPA</h4>
              <p>Richard T. Balog, 904-945-1220</p>
              <p>Rob Tamburri, 770-853-0074</p>
              <p class="link">Click here for office addresses.</p>
            </div>

          </div>

        </div>
      </div>

    </section>

  </q-page>

</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import AOS from "aos";
import "aos/dist/aos.css";

const slide = ref("1");

function next () {
  slide.value = String((Number(slide.value) % 3) + 1);
}

function prev () {
  slide.value = String((Number(slide.value) - 2 + 3) % 3 + 1);
}

const activeIndex = ref(0);

const teamMembers = [
  {
    initials: "RB",
    // photo: "src/assets/our-team/rick-balog.jpg",
    photo: new URL("../assets/our-team/rick-balog.jpg", import.meta.url).href,
    name: "Richard T. Balog",
    role: "CPA/CFF, Managing Partner",
    memorial: null,
    paras: [
      "Richard T. Balog, CPA/CFF, CIA, CGFM, DACFE is the Managing Partner for the Certified Public Accounting Firm of Balog + Tamburri, LLC. He has been a CPA since 1972.",
      "Mr. Balog manages the conduct of the Firms audit and financial consulting engagements. He specializes in Audit, Accounting, Virtual CFO, Start-Up and Forensic Accounting services. He also has extensive experience in performing \"Distressed-Business\" Recovery Activities, Internal and Operational Audits, Activity-Based Cost Management and Audit consulting.",
      "Mr. Balog is an internationally-recognized seminar leader in providing audit, accounting, finance and business management professional development for over 30 years. He has won awards from The Institute of Internal Auditors and is currently a \"Top 50 Small Business Influencer\" in the Jacksonville area."
    ],
    link: "Read more about Mr. Balog on our Partners and Principals page >>"
  },
  {
    initials: "RT",
    // photo: "src/assets/our-team/rob-tamburri.jpg",
    photo: new URL("../assets/our-team/rob-tamburri.jpg", import.meta.url).href,
    name: "Rob Tamburri, CPA/PFS",
    role: "Managing Partner - Georgia",
    memorial: null,
    paras: [
      "Rob Tamburri, CPA/PFS, is the Managing Partner- Georgia, based out of the Atlanta, GA office of the Certified Public Accounting Firm of Balog + Tamburri, LLC. He has been a CPA since 1993.",
      "Mr. Tamburri manages the conduct of the Firms tax and financial consulting engagements. He specializes Taxation, Accounting, and Virtual CFO consulting. He also has extensive experience working with health care, real estate, manufacturing, automotive services, logisitics, restaurants and personal service companies.",
      "Mr. Tamburri has held FINRA licenses 4, 7,24,66 and is a Personal Financial Specialist (PFS)."
    ],
    link: "Read more about Mr. Tamburri >>"
  },
  {
    initials: "KB",
    // photo: "src/assets/our-team/kate-balog.jpg",
    photo: new URL("../assets/our-team/kate-balog.jpg", import.meta.url).href,
    name: "Kate Balog",
    role: "MBA, CMA (1954 - 2020)",
    memorial: "In Memorial",
    paras: [
      "Ms. Kathleen G Balog was a Principal of the Certified Public Accounting Firm of Balog +Tamburri, CPAs, providing educational and consultative services to the business community. She was an integral part of the Firm's formation and growth during her tenure she had overall responsibility for the management of the Firms financial operations, information technology activities, and the performance and management of consulting engagements in the areas of Forensic Accounting, Professional Controller Services, and Product Cost System Development. She was the loving wife of our Managing Partner for 28 years, passing on their 28th wedding anniversary."
    ],
    link: "Read more about Ms. Balog >>"
  }
];

const current = computed(() => teamMembers[activeIndex.value]);

onMounted(() => {
  AOS.init({
    duration: 800,
    easing: "ease-out-cubic",
    once: true
  });
});

onMounted(() => {
  AOS.init({
    duration: 800,
    once: true
  });

  setTimeout(() => {
    AOS.refresh();
  }, 100);
});
</script>
