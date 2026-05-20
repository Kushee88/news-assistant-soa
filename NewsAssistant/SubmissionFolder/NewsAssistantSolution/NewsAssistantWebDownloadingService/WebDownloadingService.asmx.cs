using System;
using System.Net;
using System.Web.Services;

namespace NewsAssistantWebDownloadingService
{
    ///This service downloads webpage content from a given URL.
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebDownloadingService : WebService
    {
        ///takes a webpage URL and returns the webpage content as a string
        ///<param name="url">The URL entered by the user.</param>
        ///<returns>Downloaded webpage content or an error message.</returns>
        
        [WebMethod]
        public string WebDownload(string url)
        {
            try
            {
                ///basic check so empty input doesn't crash 
                if (string.IsNullOrWhiteSpace(url))
                {
                    return "Error: URL cannot be empty.";
                }

                ///add https automatically if the user forgot to type it
                if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    url = "https://" + url;
                }

                using (WebClient client = new WebClient())
                {
                    ///download the webpage as text
                    string content = client.DownloadString(url);

                    ///limiting the output
                    if (content.Length > 4000)
                    {
                        return content.Substring(0, 4000) + "\n\n[Output truncated to first 4000 characters]";
                    }

                    return content;
                }
            }
            catch (Exception ex)
            {

                ///error message if any crash
                return "Error downloading webpage: " + ex.Message;
            }
        }
    }
}













