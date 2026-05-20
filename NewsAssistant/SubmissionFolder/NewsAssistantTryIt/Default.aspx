<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NewsAssistantTryIt._Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>NewsAssistant TryIt Page</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .section { border: 1px solid #cccccc; padding: 15px; margin-bottom: 20px; }
        .title { font-size: 22px; font-weight: bold; margin-bottom: 10px; }
        .label { font-weight: bold; }
        .output { 
            white-space: pre-wrap; 
            background: #f4f4f4; 
            padding: 10px; 
            margin-top: 10px; 
            display: block;
            word-wrap: break-word;
            overflow-wrap: break-word;
            word-break: break-word;
        }
        textarea { width: 100%; height: 120px; }
        input[type=text] { width: 100%; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="title">NewsAssistant - TryIt Page</div>



        <!-- WSDL service section -->
        <div class="section">
            <div class="label">A. Service Description:</div>
            <div>Downloads webpage content from a given URL.</div>
            <div class="label">B. Service URL:</div>
            <div>https://localhost:44397/WebDownloadingService.asmx</div>
            <div class="label">C. Method Signature:</div>
            <div>string WebDownload(string url)</div>
            <div class="label">D. Input:</div>
            <asp:TextBox ID="txtWebUrl" runat="server"></asp:TextBox><br /><br />
            <div class="label">E. Invoke:</div>
            <asp:Button ID="btnWebDownload" runat="server" Text="Invoke WebDownload" OnClick="btnWebDownload_Click" /><br />
            <div class="label">F. Output:</div>
            <asp:Label ID="lblWebDownloadOutput" runat="server" CssClass="output"></asp:Label>
        </div>





        <!-- REST service section -->
        <div class="section">
            <div class="label">A. Service Description:</div>
            <div>Finds recent news article URLs for a given topic.</div>
            <div class="label">B. Service URL:</div>
            <div>https://localhost:44341/api/newsfocus/search?topic=AI</div>
            <div class="label">C. Method Signature:</div>
            <div>GET api/newsfocus/search?topic=value</div>
            <div class="label">D. Input:</div>
            <asp:TextBox ID="txtNewsTopic" runat="server"></asp:TextBox><br /><br />
            <div class="label">E. Invoke:</div>
            <asp:Button ID="btnNewsFocus" runat="server" Text="Invoke NewsFocus" OnClick="btnNewsFocus_Click" /><br />
            <div class="label">F. Output:</div>
            <asp:Label ID="lblNewsFocusOutput" runat="server" CssClass="output"></asp:Label>
        </div>





        <!-- Elective keyword ranking section -->
        <div class="section">
            <div class="label">A. Service Description:</div>
            <div>Ranks the most frequent meaningful keywords in input text.</div>
            <div class="label">B. Service URL:</div>
            <div>https://localhost:44398/TextAnalysisService.asmx</div>
            <div class="label">C. Method Signature:</div>
            <div>string KeywordFrequencyRank(string text)</div>
            <div class="label">D. Input:</div>
            <asp:TextBox ID="txtKeywordText" runat="server" TextMode="MultiLine"></asp:TextBox><br /><br />
            <div class="label">E. Invoke:</div>
            <asp:Button ID="btnKeywordRank" runat="server" Text="Invoke KeywordFrequencyRank" OnClick="btnKeywordRank_Click" /><br />
            <div class="label">F. Output:</div>
            <asp:Label ID="lblKeywordRankOutput" runat="server" CssClass="output"></asp:Label>
        </div>





        <!-- Elective readability section -->
        <div class="section">
            <div class="label">A. Service Description:</div>
            <div>Calculates the readability score and difficulty level of input text.</div>
            <div class="label">B. Service URL:</div>
            <div>https://localhost:44398/TextAnalysisService.asmx</div>
            <div class="label">C. Method Signature:</div>
            <div>string ReadingDifficultyScore(string text)</div>
            <div class="label">D. Input:</div>
            <asp:TextBox ID="txtReadingText" runat="server" TextMode="MultiLine"></asp:TextBox><br /><br />
            <div class="label">E. Invoke:</div>
            <asp:Button ID="btnReadingScore" runat="server" Text="Invoke ReadingDifficultyScore" OnClick="btnReadingScore_Click" /><br />
            <div class="label">F. Output:</div>
            <asp:Label ID="lblReadingScoreOutput" runat="server" CssClass="output"></asp:Label>
        </div>
    </form>
</body>
</html>






















