export default [
  {
    path: "/consulting-services",
    component: () => import("layouts/MainLayout.vue"),
    children: [
      { path: "", name: "Consulting Services", component: () => import("modules/consulting/pages/index.vue") },
      { path: "virtual-cfo", name: "Virtual CFO", component: () => import("modules/consulting/pages/virtualcfo.vue") },
      { path: "litigation-support", name: "Litigation Support", component: () => import("modules/consulting/pages/LitigationSupportPractice.vue") },
      { path: "distressed-business", name: "Distressed Business", component: () => import("modules/consulting/pages/DistressedBusiness.vue") },
      { path: "professional-development", name: "Professional Development", component: () => import("modules/consulting/pages/ProfessionalDevelopment.vue") },
      { path: "product-cost-system-development-practice", name: "Product Cost System Development Practice", component: () => import("modules/consulting/pages/ProductCostSystemDevelopmentPractice.vue") },
      { path: "business-plan-development", name: "Business Plan Development", component: () => import("modules/consulting/pages/BusinessPlanDevelopment.vue") },
      { path: "business-start-up", name: "Business Start-Up", component: () => import("modules/consulting/pages/BusinessStartUp.vue") }

    ]
  }
];
