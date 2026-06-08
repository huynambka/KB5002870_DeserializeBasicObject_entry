using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Project;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal sealed class SocialDataStoreFeatureReceiver : SPFeatureReceiver
{
	private enum SitesPageWebPartZone
	{
		TopZone,
		LeftZone,
		MiddleZone,
		RightZone
	}

	private const int MySiteWebTemplateID = 21;

	private const string CTID_CFSITE = "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5";

	private const string GROUP_ID_NAME = "GroupId";

	private const string PINNED_NAME = "Pinned";

	private const string FollowedContentPageLocation = "Social/FollowedContent.aspx";

	private const string FollowedSitesPageLocation = "Social/Sites.aspx";

	private readonly Guid GROUP_ID_GUID = new Guid("15BC70C9-3214-4AED-9E16-2692166DC34A");

	private readonly Guid PINNED_GUID = new Guid("AF6EC91A-6B12-4227-B612-ABD387462934");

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

	private static void RemovePermissionsFromList(SPList list)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (list != null)
		{
			((SPSecurableObject)list).BreakRoleInheritance(false);
			SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)list).RoleAssignments;
			while (((SPBaseCollection)roleAssignments).Count > 0)
			{
				roleAssignments.Remove(0);
			}
			SPWeb parentWeb = list.ParentWeb;
			SPRoleDefinition byType = parentWeb.RoleDefinitions.GetByType((SPRoleType)2);
			string allUsersLoginName = UserProfileGlobal.GetAllUsersLoginName(parentWeb);
			SPRoleAssignment val = new SPRoleAssignment(allUsersLoginName, string.Empty, string.Empty, string.Empty);
			val.RoleDefinitionBindings.Add(byType);
			((SPSecurableObject)list).RoleAssignments.Add(val);
			list.Update();
		}
	}

	private static void IndexSystemFields(SPList list)
	{
		SPField val = list.Fields.TryGetFieldByStaticName("ContentTypeId");
		val.Indexed = true;
		val.Update();
	}

	private static SPList TryGetList(SPWeb web, string title, int templateID, bool matchTemplateOnly = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		SPList val = web.Lists.TryGetList(title);
		if (val != null && (int)val.BaseTemplate != templateID)
		{
			throw new InvalidOperationException("A list with the name social already exists and is not of the expected type (" + ((int)val.BaseTemplate).ToString(CultureInfo.InvariantCulture) + ")");
		}
		if (val == null && matchTemplateOnly)
		{
			foreach (SPList item in (SPBaseCollection)web.Lists)
			{
				SPList val2 = item;
				if ((int)val2.BaseTemplate == templateID)
				{
					val = val2;
					break;
				}
			}
		}
		return val;
	}

	private static SPList EnsureList(SPWeb web)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SocialDataStoreList_List_Title", (string)null, web.Language);
		SPList val = TryGetList(web, localizedString, 550, matchTemplateOnly: true);
		if (val == null)
		{
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,SocialDataStoreList_List_Description", (string)null, web.Language);
			string text = "Social";
			string text2 = "FA8379C9-791A-4FB0-812E-D0CFCAC809C8";
			int num = 550;
			string text3 = "100";
			QuickLaunchOptions val2 = (QuickLaunchOptions)0;
			Guid guid = web.Lists.Add(localizedString, localizedString2, text, text2, num, text3, val2);
			val = web.Lists.GetList(guid, true);
			IndexSystemFields(val);
			SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(new Guid(text2));
			if ((int)effectiveFeatureActivationPhase != 1)
			{
				RemovePermissionsFromList(val);
			}
		}
		return val;
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1050187u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Activating Social Data Store Feature");
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException("Feature has no parent.");
		}
		SPWeb rootWeb = val.RootWeb;
		if (rootWeb.WebTemplateId != 21)
		{
			throw new InvalidOperationException("Not a personal site.");
		}
		SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(properties.Feature.DefinitionId);
		if ((int)effectiveFeatureActivationPhase != 2)
		{
			EnsureList(rootWeb);
			AddWebPartToZone(rootWeb, "Social/FollowedContent.aspx", SitesPageWebPartZone.RightZone, MakeRecommendationWebPart("Document"));
			AddWebPartToZone(rootWeb, "Social/Sites.aspx", SitesPageWebPartZone.TopZone, MakePromotedSitesWebPart());
			AddWebPartToZone(rootWeb, "Social/Sites.aspx", SitesPageWebPartZone.MiddleZone, MakeRecommendationWebPart("Site"));
		}
		if ((int)effectiveFeatureActivationPhase != 1)
		{
			SPList list = EnsureList(rootWeb);
			RemovePermissionsFromList(list);
			GrantApplicationPermissionsIfPossible(rootWeb);
		}
	}

	private void UpgradeContentTypes(SPWeb web)
	{
		try
		{
			Log.InfoTag(2455132u, "Upgrading content types");
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,MicrobloggingOnet_CTMBInfoTitle", (string)null, web.Language);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,ContentFollowingOnet_CTBaseTitle", (string)null, web.Language);
			SPContentType siteContentType;
			SPContentType siteContentType2;
			try
			{
				siteContentType = web.ContentTypes[localizedString2];
				siteContentType2 = web.ContentTypes[localizedString];
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2455133u, "SocialDataStoreFeatureReceiver.UpgradeContentTypes Failed to find required content type (" + web.Url + "): " + ex.ToString());
				throw;
			}
			Log.InfoTag(2455134u, "Upgrading Followed Item content type");
			SPList list = EnsureList(web);
			UpgradeUtility.PropagateContentTypeUpdates(Log, siteContentType, list, new Guid("fc9a41a3-8d8f-4fde-a872-3e4a2647f09e"));
			Log.InfoTag(2455135u, "Upgrading MBInfo content type");
			list = EnsureList(web);
			UpgradeUtility.PropagateContentTypeUpdates(Log, siteContentType2, list, new Guid("6e447d4c-adf2-4a7e-8a02-03a905b140e9"));
		}
		catch (Exception ex2)
		{
			Log.ErrorTag(2455136u, "SocialDataStoreFeatureReceiver.UpgradeContentTypes Failed to upgrade content types (" + web.Url + "): " + ex2.ToString());
			throw;
		}
	}

	private void AddSiteFeedFields(SPWeb web)
	{
		try
		{
			Log.InfoTag(2455137u, "SocialDataStoreFeatureReceiver.AddSiteFeedFields: Upgrading list");
			SPField field;
			SPField field2;
			SPField field3;
			try
			{
				field = web.Fields[new Guid("fc25e913-3a66-45b3-80e4-18d9f9e4e6c7")];
				field2 = web.Fields[new Guid("fc90b917-d5e7-495f-bb4d-bd5667b3469e")];
				field3 = web.Fields[new Guid("2ba26235-131f-4577-bbd7-daf2d6957036")];
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2455138u, "SocialDataStoreFeatureReceiver.AddSiteFeedFields: Failed to find required fields ({0})", ex, new object[1] { web.Url });
				throw;
			}
			Log.InfoTag(2455139u, "SocialDataStoreFeatureReceiver.AddSiteFeedFields: Upgrading Followed Item content type");
			try
			{
				bool flag = false;
				SPList val = EnsureList(web);
				flag = TryAddField(val, field) || flag;
				flag = TryAddField(val, field2) || flag;
				if (TryAddField(val, field3) || flag)
				{
					val.Update();
				}
			}
			catch (Exception ex2)
			{
				Log.ErrorTag(2455168u, "SocialDataStoreFeatureReceiver.AddSiteFeedFields: Failed to add field to list ({0})", ex2, new object[1] { web.Url });
				throw;
			}
		}
		catch (Exception ex3)
		{
			Log.ErrorTag(2455169u, "SocialDataStoreFeatureReceiver.AddSiteFeedFields: Failed to add list fields ({0})", ex3, new object[1] { web.Url });
			throw;
		}
	}

	private void AddDocLaunchFields(SPWeb web)
	{
		try
		{
			Log.InfoTag(2455170u, "SocialDataStoreFeatureReceiver.AddDocLaunchFields: Upgrading list");
			SPField field;
			SPField field2;
			try
			{
				field = web.Fields[new Guid("fcbd47bc-7f79-4add-bf00-5fb607325b5b")];
				field2 = web.Fields[new Guid("fc83e784-e169-445c-9234-9838ace39c32")];
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2455171u, "SocialDataStoreFeatureReceiver.AddDocLaunchFields: Failed to find required fields ({0})", ex, new object[1] { web.Url });
				throw;
			}
			Log.InfoTag(2455172u, "SocialDataStoreFeatureReceiver.AddDocLaunchFields: Upgrading Followed Item content type");
			try
			{
				bool flag = false;
				SPList val = EnsureList(web);
				flag = TryAddField(val, field) || flag;
				if (TryAddField(val, field2) || flag)
				{
					val.Update();
				}
			}
			catch (Exception ex2)
			{
				Log.ErrorTag(2455173u, "SocialDataStoreFeatureReceiver.AddDocLaunchFields: Failed to add field to list ({0})", ex2, new object[1] { web.Url });
				throw;
			}
		}
		catch (Exception ex3)
		{
			Log.ErrorTag(2455174u, "SocialDataStoreFeatureReceiver.AddDocLaunchFields: Failed to add list fields ({0})", ex3, new object[1] { web.Url });
			throw;
		}
	}

	private bool TryAddField(SPList list, SPField field)
	{
		if (!list.Fields.ContainsFieldWithStaticName(field.StaticName))
		{
			Log.InfoTag(2455175u, "SocialDataStoreFeatureReceiver.TryAddField: Adding {0} to list", new object[1] { field.StaticName });
			list.Fields.Add(field);
			return true;
		}
		return false;
	}

	private void RemoveNoCrawlFromList(SPWeb web)
	{
		//IL_004e: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		Log.InfoTag(2455176u, "SocialDataStoreFeatureReceiver.RemoveNoCrawl: resetting NoCrawl for ({0})", new object[1] { web.Url });
		try
		{
			SPList val = EnsureList(web);
			if (!val.NoCrawl)
			{
				return;
			}
			try
			{
				val.NoCrawl = false;
				val.Update();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (ex2.ErrorCode == -2130575339 || ex2.ErrorCode == -2130575305)
				{
					Log.InfoTag(2455177u, "SocialDataStoreFeatureReceiver.RemoveNoCrawl got Save Conflict and retrying once for ({0})", new object[1] { web.Url });
					SPSite val2 = new SPSite(web.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(web.ID);
						try
						{
							val = EnsureList(val3);
							val.NoCrawl = false;
							val.Update();
							return;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				throw;
			}
		}
		catch (Exception ex3)
		{
			Log.ErrorTag(2455178u, "SocialDataStoreFeatureReceiver.RemoveNoCrawl Failed to reset NoCrawl from ({0})", ex3, new object[1] { web.Url });
			throw;
		}
	}

	private void UpgradeSocialPropField(SPWeb web)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Log.InfoTag(2455179u, "Upgrading list");
			SPField val;
			try
			{
				val = web.Fields[new Guid("2ba26235-131f-4577-bbd7-daf2d6957036")];
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2455180u, "SocialDataStoreFeatureReceiver.UpgradeSocialPropField Failed to find required field ({0})", ex, new object[1] { web.Url });
				throw;
			}
			Log.InfoTag(2455181u, "Upgrading SocialProperties Item content type");
			try
			{
				SPList val2 = EnsureList(web);
				SPField val3 = val2.Fields.TryGetFieldByStaticName(val.StaticName);
				if (val3 == null)
				{
					Log.InfoTag(2455182u, "SocialDataStoreFeatureReceiver.UpgradeSocialPropField Adding {0} to list", new object[1] { val.StaticName });
					val2.Fields.Add(val);
					val2.Update();
				}
				else if ((int)val3.Type != 3)
				{
					Log.InfoTag(2455183u, "SocialDataStoreFeatureReceiver.UpgradeSocialPropField Converting {0} from {1} to {2}", new object[3] { val.StaticName, val3.Type, val.Type });
					val3.Type = val.Type;
					val3.Update(true);
				}
			}
			catch (Exception ex2)
			{
				Log.ErrorTag(2455184u, "SocialDataStoreFeatureReceiver.UpgradeSocialPropField Failed to add field to list ({0})", ex2, new object[1] { web.Url });
				throw;
			}
		}
		catch (Exception ex3)
		{
			Log.ErrorTag(2455185u, "SocialDataStoreFeatureReceiver.UpgradeSocialPropField Failed to add list fields ({0})", ex3, new object[1] { web.Url });
			throw;
		}
	}

	private void UpdateImageAndPreventListDeletion(SPWeb web)
	{
		//IL_0069: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		Log.InfoTag(2471002u, "SocialDataStoreFeatureReceiver.UpdateImageAndPreventListDeletion Started");
		try
		{
			Log.InfoTag(2471003u, "SocialDataStoreFeatureReceiver.UpdateImageAndPreventListDeletion: Update image and prevent deletion of social list");
			SPList val = EnsureList(web);
			if (val != null)
			{
				try
				{
					val.ImageUrl = "/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/images/itgen.png");
					val.AllowDeletion = false;
					val.Update();
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode == -2130575339 || ex2.ErrorCode == -2130575305)
					{
						Log.InfoTag(2471004u, "SocialDataStoreFeatureReceiver.UpdateImageAndPreventListDeletion got Save Conflict and retrying once for ({0})", new object[1] { web.Url });
						SPSite val2 = new SPSite(web.Site.ID);
						try
						{
							SPWeb val3 = val2.OpenWeb(web.ID);
							try
							{
								val = EnsureList(val3);
								val.ImageUrl = "/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/images/itgen.png");
								val.AllowDeletion = false;
								val.Update();
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
			}
			else
			{
				Log.InfoTag(2471005u, "SocialDataStoreFeatureReceiver.UpdateImageAndPreventListDeletion: Upgrade failed. List could not be found for ({0}).", new object[1] { web.Url });
			}
		}
		catch (Exception ex3)
		{
			Log.InfoTag(2471006u, "SocialDataStoreFeatureReceiver.UpdateImageAndPreventListDeletion: Upgrade failed. Catching exception and skipping further upgrade attempts for this action. ({0})", ex3);
		}
		Log.InfoTag(2471007u, "SocialDataStoreFeatureReceiver.UpdateImageAndPreventListDeletion Complete");
	}

	private void UpdateSortBySiteTitle(SPWeb web)
	{
		//IL_0045: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		Log.InfoTag(4060626u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle Started");
		try
		{
			Log.InfoTag(4060627u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Sort sites view by title and update JSLink");
			SPList val = EnsureList(web);
			if (val != null)
			{
				try
				{
					DoSortBySiteTitle(web, val);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode != -2130575339 && ex2.ErrorCode != -2130575305)
					{
						throw;
					}
					Log.InfoTag(4060628u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle got Save Conflict and retrying once for ({0})", new object[1] { web.Url });
					SPSite val2 = new SPSite(web.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(web.ID);
						try
						{
							DoSortBySiteTitle(val3, EnsureList(val3));
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			else
			{
				Log.InfoTag(4060629u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Upgrade did not occur. List could not be found for ({0}).", new object[1] { web.Url });
				ULS.SendTraceTag(4060630u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Upgrade failed. List could not be found for ({0}).", web.Url);
			}
		}
		catch (Exception ex3)
		{
			string text = ((web == null) ? string.Empty : ((web.Url == null) ? string.Empty : web.Url));
			Log.ErrorTag(4060631u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Upgrade failed for ({0}). Catching exception and skipping further upgrade attempts for this action. ({1})", new object[2] { text, ex3 });
			ULS.SendTraceTag(4060632u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Upgrade failed for ({0}). Catching exception and skipping further upgrade attempts for this action. ({1})", text, ex3);
			throw;
		}
		Log.InfoTag(4060633u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle Complete");
	}

	private void DoSortBySiteTitle(SPWeb web, SPList list)
	{
		SPView viewByBaseViewId = list.Views.GetViewByBaseViewId("2");
		string text = "mquery.js|sp.directory.js|contentfollowing.js";
		if (viewByBaseViewId != null)
		{
			if (viewByBaseViewId.JSLink == text)
			{
				Log.InfoTag(4060634u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Sites view ghosted. Skipping sites view update for ({0}).", new object[1] { web.Url });
				return;
			}
			Log.InfoTag(4060635u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Sites view unghosted. Updating sites view for ({0}).", new object[1] { web.Url });
			ULS.SendTraceTag(4060636u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Sites view unghosted. Updating sites view for ({0}).", web.Url);
			viewByBaseViewId.JSLink = text;
			viewByBaseViewId.Update();
		}
		else
		{
			Log.InfoTag(4060637u, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Upgrade did not occur. Sites View could not be found for ({0}).", new object[1] { web.Url });
			ULS.SendTraceTag(4060638u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.UpdateSortBySiteTitle: Upgrade failed. Sites View could not be found for ({0}).", web.Url);
		}
	}

	private void CreateSitesDocumentsView(SPWeb web)
	{
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		Log.InfoTag(4257571u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView Started");
		ULS.SendTraceTag(4257600u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView Started");
		try
		{
			Log.InfoTag(4257601u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: create new Social list view for groups and sites documents");
			SPList val = EnsureList(web);
			if (val == null)
			{
				throw new SPException(string.Format(CultureInfo.InstalledUICulture, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Upgrade failed. List could not be found for ({0}).", new object[1] { web.Url }));
			}
			string text = "$Resources:spscore,ContentFollowingOnet_Views_FollowedSitesDocumentsDisplayName";
			string localizedString = SPUtility.GetLocalizedString(text, (string)null, web.Language);
			string text2 = "Social/SitesDocuments.aspx";
			foreach (SPView item in (SPBaseCollection)val.Views)
			{
				SPView val2 = item;
				if (val2.BaseViewID == "3" && val2.Url.Equals(text2, StringComparison.OrdinalIgnoreCase))
				{
					Log.InfoTag(4257602u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: View \"{0}\" already exists, no more upgrade action needed.", new object[1] { localizedString });
					LogULSSuccess_CreateSitesDocumentsView("View already exists");
					return;
				}
			}
			Log.InfoTag(4257603u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Begin creating new Social list view: " + localizedString);
			ULS.SendTraceTag(4257604u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Begin creating new Social list view: " + localizedString);
			SPView val3 = null;
			string text3 = "";
			SPListTemplate val4 = web.ListTemplates["Social"];
			if (val4 != null && val4.GetGlobalSchemaXml() != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StreamReader(val4.GetGlobalSchemaXml())))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode documentElement = xmlDocument.DocumentElement;
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
				XmlNode xmlNode = documentElement.SelectSingleNode("descendant::sp:Views", xmlNamespaceManager);
				if (xmlNode != null)
				{
					XmlNode xmlNode2 = xmlNode.SelectSingleNode("child::sp:View[@BaseViewID='3']", xmlNamespaceManager);
					if (xmlNode2 != null)
					{
						for (XmlNode lastChild = xmlNode2.LastChild; lastChild != null; lastChild = xmlNode2.LastChild)
						{
							xmlNode2.RemoveChild(lastChild);
						}
						XmlDocument xmlDocument2 = new XmlDocument();
						using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xmlNode2.OuterXml)))
						{
							xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument2.Load(xmlTextReader2);
						}
						val3 = new SPView(val, xmlDocument2);
						val3 = val3.Clone(text, 20u, true, false);
						Log.InfoTag(4257605u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Created new Social list view: " + localizedString);
						ULS.SendTraceTag(4257606u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Created new Social list view: " + localizedString);
					}
					else
					{
						text3 = "Can not find View node for BaseViewID \"3\"";
					}
				}
				else
				{
					text3 = "Can not find Views nodes in schema xml ";
				}
			}
			else
			{
				text3 = "Can not find schema xml or template for Social list";
			}
			if (val3 == null)
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Failed to create new view \"{0}\", error: {1}", new object[2] { localizedString, text3 }));
			}
			if (!val3.Url.Equals(text2, StringComparison.OrdinalIgnoreCase))
			{
				Log.InfoTag(4257607u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: updating the Url to {0}.", new object[1] { text2 });
				SPFile file = web.GetFile(val3.Url);
				if (file == null)
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Failed to get page file at {0} for view \"{1}\".", new object[2] { val3.Url, localizedString }));
				}
				try
				{
					file.MoveTo("Social/SitesDocuments.aspx");
					Log.InfoTag(4257608u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: updated the Url to {0}.", new object[1] { text2 });
				}
				catch (SPException)
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Failed to update the url to {0}. File already exist.", new object[1] { text2 }));
				}
			}
		}
		catch (Exception ex2)
		{
			Log.InfoTag(4257609u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Upgrade failed. Catching exception and skipping further upgrade attempts for this action. ({0})", ex2);
			ULS.SendTraceTag(4257610u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView: Upgrade failed. Catching exception and skipping further upgrade attempts for this action. ({0})", ex2);
			throw;
		}
		Log.InfoTag(4257611u, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView Completed: new view created");
		LogULSSuccess_CreateSitesDocumentsView("New view created");
	}

	private void RemoveUnifiedGroupsColumnsFromFollowedSitesView(SPWeb web)
	{
		SPReliabilityMonitorBase.WriteStartTag(5902680u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView Started", null, default(Guid), (SPLogType)0);
		Log.InfoTag(5902681u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView Started");
		ULS.SendTraceTag(5902682u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView Started");
		if (web == null)
		{
			SPReliabilityMonitorBase.WriteFailureTag(5902683u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed. Web was null", null, default(Guid), (SPLogType)0);
			Log.InfoTag(5902684u, "SocialDataStoreFeatureReceiver. RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed. Web was null");
			ULS.SendTraceTag(5902685u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver. RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed. Web was null");
			throw new ArgumentNullException("web");
		}
		string text = "[unknown]";
		if (!string.IsNullOrEmpty(web.Url))
		{
			text = web.Url;
		}
		try
		{
			SPList val = EnsureList(web);
			SPView viewByBaseViewId = val.Views.GetViewByBaseViewId("2");
			if (viewByBaseViewId != null)
			{
				bool flag = false;
				if (flag | FilterGroupsAndRemoveGroupsFromViewIfNecessary(val, viewByBaseViewId, GROUP_ID_GUID, "GroupId", text))
				{
					Log.InfoTag(5902686u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Change(s) made. Attempting upgrade");
					ULS.SendTraceTag(5902687u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Change(s) made. Attempting upgrade");
					viewByBaseViewId.Update();
					Log.InfoTag(5902688u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade suceeded");
					ULS.SendTraceTag(5902689u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade suceeded");
				}
				else
				{
					Log.InfoTag(5902690u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: No changes made. No upgrade necessary");
					ULS.SendTraceTag(5902691u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: No changes made. No upgrade necessary");
				}
				SPReliabilityMonitorBase.WriteSuccessTag(5902720u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesViewSucceeded", null, default(Guid), (SPLogType)0);
			}
			else
			{
				SPReliabilityMonitorBase.WriteFailureTag(5902721u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView Failed: no view with base id 2", null, default(Guid), (SPLogType)0);
				Log.InfoTag(5902722u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed for url ({0}): there was no view with base id 2", new object[1] { text });
				ULS.SendTraceTag(5902723u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed for url ({0}): there was no view with base id 2", text);
			}
		}
		catch (Exception ex)
		{
			SPReliabilityMonitorBase.WriteFailureTag(5902724u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesViewFailed: exception thrown", null, default(Guid), (SPLogType)0);
			Log.InfoTag(5902725u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed for url ({0}): {1}", new object[2]
			{
				text,
				ex.ToString()
			});
			ULS.SendTraceTag(5902726u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsColumnsFromFollowedSitesView: Upgrade failed for url ({0}): {1}", text, ex.ToString());
			throw;
		}
	}

	private bool FilterGroupsAndRemoveGroupsFromViewIfNecessary(SPList list, SPView view, Guid fieldGuid, string fieldName, string url)
	{
		bool result = false;
		string text = string.Format(CultureInfo.InvariantCulture, "<Where><BeginsWith><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">\"{0}\"</Value></BeginsWith></Where><OrderBy><FieldRef Name=\"{1}\" Ascending=\"FALSE\"></FieldRef><FieldRef Name=\"Created\" Ascending=\"FALSE\"></FieldRef></OrderBy>", new object[2] { "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5", "Pinned" });
		if (view.Query == text)
		{
			Log.InfoTag(5902727u, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: The view has old query, need to update the query to filter groups");
			ULS.SendTraceTag(5902728u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: The view has old query, need to update the query to filter groups");
			string query = string.Format(CultureInfo.InvariantCulture, "<Where><And><BeginsWith><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">\"{0}\"</Value></BeginsWith><Or><IsNull><FieldRef Name=\"{1}\"/></IsNull><Eq><FieldRef Name=\"{1}\"/><Value Type=\"Guid\">\"{2}\"</Value></Eq></Or></And></Where><OrderBy><FieldRef Name=\"{3}\" Ascending=\"FALSE\"></FieldRef><FieldRef Name=\"Created\" Ascending=\"FALSE\"></FieldRef></OrderBy>", "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5", "GroupId", Guid.Empty, "Pinned");
			view.Query = query;
			result = true;
		}
		if (!list.Fields.Contains(fieldGuid))
		{
			Log.InfoTag(5902729u, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: social list at ({0}) does not contain {1} field.", new object[2] { url, fieldName });
			ULS.SendTraceTag(5902730u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: social list at ({0}) does not contain {1} field.", url, fieldName);
		}
		else
		{
			SPField val = list.Fields[fieldGuid];
			if (view.ViewFields.Exists(val.InternalName))
			{
				Log.InfoTag(5902731u, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: {0} Field exists. Attempting to the remove the field", new object[1] { fieldName });
				ULS.SendTraceTag(5902732u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: {0} Field exists. Attempting to remove the field", fieldName);
				view.ViewFields.Delete(val);
				result = true;
			}
			else
			{
				Log.InfoTag(5902733u, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: {0} Field doesn't exist. Not removing", new object[1] { fieldName });
				ULS.SendTraceTag(5902734u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsAndRemoveGroupsFromViewIfNecessary: {0} Field doesn't exist. Not removing", fieldName);
			}
		}
		return result;
	}

	private void RemoveUnifiedGroupsDocumentLibraryFromSitesFolders(SPWeb web)
	{
		SPReliabilityMonitorBase.WriteStartTag(6050452u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders Started", null, default(Guid), (SPLogType)0);
		Log.InfoTag(6050453u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders Started");
		ULS.SendTraceTag(6050454u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders Started");
		if (web == null)
		{
			SPReliabilityMonitorBase.WriteFailureTag(6050455u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed. Web was null", null, default(Guid), (SPLogType)0);
			Log.InfoTag(6050456u, "SocialDataStoreFeatureReceiver. RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed. Web was null");
			ULS.SendTraceTag(6050457u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver. RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed. Web was null");
			throw new ArgumentNullException("web");
		}
		string text = "[unknown]";
		if (!string.IsNullOrEmpty(web.Url))
		{
			text = web.Url;
		}
		try
		{
			SPList val = EnsureList(web);
			SPView viewByBaseViewId = val.Views.GetViewByBaseViewId("3");
			if (viewByBaseViewId != null)
			{
				bool flag = false;
				if (flag | FilterGroupsDocumentLibraryFromViewIfNecessary(val, viewByBaseViewId, GROUP_ID_GUID, "GroupId", text))
				{
					Log.InfoTag(6050458u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Change(s) made. Attempting upgrade");
					ULS.SendTraceTag(6050459u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Change(s) made. Attempting upgrade");
					viewByBaseViewId.Update();
					Log.InfoTag(6050460u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade suceeded");
					ULS.SendTraceTag(6050461u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade suceeded");
				}
				else
				{
					Log.InfoTag(6050462u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: No changes made. No upgrade necessary");
					ULS.SendTraceTag(6050463u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: No changes made. No upgrade necessary");
				}
				SPReliabilityMonitorBase.WriteSuccessTag(6050464u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders", null, default(Guid), (SPLogType)0);
			}
			else
			{
				SPReliabilityMonitorBase.WriteFailureTag(6050465u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders Failed: no view with base id 3", null, default(Guid), (SPLogType)0);
				Log.InfoTag(6050466u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed for url ({0}): there was no view with base id 3", new object[1] { text });
				ULS.SendTraceTag(6050467u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed for url ({0}): there was no view with base id 3", text);
			}
		}
		catch (Exception ex)
		{
			SPReliabilityMonitorBase.WriteFailureTag(6050496u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders Failed: exception thrown", null, default(Guid), (SPLogType)0);
			Log.InfoTag(6050497u, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed for url ({0}): {1}", new object[2]
			{
				text,
				ex.ToString()
			});
			ULS.SendTraceTag(6050498u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.RemoveUnifiedGroupsDocumentLibraryFromSitesFolders: Upgrade failed for url ({0}): {1}", text, ex.ToString());
			throw;
		}
	}

	private bool FilterGroupsDocumentLibraryFromViewIfNecessary(SPList list, SPView view, Guid fieldGuid, string fieldName, string url)
	{
		bool result = false;
		string text = string.Format(CultureInfo.InvariantCulture, "<Where><BeginsWith><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">\"{0}\"</Value></BeginsWith></Where><OrderBy><FieldRef Name=\"{1}\" Ascending=\"FALSE\"></FieldRef><FieldRef Name=\"Created\" Ascending=\"FALSE\"></FieldRef></OrderBy>", new object[2] { "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5", "Pinned" });
		if (view.Query == text)
		{
			Log.InfoTag(6050499u, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: The view has old query, need to update the query to filter groups");
			ULS.SendTraceTag(6050500u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: The view has old query, need to update the query to filter groups");
			string query = string.Format(CultureInfo.InvariantCulture, "<Where><And><BeginsWith><FieldRef Name=\"ContentTypeId\"/><Value Type=\"ContentTypeId\">\"{0}\"</Value></BeginsWith><Or><IsNull><FieldRef Name=\"{1}\"/></IsNull><Eq><FieldRef Name=\"{1}\"/><Value Type=\"Guid\">\"{2}\"</Value></Eq></Or></And></Where><OrderBy><FieldRef Name=\"{3}\" Ascending=\"FALSE\"></FieldRef><FieldRef Name=\"Created\" Ascending=\"FALSE\"></FieldRef></OrderBy>", "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5", "GroupId", Guid.Empty, "Pinned");
			view.Query = query;
			result = true;
		}
		if (!list.Fields.Contains(fieldGuid))
		{
			Log.InfoTag(6050501u, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: social list ({0}) does not contain {1} field.", new object[2] { url, fieldName });
			ULS.SendTraceTag(6050502u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: social list ({0}) does not contain {1} field.", url, fieldName);
		}
		else
		{
			SPField val = list.Fields[fieldGuid];
			if (view.ViewFields.Exists(val.InternalName))
			{
				Log.InfoTag(6050503u, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: {0} Field exists. Attempting to the remove the field", new object[1] { fieldName });
				ULS.SendTraceTag(6050504u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: {0} Field exists. Attempting to remove the field", fieldName);
				view.ViewFields.Delete(val);
				result = true;
			}
			else
			{
				Log.InfoTag(6050505u, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: {0} Field doesn't exist. Not removing", new object[1] { fieldName });
				ULS.SendTraceTag(6050506u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.FilterGroupsDocumentLibraryFromViewIfNecessary: {0} Field doesn't exist. Not removing", fieldName);
			}
		}
		return result;
	}

	private static void LogULSSuccess_CreateSitesDocumentsView(string msg)
	{
		ULS.SendTraceTag(4257612u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, string.Format(CultureInfo.InvariantCulture, "SocialDataStoreFeatureReceiver.CreateSitesDocumentsView Completed: {0}", new object[1] { msg }));
	}

	private void EnsureSitesDocumentsViewScope(SPWeb web)
	{
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between I4 and Unknown
		Log.InfoTag(4540237u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope Started");
		ULS.SendTraceTag(4540238u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope Started");
		try
		{
			Log.InfoTag(4540239u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: ensure SitesDocumentsView's scope as recursive");
			SPList val = EnsureList(web);
			if (val == null)
			{
				throw new SPException(string.Format(CultureInfo.InstalledUICulture, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: Upgrade failed. Social List could not be found for ({0}).", new object[1] { web.Url }));
			}
			string text = "Social/SitesDocuments.aspx";
			SPView val2 = null;
			foreach (SPView item in (SPBaseCollection)val.Views)
			{
				SPView val3 = item;
				if (val3.BaseViewID == "3" && val3.Url.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					val2 = val3;
					break;
				}
			}
			if (val2 != null)
			{
				if (1 == (int)val2.Scope)
				{
					Log.InfoTag(4540240u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: View with BaseViewID \"3\" for page \"" + text + "\" already has scope as Recursive, no upgrade action performed");
					LogULSSuccess_EnsureSitesDocumentsViewScope("View with BaseViewID \"3\" for page \"" + text + "\" already has scope as Recursive, no upgrade action performed");
				}
				else
				{
					val2.Scope = (SPViewScope)1;
					val2.Update();
					Log.InfoTag(4540241u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: View with BaseViewID \"3\" for page \"" + text + "\" has been succesfully updated with scope as Recursive.");
					LogULSSuccess_EnsureSitesDocumentsViewScope("View with BaseViewID \"3\" for page \"" + text + "\"  has been succesfully updated with scope as Recursive.");
				}
			}
			else
			{
				Log.InfoTag(4540242u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: View with BaseViewID \"3\" for page \"" + text + "\" not found, no upgrade action performed");
				LogULSSuccess_EnsureSitesDocumentsViewScope("View with BaseViewID \"3\" for page \"" + text + "\" doesn't exist, , no upgrade action performed");
			}
		}
		catch (Exception ex)
		{
			Log.InfoTag(4540243u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: Upgrade failed with exception ({0})", ex);
			ULS.SendTraceTag(4540244u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope: Upgrade failed with exception ({0})", ex);
			throw;
		}
		Log.InfoTag(4540245u, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope Completed: view updated with scope as Recursive");
		LogULSSuccess_EnsureSitesDocumentsViewScope("View scope updated as Recursive");
	}

	private static void LogULSSuccess_EnsureSitesDocumentsViewScope(string msg)
	{
		ULS.SendTraceTag(4540246u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, string.Format(CultureInfo.InvariantCulture, "SocialDataStoreFeatureReceiver.EnsureSitesDocumentsViewScope Completed: {0}", new object[1] { msg }));
	}

	private bool AddFieldToViewIfNecessary(SPList list, SPView view, Guid fieldGuid, string fieldName, string url)
	{
		if (!list.Fields.Contains(fieldGuid))
		{
			Log.InfoTag(4838947u, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: Upgrade failed: social list at ({0}) is missing its {1} field.", new object[2] { url, fieldName });
			ULS.SendTraceTag(4838976u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: Upgrade failed: social list at ({0}) is missing its {1} field.", url, fieldName);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: Upgrade failed: social list at ({0}) is missing its {1} field.", new object[2] { url, fieldName }));
		}
		SPField val = list.Fields[fieldGuid];
		if (!view.ViewFields.Exists(val.InternalName))
		{
			view.ViewFields.Add(val);
			Log.InfoTag(4838977u, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: {0} Field is missing. Attempting to add field", new object[1] { fieldName });
			ULS.SendTraceTag(4838978u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: {0} Field is missing. Attempting to add field", fieldName);
			return true;
		}
		Log.InfoTag(4838979u, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: {0} Field exists already. Not adding.", new object[1] { fieldName });
		ULS.SendTraceTag(4838980u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.AddFieldToViewIfNecessary: {0} Field exists already. Not adding.", fieldName);
		return false;
	}

	private void SortSitesViewByPinnedAndCreated(SPWeb web)
	{
		SPReliabilityMonitorBase.WriteStartTag(5019169u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated Started", null, default(Guid), (SPLogType)0);
		Log.InfoTag(5019170u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated Started");
		ULS.SendTraceTag(5019171u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated Started");
		if (web == null)
		{
			SPReliabilityMonitorBase.WriteFailureTag(5019200u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed. Web was null", null, default(Guid), (SPLogType)0);
			Log.InfoTag(5019201u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed. Web was null");
			ULS.SendTraceTag(5019202u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed. Web was null");
			throw new ArgumentNullException("web");
		}
		string text = "[unknown]";
		if (!string.IsNullOrEmpty(web.Url))
		{
			text = web.Url;
		}
		try
		{
			SPList val = EnsureList(web);
			SPView viewByBaseViewId = val.Views.GetViewByBaseViewId("2");
			if (viewByBaseViewId != null)
			{
				bool flag = false;
				uint num = 30u;
				string text2 = string.Format(CultureInfo.InvariantCulture, "<Where><BeginsWith><FieldRef Name=\"ContentTypeId\" /><Value Type=\"ContentTypeId\">{0}</Value></BeginsWith></Where><OrderBy><FieldRef Name=\"{1}\" Ascending=\"FALSE\" /><FieldRef Name=\"Created\" Ascending=\"FALSE\" /></OrderBy>", new object[2] { "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5", "Pinned" });
				if (viewByBaseViewId.RowLimit == num)
				{
					Log.InfoTag(5019203u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Sites view already has correct row limit. Not changing ({0}).", new object[1] { text });
					ULS.SendTraceTag(5019204u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Sites view already has correct row limit. Not changing ({0}).", text);
				}
				else
				{
					Log.InfoTag(5019205u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: attempting to change sites view row limit ({0}).", new object[1] { text });
					ULS.SendTraceTag(5019206u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: attempting to change sites view row limit ({0}).", text);
					viewByBaseViewId.RowLimit = num;
					flag = true;
				}
				if (viewByBaseViewId.Query == text2)
				{
					Log.InfoTag(5019207u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Sites view already sorted correctly. Not changing ({0}).", new object[1] { text });
					ULS.SendTraceTag(5019208u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Sites view already sorted correctly. Not changing ({0}).", text);
				}
				else
				{
					Log.InfoTag(5019209u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: attempting to sort sites view ({0}).", new object[1] { text });
					ULS.SendTraceTag(5019210u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: attempting to sort sites view ({0}).", text);
					viewByBaseViewId.Query = text2;
					flag = true;
				}
				if (flag)
				{
					Log.InfoTag(5019211u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Change(s) made. Attempting upgrade");
					ULS.SendTraceTag(5019212u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Change(s) made. Attempting upgrade");
					viewByBaseViewId.Update();
					Log.InfoTag(5019213u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade suceeded");
					ULS.SendTraceTag(5019214u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade suceeded");
				}
				else
				{
					Log.InfoTag(5019215u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: No changes made. No upgrade necessary");
					ULS.SendTraceTag(5019216u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: No changes made. No upgrade necessary");
				}
				SPReliabilityMonitorBase.WriteSuccessTag(5019217u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated Succeeded", null, default(Guid), (SPLogType)0);
			}
			else
			{
				SPReliabilityMonitorBase.WriteFailureTag(5019218u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated Failed: no view with base id 2", null, default(Guid), (SPLogType)0);
				Log.InfoTag(5019219u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed for url ({0}): there was no view with base id 2", new object[1] { text });
				ULS.SendTraceTag(5019220u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed for url ({0}): there was no view with base id 2", text);
			}
		}
		catch (Exception ex)
		{
			SPReliabilityMonitorBase.WriteFailureTag(5019221u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated Failed: exception thrown", null, default(Guid), (SPLogType)0);
			Log.InfoTag(5019222u, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed for url ({0}): {1}", new object[2]
			{
				text,
				ex.ToString()
			});
			ULS.SendTraceTag(5019223u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "SocialDataStoreFeatureReceiver.SortSitesViewByPinnedAndCreated: Upgrade failed for url ({0}): {1}", text, ex.ToString());
			throw;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1388994u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Upgrading Social Data Store Feature: " + upgradeActionName);
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		SPWeb webForFeature = GetWebForFeature(properties);
		try
		{
			if (upgradeActionName.Equals("UnGhostAndAddProjectDiscoveryWebPart", StringComparison.InvariantCultureIgnoreCase))
			{
				ReGhostPageIfGhosted(webForFeature, "Social/FollowedContent.aspx");
				ReGhostPageIfGhosted(webForFeature, "Social/Sites.aspx");
				AddWebPartToZone(webForFeature, "Social/FollowedContent.aspx", SitesPageWebPartZone.RightZone, MakeRecommendationWebPart("Document"));
				AddWebPartToZone(webForFeature, "Social/Sites.aspx", SitesPageWebPartZone.RightZone, MakeRecommendationWebPart("Site"));
			}
			else if (upgradeActionName.Equals("UpdateListSchema", StringComparison.InvariantCultureIgnoreCase))
			{
				object parent = properties.Feature.Parent;
				SPSite val = (SPSite)((parent is SPSite) ? parent : null);
				if (val == null)
				{
					throw new InvalidOperationException("Feature has no parent.");
				}
				UpgradeUtility.ReactivateFeature(Log, val.Features, properties.Feature.DefinitionId, addIfMissing: false);
				UpgradeContentTypes(webForFeature);
			}
			else if (upgradeActionName.Equals("ReAddProjectDiscoveryWebPartToFixMode", StringComparison.InvariantCultureIgnoreCase))
			{
				AddWebPartToZone(webForFeature, "Social/FollowedContent.aspx", SitesPageWebPartZone.RightZone, MakeRecommendationWebPart("Document"), replaceIfPresent: true);
				AddWebPartToZone(webForFeature, "Social/Sites.aspx", SitesPageWebPartZone.RightZone, MakeRecommendationWebPart("Site"), replaceIfPresent: true);
			}
			else if (upgradeActionName.Equals("UpdateFollowedSitesPage", StringComparison.InvariantCultureIgnoreCase))
			{
				object parent2 = properties.Feature.Parent;
				SPSite val2 = (SPSite)((parent2 is SPSite) ? parent2 : null);
				if (val2 == null)
				{
					throw new InvalidOperationException("Feature has no parent.");
				}
				CreateSitesListView(webForFeature);
				MoveListViewWebPart(webForFeature, "Social/Sites.aspx", SitesPageWebPartZone.LeftZone);
				AddWebPartToZone(webForFeature, "Social/Sites.aspx", SitesPageWebPartZone.TopZone, MakePromotedSitesWebPart(), replaceIfPresent: true);
				AddWebPartToZone(webForFeature, "Social/Sites.aspx", SitesPageWebPartZone.MiddleZone, MakeRecommendationWebPart("Site"), replaceIfPresent: true);
			}
			else if (upgradeActionName.Equals("RemovePromotedSitesList", StringComparison.InvariantCultureIgnoreCase))
			{
				RemovePromotedSitesList(webForFeature);
			}
			else if (upgradeActionName.Equals("SiteFeedUpgrade", StringComparison.InvariantCultureIgnoreCase))
			{
				AddSiteFeedFields(webForFeature);
			}
			else if (upgradeActionName.Equals("DocLaunchUpgrade", StringComparison.InvariantCultureIgnoreCase))
			{
				AddDocLaunchFields(webForFeature);
				ReGhostPageIfGhosted(webForFeature, "Social/Sites.aspx");
			}
			else if (upgradeActionName.Equals("RemoveNoCrawl", StringComparison.InvariantCultureIgnoreCase))
			{
				RemoveNoCrawlFromList(webForFeature);
			}
			else if (upgradeActionName.Equals("UpgradeSocialPropField", StringComparison.InvariantCultureIgnoreCase))
			{
				UpgradeSocialPropField(webForFeature);
			}
			else if (upgradeActionName.Equals("UpdateImageAndPreventListDeletion", StringComparison.InvariantCultureIgnoreCase))
			{
				UpdateImageAndPreventListDeletion(webForFeature);
			}
			else if (upgradeActionName.Equals("UpdateSortBySiteTitle", StringComparison.InvariantCultureIgnoreCase))
			{
				UpdateSortBySiteTitle(webForFeature);
			}
			else if (upgradeActionName.Equals("CreateSitesDocumentsView", StringComparison.InvariantCultureIgnoreCase))
			{
				CreateSitesDocumentsView(webForFeature);
			}
			else if (upgradeActionName.Equals("EnsureSitesDocumentsViewScope", StringComparison.InvariantCultureIgnoreCase))
			{
				EnsureSitesDocumentsViewScope(webForFeature);
			}
			else if (upgradeActionName.Equals("SortSitesViewByPinnedAndCreated", StringComparison.InvariantCultureIgnoreCase))
			{
				SortSitesViewByPinnedAndCreated(webForFeature);
			}
			else if (upgradeActionName.Equals("RemoveUnifiedGroupsColumnsFromFollowedSitesView", StringComparison.InvariantCultureIgnoreCase))
			{
				RemoveUnifiedGroupsColumnsFromFollowedSitesView(webForFeature);
			}
			else if (upgradeActionName.Equals("RemoveUnifiedGroupsDocumentLibraryFromSitesFolders", StringComparison.InvariantCultureIgnoreCase))
			{
				RemoveUnifiedGroupsDocumentLibraryFromSitesFolders(webForFeature);
			}
		}
		catch (Exception ex)
		{
			string text = "SocialDataStoreFeatureReceiver.FeatureUpgrading(" + webForFeature.Url + ") FAILED: " + ex.ToString();
			Log.ErrorTag(2455186u, text);
			ULS.SendTraceTag(1388995u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text);
			throw;
		}
	}

	private static void CreateSitesListView(SPWeb web)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		SPList val = EnsureList(web);
		if (val == null)
		{
			return;
		}
		try
		{
			if (val.Views["Sites"] != null)
			{
				return;
			}
		}
		catch (ArgumentException)
		{
		}
		foreach (SPView item in (SPBaseCollection)val.Views)
		{
			SPView val2 = item;
			if (val2.BaseViewID == "2")
			{
				val2.Clone("Sites", val2.RowLimit, val2.Paged, val2.DefaultView);
				val.Views.Delete(val2.ID);
				break;
			}
		}
	}

	private static void MoveListViewWebPart(SPWeb web, string pageName, SitesPageWebPartZone zone)
	{
		SPFile file = web.GetFile(pageName);
		if (!file.Exists)
		{
			return;
		}
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			if (limitedWebPartManager == null)
			{
				return;
			}
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
			{
				if (item is XsltListViewWebPart)
				{
					limitedWebPartManager.DeleteWebPart(item);
					limitedWebPartManager.AddWebPart(item, zone.ToString(), 0);
					break;
				}
			}
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static void RemovePromotedSitesList(SPWeb web)
	{
		//IL_004f: Expected O, but got Unknown
		try
		{
			SPList val = TryGetList(web, "Promoted Sites", 100);
			if (val != null)
			{
				val.AllowDeletion = true;
				val.Update();
				val.Delete();
				ULS.SendTraceTag(2195917u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Deleted Promoted Sites list for web '{0}'", web.Url);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2195918u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Failed to delete Promoted Sites list for web '{0}'. Details: {1}", web.Url, ((object)ex2).ToString());
		}
		catch (COMException ex3)
		{
			ULS.SendTraceTag(2195919u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Failed to delete Promoted Sites list for web '{0}'. Details: {1}", web.Url, ex3.ToString());
		}
	}

	private SPWeb GetWebForFeature(SPFeatureReceiverProperties properties)
	{
		SPWeb result = null;
		if (properties.Feature.Parent == null || (!(properties.Feature.Parent is SPSite) && !(properties.Feature.Parent is SPWeb)))
		{
			throw new ArgumentException("properties");
		}
		if (properties.Feature.Parent is SPWeb)
		{
			object parent = properties.Feature.Parent;
			result = (SPWeb)((parent is SPWeb) ? parent : null);
		}
		else if (properties.Feature.Parent is SPSite)
		{
			object parent2 = properties.Feature.Parent;
			SPSite val = (SPSite)((parent2 is SPSite) ? parent2 : null);
			result = val.RootWeb;
		}
		return result;
	}

	private void ReGhostPageIfGhosted(SPWeb web, string pageName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		SPFile file = web.GetFile(pageName);
		if (file.Exists && (int)file.CustomizedPageStatus == 2)
		{
			file.RevertContentStream();
		}
	}

	private void GrantApplicationPermissionsIfPossible(SPWeb web)
	{
		ULS.SendTraceTag(1409881u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Begin granting application permissions");
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(web.Site);
			if (context != (SPServiceContext)null)
			{
				try
				{
					ULS.SendTraceTag(1409882u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Configuration is valid, attempt to grant");
					SPSocialAppPermission[] permissions = new SPSocialAppPermission[1] { SPSocialAppPermission.Create("http://sharepoint/social/core", (SPAppPrincipalPermissionKind)4) };
					SPAppPrincipal appPrincipal = SPS2SAppContext.GetAppPrincipal(web);
					SPSocialPermissionProvider.GrantPermission(web, null, appPrincipal, permissions);
					Log.InfoTag(2455187u, "SocialDataStoreFeatureReceiver.GrantApplicationPermissionsIfPossible() : Successfully granted application permissions to {0}", new object[1] { SPS2SAppContext.InternalApplicationId });
					return;
				}
				catch (Exception ex)
				{
					string text = "SocialDataStoreFeatureReceiver.GrantApplicationPermissionsIfPossible() : Attempted to grant permissions and failed: " + ex.ToString();
					ULS.SendTraceTag(1409883u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text);
					Log.WarningTag(2455188u, text);
				}
			}
		}
		catch (Exception ex2)
		{
			string text2 = "SocialDataStoreFeatureReceiver.GrantApplicationPermissionsIfPossible() : An unexpected but non-fatal exception occurred: " + ex2.ToString();
			ULS.SendTraceTag(1409884u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, text2);
			Log.WarningTag(2455189u, text2);
		}
		ULS.SendTraceTag(1409885u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Configuration did not allow permissions to be granted. They must be granted later using the Add-SPSocialPermissions cmdlet.");
	}

	private WebPart MakeRecommendationWebPart(string categoryString)
	{
		ProjectSearchBrowseWebpart projectSearchBrowseWebpart = new ProjectSearchBrowseWebpart();
		ProjectDisplayMode mode = (projectSearchBrowseWebpart.Mode = ProjectDisplayMode.TopRecommendations);
		projectSearchBrowseWebpart.ID = "projectSearchBrowseWebPart";
		projectSearchBrowseWebpart.CategoryString = categoryString;
		projectSearchBrowseWebpart.ChromeType = PartChromeType.TitleOnly;
		projectSearchBrowseWebpart.Title = ProjectDiscoveryHelper.GetTitleResourceForModeAndCategory(mode, categoryString);
		projectSearchBrowseWebpart.Description = ProjectDiscoveryHelper.GetDescriptionResourceForMode(mode);
		projectSearchBrowseWebpart.AllowEdit = false;
		projectSearchBrowseWebpart.Style.Add("overflow", "hidden");
		projectSearchBrowseWebpart.Style.Add("width", "auto");
		return projectSearchBrowseWebpart;
	}

	private static WebPart MakePromotedSitesWebPart()
	{
		WebPart webPart = (WebPart)(object)new PromotedSitesViewWebPart();
		webPart.ID = "promotedSitesViewWebPart";
		webPart.ChromeType = PartChromeType.None;
		webPart.Title = "$Resources:spscore,PromotedSites_WebPartTitle";
		webPart.Description = "$Resources:spscore,PromotedSites_WebPartDescription";
		return webPart;
	}

	private static void AddWebPartToZone(SPWeb web, string pageName, SitesPageWebPartZone zone, WebPart webPart, bool replaceIfPresent = false)
	{
		SPFile file = web.GetFile(pageName);
		checked
		{
			if (file.Exists)
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					bool flag = false;
					WebPart webPart2 = null;
					if (limitedWebPartManager != null && ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count > 0)
					{
						for (int num = ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count - 1; num >= 0; num--)
						{
							WebPart webPart3 = limitedWebPartManager.WebParts[num];
							if (webPart3.GetType() == webPart.GetType())
							{
								flag = true;
								webPart2 = webPart3;
								break;
							}
							if (webPart3.GetType().FullName.Equals("Microsoft.SharePoint.WebPartPages.ErrorWebPart"))
							{
								webPart2 = webPart3;
								flag = true;
							}
						}
					}
					if (flag && replaceIfPresent)
					{
						limitedWebPartManager.DeleteWebPart(webPart2);
						flag = false;
					}
					if (!flag)
					{
						limitedWebPartManager.AddWebPart(webPart, zone.ToString(), 0);
					}
					return;
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			ULS.SendTraceTag(1126932u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "not adding webpart to " + pageName + " - file not found in web");
		}
	}

	internal static bool HasFeatureUpgradedTo(SPWeb web, Version version)
	{
		if (web == null || version == null)
		{
			return false;
		}
		SPFeature val = web.Site.Features[new Guid("FA8379C9-791A-4FB0-812E-D0CFCAC809C8")];
		if (val != null)
		{
			return val.Version.CompareTo(version) >= 0;
		}
		return false;
	}
}
