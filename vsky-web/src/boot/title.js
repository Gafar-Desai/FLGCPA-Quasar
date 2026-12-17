// import { boot } from "quasar/wrappers";
// import { useTitle } from "@vueuse/core";

// export default boot(({ app, router }) => {
//   router.afterEach((to, from) => {
//     useTitle(to.meta.title, { titleTemplate: "%s - The Bridges of NEFL" });
//   });
// });

import { boot } from "quasar/wrappers";

export default boot(({ router }) => {
  router.afterEach((to) => {
    const base = "FLGACPA";

    // Priority: meta.title > route.name > fallback
    const pageTitle = to.meta.title || to.name || "Home";

    document.title = `${base} - ${pageTitle}`;
  });
});
