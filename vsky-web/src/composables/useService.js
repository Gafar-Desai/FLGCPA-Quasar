import { ref } from "vue";
import img1 from "assets/service/friendly-visits-companionship-service-v1.png";
import img2 from "assets/service/technology-support-service-v2.png";
import img3 from "assets/service/seasonal-support-service-v2.png";
import img4 from "assets/service/health-resource-support-service-v2.png";
import img5 from "assets/service/grocery-assistance-service-v2.png";

export function useServices () {
  const services = ref([
    {
      id: 2,
      name: "friendly-visits-companionship",
      title: "Friendly Visits / Companionship",
      description:
        "Through regular visits, our volunteers provide companionship that helps ease isolation and strengthens social connections. We help ensure seniors feel valued and supported.",
      image:
        img1
    },
    {
      id: 2,
      name: "technology-support",
      title: "Technology Support",
      description:
        "Our volunteers offer personalized assistance with computers, smartphones, and other devices. We help seniors build confidence with technology, making it easier to connect with loved ones and access online resources.",
      image:
        img2
    },
    {
      id: 3,
      name: "seasonal-support",
      title: "Seasonal Support",
      description:
        "Hurricane season can be stressful, but we’re here to help. Volunteers provide guidance and assistance with emergency plans, essential supplies, and readiness checks.",
      image:
        img3
    },
    {
      id: 4,
      name: "healthcare-resource-support",
      title: "Healthcare Resource Support",
      description:
        "Our volunteers guide seniors in navigating local healthcare resources. From finding doctors to understanding services, we connect seniors with the care they need.",
      image:
        img4
    },
    {
      id: 5,
      name: "grocery-assistance",
      title: "Grocery Assistance",
      description:
        "Our volunteers provide one-on-one support with online grocery ordering, making it easier for seniors to shop safely and conveniently from home.",
      image:
        img5
    }
  ]);

  //  Get service by numeric ID
  const getServiceById = (id) => services.value.find(s => s.id === Number(id));

  // Get service by name (for route params or details page)
  const getServiceByName = (name) => {
    if (!name) return null;
    return services.value.find(
      s => s.name.toLowerCase() === name.toLowerCase()
    );
  };

  return { services, getServiceById, getServiceByName };
}
