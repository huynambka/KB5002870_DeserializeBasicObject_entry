using System;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.ClaimProviders;

internal static class ClaimProvider
{
	private const char _separator = ':';

	internal static string UserEntityType => SPClaimEntityTypes.User;

	internal static string UserClaimType => SPClaimTypes.UserIdentifier;

	internal static string UserClaimValueType => "http://www.w3.org/2001/XMLSchema#string";

	internal static string DistributionListEntityType => SPClaimEntityTypes.DistributionList;

	internal static string DistributionListClaimType => SPClaimTypes.DistributionListClaimType;

	internal static string DistributionListClaimValueType => "http://www.w3.org/2001/XMLSchema#string";

	[Obsolete("This property is no longer supported.")]
	internal static string OrganizationEntityType => ClaimEntityTypes.OrganizationEntityType;

	[Obsolete("This property is no longer supported.")]
	internal static string OrganizationClaimType => ClaimTypes.OrganizationClaimType;

	[Obsolete("This property is no longer supported.")]
	internal static string OrganizationClaimValueType => "http://www.w3.org/2001/XMLSchema#string";

	internal static string SecurityGroupClaimType => "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";

	internal static string SecurityGroupClaimValueType => "http://www.w3.org/2001/XMLSchema#string";

	internal static string SecurityGroupEntityType => SPClaimEntityTypes.SecurityGroup;

	internal static string AudienceClaimType => ClaimTypes.AudienceClaimType;

	internal static string AudienceClaimValueType => "http://www.w3.org/2001/XMLSchema#string";

	internal static string AudienceEntityType => ClaimEntityTypes.AudienceEntityType;

	internal static bool IsUserProfileApplicationAvailable(SPServiceContext serviceContext)
	{
		if (serviceContext == (SPServiceContext)null || !UserProfileApplicationProxy.IsAvailable(serviceContext))
		{
			return false;
		}
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(serviceContext);
		try
		{
			if (proxy.IsClaimProvider.HasValue)
			{
				return proxy.IsClaimProvider.Value;
			}
			if (!proxy.IsInitialDataPopulated)
			{
				return false;
			}
		}
		catch (UserProfileException ex)
		{
			ULS.SendTraceTag(1668101938u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ClaimProvider.IsUserProfileApplicationAvailable failed: {0}", ex);
			return false;
		}
		return true;
	}

	internal static SPServiceContext GetServiceContextFromUri(Uri context)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		SPSite val = null;
		SPServiceContext result = null;
		if (HttpContext.Current != null && HttpContext.Current.User != null)
		{
			val = SPControl.GetContextSite(HttpContext.Current);
			if (val != null && !context.Equals(new Uri(val.Url)))
			{
				val = null;
			}
			else
			{
				result = SPServiceContext.GetContext(val);
			}
		}
		if (val == null)
		{
			try
			{
				val = new SPSite(context.OriginalString);
			}
			catch (FileNotFoundException)
			{
				val = null;
			}
			if (val != null)
			{
				SPSite val2 = val;
				try
				{
					result = SPServiceContext.GetContext(val);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		return result;
	}

	internal static UserProfile GetUserProfileFromClaim(SPServiceContext serviceContext, SPClaim entity)
	{
		if ((SPServiceContext)null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		UserProfileManager manager = new UserProfileManager(serviceContext, IgnoreUserPrivacy: false);
		return GetUserProfileFromClaim(manager, entity);
	}

	internal static UserProfile GetUserProfileFromClaim(UserProfileManager manager, SPClaim entity)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (manager == null)
		{
			throw new ArgumentNullException("manager");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		UserProfile user = null;
		string userIdentifier = null;
		if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, entity.ClaimType))
		{
			userIdentifier = entity.Value;
		}
		else if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, entity.ClaimType))
		{
			userIdentifier = entity.Value;
		}
		else
		{
			userIdentifier = entity.Value;
			ULS.SendTraceTag(1664707939u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Claim type '{0}' received for get user profile with value '{1}'.", new object[2] { entity.ClaimType, entity.Value }));
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					user = manager.GetUserProfile(userIdentifier);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (UserNotFoundException)
		{
			user = null;
			ULS.SendTraceTag(1634481459u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "User '{0}' does not exist in the user profile database.", new object[1] { entity.Value }));
		}
		return user;
	}

	private static string MakeProfilePickerEntityKey(ProfileType profileType, string profileIdentity)
	{
		return profileType.ToString() + ':' + profileIdentity;
	}

	internal static void GetProfileIdentityFromPickerEntityKey(string key, out ProfileType profileType, out string profileIdentity)
	{
		int num = key.IndexOf(':');
		if (num < 0)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8064));
		}
		profileType = (ProfileType)Enum.Parse(typeof(ProfileType), key.Substring(0, num), ignoreCase: true);
		profileIdentity = key.Substring(checked(num + 1));
	}

	internal static string GetProfileValue(ProfileBase profile, string propertyName)
	{
		string text = null;
		ProfileValueCollectionBase profileValueCollectionBase = null;
		profileValueCollectionBase = profile.GetProfileValueCollection(propertyName);
		if (profileValueCollectionBase != null)
		{
			text = profileValueCollectionBase.Value as string;
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}

	internal static SPClaim CreateClaim(UserProfile user)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		return new SPClaim(UserClaimType, (string)user.GetProfileValueCollection("AccountName").Value, UserClaimValueType, SPOriginalIssuers.Format((SPOriginalIssuerType)99, ClaimProviderNames.PeopleAndOrganization));
	}

	[Obsolete("This method is no longer supported.")]
	internal static SPClaim CreateClaim(OrganizationProfile organization)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		if (organization == null)
		{
			throw new ArgumentNullException("organization");
		}
		return new SPClaim(OrganizationClaimType, Convert.ToString(organization.ID, CultureInfo.InvariantCulture), OrganizationClaimValueType, SPOriginalIssuers.Format((SPOriginalIssuerType)99, ClaimProviderNames.PeopleAndOrganization));
	}

	internal static SPClaim CreateClaim(MemberGroup group)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		if (group == null)
		{
			throw new ArgumentNullException("group");
		}
		SPClaim result = null;
		if (group.IsSecurityGroup)
		{
			result = new SPClaim(SecurityGroupClaimType, group.RecordId.ToString(CultureInfo.InvariantCulture), SecurityGroupClaimValueType, SPOriginalIssuers.Format((SPOriginalIssuerType)99, ClaimProviderNames.PeopleAndOrganization));
		}
		else if (group.IsDistributionList)
		{
			result = new SPClaim(DistributionListClaimType, group.RecordId.ToString(CultureInfo.InvariantCulture), DistributionListClaimValueType, SPOriginalIssuers.Format((SPOriginalIssuerType)99, ClaimProviderNames.PeopleAndOrganization));
		}
		return result;
	}

	internal static SPClaim CreateClaim(Microsoft.Office.Server.Audience.Audience audience)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (audience == null)
		{
			throw new ArgumentNullException("audience");
		}
		return new SPClaim(AudienceClaimType, audience.AudienceID.ToString(), AudienceClaimValueType, SPOriginalIssuers.Format((SPOriginalIssuerType)99, ClaimProviderNames.PeopleAndOrganization));
	}

	internal static void FillPickerEntity(ProfileBase profile, PickerEntity result)
	{
		if (profile == null)
		{
			throw new ArgumentNullException("profile");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		UserProfile userProfile = profile as UserProfile;
		OrganizationProfile organizationProfile = profile as OrganizationProfile;
		MemberGroup memberGroup = profile as MemberGroup;
		if (userProfile != null)
		{
			FillPickerEntity(userProfile, result);
		}
		else if (organizationProfile != null)
		{
			FillPickerEntity(organizationProfile, result);
		}
		else if (memberGroup != null)
		{
			FillPickerEntity(memberGroup, result);
		}
	}

	[Obsolete("This method is no longer supported.")]
	private static void FillPickerEntity(OrganizationProfile organization, PickerEntity result)
	{
		long membersCount = organization.MembersCount;
		result.Claim = CreateClaim(organization);
		result.Key = MakeProfilePickerEntityKey(organization.ProfileType, organization.ID.ToString());
		result.EntityType = OrganizationEntityType;
		result.DisplayText = GetProfileValue(organization, "PreferredName");
		result.HierarchyIdentifier = organization.ID;
		UserProfile[] leaders = organization.GetLeaders();
		string text = string.Empty;
		if (leaders != null)
		{
			bool flag = true;
			UserProfile[] array = leaders;
			foreach (UserProfile userProfile in array)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					text += ", ";
				}
				text += (string)userProfile["PreferredName"].Value;
			}
		}
		result.EntityData[EntityDataKeys.Leaders] = text;
		result.EntityData[EntityDataKeys.Picture] = GetProfileValue(organization, "SPS-LogoURL");
		result.EntityData[EntityDataKeys.MemberCount] = membersCount.ToString(CultureInfo.InvariantCulture);
		result.IsResolved = true;
	}

	private static PickerEntity FillPickerEntity(UserProfile user, PickerEntity result)
	{
		result.Claim = CreateClaim(user);
		result.Key = MakeProfilePickerEntityKey(user.ProfileType, GetProfileValue(user, "AccountName"));
		result.EntityType = UserEntityType;
		result.DisplayText = GetProfileValue(user, "PreferredName");
		result.Description = GetProfileValue(user, "AccountName");
		result.HierarchyIdentifier = GetProfileValue(user, "AccountName");
		result.EntityData[PeopleEditorEntityDataKeys.JobTitle] = GetProfileValue(user, "Title");
		result.EntityData[PeopleEditorEntityDataKeys.Email] = GetProfileValue(user, "WorkEmail");
		result.EntityData[PeopleEditorEntityDataKeys.SIPAddress] = GetProfileValue(user, "SPS-SipAddress");
		result.EntityData[EntityDataKeys.Location] = GetProfileValue(user, "SPS-Location");
		result.EntityData[EntityDataKeys.Picture] = GetProfileValue(user, "PictureURL");
		result.IsResolved = true;
		return result;
	}

	private static void FillPickerEntity(MemberGroup group, PickerEntity result)
	{
		FillPickerEntity(group, includesDistributionLists: true, includesSecurityGroup: true, result);
	}

	internal static void FillPickerEntity(MemberGroup group, bool includesDistributionLists, bool includesSecurityGroup, PickerEntity result)
	{
		if (group == null)
		{
			throw new ArgumentNullException("group");
		}
		result.Claim = CreateClaim(group);
		result.Key = MakeProfilePickerEntityKey(group.ProfileType, group.RecordId.ToString(CultureInfo.InvariantCulture));
		if (includesSecurityGroup && group.IsSecurityGroup)
		{
			result.EntityType = SecurityGroupEntityType;
		}
		else if (includesDistributionLists && group.IsDistributionList)
		{
			result.EntityType = DistributionListEntityType;
		}
		result.DisplayText = group.DisplayName;
		result.EntityData[PeopleEditorEntityDataKeys.Email] = group.MailNickName;
		result.EntityData[EntityDataKeys.MemberCount] = Convert.ToString(group.Count, CultureInfo.InvariantCulture);
		result.EntityData[EntityDataKeys.Description] = group.Description;
		result.IsResolved = true;
	}

	internal static void FillPickerEntity(Microsoft.Office.Server.Audience.Audience audience, PickerEntity result)
	{
		if (audience == null)
		{
			throw new ArgumentNullException("audience");
		}
		SPClaim val = CreateClaim(audience);
		if (val != null)
		{
			result.Claim = val;
			result.Key = audience.AudienceID.ToString();
			result.EntityType = AudienceEntityType;
			result.DisplayText = audience.AudienceName;
			result.EntityData[EntityDataKeys.MemberCount] = Convert.ToString(audience.MemberShipCount, CultureInfo.InvariantCulture);
			result.EntityData[EntityDataKeys.Description] = audience.AudienceDescription;
			result.IsResolved = true;
		}
	}
}
