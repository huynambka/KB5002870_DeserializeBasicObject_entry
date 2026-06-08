using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200221D RID: 8733
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ImageLink : SPControl
	{
		// Token: 0x060156F3 RID: 87795 RVA: 0x0083E15F File Offset: 0x0083C35F
		internal static void AddImageToPage(string url)
		{
			ImageLink.GetImageReferences().Add(new ImageRegistration(url));
		}

		// Token: 0x060156F4 RID: 87796 RVA: 0x0083E171 File Offset: 0x0083C371
		internal static void AddImageToPage(ImageRegistration imgReg)
		{
			ImageLink.GetImageReferences().Add(imgReg);
		}

		// Token: 0x060156F5 RID: 87797 RVA: 0x0083E180 File Offset: 0x0083C380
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

		// Token: 0x060156F6 RID: 87798 RVA: 0x0083E1C8 File Offset: 0x0083C3C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("ImageLink Control Render"))
			{
				bool isStartPage = DeltaPage.IsStartPage;
				List<ImageRegistration> imageReferences = ImageLink.GetImageReferences();
				List<string> list = new List<string>();
				if (ImageLink.UsePreRendering && imageReferences.Count > 0)
				{
					writer.WriteLine("<div id=\"imgPrefetch\" style=\"display:none\">");
					foreach (ImageRegistration imageRegistration in imageReferences)
					{
						if (imageRegistration != null && !string.IsNullOrEmpty(imageRegistration.ImageUrl) && (!isStartPage || imageRegistration.IsCssRelated) && !list.Contains(imageRegistration.ImageUrl))
						{
							writer.WriteLine("<img src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPUtility.GetThemedImageUrl(imageRegistration.ImageUrl, null)) + "\" />");
							list.Add(imageRegistration.ImageUrl);
						}
					}
					writer.WriteLine("</div>");
				}
			}
		}

		// Token: 0x170065E9 RID: 26089
		// (get) Token: 0x060156F7 RID: 87799 RVA: 0x0083E2D0 File Offset: 0x0083C4D0
		private static bool UsePreRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400DE39 RID: 56889
		private const string KeyImgRefs = "sp-images";
	}
}
