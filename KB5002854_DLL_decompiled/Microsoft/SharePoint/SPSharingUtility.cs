using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "92EE6C48-9E9C-456A-801F-63E68A88C184", Name = "SharingUtility", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
internal static class SPSharingUtility
{
	internal static class QueryStringKeys
	{
		internal const string Group = "Group";

		internal const string RecycleBinLeftNav = "ql";

		internal const string TabToShow = "tts";

		internal const string ForSharing = "forSharing";
	}

	internal static class Pages
	{
		internal const string User = "user.aspx";

		internal const string RecycleBin = "RecycleBin.aspx";

		internal const string AdminRecycleBin = "AdminRecycleBin.aspx";

		internal const string MyPermissions = "MyPermissions.aspx";

		internal const string People = "people.aspx";
	}

	internal static class Commands
	{
		internal const string DisableLink = "DISABLELINK";

		internal const string CreateLink = "CREATELINK";
	}

	private const uint DefaultQueryStringMaxLength = 2048u;

	private static readonly Guid AllowEveryoneExceptExternalUsersClaimKSId = new Guid("EF761090-B372-4DA0-89BE-AAE9D98E01CE");

	internal static readonly Guid QueryDirectoryUserByMultipleFieldsKillSwitchId = new Guid("7A54E9DE-190E-437C-B27B-9E3439870172");

	private static readonly Guid ElevateForGetPortalUrlKillSwitchId = new Guid("5798F5D3-2944-410E-82C3-3A27E8D9F2A3");

	private static readonly Guid ResolvePickerEntitiesKSId = new Guid("B380580C-57B3-47C8-9809-552838B8D536");

	private static readonly Guid LogInvalidTemplateTypeForPreviewerKillSwitchId = new Guid("EE17DD76-3B87-4B61-A9BB-262B9E586981");

	internal static readonly Guid SupportPictureLibraryPreviewersKillSwitchId = new Guid("D83B8A2F-98A3-40FD-9C9A-C8100F7C6495");

	private static readonly Guid BlockedUserToBeSharedToOnODBErrorMsgKillSwitchId = new Guid("5357DD4E-B279-46B2-A0AF-DE9D12817996");

	internal static bool ShouldAllowEveryoneClaim()
	{
		return SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneClaim, SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue(SPContext.Current.SiteSubscription));
	}

	internal static bool ShouldAllowAllUsersClaim()
	{
		if (!SPKillSwitch.IsActivated(AllowEveryoneExceptExternalUsersClaimKSId, "11/28/2017", "AllowEveryoneExceptExternalUsersClaimKSId"))
		{
			return SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.AllUserClaim, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(SPContext.Current.SiteSubscription));
		}
		return true;
	}

	internal static bool ShouldAllowEveryoneExceptExternalUsersClaim()
	{
		if (!SPKillSwitch.IsActivated(AllowEveryoneExceptExternalUsersClaimKSId, "11/28/2017", "AllowEveryoneExceptExternalUsersClaimKSId"))
		{
			return SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim, defaultValue: true);
		}
		return true;
	}

	internal static bool IsEveryoneClaim(string loginName)
	{
		if (SPClaimEncodingManager.IsEncodedClaim(loginName))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(loginName);
			if (sPClaim != null)
			{
				return SPAllUserClaimProvider.IsClaimEveryone(sPClaim);
			}
			return false;
		}
		return false;
	}

	internal static bool IsEveryoneExceptExternalClaim(string loginName)
	{
		return false;
	}

	internal static bool IsClaimAllowed(string loginName, bool allowEveryoneClaim, bool allowEEEUClaim, bool allowAllUsersClaim)
	{
		if (string.IsNullOrWhiteSpace(loginName))
		{
			return true;
		}
		if ((!allowEveryoneClaim && IsEveryoneClaim(loginName)) || (!allowEEEUClaim && IsEveryoneExceptExternalClaim(loginName)) || (!allowAllUsersClaim && IsIdentityProviderClaim(loginName)))
		{
			return false;
		}
		return true;
	}

	internal static bool IsIdentityProviderClaim(string loginName)
	{
		if (SPClaimEncodingManager.IsEncodedClaim(loginName))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(loginName);
			if (sPClaim != null)
			{
				return SPAllUserClaimProvider.IsIdentityProviderClaim(sPClaim);
			}
			return false;
		}
		return false;
	}

	internal static Exception CreateClaimNotAllowedException(string username)
	{
		InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("SharingClaimNotAllowed", username));
		ex.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.ClaimNotAllowed);
		return ex;
	}

	internal static bool FValidString(string strIn)
	{
		return FValidString(strIn, 2048u);
	}

	internal static bool FValidString(string strIn, uint nMaxLength)
	{
		if (!string.IsNullOrEmpty(strIn))
		{
			return strIn.Length <= nMaxLength;
		}
		return false;
	}

	internal static ArrayList GetPickerEntities(PickerSettings ps, string peoplePickerInput)
	{
		if (SPKillSwitch.IsActivated(ResolvePickerEntitiesKSId, "03/21/2018", "ResolvePickerEntities"))
		{
			ClientPeoplePicker clientPeoplePicker = new ClientPeoplePicker();
			clientPeoplePicker.AllowEmailAddresses = ps.AllowEmailAddresses;
			clientPeoplePicker.PrincipalSource = ps.PrincipalSource;
			clientPeoplePicker.PrincipalAccountType = ps.PrincipalAccountType;
			clientPeoplePicker.WebApplicationID = SPContext.Current.Site.WebApplication.Id;
			try
			{
				clientPeoplePicker.LoadPostDataFromJSON(peoplePickerInput);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25207073u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Error loading post data from json. PeoplePickerInput: {0}, ex: {1}", peoplePickerInput, ex.ToString());
				throw new SPException(ex.ToString(), -2130575136);
			}
			return clientPeoplePicker.ResolvedEntities;
		}
		return ResolvePickerEntities(ps, peoplePickerInput);
	}

	internal static ArrayList ResolvePickerEntities(PickerSettings pickerSettings, string peoplePickerInput)
	{
		if (pickerSettings == null)
		{
			throw new ArgumentNullException("pickerSettings");
		}
		if (string.IsNullOrWhiteSpace(peoplePickerInput))
		{
			ULS.SendTraceTag(36710562u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: PeoplePickerInput is null or empty");
			throw new SPException(SPResource.GetString("ShareAPINoResolvedUsers"), -2130575136);
		}
		List<PickerEntity> list = ClientPeoplePicker.LoadSerializedEntities(peoplePickerInput);
		if (list == null || list.Count == 0)
		{
			ULS.SendTraceTag(36710563u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: Unable to parse any entities from the people picker input = {0}", peoplePickerInput);
			throw new SPException(SPResource.GetString("ShareAPINoResolvedUsers"), -2130575136);
		}
		bool[] array = new bool[4];
		bool[] AccountSelection = array;
		PeopleEditor.SetAccountSelection(pickerSettings.PrincipalAccountType, ref AccountSelection);
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters();
		clientPeoplePickerQueryParameters.AllowEmailAddresses = pickerSettings.AllowEmailAddresses;
		clientPeoplePickerQueryParameters.PrincipalSource = pickerSettings.PrincipalSource;
		clientPeoplePickerQueryParameters.PrincipalType = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(AccountSelection);
		clientPeoplePickerQueryParameters.QuerySettings = pickerSettings.QuerySettings;
		clientPeoplePickerQueryParameters.Web = ((SPContext.Current != null) ? SPContext.Current.Web : null);
		clientPeoplePickerQueryParameters.MaximumEntitySuggestions = 1;
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters2 = clientPeoplePickerQueryParameters;
		ArrayList arrayList = new ArrayList(list.Count);
		foreach (PickerEntity item in list)
		{
			if (item == null || string.IsNullOrWhiteSpace(item.Key))
			{
				ULS.SendTraceTag(36710592u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: Unable to resolve null/empty entity. People picker input = {0}", peoplePickerInput);
				throw new SPException(SPResource.GetString("ShareAPINoResolvedUsers"), -2130575136);
			}
			clientPeoplePickerQueryParameters2.QueryString = item.Key;
			PickerEntity pickerEntity = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(clientPeoplePickerQueryParameters2);
			if (pickerEntity != null && pickerEntity.IsResolved)
			{
				arrayList.Add(pickerEntity);
				continue;
			}
			if (!SPKillSwitch.IsActivated(BlockedUserToBeSharedToOnODBErrorMsgKillSwitchId, "04/16/2018", "Show correct error message for entity blocked from sharing on ODB.") && pickerEntity != null && pickerEntity.IsBlockedOnODB)
			{
				ULS.SendTraceTag(36966721u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ResolvePickerEntities: Entity {0} is not in allowed security group to have access to ODB.", item.Key);
				InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("ClientPeoplePickerEmailBlockedForODBByAdmin"));
				ex.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB);
				ex.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
				throw ex;
			}
			ULS.SendTraceTag(36710593u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: Unable to resolve entity with key = {0}", item.Key);
			InvalidOperationException ex2 = new InvalidOperationException(SPResource.GetString("ShareAPIUnresolvedUser", item.Key));
			ex2.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity);
			ex2.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
			throw ex2;
		}
		return arrayList;
	}

	internal static bool IsCrossSiteRequest(SPWeb web1, SPWeb web2)
	{
		if (web1 == null)
		{
			throw new ArgumentNullException("web1");
		}
		if (web2 == null)
		{
			throw new ArgumentNullException("web2");
		}
		ULS.SendTraceTag(7115274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "IsCrossSiteRequest: Validating web compatibility for {0} and {1}", web1.Url, web2.Url);
		if (web1.ID != web2.ID)
		{
			return true;
		}
		return !SPSite.ValidateDomainCompatibility(web1.Site, web2.Site);
	}

	internal static string GetResourceString(string strId, params object[] values)
	{
		string format = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
		return SPUtility.SubstituteArgumentValues(format, values);
	}

	internal static string GetVersionedResourceString15(string strId, params object[] values)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			strId += "_15";
		}
		return GetResourceString(strId, values);
	}

	internal static void RegisterSharingLockdownScript(Page page, SPWeb web, HtmlGenericControl container)
	{
		if (container != null && web != null)
		{
			string format = "setTimeout(function() {{ RenderLockdownModeInContainer(\"{0}\", \"{1}\", {2}); }}, 0);";
			string output = "AclInv - Cannot share folders while limited access lockdown is enabled on this site (Template: {0}). Rendering the lockdown mode dialog instead.";
			if (web.WebTemplate == "SPSPERS")
			{
				ULS.SendTraceTag(7115275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, output, web.WebTemplate);
			}
			else
			{
				ULS.SendTraceTag(7115276u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, output, web.WebTemplate);
			}
			container.Controls.Clear();
			ScriptLink.RegisterScriptAfterUI(page, "sharing.js", localizable: false, defer: false);
			SPPageContentManager.RegisterStartupScript(page, typeof(SPSharingUtility), "RenderLockdownModeInContainer", string.Format(CultureInfo.InvariantCulture, format, new object[3]
			{
				container.ClientID,
				web.Url,
				web.CurrentUser.IsSiteAdmin ? "true" : "false"
			}));
		}
	}

	internal static bool ShouldUseDownloadUrl(SPListItem listItem)
	{
		bool result = false;
		try
		{
			result = listItem.FileSystemObjectType == SPFileSystemObjectType.File && listItem.DownloadUrl != null && !listItem.Web.IsSafeForBuildProvider(listItem.Url, listItem.NoExecute);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20022535u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ShouldUseDownloadUrl: Couldn't determine whether to use download URL or not. Exception = {0}", ex);
		}
		return result;
	}

	internal static ArrayList ValidatePeoplePickerInput(string peoplePickerInput, ObjectSharingContext sharingContext)
	{
		ArrayList pickerEntities = GetPickerEntities(sharingContext.PickerSettings, peoplePickerInput);
		if (pickerEntities.Count == 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ValidetePeoplePickerInput: no resolved users. ShareByEmailEnabled: {0}, CanPickerAcceptAnyEmail: {1} PickerInput: {2}", new object[3]
			{
				sharingContext.Settings.ShareByEmailEnabled,
				sharingContext.PickerSettings.AcceptAnyEmailAddresses,
				peoplePickerInput
			});
			ULS.SendTraceTag(19170822u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			SPReliabilityMonitorBase.WriteFailureTag(19170823u, text);
			throw new SPException(text, -2130575136);
		}
		foreach (PickerEntity item in pickerEntities)
		{
			if (IsEveryoneClaim(item.Key))
			{
				ULS.SendTraceTag(21571283u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ValidatePeoplePickerInput: Everyone claims are not allowed.");
				InvalidOperationException ex = new InvalidOperationException("Everyone claim is not allowed");
				ex.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.ClaimNotAllowed);
				ex.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
				throw ex;
			}
			if (IsIdentityProviderClaim(item.Key))
			{
				ULS.SendTraceTag(21571285u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ValidatePeoplePickerInput: All Authenticated Users claims are not allowed.");
				InvalidOperationException ex2 = new InvalidOperationException("All Authenticated Users claim is not allowed");
				ex2.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.ClaimNotAllowed);
				ex2.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
				throw ex2;
			}
		}
		return pickerEntities;
	}

	internal static void ValidatePeoplePickerEntitiesAreResolved(ArrayList resolvedEntities)
	{
		if (resolvedEntities == null)
		{
			return;
		}
		ULS.SendTraceTag(24962910u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Validating entity resolved");
		foreach (PickerEntity resolvedEntity in resolvedEntities)
		{
			if (!resolvedEntity.IsResolved)
			{
				ULS.SendTraceTag(24962911u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerEntitiesAreResolved: Unresolved entity found. {0}", resolvedEntity.Key);
				string message = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidEmailForGuestUser", resolvedEntity.Key);
				InvalidOperationException ex = new InvalidOperationException(message);
				ex.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity);
				ex.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
				throw ex;
			}
		}
	}

	internal static void ValidatePeoplePickerInputEmailAddresses(ArrayList resolvedEntities, bool validateForSendingEmail)
	{
		if (resolvedEntities == null)
		{
			return;
		}
		ULS.SendTraceTag(24962912u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Validating entity email format");
		foreach (PickerEntity resolvedEntity in resolvedEntities)
		{
			string text = ((resolvedEntity.EntityData != null && !string.IsNullOrEmpty((string)resolvedEntity.EntityData[PeopleEditor.PeopleInfo.Email])) ? ((string)resolvedEntity.EntityData[PeopleEditor.PeopleInfo.Email]) : null);
			bool flag = PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(resolvedEntity);
			if (flag && !SPUtility.IsValidEmailAddress(resolvedEntity.Key))
			{
				ULS.SendTraceTag(24962913u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Unverified email address has a bad format. {0}", resolvedEntity.Key);
				string message = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidEmailForGuestUser", resolvedEntity.Key);
				InvalidOperationException ex = new InvalidOperationException(message);
				ex.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.SharingToInvalidEmail);
				ex.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
				throw ex;
			}
			if (!flag && !string.IsNullOrEmpty(text) && !SPUtility.IsValidEmailAddress(text) && validateForSendingEmail)
			{
				ULS.SendTraceTag(24962914u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Email address has a bad format. {0}", text);
				string message2 = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidEmailForGuestUser", text);
				InvalidOperationException ex2 = new InvalidOperationException(message2);
				ex2.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.SharingToInvalidEmail);
				ex2.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
				throw ex2;
			}
		}
	}

	internal static DateTime ParseExpirationDate(string expiration)
	{
		if (string.IsNullOrWhiteSpace(expiration))
		{
			throw new ArgumentNullException("expiration");
		}
		string[] formats = new string[12]
		{
			"yyyy-MM-ddTHH:mm:ssK", "yyyyMMddTHHmmssK", "yyyy-MM-ddTHH:mm:ss.fK", "yyyy - MM - ddTHH:mm: ss.ffK", "yyyy-MM-ddTHH:mm:ss.fffK", "yyyyMMddTHHmmssfffK", "yyyy-MM-ddTHH:mm:ssZ", "yyyyMMddTHHmmssZ", "yyyy-MM-ddTHH:mm:ss.fZ", "yyyy-MM-ddTHH:mm:ss.ffZ",
			"yyyy-MM-ddTHH:mm:ss.fffZ", "yyyyMMddTHHmmssfffZ"
		};
		try
		{
			return DateTime.ParseExact(expiration, formats, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToUniversalTime();
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(19170824u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while parsing date/time string for link expiration. An incorrect format was provided in the string: {0} Exception: {1}", expiration, ex.Message);
			throw;
		}
	}

	internal static bool IsLegacySharingUrl(string url)
	{
		if (!string.IsNullOrWhiteSpace(url))
		{
			return url.IndexOf("/aclinv.aspx", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	internal static SharingState GetODBAccessRequestsStateFromTenantAdmin(SPWeb web)
	{
		SharingState sharingState = SharingState.Unspecified;
		try
		{
			if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && web.WebTemplateId == 21)
			{
				ULS.SendTraceTag(20316561u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SharingUtility:GetODBAccessRequestsStateFromTenantAdmin(): Flight for ODBAccessRequestsPolicy is On. Getting from TenantStore.");
				sharingState = SPCollaborationTypesHelper.GetODBAccessRequests(web.Site.SiteSubscription);
				ULS.SendTraceTag(20316562u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SharingUtility:GetODBAccessRequestsStateFromTenantAdmin(): ODBAccessRequests from TenantStore is {0}.", sharingState.ToString());
			}
			return sharingState;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20316563u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingUtility:GetODBAccessRequestsStateFromTenantAdmin(): Error while trying to get ODBAccessRequestsState from Tenant Admin. Exception: {0}", ex.ToString());
			return SharingState.Unspecified;
		}
	}

	internal static SPAcl<SPShareRights> GetAcls(string strAcls)
	{
		SPAcl<SPShareRights> result = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TAWhoCanShareSetting_SPSharingUtility_GetAcls", TaggingUtilities.ReserveTag(19961366u), TaggingUtilities.ReserveTag(19961367u), TaggingUtilities.ReserveTag(19961368u));
		if (!string.IsNullOrEmpty(strAcls))
		{
			try
			{
				result = new SPAcl<SPShareRights>(strAcls);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19961369u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.GetAcls: Exception while parsing tenant who can share access control list. Incorrect acs was provided in the string: {0} Exception: {1}", strAcls, ex.Message);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19961370u), ex);
			}
		}
		sPReliabilityMonitor.Success();
		return result;
	}

	internal static bool ValidateSecurityGroupList(string groupAcls, out string errorMessage)
	{
		errorMessage = string.Empty;
		if (string.IsNullOrEmpty(groupAcls))
		{
			return true;
		}
		SPAcl<SPShareRights> sPAcl = null;
		try
		{
			sPAcl = new SPAcl<SPShareRights>(groupAcls);
		}
		catch (Exception)
		{
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidWhoCanShareAclFormat");
			return false;
		}
		if (sPAcl.Count > 1000)
		{
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "TooManyWhoCanShareAcls", 1000);
			return false;
		}
		List<string> list = new List<string>();
		foreach (SPAce<SPShareRights> item in sPAcl)
		{
			list.Add(item.PrincipalName);
		}
		if (list.Count == 0)
		{
			return true;
		}
		string empty = string.Empty;
		empty = string.Join(new string(PeopleEditor.GetCommaSeparatorCharArray()), list);
		PeopleEditor peopleEditor = new PeopleEditor();
		peopleEditor.SelectionSet = "SecGroup";
		peopleEditor.ValidatorEnabled = true;
		peopleEditor.CommaSeparatedAccounts = empty;
		foreach (PickerEntity resolvedEntity in peopleEditor.ResolvedEntities)
		{
			if (!IsValidSecurityGroupEntity(resolvedEntity))
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "WhoCanShareInvalidSecurityGroup");
				return false;
			}
		}
		return true;
	}

	internal static SPWeb GetSPWebFromSecurableObject(SPSecurableObject target)
	{
		SPWeb sPWeb = target as SPWeb;
		if (sPWeb == null)
		{
			if (target is SPList sPList)
			{
				sPWeb = sPList.ParentWeb;
			}
			else if (target is SPListItem sPListItem)
			{
				sPWeb = sPListItem.Web;
			}
		}
		if (sPWeb == null)
		{
			ULS.SendTraceTag(36726347u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingUtility.GetSPWebFromSecurableObject: SPWeb is null.");
		}
		return sPWeb;
	}

	internal static bool IsValidSecurityGroupEntity(PickerEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(20731599u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.IsValidSecurityGroupEntity: entity is null.");
			return false;
		}
		SPPrincipalInfo sPPrincipalInfo = null;
		try
		{
			sPPrincipalInfo = SPUtility.ResolvePrincipal(SPContext.Current.Web, entity.Key, SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, inputIsEmailOnly: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20731600u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.IsValidSecurityGroupEntity: Exception thrown when resolving security group entity {0}. Exception: {1}.", entity.Key, ex.ToString());
		}
		if (sPPrincipalInfo == null)
		{
			ULS.SendTraceTag(20731601u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.IsValidSecurityGroupEntity: Can not resolve security group entity {0}.", entity.Key);
			return false;
		}
		return true;
	}

	private static void ValidateExternalUsersLimitPerEmailSharing(int externalUserCount, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings)
	{
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && externalUserCount > 0)
		{
			int num = 100;
			if (siteSubscriptionSharingSettings != null)
			{
				num = siteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing;
			}
			int num2 = ((num >= 1) ? num : 100);
			ULS.SendTraceTag(36487573u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalUsersLimitPerEmailSharing: Check external users limit per email sharing request. external user count:{0}, tenant external user limit setting:{1}, external user per email sharing throttle limit:{2}", externalUserCount, num, num2);
			if (externalUserCount > num2)
			{
				throw new SPException(string.Format(SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalUsersLimitPerSharingMessage"), num2));
			}
		}
		else
		{
			ULS.SendTraceTag(36487574u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalUsersLimitPerEmailSharing: Flight ExternalSharingThrottle is not enabled or no external users, no check for external users limit per email sharing.");
		}
	}

	private static void ValidateExternalSharingInvitationsPerUser(int externalUserCount, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings)
	{
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && externalUserCount > 0)
		{
			int num = 0;
			int num2 = externalUserCount;
			SPWeb web = SPContext.Current.Web;
			int num3 = 0;
			int num4 = 0;
			if (siteSubscriptionSharingSettings != null)
			{
				num = siteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride;
				ULS.SendTraceTag(36487575u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: start validating external sharing throttle limits. external user count:{0}, tenant:{1}, ExternalSharingInvitationEmailsTenantOverride:{2}.", externalUserCount, (siteSubscriptionSharingSettings.SiteSubscriptionSettings == null) ? "" : siteSubscriptionSharingSettings.SiteSubscriptionSettings.SiteSubscriptionId.Id.ToString(), num);
				if (num >= 1)
				{
					try
					{
						SPWebApplication sPWebApplication = ((web != null) ? web.Site.WebApplication : ((HttpContext.Current == null) ? null : SPControl.GetContextWebApplication(HttpContext.Current)));
						SPResourceTrackingRuleCollection sPResourceTrackingRuleCollection = ((sPWebApplication == null) ? null : sPWebApplication.UserResourceTrackingSettingsCore2)?.Rules;
						SPResourceTrackingRule rule = null;
						if (sPResourceTrackingRuleCollection != null)
						{
							sPResourceTrackingRuleCollection.TryGetValue(SPResourceKind.ExternalSharingInvitationEmails, null, out rule);
						}
						else
						{
							ULS.SendTraceTag(36487576u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Cannot get throttling rules.");
						}
						if (rule != null)
						{
							num3 = rule.ThrottlingLimit;
							ULS.SendTraceTag(36487577u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Try to calculate the value for throttling check. current external user count: {0}, throttle limit: {1},  ExternalSharingInvitationEmailsTenantOverride: {2}.", externalUserCount, num3, num);
							if (num3 > 0)
							{
								try
								{
									num2 = checked(externalUserCount + (num3 - num));
									num4 = num;
								}
								catch (OverflowException)
								{
									ULS.SendTraceTag(36487578u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: overflow when calculating check value for throttling check.");
								}
							}
							ULS.SendTraceTag(36487579u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Calculated new value for throttling check: {0}.", num2);
						}
						else
						{
							ULS.SendTraceTag(36487580u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Cannot get throttling rule:ExternalSharingInvitationEmails.");
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(36487581u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: exception happened when getting ExternalSharingInvitationEmails throttling limit for User: {0}. Exception:{1}. use global throttle limit only.", (web != null && web.CurrentUser != null) ? web.CurrentUser.LoginName : "", ex2.ToString());
					}
				}
				else
				{
					ULS.SendTraceTag(36487582u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: ExternalSharingInvitationEmailsTenantOverride:{0} is not set or is invalid, so skip it.", num);
				}
			}
			else
			{
				ULS.SendTraceTag(36487583u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: siteSubscriptionSharingSettings is null, will not check ExternalSharingInvitationEmailsTenantOverride tenant settings.");
			}
			try
			{
				SPAggregateResourceTally.CheckCurrent(SPResourceKind.ExternalSharingInvitationEmails, num2);
				return;
			}
			catch (SPResourceBudgetExceededException ex3)
			{
				ULS.SendTraceTag(36487584u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: per user external sharing resource budget exceeded. User: '{0}'. Exception:{1}", (web != null && web.CurrentUser != null) ? web.CurrentUser.LoginName : "", ex3.ToString());
				throw new SPException(string.Format(SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalEmailsLimitPerUserMessage"), (num4 >= 1) ? num4 : ex3.Limit));
			}
		}
		ULS.SendTraceTag(36487585u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Flight ExternalSharingThrottle is not enabled or no external users, no check for external sharing invitations limit per user.");
	}

	internal static void ValidateExternalSharingThrottleSettings(int externalUserCount, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings)
	{
		ValidateExternalUsersLimitPerEmailSharing(externalUserCount, siteSubscriptionSharingSettings);
		ValidateExternalSharingInvitationsPerUser(externalUserCount, siteSubscriptionSharingSettings);
	}

	internal static Uri PreviewerUrlForItem(SPListItem item)
	{
		if (item != null && item.Web != null && item.ParentList != null)
		{
			try
			{
				SPWeb web = item.Web;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("id", web.GetServerRelativeUrlFromUrl(item.Path, includeQueryString: true, canonicalizeUrl: false).DecodedUrl));
				if (item.Folder == null)
				{
					if (item.File == null || item.File.ParentFolder == null)
					{
						ULS.SendTraceTag(22053831u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreviewerUrlForFile: Couldn't build uri for file. Item.File or Item.File.ParentFolder was null");
						return null;
					}
					stringBuilder.Append("&");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("parent", web.GetServerRelativeUrlFromUrl(item.File.ParentFolder.Path, includeQueryString: true, canonicalizeUrl: false).DecodedUrl));
				}
				SPList parentList = item.ParentList;
				SPListTemplateType baseTemplate = parentList.BaseTemplate;
				if (baseTemplate == SPListTemplateType.DocumentLibrary || (!SPKillSwitch.IsActivated(SupportPictureLibraryPreviewersKillSwitchId, "3-29-2018", "Enable redirecting to previewers in Picture Libraries") && baseTemplate == SPListTemplateType.PictureLibrary))
				{
					UriBuilder uriBuilder = new UriBuilder(SPUtility.GetFullUrl(web.Site, SPHttpUtility.UrlPathEncodeEx(parentList.DefaultViewPath)));
					stringBuilder.Append("&p=true");
					uriBuilder.Query = stringBuilder.ToString();
					return uriBuilder.Uri;
				}
				if (baseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					UriBuilder uriBuilder2 = new UriBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true) + "onedrive.aspx");
					uriBuilder2.Query = stringBuilder.ToString();
					return uriBuilder2.Uri;
				}
				if (!SPKillSwitch.IsActivated(LogInvalidTemplateTypeForPreviewerKillSwitchId, "3-29-2018", "Log invalte list template type when generating previewer url"))
				{
					ULS.SendTraceTag(36741260u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreviewerUrlForFile: Item is not in a document library. template = {0}", baseTemplate);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22053832u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreviewerUrlForFile: Couldn't build uri for file. Exception: '{0}'.", ex);
			}
		}
		return null;
	}

	internal static bool IsExistingGuestSharingValidationFlightEnabled()
	{
		if (SPContext.IsCurrentContextInitialized)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExistingGuestSharingValidation);
		}
		return false;
	}

	internal static bool IsEmailAuthenticationGuestUsersEnabled()
	{
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EmailAuthGuestUser) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingSupportsEmailAuthGuest))
		{
			if (SPCollaborationTypesHelper.GetTenantEmailAuthGuestsDisabled(SPContext.Current.SiteSubscription))
			{
				ULS.SendTraceTag(25256593u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled: Email Authentication Guest Users are disabled by tenant setting.");
				return false;
			}
			return true;
		}
		ULS.SendTraceTag(25256594u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled: Email Authentication Guest Users flights are not enabled.");
		return false;
	}

	internal static bool IsEmailAttestationFlightEnabled()
	{
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EmailAttestationAuthChecks))
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EmailAttestationPolicy);
		}
		return false;
	}

	internal static bool IsTOAAAllowOrganizationAccountSignInFlightEnabled()
	{
		if (SPContext.IsCurrentContextInitialized)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TOAAAllowOrganizationAccountSignIn);
		}
		return false;
	}

	internal static bool HasExistingGuestUsers(List<SPUserInfo> userInfos)
	{
		bool result = false;
		if (userInfos != null)
		{
			foreach (SPUserInfo userInfo in userInfos)
			{
				if (userInfo.IsExternalUser)
				{
					ULS.SendTraceTag(22358240u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.HasExistingGuestUsers: Found one existing external user in userInfos.");
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static bool IsOneNoteClassNotebookSectionGroup(SPFolder folder)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneNoteClasNotebookSectionGroupFixup) && folder != null && folder.Item != null)
		{
			return HasOneNoteNotebookSectionGroupFields(folder.Item);
		}
		return false;
	}

	internal static bool IsOneNoteClassNotebookSectionGroup(SPListItem item)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneNoteClasNotebookSectionGroupFixup) && item != null && item.Folder != null)
		{
			return HasOneNoteNotebookSectionGroupFields(item);
		}
		return false;
	}

	private static bool HasOneNoteNotebookSectionGroupFields(SPListItem item)
	{
		if (string.IsNullOrEmpty(item.ProgId) && item.Fields.ContainsField("Folder Type"))
		{
			string formattedValue = item.GetFormattedValue("Folder Type");
			if (!string.IsNullOrEmpty(formattedValue) && !formattedValue.Equals("Notebook", StringComparison.InvariantCultureIgnoreCase))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems))
				{
					SPFolder parentFolder = item.Folder.ParentFolder;
					return parentFolder != null && !string.IsNullOrEmpty(parentFolder.ProgID) && parentFolder.ProgID.Equals("OneNote.Notebook", StringComparison.InvariantCultureIgnoreCase);
				}
			}
		}
		return false;
	}

	internal static bool IsCrossTenantUserQueryFlightEnabled()
	{
		if (SPContext.IsCurrentContextInitialized)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TOAACrossTenantUserQuery);
		}
		return false;
	}

	internal static UserDirectoryInfo GetGuestUserByEmail(string email)
	{
		if (string.IsNullOrEmpty(email))
		{
			ULS.SendTraceTag(24994262u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - email is null or empty.");
			throw new ArgumentNullException("email");
		}
		string text = "";
		UserDirectoryInfo userDirectoryInfo = null;
		using (new SPMonitoredScope("GetGuestUserByEmail-SPSharingUtility.GetGuestUserByEmail", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingUtility.GetGuestUserByEmail", TaggingUtilities.ReserveTag(24994263u), TaggingUtilities.ReserveTag(24994264u), TaggingUtilities.ReserveTag(24994265u), SPComponentId.Sharing, SPFeatureId.Sharing_EmailAttestation, SPOperationId.Sharing_EmailAttestation_GetGuestUserByEmail);
			try
			{
				text = GetPortalUrlForGuestUser(email);
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(24994266u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - can not get portal url for user:{0}.", email);
					return null;
				}
				string uriString = string.Format(CultureInfo.InvariantCulture, "{0}/_api/SP.SharingUtility.GetUserDirectoryInfoByEmail(email='{1}')", new object[2]
				{
					text,
					SPHttpUtility.UrlKeyValueEncode(email)
				});
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(uriString));
				httpWebRequest.Method = "GET";
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.Accept = "application/json";
				SPOAuth2BearerCredentials tenantCredentials = null;
				SPSite sPSite = ((SPContext.Current != null) ? SPContext.Current.Site : null);
				if (sPSite != null)
				{
					SPServiceContext context = SPServiceContext.GetContext(sPSite);
					using (new SPServiceContextScope(context))
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							tenantCredentials = SPOAuth2BearerCredentials.Create();
						});
					}
					tenantCredentials.CrossTenant = true;
					httpWebRequest.PreAuthenticate = true;
					httpWebRequest.Credentials = tenantCredentials;
					httpWebRequest.Timeout = 60000;
					httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
					IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
					asyncResult.AsyncWaitHandle.WaitOne();
					using WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult);
					if (webResponse is HttpWebResponse httpWebResponse)
					{
						ULS.SendTraceTag(24994267u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - Response received from {0} HttpStatus: {1}:{2}.", text, httpWebResponse.StatusCode.ToString(), (httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription);
						using Stream stream = httpWebResponse.GetResponseStream();
						if (stream != null && stream.CanRead)
						{
							if (httpWebResponse.StatusCode == HttpStatusCode.OK)
							{
								DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(UserDirectoryInfo));
								userDirectoryInfo = dataContractJsonSerializer.ReadObject(stream) as UserDirectoryInfo;
								if (userDirectoryInfo != null)
								{
									ULS.SendTraceTag(24994268u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - found the guest user with email: {0} form tenant {1}. The user's netid is:{2}", email, text, userDirectoryInfo.NetId);
								}
								else
								{
									ULS.SendTraceTag(24994269u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - user with email:{0} not found.", email);
								}
								sPReliabilityMonitor.Success();
							}
							else
							{
								string text2 = "";
								using (StreamReader streamReader = new StreamReader(stream))
								{
									text2 = streamReader.ReadToEnd();
								}
								ULS.SendTraceTag(24994270u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - GetGuestUserByEmail response status code: {0}, status description: {1}, response string: {2}", httpWebResponse.StatusCode, (httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription, (text2 == null) ? "" : text2);
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994271u), "response status code is not OK");
							}
						}
						else
						{
							ULS.SendTraceTag(24994272u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - Unable to read response stream");
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994273u), "Unable to read response stream");
						}
					}
					else
					{
						ULS.SendTraceTag(24994274u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: no response received from portal:{0} for user email:{1}.", text, email);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994275u), "no response received");
					}
				}
				else
				{
					ULS.SendTraceTag(24994304u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: context site is null.");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994305u), "context site is null");
				}
			}
			catch (WebException ex)
			{
				ULS.SendTraceTag(24994306u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: error getting guest user by email:{0} in target tenant:{1}, exception:{2}.", email, text, ex.ToString());
				if (ex.Status == WebExceptionStatus.Timeout)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24994307u), ex);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994308u), ex);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(24994309u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: error getting guest user by email:{0} in target tenant:{1}, exception:{2}.", email, text, ex2.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994310u), ex2);
			}
		}
		return userDirectoryInfo;
	}

	internal static bool IsSameGuestUser(string primaryEmail, string otherEmail, string principalName = "")
	{
		bool flag = false;
		if (string.IsNullOrEmpty(primaryEmail) || string.IsNullOrEmpty(otherEmail))
		{
			ULS.SendTraceTag(24646161u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser:primaryEmail or otherEmail is null or empty.");
			return false;
		}
		if (string.Equals(primaryEmail, otherEmail, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
		}
		else
		{
			string portalUrlForGuestUser = GetPortalUrlForGuestUser(primaryEmail);
			if (!string.IsNullOrEmpty(portalUrlForGuestUser))
			{
				flag = IsSameGuestUser(portalUrlForGuestUser, primaryEmail, otherEmail, principalName);
			}
		}
		ULS.SendTraceTag(24646162u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.IsSameGuestUser: primaryEmail {0} and otherEmail {1} is same user ? {2}.", primaryEmail, otherEmail, flag);
		return flag;
	}

	private static bool IsSameGuestUser(string siteSubscriptionPortalUrl, string primaryEmail, string otherEmail, string principalName = "")
	{
		bool flag = false;
		if (string.IsNullOrEmpty(siteSubscriptionPortalUrl))
		{
			ULS.SendTraceTag(24646163u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - siteSubscriptionPortalUrl is null or empty.");
			throw new ArgumentNullException("siteSubscriptionPortalUrl");
		}
		if (string.IsNullOrEmpty(primaryEmail))
		{
			ULS.SendTraceTag(24646164u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - primaryEmail is null or empty.");
			throw new ArgumentNullException("primaryEmail");
		}
		if (string.IsNullOrEmpty(otherEmail))
		{
			ULS.SendTraceTag(24646165u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - otherEmail is null or empty.");
			throw new ArgumentNullException("otherEmail");
		}
		using (new SPMonitoredScope("Check same user by emails-SPSharingUtility.IsSameGuestUser", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			try
			{
				string text = "";
				if (!SPKillSwitch.IsActivated(QueryDirectoryUserByMultipleFieldsKillSwitchId, "2/9/2018", "QueryDirectoryUserByMultipleFieldsKillSwitch"))
				{
					if (principalName == null)
					{
						principalName = "";
						ULS.SendTraceTag(36234517u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - principalName is null.");
					}
					text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/SP.SharingUtility.ValidateSameUserEmails(primaryEmail='{1}', otherEmail='{2}', principalName='{3}')", siteSubscriptionPortalUrl, SPHttpUtility.UrlKeyValueEncode(primaryEmail), SPHttpUtility.UrlKeyValueEncode(otherEmail), SPHttpUtility.UrlKeyValueEncode(principalName));
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/SP.SharingUtility.ValidateSameUserEmails(primaryEmail='{1}', otherEmail='{2}')", new object[3]
					{
						siteSubscriptionPortalUrl,
						SPHttpUtility.UrlKeyValueEncode(primaryEmail),
						SPHttpUtility.UrlKeyValueEncode(otherEmail)
					});
				}
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(text));
				httpWebRequest.Method = "GET";
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.Accept = "application/json";
				SPOAuth2BearerCredentials tenantCredentials = null;
				SPSite sPSite = ((SPContext.Current != null) ? SPContext.Current.Site : null);
				if (sPSite != null)
				{
					SPServiceContext context = SPServiceContext.GetContext(sPSite);
					using (new SPServiceContextScope(context))
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							tenantCredentials = SPOAuth2BearerCredentials.Create();
						});
					}
					tenantCredentials.CrossTenant = true;
					httpWebRequest.PreAuthenticate = true;
					httpWebRequest.Credentials = tenantCredentials;
					httpWebRequest.Timeout = 60000;
					httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
					IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
					asyncResult.AsyncWaitHandle.WaitOne();
					using WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult);
					if (webResponse is HttpWebResponse httpWebResponse)
					{
						ULS.SendTraceTag(24646166u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - Response received from {0} HttpStatus: {1}:{2}.", siteSubscriptionPortalUrl, httpWebResponse.StatusCode.ToString(), (httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription);
						using Stream stream = httpWebResponse.GetResponseStream();
						if (stream != null && stream.CanRead)
						{
							if (httpWebResponse.StatusCode == HttpStatusCode.OK)
							{
								DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ValidateSameUserEmailsResponse));
								if (dataContractJsonSerializer.ReadObject(stream) is ValidateSameUserEmailsResponse validateSameUserEmailsResponse)
								{
									flag = validateSameUserEmailsResponse.Result;
									ULS.SendTraceTag(24646167u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - primaryEmail {0} and otherEmail {1} form tenant {2} is same user? {3}", primaryEmail, otherEmail, siteSubscriptionPortalUrl, flag);
								}
								else
								{
									ULS.SendTraceTag(24646168u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - Unable to read response object");
								}
							}
							else
							{
								string text2 = "";
								using (StreamReader streamReader = new StreamReader(stream))
								{
									text2 = streamReader.ReadToEnd();
								}
								ULS.SendTraceTag(24646169u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - ValidateSameUserEmails response status code: {0}, status description: {1}, response string: {2}", httpWebResponse.StatusCode, (httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription, (text2 == null) ? "" : text2);
							}
						}
						else
						{
							ULS.SendTraceTag(24646170u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - Unable to read response stream");
						}
					}
					else
					{
						ULS.SendTraceTag(24646171u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser: no response received from {0}.", siteSubscriptionPortalUrl);
					}
				}
				else
				{
					ULS.SendTraceTag(24646172u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser: context site is null.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24646173u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser: error validating guest user emails:{0}, {1} in target tenant:{2}, exception:{3}.", primaryEmail, otherEmail, siteSubscriptionPortalUrl, ex.ToString());
			}
		}
		return flag;
	}

	private static string GetPortalUrlForGuestUser(string email)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		if (string.IsNullOrEmpty(email))
		{
			ULS.SendTraceTag(24646174u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetPortalUrlForGuestUser: email is empty or null.");
			return null;
		}
		User val = null;
		string text = null;
		using (new SPMonitoredScope("Get guest user portal url by primary email SPSharingUtility.GetPortalUrlForGuestUser", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingUtility.GetPortalUrlForGuestUser", TaggingUtilities.ReserveTag(24994311u), TaggingUtilities.ReserveTag(24994312u), TaggingUtilities.ReserveTag(24994313u), SPComponentId.Sharing, SPFeatureId.Sharing_EmailAttestation, SPOperationId.Sharing_EmailAttestation_GetPortalUrlByEmail);
			try
			{
				if (SPContext.IsCurrentContextInitialized)
				{
					SPSite site = SPContext.Current.Site;
					SPServiceContext context = SPServiceContext.GetContext(site);
					using (new SPServiceContextScope(context))
					{
						DirectorySession directorySession = new DirectorySession(ClientType.TOAACrossTenantUserQuery, (DirectorySessionOptions)65536, (string)null);
						List<KeyValuePair<string, object>> propertyToSearch = new List<KeyValuePair<string, object>>
						{
							new KeyValuePair<string, object>(((BuiltInProperties)User.BuiltInSchema.Properties).Mail, email)
						};
						UserRequestSchema userSchema = new UserRequestSchema();
						((RequestSchema)userSchema).Properties.Add(User.BuiltInSchema.Properties.PortalUrl);
						IEnumerable<User> users = null;
						if (!SPKillSwitch.IsActivated(ElevateForGetPortalUrlKillSwitchId, "3/27/2018", "Sharing_ElevateForGetPortalUrlKillSwitchId"))
						{
							SecurityContext.RunAsProcess(delegate
							{
								users = directorySession.GetUsers((IEnumerable<KeyValuePair<string, object>>)propertyToSearch, (MatchOption)0, userSchema);
							});
						}
						else
						{
							users = directorySession.GetUsers((IEnumerable<KeyValuePair<string, object>>)propertyToSearch, (MatchOption)0, userSchema);
						}
						if (users == null || !users.Any())
						{
							ULS.SendTraceTag(24646175u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetPortalUrlForGuestUser:User not found from federated directory for guest user email: {0}", email);
						}
						else
						{
							val = users.FirstOrDefault();
							if (string.IsNullOrEmpty(val.PortalUrl))
							{
								ULS.SendTraceTag(24646176u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetPortalUrlForGuestUser:User PortalUrl Property not retrieved from federated directory for guest user email: {0}, ContextSiteId: {1}, ContextSiteSubscriptionId: {2}", email, site.ID.ToString(), (site.SiteSubscription == null) ? "" : site.SiteSubscription.Id.Id.ToString());
							}
							else
							{
								text = val.PortalUrl;
								ULS.SendTraceTag(24646177u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetPortalUrlForGuestUser: guest user: {0} portal url: {1}.", email, text);
							}
						}
					}
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "SPSharingUtility.GetPortalUrlForGuestUser:Failed to load guest User and Properties. email: '{0}'. Exception: '{1}'", new object[2]
				{
					email,
					ex.ToString()
				});
				ULS.SendTraceTag(24646178u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, output);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994314u), ex);
			}
		}
		return text;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.AllowCrossTenantCall, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static bool ValidateSameUserEmails(string primaryEmail, string otherEmail, string principalName = "")
	{
		if (!SPClaimsUtility.IsCrossTenantCall())
		{
			ULS.SendTraceTag(24646179u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateSameUserEmails - API was called with a token that is not cross tenant.");
			throw new UnauthorizedAccessException("Only Cross-Tenant calls are allowed for this API");
		}
		ULS.SendTraceTag(36287115u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: try to query the user by email:{0} or principal name:{1}. Email to match:{2}.", (primaryEmail == null) ? "" : primaryEmail, (principalName == null) ? "" : principalName, (otherEmail == null) ? "" : otherEmail);
		bool flag = false;
		if (IsCrossTenantUserQueryFlightEnabled())
		{
			if (string.IsNullOrEmpty(primaryEmail))
			{
				ULS.SendTraceTag(24646208u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateSameUserEmails: primaryEmail is null or empty");
				throw new ArgumentNullException("primaryEmail");
			}
			if (string.IsNullOrEmpty(otherEmail))
			{
				ULS.SendTraceTag(24646209u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateSameUserEmails: otherEmail is null or empty");
				throw new ArgumentNullException("otherEmail");
			}
			if (string.Equals(primaryEmail, otherEmail, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else
			{
				Collection<string> userOtherEmailsInDirectory = GetUserOtherEmailsInDirectory(primaryEmail, principalName);
				if (userOtherEmailsInDirectory != null && userOtherEmailsInDirectory.Count > 0)
				{
					ULS.SendTraceTag(24646210u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: found {0} other emails for primary email:{1}.", userOtherEmailsInDirectory.Count, primaryEmail);
					foreach (string item in userOtherEmailsInDirectory)
					{
						if (string.Equals(otherEmail, item, StringComparison.OrdinalIgnoreCase) || (item.IndexOf(":") >= 0 && string.Equals(otherEmail, item.Substring(item.IndexOf(":") + 1), StringComparison.OrdinalIgnoreCase)))
						{
							flag = true;
							break;
						}
					}
				}
				else
				{
					ULS.SendTraceTag(24646211u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: other emails are not found.");
				}
			}
			ULS.SendTraceTag(24646212u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: primaryEmail {0} and otherEmail {1} are from the same user? {2}.", primaryEmail, otherEmail, flag);
		}
		else
		{
			ULS.SendTraceTag(24646213u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSharingUtility.ValidateSameUserEmails: flight CrossTenantUserQuery is not enabled.");
		}
		return flag;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.AllowCrossTenantCall, IsBeta = true, Internal = true)]
	internal static UserDirectoryInfo GetUserDirectoryInfoByEmail(string email)
	{
		if (!SPClaimsUtility.IsCrossTenantCall())
		{
			ULS.SendTraceTag(24646214u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail - API was called with a token that is not cross tenant.");
			throw new UnauthorizedAccessException("Only Cross-Tenant calls are allowed for this API");
		}
		UserDirectoryInfo userDirectoryInfo = null;
		if (IsCrossTenantUserQueryFlightEnabled())
		{
			if (string.IsNullOrEmpty(email))
			{
				ULS.SendTraceTag(24646215u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: email is null or empty");
				throw new ArgumentNullException("email");
			}
			try
			{
				User userByEmail = GetUserByEmail(email);
				if (userByEmail != null)
				{
					ULS.SendTraceTag(24646216u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: found user with primary email:{0}, user netid:{1}", email, (userByEmail.NetId == null) ? "" : userByEmail.NetId);
					userDirectoryInfo = new UserDirectoryInfo();
					userDirectoryInfo.Name = userByEmail.DisplayName;
					userDirectoryInfo.NetId = userByEmail.NetId;
					userDirectoryInfo.PrincipalName = userByEmail.PrincipalName;
					userDirectoryInfo.PrimaryEmail = userByEmail.PrimarySMTPAddress;
				}
				else
				{
					ULS.SendTraceTag(24646217u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: user with email {0} is not found.", email);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24646218u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: error getting user by email:{0}, exception:{1}.", email, ex.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(24646219u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSharingUtility.GetUserDirectoryInfoByEmail: flight CrossTenantUserQuery is not enabled.");
		}
		return userDirectoryInfo;
	}

	private static User GetUserByEmail(string email, string principalName = "")
	{
		//IL_029d: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(email))
		{
			ULS.SendTraceTag(24646220u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail: email is null or empty");
			throw new ArgumentNullException(email);
		}
		ULS.SendTraceTag(36287116u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserByEmail: try to query the user by email:{0} or principal name:{1}.", (email == null) ? "" : email, (principalName == null) ? "" : principalName);
		IEnumerable<User> users;
		using (new SPMonitoredScope("Get user by primary email-SPSharingUtility.GetUserByEmail", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			ULS.SendTraceTag(24646221u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Start to get user by email: {0}", email);
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingUtility.GetUserByEmail", TaggingUtilities.ReserveTag(24646222u), TaggingUtilities.ReserveTag(24646223u), TaggingUtilities.ReserveTag(24646224u), SPComponentId.Sharing, SPFeatureId.Sharing_EmailAttestation, SPOperationId.Sharing_EmailAttestation_GetUserByEmail);
			UserRequestSchema val = new UserRequestSchema();
			((RequestSchema)val).Properties.Add(((BuiltInProperties)User.BuiltInSchema.Properties).DisplayName);
			((RequestSchema)val).Properties.Add(User.BuiltInSchema.Properties.ProxyAddresses);
			((RequestSchema)val).Properties.Add(User.BuiltInSchema.Properties.NetId);
			((RequestSchema)val).Properties.Add(((BuiltInProperties)User.BuiltInSchema.Properties).PrincipalName);
			((RequestSchema)val).Properties.Add(User.BuiltInSchema.Properties.PrimarySMTPAddress);
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (!SPKillSwitch.IsActivated(QueryDirectoryUserByMultipleFieldsKillSwitchId, "2/9/2018", "QueryDirectoryUserByMultipleFieldsKillSwitch"))
				{
					ULS.SendTraceTag(36234518u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail: Try to get user by email: {0} or principalName:{1}.", email, (principalName == null) ? "" : principalName);
					dictionary.Add(DirectoryObject.BuiltInSchema.Properties.Mail, email);
					dictionary.Add(User.BuiltInSchema.Properties.PrimarySMTPAddress, email);
					Collection<string> collection = new Collection<string>();
					collection.Add(string.Format(CultureInfo.InvariantCulture, "SMTP:{0}", new object[1] { email }));
					Collection<string> value = collection;
					dictionary.Add(User.BuiltInSchema.Properties.ProxyAddresses, value);
					if (!string.IsNullOrEmpty(principalName))
					{
						dictionary.Add(((BuiltInProperties)User.BuiltInSchema.Properties).PrincipalName, principalName);
					}
				}
				else
				{
					dictionary.Add(DirectoryObject.BuiltInSchema.Properties.Mail, email);
				}
				DirectorySession val2 = new DirectorySession(ClientType.TOAACrossTenantUserQuery);
				users = val2.GetUsers((IEnumerable<KeyValuePair<string, object>>)dictionary, (MatchOption)0, val);
			}
			catch (FederatedDirectoryThrottledException ex)
			{
				FederatedDirectoryThrottledException ex2 = ex;
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24646225u), (Exception)(object)ex2);
				ULS.SendExceptionTag(24646226u, ULSCat.msoulscat_WSS_DocumentSharing, (Exception)(object)ex2, "SPSharingUtility.GetUserByEmail: get user request is throttled by Federated Directory service. Email:{0}.", email);
				throw;
			}
			catch (Exception ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24646227u), ex3);
				ULS.SendExceptionTag(24646228u, ULSCat.msoulscat_WSS_DocumentSharing, ex3, "SPSharingUtility.GetUserByEmail: Failed to find user with primary email:{0}.", email);
				throw;
			}
			sPReliabilityMonitor.Success();
		}
		if (users == null || !users.Any())
		{
			ULS.SendTraceTag(24646229u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail. User not Found.");
			return null;
		}
		if (users.Count() > 1)
		{
			ULS.SendTraceTag(24646230u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail. found {0} users by email: {1}.", users.Count(), email);
			throw new InvalidOperationException("Found more than one matching user for user email:" + email);
		}
		ULS.SendTraceTag(24646231u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserByEmail. found one user for email: {0}.", email);
		return users.First();
	}

	private static Collection<string> GetUserOtherEmailsInDirectory(string email, string principalName = "")
	{
		if (string.IsNullOrEmpty(email))
		{
			ULS.SendTraceTag(24646232u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserOtherEmailsInDirectory: email is null or empty");
			throw new ArgumentNullException(email);
		}
		Collection<string> collection = null;
		try
		{
			User userByEmail = GetUserByEmail(email, principalName);
			if (userByEmail != null)
			{
				collection = userByEmail.ProxyAddresses;
			}
			else
			{
				ULS.SendTraceTag(24646233u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserOtherEmailsInDirectory: can not find user with email:{0}.", email);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24646234u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserOtherEmailsInDirectory. can not find user by email:{0}, exception:{1}.", email, ex.ToString());
		}
		if (collection == null)
		{
			collection = new Collection<string>();
		}
		ULS.SendTraceTag(24646235u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserOtherEmailsInDirectory. found {0} other email for user with email:{1}.", collection.Count, email);
		return collection;
	}
}
