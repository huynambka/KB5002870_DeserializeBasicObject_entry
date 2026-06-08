using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal sealed class MicroBlogFeatureReceiver : SPFeatureReceiver
{
	private const int MySitePersonalSiteWebTemplateID = 21;

	private const string XmlSchemaSelectorPrefix = "/List/Fields/Field[@ID='";

	private const string XmlSchemaSelectorSuffix = "']";

	private const string FieldMicroBlogTypeGuid = "{35329af5-04eb-44ee-89ae-9b5e4b5ecd9d}";

	private const string FieldMicroBlogTypeXmlSchemaSelector = "/List/Fields/Field[@ID='{35329af5-04eb-44ee-89ae-9b5e4b5ecd9d}']";

	private const string PublishedFeedListRelativePath = "/Lists/PublishedFeed";

	private static object m_syncRoot = new object();

	private SPLog m_log;

	private static string HashTagsFieldInternalName = "HashTags";

	private static SPContentTypeId MicrofeedBase_ContentTypeId = new SPContentTypeId("0x01FD");

	private static Guid SearchTags1FieldGuid = new Guid("69CF2D73-CB7A-4350-A1EF-77E60784D539");

	private static Guid SearchTags2FieldGuid = new Guid("ADB5312C-EA55-4A11-B372-00DB6F44AF01");

	private static Guid SearchTags3FieldGuid = new Guid("4C2E5C81-AA40-4A0F-A1BA-0ADD07E00AC5");

	private static Guid HashTagsTermSetId = new Guid("3CEB0050-69A1-40E7-A427-83E2FAC80C27");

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
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		Log.InfoTag(2467853u, "FeatureActivated: MicroBlogFeatureReceiver: Begin ");
		SPWeb webNonElevated = default(SPWeb);
		ref SPWeb reference = ref webNonElevated;
		object parent = properties.Feature.Parent;
		reference = (SPWeb)((parent is SPWeb) ? parent : null);
		if (webNonElevated == null)
		{
			Log.InfoTag(2467854u, "FeatureActivated: MicroBlogFeatureReceiver could not resolve the scope of the activated feature to a web.");
			throw new InvalidOperationException("MicroBlogFeatureReceiver: Web not found.");
		}
		try
		{
			string listURL = webNonElevated.Url.TrimEnd('/') + "/Lists/PublishedFeed";
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Expected O, but got Unknown
				Log.InfoTag(2467855u, "FeatureActivated: MicroBlogFeatureReceiver: My Site MicroBlog List activation request on Web = [" + webNonElevated.Url + "]");
				SPSite val = new SPSite(listURL, SPUserToken.SystemAccount);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						if (val2 == null)
						{
							Log.InfoTag(2467856u, "FeatureActivated: MicroBlogFeatureReceiver could not resolve the scope of the activated feature to a web.");
							throw new InvalidOperationException("MicroBlogFeatureReceiver: Web not found.");
						}
						val2.AllowUnsafeUpdates = true;
						SPList list = val2.GetList(listURL);
						if (list == null)
						{
							throw new InvalidOperationException("MicroBlogFeatureReceiver Status3: Error_PublishedFeedList_NotFound");
						}
						if (list.RestrictUserUpdates)
						{
							Log.InfoTag(5572480u, "FeatureActivated: MicroBlogFeatureReceiver: micro blog list is already restricted with {0} items", new object[1] { list.ItemCount });
						}
						Log.InfoTag(2467857u, "FeatureActivated: MicroBlogFeatureReceiver Updating Private Folder ACL [" + listURL + "]");
						UpdatePrivateFolderACL(webNonElevated, list);
						list = val2.GetList(listURL);
						if (list == null)
						{
							throw new InvalidOperationException("MicroBlogFeatureReceiver Status2: Error_PublishedFeedList_NotFound");
						}
						if (webNonElevated.WebTemplateId == 21)
						{
							Log.InfoTag(2467858u, "FeatureActivated: MicroBlogFeatureReceiver Updating Folder Permissions [" + listURL + "]");
							SetMicrofeedListPermissions(val2, list);
						}
						Log.InfoTag(2467859u, "FeatureActivated: MicroBlogFeatureReceiver Setting to RestrictedList [" + listURL + "]");
						ConvertToRestrictedList(list);
						Log.InfoTag(2467860u, "FeatureActivated: MicroBlogFeatureReceiver Granting Cross Farm Access [" + listURL + "]");
						GrantCrossFarmApplicationPermissions(val2);
						UpdateFeedListSchema(val2, list);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			Log.InfoTag(2467861u, "FeatureActivated: MicroBlogFeatureReceiver: Web = [" + webNonElevated.Url + "]");
		}
		catch (Exception ex)
		{
			Log.InfoTag(2467862u, "FeatureActivated: MicroBlogFeatureReceiver: My Site MicroBlog List FeatureActivated failed - Exception [" + ex.ToString() + "]");
			DeleteMBList(webNonElevated);
			throw;
		}
		Log.InfoTag(2467863u, "FeatureActivated: MicroBlogFeatureReceiver: End ");
	}

	private void SetMicrofeedListPermissions(SPWeb web, SPList mbList)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I8
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I8
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I8
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			Log.InfoTag(2467864u, "MicroBlogFeatureReceiver.SetMicrofeedListPermissions: Updating list permissions...");
			((SPSecurableObject)mbList).BreakRoleInheritance(true);
			string allUsersLoginName = UserProfileGlobal.GetAllUsersLoginName(web);
			SPRoleAssignment val = new SPRoleAssignment(allUsersLoginName, string.Empty, string.Empty, string.Empty);
			SPRoleDefinition val2 = web.RoleDefinitions.GetByType((SPRoleType)3);
			if ((long)(val2.BasePermissions & 1) == 0 || (long)(val2.BasePermissions & 2) == 0 || (long)(val2.BasePermissions & 8) == 0)
			{
				Log.InfoTag(2467865u, "MicroBlogFeatureReceiver.SetMicrofeedListPermissions: Contributor role does not have sufficient permissions, checking to see if Microfeed Contributor role exists...");
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,MicroBlogListFeature_ContributorRoleName", (string)null, web.Language);
				SPRoleDefinition val3 = null;
				foreach (SPRoleDefinition item in (SPBaseCollection)web.RoleDefinitions)
				{
					SPRoleDefinition val4 = item;
					if (string.Equals(val4.Name, localizedString))
					{
						Log.InfoTag(2467866u, "MicroBlogFeatureReceiver.SetMicrofeedListPermissions: Microfeed Contributor role exists.");
						val3 = val4;
						break;
					}
				}
				if (val3 == null)
				{
					Log.InfoTag(2467867u, "MicroBlogFeatureReceiver.SetMicrofeedListPermissions: Microfeed Contributor role does not exist so we have to create it...");
					val3 = new SPRoleDefinition();
					val3.BasePermissions = (SPBasePermissions)1856436900591L;
					val3.Name = localizedString;
					val3.Description = SPUtility.GetLocalizedString("$Resources:spscore,MicroBlogListFeature_ContributorRoleDescription", (string)null, web.Language);
					web.FirstUniqueRoleDefinitionWeb.RoleDefinitions.Add(val3);
					web.FirstUniqueRoleDefinitionWeb.Update();
					Log.InfoTag(2467868u, "MicroBlogFeatureReceiver.SetMicrofeedListPermissions: Microfeed Contributor role created and added to the web.");
				}
				val2 = web.FirstUniqueRoleDefinitionWeb.RoleDefinitions[val3.Name];
			}
			val.RoleDefinitionBindings.Add(val2);
			((SPSecurableObject)mbList).RoleAssignments.Add(val);
			mbList.Update();
			Log.InfoTag(2467869u, "MicroBlogFeatureReceiver.SetMicrofeedListPermissions: List permissions successfully set.");
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private void GrantCrossFarmApplicationPermissions(SPWeb web)
	{
		ULS.SendTraceTag(1577177u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.High, "MicroBlogFeatureReceiver.GrantCrossFarmApplicationPermissions: Begin granting application permissions");
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(web.Site);
			if (context != (SPServiceContext)null)
			{
				try
				{
					ULS.SendTraceTag(1577178u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.High, "MicroBlogFeatureReceiver.GrantCrossFarmApplicationPermissions: attempt to grant application permissions to {0}", SPS2SAppContext.InternalApplicationId);
					SPSocialAppPermission sPSocialAppPermission = SPSocialAppPermission.Create("http://sharepoint/social/microfeed", (SPAppPrincipalPermissionKind)4);
					SPSocialAppPermission[] permissions = new SPSocialAppPermission[1] { sPSocialAppPermission };
					SPAppPrincipal appPrincipal = SPS2SAppContext.GetAppPrincipal(web);
					SPSocialPermissionProvider.GrantPermission(web, null, appPrincipal, permissions);
					Log.InfoTag(2467870u, "MicroBlogFeatureReceiver.GrantCrossFarmApplicationPermissions: Successfully granted application permissions to {0}", new object[1] { SPS2SAppContext.InternalApplicationId });
					return;
				}
				catch (Exception ex)
				{
					string text = "MicroBlogFeatureReceiver.GrantCrossFarmApplicationPermissions: Attempted to grant permissions and failed: " + ex.ToString();
					ULS.SendTraceTag(1577179u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.High, text);
					Log.WarningTag(2467871u, text);
				}
			}
		}
		catch (Exception ex2)
		{
			string text2 = "MicroBlogFeatureReceiver.GrantCrossFarmApplicationPermissions: An unexpected but non-fatal exception occurred: " + ex2.ToString();
			ULS.SendTraceTag(1577180u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.High, text2);
			Log.WarningTag(2467872u, text2);
		}
		ULS.SendTraceTag(1577181u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.High, "MicroBlogFeatureReceiver.GrantCrossFarmApplicationPermissions: Configuration did not allow permissions to be granted. They must be granted later using the Add-SPSocialPermissions cmdlet.");
	}

	private void DeleteMBList(SPWeb web)
	{
		string text = web.Url.TrimEnd('/') + "/Lists/PublishedFeed";
		SPList list = web.GetList(text);
		if (list != null)
		{
			Log.InfoTag(2467875u, "FeatureDeactivating: MicroBlogFeatureReceiver About to Delete List [" + "PublishedFeed".ToString() + "], on Web = [" + web.Url.ToString() + "]");
			if (!list.AllowDeletion)
			{
				Log.InfoTag(2480025u, "MicroBlogFeatureReceiver.DeleteMBList: Setting AllowDeletion to true on List [" + "PublishedFeed".ToString() + "], on Web = [" + web.Url.ToString() + "]");
				list.AllowDeletion = true;
				list.Update();
			}
			list.Delete();
			Log.InfoTag(2467904u, "FeatureDeactivating: MicroBlogFeatureReceiver Deleted List [" + "PublishedFeed".ToString() + "], on Web = [" + web.Url.ToString() + "]");
			return;
		}
		throw new InvalidOperationException("MicroBlogFeatureReceiver Status: Error_PublishedFeedList_NotFound");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		Log.InfoTag(2467873u, "FeatureDeactivating: MicroBlogFeatureReceiver DeActivating My Site MicroBlog List Feature");
		try
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val == null)
			{
				object parent2 = properties.Feature.Parent;
				SPWeb val2 = (SPWeb)((parent2 is SPWeb) ? parent2 : null);
				if (val2 == null)
				{
					Log.InfoTag(2467874u, "FeatureDeactivating: MicroBlogFeatureReceiver could not resolve the scope of the activated feature to a web or a site.");
					throw new InvalidOperationException("MicroBlogFeatureReceiver: Web not found.");
				}
				DeleteMBList(val2);
				Log.InfoTag(2467905u, "FeatureDeactivating: MicroBlogFeatureReceiver My Site MicroBlog List Feature DeActivation on Web = [" + val2.Url.ToString() + "]");
			}
			else
			{
				Log.InfoTag(2467906u, "FeatureDeactivating: MicroBlogFeatureReceiver My Site MicroBlog List Feature DeActivation on Site = [" + val.Url.ToString() + "]");
			}
		}
		catch (Exception ex)
		{
			Log.InfoTag(2467907u, "FeatureDeactivating: MicroBlogFeatureReceiver Error: My Site MicroBlog List Feature DeActivation - Exception [" + ex.ToString() + "]");
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_00ff: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Log.InfoTag(2467908u, "FeatureUpgrading: MicroBlogFeatureReceiver...");
		if (properties == null)
		{
			Log.InfoTag(2467909u, "FeatureUpgrading: MicroBlogFeatureReceiver missing feature receiver properties.");
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			Log.InfoTag(2470994u, "FeatureUpgrading: MicroBlogFeatureReceiver could not resolve the web scope of the activated feature.");
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope", new object[0]));
		}
		if (upgradeActionName == null)
		{
			Log.InfoTag(2467910u, "FeatureUpgrading: MicroBlogFeatureReceiver missing upgrade action.");
			throw new ArgumentNullException("upgradeActionName");
		}
		if (upgradeActionName.Equals("UpdateImageAndPreventListDeletion", StringComparison.OrdinalIgnoreCase))
		{
			UpdateImageAndPreventListDeletion(val);
		}
		else if (string.Equals(upgradeActionName, "UpdateFeedListSchema", StringComparison.Ordinal))
		{
			try
			{
				if (val != null)
				{
					ElevateAndUpdateFeedListSchema(val);
				}
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2476123u, "Error in MySiteMicroBlog UpdateFeedListSchema", ex);
			}
		}
		else if (upgradeActionName.Equals("MakeMicrofeedListVisible", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				MakeMicrofeedListVisible(val);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(6914628u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, "FeatureUpgrading: MicroBlogFeatureReceiver MakeMicrofeedListVisible: Upgrade failed. Catching exception and skipping further upgrade attempts for this action. Exception: {0}", ((Exception)(object)ex3).Message);
			}
		}
		else if (upgradeActionName.Equals("LocalizeVisibleMicroFeedFieldDisplayNames", StringComparison.OrdinalIgnoreCase))
		{
			LocalizeVisibleMicroFeedFieldDisplayNames(val);
		}
		Log.InfoTag(2467912u, "FeatureUpgrading: MicroBlogFeatureReceiver complete");
	}

	public void ConvertToRestrictedList(SPList list)
	{
		if (!list.RestrictUserUpdates)
		{
			list.RestrictUserUpdates = true;
			list.Update();
			Log.InfoTag(2467913u, $"MicroBlogFeatureReceiver ConvertToRestrictedList List[Title:{list.Title} ID:{list.ID}] Complete");
		}
	}

	private SPList GetMicroBlogList(SPWeb web)
	{
		Log.InfoTag(6416022u, "FeatureUpgrading: MicroBlogFeatureReceiver GetMicroBlogList Started");
		string text = SPUrlUtility.CombineUrl(web.Url, "/Lists/PublishedFeed");
		SPList list = web.GetList(text);
		if (list == null)
		{
			Log.InfoTag(6416023u, "FeatureUpgrading: MicroBlogFeatureReceiver GetMicroBlogList Failed to get list object");
		}
		Log.InfoTag(6416024u, "FeatureUpgrading: MicroBlogFeatureReceiver GetMicroBlogList Ended");
		return list;
	}

	private void UnhideMicrofeedList(SPList mbList)
	{
		if (mbList == null)
		{
			ULS.SendTraceTag(6914629u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Medium, "FeatureUpgrading: MicroBlogFeatureReceiver UnhideMicrofeedList list returned as null for ({0})", mbList.ParentWeb.Url);
		}
		else if (!mbList.Hidden)
		{
			Log.InfoTag(6914630u, "FeatureUpgrading: MicroBlogFeatureReceiver UnhideMicrofeedList list already visible");
		}
		else
		{
			Log.InfoTag(6914631u, "FeatureUpgrading: MicroBlogFeatureReceiver UnhideMicrofeedList list exists but hidden, making it visible to search crawler and customer in site content UI");
			mbList.Hidden = false;
			mbList.Update();
		}
	}

	private void LocalizeVisibleMicroFeedFieldDisplayNames(SPWeb web)
	{
		//IL_00b2: Expected O, but got Unknown
		//IL_018b: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		try
		{
			Log.InfoTag(22553109u, "FeatureUpgrading: MicroBlogFeatureReceiver LocalizeVisibleMicroFeedFieldDisplayNames Started");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("PostAuthor", "$Resources:spscore,Microfeed_PostAuthor_FieldDisplayName;");
			dictionary.Add("RootPostOwnerID", "$Resources:spscore,Microfeed_RootPostOwnerID_FieldDisplayName;");
			dictionary.Add("RootPostUniqueID", "$Resources:spscore,Microfeed_RootPostUniqueID_FieldDisplayName;");
			dictionary.Add("ReferenceID", "$Resources:spscore,Microfeed_ReferenceID_FieldDisplayName;");
			dictionary.Add("PostSource", "$Resources:spscore,Microfeed_PostSource_FieldDisplayName;");
			dictionary.Add("MediaLinkDescription", "$Resources:spscore,Microfeed_MediaLinkDescription_FieldDisplayName;");
			SPList microBlogList = GetMicroBlogList(web);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				try
				{
					UpdateFieldDisplayName(microBlogList, item.Key, item.Value);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode != -2130575339 && ex2.ErrorCode != -2130575305)
					{
						continue;
					}
					Log.InfoTag(22553110u, "MicroBlogFeatureReceiver LocalizeVisibleMicroFeedFieldDisplayNames got Save Conflict and retrying once for ({0})", new object[1] { web.Url });
					SPSite val = new SPSite(web.Site.ID);
					try
					{
						SPWeb val2 = val.OpenWeb(web.ID);
						try
						{
							SPList microBlogList2 = GetMicroBlogList(val2);
							UpdateFieldDisplayName(microBlogList2, item.Key, item.Value);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			Log.InfoTag(22553111u, "FeatureUpgrading: MicroBlogFeatureReceiver LocalizeVisibleMicroFeedFieldDisplayNames Complete");
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(22553112u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, "FeatureUpgrading: MicroBlogFeatureReceiver LocalizeVisibleMicroFeedFieldDisplayNames: Upgrade failed. Catching exception and skipping further upgrade attempts for this action. Exception: {0}", ((Exception)(object)ex4).Message);
		}
	}

	private void MakeMicrofeedListVisible(SPWeb web)
	{
		//IL_002a: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		Log.InfoTag(6914632u, "FeatureUpgrading: MicroBlogFeatureReceiver MakeListVisible Started");
		try
		{
			SPList microBlogList = GetMicroBlogList(web);
			UnhideMicrofeedList(microBlogList);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode == -2130575339 || ex2.ErrorCode == -2130575305)
			{
				Log.InfoTag(6914633u, "MicroBlogFeatureReceiver MakeListVisible got Save Conflict and retrying once for ({0})", new object[1] { web.Url });
				SPSite val = new SPSite(web.Site.ID);
				try
				{
					SPWeb val2 = val.OpenWeb(web.ID);
					try
					{
						SPList microBlogList2 = GetMicroBlogList(val2);
						UnhideMicrofeedList(microBlogList2);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		Log.InfoTag(6914634u, "FeatureUpgrading: MicroBlogFeatureReceiver MakeListVisible Complete");
	}

	private void UpdateImageAndPreventListDeletion(SPWeb web)
	{
		//IL_00bd: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		Log.InfoTag(2470995u, "FeatureUpgrading: MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion Started");
		try
		{
			string text = SPUrlUtility.CombineUrl(web.Url, "/Lists/PublishedFeed");
			SPList list = web.GetList(text);
			if (list != null)
			{
				Log.InfoTag(2470996u, "FeatureUpgrading: MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion BEGIN Update image and prevent deletion of list [" + "PublishedFeed".ToString() + "], on Web = [" + web.Url.ToString() + "]");
				try
				{
					list.ImageUrl = "/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/images/itgen.png");
					list.AllowDeletion = false;
					list.Update();
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode != -2130575339 && ex2.ErrorCode != -2130575305)
					{
						throw;
					}
					Log.InfoTag(2470997u, "MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion got Save Conflict and retrying once for ({0})", new object[1] { web.Url });
					SPSite val = new SPSite(web.Site.ID);
					try
					{
						SPWeb val2 = val.OpenWeb(web.ID);
						try
						{
							list = web.GetList(text);
							list.ImageUrl = "/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/images/itgen.png");
							list.AllowDeletion = false;
							list.Update();
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				Log.InfoTag(2470998u, "FeatureUpgrading: MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion END Update image and prevent deletion of list [" + "PublishedFeed".ToString() + "], on Web = [" + web.Url.ToString() + "]");
			}
			else
			{
				Log.InfoTag(2470999u, "FeatureUpgrading: MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion: Upgrade failed. List could not be found for ({0}).", new object[1] { web.Url });
			}
		}
		catch (Exception ex3)
		{
			Log.InfoTag(2471000u, "FeatureUpgrading: MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion: Upgrade failed. Catching exception and skipping further upgrade attempts for this action. Exception [" + ex3.ToString() + "]");
		}
		Log.InfoTag(2471001u, "FeatureUpgrading: MicroBlogFeatureReceiver UpdateImageAndPreventListDeletion Complete");
	}

	public void UpdatePrivateFolderACL(SPWeb web, SPList mbList)
	{
		Log.InfoTag(2467923u, "MicroBlogFeatureReceiver.UpdatePrivateFolderACL: ...");
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			Log.InfoTag(2467924u, "MicroBlogFeatureReceiver.UpdatePrivateFolderACL: Updating PrivateFolder Permissions...");
			SPListItemCollection val = SPMicrofeedStore.QueryForPrivateFolderItems(mbList);
			if (((SPBaseCollection)val).Count != 1)
			{
				throw new InvalidOperationException("MicroBlogFeatureReceiver.UpdatePrivateFolderACL: Status: PrivateFolder selection error");
			}
			SPListItem privateFolder = val[0];
			SPMicrofeedStore.UpdatePrivateFolderPermissions(web, privateFolder);
		}
		catch (Exception ex)
		{
			Log.InfoTag(2467933u, "MicroBlogFeatureReceiver.UpdatePrivateFolderACL: failed - Exception [" + ex.ToString() + "]");
			throw;
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		Log.InfoTag(2467934u, "MicroBlogFeatureReceiver.UpdatePrivateFolderACL: Complete");
	}

	private void ElevateAndUpdateFeedListSchema(SPWeb webNonElevated)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		if (webNonElevated == null)
		{
			Log.InfoTag(2476124u, "FeatureUpgrading: UpdateFeedListSchema unable to aquire web from feature receiver properties.");
			return;
		}
		string listURL = webNonElevated.Url.TrimEnd('/') + "/Lists/PublishedFeed";
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(listURL);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					SPList list = val2.GetList(listURL);
					if (list == null)
					{
						Log.InfoTag(2476125u, "FeatureUpgrading: MicroBlogFeatureReceiver UpgradeMicroBlogSchemaForMediaFields unable to aquire elevated list.");
						throw new InvalidOperationException("FeatureUpgrading: MicroBlogFeatureReceiver UpgradeMicroBlogSchemaForMediaFields : Error_PublishedFeedList_NotFound");
					}
					UpdateFeedListSchema(val2, list);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private static void UpdateFeedListSchema(SPWeb web, SPList microfeedList)
	{
		//IL_0203: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		if (web == null)
		{
			return;
		}
		if (web.Site != null && web.Site.Features != null && web.Site.Features[Microsoft.SharePoint.Taxonomy.FeatureIds.Taxonomy] == null)
		{
			web.Site.Features.Add(Microsoft.SharePoint.Taxonomy.FeatureIds.Taxonomy, true);
		}
		if (microfeedList == null)
		{
			return;
		}
		SPContentType val = null;
		foreach (SPContentType item in (SPBaseCollection)microfeedList.ContentTypes)
		{
			SPContentType val2 = item;
			SPContentTypeId id = val2.Id;
			if (((SPContentTypeId)(ref id)).Parent == MicrofeedBase_ContentTypeId)
			{
				val = val2;
				break;
			}
		}
		if (val != null)
		{
			try
			{
				if (val.FieldLinks[SearchTags1FieldGuid] != null)
				{
					val.FieldLinks.Delete(SearchTags1FieldGuid);
				}
				if (val.FieldLinks[SearchTags2FieldGuid] != null)
				{
					val.FieldLinks.Delete(SearchTags2FieldGuid);
				}
				if (val.FieldLinks[SearchTags3FieldGuid] != null)
				{
					val.FieldLinks.Delete(SearchTags3FieldGuid);
				}
				TaxonomyField taxonomyField = null;
				if (!web.AvailableFields.Contains(MBUtilities.HashTagsFieldGuid))
				{
					web.Fields.AddFieldAsXml(CreateFieldXml("HashTags", "Some description", HashTagsFieldInternalName, HashTagsFieldInternalName, MBUtilities.HashTagsFieldGuid.ToString(), "TaxonomyFieldTypeMulti"));
					taxonomyField = web.Fields.GetFieldByInternalName(HashTagsFieldInternalName) as TaxonomyField;
					taxonomyField.TermSetId = HashTagsTermSetId;
					((SPFieldLookup)taxonomyField).AllowMultipleValues = true;
					((SPField)taxonomyField).ShowInDisplayForm = true;
					((SPField)taxonomyField).ShowInNewForm = false;
					((SPField)taxonomyField).ShowInEditForm = false;
					((SPField)taxonomyField).Update();
				}
				else
				{
					taxonomyField = web.AvailableFields.GetFieldByInternalName(HashTagsFieldInternalName) as TaxonomyField;
				}
				if (val.FieldLinks[MBUtilities.HashTagsFieldGuid] == null && taxonomyField != null)
				{
					SPFieldLink val3 = new SPFieldLink((SPField)(object)taxonomyField);
					val.FieldLinks.Add(val3);
				}
				val.Update();
				return;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2476126u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, "UpdataFeedListSchema: could not add HashTagsField to Microfeed content type. Exception: {0} {1}", ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
				return;
			}
		}
		ULS.SendTraceTag(2476127u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, "UpdataFeedListSchema: could not find microfeed content type.");
	}

	private static void UpdateFieldDisplayName(SPList list, string fieldStaticName, string newDisplayName)
	{
		try
		{
			SPField val = list.Fields.TryGetFieldByStaticName(fieldStaticName);
			if (val != null)
			{
				val.Title = newDisplayName;
				val.PushChangesToLists = true;
				val.Update();
			}
			else
			{
				ULS.SendTraceTag(22553113u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, "UpdateFieldDisplayName: could not find field {0}.", fieldStaticName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22553114u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, "UpdateFieldDisplayName: could not add update DisplayName for field {0}. Exception: {1} {2}", fieldStaticName, ex.Message, ex.StackTrace);
			throw;
		}
	}

	private static string CreateFieldXml(string displayName, string description, string staticName, string internalName, string fieldGuid, string type)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("StaticName", staticName);
		xmlElement.SetAttribute("Name", internalName);
		xmlElement.SetAttribute("ID", fieldGuid);
		xmlElement.SetAttribute("Description", description);
		return xmlElement.OuterXml;
	}
}
