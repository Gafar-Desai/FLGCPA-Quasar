const routes = [
  {
    path: "/:ReferenceId?",
    component: () => import("layouts/MainLayout.vue"),
    children: [
      { path: "", name: "home", meta: { title: "Home" }, component: () => import("pages/IndexPage.vue") },
      { path: "about", name: "about", meta: { title: "About" }, component: () => import("src/pages/AboutPage.vue") },
      { path: "about/circle-of-services", name: "circle_of_services", meta: { title: "Circle of Services" }, component: () => import("src/pages/CircleOfServicesPage.vue") },
      { path: "about/professional-staff", name: "professional_staff", meta: { title: "Professional Staff" }, component: () => import("src/pages/ProfessionlStaffPage.vue") },
      { path: "about/strategic-partners", name: "strategic_partners", meta: { title: "Strategic Partners" }, component: () => import("src/pages/StrategicPartnersPage.vue") },
      { path: "partners", name: "partners", meta: { title: "Partners" }, component: () => import("src/pages/Partners.vue") },
      { path: "accounting", name: "accounting", meta: { title: "Accounting" }, component: () => import("src/pages/AuditAccounting.vue") },
      { path: "forensic-accounting", name: "forensic_accounting", meta: { title: "Forensic Accounting" }, component: () => import("src/pages/ForensicAccounting.vue") },
      { path: "contact", name: "contact", meta: { title: "Contact" }, component: () => import("src/pages/ContactPage.vue") },
      {
        path: "exit-strategy",
        name: "Exit Strategy",
        component: () => import("src/pages/ExitStrategy.vue")
      },
      {
        path: "blog",
        name: "Blogs",
        component: () => import("src/pages/BlogPage.vue")
      },
      {
        path: "formation-and-ownership-options",
        name: "Formation and Ownership Options",
        component: () => import("src/pages/FormationOwnershipOptions.vue")
      },
      {
        path: "funding-and-cash-flow-management",
        name: "Funding and Cash Flow Management",
        component: () => import("src/pages/FundingCashFlowManagement.vue")
      },
      {
        path: "phone",
        name: "Get In Touch",
        component: () => import("src/pages/GetInTouch.vue")
      },
      {
        path: "key-performance-metrics",
        name: "Key Performance Metrics",
        component: () => import("src/pages/KeyPerformanceMetrics.vue")
      },
      {
        path: "kate-balog",
        name: "In Memorial",
        component: () => import("src/pages/KateBalog.vue")
      },
      {
        path: "litigation-support",
        name: "Litigation Support Practice",
        component: () => import("src/pages/LitigationSupport.vue")
      },
      {
        path: "market-assessment",
        name: "Market Assessment and Planning",
        component: () => import("src/pages/MarketAssessmentPlanning.vue")
      },
      {
        path: "strategic-planning-and-implementation",
        name: "Strategic Planning and Implementation",
        component: () => import("src/pages/StrategicPlanningImplementation.vue")
      },
      {
        path: "succession-planning",
        name: "Succession Planning",
        component: () => import("src/pages/SuccessionPlanning.vue")
      },
      {
        path: "profit-plus-total-back",
        name: "Strategic Planning and Implementation",
        component: () => import("src/pages/ProfitPlusTotalBackOfficeSupportServices.vue")
      },
      {
        path: "white-papers",
        name: "White Papers",
        component: () => import("src/pages/WhitePapers.vue")
      }
    ]
  },
  { path: "/not-authorized", name: "not_authorized", component: () => import("src/pages/not_authorized.vue") },
  { path: "/under-maintenance", name: "under_maintenance", component: () => import("src/pages/under_maintenance.vue") },
  { path: "/:catchAll(.*)*", component: () => import("pages/error.vue") }
];

export default routes;
