import { ref } from "vue";
import img1 from "assets/events/inaugural-bridges-meeting-event.jpg";
import img2 from "assets/events/volunteer-orientation.png";
// Import other images as needed

export function useEvents () {
  const events = ref([
    {
      id: 1,
      slug: "inaugural-bridges-meeting",
      title: "Inaugural Bridges Meeting",
      subtitle: "Inaugural Meeting, Light Dinner will be Served",
      image: img1,
      date: "November 1, 2025",
      location: "HSNEF Temple",
      details: {
        date: "November 1, 2025",
        location: "HSNEF Temple",
        time: " 4:00 PM"
      }
    },
    {
      id: 2,
      slug: "volunteer-orientation",
      title: "Volunteer Orientation",
      subtitle: "Training and introduction for new volunteers",
      image: img2,
      date: "October 11, 2025",
      location: "Southeast Orthopedic Specialists Center One Office: 10475 Centurion Pkwy N Suite 220",
      details: {
        date: "October 11, 2025",
        location: "Southeast Orthopedic Specialists Center One Office: 10475 Centurion Pkwy N Suite 220",
        time: "3:00 PM"
      }
    }
  ]);

  // Get event by ID
  const getEventById = (id) => events.value.find(e => e.id === Number(id));

  // Get event by slug (for route params)
  const getEventBySlug = (slug) => {
    if (!slug) return null;
    return events.value.find(
      e => e.slug.toLowerCase() === slug.toLowerCase()
    );
  };

  return {
    events,
    getEventById,
    getEventBySlug
  };
}
