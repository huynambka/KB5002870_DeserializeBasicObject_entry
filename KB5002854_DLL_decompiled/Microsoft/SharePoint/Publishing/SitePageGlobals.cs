using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Publishing;

internal static class SitePageGlobals
{
	internal const string ClientSideApplicationIdFieldName = "ClientSideApplicationId";

	internal const string ArticleLayoutTypeFieldName = "Article";

	internal const string BannerImageFieldName = "BannerImageUrl";

	internal const string CanvasContentFieldName = "CanvasContent1";

	internal const string DescriptionFieldName = "Description";

	internal const string LayoutContentFieldName = "LayoutWebpartsContent";

	internal const string OriginalSourceUrlFieldName = "OriginalSourceUrl";

	internal const string PageLayoutTypeFieldName = "PageLayoutType";

	internal const string PromotedStateFieldName = "PromotedState";

	internal const string TitleFieldName = "Title";

	internal const string EmptyCanvasContent = "<div></div>";

	private const string PageBody = "<%@ Page language=\"C#\" Inherits=\"Microsoft.SharePoint.WebControls.ClientSidePage, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";

	private static readonly byte[] DefaultPageMarkupAsBytes = Encoding.UTF8.GetBytes("<%@ Page language=\"C#\" Inherits=\"Microsoft.SharePoint.WebControls.ClientSidePage, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>");

	private static readonly ULSCat ulscat = ULSCat.msoulscat_CMS_Provisioning;

	internal static byte[] GetDefaultPageMarkupAsBytes()
	{
		byte[] array = new byte[DefaultPageMarkupAsBytes.Length];
		Array.Copy(DefaultPageMarkupAsBytes, array, DefaultPageMarkupAsBytes.Length);
		return array;
	}

	internal static SPFile EnsureSitePageContentType(SPFile pageFile, SPContentTypeId sitePageContentTypeId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (!SPKillSwitch.IsActivated(new Guid("A56DF841-CC45-4828-B7C2-5D9C714DFDAA"), "11/28/2016", "EnsureSitePageContentTypeOnCreate") && !((SPItem)pageFile.Item).Fields.ContainsFieldWithStaticName("ClientSideApplicationId"))
		{
			SPList documentLibrary = (SPList)(object)pageFile.DocumentLibrary;
			ULS.SendTraceTag(24262400u, ulscat, ULSTraceLevel.High, "While attempting to create a Site Page, found that the Site Page content type is missing or corrupted. Will attempt to auto-fix.");
			SPContentType val = documentLibrary.ParentWeb.AvailableContentTypes[sitePageContentTypeId];
			if (val == null)
			{
				ULS.SendTraceTag(24262401u, ulscat, ULSTraceLevel.Unexpected, "Site Pages content type is unexpectedly not found in the web, unable to automatically fix up the site pages library");
				throw new InvalidOperationException();
			}
			if (documentLibrary.ParentWeb.Features[FeatureIds.SitePages] == null)
			{
				ULS.SendTraceTag(24262402u, ulscat, ULSTraceLevel.High, "Site Pages feature is not active in the web, so not auto-fixing.");
				throw new NotSupportedException();
			}
			SPContentTypeId val2 = documentLibrary.ContentTypes.BestMatch(val.Id);
			if (!((object)((SPContentTypeId)(ref val2)).Parent/*cast due to .constrained prefix*/).Equals((object)val.Id))
			{
				if (!DoesLibraryHaveSitePageContentTypeWithWrongId(val, documentLibrary))
				{
					ULS.SendTraceTag(24262403u, ulscat, ULSTraceLevel.Medium, "Site Pages content type is not present in the library, adding it");
					val = documentLibrary.ContentTypes.Add(val);
				}
			}
			else
			{
				ULS.SendTraceTag(24262404u, ulscat, ULSTraceLevel.High, "Site Pages content type is already present in the library, not able to automatically fix up the site pages library");
			}
			pageFile = documentLibrary.ParentWeb.GetFile(pageFile.UniqueId);
		}
		return pageFile;
	}

	internal static bool DoesLibraryHaveSitePageContentTypeWithWrongId(SPContentType webSitePage, SPList sitePagesLibrary)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		bool result = false;
		if (!SPKillSwitch.IsActivated(new Guid("D9ECA9D5-B7DD-46B1-95B5-6B817FCBB8BE"), "11/28/2017", "SitePagesReplaceInvalidCt"))
		{
			SPContentType val = sitePagesLibrary.ContentTypes["Site Page"];
			if (val != null)
			{
				ULS.SendTraceTag(25970202u, ulscat, ULSTraceLevel.Medium, "Found a potential match for the Site Page content type");
				List<Guid> list = new List<Guid>();
				foreach (SPField item in (SPBaseCollection)webSitePage.Fields)
				{
					SPField val2 = item;
					list.Add(val2.Id);
				}
				bool flag = false;
				foreach (SPField item2 in (SPBaseCollection)val.Fields)
				{
					SPField val3 = item2;
					if (list.Contains(val3.Id))
					{
						list.Remove(val3.Id);
						continue;
					}
					flag = true;
					break;
				}
				if (!flag && list.Count == 0)
				{
					SPUserEngagement.WriteDiagnosticEvent("SPPages.CreateOrEditAPI.HasExactCTWithWrongId", new Dictionary<string, object>
					{
						{
							"webTemplate",
							sitePagesLibrary.ParentWeb.WebTemplate + "#" + sitePagesLibrary.ParentWeb.Configuration
						},
						{
							"webCreatedUTC",
							sitePagesLibrary.ParentWeb.Created.ToUniversalTime().ToString()
						},
						{
							"isRootWeb",
							sitePagesLibrary.ParentWeb.IsRootWeb
						}
					});
					ULS.SendTraceTag(25970203u, ulscat, ULSTraceLevel.Medium, "Found an exact field match in the Site Page content type");
					result = true;
				}
				else
				{
					SPUserEngagement.WriteDiagnosticEvent("SPPages.CreateOrEditAPI.HasDifferentCTWithWrongId", new Dictionary<string, object>
					{
						{
							"webTemplate",
							sitePagesLibrary.ParentWeb.WebTemplate + "#" + sitePagesLibrary.ParentWeb.Configuration
						},
						{
							"webCreatedUTC",
							sitePagesLibrary.ParentWeb.Created.ToUniversalTime().ToString()
						},
						{
							"isRootWeb",
							sitePagesLibrary.ParentWeb.IsRootWeb
						}
					});
					ULS.SendTraceTag(25970204u, ulscat, ULSTraceLevel.Medium, "Found a mismatch in the Site Page content type");
				}
			}
		}
		return result;
	}
}
