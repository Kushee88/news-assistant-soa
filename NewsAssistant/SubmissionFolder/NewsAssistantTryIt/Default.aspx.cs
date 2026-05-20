using System;
using System.Net;
using NewsAssistantTryIt.WebDownloadRef;
using NewsAssistantTryIt.TextAnalysisRef;

namespace NewsAssistantTryIt
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void btnWebDownload_Click(object sender, EventArgs e)
        {
            try
            {
                ///calling the WSDL service to download webpage content
                WebDownloadingServiceSoapClient client = new WebDownloadingServiceSoapClient();
                string result = client.WebDownload(txtWebUrl.Text);
                lblWebDownloadOutput.Text = Server.HtmlEncode(result);
            }
            catch (Exception ex)
            {

                ///readable error 
                lblWebDownloadOutput.Text = "Error: " + ex.Message;
            }
        }

        protected void btnNewsFocus_Click(object sender, EventArgs e)
        {
            try
            {
                ////building the REST URL using the topic entered by the user
                string topic = txtNewsTopic.Text.Trim();
                string url = "https://localhost:44341/api/newsfocus/search?topic=" + Uri.EscapeDataString(topic);

                using (WebClient client = new WebClient())
                {
                    ///call REST service and show result
                    string result = client.DownloadString(url);
                    lblNewsFocusOutput.Text = Server.HtmlEncode(result);
                }
            }
            catch (Exception ex)
            {
                lblNewsFocusOutput.Text = "Error: " + ex.Message;
            }
        }

        protected void btnKeywordRank_Click(object sender, EventArgs e)
        {
            try
            {
                ///call elective ASMX service for keyword ranking 
                TextAnalysisServiceSoapClient client = new TextAnalysisServiceSoapClient();
                string result = client.KeywordFrequencyRank(txtKeywordText.Text);
                lblKeywordRankOutput.Text = Server.HtmlEncode(result);
            }
            catch (Exception ex)
            {
                lblKeywordRankOutput.Text = "Error: " + ex.Message;
            }
        }

        protected void btnReadingScore_Click(object sender, EventArgs e)
        {
            try
            {
                ///call elctive ASMX service for readability calculation.
                TextAnalysisServiceSoapClient client = new TextAnalysisServiceSoapClient();
                string result = client.ReadingDifficultyScore(txtReadingText.Text);
                lblReadingScoreOutput.Text = Server.HtmlEncode(result);
            }
            catch (Exception ex)
            {
                lblReadingScoreOutput.Text = "Error: " + ex.Message;
            }
        }
    }
}













