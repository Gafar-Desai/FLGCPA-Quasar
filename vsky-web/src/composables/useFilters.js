// import { date } from "quasar";
import { date } from "quasar";
// import { notifyError } from "assets/utils";
export default function useFilters () {
  function toCurrency (value, precisons) {
    if (value !== undefined && value !== null) {
      const formatter = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD", minimumFractionDigits: precisons, maximumFractionDigits: precisons });
      return formatter.format(value);
    }
    return value;
  }

  function toNumeric (value, precisons) {
    if (value !== undefined && value !== null) {
      const formatter = new Intl.NumberFormat("en-US", { minimumFractionDigits: precisons, maximumFractionDigits: precisons });
      return formatter.format(value);
    }
    return value;
  }

  function toPercentage (value, precisons) {
    if (value !== undefined && value !== null) {
      const formatter = new Intl.NumberFormat("en-US", { minimumFractionDigits: precisons, maximumFractionDigits: precisons });
      return formatter.format(value) + "%";
    }
    return value;
  }

  function toPhone (value) {
    return value ? value.replace(/(\d{3})(\d{3})(\d{4})/, "($1)$2-$3") : "";
  }

  function toFax (value) {
    return value ? value.replace(/(\d{3})(\d{3})(\d{4})/, "($1)$2-$3") : "";
  }

  function toName (lastName, firstName, middleName) {
    const name = (lastName ?? "") + " " + (firstName ?? "") + " " + (middleName ?? "");
    return name.trim();
  }

  function toDate (value, format) {
    return value ? date.formatDate(value, format || "MM/DD/YYYY") : "";
  }

  function toDateTime (value, format) {
    return value ? date.formatDate(value, format || "MM/DD/YYYY hh:mm A") : "";
  }

  function truncate (value, length) {
    length = length || 15;
    if (!value || typeof value !== "string") return "";
    if (value.length <= length) return value;
    return value.substring(0, length) + "...";
  }

  function toLowercase (value) {
    return (value || value === 0) ? value.toString().toLowerCase() : "";
  }

  function toUpperCase (value) {
    return (value || value === 0) ? value.toString().toUpperCase() : "";
  }
  return {
    toCurrency,
    toNumeric,
    toPercentage,
    toPhone,
    toFax,
    toName,
    toDate,
    toDateTime,
    truncate,
    toLowercase,
    toUpperCase
  };
}
