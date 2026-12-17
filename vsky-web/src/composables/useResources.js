import { ref } from "vue";
import img1 from "assets/resources/indian-funeral-info.png";

export function useResources () {
  const resources = ref([
    {
      id: 1,
      name: "indian-funeral-info",
      title: "Indian Funeral Info",
      subtitle: "Everything you need to know about planning and attending an Indian funeral",
      description:
        `
        <p class="fs-15 q-mt-sm">
          In time, each of us will inevitably face the passing away of our loved ones. Often, as the senior member of the family, one is faced with performing the last rites and providing for funeral services of your loved one, all at a time when you are emotionally distraught and cannot think properly. Most of us do not give sufficient thought when it comes to performing last rites. Therefore, the “Funeral Planning Committee” has developed a list of suggestions that may help you plan when performing last rites and also help in planning the funeral.
        </p>

        <!-- Single list with built-in separators for uniform look -->
        <q-list separator class="rounded-borders">

          <q-expansion-item label="Death Certificate">
            <q-card-section>
              The physician (or his cross covering partner) who took care of the deceased, would provide it. Usually, funeral home manager will arrange to get the death certificate. In some situation medical examiner’s clearance is required, and sometimes an autopsy is mandatory. In that case, the medical examiner will issue a death certificate. Please print a copy of the death certificate from the attached website and review it prior to going to the funeral home.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Funeral Service">
            <q-card-section>
              <p>Several options are available.</p>
              <ul>
                <li>Cremation (or burial in some cases) without a funeral service.</li>
                <li>Cremation (or burial) with funeral service.</li>
                <li>Visitation a day before or on the same day of the funeral service. Open or closed casket. If the casket is left open for visitation or for funeral services, embalming is usually done to maintain and/or improve the appearance of the deceased.</li>
                <li>On the day of the funeral service the following sequence usually works best:
                  <ul>
                    <li>The Priest does Puja with close family members and close friends approximately one hour before the announced time for the funeral.</li>
                    <li>As other guests arrive, they are requested to stand in line and proceed to the casket with the body, pay respect to the deceased, and briefly visit the family. Live or taped Bhajans are chanted during this time. Depending on the number of guests approximately 45 to 60 minutes are needed.</li>
                    <li>Eulogies are given after everyone is seated, depending on the attendance it may take 30 to 70 minutes.</li>
                    <li>The body is then taken to the crematorium for cremation. Only family members and close friends should be present during this part of the service.</li>
                  </ul>
                </li>
                <li>A memorial service is optional, can be held on a separate day after the funeral service, usually on a weekend.</li>
              </ul>
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Funeral Homes">
            <q-card-section>
              We have a working relationship with several Funeral Homes (see Appendix-A). Cremation is available on site at several places. Committee members have the details of the expenses. Most of the Funeral Homes have three or four plans available for cremation. Charges may range from $1800 to $3000 for a basic funeral and $3000 to $10,000 for a full-service funeral. Expensive items are embalming $600 to $950, caskets from $350 to $3500.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Printed Program and Dress Codes">
            <q-card-section>
              Program with details of the service, brief accomplishments of the deceased and the photographs is usually printed. Some funeral homes may do the printing and can compose a slide show of the photographs of the deceased. Florist. Some florists have agreed to do the specialty work like Garlands and Om to accommodate Hindu customs, please see the Appendix-B
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Death notices/obituaries">
            <q-card-section>
              These notices are usually given in the newspaper. Funeral home manager will assist you in preparing the format and submitting it to the newspaper. One can always prepare a draft ahead of time; also have a small photograph ready. Tennessean newspaper do not charge for the first five lines, then they charge $9.00 per line; they charge $45 for each photograph. Donations to charities in lieu of flowers. If your loved one has expressed his/her charity of choice, you can request your family and friends to make donations to that charity.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Embalming">
            <q-card-section>
              Florida law does not require that embalming has to be done. Funeral home has a prerogative—as a private business entity—to require embalming if there is a delay in making arrangements—usually 2 to 3 days. Embalming can reduce any potentially communicable biohazards or diseases. Most of the funeral homes have cold storage and technically body will not decompose for several days without embalming.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Medical Examiner’s Office (Forensic Medicine)">
            <q-card-section>
              Bodies of deceased persons are brought to this office because the law requires that the medical examiner investigate deaths of persons dying from “violence, or suddenly when in apparent health, or in any suspicious, unusual or unnatural manner.” The medical examiner is responsible for determining the cause and manner of their death. A body may also be brought to the Medical Examiner’s Office if the identity of the deceased or the next of kin is unknown. The costs for autopsies performed under the medical examiner system are paid for by our tax dollars, there is no charge. To have a body released from the Medical Examiner’s Office, the family must inform their office of the funeral director that has been selected. Medical examiner’s office will then directly contact the funeral director when the body is available for release. For details see the web site.
            </q-card-section>
          </q-expansion-item>

          <!-- Keep only one of these; removed the duplicate -->
          <q-expansion-item label="The Funeral Rule">
            <q-card-section>
              The Funeral Rule, enforced by the Federal Trade Commission, requires funeral directors to give you itemized prices in person and, if you ask, over the phone. You do not have to accept a package that may include items you do not want, you have the right to choose funeral goods and services you want (with some exceptions). Also funeral provider may not refuse, or charge a fee, to handle a casket you bought elsewhere.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Organ Donations">
            <q-card-section>
              Some people wish to donate their organs at death. This is usually stated on the driver’s license. If organ donation is planned, expect some delay and thus plan the service accordingly.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Wishes of the deceased">
            <q-card-section>
              Please discuss ahead of time with your loved ones your wishes about this sensitive but certain event. It should make things easier for everyone involved.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Advance Directives">
            <q-card-section>
              Plan to complete “Living Will” and “Healthcare Power of Attorney” documents. If you already have one and are older than three years, then you need to update it.
            </q-card-section>
          </q-expansion-item>

          <q-expansion-item label="Estate Planning">
            <q-card-section>
              Spend some time in completing this important document.
            </q-card-section>
          </q-expansion-item>

        </q-list>
        `,
      image:
        img1
    }
  ]);

  const getResourcesById = (id) => resources.value.find(s => s.id === Number(id));

  // Get resource by name (for route params or details page)
  const getResourceByName = (name) => {
    if (!name) return null;
    return resources.value.find(
      s => s.name.toLowerCase() === name.toLowerCase()
    );
  };

  // The typo was here: "getResourceseById" should be "getResourcesById"
  return { resources, getResourcesById, getResourceByName };
}
