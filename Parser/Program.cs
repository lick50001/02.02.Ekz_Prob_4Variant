using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;
using System.Xml;

namespace Parser
{
    public class Program
    {
        static void Main(string[] args)
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите периорд обновления");
            int second = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите день, месяц и год новости(dd.MM.yyyy)");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

            HttpClient client = new HttpClient();
            while (true)
            {
                HttpResponseMessage response = client.GetAsync($"https://phtt.ru/news/").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status" + response.StatusCode);
                Trace.WriteLine("html" + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);

                var cards = doc.DocumentNode.SelectNodes("//div[contains(@class, 'news')]");
                List<NewsItem> newList = new List<NewsItem>();
                foreach (var card in cards)
                {
                    var titleNode = card.SelectSingleNode(".//*[contains(@class, 'header')]");
                    var titleNodeDay = card.SelectSingleNode(".//*[contains(@class, 'day')]");
                    var titleNodeMonth = card.SelectSingleNode(".//*[contains(@class, 'month')]");
                    var titleNodeYear = card.SelectSingleNode(".//*[contains(@class, 'year')]");
                    var linkNode = card.SelectSingleNode(".//a");

                    if (titleNode == null || titleNodeDay == null || titleNodeMonth == null || titleNodeYear == null || linkNode == null )
                        continue;

                    string title = titleNode.InnerText.Trim();
                    DateTime newdate = DateTime.Parse($"{titleNodeDay.InnerText} {titleNodeMonth.InnerText} {titleNodeYear.InnerText}", ru);
                    string link = $"https://phtt.ru" + linkNode.GetAttributeValue("href", "");

                    if (newdate.Day != Date.Day || newdate.Month != Date.Month || newdate.Year != Date.Year)
                        continue;

                    newList.Add(new NewsItem(title, newdate, link));
                    Console.WriteLine($"{title} | {newdate} | {link}");
                }

                Thread.Sleep(second * 1000);
            }
        }
    }
}