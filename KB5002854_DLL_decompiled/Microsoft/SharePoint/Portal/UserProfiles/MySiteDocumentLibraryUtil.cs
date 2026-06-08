using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal static class MySiteDocumentLibraryUtil
{
	internal const int MySiteDocumentLibraryListTemplateID = 700;

	internal const string MySiteDocumentLibraryListUrl = "Documents";

	internal const string MySiteDocumentsAllViewBaseViewID = "51";

	internal const string MySiteDocumentsSharedWithMeViewBaseViewID = "54";

	internal const string MySiteFoldersSharedWithMeViewBaseViewID = "55";

	internal const string MySiteGroupDocumentsViewBaseViewID = "56";

	internal const string MySiteDocumentsSharedWithGroupViewBaseViewID = "57";

	internal const string AllItemsASPX = "/Forms/All.aspx";

	internal const string OneDriveNextASPX = "/onedrive.aspx";

	private const string ODBNewUXOffPropertyName = "ODBNewUXOff";

	internal static readonly Guid DisableDefaultDocLibAccessKillSwitch = new Guid("7487E00A-56B5-4E82-8933-4104A487992E");

	private static SPLog s_log;

	internal static string MySiteDocumentLibraryListDefaultViewUrl
	{
		get
		{
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Expected O, but got Unknown
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Invalid comparison between Unknown and I4
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			string text = null;
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteDocumentLibraryListDefaultViewUrl", TaggingUtilities.ReserveTag(8235170u), TaggingUtilities.ReserveTag(8235171u), TaggingUtilities.ReserveTag(8235200u), (SPLogType)0);
			bool flag = false;
			try
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNext) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNextRedirect) && SPUtility.IsCompatibilityLevel15Up)
				{
					bool flag2 = false;
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNextSettings))
					{
						HttpCookie httpCookie = null;
						HttpContext current = HttpContext.Current;
						if (current != null)
						{
							httpCookie = current.Request.Cookies["odbn"];
						}
						if (httpCookie != null)
						{
							flag2 = httpCookie.Value == "0";
							ULS.SendTraceTag(8235201u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Found odbn cookie vith value {0}.", httpCookie.Value);
						}
						else
						{
							flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNextOptIn);
							if (!SPFarm.IsSPO && (int)SPFarm.Local.OneDriveUserExperienceVersion == 1)
							{
								flag2 = true;
								ULS.SendTraceTag(20046592u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "OneDriveUserExperienceVersion farm setting is set to '{0}' so odbNewUXOff will be set to {1}", ((object)SPFarm.Local.OneDriveUserExperienceVersion).ToString(), flag2);
							}
							else
							{
								SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
								if (siteSubscription != null)
								{
									SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
									if (settings != null)
									{
										bool flag3 = false;
										if (settings.TryGetProperty("ODBNewUXOff", ref flag3))
										{
											flag2 = flag3;
											ULS.SendTraceTag(8235202u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Found {0} site subscription property with value {1}.", "ODBNewUXOff", flag2);
										}
									}
								}
							}
							if (current != null)
							{
								httpCookie = new HttpCookie("odbn", flag2 ? "0" : "1");
								httpCookie.HttpOnly = true;
								if (current.Request.IsSecureConnection)
								{
									httpCookie.Secure = true;
								}
								httpCookie.Expires = DateTime.Now.AddDays(1.0);
								current.Response.Cookies.Add(httpCookie);
							}
						}
					}
					if (!flag2 || (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && (SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser || SPContext.Current.Web.CurrentUser.IsEmailAuthenticationGuestUser)))
					{
						text = SPUtility.ContextLayoutsFolder + "/onedrive.aspx";
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNextBreakAppCache))
						{
							text += "?m=0";
						}
						ULS.SendTraceTag(8235203u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Returning ODB Next view.");
						SPUserEngagement.WriteLog("ODBNextDefaultView", (Dictionary<string, object>)null);
					}
					else
					{
						SPUserEngagement.WriteLog("ODBNextDefaultViewOptOut", (Dictionary<string, object>)null);
					}
				}
			}
			catch (Exception ex)
			{
				flag = true;
				sPReliabilityMonitor.UnexpectedFailure(ex);
				ULS.SendExceptionTag(8235204u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ex);
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.BlockOdbAccessSetting) && !SPKillSwitch.IsActivated(DisableDefaultDocLibAccessKillSwitch, "11/06/2017", "MySiteDocumentLibraryUtil disable default doc lib access") && SPContext.Current != null)
			{
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				UserProfile userProfile = null;
				SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (profileLoader != null)
					{
						userProfile = profileLoader.GetUserProfile();
					}
					else
					{
						ULS.SendTraceTag(33629265u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Unable to get ProfileLoader");
					}
				}
				catch (UnauthorizedAccessException ex2)
				{
					ULS.SendTraceTag(33629266u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Suppressing UnauthorizedAccessException while trying to get user profile. My site links will not be initialized and operation will continue. Exception: {0}", ex2.ToString());
					throw;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				if (userProfile != null && userProfile.IsDefaultDocumentLibraryBlocked)
				{
					ULS.SendTraceTag(33629267u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Setting defaultViewUrl to null, since the user does not have ODB access");
					text = null;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "Documents/Forms/All.aspx";
				ULS.SendTraceTag(8235205u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Returning ODB classic view.");
				SPUserEngagement.WriteLog("ODBClassicDefaultView", (Dictionary<string, object>)null);
			}
			if (!flag)
			{
				sPReliabilityMonitor.Success();
			}
			return text;
		}
	}

	private static SPLog Log
	{
		get
		{
			if (s_log == null)
			{
				s_log = SPLog.GetInstance(typeof(MySiteDocumentLibraryUtil));
			}
			return s_log;
		}
	}

	internal static string GetOneDriveNextRelativeUrl()
	{
		string text = SPUtility.ContextLayoutsFolder + "/onedrive.aspx";
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNextBreakAppCache))
		{
			text += "?m=0";
		}
		return text;
	}

	internal static bool IsOneDriveNextUrl(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			return url.EndsWith(GetOneDriveNextRelativeUrl(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static SPList GetMySiteDocumentLibrary(SPWeb web, bool fetchMetadata = true)
	{
		return GetListFromGuidStoredInWebProperties(web, "c_MySiteMyDocumentsListId", fetchMetadata);
	}

	internal static string GetMySiteDocumentLibraryFullUrl(SPWeb web, bool skip15CompatibilityCheck = false)
	{
		string result = null;
		if (web != null && (skip15CompatibilityCheck || web.Site.CompatibilityLevel >= 15))
		{
			result = web.Site.MakeFullUrl(MySiteDocumentLibraryListDefaultViewUrl);
		}
		return result;
	}

	internal static string GetMySiteDocumentLibraryByWebUrlOnly(string webFullUrl)
	{
		string result = null;
		if (webFullUrl != null)
		{
			result = SPUrlUtility.CombineUrl(webFullUrl, MySiteDocumentLibraryListDefaultViewUrl);
		}
		return result;
	}

	internal static string GetGlobalMySiteDocumentLibraryFullUrl(UserProfile profile, SPWeb web, bool skip15CompatibilityCheck = false)
	{
		if (profile.IsPersonalSiteHybridRemote)
		{
			return MySiteUtil.GetGlobalMySiteUrlForPage(profile, "AllDocuments");
		}
		return GetMySiteDocumentLibraryFullUrl(web, skip15CompatibilityCheck);
	}

	internal static string GetMySiteDocumentLibraryListUrl(SPWeb web, bool skip15CompatibilityCheck = false)
	{
		string result = null;
		if (web != null && (skip15CompatibilityCheck || web.Site.CompatibilityLevel >= 15))
		{
			result = web.Site.MakeFullUrl("Documents");
		}
		return result;
	}

	internal static SPView GetSharedWithMeView(SPList myDocLib)
	{
		return myDocLib.Views.GetViewByBaseViewId("54");
	}

	private static object GetSPObjectFromUrl(SPWeb web, string url, bool bDisposeWeb)
	{
		object obj;
		try
		{
			obj = web.GetObject(SPUrlUtility.CombineUrl(web.Url, url));
		}
		catch
		{
			obj = null;
		}
		if (obj == null)
		{
			SPWeb val = web.Site.OpenWeb(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, url));
			if (val.Exists)
			{
				obj = val;
				if (bDisposeWeb)
				{
					val.Dispose();
				}
			}
		}
		return obj;
	}

	internal static string GetUniqueLibraryUrl(SPWeb web, string desiredUrl)
	{
		string text = desiredUrl.ToUpperInvariant();
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,My_Files", (string)null, web.Language);
		object obj = GetSPObjectFromUrl(web, text, bDisposeWeb: false);
		if (obj == null)
		{
			obj = web.Lists.TryGetList(localizedString);
		}
		object obj2 = obj;
		int num = 1;
		checked
		{
			while (obj2 != null)
			{
				num++;
				text = desiredUrl + num.ToString(CultureInfo.InvariantCulture);
				obj2 = GetSPObjectFromUrl(web, text, bDisposeWeb: true);
			}
			if (obj != null)
			{
				SPFolder val = (SPFolder)((obj is SPFolder) ? obj : null);
				if (val != null)
				{
					val.MoveTo(text);
					val.Update();
					Log.InfoTag(2930574u, "Repath folder 'documents' to " + text);
				}
				else
				{
					SPFile val2 = (SPFile)((obj is SPFile) ? obj : null);
					if (val2 != null)
					{
						val2.MoveTo(text);
						val2.Update();
						Log.InfoTag(2930575u, "Repath file 'documents' to " + text);
					}
					else
					{
						SPWeb val3 = (SPWeb)((obj is SPWeb) ? obj : null);
						if (val3 != null)
						{
							val3.ServerRelativeUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, text);
							val3.Title = text;
							val3.Update();
							val3.Dispose();
							Log.InfoTag(2930576u, "Repath sub web 'documents' to " + text);
						}
					}
				}
			}
			SPList val4 = null;
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			num = 1;
			bool flag = true;
			try
			{
				while (num <= ((SPBaseCollection)web.Lists).Count)
				{
					val4 = web.Lists.TryGetList(localizedString);
					if (val4 != null)
					{
						if (flag)
						{
							SPUtility.SetThreadCulture(web);
							flag = false;
						}
						num++;
						val4.Title = localizedString + num.ToString(CultureInfo.InvariantCulture);
						val4.Update();
						Log.InfoTag(2941974u, "Repath file 'documents' to " + val4.Title);
					}
					if (val4 == null)
					{
						break;
					}
				}
			}
			catch
			{
				Log.InfoTag(2941975u, "failed to Repath file 'documents'");
			}
			finally
			{
				SPUtility.SetThreadCulture(currentCulture, currentUICulture);
			}
			return desiredUrl;
		}
	}

	internal static string GetAllUsersLoginName(SPWeb web)
	{
		return UserProfileGlobal.GetAllUsersLoginName(web);
	}

	internal static void SetDocLibVersioning(SPList list, bool throwOnError)
	{
		Log.InfoTag(4057302u, "SetDocLibVersioning Start");
		if (list != null)
		{
			try
			{
				if (!list.EnableVersioning)
				{
					list.EnableVersioning = true;
					list.MajorVersionLimit = 500;
					list.Update();
					string text = string.Format(CultureInfo.InvariantCulture, "SetDocLibVersioning: Updated doclib {0} with version enabled and major version limit = {1}.", new object[2] { list.ID, 500 });
					Log.InfoTag(5837977u, text);
					ULS.SendTraceTag(7366234u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, text);
				}
				else
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "SetDocLibVersioning: Doclib {0} has already versioning enabled; major version limit not changed.", new object[1] { list.ID });
					Log.InfoTag(5837978u, text2);
					ULS.SendTraceTag(7366235u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, text2);
				}
			}
			catch (Exception ex)
			{
				string text3 = string.Concat("MySiteDocLib:MySiteDocumentLibraryUtil.SetDocLibVersioning: Exception occured while trying to enable and set the version of this Document Library: ", list.ID, ", error: ", ex.Message);
				Log.WarningTag(4057303u, text3);
				ULS.SendExceptionTag(7366236u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ex, text3);
				if (throwOnError)
				{
					throw;
				}
			}
		}
		Log.InfoTag(4057304u, "SetDocLibVersioning End");
	}

	internal static void ResetListPermissions(SPList list, bool allowGuestAccess)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Invalid comparison between Unknown and I4
		Log.InfoTag(2468051u, "ResetListPermissions Start");
		if (list != null)
		{
			if (!((SPSecurableObject)list).HasUniqueRoleAssignments)
			{
				try
				{
					((SPSecurableObject)list).BreakRoleInheritance(true);
					string output = string.Format(CultureInfo.InvariantCulture, "[ResetListPermissions] SUCCESS to call list.BreakRoleInheritance(true) for list [{0}]", new object[1] { list.Title });
					ULS.SendTraceTag(20817824u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, output);
				}
				catch (Exception ex)
				{
					string output2 = string.Format(CultureInfo.InvariantCulture, "[ResetListPermissions] Failed to call list.BreakRoleInheritance(true)  for list [{0}]!  Exception [{1}]", new object[2]
					{
						list.Title,
						ex.ToString()
					});
					ULS.SendTraceTag(20817825u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, output2);
					throw;
				}
			}
			try
			{
				SPRoleDefinition byType = list.ParentWeb.RoleDefinitions.GetByType((SPRoleType)5);
				string allUsersLoginName = GetAllUsersLoginName(list.ParentWeb);
				SPRoleAssignment val = new SPRoleAssignment(allUsersLoginName, (string)null, (string)null, (string)null);
				val.RoleDefinitionBindings.Add(byType);
				((SPSecurableObject)list).RoleAssignments.Add(val);
			}
			catch (Exception ex2)
			{
				Log.WarningTag(2468052u, "ResetListPermissions: Failed to add temporary role assignment; permissions on library may be incorrect [SPWeb Url=" + list.ParentWeb.Url + "] Exception: " + ex2);
			}
			Log.InfoTag(2468053u, "ResetListPermissions: Reset and then break role inheritance to copy role assignments from web");
			((SPSecurableObject)list).ResetRoleInheritance();
			try
			{
				((SPSecurableObject)list).BreakRoleInheritance(true);
				string output3 = string.Format(CultureInfo.InvariantCulture, "[ResetListPermissions] SUCCESS to call list.BreakRoleInheritance(true) for list [{0}]", new object[1] { list.Title });
				ULS.SendTraceTag(20817826u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, output3);
			}
			catch (Exception ex3)
			{
				string output4 = string.Format(CultureInfo.InvariantCulture, "[ResetListPermissions] FAILED to call list.BreakRoleInheritance(true)  for list [{0}]!  Exception [{1}]", new object[2]
				{
					list.Title,
					ex3.ToString()
				});
				ULS.SendTraceTag(20817827u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, output4);
				throw;
			}
			SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)list).RoleAssignments;
			if (allowGuestAccess)
			{
				foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
				{
					SPRoleAssignment val2 = item;
					SPRoleDefinitionBindingCollection roleDefinitionBindings = val2.RoleDefinitionBindings;
					List<SPRoleDefinition> list2 = new List<SPRoleDefinition>();
					foreach (SPRoleDefinition item2 in (SPBaseCollection)roleDefinitionBindings)
					{
						SPRoleDefinition val3 = item2;
						if ((int)val3.Type != 1)
						{
							list2.Add(val3);
						}
						else
						{
							Log.InfoTag(2468054u, "ResetListPermissions: Not removing " + val2.Member.LoginName + " with Guest role");
						}
					}
					foreach (SPRoleDefinition item3 in list2)
					{
						Log.InfoTag(2468055u, "ResetListPermissions: Remove " + item3.Name + " permissions from " + val2.Member.LoginName);
						roleDefinitionBindings.Remove(item3);
					}
					val2.Update();
				}
			}
			else
			{
				Log.InfoTag(2468056u, "ResetListPermissions: Removing all role assignments");
				while (((SPBaseCollection)roleAssignments).Count > 0)
				{
					roleAssignments.Remove(0);
				}
			}
		}
		Log.InfoTag(2468057u, "ResetListPermissions End");
	}

	internal static SPList GetListFromGuidStoredInWebProperties(SPWeb web, string propertyName, bool fetchMetadata = true)
	{
		SPList result = null;
		if (web.AllProperties.ContainsKey(propertyName))
		{
			try
			{
				Guid guid = new Guid(web.AllProperties[propertyName].ToString());
				result = web.Lists.GetList(guid, fetchMetadata);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680973u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.GetListFromGuidStoredInWebProperties:Exception", ex.ToString());
			}
		}
		return result;
	}

	internal static void AddSharedWithMeViewWebPart(SPList myDocLib)
	{
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		Log.InfoTag(2468058u, "AddSharedWithMeViewWebPart Start");
		ReplaceListViewWebPart(myDocLib, "54");
		Log.InfoTag(2468059u, "AddSharedWithMeViewWebPart End");
	}

	private static void ReplaceListViewWebPart(SPList myDocLib, string baseViewId)
	{
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		if (string.IsNullOrEmpty(baseViewId))
		{
			throw new ArgumentNullException("baseViewId", "string argument cannot be null or empty.");
		}
		SPView viewByBaseViewId = myDocLib.Views.GetViewByBaseViewId(baseViewId);
		if (viewByBaseViewId == null)
		{
			ULS.SendTraceTag(1881287u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Document Library view ID# " + baseViewId + " not found");
			throw new InvalidOperationException("Document Library view ID# " + baseViewId + " not found");
		}
		SPFile file = myDocLib.ParentWeb.GetFile(viewByBaseViewId.Url);
		if (file == null)
		{
			ULS.SendTraceTag(1881288u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Document Library view file for view ID# " + baseViewId + " not found");
			throw new InvalidOperationException("Document Library view file for view ID# " + baseViewId + " not found");
		}
		if (file.Exists)
		{
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					List<WebPart> list = new List<WebPart>();
					List<WebPart> list2 = new List<WebPart>();
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						WebPart val = (WebPart)(object)((item is WebPart) ? item : null);
						if (baseViewId == "54" && val is SharedWithMeViewWebPart)
						{
							list2.Add(val);
						}
						else if (val is XsltListViewWebPart)
						{
							list.Add(val);
						}
					}
					if (list.Count <= 0)
					{
						throw new InvalidOperationException("Original XSLT List View Web Part not found");
					}
					ULS.SendTraceTag(1050496u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "Adding new web part");
					foreach (WebPart item2 in list)
					{
						if (!((WebPart)(object)item2).IsClosed)
						{
							Log.InfoTag(2468060u, "ReplaceListViewWebPart: Close " + ((Control)(object)item2).ID);
							limitedWebPartManager.CloseWebPart((WebPart)(object)item2);
							limitedWebPartManager.SaveChanges((WebPart)(object)item2);
						}
					}
					if (list2.Count <= 0)
					{
						Log.InfoTag(2468061u, "ReplaceListViewWebPart: Add web part for view " + viewByBaseViewId.Title);
						WebPart val2 = null;
						if (baseViewId == "54")
						{
							val2 = (WebPart)(object)new SharedWithMeViewWebPart();
						}
						if (val2 != null)
						{
							((Part)(object)val2).Title = ((Part)(object)list[0]).Title;
							val2.ZoneID = list[0].ZoneID;
							((WebPart)(object)val2).TitleUrl = viewByBaseViewId.Url;
							limitedWebPartManager.AddWebPart((WebPart)(object)val2, val2.ZoneID, 0);
						}
						else
						{
							Log.InfoTag(2468062u, "ReplaceListViewWebPart: Invalid base view ID specified: " + baseViewId);
						}
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1881289u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibrary:ReplaceListViewWebPart:Exception", ex.ToString());
				throw;
			}
		}
		Log.InfoTag(2468063u, "ReplaceListViewWebPart End");
	}

	internal static void AddMyDocumentsHomePageWebPart(SPWeb web)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		SPFile file = web.GetFile("Default.aspx");
		if (!file.Exists)
		{
			return;
		}
		Log.InfoTag(2468067u, "AddMyDocumentsHomePageWebPart - ENTER");
		try
		{
			SPList mySiteDocumentLibrary = GetMySiteDocumentLibrary(web);
			if (mySiteDocumentLibrary != null)
			{
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				foreach (SPList item in (SPBaseCollection)web.Lists)
				{
					SPList val = item;
					if (val.RootFolder.Url.Equals("Shared Documents", StringComparison.OrdinalIgnoreCase))
					{
						guid = val.ID;
					}
					else if (val.RootFolder.Url.Equals("Personal Documents", StringComparison.OrdinalIgnoreCase))
					{
						guid2 = val.ID;
					}
					if (guid != Guid.Empty && guid2 != Guid.Empty)
					{
						break;
					}
				}
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					List<WebPart> list = new List<WebPart>();
					foreach (WebPart item2 in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						XsltListViewWebPart val2 = (XsltListViewWebPart)(object)((item2 is XsltListViewWebPart) ? item2 : null);
						if (val2 != null && (((DataFormWebPart)val2).ListId.Equals(guid) || ((DataFormWebPart)val2).ListId.Equals(guid2) || ((DataFormWebPart)val2).ListId.Equals(mySiteDocumentLibrary.ID)))
						{
							Log.DebugTag(2469888u, "AddMyDocumentsHomePageWebPart - Removing web part: " + ((Part)(object)val2).Title + " (" + ((object)val2).GetType().ToString() + ")");
							list.Add(item2);
						}
					}
					foreach (WebPart item3 in list)
					{
						limitedWebPartManager.DeleteWebPart(item3);
					}
					Log.DebugTag(2469889u, "AddMyDocumentsHomePageWebPart - Adding My Documents web part to default.aspx");
					limitedWebPartManager.AddWebPart((WebPart)(object)SPWebPartManager.CreateWebPartFromList(mySiteDocumentLibrary), "MiddleLeftZone", 1);
					mySiteDocumentLibrary.RootFolder.Update();
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680974u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.AddMyDocumentsHomePageWebPart:Exception", ex.ToString());
			throw;
		}
		Log.InfoTag(2469890u, "AddMyDocumentsHomePageWebPart - EXIT");
	}

	internal static void RemoveGroupDocumentViews(SPList list)
	{
		if (list == null)
		{
			return;
		}
		Log.InfoTag(7131525u, "RemoveGroupDocumentsViews Start");
		checked
		{
			try
			{
				SPViewCollection views = list.Views;
				int count = ((SPBaseCollection)views).Count;
				int num = 0;
				for (int num2 = count - 1; num2 >= 0; num2--)
				{
					SPView val = views[num2];
					if (val.BaseViewID == "56" || val.BaseViewID == "57")
					{
						views.Delete(val.ID);
						if (++num == 2)
						{
							break;
						}
					}
				}
				if (num > 0)
				{
					list.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7131526u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "Exception in MySiteDocumentLibraryUtil.RemoveGroupDocumentsViews:{0}", ex.ToString());
			}
			Log.InfoTag(7131527u, "RemoveGroupDocumentsViews End");
		}
	}

	internal static void RemvoeSharedWithMeView(SPList myDocLib)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		Log.InfoTag(2469891u, "RemvoeSharedWithMeView Start");
		try
		{
			foreach (SPView item in (SPBaseCollection)myDocLib.Views)
			{
				SPView val = item;
				if (val.BaseViewID == "54")
				{
					val.Hidden = true;
					val.Update();
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2408540u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.RemvoeSharedWithMeView:Exception", ex.ToString());
			throw;
		}
		Log.InfoTag(2469892u, "RemvoeSharedWithMeView End");
	}

	internal static void EnsureSharedWithEveryoneFolder(SPList myDocLib)
	{
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		Log.InfoTag(2469893u, "EnsureSharedWithEveryoneFolder Start");
		SPWeb parentWeb = myDocLib.ParentWeb;
		SPRoleDefinition val = null;
		try
		{
			SPListItem val2 = null;
			try
			{
				val = SPDocumentSharingManager.GetRoleDefinitionFromWeb(parentWeb, (Role)2);
				if (val != null)
				{
					string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithEveryoneFolderName", (string)null, parentWeb.Language);
					val2 = myDocLib.AddItem(myDocLib.RootFolder.Url, (SPFileSystemObjectType)1, localizedString);
					SPUser owner = parentWeb.Site.Owner;
					if (owner != null)
					{
						((SPItem)val2)["Author"] = ((SPMember)owner).ID;
						((SPItem)val2)["Editor"] = ((SPMember)owner).ID;
					}
					((SPItem)val2).Update();
					Log.DebugTag(2469894u, "EnsureSharedWithEveryoneFolder - folder created.");
				}
				else
				{
					Log.InfoTag(2469895u, "EnsureSharedWithEveryoneFolder - the View role was not found for this SPWeb. Folder not created.");
				}
			}
			catch (Exception ex)
			{
				Log.WarningTag(2469896u, "EnsureSharedWithEveryoneFolder - unable to create folder [SPWeb Url=" + parentWeb.Url + "] Exception: " + ex);
				val2 = null;
			}
			if (val2 != null)
			{
				if (!((SPSecurableObject)val2).HasUniqueRoleAssignments)
				{
					((SPSecurableObject)val2).BreakRoleInheritance(true);
					Log.DebugTag(2469897u, "EnsureSharedWithEveryoneFolder - folder role inheritance broken.");
				}
				GrantEveryonePermissions((SPSecurableObject)(object)val2, val, parentWeb);
				Log.DebugTag(2469898u, "EnsureSharedWithEveryoneFolder - folder role assignments updated.");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2359835u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.EnsureSharedWithEveryoneFolder:Exception", ex2.ToString());
			throw;
		}
		Log.InfoTag(2469899u, "EnsureSharedWithEveryoneFolder End");
	}

	internal static void SetMySiteDocumentLibraryToDeletedIfNeeded(SPList myDocLib, UserProfile profile)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Invalid comparison between Unknown and I4
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.BlockOdbAccessSetting);
		if (!flag)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("MySiteDocumentLibraryUtil.SetMySiteDocumentLibraryToDeletedIfNeeded Monitor");
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteDocumentLibraryUtil.SetMySiteDocumentLibraryToDeletedIfNeeded", TaggingUtilities.ReserveTag(33629268u), TaggingUtilities.ReserveTag(33629269u), TaggingUtilities.ReserveTag(33629270u), (SPLogType)0);
			UserProfile userProfile = profile;
			if (SPKillSwitch.IsActivated(DisableDefaultDocLibAccessKillSwitch, "11/06/2017", "MySiteDocumentLibraryUtil disable default doc lib access") || myDocLib == null)
			{
				string text = $"SetMySiteDocumentLibraryToDeletedIfNeeded: Not setting to deleted. flight:{flag.ToString()}, myDocLib:{myDocLib == null}";
				ULS.SendTraceTag(33629271u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, text);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(33629272u), text);
				return;
			}
			Log.InfoTag(33629273u, "SetMySiteDocumentLibraryToDeletedIfNeeded Start");
			bool flag2 = false;
			if (userProfile == null)
			{
				if (UserProfileManager.IsAvailable(SPServiceContext.Current))
				{
					UserProfile userProfile2 = ProfileLoader.GetProfileLoader().GetUserProfile();
					if (userProfile2 == null)
					{
						string text2 = "SetMySiteDocumentLibraryToDeletedIfNeeded: Unable to get UserProfile object for the current user";
						ULS.SendTraceTag(33629274u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, text2);
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(33629275u), text2);
						return;
					}
					userProfile = userProfile2;
				}
				else
				{
					ULS.SendTraceTag(33629276u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "SetMySiteDocumentLibraryToDeletedIfNeeded: User Profile Manager is not available");
				}
			}
			if (userProfile != null)
			{
				flag2 = userProfile.IsDefaultDocumentLibraryBlocked;
			}
			try
			{
				if (flag2 && myDocLib.ParentWeb.WebTemplateId == 21 && (int)myDocLib.BaseTemplate == 700 && !SPKillSwitch.IsActivated(DisableDefaultDocLibAccessKillSwitch, "11/06/2017", "MySiteDocumentLibraryUtil disable default doc lib access"))
				{
					myDocLib.AllowDeletion = true;
					myDocLib.Update();
					myDocLib.Delete();
					ULS.SendTraceTag(33629277u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "Deleted Default Document Library list id:'{0}' because user does not have access", myDocLib.ID);
					sPReliabilityMonitor.Success();
				}
				else
				{
					string text3 = $"Not updating deleted state for list '{myDocLib.ID}'. setToHidden:{flag2.ToString()}, myDocLib.ParentWeb.WebTemplateId:{myDocLib.ParentWeb.WebTemplateId.ToString()}, myDocLib.BaseTemplate:{((object)myDocLib.BaseTemplate).ToString()}";
					ULS.SendTraceTag(33629278u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, text3);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(33629279u), text3);
				}
			}
			catch (Exception ex)
			{
				string text4 = string.Format("{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.SetMySiteDocumentLibraryToDeletedIfNeeded:Exception", ex.ToString());
				ULS.SendTraceTag(33629280u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, text4);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(33629281u), text4);
				throw;
			}
			Log.InfoTag(33629282u, "SetMySiteDocumentLibraryToDeletedIfNeeded End");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void EnsureListIncludedInMyFilesScope(SPList myDocLib)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		Log.InfoTag(4863313u, "EnsureListIncludedInMyFilesScope Start");
		try
		{
			if (myDocLib.ParentWeb.WebTemplateId == 21 && (int)myDocLib.BaseTemplate == 700 && !myDocLib.IncludedInMyFilesScope)
			{
				myDocLib.IncludedInMyFilesScope = true;
				myDocLib.Update();
				ULS.SendTraceTag(4863314u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "Updated IncludedInMyFilesScope for list '{0}' to true", myDocLib.ID);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4863315u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.EnsureListIncludedInMyFilesScope:Exception", ex.ToString());
			throw;
		}
		Log.InfoTag(4863316u, "EnsureListIncludedInMyFilesScope End");
	}

	private static void GrantEveryonePermissions(SPSecurableObject sharedFolder, SPRoleDefinition roleDefinition, SPWeb web)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		string everyoneInMyOrgLoginName = UserProfileGlobal.GetEveryoneInMyOrgLoginName(web);
		SPRoleAssignment val = new SPRoleAssignment(everyoneInMyOrgLoginName, (string)null, (string)null, (string)null);
		val.RoleDefinitionBindings.Add(roleDefinition);
		sharedFolder.RoleAssignments.Add(val);
	}

	private static SPListItem GetSharedWithEveryoneFolder(SPList myDocLib)
	{
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		SPListItem val = null;
		SPWeb parentWeb = myDocLib.ParentWeb;
		string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithEveryoneFolderName", (string)null, parentWeb.Language);
		string text = myDocLib.RootFolder.ServerRelativeUrl + "/" + localizedString;
		return parentWeb.GetListItem(text);
	}

	internal static void RepermissionSharedWithEveryoneFolder(SPList myDocLib)
	{
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		Log.InfoTag(2487058u, "RepermissionSharedWithEveryoneFolder Start");
		SPWeb parentWeb = myDocLib.ParentWeb;
		try
		{
			string everyoneInMyOrgLoginName = UserProfileGlobal.GetEveryoneInMyOrgLoginName(parentWeb);
			string allUsersLoginName = GetAllUsersLoginName(parentWeb);
			bool flag = !string.Equals(everyoneInMyOrgLoginName, allUsersLoginName, StringComparison.OrdinalIgnoreCase);
			SPRoleDefinition val = null;
			if (flag)
			{
				val = SPDocumentSharingManager.GetRoleDefinitionFromWeb(parentWeb, (Role)1);
				if (val == null)
				{
					Log.DebugTag(2487059u, "RepermissionSharedWithEveryoneFolder - role definition not found on web.");
				}
			}
			else
			{
				Log.DebugTag(2487060u, "RepermissionSharedWithEveryoneFolder - permissions should already be correct.");
			}
			if (val != null)
			{
				SPListItem sharedWithEveryoneFolder = GetSharedWithEveryoneFolder(myDocLib);
				if (sharedWithEveryoneFolder != null)
				{
					if (((SPSecurableObject)sharedWithEveryoneFolder).HasUniqueRoleAssignments)
					{
						((SPSecurableObject)sharedWithEveryoneFolder).ResetRoleInheritance();
						Log.DebugTag(2487061u, "RepermissionSharedWithEveryoneFolder - folder role inheritance reset.");
					}
					((SPSecurableObject)sharedWithEveryoneFolder).BreakRoleInheritance(true);
					Log.DebugTag(2487062u, "RepermissionSharedWithEveryoneFolder - folder role inheritance broken.");
					GrantEveryonePermissions((SPSecurableObject)(object)sharedWithEveryoneFolder, val, parentWeb);
					Log.DebugTag(2487063u, "RepermissionSharedWithEveryoneFolder - folder role assignments updated.");
				}
				else
				{
					Log.DebugTag(2487064u, "RepermissionSharedWithEveryoneFolder - folder not found, nothing to update.");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2487065u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryUtil.RepermissionSharedWithEveryoneFolder:Exception", ex.ToString());
			throw;
		}
		Log.InfoTag(2487066u, "RepermissionSharedWithEveryoneFolder End");
	}

	internal static void UpdateDocumentsWebPartProperties(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list", "Null arugment in MySiteDocumentLibraryUtil.UpdateDocumentsWebPartProperties");
		}
		for (int i = 0; i < ((SPBaseCollection)list.Views).Count; i = checked(i + 1))
		{
			SPView val = list.Views[i];
			if (val.BaseViewID == "51")
			{
				ULS.SendTraceTag(4745249u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "MySiteDocumentLibraryUtil.UpdateDocumentsWebPartProperties: Updating view at: {0}", val.Url);
				val.Paged = true;
				val.RowLimit = 10u;
				val.Update();
				ULS.SendTraceTag(4745250u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "MySiteDocumentLibraryUtil.UpdateDocumentsWebPartProperties: Updated view at: {0}", val.Url);
				break;
			}
		}
	}

	internal static void DeleteSharedFoldersXSLTListViewWebPart(SPWeb web)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart", TaggingUtilities.ReserveTag(5630081u), TaggingUtilities.ReserveTag(5630082u), TaggingUtilities.ReserveTag(5630083u), (SPLogType)0);
		if (web == null)
		{
			throw new ArgumentNullException("web", "MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart: SPWeb argument cannot be null.");
		}
		SPList mySiteDocumentLibrary = GetMySiteDocumentLibrary(web);
		if (mySiteDocumentLibrary == null)
		{
			ULS.SendTraceTag(5630084u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart: MySiteDocumentLibrary list is not found");
			sPReliabilityMonitor.Success();
			return;
		}
		string empty = string.Empty;
		SPFile file = web.GetFile(MySiteDocumentLibraryListDefaultViewUrl);
		if (file.Exists)
		{
			empty = "MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart: Deleting Shared Folders XSLTListViewWebPart from page " + MySiteDocumentLibraryListDefaultViewUrl;
			Log.InfoTag(5630085u, empty);
			ULS.SendTraceTag(5630086u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					List<WebPart> list = new List<WebPart>();
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						WebPart val = (WebPart)(object)((item is WebPart) ? item : null);
						if (val is XsltListViewWebPart)
						{
							string baseViewID = ((XsltListViewWebPart)val).View.BaseViewID;
							if (!string.IsNullOrWhiteSpace(baseViewID) && baseViewID.Equals("55", StringComparison.OrdinalIgnoreCase))
							{
								list.Add(val);
							}
						}
					}
					if (list.Count > 0)
					{
						empty = "Deleting SharedFolders XSLTListViewWebPart";
						Log.InfoTag(5630087u, empty);
						ULS.SendTraceTag(5630088u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
						foreach (XsltListViewWebPart item2 in list)
						{
							XsltListViewWebPart val2 = item2;
							limitedWebPartManager.DeleteWebPart((WebPart)(object)val2);
						}
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
				sPReliabilityMonitor.Success();
				empty = "MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart - End";
				Log.InfoTag(5630089u, empty);
				ULS.SendTraceTag(5630090u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
				return;
			}
			catch (Exception ex)
			{
				empty = "MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart: failed to delete XSLTListViewWebPart: " + ex.ToString();
				Log.InfoTag(5630091u, empty);
				ULS.SendTraceTag(5630092u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5630093u), empty);
				throw;
			}
		}
		empty = "MySiteDocumentLibraryUtil.DeleteSharedFoldersXSLTListViewWebPart: Shared folder XSLTListView web parts not deleted, page does not exist at \"" + MySiteDocumentLibraryListDefaultViewUrl + "\"";
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5630094u), empty);
	}

	internal static void RemoveSharedFoldersWebPart(SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart", TaggingUtilities.ReserveTag(6914693u), TaggingUtilities.ReserveTag(6914694u), TaggingUtilities.ReserveTag(6914695u), (SPLogType)0);
		if (web == null)
		{
			throw new ArgumentNullException("web", "MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart: SPWeb argument cannot be null.");
		}
		SPList mySiteDocumentLibrary = GetMySiteDocumentLibrary(web);
		if (mySiteDocumentLibrary == null)
		{
			ULS.SendTraceTag(6914696u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, "MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart: MySiteDocumentLibrary list is not found");
			sPReliabilityMonitor.Success();
			return;
		}
		string empty = string.Empty;
		SPFile file = web.GetFile(MySiteDocumentLibraryListDefaultViewUrl);
		if (file.Exists)
		{
			empty = "MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart: Deleting Shared Folders webpart from page " + MySiteDocumentLibraryListDefaultViewUrl;
			Log.InfoTag(6914697u, empty);
			ULS.SendTraceTag(6914698u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					List<WebPart> list = new List<WebPart>();
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						WebPart val = (WebPart)(object)((item is WebPart) ? item : null);
						if (val is SharedFoldersViewWebPart)
						{
							list.Add(val);
						}
					}
					if (list.Count > 0)
					{
						empty = "Deleting SharedFoldersWebPart";
						Log.InfoTag(6914699u, empty);
						ULS.SendTraceTag(6914700u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
						foreach (WebPart item2 in list)
						{
							limitedWebPartManager.DeleteWebPart((WebPart)(object)item2);
						}
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
				sPReliabilityMonitor.Success();
				empty = "MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart - End";
				Log.InfoTag(6914701u, empty);
				ULS.SendTraceTag(6914702u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
				return;
			}
			catch (Exception ex)
			{
				empty = "MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart: failed to delete SharedFoldersWebPart: " + ex.ToString();
				Log.InfoTag(6914703u, empty);
				ULS.SendTraceTag(6914704u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Monitorable, empty);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6914705u), empty);
				throw;
			}
		}
		empty = "MySiteDocumentLibraryUtil.RemoveSharedFoldersWebPart: Shared folder web parts not deleted, page does not exist at \"" + MySiteDocumentLibraryListDefaultViewUrl + "\"";
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6914706u), empty);
	}

	internal static bool TryEnsureFileSavePostProcessingEnabled(SPList list, bool reenable)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		bool result = false;
		if (reenable && list.FileSavePostProcessingEnabled)
		{
			ULS.SendTraceTag(7632866u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "Force-Reenable Reset flag MySiteDocumentLibrary.FileSavePostProcessingEnabled = false");
			list.FileSavePostProcessingEnabled = false;
			list.Update();
			result = true;
		}
		if (!list.FileSavePostProcessingEnabled)
		{
			list.FileSavePostProcessingEnabled = true;
			result = true;
		}
		return result;
	}

	internal static void DeleteSharedWithEveryoneFolder(SPList myDocLib)
	{
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib", "SPList argument cannot be null.");
		}
		Log.InfoTag(8001683u, "DeleteSharedWithEveryoneFolder Start");
		SPWeb parentWeb = myDocLib.ParentWeb;
		try
		{
			SPListItem sharedWithEveryoneFolder = GetSharedWithEveryoneFolder(myDocLib);
			if (sharedWithEveryoneFolder != null)
			{
				((SPItem)sharedWithEveryoneFolder).Delete();
			}
		}
		catch (Exception ex)
		{
			Log.WarningTag(8001684u, "DeleteSharedWithEveryoneFolder - unable to delete Shared With Everyone folder [SPWeb Url=" + parentWeb.Url + "] Exception: " + ex);
		}
		Log.InfoTag(8001685u, "DeleteSharedWithEveryoneFolder End");
	}
}
