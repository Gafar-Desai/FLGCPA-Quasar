<template>
  <q-btn dense flat color="grey-8">
    <div class="flex items-center nav-user-info">

      <!-- Profile Image Section -->
      <div class="q-mr-sm">
        <q-avatar class="q-pr-md">
          <img
            :src="authStore.user?.profilePhotoUrl || defaultAvatar"
            alt="Profile Photo"
          >

        </q-avatar>
      </div>

      <div class="line-height-normal text-left gap-ml-8">
        <span
          class="fs-14 fw-400 username-raw"
          style="color: #23272E;"
        >
          {{ authStore.user?.username || "User" }}
        </span>
        <div class="fs-10 text-capitalize admin">
          <span v-if="rolesNames.length > 0">
            <span v-for="(roleMapping, index) in rolesNames" :key="index">
              <span class="fs-12 menu-clr fw-400">
                {{ roleMapping }}
                <span v-if="index < rolesNames.length - 1">, </span>
              </span>
            </span>
          </span>
        </div>
      </div>

      <q-icon name="o_expand_more" class="gap-ml-8" />
    </div>

    <q-menu
      :offset="[0, 28]"
      style="box-shadow: 1px 2px 10px 5px #d5d5d5; border-radius: 10px; padding: 16px 8px;"
    >
      <q-list style="width: 258px">

        <q-item style="padding: 4px; min-height: 0 !important;">
          <q-item-section avatar>
            <q-avatar class="username">
              {{ (authStore.user?.username?.charAt(0).toUpperCase()) }}
            </q-avatar>
          </q-item-section>
          <q-item-section>
            <q-item-label
              class="fs-16 fw-400 word-wrap"
              lines="2"
              style="color: #23272E;"
            >
              {{ authStore.user?.username || '' }}
            </q-item-label>
            <span v-if="rolesNames.length > 0">
              <span v-for="(roleMapping, index) in rolesNames" :key="index">
                <span class="fs-14 menu-clr">
                  {{ roleMapping }}
                  <span v-if="index < rolesNames.length - 1">, </span>
                </span>
              </span>
            </span>
          </q-item-section>
        </q-item>

        <q-separator class="gap-my-8" />

        <!-- Profile -->
        <q-item v-ripple :to="{ name: 'volunteer-profile' }" clickable active-class="text-kclr" class="q-pa-none item" style="min-height: 0px; padding: 12px 8px;">
          <q-item-section class="q-pr-none gap-mr-10" avatar style="min-width: 0;">
            <!-- <q-icon name="person" class="material-icons-outlined" color="orange" style="font-size: 25px;" /> -->
            <svg class="" width="20px" height="20px" viewBox="0 0 23 23" fill="none" xmlns="http://www.w3.org/2000/svg">
              <path d="M12.1601 10.87C12.0601 10.86 11.9401 10.86 11.8301 10.87C9.45006 10.79 7.56006 8.84 7.56006 6.44C7.56006 3.99 9.54006 2 12.0001 2C14.4501 2 16.4401 3.99 16.4401 6.44C16.4301 8.84 14.5401 10.79 12.1601 10.87Z" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M7.15997 14.56C4.73997 16.18 4.73997 18.82 7.15997 20.43C9.90997 22.27 14.42 22.27 17.17 20.43C19.59 18.81 19.59 16.17 17.17 14.56C14.43 12.73 9.91997 12.73 7.15997 14.56Z" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
            </svg>
          </q-item-section>
          <q-item-section>
            <q-item-label class="q-ml-md">Profile</q-item-label>
          </q-item-section>
        </q-item>

        <q-item v-ripple :to="{ name: 'volunteer-change-password' }" clickable active-class="text-kclr" class="item" style="min-height: 0px; padding: 12px 8px;">
          <q-item-section class="q-pr-none gap-mr-10" avatar style="min-width: 0;">
            <svg class="nav-icon" width="20px" height="20px" viewBox="0 0 23 23" fill="none" xmlns="http://www.w3.org/2000/svg">
              <path d="M6 10V8C6 4.69 7 2 12 2C17 2 18 4.69 18 8V10" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M17 22H7C3 22 2 21 2 17V15C2 11 3 10 7 10H17C21 10 22 11 22 15V17C22 21 21 22 17 22Z" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M15.9965 16H16.0054" stroke="#FE7F39" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M11.9955 16H12.0045" stroke="#FE7F39" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M7.99451 16H8.00349" stroke="#FE7F39" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
            </svg>
          </q-item-section>
          <q-item-section>
            <q-item-label class="q-ml-md">Change Password</q-item-label>
          </q-item-section>
        </q-item>

        <q-item v-ripple clickable style="min-height: 0px; padding: 12px 8px;" class="item" @click="onLogout">
          <q-item-section class="q-pr-none gap-mr-10" avatar style="min-width: 0;">
            <svg class="nav-icon" width="20px" height="20px" viewBox="0 0 23 23" fill="none" xmlns="http://www.w3.org/2000/svg">
              <path d="M8.90002 7.55999C9.21002 3.95999 11.06 2.48999 15.11 2.48999H15.24C19.71 2.48999 21.5 4.27999 21.5 8.74999V15.27C21.5 19.74 19.71 21.53 15.24 21.53H15.11C11.09 21.53 9.24002 20.08 8.91002 16.54" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M15 12H3.62" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
              <path d="M5.85 8.6499L2.5 11.9999L5.85 15.3499" stroke="#FE7F39" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" />
            </svg>
          </q-item-section>
          <q-item-section>
            <q-item-label class="q-ml-md">Logout</q-item-label>
          </q-item-section>
        </q-item>
      </q-list>
    </q-menu>
  </q-btn>
</template>

<script setup>
import { useRouter } from "vue-router";
import { useAuthStore } from "stores/auth";
import { computed, onMounted } from "vue";
import accountService from "modules/account/account.service";

const router = useRouter();
const authStore = useAuthStore();
const defaultAvatar = "/src/assets/userimage.jpg";

const rolesNames = computed(() => authStore.user?.rolesName || []);

onMounted(() => {
  loadUser();
});

function loadUser () {
  accountService.getProfile().then(resp => {
    console.log("NAVBAR PROFILE RESPONSE:", resp);
    authStore.user = {
      ...authStore.user, // keep old values
      username: resp.username || resp.userName,
      profilePhotoUrl: resp.profilePhotoUrl,
      rolesName: resp.rolesName || []
    };
  }).catch(err => {
    console.error("ERROR FETCHING PROFILE:", err);
  });
}

const onLogout = () => {
  authStore.logout().then(() => {
    router.push({ name: "login" });
  });
};
</script>

<style scoped>
.username {
  color: #fd5e16;
  background-color: #fff5ed;
}
.item:hover {
  color: #FE7F39;
  border-radius: 10px;
  background-color: #FFF5ED !important;
}

.username-raw {
  text-transform: none !important;
  font-variant: normal;
}
</style>
