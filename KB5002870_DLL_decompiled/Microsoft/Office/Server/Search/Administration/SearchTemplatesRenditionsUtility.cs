using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SearchTemplatesRenditionsUtility
{
	internal static ImageRendition OldVideoImageRendtion;

	internal static ImageRendition NewVideoImageRendtion;

	internal static readonly ImageRendition[] ImageRenditions;

	private static string GetImageRenditionName(LocStringId renditionNameId)
	{
		return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ImageRenditionTitle_Format), new object[1] { StringResourceManager.GetString(renditionNameId) });
	}

	internal static void ProvisionImageRenditions(SPSite site, bool remove)
	{
		string text = (remove ? "removing" : "provisioning");
		ULS.SendTraceTag(1951872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.ProvisionImageRenditions start {0} renditions for site at {1}", text, "<PII site.Url>");
		ImageRenditionCollection renditions = SiteImageRenditions.GetRenditions(site);
		bool flag = false;
		ImageRendition[] imageRenditions = ImageRenditions;
		foreach (ImageRendition rendition in imageRenditions)
		{
			flag |= EnsureRenditionProvisioned(renditions, rendition, remove);
		}
		if (flag)
		{
			renditions.Update();
			ULS.SendTraceTag(1951873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.ProvisionImageRenditions updated renditions for site at {0}", "<PII site.Url>");
		}
		else
		{
			ULS.SendTraceTag(1951874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.ProvisionImageRenditions no need to update renditions for site at {0}", "<PII site.Url>");
		}
		ULS.SendTraceTag(1951875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.ProvisionImageRenditions end {0} renditions for site at {1}", text, "<PII site.Url>");
	}

	internal static void UpdateImageRenditionForVideo(SPSite site)
	{
		UpdateImageRendition(site, OldVideoImageRendtion, NewVideoImageRendtion);
	}

	private static void UpdateImageRendition(SPSite site, ImageRendition oldRendition, ImageRendition newRendition)
	{
		ULS.SendTraceTag(2389401u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.UpdateRendition start updating the rendition '{0}' for site at {1}", "<PII oldRendition.Name>", "<PII site.Url>");
		ImageRenditionCollection renditions = SiteImageRenditions.GetRenditions(site);
		bool flag = false;
		ImageRendition renditionByNameAndDimensions = renditions.GetRenditionByNameAndDimensions(oldRendition.Name, oldRendition.Width, oldRendition.Height);
		if (renditionByNameAndDimensions != null)
		{
			renditions.Remove(renditionByNameAndDimensions);
			flag = true;
		}
		if (flag | EnsureRenditionProvisioned(renditions, newRendition, remove: false))
		{
			renditions.Update();
			ULS.SendTraceTag(2389402u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.UpdateRendition updated rendition '{0}' for site at {1}", "<PII newRendition.Name>", "<PII site.Url>");
		}
		else
		{
			ULS.SendTraceTag(2389403u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.UpdateRendition no need to update rendition '{0}' for site at {1}", "<PII newRendition.Name>", "<PII site.Url>");
		}
		ULS.SendTraceTag(2389404u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchTemplatesRenditionsUtility.UpdateRendition end updating the rendition '{0}' for site at {1}", "<PII oldRendition.Name>", "<PII site.Url>");
	}

	private static bool EnsureRenditionProvisioned(ImageRenditionCollection renditions, ImageRendition rendition, bool remove)
	{
		ImageRendition renditionByNameAndDimensions = renditions.GetRenditionByNameAndDimensions(rendition.Name, rendition.Width, rendition.Height);
		if ((remove && renditionByNameAndDimensions == null) || (!remove && renditionByNameAndDimensions != null))
		{
			return false;
		}
		if (remove)
		{
			renditions.Remove(renditionByNameAndDimensions);
		}
		else
		{
			renditions.Add(rendition);
		}
		ULS.SendTraceTag(1951876u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchTemplatesRenditionsUtility.EnsureRenditionProvisioned {0} rendition {1} with width={2} and height={3}", remove ? "removed" : "added", "<PII rendition.Name>", rendition.Width, rendition.Height);
		return true;
	}

	static SearchTemplatesRenditionsUtility()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		ImageRendition val = new ImageRendition();
		val.Name = GetImageRenditionName(LocStringId.ImageRenditionTitle_Video);
		val.Width = 101;
		val.Height = 57;
		OldVideoImageRendtion = val;
		ImageRendition val2 = new ImageRendition();
		val2.Name = GetImageRenditionName(LocStringId.ImageRenditionTitle_Video);
		val2.Width = 120;
		val2.Height = 68;
		NewVideoImageRendtion = val2;
		ImageRendition[] array = (ImageRendition[])(object)new ImageRendition[4];
		ImageRendition val3 = new ImageRendition();
		val3.Name = GetImageRenditionName(LocStringId.ImageRenditionTitle_Picture3Lines);
		val3.Width = 100;
		val3.Height = 100;
		array[0] = val3;
		ImageRendition val4 = new ImageRendition();
		val4.Name = GetImageRenditionName(LocStringId.ImageRenditionTitle_PictureOnTop);
		val4.Width = 304;
		val4.Height = 100;
		array[1] = val4;
		ImageRendition val5 = new ImageRendition();
		val5.Name = GetImageRenditionName(LocStringId.ImageRenditionTitle_LargePicture);
		val5.Width = 468;
		val5.Height = 220;
		array[2] = val5;
		array[3] = NewVideoImageRendtion;
		ImageRenditions = array;
	}
}
