using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class GroupFeatureReceiver : SPFeatureReceiver
{
	private const string groupsMasterPageName = "boston";

	private const string groupsMasterPageFullName = "boston.master";

	private const string groupsMasterPagePreviewName = "boston.preview";

	private const string teamsiteMasterPageName = "seattle";

	private const string teamsiteMasterPageFullName = "seattle.master";

	private const string teamsiteMasterPagePreviewName = "seattle.preview";

	private static readonly Guid visioFeatureId = Guid.Parse("9FEC40EA-A949-407d-BE09-6CBA26470A0C");

	private static readonly Guid mdsFeatureId = new Guid("87294c72-f260-42f3-a41b-981a2ffce37a");

	private static readonly Guid sitePagesFeatureId = new Guid("B6917CB1-93A0-4B97-A84D-7CF49975D4EC");

	private static readonly Guid newsPagesFeatureId = new Guid("B0D5AD7E-23BC-4545-98C6-DE91686BA8BC");

	private static readonly Guid groupHomepageFeatureId = new Guid("E3DC7334-CEC0-4D2C-8B90-E4857698FC4E");

	private static readonly Guid groupAsyncFeatureId = new Guid("48A9B9AB-A7E2-4F41-869C-353A45C52CFC");

	private static readonly Guid KillSwitchAddConversationsLink = new Guid("D85914F8-B487-4077-B129-317A2E5DB724");

	private static readonly Guid KillSwitchRevertConversationsLink = new Guid("E07B1C9D-1C1F-46E4-B42E-B2E2945F2493");

	private static readonly Guid SiteNotebookFeature = new Guid("F151BB39-7C3B-414F-BB36-6BF18872052F");

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(3953667u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupFeatureReceiver.FeatureActivated: begin.");
		try
		{
			object parent = properties.Feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)8099));
			}
			AddConversationsLink(val);
			SPList val2 = TryGetDocumentLibrary(val);
			if (val2 != null)
			{
				val2.AllowDeletion = false;
				val2.OnQuickLaunch = true;
				val2.ListExperienceOptions = (SPListExperience)1;
				val2.Update();
				val.AllProperties["GroupDocumentsUrl"] = val2.RootFolder.Url;
			}
			AddFeature(val, val.Features, MySiteConstants.MUIWebFeatureId);
			AddFeature(val, val.Site.Features, visioFeatureId);
			UpdateGroupSiteSettings(val);
			AddNotebookLink(val);
			RemoveRecentNavigationNode(val);
			AddNewsFeature(val);
			CreateDefaultAssociatedSPGroups(val);
			EnsureSitePagesLibrary(val);
			val.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3953668u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupFeatureReceier.FeatureActivated: failed with exception: {0}.", ex);
			throw;
		}
		ULS.SendTraceTag(3953669u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupFeatureReceiver.FeatureActivated: end.");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (string.IsNullOrEmpty(upgradeActionName))
			{
				throw new ArgumentException("upgradeActionName");
			}
			SPFeature feature = properties.Feature;
			object parent = feature.Parent;
			SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
			if (val == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
			}
			switch (upgradeActionName)
			{
			case "16.0.1.0":
				ResetDefaultSiteLogoUrlIfNeeded(val);
				SwitchMasterPage(val, "boston", "boston.master", "boston.preview");
				val.Update();
				break;
			case "SwitchFromWikiPageHomePage":
				SwitchFromWikiPageHomePage(val);
				break;
			case "TurnNoScriptOn":
				TurnNoScriptOn(val);
				break;
			case "RemoveMDSFeature":
				RemoveFeature(val, val.Features, mdsFeatureId);
				break;
			case "AddMUIFeature":
				AddFeature(val, val.Features, MySiteConstants.MUIWebFeatureId);
				break;
			case "AddVisioFeature":
				AddFeature(val, val.Site.Features, visioFeatureId);
				break;
			case "EnsureTitleResource":
				EnsureTitleResource(val);
				break;
			case "SetAllowGuestUserSignIn":
				SetAllowGuestUserSignIn(val);
				break;
			case "RemoveOldLibraryViews":
				RemoveOldLibraryViews(val);
				break;
			case "ProvisionGroupHomepage":
				ProvisionGroupHomepage(val);
				break;
			case "AddDoclibToQuickLaunch":
				AddDoclibToQuickLaunch(val);
				break;
			case "ActivateTeamSiteFeatures":
				ActivateTeamSiteFeatures(val);
				break;
			case "SwitchMasterPage":
				if (SwitchMasterPage(val, "seattle", "seattle.master", "seattle.preview"))
				{
					val.Update();
				}
				break;
			case "UpdateGroupSiteSettings":
				UpdateGroupSiteSettings(val);
				val.Update();
				break;
			case "AddNotebookLink":
				AddNotebookLink(val);
				break;
			case "AddConversationsLink":
				AddConversationsLink(val);
				break;
			case "AddSiteContentsLink":
				AddSiteContentsLink(val);
				break;
			case "SetSiteGroupId":
				SetSiteGroupId(val);
				break;
			case "RemoveRecentNavigationNode":
				RemoveRecentNavigationNode(val);
				break;
			case "SetSiteGroupType":
				SetSiteGroupType(val);
				break;
			case "AddNewsFeature":
				AddNewsFeature(val);
				break;
			case "AddGroupAsyncFeature":
				AddFeature(val, val.Features, groupAsyncFeatureId);
				break;
			case "SetDoclibNewExperience":
				SetDoclibNewExperience(val);
				break;
			case "RemoveLeftNavDuplicates":
				RemoveLeftNavNotebookDuplicates(val);
				break;
			case "RemoveEveryonePermissions":
				RemoveEveryonePermissions(val);
				break;
			case "EnsureSitePagesLibrary":
				EnsureSitePagesLibrary(val);
				break;
			case "RevertConversationsLink":
				RevertConversationsLink(val);
				break;
			case "AddSitePage":
				break;
			}
		}
		catch (Exception ex)
		{
			Log.ErrorTag(5584129u, "GroupFeatureReceiver.FeatureUpgrading: failed.", ex);
			throw;
		}
	}

	private SPList TryGetDocumentLibrary(SPWeb web)
	{
		string url = SPUrlUtility.CombineUrl(web.Url, SPUtility.GetLocalizedString("$Resources:core,shareddocuments_Folder", (string)null, web.Language));
		return FunctionalityEnablers.TryGetList(web, url);
	}

	private static void AddNewsFeature(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddNewsFeature", TaggingUtilities.ReserveTag(20260369u), TaggingUtilities.ReserveTag(20260370u), TaggingUtilities.ReserveTag(20260371u), (SPLogType)0);
		try
		{
			if (web.Features[newsPagesFeatureId] != null)
			{
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(20260372u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "AddNewsFeature: News Pages feature already activated");
			}
			else if (web.Features[sitePagesFeatureId] == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20260373u), "AddNewsFeature: skipped as SitePages feature isn't activated");
				ULS.SendTraceTag(20260374u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "AddNewsFeature: skipped as SitePages feature isn't activated");
			}
			else
			{
				web.Features.Add(newsPagesFeatureId);
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(20260375u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "AddNewsFeature: NewsPages feature activation complete");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20242576u), ex);
			ULS.SendExceptionTag(20260376u, ULSCat.msoulscat_SPS_Group, ex, "AddNewsFeature: Unexpected failure occurred");
			throw;
		}
	}

	private static void ResetDefaultSiteLogoUrlIfNeeded(SPWeb web)
	{
		if (!string.IsNullOrEmpty(web.SiteLogoUrl) && -1 != web.SiteLogoUrl.IndexOf("GroupDefaultLogo.200x200x24.png", StringComparison.OrdinalIgnoreCase))
		{
			web.SiteLogoUrl = null;
		}
	}

	private static bool SwitchMasterPage(SPWeb web, string masterPageName, string masterPageFullName, string masterPagePreviewName)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		bool result = false;
		SPFile val = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SwitchMasterPage", TaggingUtilities.ReserveTag(18956830u), TaggingUtilities.ReserveTag(18956831u), TaggingUtilities.ReserveTag(18956832u), (SPLogType)0))
		{
			if (string.IsNullOrEmpty(web.MasterUrl) || (-1 == web.MasterUrl.IndexOf(masterPageName) && -1 != web.MasterUrl.IndexOf("boston")))
			{
				try
				{
					SPDocumentLibrary masterPageGallery = (SPDocumentLibrary)web.GetCatalog((SPListTemplateType)116);
					val = AddMasterPageToGallery(web, masterPageGallery, masterPageFullName, masterPageName, "$Resources:core,MasterPage;");
					AddMasterPageToGallery(web, masterPageGallery, masterPagePreviewName, masterPagePreviewName, "$Resources:core,MasterPagePreview;");
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(5584130u, ULSCat.msoulscat_SPS_Group, ex, "GroupFeatureReceiver.FeatureActivated: Failed to provision masterpage: {0}", masterPageFullName);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18956833u), ex);
					return false;
				}
				if (val != null)
				{
					string masterUrl = (web.CustomMasterUrl = val.ServerRelativeUrl);
					web.MasterUrl = masterUrl;
					result = true;
					ULS.SendTraceTag(5584131u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "GroupFeatureReceiver.FeatureActivated: Successfuly reset the master url to {0}.", masterPageFullName);
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18956834u), (Exception)null, (Dictionary<string, object>)null);
					ULS.SendTraceTag(5584132u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupFeatureReceiver.FeatureActivated: Failed to reset the master url to {0}.", masterPageFullName);
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19178065u), "Master page already in use:" + web.MasterUrl);
			}
		}
		return result;
	}

	internal static bool SwitchMasterPageToTeamsite(SPWeb web)
	{
		return SwitchMasterPage(web, "seattle", "seattle.master", "seattle.preview");
	}

	private static SPFile AddMasterPageToGallery(SPWeb web, SPDocumentLibrary masterPageGallery, string fullName, string name, string contentTypeResourceName)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Type type = Type.GetType(typeof(SPList).AssemblyQualifiedName.Replace(typeof(SPList).FullName, "Microsoft.SharePoint.Upgrade.SPUtility"));
		SPFile val = (SPFile)type.InvokeMember("ProvisionMasterPage", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, null, new object[5] { web, fullName, null, null, name }, CultureInfo.InvariantCulture);
		if (val != null)
		{
			SPListItem listItem = val.GetListItem(new string[0]);
			if (listItem != null)
			{
				SPContentType val2 = ((SPList)masterPageGallery).ContentTypes[SPUtility.GetLocalizedString(contentTypeResourceName, (string)null, web.Language)];
				if (val2 != null)
				{
					listItem[SPBuiltInFieldId.ContentType] = val2.Name;
					listItem[SPBuiltInFieldId.ContentTypeId] = val2.Id;
					listItem[SPBuiltInFieldId.UIVersion] = "16";
					listItem.SystemUpdate(false);
				}
			}
		}
		return val;
	}

	private void SwitchFromWikiPageHomePage(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPList val = TryGetDocumentLibrary(web);
		if (val == null)
		{
			ULS.SendTraceTag(6137686u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Unexpected, "GroupFeatureReceiver.SwitchFromWikiPageHomePage: No document library for Group {0}.", web.Url);
		}
		else
		{
			SetHomePage(web, val.DefaultView.Url);
			RemoveWikiPageHomePage(web);
		}
	}

	private void SetHomePage(SPWeb web, string url)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPFolder rootFolder = web.RootFolder;
		rootFolder.WelcomePage = url;
		rootFolder.Update();
	}

	private void RemoveWikiPageHomePage(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName", (string)null, web.Language) + ".aspx";
		string text2 = SPUrlUtility.CombineUrl("SitePages", text);
		SPFile file = web.GetFile(text2);
		if (file.Exists)
		{
			file.Delete();
		}
	}

	private void TurnNoScriptOn(SPWeb web)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			ULS.SendTraceTag(7177859u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupFeatureReceiver.TurnNoScriptOn: SPWeb is null");
			throw new ArgumentNullException("web");
		}
		if (web.Site == null)
		{
			ULS.SendTraceTag(7177860u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupFeatureReceiver.TurnNoScriptOn: SPSite is null");
			return;
		}
		SPSite site = web.Site;
		try
		{
			ULS.SendTraceTag(7177861u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.TurnNoScriptOn: Updating Site to have NoACP:" + site.Url);
			site.DenyPermissionsMask = (SPBasePermissions)(0x40000 | site.DenyPermissionsMask);
			ULS.SendTraceTag(7177862u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.TurnNoScriptOn: Updated Site to have NoACP:" + site.Url);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7177863u, ULSCat.msoulscat_SPS_Group, ex, "GroupFeatureReceiver.TurnNoScriptOn: upgrade failed for " + site.Url);
			Log.ErrorTag(7177864u, "Upgrade action failed to turn NoScript on", ex);
		}
	}

	private void RemoveFeature(SPWeb web, SPFeatureCollection features, Guid featureId)
	{
		try
		{
			ULS.SendTraceTag(7182554u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.RemoveFeature: Removing feature " + featureId.ToString() + " from the Group Site:" + web.Url);
			if (features[featureId] != null)
			{
				features.Remove(featureId, true);
				ULS.SendTraceTag(7182555u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.RemoveFeature: Successfully removed feature " + featureId.ToString() + "from the group site: " + web.Url);
			}
			else
			{
				ULS.SendTraceTag(7182556u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.RemoveFeature: No need to remove feature " + featureId.ToString() + ", it does not exist: " + web.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7182557u, ULSCat.msoulscat_SPS_Group, ex, "GroupFeatureReceiver.RemoveFeature: upgrade failed for " + web.Url);
			Log.ErrorTag(7182558u, "Upgrade action failed to remove feature " + featureId.ToString(), ex);
		}
	}

	internal static void AddFeature(SPWeb web, SPFeatureCollection features, Guid featureId)
	{
		try
		{
			ULS.SendTraceTag(7640034u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.AddFeature: Adding feature " + featureId.ToString() + " to the group site:" + web.Url);
			if (features[featureId] == null)
			{
				features.Add(featureId, true);
				ULS.SendTraceTag(7640035u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.AddFeature: Successfully added feature " + featureId.ToString() + " to the group site: " + web.Url);
			}
			else
			{
				ULS.SendTraceTag(7640064u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.AddFeature: No need to add feature " + featureId.ToString() + ", it does exist: " + web.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7640065u, ULSCat.msoulscat_SPS_Group, ex, "GroupFeatureReceiver.AddFeature: failed to add feature " + featureId.ToString() + " to " + web.Url);
		}
	}

	private void EnsureTitleResource(SPWeb web)
	{
		if (string.IsNullOrEmpty(web.TitleResource.GetValueForUICulture(web.UICulture)))
		{
			string valueForUICulture = web.TitleResource.GetValueForUICulture(new CultureInfo(1033));
			if (string.IsNullOrEmpty(valueForUICulture))
			{
				valueForUICulture = web.TitleResource.GetValueForUICulture(CultureInfo.CurrentUICulture);
			}
			if (string.IsNullOrEmpty(valueForUICulture))
			{
				ULS.SendTraceTag(17126211u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Unexpected, "GroupsFeatureReceiver.EnsureTitleResource: Could not find a title for group web " + web.Url);
				return;
			}
			web.TitleResource.SetValueForUICulture(web.UICulture, valueForUICulture);
			web.TitleResource.Update();
		}
	}

	private void SetAllowGuestUserSignIn(SPWeb web)
	{
		if (web == null)
		{
			ULS.SendTraceTag(17609237u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupFeatureReceiver.SetAllowGuestUserSignIn: SPWeb is null");
			throw new ArgumentNullException("web");
		}
		if (web.Site == null)
		{
			ULS.SendTraceTag(17609238u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.High, "GroupFeatureReceiver.SetAllowGuestUserSignIn: SPSite is null");
			return;
		}
		SPSite site = web.Site;
		if (site.AllowGuestUserSignIn)
		{
			return;
		}
		try
		{
			ULS.SendTraceTag(17609239u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.SetAllowGuestUserSignIn: Updating Site with SetAllowGuestUserSignIn=true Site: " + site.Url);
			site.AllowGuestUserSignIn = true;
			ULS.SendTraceTag(17609240u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupFeatureReceiver.SetAllowGuestUserSignIn: Updated Site SetAllowGuestUserSignIn=true Site: " + site.Url);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(17609241u, ULSCat.msoulscat_SPS_Group, ex, "GroupFeatureReceiver.SetAllowGuestUserSignIn: upgrade failed for " + site.Url);
			if (Log != null)
			{
				Log.ErrorTag(17609242u, "Upgrade action failed to turn set SetAllowGuestUserSignIn on", ex);
			}
		}
	}

	private void RemoveOldLibraryViews(SPWeb web)
	{
		SPList val = TryGetDocumentLibrary(web);
		if (val == null)
		{
			return;
		}
		SPViewCollection views = val.Views;
		checked
		{
			for (int num = ((SPBaseCollection)views).Count - 1; num >= 0; num--)
			{
				SPView val2 = views[num];
				if (val2.BaseViewID == "54")
				{
					views.Delete(val2.ID);
				}
			}
		}
	}

	private void ProvisionGroupHomepage(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProvisionGroupHomepage-Upgrade", TaggingUtilities.ReserveTag(18940321u), TaggingUtilities.ReserveTag(18940322u), TaggingUtilities.ReserveTag(18940323u), (SPLogType)0);
		try
		{
			AddFeature(web, web.Features, sitePagesFeatureId);
			AddFeature(web, web.Features, groupHomepageFeatureId);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			string text = "Failed to provision group homepage for group " + web.Url;
			ULS.SendExceptionTag(18940352u, ULSCat.msoulscat_SPS_Group, ex, text);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18940353u), text);
			throw;
		}
	}

	private void AddDoclibToQuickLaunch(SPWeb web)
	{
		SPList val = TryGetDocumentLibrary(web);
		if (val != null && !val.OnQuickLaunch)
		{
			val.OnQuickLaunch = true;
			val.Update();
		}
	}

	private void SetDoclibNewExperience(SPWeb web)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		SPList val = TryGetDocumentLibrary(web);
		if (val != null && (int)val.ListExperienceOptions != 1)
		{
			val.ListExperienceOptions = (SPListExperience)1;
			val.Update();
		}
	}

	private void ActivateTeamSiteFeatures(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ActivateTeamSiteFeatures", TaggingUtilities.ReserveTag(18940354u), TaggingUtilities.ReserveTag(18940355u), TaggingUtilities.ReserveTag(18940356u), (SPLogType)0);
		AddFeature(web, web.Features, new Guid("00BFEA71-4EA5-48D4-A4AD-7EA5C011ABE5"));
		AddFeature(web, web.Site.Features, new Guid("00BFEA71-1C5E-4A24-B310-BA51C3EB7A57"));
		AddFeature(web, web.Site.Features, new Guid("FDE5D850-671E-4143-950A-87B473922DC7"));
		sPReliabilityMonitor.Success();
	}

	private void UpdateGroupSiteSettings(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateGroupSiteSettings", TaggingUtilities.ReserveTag(18940360u), TaggingUtilities.ReserveTag(18940361u), TaggingUtilities.ReserveTag(18940362u), (SPLogType)0);
		TurnNoScriptOn(web);
		web.MembersCanShare = true;
		if (web.AssociatedMemberGroup != null)
		{
			web.AssociatedMemberGroup.AllowMembersEditMembership = true;
		}
		web.Site.AllowGuestUserSignIn = true;
		web.IndexedPropertyKeys.Add("GroupId");
		sPReliabilityMonitor.Success();
	}

	private static void AddNotebookLink(SPWeb web)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddNotebookLink", TaggingUtilities.ReserveTag(18974494u), TaggingUtilities.ReserveTag(18974495u), TaggingUtilities.ReserveTag(18974496u), (SPLogType)0);
		if (web.Features[SiteNotebookFeature] == null)
		{
			SPNavigation navigation = web.Navigation;
			if (navigation != null && navigation.QuickLaunch != null)
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:core,SiteNotebookLink", (string)null, checked((uint)web.UICulture.LCID));
				SPNavigationNode val = GroupsUtility.FindNavNodeByTitle(web, localizedString);
				if (val == null)
				{
					string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.RELATIVE_LAYOUTS_LATESTVERSION);
					text = SPUrlUtility.CombineUrl(text, "groupstatus.aspx?Target=NOTEBOOK");
					val = new SPNavigationNode(localizedString, "$Resources:core,SiteNotebookLink", text);
					navigation.QuickLaunch.AddAsLast(val);
					ULS.SendTraceTag(18974497u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "Provisioned Notebook node in the leftnav.");
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20289233u), "Notebook link already exists.");
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18974498u), "Missing quick launch.");
			}
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18974499u), "SiteNotebook feature already activated.");
		}
	}

	private void AddSiteContentsLink(SPWeb web)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddSiteContentsLink", TaggingUtilities.ReserveTag(18974528u), TaggingUtilities.ReserveTag(18974529u), TaggingUtilities.ReserveTag(18974530u), (SPLogType)0);
		SPNavigation navigation = web.Navigation;
		if (navigation != null && navigation.QuickLaunch != null)
		{
			string text = null;
			SPNavigationNode nodeById = navigation.GetNodeById(1034);
			if (nodeById == null)
			{
				string text2 = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.RELATIVE_LAYOUTS_LATESTVERSION);
				text2 = SPUrlUtility.CombineUrl(text2, "viewlsts.aspx");
				nodeById = new SPNavigationNode(text, "$Resources:core,category_SiteContents", text2);
				navigation.QuickLaunch.AddAsLast(nodeById);
				ULS.SendTraceTag(18974531u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "Provisioned SiteContents node in the leftnav.");
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18974532u), "SiteContents node already exists.");
			}
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18974533u), "Missing quick launch.");
		}
	}

	private void SetSiteGroupId(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SetSiteGroupId", TaggingUtilities.ReserveTag(19441795u), TaggingUtilities.ReserveTag(19441796u), TaggingUtilities.ReserveTag(19441797u), (SPLogType)0);
		if (Guid.TryParse(web.AllProperties["GroupId"] as string, out var result))
		{
			web.Site.GroupId = result;
			sPReliabilityMonitor.Success();
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19441798u), "Invalid group id");
		}
	}

	private void RemoveRecentNavigationNode(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveRecentNavigationNode", TaggingUtilities.ReserveTag(19734549u), TaggingUtilities.ReserveTag(19734550u), TaggingUtilities.ReserveTag(19734551u), (SPLogType)0);
		SPNavigation navigation = web.Navigation;
		if (navigation != null && navigation.QuickLaunch != null)
		{
			SPNavigationNode nodeById = web.Navigation.GetNodeById(1033);
			if (nodeById != null)
			{
				web.Navigation.QuickLaunch.Delete(nodeById);
			}
			sPReliabilityMonitor.Success();
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19734552u), "Missing quick launch.");
		}
	}

	private void SetSiteGroupType(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SetSiteGroupType", TaggingUtilities.ReserveTag(19734553u), TaggingUtilities.ReserveTag(19734554u), TaggingUtilities.ReserveTag(19734555u), (SPLogType)0);
		string text = web.AllProperties["GroupType"] as string;
		bool? flag = null;
		if (text == "Private")
		{
			flag = true;
		}
		else if (text == "Public")
		{
			flag = false;
		}
		if (flag.HasValue)
		{
			System.Reflection.PropertyInfo property = ((object)web.Site).GetType().GetProperty("IsPrivateGroup", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty);
			if (null != property)
			{
				property.SetValue(web.Site, flag);
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19734556u), "Missing IsPrivateGroup property.");
			}
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19734557u), "Missing GroupType web property.");
		}
	}

	private void RemoveLeftNavNotebookDuplicates(SPWeb web)
	{
		SPNavigation navigation = web.Navigation;
		if (navigation != null && navigation.QuickLaunch != null)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,SiteNotebookLink", (string)null, checked((uint)web.UICulture.LCID));
			RemoveLeftNavDuplicates(web, localizedString);
		}
	}

	private static void RemoveLeftNavDuplicates(SPWeb web, string nodeTitle)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		SPNavigation navigation = web.Navigation;
		SPNavigationNode val = null;
		List<SPNavigationNode> list = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveLeftNavDuplicates", TaggingUtilities.ReserveTag(20992587u), TaggingUtilities.ReserveTag(20992588u), TaggingUtilities.ReserveTag(20992589u), (SPLogType)0);
		foreach (SPNavigationNode item in (SPBaseCollection)navigation.QuickLaunch)
		{
			SPNavigationNode val2 = item;
			if (val2 == null || !(val2.Title == nodeTitle))
			{
				continue;
			}
			if (val == null)
			{
				val = val2;
				continue;
			}
			if (list == null)
			{
				list = new List<SPNavigationNode>();
			}
			list.Add(val2);
		}
		if (list != null)
		{
			foreach (SPNavigationNode item2 in list)
			{
				navigation.QuickLaunch.Delete(item2);
			}
			sPReliabilityMonitor.Success();
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992590u), "No duplicates found.");
		}
	}

	private void CreateDefaultAssociatedSPGroups(SPWeb web)
	{
		web.CreateDefaultAssociatedGroups((string)null, (string)null, SPUtility.GetLocalizedString("$Resources:spscore,defaultAssociatedGroupName", (string)null, web.Language));
	}

	private void RemoveEveryonePermissions(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveEveryonePermissions", TaggingUtilities.ReserveTag(21357200u), TaggingUtilities.ReserveTag(21357201u), TaggingUtilities.ReserveTag(21357202u), (SPLogType)0);
		if (web.Site.IsPrivateGroup.HasValue && web.Site.IsPrivateGroup.Value)
		{
			string everyoneInMyOrgLoginName = UserProfileGlobal.GetEveryoneInMyOrgLoginName(web);
			SPUser val = web.EnsureUser(everyoneInMyOrgLoginName);
			if (val != null)
			{
				((SPSecurableObject)web).RoleAssignments.Remove((SPPrincipal)(object)val);
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21357203u), "Already removed");
			}
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21357204u), "Public group");
		}
	}

	private void EnsureSitePagesLibrary(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsureSitePagesLibrary", TaggingUtilities.ReserveTag(21571294u), TaggingUtilities.ReserveTag(21571295u), TaggingUtilities.ReserveTag(21571296u), (SPLogType)0);
		web.Lists.EnsureSitePagesLibrary();
		sPReliabilityMonitor.Success();
	}

	private static void AddConversationsLink(SPWeb web)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddConversationsLink", TaggingUtilities.ReserveTag(24404674u), TaggingUtilities.ReserveTag(24404675u), TaggingUtilities.ReserveTag(24404676u), (SPLogType)0);
		if (!SPKillSwitch.IsActivated(KillSwitchAddConversationsLink, "08/08/2017", "AddConversationsLinkToQuickLaunch"))
		{
			SPNavigation navigation = web.Navigation;
			if (navigation != null && navigation.QuickLaunch != null)
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SiteHeader_ConversationsLink", (string)null, checked((uint)web.UICulture.LCID));
				SPNavigationNode val = GroupsUtility.FindNavNodeByTitle(web, localizedString);
				if (val == null)
				{
					string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.RELATIVE_LAYOUTS_LATESTVERSION);
					text = SPUrlUtility.CombineUrl(text, "groupstatus.aspx?Target=CONVERSATIONS&Source=QuickLaunch");
					val = new SPNavigationNode(localizedString, "$Resources:spscore,SiteHeader_ConversationsLink", text);
					SPNavigationNode nodeById = navigation.GetNodeById(1031);
					if (nodeById == null)
					{
						navigation.QuickLaunch.AddAsLast(val);
					}
					else
					{
						navigation.QuickLaunch.Add(val, nodeById);
					}
					ULS.SendTraceTag(24404677u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Verbose, "Provisioned Conversations node in the leftnav.");
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24404678u), "Conversations link already exists.");
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24404679u), "Missing quick launch.");
			}
		}
		else
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24404680u), "Conversations link off by kill switch.");
		}
	}

	internal static void UpdateConversationsLink(SPWeb web, string newUrl)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		SPReliabilityMonitor updateConversationsLinkMonitor = new SPReliabilityMonitor("UpdateConversationsLink", TaggingUtilities.ReserveTag(25294792u), TaggingUtilities.ReserveTag(25294793u), TaggingUtilities.ReserveTag(25294794u), (SPLogType)0);
		try
		{
			SPSite site = web.Site;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedGroupSite, SPWeb elevatedWeb, bool isNewUserToken)
				{
					try
					{
						if (elevatedWeb != null)
						{
							ULS.SendTraceTag(25294795u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Updating conversations quick launch link, web.URL: {0}", elevatedWeb.Url);
							string text = null;
							string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SiteHeader_ConversationsLink", (string)null, checked((uint)elevatedWeb.UICulture.LCID));
							SPNavigationNode val2 = GroupsUtility.FindNavNodeByTitle(elevatedWeb, localizedString);
							if (val2 != null)
							{
								text = val2.Url;
								if (text != null && -1 != text.IndexOf(SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "groupstatus.aspx"), StringComparison.OrdinalIgnoreCase))
								{
									val2.Url = newUrl;
									val2.Update();
									updateConversationsLinkMonitor.Success();
									ULS.SendTraceTag(25294796u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Conversations node url was replaced, previous node url: {0}, new node url: {1}.", text, val2.Url);
								}
								else
								{
									updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25294797u), "Conversations url doesn't contain groupstatus.aspx, no need to update.");
								}
							}
							else
							{
								updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25294798u), "Conversations link does not exists.");
							}
						}
						else
						{
							updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25294799u), "elevatedWeb is null.");
						}
					}
					catch (Exception ex)
					{
						updateConversationsLinkMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25294800u), ex);
						ULS.SendExceptionTag(25294801u, ULSCat.msoulscat_SPS_UserProfiles, ex, "FeatureReceiver.UpdateConversationsLink: Exception was encountered while updating conversations link.");
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, val);
		}
		finally
		{
			if (updateConversationsLinkMonitor != null)
			{
				((IDisposable)updateConversationsLinkMonitor).Dispose();
			}
		}
	}

	internal static void RevertConversationsLink(SPWeb web)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(KillSwitchRevertConversationsLink, "02/15/2018", "Revert Conversations Link"))
		{
			return;
		}
		ElevatedSiteAndWebProcessor val = null;
		SPReliabilityMonitor updateConversationsLinkMonitor = new SPReliabilityMonitor("RevertConversationsLink", TaggingUtilities.ReserveTag(36300631u), TaggingUtilities.ReserveTag(36300632u), TaggingUtilities.ReserveTag(36300633u), (SPLogType)0);
		try
		{
			SPSite site = web.Site;
			SPWeb obj = web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedGroupSite, SPWeb elevatedWeb, bool isNewUserToken)
				{
					try
					{
						if (elevatedWeb != null)
						{
							ULS.SendTraceTag(36300634u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Reverting conversations quick launch link, web.URL: {0}", elevatedWeb.Url);
							string text = null;
							string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SiteHeader_ConversationsLink", (string)null, checked((uint)elevatedWeb.UICulture.LCID));
							SPNavigationNode val2 = GroupsUtility.FindNavNodeByTitle(elevatedWeb, localizedString);
							if (val2 != null)
							{
								text = val2.Url;
								if (text != null && -1 == text.IndexOf(SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "groupstatus.aspx"), StringComparison.OrdinalIgnoreCase))
								{
									if (-1 != text.IndexOf("/owa/", StringComparison.OrdinalIgnoreCase) && text.EndsWith("/mail", StringComparison.OrdinalIgnoreCase))
									{
										string text2 = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.RELATIVE_LAYOUTS_LATESTVERSION);
										text2 = SPUrlUtility.CombineUrl(text2, "groupstatus.aspx?Target=CONVERSATIONS&Source=QuickLaunch");
										val2.Url = text2;
										val2.Update();
										updateConversationsLinkMonitor.Success();
										ULS.SendTraceTag(36300635u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Conversations node url was reverted to groupstatus, previous node url: {0}, new node url: {1}.", text, val2.Url);
									}
									else
									{
										updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300636u), "Conversations url does not contain '/owa/' or end with '/mail', should not be reverted.");
									}
								}
								else
								{
									updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300637u), "Conversations url already contain groupstatus.aspx, no need to revert.");
								}
							}
							else
							{
								updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300638u), "Conversations link does not exists.");
							}
						}
						else
						{
							updateConversationsLinkMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300639u), "elevatedWeb is null.");
						}
					}
					catch (Exception ex)
					{
						updateConversationsLinkMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36300640u), ex);
						ULS.SendExceptionTag(36300641u, ULSCat.msoulscat_SPS_UserProfiles, ex, "FeatureReceiver.RevertConversationsLink: Exception was encountered while reverting conversations link.");
					}
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val);
		}
		finally
		{
			if (updateConversationsLinkMonitor != null)
			{
				((IDisposable)updateConversationsLinkMonitor).Dispose();
			}
		}
	}
}
