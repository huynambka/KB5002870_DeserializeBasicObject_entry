using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EEE RID: 7918
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SitePagesFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06013A2F RID: 80431 RVA: 0x0079DA84 File Offset: 0x0079BC84
		public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePagesFeatureActivation", TaggingUtilities.ReserveTag(18490659U), TaggingUtilities.ReserveTag(18490688U), TaggingUtilities.ReserveTag(18490689U), SPLogType.Diagnostic, null))
			{
				SPUtility.CheckForNull(receiverProperties, "receiverProperties");
				SPUtility.CheckForNull(receiverProperties.Feature, "receiverProperties.Feature");
				SPUtility.CheckForNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
				ULS.SendTraceTag(18441119U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site Pages Feature activation event handled.");
				bool flag = false;
				SPSite spsite = null;
				SPWeb spweb = null;
				try
				{
					spweb = (SPWeb)receiverProperties.Feature.Parent;
					if (!string.IsNullOrEmpty(spweb.GetProperty(SitePagesFeatureReceiver.SitePagesOptOutKey) as string))
					{
						ULS.SendTraceTag(19981442U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver: removing opt-out flag since user is opting back in");
						spweb.DeleteProperty(SitePagesFeatureReceiver.SitePagesOptOutKey);
						spweb.Update();
					}
					SPSecurity.RunWithElevatedSiteAndWeb(spweb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						SPWeb rootWeb = elevatedSite.RootWeb;
						if (rootWeb.Site.Features[FeatureIds.SitePagesResources] == null)
						{
							rootWeb.Site.Features.Add(FeatureIds.SitePagesResources, true);
						}
					});
					if (spweb.AvailableContentTypes[SitePagesFeatureReceiver.SitePageContentTypeId] == null)
					{
						spsite = new SPSite(spweb.Site.ID, spweb.Site.Zone);
						spweb = spsite.OpenWeb(spweb.ID);
						flag = true;
					}
					SPList splist;
					SitePagesFeatureReceiver.EnsurePagesLibraryAndContentType(spweb, out splist);
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexEnableMinorVersionForSitePages) && (SitePagesFeatureReceiver.IsGroupSite(spweb) || spweb.WebTemplateConfiguration == "STS#3"))
					{
						SitePagesFeatureReceiver.EnableMinorVersioningOnSitePagesLibrary(splist);
					}
					if (!SPKillSwitch.IsActivated(new Guid("c6dd3566-bf7e-41a5-8606-861082712159"), "6/30/2017", "SitePagesAddLocalizedNodeFeatureActivation"))
					{
						SitePagesFeatureReceiver.EnsureLocalizedPagesLinkInQuickLaunch(spweb, splist);
					}
					else
					{
						SitePagesFeatureReceiver.EnsurePagesLinkInQuickLaunch(spweb, splist);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18490690U), ex, null);
					ULS.SendTraceTag(18441120U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages Feature activation failed. Exception: {0}.", new object[] { ex.ToString() });
					throw;
				}
				finally
				{
					SitePagesFeatureReceiver.DisposeOfSiteAndWebIfLocallyConstructed(spsite, spweb, flag);
				}
			}
		}

		// Token: 0x06013A30 RID: 80432 RVA: 0x0079DCC8 File Offset: 0x0079BEC8
		private static void EnableMinorVersioningOnSitePagesLibrary(SPList sitePagesLibrary)
		{
			if (sitePagesLibrary != null && !sitePagesLibrary.EnableMinorVersions)
			{
				sitePagesLibrary.EnableMinorVersions = true;
				sitePagesLibrary.DraftVersionVisibility = DraftVisibilityType.Author;
				sitePagesLibrary.Update();
				ULS.SendTraceTag(20505291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver: Enabled minor versioning on the Site Pages library");
			}
		}

		// Token: 0x06013A31 RID: 80433 RVA: 0x0079DD00 File Offset: 0x0079BF00
		public override void FeatureUpgrading(SPFeatureReceiverProperties receiverProperties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePagesFeatureUpgrade", TaggingUtilities.ReserveTag(21348435U), TaggingUtilities.ReserveTag(21348436U), TaggingUtilities.ReserveTag(21348437U), SPLogType.Diagnostic, null))
			{
				try
				{
					SPWeb spweb = (SPWeb)receiverProperties.Feature.Parent;
					SPList splist;
					if (!SPKillSwitch.IsActivated(new Guid("ba4373ae-9290-46ab-917d-cab8bc9ff244"), "6/28/2017", "SitePagesAddLocalizedNodeFeatureUpgrade"))
					{
						splist = spweb.Lists.EnsureClientRenderedSitePagesLibrary();
					}
					else
					{
						SitePagesFeatureReceiver.EnsurePagesLibraryAndContentType(spweb, out splist);
					}
					if (upgradeActionName.Equals("AddPagesNode"))
					{
						SitePagesFeatureReceiver.AddPagesNodeInFeatureUpgrade(spweb, splist);
					}
					else if (!SPKillSwitch.IsActivated(new Guid("ba4373ae-9290-46ab-917d-cab8bc9ff244"), "6/28/2017", "SitePagesAddLocalizedNodeFeatureUpgrade") && upgradeActionName.Equals("LocalizePagesNode"))
					{
						SitePagesFeatureReceiver.AddLocalizedPagesNodeInFeatureUpgrade(spweb, splist);
					}
					if (!SPKillSwitch.IsActivated(new Guid("19b78bbd-4139-4133-bf1e-edca2e736576"), "4/16/2017", "UpdateSitePagesForMetadata"))
					{
						ULS.SendTraceTag(36233410U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver.FeatureUpgrading ActionName : {0}", new object[] { upgradeActionName });
						if (upgradeActionName.Equals("UpdateSitePagesForMetadata"))
						{
							SitePagesFeatureReceiver.UpdateSitePagesForMetadata(splist);
						}
					}
					if (!SPKillSwitch.IsActivated(new Guid("2b80dbbb-c03b-4499-9271-908536cc385c"), "4/13/2018", "WexSitePagesUpgradeRemoveObsoleteFields"))
					{
						ULS.SendTraceTag(36812879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver.FeatureUpgrading ActionName : {0}", new object[] { upgradeActionName });
						if (upgradeActionName.Equals("RemoveObsoleteSitePageFields"))
						{
							SitePagesFeatureReceiver.DeleteObsoleteSitePageFields(splist);
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21348438U), ex, null);
					throw;
				}
			}
		}

		// Token: 0x06013A32 RID: 80434 RVA: 0x0079DEBC File Offset: 0x0079C0BC
		private static void AddPagesNodeInFeatureUpgrade(SPWeb contextWeb, SPList sitePagesLibrary)
		{
			try
			{
				if (contextWeb.Features[FeatureIds.Publishing] == null)
				{
					SitePagesFeatureReceiver.EnsurePagesLinkInQuickLaunch(contextWeb, sitePagesLibrary);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21348439U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while adding the Pages Node during Feature upgrade. Exception: {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013A33 RID: 80435 RVA: 0x0079DF20 File Offset: 0x0079C120
		private static void AddLocalizedPagesNodeInFeatureUpgrade(SPWeb contextWeb, SPList sitePagesLibrary)
		{
			try
			{
				if (contextWeb.Features[FeatureIds.Publishing] == null)
				{
					SitePagesFeatureReceiver.EnsureLocalizedPagesLinkInQuickLaunch(contextWeb, sitePagesLibrary);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23647440U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while adding the Pages Node during Feature upgrade. Exception: {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013A34 RID: 80436 RVA: 0x0079DF84 File Offset: 0x0079C184
		private static void EnsurePagesLibraryAndContentType(SPWeb currentWeb, out SPList sitePagesLibrary)
		{
			sitePagesLibrary = null;
			using (new ThreadCultureScope(currentWeb))
			{
				bool flag = false;
				SPSite spsite = null;
				try
				{
					for (int i = 0; i < 3; i++)
					{
						try
						{
							sitePagesLibrary = currentWeb.Lists.EnsureClientRenderedSitePagesLibrary();
							break;
						}
						catch (Exception ex)
						{
							if (!(ex is SPException) && !(ex is COMException))
							{
								throw;
							}
							Guid id = currentWeb.Site.ID;
							Guid id2 = currentWeb.ID;
							SPUrlZone zone = currentWeb.Site.Zone;
							SitePagesFeatureReceiver.DisposeOfSiteAndWebIfLocallyConstructed(spsite, currentWeb, flag);
							spsite = new SPSite(id, zone);
							currentWeb = spsite.OpenWeb(id2);
							flag = true;
							ULS.SendTraceTag(20256287U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver: SPException or COMException hit while attempting to create Site Pages library. Invalidating web and retrying");
						}
					}
					if (sitePagesLibrary == null)
					{
						ULS.SendTraceTag(20256288U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages library unexpectedly unable to be created or retrieved, unable to activate the Site Pages Feature");
						throw new InvalidOperationException();
					}
					SPContentType spcontentType = currentWeb.AvailableContentTypes[SitePagesFeatureReceiver.SitePageContentTypeId];
					if (spcontentType == null)
					{
						ULS.SendTraceTag(18441121U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages content type is unexpectedly not found, unable to activate the Site Pages Feature");
						throw new InvalidOperationException();
					}
					if (!sitePagesLibrary.ContentTypes.BestMatch(spcontentType.Id).Parent.Equals(spcontentType.Id))
					{
						ULS.SendTraceTag(18490691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site Pages content type is not present in the library, adding it");
						try
						{
							spcontentType = sitePagesLibrary.ContentTypes.Add(spcontentType);
							goto IL_01D0;
						}
						catch (Exception ex2)
						{
							SPContentTypeId spcontentTypeId = sitePagesLibrary.ContentTypes.BestMatch(spcontentType.Id);
							if (spcontentTypeId.Parent.Equals(spcontentType.Id))
							{
								sitePagesLibrary.ContentTypes.Delete(spcontentTypeId);
								ULS.SendExceptionTag(20256289U, ULSCat.msoulscat_WSS_General, ex2, "SitePagesFeatureReceiver: exception while attempting to add Site Page content type. It has been removed.", new object[0]);
							}
							throw;
						}
					}
					ULS.SendTraceTag(18490692U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site Pages content type is already present in the library, not adding it");
					IL_01D0:;
				}
				finally
				{
					SitePagesFeatureReceiver.DisposeOfSiteAndWebIfLocallyConstructed(spsite, currentWeb, flag);
				}
			}
		}

		// Token: 0x06013A35 RID: 80437 RVA: 0x0079E1E0 File Offset: 0x0079C3E0
		private static void EnsurePagesLinkInQuickLaunch(SPWeb web, SPList sitePagesLibrary)
		{
			SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
			if (quickLaunch != null)
			{
				bool flag = false;
				foreach (object obj in quickLaunch)
				{
					SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
					if (spnavigationNode.Properties.Contains(SitePagesFeatureReceiver.SitePagesPropertyName))
					{
						flag = true;
						ULS.SendTraceTag(18490693U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is already present in the web, not adding it");
						break;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(18490694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is not yet present in the web, adding it");
					SPNavigationNode spnavigationNode2 = new SPNavigationNode(SPResource.GetString(web.LanguageCulture, "SitePagesLink", new object[0]), "SitePagesLink", sitePagesLibrary.DefaultViewUrl);
					quickLaunch.AddAsLast(spnavigationNode2);
					spnavigationNode2.Properties.Add(SitePagesFeatureReceiver.SitePagesPropertyName, true);
					spnavigationNode2.Update();
				}
			}
		}

		// Token: 0x06013A36 RID: 80438 RVA: 0x0079E2D8 File Offset: 0x0079C4D8
		private static void EnsureLocalizedPagesLinkInQuickLaunch(SPWeb web, SPList sitePagesLibrary)
		{
			SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
			if (quickLaunch != null)
			{
				bool flag = false;
				foreach (object obj in quickLaunch)
				{
					SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
					if (spnavigationNode.Properties.Contains(SitePagesFeatureReceiver.SitePagesPropertyName))
					{
						flag = true;
						ULS.SendTraceTag(23647441U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is already present in the web, not adding it");
						quickLaunch.Delete(spnavigationNode);
						SitePagesFeatureReceiver.AddPagesNode(quickLaunch, web, sitePagesLibrary);
					}
				}
				if (!flag)
				{
					SitePagesFeatureReceiver.AddPagesNode(quickLaunch, web, sitePagesLibrary);
				}
			}
		}

		// Token: 0x06013A37 RID: 80439 RVA: 0x0079E380 File Offset: 0x0079C580
		private static void AddPagesNode(SPNavigationNodeCollection nodes, SPWeb web, SPList sitePagesLibrary)
		{
			ULS.SendTraceTag(23647442U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is not yet present, or not yet localized in the web, adding it");
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,SitePagesLink", null, (uint)web.UICulture.LCID);
			SPNavigationNode spnavigationNode = new SPNavigationNode(localizedString, "$Resources:core,SitePagesLink", sitePagesLibrary.DefaultViewUrl);
			nodes.AddAsLast(spnavigationNode);
			spnavigationNode.Properties.Add(SitePagesFeatureReceiver.SitePagesPropertyName, true);
			spnavigationNode.Update();
		}

		// Token: 0x06013A38 RID: 80440 RVA: 0x0079E3F0 File Offset: 0x0079C5F0
		private static void UpdateSitePagesForMetadata(SPList sitePagesLibrary)
		{
			SitePagesFeatureReceiver.UnsealSitePageContentTypeOnList(sitePagesLibrary);
			SitePagesFeatureReceiver.BlockDeleteOutofBoxColumns(sitePagesLibrary);
		}

		// Token: 0x06013A39 RID: 80441 RVA: 0x0079E400 File Offset: 0x0079C600
		private static void UnsealSitePageContentTypeOnList(SPList sitePagesLibrary)
		{
			try
			{
				ULS.SendTraceTag(36233411U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type for list : ID - {0}", new object[] { sitePagesLibrary.ID });
				SPContentTypeId spcontentTypeId = sitePagesLibrary.ContentTypes.BestMatch(SitePagesFeatureReceiver.SitePageContentTypeId);
				if (spcontentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) || spcontentTypeId == SitePagesFeatureReceiver.SitePageContentTypeId)
				{
					ULS.SendTraceTag(36233412U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type for list : ID - {0}, content type id : {1}", new object[] { sitePagesLibrary.ID, spcontentTypeId });
					SPContentType spcontentType = sitePagesLibrary.ContentTypes[spcontentTypeId];
					ULS.SendTraceTag(36233413U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type. Contentype ID - {0}", new object[] { spcontentType.Id });
					if (spcontentType.Sealed)
					{
						spcontentType.Sealed = false;
						spcontentType.Update();
						ULS.SendTraceTag(36233414U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type done!");
					}
					else
					{
						ULS.SendTraceTag(36233415U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site Page content type was not sealed for list.");
					}
				}
				else
				{
					ULS.SendTraceTag(36233416U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Page content type not found on site pages library.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36233417U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while unsealing SitePage ContentType On Pages list during Feature upgrade. Exception: {0}.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013A3A RID: 80442 RVA: 0x0079E584 File Offset: 0x0079C784
		private static void BlockDeleteOutofBoxColumns(SPList sitePagesLibrary)
		{
			ULS.SendTraceTag(36233418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockDeleteOutofBoxColumns: Start. List ID {0}", new object[] { sitePagesLibrary.ID });
			foreach (Guid guid in SitePagesFeatureReceiver.SitePageOOBFieldIds)
			{
				SitePagesFeatureReceiver.BlockDeleteColumn(sitePagesLibrary, guid);
			}
			ULS.SendTraceTag(36233419U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockDeleteOutofBoxColumns: Success. List ID {0}", new object[] { sitePagesLibrary.ID });
		}

		// Token: 0x06013A3B RID: 80443 RVA: 0x0079E630 File Offset: 0x0079C830
		private static void BlockDeleteColumn(SPList sitePagesLibrary, Guid fieldId)
		{
			try
			{
				SPField spfield = sitePagesLibrary.Fields[fieldId];
				if (spfield == null)
				{
					ULS.SendTraceTag(36233420U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BlockColumnDelete : ListID - {0}, Unable to find field ID : {1}", new object[] { sitePagesLibrary.ID, fieldId });
				}
				else if (spfield.AllowDeletion == null || spfield.AllowDeletion.Value)
				{
					spfield.AllowDeletion = new bool?(false);
					spfield.Update();
					ULS.SendTraceTag(36233421U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockColumnDelete : Field value updated : ListID - {0}, field ID : {1}", new object[] { sitePagesLibrary.ID, fieldId });
				}
				else
				{
					ULS.SendTraceTag(36233422U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockColumnDelete : Field does not need to be updated ListID - {0}, field ID : {1}", new object[] { sitePagesLibrary.ID, fieldId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36233423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while blocking delete for field id {0}. Exception: {1}.", new object[]
				{
					fieldId,
					ex.ToString()
				});
			}
		}

		// Token: 0x06013A3C RID: 80444 RVA: 0x0079E778 File Offset: 0x0079C978
		private static void DeleteObsoleteSitePageFields(SPList sitePagesLibrary)
		{
			ULS.SendTraceTag(36812880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteObsoleteSitePageFields: Start. List ID {0}", new object[] { sitePagesLibrary.ID });
			foreach (Guid guid in SitePagesFeatureReceiver.DeleteObsoleteSitePageFieldIds)
			{
				SitePagesFeatureReceiver.DeleteField(sitePagesLibrary, guid);
			}
			ULS.SendTraceTag(36812881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteObsoleteSitePageFields: Success. List ID {0}", new object[] { sitePagesLibrary.ID });
		}

		// Token: 0x06013A3D RID: 80445 RVA: 0x0079E824 File Offset: 0x0079CA24
		private static void DeleteField(SPList sitePagesLibrary, Guid fieldId)
		{
			try
			{
				SPField spfield = sitePagesLibrary.Fields[fieldId];
				if (spfield == null)
				{
					ULS.SendTraceTag(36812882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteField : ListID - {0}, Unable to find field ID : {1}", new object[] { sitePagesLibrary.ID, fieldId });
				}
				else
				{
					spfield.AllowDeletion = new bool?(true);
					spfield.Update();
					ULS.SendTraceTag(36812883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FieldDelete : Field AllowDeletion enabled : ListID - {0}, field ID : {1}", new object[] { sitePagesLibrary.ID, fieldId });
					spfield.Delete();
					ULS.SendTraceTag(36812884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FieldDelete : Field deleted : ListID - {0}, field ID : {1}", new object[] { sitePagesLibrary.ID, fieldId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36812885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while deleting field id {0}. Exception: {1}.", new object[]
				{
					fieldId,
					ex.ToString()
				});
			}
		}

		// Token: 0x06013A3E RID: 80446 RVA: 0x0079E94C File Offset: 0x0079CB4C
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			base.FeatureDeactivating(properties);
			ULS.SendTraceTag(18441122U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Deactivating Site Pages Feature.");
			SPUserEngagement.WriteLog("SitePagesFeatureDeactivated", null);
			try
			{
				SPWeb spweb = (SPWeb)properties.Feature.Parent;
				spweb.AddProperty(SitePagesFeatureReceiver.SitePagesOptOutKey, true);
				spweb.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19981443U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages marking opt-out failed: {0}", new object[] { ex });
			}
		}

		// Token: 0x06013A3F RID: 80447 RVA: 0x0079E9E0 File Offset: 0x0079CBE0
		private static void DisposeOfSiteAndWebIfLocallyConstructed(SPSite site, SPWeb web, bool locallyConstructed)
		{
			if (locallyConstructed)
			{
				if (site != null)
				{
					site.Dispose();
				}
				if (web != null)
				{
					web.Dispose();
				}
			}
		}

		// Token: 0x06013A40 RID: 80448 RVA: 0x0079E9F7 File Offset: 0x0079CBF7
		private static bool IsGroupSite(SPWeb web)
		{
			return web.WebTemplateId == 64;
		}

		// Token: 0x0400CCB9 RID: 52409
		internal static readonly SPContentTypeId SitePageContentTypeId = new SPContentTypeId("0x0101009D1CB255DA76424F860D91F20E6C4118");

		// Token: 0x0400CCBA RID: 52410
		private static readonly string SitePagesPropertyName = "SitePages_A493D1E7-2CE7-4A9A-9B0A-E23EBCCBD477";

		// Token: 0x0400CCBB RID: 52411
		internal static readonly string SitePagesOptOutKey = "vti_sitepagesfeatureoptout";

		// Token: 0x0400CCBC RID: 52412
		private static readonly List<Guid> SitePageOOBFieldIds = new List<Guid>
		{
			new Guid("4966388E-6E12-4BC6-8990-5B5B66153EAE"),
			new Guid("DAEF58D7-CCFD-43FC-B776-2E292CC66BBA"),
			new Guid("7EFC33C1-B56B-490E-9C9B-1097E971BA96"),
			new Guid("5BAF6DB5-9D25-4738-B15E-DB5789298E82"),
			new Guid("FB3259AC-BD07-4397-B7AA-03E885B0838E"),
			new Guid("F5AD16A2-85BE-46B2-B5F0-2BB8B4A5074A"),
			new Guid("C84F8697-331E-457D-884A-C4FB8F30EA74"),
			new Guid("261075DB-0525-4FB8-A6EA-772014186599")
		};

		// Token: 0x0400CCBD RID: 52413
		private static readonly List<Guid> DeleteObsoleteSitePageFieldIds = new List<Guid>
		{
			new Guid("746BB255-B0F7-47D5-9A3E-1C8E52468420"),
			new Guid("8A8804D8-AD51-48EF-9ACF-0DF7B3CC7EF6")
		};
	}
}
