using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "User", ServerTypeId = "{ae70d2a4-ec46-4ed9-9b1e-9d0245754463}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "LoginName", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", PutUpdateMethodClientName = "Update", SampleUrl = "{apiroot}/web/sitegroups({groupid})/users({loginname})")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPUser : SPPrincipal
{
	private static Guid LogExcepitonOnUserIdFailure = new Guid("949D29C1-AB82-4B3C-9462-3C6C750DF081");

	private static Guid CleanLogOnEmailWithoutFallBackKillSwitch = new Guid("14FA70A6-1498-4705-8680-1191440C6F62");

	private string m_sipAddress;

	private string m_strInternalIdentifier;

	private uint m_IdToQuery;

	private string m_strSID;

	private string m_strEmail;

	private SPUserCollectionType m_userCollectionType;

	private SPAlertCollection m_Alerts;

	private SPRegionalSettings m_spRegionalSettings;

	private SPLanguageSettings m_spLanguageSettings;

	private bool m_isWindowsAccount;

	private bool m_spRegionalSettingsInitialized;

	private bool m_isSiteAuditor;

	private SPUserIdInfo m_userIdInfo;

	private SPUserCollection m_parentCollection;

	private SPUserCollectionFlags m_ucf;

	private bool m_isSiteAdminChanged;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private Dictionary<string, string> Details => m_Details.Value;

	[ClientCallable(Name = "Title")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	public override string Name
	{
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
		get
		{
			return (string)GetField(2u);
		}
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
		set
		{
			SPGlobal.FilterBlankSize(value, 255, "Name");
			if (Name != value)
			{
				SetField(2u, value);
				Details["Name"] = value;
			}
		}
	}

	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "If the user is a domain group this MUST be SPPrincipalType.SecurityGroup. Otherwise it MUST be SPPrincipalType.User.")]
	[ClientCallable]
	internal override SPPrincipalType PrincipalType
	{
		get
		{
			if (IsDomainGroup)
			{
				return SPPrincipalType.SecurityGroup;
			}
			return SPPrincipalType.User;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = 255)]
	[ClientCallable]
	public string Email
	{
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
		get
		{
			return (string)GetField(4u);
		}
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			SPGlobal.FilterNullSize(value, 255, "Email");
			if (Email != value)
			{
				SetField(4u, value);
				Details["Email"] = value;
			}
		}
	}

	internal string EmailWithFallback
	{
		get
		{
			string upn = Email;
			if (!SPKillSwitch.IsActivated(CleanLogOnEmailWithoutFallBackKillSwitch, "10/11/2017", "Fix misleading log message.") && !string.IsNullOrEmpty(upn))
			{
				ULS.SendTraceTag(25048591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No need to fall back. Email: '{0}', SiteID: '{1}'.", upn, (m_web != null) ? m_web.Site.ID : Guid.Empty);
			}
			else if (string.IsNullOrEmpty(upn) && !string.IsNullOrEmpty(LoginName) && m_web != null)
			{
				try
				{
					ULS.SendTraceTag(5792388u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User {0} with Id = {1} does not have an email address on SiteId = {2}.", LoginName, ID, m_web.Site.ID);
					SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipalInternal(m_web, null, null, LoginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.Windows | SPPrincipalSource.MembershipProvider | SPPrincipalSource.RoleProvider, null, inputIsEmailOnly: false, alwaysAddWindowsResolver: true);
					if (sPPrincipalInfo != null)
					{
						ULS.SendTraceTag(5792389u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Resolving user {0} found address {1}", LoginName, (!string.IsNullOrEmpty(sPPrincipalInfo.Email)) ? sPPrincipalInfo.Email : "EMPTY");
						if (!string.IsNullOrWhiteSpace(sPPrincipalInfo.Email))
						{
							upn = sPPrincipalInfo.Email;
						}
						else
						{
							ULS.SendTraceTag(5792390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User's email could not be resolved");
						}
					}
					else
					{
						ULS.SendTraceTag(5792391u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User {0} could not be resolved", LoginName);
					}
					if (string.IsNullOrEmpty(upn) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SharingEmailFallbackToUpn))
					{
						if (TryDecodeLoginNameClaim(out upn))
						{
							ULS.SendTraceTag(7161810u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.EmailWithFallback: Successfully got email from login name. Login name: '{0}' Email: '{1}'", LoginName, upn);
						}
						else
						{
							ULS.SendTraceTag(7161811u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.EmailWithFallback: Failed to get email from login name. Login name: '{0}'", LoginName);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5792392u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error in retrieving user information for user {0}, with id = {1}, on siteId = {2}.  Error: {3}", LoginName, ID, m_web.Site.ID, ex.Message);
				}
			}
			else
			{
				ULS.SendTraceTag(5792393u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Email: {0}, LoginName: {1}, SiteID: {2}", (!string.IsNullOrWhiteSpace(upn)) ? upn : "null", (!string.IsNullOrWhiteSpace(LoginName)) ? LoginName : "[[No Value]]", (m_web != null) ? m_web.Site.ID : Guid.Empty);
			}
			return upn;
		}
	}

	internal string SipAddress
	{
		get
		{
			if (m_sipAddress == null)
			{
				SPListItem itemByIdSelectedFields = base.ParentWeb.SiteUserInfoList.GetItemByIdSelectedFields(ID, "SipAddress");
				if (itemByIdSelectedFields != null)
				{
					m_sipAddress = (string)itemByIdSelectedFields["SipAddress"];
				}
			}
			return m_sipAddress;
		}
	}

	public string Notes
	{
		get
		{
			return (string)GetField(5u);
		}
		set
		{
			SPGlobal.FilterNullSize(value, 1023, "Notes");
			if (Notes != value)
			{
				SetField(5u, value);
				Details["Notes"] = value;
			}
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)]
	[ClientCallable]
	public override string LoginName
	{
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
		get
		{
			return (string)GetField(3u);
		}
	}

	[ClientCallable]
	public SPGroupCollection Groups
	{
		get
		{
			if (!m_bDataInitialized)
			{
				InitMember();
			}
			if (m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			return new SPGroupCollection(m_web, this, null, null, ownedGroups: false, SPGroupCollectionType.GRCT_User);
		}
	}

	public SPGroupCollection OwnedGroups
	{
		get
		{
			if (!m_bDataInitialized)
			{
				InitMember();
			}
			if (m_arrMembersData == null)
			{
				throw new ArgumentException();
			}
			return new SPGroupCollection(m_web, this, null, null, ownedGroups: true, SPGroupCollectionType.GRCT_User);
		}
	}

	[ClientCallable(Name = "Id")]
	public override int ID
	{
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
		get
		{
			return (int)GetField(0u);
		}
	}

	internal string CanonicalId => SPObjectFactory.GetUserCanonicalId(this);

	internal SPUserCollection ParentCollection
	{
		get
		{
			return m_parentCollection;
		}
		set
		{
			m_parentCollection = value;
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public byte[] RawSid
	{
		get
		{
			if (m_isWindowsAccount)
			{
				return GetBinaryId();
			}
			return null;
		}
	}

	internal Guid SiteId => m_web.Site.ID;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string Sid
	{
		get
		{
			string result = string.Empty;
			if (m_isWindowsAccount)
			{
				byte[] rawSid = RawSid;
				if (rawSid != null && rawSid.Length > 0)
				{
					result = SPGlobal.ConvertSidToStringSid(rawSid);
				}
			}
			return result;
		}
	}

	public string SystemUserKey
	{
		get
		{
			if (m_isWindowsAccount)
			{
				return GetStringSidFromRawSid(LoginName, RawSid);
			}
			byte[] rgb = (byte[])GetField(1u);
			return SPUtility.StringFromByteArray(rgb);
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPUserIdInfo UserId
	{
		get
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Expected O, but got Unknown
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Expected O, but got Unknown
			if (m_userIdInfo == null)
			{
				string text = string.Empty;
				string text2 = string.Empty;
				byte[] array = (byte[])GetField(1u);
				if (m_isWindowsAccount)
				{
					if (!IsShareByEmailGuestUser && !IsShareByLinkGuestUser)
					{
						text = GetStringSidFromRawSid(LoginName, array);
						if (!SPIdentityModelMigration.UseDotNetIdentityCodePath)
						{
							Claim val = new Claim(SPClaimTypes.IdentityProvider, SPIdentityProviderTypes.Windows, SPClaimValueTypes.String, SPIdentityProviderTypes.Windows, SPIdentityProviderTypes.Windows);
							Claim val2 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(val);
							if (val2 == null)
							{
								ULS.SendTraceTag(2130380u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Identity provider of claim type:'{0}' and claim value:'{1}' doesn't have any matching authentication claim mapping rules. Settting NameIdIssuer to un-mapped identityprovider claim", val.ClaimType, val.Value);
								val2 = SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(val);
							}
							text2 = val2.Value;
						}
					}
				}
				else if (!IsApplicationPrincipal && !IsDomainGroup && !IsShareByEmailGuestUser && !IsShareByLinkGuestUser)
				{
					SPClaim sPClaim = null;
					string text3 = null;
					try
					{
						text3 = SPUtility.StringFromByteArray(array);
						sPClaim = SPClaimEncodingManager.DecodeClaim(text3);
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(LogExcepitonOnUserIdFailure, "5/8/2017", "Log extra data on user key error."))
						{
							ULS.SendTraceTag(22913670u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not decoded user key. Id: '{0}', UserKey: '{1}', Exception: '{2}'.", ID, text3 ?? string.Empty, ex);
						}
						throw;
					}
					text = sPClaim.Value;
					if (!SPIdentityModelMigration.UseDotNetIdentityCodePath)
					{
						Claim val3 = new Claim(SPClaimTypes.IdentityProvider, sPClaim.OriginalIssuer, SPClaimValueTypes.String, sPClaim.OriginalIssuer, sPClaim.OriginalIssuer);
						Claim val4 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(val3);
						if (val4 == null)
						{
							ULS.SendTraceTag(2130381u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Identity provider of claim type:'{0}' and claim value:'{1}' doesn't have any matching authentication claim mapping rules. Settting NameIdIssuer to un-mapped identityprovider claim", val3.ClaimType, val3.Value);
							val4 = SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(val3);
						}
						text2 = val4.Value;
					}
				}
				if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
				{
					text = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(text);
					m_userIdInfo = new SPUserIdInfo(text, text2);
				}
			}
			return m_userIdInfo;
		}
	}

	[ClientCallable]
	public bool IsSiteAdmin
	{
		get
		{
			if (CurrentUserIsSiteAuditorOnWeb)
			{
				return bIsSiteAdmin();
			}
			return false;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			if (m_web.UserIsSiteAdmin)
			{
				if (value != IsSiteAdmin)
				{
					m_isSiteAdminChanged = true;
					Details["IsSiteAdmin"] = Convert.ToString(value);
				}
				SetField(6u, value);
				return;
			}
			throw new SPException(SPResource.GetString("NeedToBeSiteAdmin"));
		}
	}

	public bool IsSiteAuditor
	{
		get
		{
			if (CurrentUserIsSiteAuditorOnWeb)
			{
				return bIsSiteAuditor();
			}
			return false;
		}
	}

	private bool CurrentUserIsSiteAuditorOnWeb
	{
		get
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					return m_web.UserIsSiteAuditor;
				}
				catch (UnauthorizedAccessException)
				{
				}
				return false;
			}
		}
	}

	public bool IsDomainGroup => (bool)GetField(7u);

	public bool IsApplicationPrincipal => (Flags & 1) != 0;

	internal bool IsConfidential => (Flags & 0x40) != 0;

	internal bool IsHidden
	{
		get
		{
			return (Flags & 0x80) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 128;
			}
			else
			{
				Flags &= -129;
			}
		}
	}

	public bool IsShareByLinkGuestUser
	{
		get
		{
			return (Flags & 0x10) != 0;
		}
		internal set
		{
			if (value)
			{
				Flags |= 16;
			}
			else
			{
				Flags &= -17;
			}
		}
	}

	internal bool IsSharingLinkClaim
	{
		get
		{
			if (IsDomainGroup)
			{
				return SPGuestSharingHelper.IsAnonymousGuestSharingClaim(LoginName);
			}
			return false;
		}
	}

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public override bool IsHiddenInUI => IsHidden;

	[ClientCallableProperty(SetProperty = false)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsShareByEmailGuestUser
	{
		get
		{
			return (Flags & 0x20) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 32;
			}
			else
			{
				Flags &= -33;
			}
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsEmailAuthenticationGuestUser
	{
		get
		{
			return false;
		}
		internal set
		{
			if (value)
			{
				Flags |= 1024;
			}
			else
			{
				Flags &= -1025;
			}
		}
	}

	public bool RequireRequestToken
	{
		get
		{
			return (Flags & 2) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 2;
			}
			else
			{
				Flags &= -3;
			}
		}
	}

	public bool AllowBrowseUserInfo
	{
		get
		{
			return (Flags & 4) == 0;
		}
		set
		{
			if (value)
			{
				Flags &= -5;
			}
			else
			{
				Flags |= 4;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsUserSettingsSyncedWithProvider
	{
		get
		{
			return (Flags & 8) != 0;
		}
		set
		{
			if (value)
			{
				Flags |= 8;
			}
			else
			{
				Flags &= -9;
			}
		}
	}

	internal int Flags
	{
		get
		{
			return (int)GetField(8u);
		}
		set
		{
			SetField(8u, value);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public SPAlertCollection Alerts
	{
		get
		{
			if (m_Alerts == null)
			{
				m_Alerts = new SPAlertCollection(m_web.Site, m_web, this);
			}
			return m_Alerts;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPUserToken UserToken => GetUserToken(refresh: false);

	private SPUserToken FreshUserToken => GetUserToken(refresh: true);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal byte[] ExtToken
	{
		get
		{
			if ((m_ucf & SPUserCollectionFlags.UCF_FetchExtToken) != SPUserCollectionFlags.UCF_Nil && GetField(10u) != null)
			{
				return (byte[])GetField(10u);
			}
			return null;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal DateTime ExtTokenLastUpdated
	{
		get
		{
			if ((m_ucf & SPUserCollectionFlags.UCF_FetchExtToken) != SPUserCollectionFlags.UCF_Nil && GetField(9u) != null)
			{
				string text = (string)GetField(9u);
				if (text.Length == 17)
				{
					try
					{
						int year = int.Parse(text.Substring(0, 4), CultureInfo.InvariantCulture);
						int month = int.Parse(text.Substring(4, 2), CultureInfo.InvariantCulture);
						int day = int.Parse(text.Substring(6, 2), CultureInfo.InvariantCulture);
						int hour = int.Parse(text.Substring(9, 2), CultureInfo.InvariantCulture);
						int minute = int.Parse(text.Substring(12, 2), CultureInfo.InvariantCulture);
						int second = int.Parse(text.Substring(15, 2), CultureInfo.InvariantCulture);
						return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
					}
					catch (FormatException)
					{
					}
				}
				return (DateTime)GetField(9u);
			}
			return DateTime.MinValue;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal byte[] STSToken
	{
		get
		{
			if ((m_ucf & SPUserCollectionFlags.UCF_FetchSTSToken) != SPUserCollectionFlags.UCF_Nil && GetField(11u) != null)
			{
				return (byte[])GetField(11u);
			}
			return null;
		}
	}

	internal byte[] DynamicClaims
	{
		get
		{
			if (GetField(12u) == null)
			{
				return null;
			}
			return (byte[])GetField(12u);
		}
	}

	internal DateTime DynamicClaimsLastUpdate
	{
		get
		{
			if (GetField(13u) == null)
			{
				return DateTime.MinValue;
			}
			string text = (string)GetField(13u);
			if (text.Length == 17)
			{
				try
				{
					int year = int.Parse(text.Substring(0, 4), CultureInfo.InvariantCulture);
					int month = int.Parse(text.Substring(4, 2), CultureInfo.InvariantCulture);
					int day = int.Parse(text.Substring(6, 2), CultureInfo.InvariantCulture);
					int hour = int.Parse(text.Substring(9, 2), CultureInfo.InvariantCulture);
					int minute = int.Parse(text.Substring(12, 2), CultureInfo.InvariantCulture);
					int second = int.Parse(text.Substring(15, 2), CultureInfo.InvariantCulture);
					return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
				}
				catch (FormatException)
				{
				}
			}
			return (DateTime)GetField(13u);
		}
	}

	internal long ClaimMapVersionAtLastUpdate
	{
		get
		{
			if (GetField(14u) == null)
			{
				return -1L;
			}
			return (long)GetField(14u);
		}
	}

	public SPRegionalSettings RegionalSettings
	{
		get
		{
			GetRegionalSettings();
			return m_spRegionalSettings;
		}
		set
		{
			if (RegionalSettings != value)
			{
				m_spRegionalSettings = value;
				Details["RegionalSettings"] = Convert.ToString(value);
			}
			if (m_spRegionalSettings != null)
			{
				m_spRegionalSettings.IsUserRegionalSetting = true;
				m_spRegionalSettings.IsDirty = true;
			}
			Update();
		}
	}

	public SPLanguageSettings LanguageSettings
	{
		get
		{
			if (m_spLanguageSettings == null)
			{
				if (!TryDetermineLanguageAndRegionSettingsForUser())
				{
					object pvarUserLanguageSettings = null;
					m_web.Request.GetUserLanguageSettings(m_web.Url, out pvarUserLanguageSettings);
					m_spLanguageSettings = new SPLanguageSettings((string[])pvarUserLanguageSettings);
				}
				HttpContext current = HttpContext.Current;
				m_spLanguageSettings.ClientLanguagesOverride = SPUtility.GetClientLanguagesOverride(current);
				m_spLanguageSettings.ClientLanguages = SPUtility.GetClientLanguages(current);
			}
			return m_spLanguageSettings;
		}
	}

	internal string ExternalSecurityStateToken => m_web.Request.GetExternalSecurityStateToken();

	internal SPUser(SPWeb web, SPSecurableObject scope, string strIdentifier, object[,] arrUsersData, uint index, int iByParamId, string strByParamSID, string strByParamEmail, SPUserCollectionType userCollectionType)
		: this(web, scope, strIdentifier, arrUsersData, index, iByParamId, strByParamSID, strByParamEmail, userCollectionType, SPUserCollectionFlags.UCF_Nil, isSiteAuditor: false)
	{
	}

	internal SPUser(SPWeb web, SPSecurableObject scope, string strIdentifier, object[,] arrUsersData, uint index, int iByParamId, string strByParamSID, string strByParamEmail, SPUserCollectionType userCollectionType, SPUserCollectionFlags ucf, bool isSiteAuditor)
		: base(web, scope, arrUsersData, index)
	{
		SPGlobal.FilterSize(strIdentifier, 251, "strIdentifier");
		m_strInternalIdentifier = strIdentifier;
		m_IdToQuery = (uint)iByParamId;
		if (!string.IsNullOrEmpty(strByParamSID))
		{
			m_strSID = strByParamSID;
		}
		else
		{
			m_strSID = null;
		}
		if (!string.IsNullOrEmpty(strByParamEmail))
		{
			m_strEmail = strByParamEmail;
		}
		else
		{
			m_strEmail = null;
		}
		m_userCollectionType = userCollectionType;
		m_ucf = ucf;
		if (!m_bDataInitialized)
		{
			InitMember();
		}
		m_isWindowsAccount = IsWindowsAccount(LoginName);
		m_isSiteAuditor = isSiteAuditor;
		m_isSiteAdminChanged = false;
	}

	internal static bool IsWindowsAccount(string loginName)
	{
		return loginName.IndexOf(':') == -1;
	}

	internal bool TryDecodeLoginNameClaim(out string upn)
	{
		bool result = false;
		upn = null;
		try
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(LoginName);
			if (sPClaim == null)
			{
				ULS.SendTraceTag(7161812u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryDecodeLoginNameClaim: Decoded claim from login name was null. Login name: '{0}'.", LoginName);
			}
			else if (!SPClaimTypes.Equals(sPClaim.ClaimType, SPClaimTypes.UserLogonName))
			{
				ULS.SendTraceTag(7161813u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryDecodeLoginNameClaim: Decoded claim from login name was not a user logon name claim. Login name: '{0}' Decoded claim: '{1}'.", LoginName, sPClaim.ToString(full: true));
			}
			else if (!SPUtility.IsValidEmailAddress(sPClaim.Value))
			{
				ULS.SendTraceTag(7161814u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryDecodeLoginNameClaim: Decoded claim value from login name was not a valid email. Login name: '{0}' Decoded claim: '{1}'.", LoginName, sPClaim.ToString(full: true));
			}
			else
			{
				upn = sPClaim.Value;
				result = true;
				ULS.SendTraceTag(7161815u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TryDecodeLoginNameClaim: Got a valid upn from the login name. Login name: '{0}' upn: '{1}'.", LoginName, upn);
			}
		}
		catch (Exception ex)
		{
			result = false;
			upn = null;
			ULS.SendTraceTag(7161816u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryDecodeLoginNameClaim: Failed to get upn from login name due to exception. Login name: '{0}' Exception: '{1}'.", LoginName, ex.ToString());
		}
		return result;
	}

	internal void GetXml(XmlTextWriter w)
	{
		GetXml(w, writeUserKey: false);
	}

	internal void GetXml(XmlTextWriter w, bool writeUserKey)
	{
		if (!m_bDataInitialized)
		{
			InitMember();
		}
		if (m_arrMembersData == null)
		{
			throw new ArgumentException("m_arrMembersData");
		}
		w.WriteStartElement("User");
		for (uint num = 0u; num <= 8; num++)
		{
			string localName = Convert.ToString((SPUserCollection.UserFields)num);
			string text = "";
			w.WriteAttributeString(localName, num switch
			{
				1u => Sid, 
				6u => Convert.ToString(IsSiteAdmin), 
				_ => Convert.ToString(m_arrMembersData[num, m_index]), 
			});
		}
		if (SPGlobal.IsSPO)
		{
			bool isShareByLinkGuestUser = IsShareByLinkGuestUser;
			bool isSharingLinkClaim = IsSharingLinkClaim;
			isShareByLinkGuestUser = isShareByLinkGuestUser || isSharingLinkClaim;
			WriteGuestAttributes(w, IsShareByEmailGuestUser, isShareByLinkGuestUser);
		}
		else
		{
			WriteGuestAttributes(w, IsShareByEmailGuestUser, IsShareByLinkGuestUser);
		}
		if (writeUserKey)
		{
			byte[] binaryId = (byte[])GetField(1u);
			WriteUserKey(w, m_isWindowsAccount, binaryId);
		}
		w.WriteEndElement();
	}

	internal static void WriteUserXml(XmlTextWriter w, int id, string strSid, byte[] binaryId, string name, string loginName, string email, string notes, bool isSiteAdmin, bool isDomainGroup, int flags)
	{
		w.WriteStartElement("User");
		w.WriteAttributeString("ID", id.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("Sid", strSid);
		w.WriteAttributeString("Name", name);
		w.WriteAttributeString("LoginName", loginName);
		w.WriteAttributeString("Email", email);
		w.WriteAttributeString("Notes", notes);
		w.WriteAttributeString("IsSiteAdmin", isSiteAdmin.ToString());
		w.WriteAttributeString("IsDomainGroup", isDomainGroup.ToString());
		bool isShareByEmailGuest = (flags & 0x20) != 0;
		bool flag = (flags & 0x10) != 0;
		if (SPGlobal.IsSPO)
		{
			bool flag2 = isDomainGroup && SPGuestSharingHelper.IsAnonymousGuestSharingClaim(loginName);
			flag = flag || flag2;
		}
		WriteGuestAttributes(w, isShareByEmailGuest, flag);
		WriteUserKey(w, IsWindowsAccount(loginName), binaryId);
		w.WriteEndElement();
	}

	private static void WriteUserKey(XmlTextWriter w, bool isWindowsAccount, byte[] binaryId)
	{
		if (!isWindowsAccount)
		{
			string value = SPUtility.StringFromByteArray(binaryId);
			w.WriteAttributeString("UserKey", value);
		}
	}

	private static void WriteGuestAttributes(XmlTextWriter w, bool isShareByEmailGuest, bool isShareByLinkGuest)
	{
		w.WriteAttributeString("IsShareByEmailGuestUser", isShareByEmailGuest.ToString());
		w.WriteAttributeString("IsShareByLinkGuestUser", isShareByLinkGuest.ToString());
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public byte[] GetBinaryId()
	{
		byte[] array = (byte[])GetField(1u);
		byte[] array2 = new byte[array.Length];
		array.CopyTo(array2, 0);
		return array2;
	}

	internal static string GetStringSidFromRawSid(string loginName, byte[] rawSid)
	{
		return GetUserKeyFromSystemId(loginName, rawSid, convertNonWindowsAccount: false);
	}

	internal static string GetUserKeyFromSystemId(string loginName, byte[] systemId, bool convertNonWindowsAccount)
	{
		string result = string.Empty;
		if (systemId != null && systemId.Length > 0)
		{
			if (IsWindowsAccount(loginName))
			{
				result = SPGlobal.ConvertSidToStringSid(systemId);
			}
			else if (convertNonWindowsAccount)
			{
				result = SPUtility.StringFromByteArray(systemId);
			}
		}
		return result;
	}

	private bool bIsSiteAdmin()
	{
		return (bool)GetField(6u);
	}

	private bool bIsSiteAuditor()
	{
		if (!m_isSiteAuditor)
		{
			return bIsSiteAdmin();
		}
		return true;
	}

	private SPUserToken GetUserToken(bool refresh)
	{
		string text = null;
		string loginName = LoginName;
		if (string.IsNullOrEmpty(loginName))
		{
			text = "The SPUser's loginName is empty or null.";
		}
		else if (m_web == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "SPWeb is missing from request for user '{0}'.", new object[1] { loginName });
		}
		else if (m_web.CurrentUser == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "SPWeb is missing it's CurrentUser for user '{0}'.", new object[1] { loginName });
		}
		else if (m_web.Request == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "SPWeb is missing it's Request for user '{0}'.", new object[1] { loginName });
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(898124u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
		}
		return new SPUserToken(m_web.Request.GetUserToken(m_web.Url, (m_web.CurrentUser != null && ID == m_web.CurrentUser.ID) ? null : LoginName, refresh));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return LoginName;
	}

	[ClientCallable]
	public void Update()
	{
		Update(SPUserUpdateFlags.None);
	}

	public void Update(SPUserUpdateFlags updateFlags)
	{
		if ((Flags & 1) != 0 && (IsSiteAdmin || IsSiteAuditor))
		{
			throw new SPException(SPResource.GetString("ApplicationPrincipalCannotBeSiteAdminOrAuditor"));
		}
		if (((Flags & 2) != 0 || (Flags & 4) != 0) && (Flags & 1) == 0)
		{
			throw new SPException(SPResource.GetString("PropertiesCanOnlyBeSetForAppUser"));
		}
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(this);
		if (Details.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Update", Name, Details);
		}
		try
		{
			if (m_isSiteAdminChanged)
			{
				if (m_web.CurrentUser != null)
				{
					SPUser currentUser = m_web.CurrentUser;
					string empty = string.Empty;
					SPSiteSubscription siteSubscription = m_web.Site.SiteSubscription;
					StringBuilder stringBuilder = new StringBuilder();
					empty = currentUser.Name;
					empty = empty.Replace(";", "%3B");
					stringBuilder.Append("Requestor Login: ");
					stringBuilder.Append(empty);
					empty = currentUser.LoginName;
					empty = empty.Replace(";", "%3B");
					stringBuilder.Append("; Requestor ID: ");
					stringBuilder.Append(empty);
					empty = Name;
					empty = empty.Replace(";", "%3B");
					stringBuilder.Append("; Admin Login: ");
					stringBuilder.Append(empty);
					empty = LoginName;
					empty = empty.Replace(";", "%3B");
					stringBuilder.Append("; Admin ID: ");
					stringBuilder.Append(empty);
					empty = m_web.Site.Url;
					empty = empty.Replace(";", "%3B");
					stringBuilder.Append("; Site URL: ");
					stringBuilder.Append(empty);
					if (siteSubscription != null)
					{
						stringBuilder.Append("; Tenant ID: ");
						stringBuilder.Append(siteSubscription.Id.Id);
					}
					if (IsSiteAdmin)
					{
						ULSEvent.eventWSS_AuditSiteCollectionAdminAdded.Send(stringBuilder.ToString());
					}
					else
					{
						ULSEvent.eventWSS_AuditSiteCollectionAdminRemoved.Send(stringBuilder.ToString());
					}
					WriteAuditSiteCollectionAdmin();
				}
				m_isSiteAdminChanged = false;
			}
			m_web.Request.UpdateUser(m_web.Url, ID, LoginName, Email, Name, Notes, IsSiteAdmin, Flags);
			SPDomainGroupCacheThrottle.ChargeQuota(this);
		}
		catch (Exception)
		{
			m_bDataInitialized = false;
			throw;
		}
		finally
		{
			Dirty();
		}
		if (updateFlags != SPUserUpdateFlags.IgnoreRegionalSetting)
		{
			SPList siteUserInfoList = m_web.SiteUserInfoList;
			SPListItem itemById = siteUserInfoList.GetItemById(ID);
			bool flag = false;
			if (m_spRegionalSettings != null && m_spRegionalSettings.IsDirty)
			{
				uint num = (uint)(m_spRegionalSettings.FirstWeekOfYear << 3) | m_spRegionalSettings.FirstDayOfWeek;
				if (m_spRegionalSettings.ShowWeeks)
				{
					num |= 0x20;
				}
				itemById["Locale"] = m_spRegionalSettings.LocaleId;
				itemById["CalendarType"] = m_spRegionalSettings.CalendarType;
				itemById["AdjustHijriDays"] = m_spRegionalSettings.AdjustHijriDays;
				itemById["TimeZone"] = m_spRegionalSettings.TimeZone.ID;
				itemById["Time24"] = m_spRegionalSettings.Time24;
				itemById["AltCalendarType"] = m_spRegionalSettings.AlternateCalendarType;
				itemById["CalendarViewOptions"] = num;
				itemById["WorkDays"] = m_spRegionalSettings.WorkDays;
				itemById["WorkDayStartHour"] = m_spRegionalSettings.WorkDayStartHour;
				itemById["WorkDayEndHour"] = m_spRegionalSettings.WorkDayEndHour;
				m_spRegionalSettings.IsDirty = false;
				flag = true;
			}
			else if (m_spRegionalSettings == null)
			{
				itemById["Locale"] = null;
				itemById["CalendarType"] = null;
				itemById["AdjustHijriDays"] = null;
				itemById["TimeZone"] = null;
				itemById["Time24"] = null;
				itemById["AltCalendarType"] = null;
				itemById["CalendarViewOptions"] = null;
				itemById["WorkDays"] = null;
				itemById["WorkDayStartHour"] = null;
				itemById["WorkDayEndHour"] = null;
				flag = true;
			}
			if (m_spLanguageSettings != null && m_spLanguageSettings.IsDirty)
			{
				itemById["MUILanguages"] = SPUtility.Bcp47StringFromLanguageCollection(m_spLanguageSettings.MUILanguages);
				itemById["ContentLanguages"] = SPUtility.Bcp47StringFromLanguageCollection(m_spLanguageSettings.ContentLanguages);
				m_spLanguageSettings.IsDirty = false;
				flag = true;
			}
			if (flag)
			{
				itemById.Update();
			}
		}
		else
		{
			ULS.SendTraceTag(22598854u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser::UpdateInternal: Skipping regional and language settings upates for user ['{0}', '{1}', '{2}']", ID, LoginName, Email);
		}
		m_web.InvalidatePermsCollections();
	}

	private void WriteAuditSiteCollectionAdmin()
	{
		if (SPAuditLog.Enabled)
		{
			SharePointAuditOperation operation = (IsSiteAdmin ? SharePointAuditOperation.SiteCollectionAdminAdded : SharePointAuditOperation.SiteCollectionAdminRemoved);
			SPAuditContext sPAuditContext = new SPAuditContext();
			if (IsSiteAdmin)
			{
				sPAuditContext.ModifiedProperties.Add("SiteAdmin", string.Empty, EmailWithFallback);
			}
			else
			{
				sPAuditContext.ModifiedProperties.Add("SiteAdmin", EmailWithFallback, string.Empty);
			}
			sPAuditContext.SetCurrentUserAsOriginatingUser();
			SharePointSharingOperationAuditRecord.WriteItem(operation, m_web, this, sPAuditContext);
		}
	}

	private void Dirty()
	{
		m_sipAddress = null;
	}

	public void UpdateUserSettings(SPRegionalSettings regionalSettings, SPLanguageSettings languageSettings)
	{
		bool flag = false;
		if (regionalSettings != null)
		{
			if (!regionalSettings.IsUserRegionalSetting)
			{
				if (RegionalSettings != null)
				{
					RegionalSettings = null;
				}
			}
			else if (RegionalSettings == null)
			{
				RegionalSettings = regionalSettings;
			}
			else
			{
				if (RegionalSettings.TimeZone.ID != regionalSettings.TimeZone.ID)
				{
					RegionalSettings.TimeZone = regionalSettings.TimeZone;
					RegionalSettings.TimeZone.ID = regionalSettings.TimeZone.ID;
					flag = true;
				}
				if (RegionalSettings.Time24 != regionalSettings.Time24)
				{
					RegionalSettings.Time24 = regionalSettings.Time24;
					flag = true;
				}
				if (RegionalSettings.LocaleId != regionalSettings.LocaleId)
				{
					RegionalSettings.LocaleId = regionalSettings.LocaleId;
					flag = true;
				}
				if (RegionalSettings.AdjustHijriDays != regionalSettings.AdjustHijriDays)
				{
					RegionalSettings.AdjustHijriDays = regionalSettings.AdjustHijriDays;
					flag = true;
				}
				if (RegionalSettings.CalendarType != regionalSettings.CalendarType)
				{
					RegionalSettings.CalendarType = regionalSettings.CalendarType;
					flag = true;
				}
				if (RegionalSettings.AlternateCalendarType != regionalSettings.AlternateCalendarType)
				{
					RegionalSettings.AlternateCalendarType = regionalSettings.AlternateCalendarType;
					flag = true;
				}
				if (RegionalSettings.ShowWeeks != regionalSettings.ShowWeeks)
				{
					RegionalSettings.ShowWeeks = regionalSettings.ShowWeeks;
					flag = true;
				}
				if (RegionalSettings.WorkDays != regionalSettings.WorkDays)
				{
					RegionalSettings.WorkDays = regionalSettings.WorkDays;
					flag = true;
				}
				if (RegionalSettings.WorkDayStartHour != regionalSettings.WorkDayStartHour)
				{
					RegionalSettings.WorkDayStartHour = regionalSettings.WorkDayStartHour;
					flag = true;
				}
				if (RegionalSettings.WorkDayEndHour != regionalSettings.WorkDayEndHour)
				{
					RegionalSettings.WorkDayEndHour = regionalSettings.WorkDayEndHour;
					flag = true;
				}
				if (RegionalSettings.Collation != regionalSettings.Collation)
				{
					RegionalSettings.Collation = regionalSettings.Collation;
					flag = true;
				}
				if (RegionalSettings.FirstDayOfWeek != regionalSettings.FirstDayOfWeek)
				{
					RegionalSettings.FirstDayOfWeek = regionalSettings.FirstDayOfWeek;
					flag = true;
				}
				if (RegionalSettings.FirstWeekOfYear != regionalSettings.FirstWeekOfYear)
				{
					RegionalSettings.FirstWeekOfYear = regionalSettings.FirstWeekOfYear;
					flag = true;
				}
			}
		}
		else
		{
			RegionalSettings = null;
			flag = true;
		}
		if (languageSettings != null)
		{
			if (LanguageSettings.MUILanguages != languageSettings.MUILanguages)
			{
				LanguageSettings.MUILanguages = languageSettings.MUILanguages;
				flag = true;
			}
			if (LanguageSettings.ContentLanguages != languageSettings.ContentLanguages)
			{
				LanguageSettings.ContentLanguages = languageSettings.ContentLanguages;
				flag = true;
			}
		}
		if (flag)
		{
			Update();
		}
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Delete_Client()
	{
		if (ParentCollection == null)
		{
			throw new SPException(SPResource.GetString("CannotFindUserCollection"));
		}
		ParentCollection.Remove(LoginName);
	}

	private bool TryDetermineLanguageAndRegionSettingsForUser()
	{
		bool result = false;
		if (m_web.CurrentUser != null && UserId != null && m_web.CurrentUser.UserId != null && !UserId.NameId.Equals(m_web.CurrentUser.UserId.NameId))
		{
			try
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.GetUserRegionalSettings, m_web))
				{
					SqlSession sqlSession = m_web.Site.SqlSession;
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetUserLanguageAndRegionSettings(m_web.Site.ID, ID);
					using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
					if (!sqlDataReader.Read())
					{
						throw new SPException(string.Format(CultureInfo.CurrentUICulture, "CannotFindUserException", new object[2]
						{
							ID,
							m_web.Site.ID
						}));
					}
					ParseLanguageAndRegionResults(sqlDataReader, out m_spRegionalSettings, out m_spLanguageSettings);
				}
				m_spRegionalSettingsInitialized = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2472138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message);
				m_spRegionalSettings = null;
				m_spLanguageSettings = new SPLanguageSettings();
			}
			finally
			{
				result = true;
			}
		}
		return result;
	}

	private void ParseLanguageAndRegionResults(SqlDataReader dataReader, out SPRegionalSettings regionalSettings, out SPLanguageSettings languageSettings)
	{
		string[] array = new string[2];
		regionalSettings = null;
		array[0] = (dataReader.IsDBNull(0) ? string.Empty : dataReader.GetString(0));
		array[1] = (dataReader.IsDBNull(1) ? string.Empty : dataReader.GetString(1));
		languageSettings = new SPLanguageSettings(array);
		if (!dataReader.IsDBNull(2))
		{
			int @int = dataReader.GetInt32(2);
			short nAdjHijriDays = (short)((!dataReader.IsDBNull(3)) ? dataReader.GetInt16(3) : 0);
			short nAltCalType = (short)((!dataReader.IsDBNull(4)) ? dataReader.GetByte(4) : 0);
			short nCalType = (dataReader.IsDBNull(5) ? ((short)m_web.RegionalSettings.GetDefaultCalendarType(@int)) : dataReader.GetInt16(5));
			short num = (short)(dataReader.IsDBNull(6) ? (-1) : dataReader.GetByte(6));
			bool bTime = (dataReader.IsDBNull(7) ? m_web.RegionalSettings.GetDefaultTime24((uint)@int) : dataReader.GetBoolean(7));
			short num2 = (dataReader.IsDBNull(8) ? ((short)m_web.RegionalSettings.TimeZone.ID) : dataReader.GetInt16(8));
			short nWorkDayEndHour = (short)(dataReader.IsDBNull(9) ? 1020 : dataReader.GetInt16(9));
			short nWorkDayStartHour = (short)(dataReader.IsDBNull(10) ? 480 : dataReader.GetInt16(10));
			short nWorkDays = (short)(dataReader.IsDBNull(11) ? 62 : dataReader.GetInt16(11));
			bool nShowWeeks;
			uint nFirstDayOfWeek;
			short nFirstWeekOfYear;
			if (num >= 0)
			{
				nShowWeeks = Convert.ToBoolean(num & 0x20, CultureInfo.InvariantCulture);
				nFirstDayOfWeek = (uint)(num & 7);
				nFirstWeekOfYear = (short)((num >> 3) & 3);
			}
			else
			{
				CultureInfo cultureInfo = new CultureInfo(@int, useUserOverride: false);
				nShowWeeks = false;
				nFirstDayOfWeek = (uint)cultureInfo.DateTimeFormat.FirstDayOfWeek;
				nFirstWeekOfYear = (short)cultureInfo.DateTimeFormat.CalendarWeekRule;
			}
			regionalSettings = new SPRegionalSettings(m_web, @int, Convert.ToUInt16(num2, CultureInfo.InvariantCulture), bTime, nCalType, nAdjHijriDays, m_web.RegionalSettings.Collation, m_web.RegionalSettings.CollationLCID, nAltCalType, nShowWeeks, nFirstWeekOfYear, nFirstDayOfWeek, nWorkDays, nWorkDayStartHour, nWorkDayEndHour, bIsUserRegionalSetting: true);
		}
	}

	private void GetRegionalSettings()
	{
		if (m_spRegionalSettings == null && !m_spRegionalSettingsInitialized && !TryDetermineLanguageAndRegionSettingsForUser())
		{
			bool pbHasUserRegionalSettings = false;
			int pnUserLocale = 0;
			short pnUserCalendarType = 0;
			short pnUserAdjustHijriDays = 0;
			ushort pnUserTimeZone = 0;
			short pnUserCollation = 0;
			bool pbUserTime = false;
			short pnUserAltCalendarType = 0;
			bool pbUserShowWeeks = false;
			short pnUserFirstWeekOfYear = 0;
			uint pnUserFirstDayOfWeek = 0u;
			short pnUserWorkDays = 0;
			short pnUserWorkDayStartHour = 0;
			short pnUserWorkDayEndHour = 0;
			uint pnUserCollationLCID = 0u;
			m_web.Request.GetUserRegionalSettings(m_web.Url, out pbHasUserRegionalSettings, out pnUserLocale, out pnUserCalendarType, out pnUserAdjustHijriDays, out pnUserTimeZone, out pnUserCollation, out pbUserTime, out pnUserAltCalendarType, out pbUserShowWeeks, out pnUserFirstWeekOfYear, out pnUserFirstDayOfWeek, out pnUserWorkDays, out pnUserWorkDayStartHour, out pnUserWorkDayEndHour, out pnUserCollationLCID);
			if (pbHasUserRegionalSettings)
			{
				m_spRegionalSettings = new SPRegionalSettings(m_web, pnUserLocale, pnUserTimeZone, pbUserTime, pnUserCalendarType, pnUserAdjustHijriDays, pnUserCollation, pnUserCollationLCID, pnUserAltCalendarType, pbUserShowWeeks, pnUserFirstWeekOfYear, pnUserFirstDayOfWeek, pnUserWorkDays, pnUserWorkDayStartHour, pnUserWorkDayEndHour, bIsUserRegionalSetting: true);
			}
			m_spRegionalSettingsInitialized = true;
		}
	}

	internal bool SyncInfoFromActiveDirectoryToListItem()
	{
		if (!m_isWindowsAccount)
		{
			return false;
		}
		string loginName = LoginName;
		string email = null;
		string title = null;
		string jobTitle = null;
		string department = null;
		string sip = null;
		string mobilePhone = null;
		try
		{
			if (SPUtility.GetUserInfoFromAD(m_web.Site.WebApplication, loginName, m_web.GetSiteUserAccountDirectoryPath(), out email, out title, out jobTitle, out department, out sip, out mobilePhone))
			{
				if (string.IsNullOrEmpty(sip))
				{
					sip = email;
				}
				SPListItem itemByIdSelectedFields = m_web.SiteUserInfoList.GetItemByIdSelectedFields(ID);
				itemByIdSelectedFields["JobTitle"] = jobTitle;
				itemByIdSelectedFields["SipAddress"] = sip;
				itemByIdSelectedFields["MobilePhone"] = mobilePhone;
				itemByIdSelectedFields["Department"] = department;
				itemByIdSelectedFields.Update();
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946155875u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to sync information for \"{0}\" from active directory to user profile in site {1}. Error message: {2}", loginName, m_web.Url, ex.Message);
		}
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected override void InitMember()
	{
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		SPRequest sPRequest = null;
		string url = m_web.Url;
		sPRequest = m_web.Request;
		if (m_IdToQuery != 0)
		{
			sPRequest.GetUsersDataAsSafeArray(url, 5u, 0u, string.Empty, m_IdToQuery, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		else if (m_strSID != null)
		{
			sPRequest.GetUsersDataAsSafeArray(url, 7u, 0u, "", 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		else if (m_strEmail != null)
		{
			sPRequest.GetUsersDataAsSafeArray(url, 8u, 0u, m_strEmail, 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		else
		{
			sPRequest.GetUsersDataAsSafeArray(url, 6u, (uint)m_ucf, m_strInternalIdentifier, 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		m_arrMembersData = (object[,])pvarDataSet;
		m_index = 0u;
		m_bDataInitialized = true;
		if (m_arrMembersData == null)
		{
			m_bDataInitialized = false;
			throw new SPException(SPResource.GetString("CannotFindUser"));
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsLicensedForEntity(string licenseEntity, bool disableReadFromCache)
	{
		return IsLicensedForEntity(LoginName, licenseEntity, disableReadFromCache);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public static bool IsLicensedForEntity(string accountName, string licenseEntity, bool disableReadFromCache)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(licenseEntity))
		{
			throw new ArgumentException(null, "licenseEntity");
		}
		if (string.IsNullOrWhiteSpace(accountName))
		{
			throw new ArgumentException(null, "accountName");
		}
		bool result = false;
		try
		{
			DirectorySessionOptions val = (DirectorySessionOptions)0;
			if (disableReadFromCache)
			{
				val = (DirectorySessionOptions)(val | 0x100);
			}
			DirectorySession val2 = new DirectorySession(val);
			IEnumerable<User> enumerable = null;
			UserRequestSchema val3 = new UserRequestSchema();
			((RequestSchema)val3).Properties.Add(User.BuiltInSchema.Properties.AssignedPlans);
			if (SPClaimEncodingManager.IsEncodedClaim(accountName))
			{
				accountName = SPClaimEncodingManager.DecodeClaim(accountName).Value;
			}
			using (new SPMonitoredScope("SPUser.IsLicensedForEntity: Getting user", TraceSeverity.Medium))
			{
				List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, accountName));
				List<KeyValuePair<string, object>> list2 = list;
				enumerable = val2.GetUsers((IEnumerable<KeyValuePair<string, object>>)list2, (MatchOption)0, val3);
			}
			if (enumerable == null)
			{
				ULS.SendTraceTag(6636936u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForEntity: Unable to get user from directory. AccountName: [{0}].", accountName);
			}
			else if (enumerable.Count() != 1)
			{
				ULS.SendTraceTag(6636937u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForEntity: Number of users returned [{0}]. AccountName: [{1}].", enumerable.Count(), accountName);
			}
			else
			{
				User val4 = enumerable.FirstOrDefault();
				if (val4 != null && val4.AssignedPlans != null)
				{
					List<string> sharePointPlans = (from x in val4.AssignedPlans
						where x.IsEnabled && x.IsSharePointPlan && x.ServicePlanId.HasValue
						select x.ServicePlanId.ToString()).ToList();
					result = Licenses.HasLicenseForEntity(sharePointPlans, licenseEntity);
				}
				else
				{
					ULS.SendTraceTag(6636938u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForEntity: User or AssignedPlans property is null. Federated User Id: [{0}]. AccountName: [{1}].", (val4 != null) ? ((DirectoryObject)val4).Id : Guid.Empty, accountName);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6636939u, ULSCat.msoulscat_WSS_General, ex, "SPUser.IsLicensedForEntity: Exception while checking for license. AccountName: [{0}]. License Entity: [{1}]. Disable read from cache: [{2}]", accountName, licenseEntity, disableReadFromCache);
		}
		return result;
	}
}
