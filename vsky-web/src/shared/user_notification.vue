<template>
  <q-btn dense flat color="white">
    <div class="flex items-center">
      <q-btn dense color="purple" round icon="o_notifications" class="q-ml-md" @click="onShowNotifications">
        <q-badge color="red" floating>{{ model.notificationCount }}</q-badge>
      </q-btn>
    </div>
    <q-menu>
      <q-list separator>
        <q-item class="bg-primary text-white shadow-2">
          <q-item-section>
            <q-item-label>Notifications</q-item-label>
          </q-item-section>
        </q-item>
        <q-item v-for="unreadNotification in unreadNotifications" :key="unreadNotification.id" clickable @click="$router.push(unreadNotification.redirectURL)">
          <q-item-section>
            <q-item-label>{{ unreadNotification.message }}</q-item-label>
            <!--<q-item-label caption lines="2">Secondary line text. Lorem ipsum dolor sit amet, consectetur adipiscit elit.</q-item-label>-->
          </q-item-section>
          <q-item-section side top>
            <q-item-label caption>{{ toDate(unreadNotification.createdOnUtc) }}</q-item-label>
          </q-item-section>
        </q-item>
        <q-item v-if="unreadNotifications.length==0">
          <q-item-section>
            <q-item-label caption lines="2">No new notifications available.</q-item-label>
          </q-item-section>
        </q-item>
        <q-item class="bg-teal-1 text-grey-8" clickable @click="$router.push('/notifications')">
          <q-item-section>
            <q-item-label>View All</q-item-label>
          </q-item-section>
        </q-item>
      </q-list>
    </q-menu>
  </q-btn>
</template>

<script setup>
import { ref, onMounted } from "vue";
import notificationService from "modules/notifications/notification.service";
import useFilters from "composables/useFilters";

const { toDate } = useFilters();
const unreadNotifications = ref([]);
const model = ref({
  notificationCount: 0
});

onMounted(() => {
  window.setInterval(() => {
    getNotificationCount();
  }, 10000);
});

const getNotificationCount = () => {
  notificationService.getNotificationCount().then((resp) => {
    model.value.notificationCount = resp;
  }).finally(() => {
  });
};

const onShowNotifications = () => {
  notificationService.getUnreadNotifications().then((resp) => {
    unreadNotifications.value = resp;
    console.log(resp);
  }).finally(() => {
  });
};
</script>
