import { boot } from "quasar/wrappers";
import { notifyError } from "assets/utils";
import { http2, http } from "boot/axios";
import { useAuthStore } from "stores/auth";
// import { useRouter } from "vue-router";

export default boot(({ app, store }) => {
  // request http2 axios interceptors (anonymous request)
  http2.interceptors.request.use(
    (config) => {
      return config;
    },
    (error) => {
      notifyError({ message: "An error occurred while processing your request." });
      return Promise.reject(error);
    }
  );

  // response http2 axios interceptors (anonymous response)
  http2.interceptors.response.use(
    (response) => {
      return response;
    },
    (error) => {
      if (!(error.response && error.response.data && error.response.data.scoped)) {
        const message = (error.response && error.response.data) ? error.response.data.message : "An error occurred while processing your request.";
        notifyError({ message: message ?? "An error occurred while processing your request." });
      }
      return Promise.reject(error);
    }
  );

  // request http axios interceptors
  http.interceptors.request.use(
    (config) => {
      return config;
    },
    (error) => {
      notifyError({ message: "An error occurred while processing your request." });
      return Promise.reject(error);
    }
  );

  // response http axios interceptors
  http.interceptors.response.use(
    (response) => {
      return response;
    },
    (error) => {
      console.log("case error: " + error);
      if (error.isAxiosError && error.message === "Network Error") {
        const authStore = useAuthStore(store);

        authStore.logout().then(() => {
          window.location.reload();
        });
      } else if (error.response && error.response.status === 401) {
        const authStore = useAuthStore(store);

        authStore.logout().then(() => {
          window.location.reload();
        });

        return Promise.reject(error);
      } else {
        console.log("case else error: " + error);
        if (!(error.response && error.response.data && error.response.data.scoped)) {
          const message = (error.response && error.response.data) ? error.response.data.message : "An error occurred while processing your request.";
          notifyError({ message: message ?? "An error occurred while processing your request." });
        }
        return Promise.reject(error);
      }
    }
  );
});
