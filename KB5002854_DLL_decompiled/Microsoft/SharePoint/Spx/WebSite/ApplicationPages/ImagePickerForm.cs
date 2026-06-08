using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.UI;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

[ComVisible(false)]
public class ImagePickerForm : SharepointLayoutsPageBase
{
	protected string galleryImagesScript = string.Empty;

	protected string helpHookupScript = string.Empty;

	protected int imageCount;

	private string titleres = "IP_Header_Insert";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected string IPTitle => Loc.Get(titleres);

	protected void Page_Load(object sender, EventArgs e)
	{
		string text = ((Page)this).Request.QueryString["op"];
		if (text == "select")
		{
			titleres = "IP_Header_Select";
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
		galleryImagesScript = GetGalleryImages();
	}

	protected override void OnInit(EventArgs e)
	{
		((AdminPageBase)this).OnInit(e);
	}

	private string GetGalleryImages()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		imageCount = 0;
		FileManager val = null;
		ArrayList arrayList = new ArrayList();
		SPWeb web = SPContext.Current.Web;
		if (web != null)
		{
			val = new FileManager(web);
			SPFile[] array = default(SPFile[]);
			string[] array2 = default(string[]);
			val.GetImageGalleryData((FileOrderBy)0, (SortOrder)0, ref array, ref array2);
			for (int i = 0; i < array.Length; i++)
			{
				SPFile val2 = array[i];
				string value = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { val2.Properties["vti_lastwidth"] });
				string value2 = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { val2.Properties["vti_lastheight"] });
				if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
				{
					arrayList.Add(string.Format(CultureInfo.InvariantCulture, "['{0}','{1}',{2},{3},{4}]", AntiXss.JavaScriptEncode(val2.ServerRelativeUrl, false).ToLowerInvariant(), AntiXss.JavaScriptEncode(array2[i], false).ToLowerInvariant(), val2.Length, val2.Properties["vti_lastwidth"], val2.Properties["vti_lastheight"]));
					imageCount++;
				}
			}
		}
		return string.Join(",", (string[])arrayList.ToArray(typeof(string)));
	}
}
