using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImageLink : SPControl
{
	private const string KeyImgRefs = "sp-images";

	private static bool UsePreRendering => true;

	internal static void AddImageToPage(string url)
	{
		GetImageReferences().Add(new ImageRegistration(url));
	}

	internal static void AddImageToPage(ImageRegistration imgReg)
	{
		GetImageReferences().Add(imgReg);
	}

	private static List<ImageRegistration> GetImageReferences()
	{
		List<ImageRegistration> list = HttpContext.Current.Items["sp-images"] as List<ImageRegistration>;
		if (list == null)
		{
			list = new List<ImageRegistration>();
			HttpContext.Current.Items["sp-images"] = list;
		}
		return list;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("ImageLink Control Render"))
		{
			bool isStartPage = DeltaPage.IsStartPage;
			List<ImageRegistration> imageReferences = GetImageReferences();
			List<string> list = new List<string>();
			if (!UsePreRendering || imageReferences.Count <= 0)
			{
				return;
			}
			writer.WriteLine("<div id=\"imgPrefetch\" style=\"display:none\">");
			foreach (ImageRegistration item in imageReferences)
			{
				if (item != null && !string.IsNullOrEmpty(item.ImageUrl) && (!isStartPage || item.IsCssRelated) && !list.Contains(item.ImageUrl))
				{
					writer.WriteLine("<img src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPUtility.GetThemedImageUrl(item.ImageUrl, null)) + "\" />");
					list.Add(item.ImageUrl);
				}
			}
			writer.WriteLine("</div>");
		}
	}
}
