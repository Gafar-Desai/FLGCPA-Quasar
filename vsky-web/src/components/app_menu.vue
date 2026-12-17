<template>
  <q-list class="app-menu sidebar q-mt-sm">
    <!-- <user-info /> -->
    <q-item v-ripple clickable exact to="/dashboard" class="q-mx-sm" style="color:#697A8D">
      <q-item-section avatar class="bg-pink-1 rounded-corners  flex justify-center q-mr-md q-pa-sm">
        <q-icon name="fa-solid fa-house" size="xs" color="pink-4" />
      </q-item-section>
      <q-item-section>
        <q-item-label>Dashboard</q-item-label>
      </q-item-section>
    </q-item>
    <!-- <q-separator spaced /> -->
    <div v-for="singleModule in modules" :key="singleModule.id">
      <div v-if="singleModule.menus.length > 0">
        <!-- <q-item-label header>{{ singleModule.name }}  icon="fa-brands fa-instalod" </q-item-label> -->
        <q-expansion-item expand-separator default-opened :label="singleModule.name" style="color:#697A8D" header-style="font-size:12px" dense class="q-mx-sm q-my-xs custom-expansion-item-icon">
          <q-item v-for="menu in singleModule.menus" :key="menu.id" v-ripple clickable exact :to="menu.link" active-class="my-menu-link" class="q-my-xs">
            <q-item-section avatar class="bg-pink-1 rounded-corners  flex justify-center q-mr-md q-pa-sm">
              <q-icon :name="menu.icon" size="xs" color="pink-4" />
            </q-item-section>
            <q-item-section>
              <q-item-label>{{ menu.displayName }}</q-item-label>
            </q-item-section>
          </q-item>
        </q-expansion-item>
        <!-- <q-separator spaced /> -->
      </div>
    </div>
    <div v-if="role === 'superadmin'">
      <q-item v-ripple clickable exact to="/modules">
        <q-item-section avatar>
          <q-icon name="o_view_module" />
        </q-item-section>
        <q-item-section>
          <q-item-label>Modules</q-item-label>
        </q-item-section>
      </q-item>
      <q-item v-ripple clickable exact to="/companies">
        <q-item-section avatar>
          <q-icon name="o_store" />
        </q-item-section>
        <q-item-section>
          <q-item-label>Companies</q-item-label>
        </q-item-section>
      </q-item>
      <div>
        <q-expansion-item
          expand-separator
          default-opened
          label="ADMIN"
          icon=""
          dense
          class="q-pa-sm"
        >
          <!-- <q-item-label header>ADMIN</q-item-label> -->
          <q-item v-ripple clickable exact to="/admin/logs">
            <q-item-section avatar>
              <q-icon name="o_done_all" />
            </q-item-section>
            <q-item-section>
              <q-item-label>Logs</q-item-label>
            </q-item-section>
          </q-item>
          <q-item v-ripple clickable exact to="/admin/settings">
            <q-item-section avatar>
              <q-icon name="o_settings" />
            </q-item-section>
            <q-item-section>
              <q-item-label>Settings</q-item-label>
            </q-item-section>
          </q-item>
        </q-expansion-item>

        <!-- <q-separator spaced /> -->
      </div>
      <div v-if="role === 'superadmin'">
        <q-expansion-item
          expand-separator
          default-opened
          label="USERS"
          icon=""
          dense
          class="q-pa-sm"
        >
          <!-- <q-item-label header>Users</q-item-label> -->
          <q-item v-ripple clickable exact to="/users">
            <q-item-section avatar>
              <q-icon name="o_recent_actors" />
            </q-item-section>
            <q-item-section>
              <q-item-label>Users</q-item-label>
            </q-item-section>
          </q-item>
          <q-item v-ripple clickable exact to="/subscriptions">
            <q-item-section avatar>
              <q-icon name="o_subscriptions" />
            </q-item-section>
            <q-item-section>
              <q-item-label>Subscription Plans</q-item-label>
            </q-item-section>
          </q-item>
        </q-expansion-item>
        <!-- <q-separator spaced /> -->
      </div>
      <div>
        <!-- <q-item-label header>REPORTS</q-item-label> -->
        <q-expansion-item
          expand-separator
          default-opened
          label="REPORTS"
          icon=""
          dense
          class="q-pa-sm"
        >
          <q-item v-ripple clickable exact to="/601">
            <q-item-section avatar>
              <q-icon name="o_summarize" />
            </q-item-section>
            <q-item-section>
              <q-item-label>Report</q-item-label>
            </q-item-section>
          </q-item>
        </q-expansion-item>

        <!-- <q-separator spaced /> -->
      </div>
    </div>
  </q-list>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { useAuthStore } from "stores/auth";
// import moduleService from "modules/module/module.service";
import _ from "lodash";
// import UserInfo from "shared/user_info.vue";

const modules = ref([]);
const authStore = useAuthStore();

const user = authStore.user;
const role = user?.roles?.length > 0 ? _.first(user.roles) : "";

onMounted(() => {
  getCompanyActiveMenuModules();
});

const getCompanyActiveMenuModules = () => {
  // moduleService.getCompanyActiveMenuModules().then((resp) => {
  //   modules.value = resp;
  // }).finally(() => {
  // });
};
</script>
