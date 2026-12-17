import { ref } from "vue";
import img1 from "assets/presentation/advanced-directives-and-living-wills.png";
import img2 from "assets/presentation/housing-for-seniors.png";
import img3 from "assets/presentation/longevity-strategies.png";
import img4 from "assets/presentation/preparing-for-the-golden-years.png";

export function usePresentation () {
  const presentations = ref([
    {
      id: 1,
      name: "advanced-directives-living-wills",
      title: "Advanced Directives and Living Wills",
      description:
        "Informal about and benefits of Advanced Directives.",
      image: img1,
      presentationLink:
        "https://docs.google.com/presentation/d/1McrDaPLY_2nu1QUQCs5n7E1BNeFedAMv/edit#slide=id.p1",
      videoLink: "https://docs.google.com/presentation/d/1McrDaPLY_2nu1QUQCs5n7E1BNeFedAMv/edit#slide=id.p1"
    },
    {
      id: 2,
      name: "housing-for-seniors",
      title: "Housing for Seniors",
      description: "How to decide where you live as you age.",
      image: img2,
      presentationLink:
        "https://docs.google.com/presentation/d/106S9tNe0BB1iKlVHVNhIK-uvicS_vfaI/edit#slide=id.p1",
      videoLink: null
    },
    {
      id: 3,
      name: "longevity-strategies",
      title: "Longevity Strategies",
      description:
        "What should you do in order to live longer and improve quality of life and health?",
      image: img3,
      presentationLink:
        "https://docs.google.com/presentation/d/106S9tNe0BB1iKlVHVNhIK-uvicS_vfaI/edit#slide=id.p1",
      videoLink: null
    },
    {
      id: 4,
      name: "preparing-for-golden-years",
      title: "Preparing for the Golden Years",
      description:
        "What should you do to age gracefully and remain healthy?",
      image: img4,
      presentationLink:
        "https://docs.google.com/presentation/d/18J6NqnIBpSSFuxCFaRh2PQPy7lIXShR3/edit#slide=id.p1",
      videoLink: null
    }
  ]);

  const getPresentationById = (id) =>
    presentations.value.find((p) => p.id === Number(id));

  const getPresentationByName = (name) => {
    if (!name) return null;
    return presentations.value.find(
      (p) => p.name.toLowerCase() === name.toLowerCase()
    );
  };

  return { usePresentation, presentations, getPresentationById, getPresentationByName };
}
