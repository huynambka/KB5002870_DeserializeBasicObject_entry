using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal class PublishingBaseUrl : WebControl
{
	private const string ContextKey = "_PublishingBaseUrl_FolderUrl";

	public static string FolderUrl
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return string.Empty;
			}
			if (!(current.Items["_PublishingBaseUrl_FolderUrl"] is string result))
			{
				return string.Empty;
			}
			return result;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "BaseUrl");
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				throw new InvalidOperationException(Resources.GetString("CacheManagerHttpContextIsNull"));
			}
			if (value.Length == 0)
			{
				current.Items["_PublishingBaseUrl_FolderUrl"] = null;
				return;
			}
			HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(value);
			if (httpUrlBuilder.Relativity == HttpUrlRelativity.Absolute && httpUrlBuilder.Query.AsString.Length == 0)
			{
				int count = httpUrlBuilder.Path.Segments.Count;
				if (count > 0 && httpUrlBuilder.Path.Segments[checked(count - 1)].Length == 0)
				{
					current.Items["_PublishingBaseUrl_FolderUrl"] = httpUrlBuilder.ToString();
					return;
				}
			}
			throw new InvalidOperationException(Resources.GetFormattedString("PublishingBaseUrlInvalidSyntax", value));
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void Render(HtmlTextWriter writer)
	{
		if (!DeltaPage.IsRenderingDelta(Page))
		{
			string folderUrl = FolderUrl;
			if (!string.IsNullOrEmpty(folderUrl))
			{
				writer.WriteLine("<base href=\"{0}\" />", HttpEncodingUtility.HtmlAttributeEncode(folderUrl));
			}
		}
	}
}
