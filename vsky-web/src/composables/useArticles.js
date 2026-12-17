import { ref, computed } from "vue";
import img1 from "assets/articles/signs-seniors-need-help-at-home-article.png";
import img2 from "assets/articles/loneliness-epidemic-article.jpg";
import img3 from "assets/articles/mental-aging-misconception.png";
import img4 from "assets/articles/advantages-of-colonoscopy-article.jpg";
// import img5 from "assets/articles/service_5.png";
export function useArticles () {
  const categories = ["All", "Health", "Mental Health"];
  const selectedCategory = ref("All");
  const articles = ref([
    {
      id: 1,
      category: "Health",
      slug: "signs-seniors-need-help-at-home",
      name: "signs-seniors-need-help-at-home",
      title: "Signs Seniors Need Help at Home",
      description: "Poor personal hygiene, unpleasant body odor, and weight loss may be signs of help.", // short for card
      fullDescription: `
<ul>
  <li><strong>Poor Personal Hygiene</strong>
    <ul>
      <li>Unpleasant body odor</li>
      <li>Infrequent showering or bathing</li>
      <li>A strong smell of urine in the house or on clothing</li>
      <li>Noticeable decline in grooming habits and personal care (e.g. unkempt hair, untrimmed nails, lack of oral care, wearing dirty or stained clothing)</li>
    </ul>
  </li>
  <br>
  <li><strong>Neglecting Household Responsibilities</strong>
    <ul>
      <li>Inability to independently complete Instrumental ADLs</li>
      <li>Little or no fresh, healthy food in the fridge</li>
      <li>Dirty house and/or extreme clutter</li>
      <li>Dirty laundry piling up</li>
      <li>Stains or wet spots on furniture or carpet</li>
      <li>Spoiled food that doesn't get thrown away</li>
      <li>Stacks of unopened mail or an overflowing mailbox</li>
      <li>Late payment notices, bounced checks and calls from bill collectors</li>
      <li>Utilities being turned off due to missed payments</li>
      <li>Signs of unsafe driving like unexplained dents and scratches on their car</li>
    </ul>
  </li>
</ul>

`,
      image: img1
    },

    {
      id: 2,
      category: "Mental Health",
      slug: "loneliness-epidemic",
      name: "loneliness-epidemic",
      title: "Loneliness Epidemic",
      description:
      "Loneliness and social isolation can be as harmful to health as smoking 15 cigarettes a day.",
      fullDescription: `
      <p>Loneliness and social isolation could be a greater public health hazard than obesity, and their impact will continue to grow, according to research presented at the 125th annual convention of the American Psychological Association.</p>

<p>“Being connected to others socially is widely considered a fundamental human need — crucial to both well-being and survival. Extreme examples show infants in custodial care who lack human contact fail to thrive and often die, and indeed, social isolation or solitary confinement has been used as a form of punishment,” said Julianne Holt-Lunstad, Ph.D , a professor of psychology at Brigham Young University. “Yet an increasing portion of the U.S. population now experiences isolation regularly.”</p>

<p>Approximately 42.6 million adults over age 45 in the United States are estimated to be suffering from chronic loneliness, according to AARP’s <a href="https://www.aarp.org/pri/topics/social-leisure/relationships/loneliness_2010/" target="_blank" rel="noopener noreferrer"> Loneliness Study</a>. In addition, the most recent U.S. census data shows more than a quarter of the population lives alone, more than half of the population is unmarried, and since the previous census, marriage rates and the number of children per household have declined.</p>

<p>“These trends suggest that Americans are becoming less socially connected and experiencing more loneliness,” said Holt-Lunstad.</p>

<p>To illustrate the influence of social isolation and loneliness on the risk for premature mortality, Holt-Lunstad presented data from two meta-analyses. The first involved 148 studies, representing more than 300,000 participants, and found that greater social connection is associated with a 50% reduced risk of early death.</p>

<p>The second study, involving 70 studies representing more than 3.4 million individuals from North America, Europe, Asia, and Australia, examined the role that social isolation, loneliness, or living alone might have on mortality. Researchers found that all three had a significant and equal effect on the risk of premature death — one that was equal to or exceeded the effect of other well-accepted risk factors, such as obesity.</p>

<p>“There is robust evidence that social isolation and loneliness significantly increase risk for premature mortality, and the magnitude of the risk exceeds that of many leading health indicators,” said Holt-Lunstad. “With an increasing aging population, the effect on public health is only anticipated to increase. Indeed, many nations around the world now suggest we are facing a ‘loneliness epidemic.’ The challenge we face now is what can be done about it.”</p>

Holt-Lunstad recommends a greater priority be placed on research and resources to tackle this public health threat from the societal to the individual level. For instance:

<ul>
  <li>Emphasize social skills training for children in schools.</li>
  <li>Encourage doctors to include social connectedness in medical screening.</li>
  <li>Prepare for retirement socially as well as financially, since many social ties are work-related.</li>
  <li>Community planners should include shared social spaces that encourage gathering and interaction — such as recreation centers and community gardens.</li>
  <li><strong>Source:</strong> <a href="https://www.apa.org/news/press/releases/2017/08/lonely-die" target="_blank" rel="noopener noreferrer">American Psychological Association</a></li>
</ul>

    `,
      image: img2
    },
    {
      id: 3,
      category: "Mental Health",
      slug: "mental-aging-misconception",
      name: "mental-aging-misconception",
      title: "Mental Aging Misconception",
      description: "Brains of older people are slow because they know so much — it just takes longer to recall facts.",
      fullDescription: `
      <p>Brains of older people are slow because they know so much. People do not decline mentally with age — it just takes them longer to recall facts because they have more information in their brains, scientists believe. Much like a computer struggles as the hard drive gets full, humans also take longer to access information when their brains are full.</p>

      <p>Researchers say this slowing down process is not the same as cognitive decline. The human brain works slower in old age, said Dr. Michael Ramscar, but only because we have stored more information over time. The brains of older people do not get weak — on the contrary, they simply know more.</p>

      <p>Also, older people often go to another room to get something, and when they get there, they stand wondering what they came for. This is NOT a memory problem; it is nature's way of making older people do more exercise.</p>

      <p>
        <p>SO THERE.</p>
        Now when I reach for a word or a name, I won't excuse myself by saying, “I'm having a senior moment.”
        Instead, I'll proudly say — "My disk is full!"
      </p>`,
      image: img3
    },
    {
      id: 4,
      category: "Health",
      slug: "advantages-of-colonoscopy",
      name: "advantages-of-colonoscopy",
      title: "Advantages of Colonoscopy",
      description: "Early detection through colonoscopy can help prevent colorectal cancer effectively.",
      fullDescription: `
<p>
<strong>October 10, 2025</strong><br>
Colonoscopy offers several advantages for early detection and prevention of colorectal cancer. These include:
</p>

<p>
<strong>Early Detection</strong> of Cancer: Colonoscopy is the gold standard for screening colorectal cancer. It allows doctors to visualize the entire colon and detect precancerous polyps (abnormal growths) that can be removed before they develop into cancer.
</p>

<p>
<strong>Prevention of Cancer:</strong> By removing polyps during colonoscopy, the risk of developing colorectal cancer is significantly reduced. Studies have shown that regular colonoscopies can decrease the incidence of colon cancer by up to 69%.
</p>

<p>
<strong>Detection of Other Gastrointestinal Issues:</strong> Colonoscopy can also detect other gastrointestinal conditions, such as inflammatory bowel disease, diverticulitis, and ulcers.
</p>

<p>
<strong>Improved Quality of Life:</strong> Early detection and treatment of colorectal cancer or other gastrointestinal problems can improve the patient's quality of life by preventing complications and symptoms such as pain, bleeding, and fatigue.
</p>

<p>
<strong>Cost-Effectiveness:</strong> In the long run, colonoscopy can be cost-effective by preventing the need for more expensive treatments, such as surgery and chemotherapy, if cancer is detected early.
</p>

<p>
<strong>Peace of Mind:</strong> Regular colonoscopies can provide peace of mind for individuals at risk for colorectal cancer or those who have experienced gastrointestinal symptoms.
</p>

  <strong>Incidence of Colorectal Cancer:</strong>
<p>

  Not counting some kinds of skin cancer, colorectal cancer is the fourth most common cancer in men and women. It is the fourth leading cause of cancer-related deaths in the United States. The Colorectal Cancer Stat Bite provides an overview of incidence, deaths, stage distribution, and 5-year relative survival.
</p>

<p>Rates of new cases are also referred to as incidence rates. <strong>Rate of New Cases and Deaths per 100,000:</strong> The rate of new cases of colorectal cancer was <strong>37.1 per 100,000</strong> men and women per year. The death rate was <strong>12.9 per 100,000</strong> men and women per year. These rates are age-adjusted and based on 2018–2022 cases and 2019–2023 deaths.</p>

<p><strong>How many people die from colorectal cancer a year?</strong></p>
<p><strong>Is colorectal cancer more common in men or women?</strong></p>
<p>Colorectal cancer is more common in males than in females. According to the Centers for Disease Control and Prevention (CDC), as of 2020, colorectal cancer was about 30% more common and 44% more fatal in males. There is very little research investigating colorectal cancer prevalence and mortality rates in people who are not cisgender.</p>

<p><strong>What are the chances of developing colorectal cancer?</strong></p>

<p>Probability in men and women: Over one’s lifetime a man faces a <strong>1 in 23</strong> chance of developing colorectal cancer. A woman’s odds are <strong>1 in 25</strong>. Individual risk factors such as family history, inherited genetic disorders, or certain lifestyle choices may increase the likelihood of developing CRC.</p>

<p><strong>How many people die from colorectal cancer in 2022?</strong></p>

<p>Based on the most recent data available, <strong>147,931</strong> new colorectal cancers were reported in the United States in 2022, and <strong>53,779</strong> people in the United States died from colorectal cancer in 2023. Males had higher rates than females of getting and dying from colorectal cancer.</p>

<p>
  <strong>American Cancer Society Guideline for Colorectal Cancer Screening</strong><br>
  <strong>For people at average risk</strong><br>
  The ACS recommends that people at average risk* of colorectal cancer start regular screening at age 45. People who are in good health and with a life expectancy of more than 10 years should continue regular colorectal cancer screening through the <strong>age of 75.</strong>
</p>

<p>For people ages 76 through 85, the decision to be screened should be based on a person’s preferences, life expectancy, overall health, and prior screening history.</p>

<p>For screening, people are considered to be at <strong>high risk</strong> if they have:</p>

<ul>
  <li>A personal history of colorectal cancer or certain types of polyps</li>
  <li>A family history of colorectal cancer</li>
  <li>A personal history of inflammatory bowel disease (ulcerative colitis or Crohn’s disease)</li>
  <li>
    A confirmed or suspected hereditary colorectal cancer syndrome, such as familial adenomatous polyposis (FAP)
    or Lynch syndrome (hereditary non-polyposis colon cancer or HNPCC)
  </li>
  <li>A personal history of getting radiation to the abdomen (belly) or pelvic area to treat a prior cancer</li>
  <li>This group of patients should have colonoscopy every 3 to 4 years.</li>
</ul>

`,
      image: img4
    }
  ]);

  const getArticleById = (id) => articles.value.find(a => a.id === Number(id));
  const getArticleByName = (name) => {
    if (!name) return null;
    return articles.value.find(
      a => a.name.toLowerCase() === name.toLowerCase()
    );
  };
  const filteredArticles = computed(() => {
    if (selectedCategory.value === "All") return articles.value;
    return articles.value.filter(a => a.category === selectedCategory.value);
  });

  return { articles, getArticleById, getArticleByName, categories, selectedCategory, filteredArticles };
}
