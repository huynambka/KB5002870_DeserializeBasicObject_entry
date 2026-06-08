using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200175A RID: 5978
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWikiPageHomePageFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600F7C1 RID: 63425 RVA: 0x0060AA44 File Offset: 0x00608C44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			string text = SPUtility.EnsureWikiPageHomePage(spweb, new SPUtility.ProvisionWikiPage(SPUtility.ProvisionWikiPageHomePage));
			SPFolder rootFolder = spweb.RootFolder;
			string welcomePage = rootFolder.WelcomePage;
			SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
			if (properties2["OldWelcomePage"] == null)
			{
				properties2.Add(new SPFeatureProperty(properties2, "OldWelcomePage", welcomePage));
				properties2.Update();
			}
			string webRelativeUrlFromUrl = spweb.GetWebRelativeUrlFromUrl(text);
			rootFolder.WelcomePage = webRelativeUrlFromUrl;
			rootFolder.Update();
			if (SPWikiPageHomePageFeatureReceiver.IsTeamSite(spweb))
			{
				SPWikiPageHomePageFeatureReceiver.AddSitePagesFeatureOnActivation(spweb);
				SPWikiPageHomePageFeatureReceiver.AddNewsFeature(spweb);
			}
		}

		// Token: 0x0600F7C2 RID: 63426 RVA: 0x0060AAE4 File Offset: 0x00608CE4
		private static void AddNewsFeature(SPWeb web)
		{
			if (!SPKillSwitch.IsActivated(new Guid("F5627BD0-8E9D-478D-B248-A1AA716AD0BB"), "11/11/2016", "Install news feature for team site"))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddNewsFeature", TaggingUtilities.ReserveTag(20260377U), TaggingUtilities.ReserveTag(20260378U), TaggingUtilities.ReserveTag(20260379U), SPLogType.Diagnostic, null))
				{
					try
					{
						ULS.SendTraceTag(20260380U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: call into AddNewsFeature");
						if (web.Features[FeatureIds.NewsPage] != null)
						{
							spreliabilityMonitor.Success(null);
							ULS.SendTraceTag(20260381U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: News Pages feature already activated");
						}
						else if (web.Features[FeatureIds.SitePages] == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20242583U), "AddNewsFeature: skipped as SitePages feature isn't activated", null);
							ULS.SendTraceTag(20260382U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: skipped as SitePages feature isn't activated");
						}
						else
						{
							web.Features.Add(FeatureIds.NewsPage);
							spreliabilityMonitor.Success(null);
							ULS.SendTraceTag(20260383U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddNewsFeature: Add AddNewsFeature feature complete");
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20242586U), ex, null);
						ULS.SendExceptionTag(20260384U, ULSCat.msoulscat_WSS_General, ex, "AddNewsFeature: Unexpected failure occurred", new object[0]);
						throw;
					}
				}
			}
		}

		// Token: 0x0600F7C3 RID: 63427 RVA: 0x0060AC4C File Offset: 0x00608E4C
		private static void AddSitePagesFeatureOnActivation(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddSitePageToNewTeam", TaggingUtilities.ReserveTag(18658711U), TaggingUtilities.ReserveTag(18658712U), TaggingUtilities.ReserveTag(18658713U), SPLogType.Diagnostic, null))
			{
				if (web.Site.CompatibilityLevel < 15)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18938072U), "Site is not in 15 compatibility mode", null);
				}
				else
				{
					ULS.SendTraceTag(18938073U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed compatibility level check");
					if (web.Features[FeatureIds.SitePages] != null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658715U), "Feature already present", null);
					}
					else
					{
						ULS.SendTraceTag(18938074U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: SitePages is not yet present");
						ULS.SendTraceTag(18658714U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding the SitePages feature to the web...");
						web.Features.Add(FeatureIds.SitePages);
						spreliabilityMonitor.Success(null);
					}
				}
			}
		}

		// Token: 0x0600F7C4 RID: 63428 RVA: 0x0060AD50 File Offset: 0x00608F50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
			SPFeatureProperty spfeatureProperty = properties2["OldWelcomePage"];
			if (spfeatureProperty != null)
			{
				SPFolder rootFolder = spweb.RootFolder;
				rootFolder.WelcomePage = spfeatureProperty.Value;
				rootFolder.Update();
				return;
			}
			ULS.SendTraceTag(880423794U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WikiPageHomePage] OldWelcomePage feature property not found for web at " + spweb.ServerRelativeUrl);
		}

		// Token: 0x0600F7C5 RID: 63429 RVA: 0x0060ADE0 File Offset: 0x00608FE0
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
			}
			if (upgradeActionName.Equals("WebPartPage"))
			{
				SPList sitePagesLibrary = spweb.SitePagesLibrary;
				if (sitePagesLibrary != null)
				{
					spweb.Lists.EnsureSitePagesWebPartContentType(spweb, sitePagesLibrary);
				}
			}
			else if (upgradeActionName.Equals("AddSitePage"))
			{
				this.AddSitePagesIfAppropriate(spweb);
			}
			else if (upgradeActionName.Equals("AddNewsFeature") && SPWikiPageHomePageFeatureReceiver.IsTeamSite(spweb))
			{
				SPWikiPageHomePageFeatureReceiver.AddNewsFeature(spweb);
			}
			else if (upgradeActionName.Equals("AddGroupifyMenuButton") && SPWikiPageHomePageFeatureReceiver.IsTeamSite(spweb))
			{
				this.AddGroupifyMenuButton(spweb);
			}
			base.FeatureUpgrading(properties, upgradeActionName, parameters);
		}

		// Token: 0x0600F7C6 RID: 63430 RVA: 0x0060AE9C File Offset: 0x0060909C
		private void AddSitePagesIfAppropriate(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddSitePageToTeam", TaggingUtilities.ReserveTag(18616774U), TaggingUtilities.ReserveTag(18616775U), TaggingUtilities.ReserveTag(18616776U), SPLogType.Diagnostic, null))
			{
				try
				{
					ULS.SendTraceTag(18616778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed flight check");
					if (web.Features[FeatureIds.SitePages] != null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616779U), "SitePages feature already activated", null);
					}
					else
					{
						ULS.SendTraceTag(18616780U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed Site Pages Feature check");
						if (web.Features[new Guid("22A9EF51-737B-4ff2-9346-694633FE4416")] != null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616781U), "Publishing feature already activated", null);
						}
						else
						{
							ULS.SendTraceTag(18616782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed Publishing Feature check");
							if (!SPWikiPageHomePageFeatureReceiver.IsTeamSite(web))
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18658717U), "Web is not a Team Site template", null);
							}
							else
							{
								ULS.SendTraceTag(18658718U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed Web Template check");
								if (!string.IsNullOrEmpty(web.GetProperty(SitePagesFeatureReceiver.SitePagesOptOutKey) as string))
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19981440U), "Web has opted out", null);
								}
								else
								{
									ULS.SendTraceTag(19981441U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed web opt-out check");
									SPList sitePagesLibrary = web.SitePagesLibrary;
									int num = 0;
									if (sitePagesLibrary != null)
									{
										num = sitePagesLibrary.ItemCount;
										if (sitePagesLibrary.ItemCount > SPWikiPageHomePageFeatureReceiver.SITEPAGES_POWER_USER_ITEM_LIMIT)
										{
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616783U), "Site Pages library has too many items", new Dictionary<string, object> { { "sitePagesLibraryCount", num } });
											return;
										}
									}
									ULS.SendTraceTag(18616784U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed SitePagesLibraryCount check");
									SPList siteAssetsLibrary = web.SiteAssetsLibrary;
									int num2 = 0;
									if (siteAssetsLibrary != null)
									{
										SPQuery spquery = new SPQuery();
										spquery.RowLimit = (uint)(SPWikiPageHomePageFeatureReceiver.SITEPAGES_POWER_USER_ITEM_LIMIT + 1);
										StringBuilder stringBuilder = new StringBuilder("<Where>");
										stringBuilder.Append("<Eq><FieldRef Name=\"File_x0020_Type\" /><Value Type='Text'>aspx</Value></Eq>");
										stringBuilder.Append("</Where>");
										spquery.Query = stringBuilder.ToString();
										spquery.ViewFields = "<FieldRef Name=\"ID\" />" + "<FieldRef Name=\"File_x0020_Type\" />";
										spquery.ViewFieldsOnly = true;
										SPListItemCollection items = siteAssetsLibrary.GetItems(spquery);
										num2 = items.Count;
										if (num2 > SPWikiPageHomePageFeatureReceiver.SITEPAGES_POWER_USER_ITEM_LIMIT)
										{
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616785U), "Site Assets library has too many aspx files", new Dictionary<string, object> { { "siteAssetsLibraryCount", num2 } });
											return;
										}
									}
									ULS.SendTraceTag(18616786U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed SiteAssetsLibraryCount check");
									if (num + num2 > SPWikiPageHomePageFeatureReceiver.SITEPAGES_POWER_USER_ITEM_LIMIT)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18616787U), "The Site Pages and Site Assets libraries comblined have too many pages", new Dictionary<string, object>
										{
											{ "sitePagesLibraryCount", num },
											{ "siteAssetsLibraryCount", num2 }
										});
									}
									else
									{
										ULS.SendTraceTag(18616788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: Passed combined count check. Now activating feature...");
										web.Features.Add(FeatureIds.SitePages);
										spreliabilityMonitor.Success(new Dictionary<string, object>
										{
											{ "sitePagesLibraryCount", num },
											{ "siteAssetsLibraryCount", num2 }
										});
										ULS.SendTraceTag(18616789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddSitePagesIfAppropriate: SitePages feature activation complete");
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18616790U), ex, null);
					ULS.SendExceptionTag(18616791U, ULSCat.msoulscat_WSS_General, ex, "AddSitePagesIfAppropriate: Unexpected failure occurred", new object[0]);
					throw;
				}
			}
		}

		// Token: 0x0600F7C7 RID: 63431 RVA: 0x0060B27C File Offset: 0x0060947C
		private void AddGroupifyMenuButton(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddGroupifyMenuButtonToTeamSite", TaggingUtilities.ReserveTag(24421080U), TaggingUtilities.ReserveTag(24421081U), TaggingUtilities.ReserveTag(24421082U), SPComponentId.Groups, SPFeatureId.Groups_Groupify, SPOperationId.Groups_Groupify_AddGroupifyMenuButton, SPLogType.Engagement, null))
			{
				if (web.IsRootWeb)
				{
					try
					{
						web.Features.Add(new Guid("5007DF5B-1EEA-49F8-9C02-5DEBC81CE3F2"));
						spreliabilityMonitor.Success(null);
						goto IL_00B0;
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24421083U), ex, null);
						ULS.SendExceptionTag(24421084U, ULSCat.msoulscat_WSS_General, ex, "AddGroupifyMenuButtonToTeamSite: Unexpected failure occurred", new object[0]);
						goto IL_00B0;
					}
				}
				spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24421085U), "Web is not a rootweb", null);
				IL_00B0:;
			}
		}

		// Token: 0x0600F7C8 RID: 63432 RVA: 0x0060B364 File Offset: 0x00609564
		private static bool IsTeamSite(SPWeb web)
		{
			return web.WebTemplateId == 1 && web.Configuration == 0;
		}

		// Token: 0x040099E6 RID: 39398
		private static readonly int SITEPAGES_POWER_USER_ITEM_LIMIT = 10;
	}
}
