using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Internal.SitePages
{
	// Token: 0x020010C1 RID: 4289
	internal static class SitePageGlobals
	{
		// Token: 0x0600ACB3 RID: 44211 RVA: 0x00457EAC File Offset: 0x004560AC
		internal static byte[] GetDefaultPageMarkupAsBytes()
		{
			byte[] array = new byte[SitePageGlobals.DefaultPageMarkupAsBytes.Length];
			Array.Copy(SitePageGlobals.DefaultPageMarkupAsBytes, array, SitePageGlobals.DefaultPageMarkupAsBytes.Length);
			return array;
		}

		// Token: 0x0600ACB4 RID: 44212 RVA: 0x00457EDC File Offset: 0x004560DC
		internal static SPFile EnsureSitePageContentType(SPFile pageFile, SPContentTypeId sitePageContentTypeId)
		{
			if (!SPKillSwitch.IsActivated(new Guid("A56DF841-CC45-4828-B7C2-5D9C714DFDAA"), "11/28/2016", "EnsureSitePageContentTypeOnCreate") && !pageFile.Item.Fields.ContainsFieldWithStaticName("ClientSideApplicationId"))
			{
				SPList documentLibrary = pageFile.DocumentLibrary;
				ULS.SendTraceTag(24262400U, SitePageGlobals.ulscat, ULSTraceLevel.High, "While attempting to create a Site Page, found that the Site Page content type is missing or corrupted. Will attempt to auto-fix.");
				SPContentType spcontentType = documentLibrary.ParentWeb.AvailableContentTypes[sitePageContentTypeId];
				if (spcontentType == null)
				{
					ULS.SendTraceTag(24262401U, SitePageGlobals.ulscat, ULSTraceLevel.Unexpected, "Site Pages content type is unexpectedly not found in the web, unable to automatically fix up the site pages library");
					throw new InvalidOperationException();
				}
				if (documentLibrary.ParentWeb.Features[FeatureIds.SitePages] == null)
				{
					ULS.SendTraceTag(24262402U, SitePageGlobals.ulscat, ULSTraceLevel.High, "Site Pages feature is not active in the web, so not auto-fixing.");
					throw new NotSupportedException();
				}
				if (!documentLibrary.ContentTypes.BestMatch(spcontentType.Id).Parent.Equals(spcontentType.Id))
				{
					if (!SitePageGlobals.DoesLibraryHaveSitePageContentTypeWithWrongId(spcontentType, documentLibrary))
					{
						ULS.SendTraceTag(24262403U, SitePageGlobals.ulscat, ULSTraceLevel.Medium, "Site Pages content type is not present in the library, adding it");
						spcontentType = documentLibrary.ContentTypes.Add(spcontentType);
					}
				}
				else
				{
					ULS.SendTraceTag(24262404U, SitePageGlobals.ulscat, ULSTraceLevel.High, "Site Pages content type is already present in the library, not able to automatically fix up the site pages library");
				}
				pageFile = documentLibrary.ParentWeb.GetFile(pageFile.UniqueId);
			}
			return pageFile;
		}

		// Token: 0x0600ACB5 RID: 44213 RVA: 0x00458030 File Offset: 0x00456230
		internal static bool DoesLibraryHaveSitePageContentTypeWithWrongId(SPContentType webSitePage, SPList sitePagesLibrary)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(new Guid("D9ECA9D5-B7DD-46B1-95B5-6B817FCBB8BE"), "11/28/2017", "SitePagesReplaceInvalidCt"))
			{
				SPContentType spcontentType = sitePagesLibrary.ContentTypes["Site Page"];
				if (spcontentType != null)
				{
					ULS.SendTraceTag(25970202U, SitePageGlobals.ulscat, ULSTraceLevel.Medium, "Found a potential match for the Site Page content type");
					List<Guid> list = new List<Guid>();
					foreach (object obj in webSitePage.Fields)
					{
						SPField spfield = (SPField)obj;
						list.Add(spfield.Id);
					}
					bool flag2 = false;
					foreach (object obj2 in spcontentType.Fields)
					{
						SPField spfield2 = (SPField)obj2;
						if (!list.Contains(spfield2.Id))
						{
							flag2 = true;
							break;
						}
						list.Remove(spfield2.Id);
					}
					if (!flag2 && list.Count == 0)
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
						ULS.SendTraceTag(25970203U, SitePageGlobals.ulscat, ULSTraceLevel.Medium, "Found an exact field match in the Site Page content type");
						flag = true;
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
						ULS.SendTraceTag(25970204U, SitePageGlobals.ulscat, ULSTraceLevel.Medium, "Found a mismatch in the Site Page content type");
					}
				}
			}
			return flag;
		}

		// Token: 0x0400632C RID: 25388
		internal const string ClientSideApplicationIdFieldName = "ClientSideApplicationId";

		// Token: 0x0400632D RID: 25389
		internal const string ArticleLayoutTypeFieldName = "Article";

		// Token: 0x0400632E RID: 25390
		internal const string BannerImageFieldName = "BannerImageUrl";

		// Token: 0x0400632F RID: 25391
		internal const string CanvasContentFieldName = "CanvasContent1";

		// Token: 0x04006330 RID: 25392
		internal const string DescriptionFieldName = "Description";

		// Token: 0x04006331 RID: 25393
		internal const string LayoutContentFieldName = "LayoutWebpartsContent";

		// Token: 0x04006332 RID: 25394
		internal const string OriginalSourceUrlFieldName = "OriginalSourceUrl";

		// Token: 0x04006333 RID: 25395
		internal const string PageLayoutTypeFieldName = "PageLayoutType";

		// Token: 0x04006334 RID: 25396
		internal const string PromotedStateFieldName = "PromotedState";

		// Token: 0x04006335 RID: 25397
		internal const string TitleFieldName = "Title";

		// Token: 0x04006336 RID: 25398
		internal const string EmptyCanvasContent = "<div></div>";

		// Token: 0x04006337 RID: 25399
		private const string PageBody = "<%@ Page language=\"C#\" Inherits=\"Microsoft.SharePoint.WebControls.ClientSidePage, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";

		// Token: 0x04006338 RID: 25400
		private static readonly byte[] DefaultPageMarkupAsBytes = Encoding.UTF8.GetBytes("<%@ Page language=\"C#\" Inherits=\"Microsoft.SharePoint.WebControls.ClientSidePage, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>");

		// Token: 0x04006339 RID: 25401
		private static readonly ULSCat ulscat = ULSCat.msoulscat_WSS_General;
	}
}
