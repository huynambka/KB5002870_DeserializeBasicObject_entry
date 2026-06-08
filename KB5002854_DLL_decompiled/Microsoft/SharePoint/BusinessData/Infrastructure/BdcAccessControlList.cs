using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities.Win32;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BdcAccessControlList : MarshalByRefObject, IAccessControlList, IEnumerable<IAccessControlEntry>, IEnumerable
{
	private const string decodedNtAuthUsers = "NT Authority\\Authenticated Users";

	internal const string DecodedAnonymousUsers = "NT Authority\\Anonymous Logon";

	internal const string CameFromTenantAdminSiteHeaderName = "IsTenantAdmin";

	internal const string CameFromTenantAdminSiteHeaderNamespace = "Bdc";

	internal const string SystemAccountName = "Sharepoint\\SYSTEM";

	internal const string CameThroughRemoteAdminServiceHeaderName = "CameThroughRemoteAdminService";

	internal const string CameThroughRemoteAdminServiceHeaderNamespace = "Bdc";

	private static SecurityPermission securityPermission;

	private static EnvironmentPermission envPermission;

	private static PermissionSet accessCheckCasPerms;

	private static readonly string localizedAnonymousUsers;

	private static readonly string localizedNtAuthUsers;

	[ThreadStatic]
	internal static bool CameFromTenantAdminSite;

	private object syncRoot = new object();

	private IList<IAccessControlEntry> aces;

	private SPAcl<BdcRightsInternal> wssAcl;

	private static SPAcl<BdcRightsInternal> wfeAppPools;

	private static object wfeAppPoolsLock;

	[ThreadStatic]
	internal static bool CameThroughRemoteAdminService;

	private static string encodedNtAuthUsers;

	private static string encodedAnonymousUsers;

	private static readonly string EncodedAllAuthenticatedUsers;

	private static readonly ulong ExecuteRightsValue;

	public static string DecodedNtAuthUsers => "NT Authority\\Authenticated Users";

	public static string LocalizedAnonymousUsers => localizedAnonymousUsers;

	public static string LocalizedNtAuthUsers => localizedNtAuthUsers;

	public bool EnableSystemAccess { get; set; }

	private static AccessControlEntryStruct SystemAce => new AccessControlEntryStruct("Sharepoint\\SYSTEM", null, null, ExecuteRightsValue);

	internal static string EncodedNtAuthUsers
	{
		get
		{
			if (encodedNtAuthUsers == null)
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
				SPClaim claim = local.ConvertIdentifierToClaim(securityIdentifier.Value, SPIdentifierTypes.WindowsSecurityGroupSid);
				encodedNtAuthUsers = local.EncodeClaim(claim);
			}
			return encodedNtAuthUsers;
		}
	}

	public static string EncodedAnonymousUsers
	{
		get
		{
			if (encodedAnonymousUsers == null)
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null);
				SPClaim claim = local.ConvertIdentifierToClaim(securityIdentifier.Value, SPIdentifierTypes.WindowsSecurityGroupSid);
				encodedAnonymousUsers = local.EncodeClaim(claim);
			}
			return encodedAnonymousUsers;
		}
	}

	static BdcAccessControlList()
	{
		securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);
		envPermission = new EnvironmentPermission(PermissionState.Unrestricted);
		accessCheckCasPerms = new PermissionSet(PermissionState.None);
		localizedAnonymousUsers = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null).Translate(typeof(NTAccount)).Value;
		localizedNtAuthUsers = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
		wfeAppPoolsLock = new object();
		EncodedAllAuthenticatedUsers = SPClaimProviderManager.Local.EncodeClaim(SPAllUserClaimProvider.CreateAuthenticatedUserClaim(authenticated: true));
		ExecuteRightsValue = Convert.ToUInt64((object)(BdcRights)1, CultureInfo.InvariantCulture);
		accessCheckCasPerms.AddPermission(envPermission);
		accessCheckCasPerms.AddPermission(securityPermission);
	}

	public BdcAccessControlList()
	{
		wssAcl = new SPAcl<BdcRightsInternal>();
	}

	public BdcAccessControlList(IList<IAccessControlEntry> aces)
	{
		wssAcl = new SPAcl<BdcRightsInternal>();
		foreach (IAccessControlEntry ace in aces)
		{
			Add(ace);
		}
	}

	internal BdcAccessControlList(AccessControlEntryStruct[] aces)
	{
		wssAcl = new SPAcl<BdcRightsInternal>();
		foreach (AccessControlEntryStruct accessControlEntryStruct in aces)
		{
			try
			{
				AddAce(accessControlEntryStruct);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1418515u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed in adding the ACL for the Principal : {0}. Exception details : {1} ", accessControlEntryStruct.PrincipalName, ex.ToString());
				if (!IsIdentityNotMappedException(ex))
				{
					throw;
				}
			}
		}
	}

	internal BdcAccessControlList(MetadataObjectStruct metadataObjectStruct, BdcServiceApplicationProxy serviceProxy)
		: this(metadataObjectStruct, null, serviceProxy)
	{
	}

	internal BdcAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, BdcServiceApplicationProxy serviceProxy)
		: this(metadataObjectStruct, settingId, fallback: true, serviceProxy)
	{
	}

	internal BdcAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, BdcServiceApplicationProxy serviceProxy)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		AccessControlEntryStruct[] accessControlEntries = serviceProxy.GetAccessControlEntries(metadataObjectStruct, settingId, fallback);
		wssAcl = new SPAcl<BdcRightsInternal>();
		AccessControlEntryStruct[] array = accessControlEntries;
		foreach (AccessControlEntryStruct ace in array)
		{
			try
			{
				AddAce(ace);
			}
			catch (Exception exception)
			{
				if (!IsIdentityNotMappedException(exception))
				{
					throw;
				}
			}
		}
	}

	internal void SaveAs(MetadataObjectStruct metadataObjectStruct, string settingId, BdcServiceApplicationProxy serviceProxy)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		AccessControlEntryStruct[] array = ConstructAcesToSend(populateDisplayName: true);
		serviceProxy.SetAccessControlEntries(metadataObjectStruct, array, settingId);
	}

	internal void SaveAs(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AccessControlEntryStruct[] array = ConstructAcesToSend(populateDisplayName: false);
		IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
		individuallySecurableMetadataObjectAccessor.SetAccessControlEntriesInternal(metadataObjectStruct, array, settingId, dbSessionWrapper);
	}

	private bool IsExempt(BdcRights rights)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I8
		if ((long)rights == 1 && EnableSystemAccess && SPSecurity.ImpersonatingSelf)
		{
			return true;
		}
		if ((long)(rights & 1) != 0)
		{
			return false;
		}
		if (IsFarmAdministrator(SPFarm.Local, allowContentApplicationAccess: true))
		{
			return true;
		}
		if (!CameThroughRemoteAdminService && (CameFromTenantAdminSite || IsOnTenantAdminSite()))
		{
			return true;
		}
		if (IsWfeApplicationPoolOnApplicationServer())
		{
			return true;
		}
		return false;
	}

	internal static bool IsFarmAdministrator(SPFarm farm, bool allowContentApplicationAccess)
	{
		ULS.SendTraceTag(401996u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking if user is Farm Admin.");
		bool flag = farm.CurrentUserIsAdministrator(allowContentApplicationAccess);
		if (flag && IsAnonymousClaimsUser())
		{
			ULS.SendTraceTag(401997u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check cannot succeed in Anonymous Authentication.");
			return false;
		}
		return flag;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private static bool IsAnonymousClaimsUser()
	{
		ULS.SendTraceTag(401998u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking if user is Anonymous.");
		try
		{
			IPrincipal currentPrincipal = Thread.CurrentPrincipal;
			if (currentPrincipal == null || currentPrincipal.Identity == null || !(currentPrincipal.Identity is IClaimsIdentity))
			{
				ULS.SendTraceTag(401999u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Thread.CurrentPrincipal.Identity did not exist.");
				return false;
			}
			ULS.SendTraceTag(402000u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Thread.CurrentPrincipal.Identity existed.");
			return !currentPrincipal.Identity.IsAuthenticated;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(402001u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error while checking for Administrator status: " + ex.ToString());
			return true;
		}
	}

	internal static bool IsOnTenantAdminSite()
	{
		if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.Site == null)
		{
			return false;
		}
		return SPAdministrationSiteType.TenantAdministration == SPContext.Current.Web.Site.AdministrationSiteType;
	}

	private bool IsWfeApplicationPoolOnApplicationServer()
	{
		lock (wfeAppPoolsLock)
		{
			if (wfeAppPools == null)
			{
				RefreshWebFrontEndApplicationPools();
			}
			return wfeAppPools.DoesUserHavePermissions(BdcRightsInternal.Edit);
		}
	}

	internal static void RefreshWebFrontEndApplicationPools()
	{
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		SPAcl<BdcRightsInternal> sPAcl = new SPAcl<BdcRightsInternal>();
		BdcService value = SPFarm.LocalOrThrow.Services.GetValue<BdcService>();
		if (value != null)
		{
			foreach (SPServiceApplication application in value.Applications)
			{
				BdcServiceApplication bdcServiceApplication = application as BdcServiceApplication;
				foreach (SecurityIdentifier webFrontEndApplicationPool in bdcServiceApplication.WebFrontEndApplicationPools)
				{
					NTAccount nTAccount = (NTAccount)webFrontEndApplicationPool.Translate(typeof(NTAccount));
					SPClaim claim = local.ConvertIdentifierToClaim(nTAccount.Value, SPIdentifierTypes.WindowsSamAccountName);
					string principalName = local.EncodeClaim(claim);
					sPAcl.Add(principalName, BdcRightsInternal.Edit | BdcRightsInternal.SetPermissions | BdcRightsInternal.SelectableInClients, BdcRightsInternal.None);
				}
			}
		}
		wfeAppPools = sPAcl;
	}

	internal static void ClearWebFrontEndApplicationPools()
	{
		lock (wfeAppPoolsLock)
		{
			wfeAppPools = null;
		}
	}

	internal static bool IsSystemAce(AccessControlEntryStruct ace)
	{
		if (ace.Rights == ExecuteRightsValue)
		{
			return string.CompareOrdinal(ace.PrincipalName, "Sharepoint\\SYSTEM") == 0;
		}
		return false;
	}

	private AccessControlEntryStruct[] ConstructAcesToSend(bool populateDisplayName)
	{
		int num = wssAcl.Count;
		if (EnableSystemAccess)
		{
			num++;
		}
		AccessControlEntryStruct[] array = new AccessControlEntryStruct[num];
		for (int i = 0; i < wssAcl.Count; i++)
		{
			array[i] = new AccessControlEntryStruct(wssAcl[i].PrincipalName, populateDisplayName ? wssAcl[i].DisplayName : null, wssAcl[i].RawSid, (ulong)wssAcl[i].GrantRightsMask);
		}
		if (EnableSystemAccess)
		{
			array[num - 1] = SystemAce;
		}
		return array;
	}

	private void AddAce(AccessControlEntryStruct ace)
	{
		if (IsSystemAce(ace))
		{
			EnableSystemAccess = true;
		}
		else
		{
			wssAcl.Add(ace.PrincipalName, ace.PrincipalDisplayName, ace.PrincipalBinaryForm, (BdcRightsInternal)ace.Rights, (BdcRightsInternal)Convert.ToUInt64((object)(BdcRights)0, CultureInfo.InvariantCulture));
		}
	}

	public void Add(IAccessControlEntry ace)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (ace == null)
		{
			throw new ArgumentNullException("ace");
		}
		if (ace is IndividualAccessControlEntry)
		{
			ULS.SendTraceTag(962998378u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Adding WSS ACE with Identity '" + ace.IdentityName + "' and Rights '" + ((object)ace.Rights).ToString() + "'");
			try
			{
				wssAcl.Add(ace.IdentityName, (BdcRightsInternal)Convert.ToUInt64(ace.Rights, CultureInfo.InvariantCulture), (BdcRightsInternal)Convert.ToUInt64((object)(BdcRights)0, CultureInfo.InvariantCulture));
			}
			catch (Exception exception)
			{
				if (!IsIdentityNotMappedException(exception))
				{
					throw;
				}
			}
			aces = null;
			return;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_BadAceType"), new object[2]
		{
			((object)ace).GetType().ToString(),
			typeof(IndividualAccessControlEntry).ToString()
		}), "ace");
	}

	public void Clear()
	{
		wssAcl.Clear();
		aces = null;
	}

	public IAccessControlList Clone()
	{
		BdcAccessControlList bdcAccessControlList = new BdcAccessControlList();
		SPAcl<BdcRightsInternal> sPAcl = new SPAcl<BdcRightsInternal>();
		foreach (SPAce<BdcRightsInternal> item in wssAcl)
		{
			sPAcl.Add(item.PrincipalName, item.GrantRightsMask, item.DenyRightsMask);
		}
		bdcAccessControlList.wssAcl = sPAcl;
		return (IAccessControlList)(object)bdcAccessControlList;
	}

	public IEnumerator<IAccessControlEntry> GetEnumerator()
	{
		if (aces == null)
		{
			lock (syncRoot)
			{
				if (aces == null)
				{
					aces = new List<IAccessControlEntry>();
					foreach (SPAce<BdcRightsInternal> item in wssAcl)
					{
						if (item.IsWindowsAuthenticationMode)
						{
							aces.Add((IAccessControlEntry)(object)new WindowsAccessControlEntry(item.PrincipalName, (BdcRights)item.GrantRightsMask));
						}
						else
						{
							aces.Add((IAccessControlEntry)(object)new IndividualAccessControlEntry(item.PrincipalName, (BdcRights)item.GrantRightsMask));
						}
					}
				}
			}
		}
		return aces.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<IAccessControlEntry>)this).GetEnumerator();
	}

	public bool AccessCheck(BdcRights rights)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		accessCheckCasPerms.Assert();
		try
		{
			try
			{
				foreach (SPAce<BdcRightsInternal> item in wssAcl)
				{
					if (item.PrincipalName.Equals(EncodedAnonymousUsers, StringComparison.Ordinal))
					{
						wssAcl.AnonymousPermissionMask = item.GrantRightsMask & BdcRightsInternal.Execute;
					}
					else if (item.PrincipalName.Equals(EncodedNtAuthUsers, StringComparison.Ordinal))
					{
						SPAcl<BdcRightsInternal> sPAcl = new SPAcl<BdcRightsInternal>();
						sPAcl.Add(EncodedAllAuthenticatedUsers, item.GrantRightsMask, item.DenyRightsMask);
						if (sPAcl.DoesUserHavePermissions((BdcRightsInternal)Convert.ToUInt64(rights, CultureInfo.CurrentCulture)))
						{
							return true;
						}
					}
				}
				return wssAcl.DoesUserHavePermissions((BdcRightsInternal)Convert.ToUInt64(rights, CultureInfo.CurrentCulture)) || IsExempt(rights);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		finally
		{
			wssAcl.AnonymousPermissionMask = BdcRightsInternal.None;
		}
	}

	public static string TranslateAceToFriendlyString(AccessControlEntryStruct ace)
	{
		if (ace == null)
		{
			throw new ArgumentNullException("ace");
		}
		string principalName = ace.PrincipalName;
		if (principalName.Equals(EncodedNtAuthUsers, StringComparison.Ordinal))
		{
			return DecodedNtAuthUsers;
		}
		if (principalName.Equals(EncodedAnonymousUsers, StringComparison.Ordinal))
		{
			return "NT Authority\\Anonymous Logon";
		}
		SPClaim sPClaim = SPClaimProviderManager.Local.DecodeClaim(principalName);
		if (sPClaim.OriginalIssuer.ToUpperInvariant() == "WINDOWS")
		{
			if (sPClaim.ClaimType == SPClaimTypes.UserLogonName)
			{
				return sPClaim.Value;
			}
			if (sPClaim.ClaimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid")
			{
				return TranslateSidToName(sPClaim.Value);
			}
		}
		if (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, sPClaim.OriginalIssuer) && sPClaim.ClaimType == SPClaimTypes.UserLogonName)
		{
			string[] array = sPClaim.OriginalIssuer.Split(':');
			if (array.Length != 2 || array[0] != "Forms")
			{
				ULS.SendTraceTag(1718448181u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "OriginalIssuer " + sPClaim.OriginalIssuer + " is an unrecognized format of FBA issuer.");
				throw new InvalidOperationException();
			}
			return array[1] + ":" + sPClaim.Value;
		}
		return "STS|" + sPClaim.OriginalIssuer + "|" + sPClaim.ClaimType + "|" + sPClaim.Value + "|" + sPClaim.ValueType;
	}

	private static string TranslateSidToName(string sid)
	{
		return new SecurityIdentifier(sid).Translate(typeof(NTAccount)).Value;
	}

	public static string TranslateFriendlyStringToEncodedClaimUsingContext(string friendly, ParseContext pc)
	{
		if (friendly == null)
		{
			throw new ArgumentNullException("friendly");
		}
		if (!pc.ClaimsMap.TryGetValue(friendly, out var value))
		{
			value = TranslateFriendlyStringToEncodedClaim(friendly);
			pc.ClaimsMap.Add(friendly, value);
		}
		return value;
	}

	public static string TranslateFriendlyStringToEncodedClaim(string friendly)
	{
		if (friendly == null)
		{
			throw new ArgumentNullException("friendly");
		}
		if (friendly.Equals(DecodedNtAuthUsers, StringComparison.OrdinalIgnoreCase))
		{
			return EncodedNtAuthUsers;
		}
		if (friendly.Equals("NT Authority\\Anonymous Logon", StringComparison.OrdinalIgnoreCase))
		{
			return EncodedAnonymousUsers;
		}
		if (friendly.IndexOf('|') < 0)
		{
			if (friendly.IndexOf(':') < 0)
			{
				return TranslateWindowsString(friendly);
			}
			return TranslateMembershipString(friendly);
		}
		string[] array = friendly.Split('|');
		if (!VerifyFriendlyStringParts(array))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnrecognizedClaimType"), new object[2]
			{
				array[0],
				friendly
			}));
		}
		switch (array[0].ToUpperInvariant())
		{
		case "WINDOWS":
			return TranslateWindowsString(array[1]);
		case "MEMBERSHIP":
			return TranslateMembershipString(array[1]);
		case "ROLE":
			return TranslateRolesString(array[1]);
		case "STS":
		{
			string originalIssuer = array[1];
			string type = array[2];
			string value = array[3];
			string valueType = array[4];
			return Encode(new SPClaim(type, value, valueType, originalIssuer));
		}
		default:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnrecognizedClaimType"), new object[2]
			{
				array[0],
				friendly
			}));
		}
	}

	private static string TranslateMembershipString(string membershipString)
	{
		return Encode(SPClaimProviderManager.Local.ConvertIdentifierToClaim(membershipString, SPIdentifierTypes.FormsUser));
	}

	private static string TranslateRolesString(string rolesString)
	{
		return Encode(SPClaimProviderManager.Local.ConvertIdentifierToClaim(rolesString, SPIdentifierTypes.FormsRole));
	}

	private static string TranslateWindowsString(string windowsString)
	{
		SPClaim claim;
		if (IsGroup(windowsString, out var outSid))
		{
			string identifier = ConvertSidToString(outSid);
			claim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(identifier, SPIdentifierTypes.WindowsSecurityGroupSid);
		}
		else
		{
			claim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(windowsString, SPIdentifierTypes.WindowsSamAccountName);
		}
		return Encode(claim);
	}

	private static string ConvertSidToString(AdvApi.SID sid)
	{
		AdvApi.ConvertSidToStringSid(ref sid, out var StringSid);
		string text = null;
		try
		{
			return Marshal.PtrToStringAuto(StringSid);
		}
		finally
		{
			AdvApi.LocalFree(StringSid);
		}
	}

	public static string Encode(SPClaim claim)
	{
		return SPClaimProviderManager.Local.EncodeClaim(claim);
	}

	private static bool IsGroup(string strAccountName, out AdvApi.SID outSid)
	{
		if (string.IsNullOrEmpty(strAccountName) || strAccountName.Length < 4 || strAccountName.IndexOf('\\') < 1)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[1] { strAccountName }));
		}
		StringBuilder domainName = null;
		int cbSid = 0;
		int cbDomainName = 0;
		AdvApi.SID Sid = default(AdvApi.SID);
		AdvApi.SID_NAME_USE peUse;
		try
		{
			AdvApi.LookupAccountName(null, strAccountName, out Sid, ref cbSid, domainName, ref cbDomainName, out peUse);
		}
		catch (Win32Exception)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[1] { strAccountName }));
		}
		if (cbSid == 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[1] { strAccountName }));
		}
		domainName = new StringBuilder(cbDomainName);
		try
		{
			AdvApi.LookupAccountName(null, strAccountName, out Sid, ref cbSid, domainName, ref cbDomainName, out peUse);
		}
		catch (Win32Exception)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[1] { strAccountName }));
		}
		outSid = Sid;
		switch (peUse)
		{
		case AdvApi.SID_NAME_USE.SidTypeGroup:
		case AdvApi.SID_NAME_USE.SidTypeWellKnownGroup:
			return true;
		case AdvApi.SID_NAME_USE.SidTypeUser:
			return false;
		case AdvApi.SID_NAME_USE.SidTypeAlias:
			return true;
		default:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameResolvedToWrongType"), new object[1] { strAccountName }));
		}
	}

	internal static bool IsFriendlyWindowsClaim(ref string friendly)
	{
		if (friendly == null)
		{
			throw new ArgumentNullException("friendly");
		}
		if (friendly.IndexOf('|') < 0)
		{
			if (friendly.IndexOf(':') < 0)
			{
				return true;
			}
			return false;
		}
		string[] array = friendly.Split('|');
		if (!VerifyFriendlyStringParts(array))
		{
			return false;
		}
		switch (array[0].ToUpperInvariant())
		{
		case "WINDOWS":
			friendly = array[1];
			return true;
		case "STS":
			return false;
		default:
			return false;
		}
	}

	private static bool VerifyFriendlyStringParts(string[] parts)
	{
		switch (parts[0].ToUpperInvariant())
		{
		case "WINDOWS":
			if (parts.Length == 2)
			{
				return true;
			}
			break;
		case "MEMBERSHIP":
			if (parts.Length == 2)
			{
				return true;
			}
			break;
		case "ROLE":
			if (parts.Length == 2)
			{
				return true;
			}
			break;
		case "STS":
			if (parts.Length == 5)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private bool IsIdentityNotMappedException(Exception exception)
	{
		bool flag = exception is IdentityNotMappedException || exception is NotSupportedException || exception is ActiveDirectoryObjectNotFoundException;
		if (flag)
		{
			return flag;
		}
		for (Exception innerException = exception.InnerException; innerException != null; innerException = innerException.InnerException)
		{
			flag = innerException is IdentityNotMappedException || innerException is NotSupportedException || innerException is ActiveDirectoryObjectNotFoundException;
			if (flag)
			{
				break;
			}
		}
		return flag;
	}
}
