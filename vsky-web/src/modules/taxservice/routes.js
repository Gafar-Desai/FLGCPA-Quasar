export default [
  {
    path: "/tax-services",
    component: () => import("layouts/MainLayout.vue"),
    children: [
      { path: "", name: "Tax Services", component: () => import("modules/taxservice/pages/index.vue") },
      { path: "business-tax-services", name: "Business Tax Services", component: () => import("modules/taxservice/pages/BusinessTaxServices.vue") },
      { path: "divorce-taxation", name: "Divorce Taxation", component: () => import("modules/taxservice/pages/DivorceTaxation.vue") },
      { path: "individual-tax-services", name: "Individual Tax Services", component: () => import("modules/taxservice/pages/IndividualTaxServices.vue") },
      { path: "tax-planning", name: "Tax Planning", component: () => import("modules/taxservice/pages/TaxPlanning.vue") },
      { path: "tax-problem", name: "Tax Problem", component: () => import("modules/taxservice/pages/TaxProblem.vue") }
    ]
  }
];
