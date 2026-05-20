using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Web.Http;
using System.Xml;

namespace NewsAssistantNewsFocusService.Controllers
{
    ///REST service that finds news article URLs related to a topic.
    [RoutePrefix("api/newsfocus")]
    public class NewsFocusController : ApiController
    {

        ///Searches Google News RSS for a given topic and returns matching article URLs.
        ///<param name="topic">The topic keyword entered by the user</param>
        ///<returns>A list of news article URLs related to the topic.</returns>
        [HttpGet]
        [Route("search")]
        public IHttpActionResult Search(string topic)
        {
            try
            {
                ///makes sure the input is not blank
                if (string.IsNullOrWhiteSpace(topic))
                {
                    return Ok(new List<string> { "Error: topic cannot be empty." });
                }

                string encodedTopic = Uri.EscapeDataString(topic.Trim());
                string rssUrl = $"https://news.google.com/rss/search?q={encodedTopic}";

                List<string> urls = new List<string>();

                ///read the RSS feed from google news
                using (XmlReader reader = XmlReader.Create(rssUrl))
                {
                    SyndicationFeed feed = SyndicationFeed.Load(reader);

                    if (feed != null)
                    {
                        ///take only the first 10 links to keep output managable
                        foreach (var item in feed.Items.Take(10))
                        {
                            if (item.Links != null && item.Links.Count > 0)
                            {
                                urls.Add(item.Links[0].Uri.ToString());
                            }
                        }
                    }
                }

                ///if  nothing is found return a message instead of empty output
                if (urls.Count == 0)
                {
                    urls.Add("No news results found for this topic.");
                }

                return Ok(urls);
            }
            catch (Exception ex)
            {
                ///return error text in the response so the user knows whats happeming
                return Ok(new List<string> { "Error retrieving news: " + ex.Message });
            }
        }
    }
}
























