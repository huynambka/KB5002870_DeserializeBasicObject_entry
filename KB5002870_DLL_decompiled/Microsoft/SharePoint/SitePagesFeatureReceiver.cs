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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SitePagesFeatureReceiver : SPFeatureReceiver
{
	internal static readonly SPContentTypeId SitePageContentTypeId = new SPContentTypeId("0x0101009D1CB255DA76424F860D91F20E6C4118");

	private static readonly string SitePagesPropertyName = "SitePages_A493D1E7-2CE7-4A9A-9B0A-E23EBCCBD477";

	internal static readonly string SitePagesOptOutKey = "vti_sitepagesfeatureoptout";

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

	private static readonly List<Guid> DeleteObsoleteSitePageFieldIds = new List<Guid>
	{
		new Guid("746BB255-B0F7-47D5-9A3E-1C8E52468420"),
		new Guid("8A8804D8-AD51-48EF-9ACF-0DF7B3CC7EF6")
	};

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePagesFeatureActivation", TaggingUtilities.ReserveTag(18490659u), TaggingUtilities.ReserveTag(18490688u), TaggingUtilities.ReserveTag(18490689u), SPLogType.Diagnostic);
		SPUtility.CheckForNull(receiverProperties, "receiverProperties");
		SPUtility.CheckForNull(receiverProperties.Feature, "receiverProperties.Feature");
		SPUtility.CheckForNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(18441119u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site Pages Feature activation event handled.");
		bool locallyConstructed = false;
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		try
		{
			sPWeb = (SPWeb)receiverProperties.Feature.Parent;
			if (!string.IsNullOrEmpty(sPWeb.GetProperty(SitePagesOptOutKey) as string))
			{
				ULS.SendTraceTag(19981442u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver: removing opt-out flag since user is opting back in");
				sPWeb.DeleteProperty(SitePagesOptOutKey);
				sPWeb.Update();
			}
			SPSecurity.RunWithElevatedSiteAndWeb(sPWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPWeb rootWeb = elevatedSite.RootWeb;
				if (rootWeb.Site.Features[FeatureIds.SitePagesResources] == null)
				{
					rootWeb.Site.Features.Add(FeatureIds.SitePagesResources, force: true);
				}
			});
			if (sPWeb.AvailableContentTypes[SitePageContentTypeId] == null)
			{
				sPSite = new SPSite(sPWeb.Site.ID, sPWeb.Site.Zone);
				sPWeb = sPSite.OpenWeb(sPWeb.ID);
				locallyConstructed = true;
			}
			EnsurePagesLibraryAndContentType(sPWeb, out var sitePagesLibrary);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexEnableMinorVersionForSitePages) && (IsGroupSite(sPWeb) || sPWeb.WebTemplateConfiguration == "STS#3"))
			{
				EnableMinorVersioningOnSitePagesLibrary(sitePagesLibrary);
			}
			if (!SPKillSwitch.IsActivated(new Guid("c6dd3566-bf7e-41a5-8606-861082712159"), "6/30/2017", "SitePagesAddLocalizedNodeFeatureActivation"))
			{
				EnsureLocalizedPagesLinkInQuickLaunch(sPWeb, sitePagesLibrary);
			}
			else
			{
				EnsurePagesLinkInQuickLaunch(sPWeb, sitePagesLibrary);
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18490690u), ex);
			ULS.SendTraceTag(18441120u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
		finally
		{
			DisposeOfSiteAndWebIfLocallyConstructed(sPSite, sPWeb, locallyConstructed);
		}
	}

	private static void EnableMinorVersioningOnSitePagesLibrary(SPList sitePagesLibrary)
	{
		if (sitePagesLibrary != null && !sitePagesLibrary.EnableMinorVersions)
		{
			sitePagesLibrary.EnableMinorVersions = true;
			sitePagesLibrary.DraftVersionVisibility = DraftVisibilityType.Author;
			sitePagesLibrary.Update();
			ULS.SendTraceTag(20505291u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver: Enabled minor versioning on the Site Pages library");
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties receiverProperties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePagesFeatureUpgrade", TaggingUtilities.ReserveTag(21348435u), TaggingUtilities.ReserveTag(21348436u), TaggingUtilities.ReserveTag(21348437u), SPLogType.Diagnostic);
		try
		{
			SPWeb sPWeb = (SPWeb)receiverProperties.Feature.Parent;
			SPList sitePagesLibrary;
			if (!SPKillSwitch.IsActivated(new Guid("ba4373ae-9290-46ab-917d-cab8bc9ff244"), "6/28/2017", "SitePagesAddLocalizedNodeFeatureUpgrade"))
			{
				sitePagesLibrary = sPWeb.Lists.EnsureClientRenderedSitePagesLibrary();
			}
			else
			{
				EnsurePagesLibraryAndContentType(sPWeb, out sitePagesLibrary);
			}
			if (upgradeActionName.Equals("AddPagesNode"))
			{
				AddPagesNodeInFeatureUpgrade(sPWeb, sitePagesLibrary);
			}
			else if (!SPKillSwitch.IsActivated(new Guid("ba4373ae-9290-46ab-917d-cab8bc9ff244"), "6/28/2017", "SitePagesAddLocalizedNodeFeatureUpgrade") && upgradeActionName.Equals("LocalizePagesNode"))
			{
				AddLocalizedPagesNodeInFeatureUpgrade(sPWeb, sitePagesLibrary);
			}
			if (!SPKillSwitch.IsActivated(new Guid("19b78bbd-4139-4133-bf1e-edca2e736576"), "4/16/2017", "UpdateSitePagesForMetadata"))
			{
				ULS.SendTraceTag(36233410u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver.FeatureUpgrading ActionName : {0}", upgradeActionName);
				if (upgradeActionName.Equals("UpdateSitePagesForMetadata"))
				{
					UpdateSitePagesForMetadata(sitePagesLibrary);
				}
			}
			if (!SPKillSwitch.IsActivated(new Guid("2b80dbbb-c03b-4499-9271-908536cc385c"), "4/13/2018", "WexSitePagesUpgradeRemoveObsoleteFields"))
			{
				ULS.SendTraceTag(36812879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver.FeatureUpgrading ActionName : {0}", upgradeActionName);
				if (upgradeActionName.Equals("RemoveObsoleteSitePageFields"))
				{
					DeleteObsoleteSitePageFields(sitePagesLibrary);
				}
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21348438u), ex);
			throw;
		}
	}

	private static void AddPagesNodeInFeatureUpgrade(SPWeb contextWeb, SPList sitePagesLibrary)
	{
		try
		{
			if (contextWeb.Features[FeatureIds.Publishing] == null)
			{
				EnsurePagesLinkInQuickLaunch(contextWeb, sitePagesLibrary);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21348439u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while adding the Pages Node during Feature upgrade. Exception: {0}.", ex.ToString());
		}
	}

	private static void AddLocalizedPagesNodeInFeatureUpgrade(SPWeb contextWeb, SPList sitePagesLibrary)
	{
		try
		{
			if (contextWeb.Features[FeatureIds.Publishing] == null)
			{
				EnsureLocalizedPagesLinkInQuickLaunch(contextWeb, sitePagesLibrary);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23647440u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while adding the Pages Node during Feature upgrade. Exception: {0}.", ex.ToString());
		}
	}

	private static void EnsurePagesLibraryAndContentType(SPWeb currentWeb, out SPList sitePagesLibrary)
	{
		sitePagesLibrary = null;
		using (new ThreadCultureScope(currentWeb))
		{
			bool locallyConstructed = false;
			SPSite sPSite = null;
			try
			{
				for (int i = 0; i < 3; i++)
				{
					try
					{
						sitePagesLibrary = currentWeb.Lists.EnsureClientRenderedSitePagesLibrary();
					}
					catch (Exception ex)
					{
						if (ex is SPException || ex is COMException)
						{
							Guid iD = currentWeb.Site.ID;
							Guid iD2 = currentWeb.ID;
							SPUrlZone zone = currentWeb.Site.Zone;
							DisposeOfSiteAndWebIfLocallyConstructed(sPSite, currentWeb, locallyConstructed);
							sPSite = new SPSite(iD, zone);
							currentWeb = sPSite.OpenWeb(iD2);
							locallyConstructed = true;
							ULS.SendTraceTag(20256287u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SitePagesFeatureReceiver: SPException or COMException hit while attempting to create Site Pages library. Invalidating web and retrying");
							continue;
						}
						throw;
					}
					break;
				}
				if (sitePagesLibrary == null)
				{
					ULS.SendTraceTag(20256288u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages library unexpectedly unable to be created or retrieved, unable to activate the Site Pages Feature");
					throw new InvalidOperationException();
				}
				SPContentType sPContentType = currentWeb.AvailableContentTypes[SitePageContentTypeId];
				if (sPContentType == null)
				{
					ULS.SendTraceTag(18441121u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages content type is unexpectedly not found, unable to activate the Site Pages Feature");
					throw new InvalidOperationException();
				}
				if (!sitePagesLibrary.ContentTypes.BestMatch(sPContentType.Id).Parent.Equals(sPContentType.Id))
				{
					ULS.SendTraceTag(18490691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site Pages content type is not present in the library, adding it");
					try
					{
						sPContentType = sitePagesLibrary.ContentTypes.Add(sPContentType);
						return;
					}
					catch (Exception ex2)
					{
						SPContentTypeId id = sitePagesLibrary.ContentTypes.BestMatch(sPContentType.Id);
						if (id.Parent.Equals(sPContentType.Id))
						{
							sitePagesLibrary.ContentTypes.Delete(id);
							ULS.SendExceptionTag(20256289u, ULSCat.msoulscat_WSS_General, ex2, "SitePagesFeatureReceiver: exception while attempting to add Site Page content type. It has been removed.");
						}
						throw;
					}
				}
				ULS.SendTraceTag(18490692u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site Pages content type is already present in the library, not adding it");
			}
			finally
			{
				DisposeOfSiteAndWebIfLocallyConstructed(sPSite, currentWeb, locallyConstructed);
			}
		}
	}

	private static void EnsurePagesLinkInQuickLaunch(SPWeb web, SPList sitePagesLibrary)
	{
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		if (quickLaunch == null)
		{
			return;
		}
		bool flag = false;
		foreach (SPNavigationNode item in quickLaunch)
		{
			if (item.Properties.Contains(SitePagesPropertyName))
			{
				flag = true;
				ULS.SendTraceTag(18490693u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is already present in the web, not adding it");
				break;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(18490694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is not yet present in the web, adding it");
			SPNavigationNode sPNavigationNode2 = new SPNavigationNode(SPResource.GetString(web.LanguageCulture, "SitePagesLink"), "SitePagesLink", sitePagesLibrary.DefaultViewUrl);
			quickLaunch.AddAsLast(sPNavigationNode2);
			sPNavigationNode2.Properties.Add(SitePagesPropertyName, true);
			sPNavigationNode2.Update();
		}
	}

	private static void EnsureLocalizedPagesLinkInQuickLaunch(SPWeb web, SPList sitePagesLibrary)
	{
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		if (quickLaunch == null)
		{
			return;
		}
		bool flag = false;
		foreach (SPNavigationNode item in quickLaunch)
		{
			if (item.Properties.Contains(SitePagesPropertyName))
			{
				flag = true;
				ULS.SendTraceTag(23647441u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is already present in the web, not adding it");
				quickLaunch.Delete(item);
				AddPagesNode(quickLaunch, web, sitePagesLibrary);
			}
		}
		if (!flag)
		{
			AddPagesNode(quickLaunch, web, sitePagesLibrary);
		}
	}

	private static void AddPagesNode(SPNavigationNodeCollection nodes, SPWeb web, SPList sitePagesLibrary)
	{
		ULS.SendTraceTag(23647442u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pages nav node is not yet present, or not yet localized in the web, adding it");
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,SitePagesLink", null, (uint)web.UICulture.LCID);
		SPNavigationNode sPNavigationNode = new SPNavigationNode(localizedString, "$Resources:core,SitePagesLink", sitePagesLibrary.DefaultViewUrl);
		nodes.AddAsLast(sPNavigationNode);
		sPNavigationNode.Properties.Add(SitePagesPropertyName, true);
		sPNavigationNode.Update();
	}

	private static void UpdateSitePagesForMetadata(SPList sitePagesLibrary)
	{
		UnsealSitePageContentTypeOnList(sitePagesLibrary);
		BlockDeleteOutofBoxColumns(sitePagesLibrary);
	}

	private static void UnsealSitePageContentTypeOnList(SPList sitePagesLibrary)
	{
		try
		{
			ULS.SendTraceTag(36233411u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type for list : ID - {0}", sitePagesLibrary.ID);
			SPContentTypeId sPContentTypeId = sitePagesLibrary.ContentTypes.BestMatch(SitePageContentTypeId);
			if (sPContentTypeId.IsChildOf(SitePageContentTypeId) || sPContentTypeId == SitePageContentTypeId)
			{
				ULS.SendTraceTag(36233412u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type for list : ID - {0}, content type id : {1}", sitePagesLibrary.ID, sPContentTypeId);
				SPContentType sPContentType = sitePagesLibrary.ContentTypes[sPContentTypeId];
				ULS.SendTraceTag(36233413u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type. Contentype ID - {0}", sPContentType.Id);
				if (sPContentType.Sealed)
				{
					sPContentType.Sealed = false;
					sPContentType.Update();
					ULS.SendTraceTag(36233414u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unseal site pages content type done!");
				}
				else
				{
					ULS.SendTraceTag(36233415u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site Page content type was not sealed for list.");
				}
			}
			else
			{
				ULS.SendTraceTag(36233416u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Page content type not found on site pages library.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36233417u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while unsealing SitePage ContentType On Pages list during Feature upgrade. Exception: {0}.", ex.ToString());
		}
	}

	private static void BlockDeleteOutofBoxColumns(SPList sitePagesLibrary)
	{
		ULS.SendTraceTag(36233418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockDeleteOutofBoxColumns: Start. List ID {0}", sitePagesLibrary.ID);
		foreach (Guid sitePageOOBFieldId in SitePageOOBFieldIds)
		{
			BlockDeleteColumn(sitePagesLibrary, sitePageOOBFieldId);
		}
		ULS.SendTraceTag(36233419u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockDeleteOutofBoxColumns: Success. List ID {0}", sitePagesLibrary.ID);
	}

	private static void BlockDeleteColumn(SPList sitePagesLibrary, Guid fieldId)
	{
		try
		{
			SPField sPField = sitePagesLibrary.Fields[fieldId];
			if (sPField == null)
			{
				ULS.SendTraceTag(36233420u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BlockColumnDelete : ListID - {0}, Unable to find field ID : {1}", sitePagesLibrary.ID, fieldId);
			}
			else if (!sPField.AllowDeletion.HasValue || sPField.AllowDeletion.Value)
			{
				sPField.AllowDeletion = false;
				sPField.Update();
				ULS.SendTraceTag(36233421u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockColumnDelete : Field value updated : ListID - {0}, field ID : {1}", sitePagesLibrary.ID, fieldId);
			}
			else
			{
				ULS.SendTraceTag(36233422u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BlockColumnDelete : Field does not need to be updated ListID - {0}, field ID : {1}", sitePagesLibrary.ID, fieldId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36233423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while blocking delete for field id {0}. Exception: {1}.", fieldId, ex.ToString());
		}
	}

	private static void DeleteObsoleteSitePageFields(SPList sitePagesLibrary)
	{
		ULS.SendTraceTag(36812880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteObsoleteSitePageFields: Start. List ID {0}", sitePagesLibrary.ID);
		foreach (Guid deleteObsoleteSitePageFieldId in DeleteObsoleteSitePageFieldIds)
		{
			DeleteField(sitePagesLibrary, deleteObsoleteSitePageFieldId);
		}
		ULS.SendTraceTag(36812881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteObsoleteSitePageFields: Success. List ID {0}", sitePagesLibrary.ID);
	}

	private static void DeleteField(SPList sitePagesLibrary, Guid fieldId)
	{
		try
		{
			SPField sPField = sitePagesLibrary.Fields[fieldId];
			if (sPField == null)
			{
				ULS.SendTraceTag(36812882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeleteField : ListID - {0}, Unable to find field ID : {1}", sitePagesLibrary.ID, fieldId);
				return;
			}
			sPField.AllowDeletion = true;
			sPField.Update();
			ULS.SendTraceTag(36812883u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FieldDelete : Field AllowDeletion enabled : ListID - {0}, field ID : {1}", sitePagesLibrary.ID, fieldId);
			sPField.Delete();
			ULS.SendTraceTag(36812884u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FieldDelete : Field deleted : ListID - {0}, field ID : {1}", sitePagesLibrary.ID, fieldId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36812885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure while deleting field id {0}. Exception: {1}.", fieldId, ex.ToString());
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		base.FeatureDeactivating(properties);
		ULS.SendTraceTag(18441122u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Deactivating Site Pages Feature.");
		SPUserEngagement.WriteLog("SitePagesFeatureDeactivated");
		try
		{
			SPWeb sPWeb = (SPWeb)properties.Feature.Parent;
			sPWeb.AddProperty(SitePagesOptOutKey, true);
			sPWeb.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19981443u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Site Pages marking opt-out failed: {0}", ex);
		}
	}

	private static void DisposeOfSiteAndWebIfLocallyConstructed(SPSite site, SPWeb web, bool locallyConstructed)
	{
		if (locallyConstructed)
		{
			site?.Dispose();
			web?.Dispose();
		}
	}

	private static bool IsGroupSite(SPWeb web)
	{
		return web.WebTemplateId == 64;
	}
}
