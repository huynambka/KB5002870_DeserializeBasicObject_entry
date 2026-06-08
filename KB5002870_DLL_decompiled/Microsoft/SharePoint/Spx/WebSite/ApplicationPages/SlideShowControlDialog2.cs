using System;
using System.Collections;
using System.Globalization;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class SlideShowControlDialog2 : WebHostingDialogBase
{
	protected string galleryImagesScript = string.Empty;

	protected override void OnPreRender(EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		base.OnPreRender(e);
		FileManager val = null;
		ArrayList arrayList = new ArrayList();
		SPWeb web = SPContext.Current.Web;
		if (web != null)
		{
			val = new FileManager(web);
			SPFile[] array = default(SPFile[]);
			string[] array2 = default(string[]);
			val.GetImageGalleryData((FileOrderBy)0, (SortOrder)0, ref array, ref array2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				SPFile val2 = array[i];
				arrayList.Add(string.Format(CultureInfo.InvariantCulture, "['{0}','{1}']", new object[2]
				{
					AntiXss.JavaScriptEncode(val2.ServerRelativeUrl, false).ToLowerInvariant(),
					AntiXss.JavaScriptEncode(array2[i], false).ToLowerInvariant()
				}));
			}
		}
		galleryImagesScript = string.Format(CultureInfo.InvariantCulture, "var galleryImages = [ {0} ];", new object[1] { string.Join(",", (string[])arrayList.ToArray(typeof(string))) });
	}
}
