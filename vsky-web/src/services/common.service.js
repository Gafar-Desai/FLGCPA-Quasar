import { http } from "boot/axios";

export default {
  getCountries () {
    return http.get("/common/countries").then(response => response.data);
  },

  getStates (countryId) {
    return http.get(`/common/state-provinces?countryId=${countryId}`).then(response => response.data);
  },

  getPicture (pictureId) {
    return http.get(`/common/picture?pictureId=${pictureId}`).then(response => response.data);
  },

  GetContact (ReferenceId) {
    return http.get(`/contactus/Index?ReferenceId=${ReferenceId}`);
  },

  SaveContact (model) {
    return http.post("/contactus/savecontactus", model).then(response => response.data);
  }
};
