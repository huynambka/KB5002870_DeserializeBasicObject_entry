using System.Reflection;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class WebPartRuntime
{
	public const string RuntimeNamespace = "http://schemas.microsoft.com/WebPart/v3/Publishing/runtime";

	private Page renderPage;

	private string feedTitle;

	public Page RenderPage
	{
		get
		{
			return renderPage;
		}
		set
		{
			renderPage = value;
		}
	}

	public string FeedTitle
	{
		get
		{
			return feedTitle;
		}
		set
		{
			feedTitle = value;
		}
	}

	public static string EnsureIsAllowedProtocol(string urlToCheck)
	{
		string result = string.Empty;
		if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
		{
			result = urlToCheck;
		}
		return result;
	}

	public string RegisterFeedUrl(string url, string type)
	{
		string text = EnsureIsAllowedProtocol(url);
		HtmlHead header = RenderPage.Header;
		if (header != null)
		{
			HtmlLink htmlLink = new HtmlLink();
			htmlLink.Href = text;
			htmlLink.Attributes.Add("rel", "alternate");
			htmlLink.Attributes.Add("type", type);
			htmlLink.Attributes.Add("title", FeedTitle);
			header.Controls.Add(htmlLink);
		}
		return text;
	}

	public static string GetPublishingResource(string resource)
	{
		return Resources.GetString(resource);
	}
}
