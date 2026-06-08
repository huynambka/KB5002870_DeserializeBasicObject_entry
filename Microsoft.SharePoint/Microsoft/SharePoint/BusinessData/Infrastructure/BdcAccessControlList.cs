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

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035F4 RID: 13812
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class BdcAccessControlList : MarshalByRefObject, IAccessControlList, IEnumerable<IAccessControlEntry>, IEnumerable
	{
		// Token: 0x1700A4C1 RID: 42177
		// (get) Token: 0x060201F6 RID: 131574 RVA: 0x00B1EF1F File Offset: 0x00B1D11F
		public static string DecodedNtAuthUsers
		{
			get
			{
				return "NT Authority\\Authenticated Users";
			}
		}

		// Token: 0x1700A4C2 RID: 42178
		// (get) Token: 0x060201F7 RID: 131575 RVA: 0x00B1EF26 File Offset: 0x00B1D126
		public static string LocalizedAnonymousUsers
		{
			get
			{
				return BdcAccessControlList.localizedAnonymousUsers;
			}
		}

		// Token: 0x1700A4C3 RID: 42179
		// (get) Token: 0x060201F8 RID: 131576 RVA: 0x00B1EF2D File Offset: 0x00B1D12D
		public static string LocalizedNtAuthUsers
		{
			get
			{
				return BdcAccessControlList.localizedNtAuthUsers;
			}
		}

		// Token: 0x1700A4C4 RID: 42180
		// (get) Token: 0x060201F9 RID: 131577 RVA: 0x00B1EF34 File Offset: 0x00B1D134
		// (set) Token: 0x060201FA RID: 131578 RVA: 0x00B1EF3C File Offset: 0x00B1D13C
		public bool EnableSystemAccess { get; set; }

		// Token: 0x060201FB RID: 131579 RVA: 0x00B1EF48 File Offset: 0x00B1D148
		static BdcAccessControlList()
		{
			BdcAccessControlList.accessCheckCasPerms.AddPermission(BdcAccessControlList.envPermission);
			BdcAccessControlList.accessCheckCasPerms.AddPermission(BdcAccessControlList.securityPermission);
		}

		// Token: 0x060201FC RID: 131580 RVA: 0x00B1F011 File Offset: 0x00B1D211
		public BdcAccessControlList()
		{
			this.wssAcl = new SPAcl<BdcRightsInternal>();
		}

		// Token: 0x060201FD RID: 131581 RVA: 0x00B1F030 File Offset: 0x00B1D230
		public BdcAccessControlList(IList<IAccessControlEntry> aces)
		{
			this.wssAcl = new SPAcl<BdcRightsInternal>();
			foreach (IAccessControlEntry accessControlEntry in aces)
			{
				this.Add(accessControlEntry);
			}
		}

		// Token: 0x060201FE RID: 131582 RVA: 0x00B1F094 File Offset: 0x00B1D294
		internal BdcAccessControlList(AccessControlEntryStruct[] aces)
		{
			this.wssAcl = new SPAcl<BdcRightsInternal>();
			foreach (AccessControlEntryStruct accessControlEntryStruct in aces)
			{
				try
				{
					this.AddAce(accessControlEntryStruct);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1418515U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Failed in adding the ACL for the Principal : {0}. Exception details : {1} ", new object[]
					{
						accessControlEntryStruct.PrincipalName,
						ex.ToString()
					});
					if (!this.IsIdentityNotMappedException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x060201FF RID: 131583 RVA: 0x00B1F134 File Offset: 0x00B1D334
		internal BdcAccessControlList(MetadataObjectStruct metadataObjectStruct, BdcServiceApplicationProxy serviceProxy)
			: this(metadataObjectStruct, null, serviceProxy)
		{
		}

		// Token: 0x06020200 RID: 131584 RVA: 0x00B1F13F File Offset: 0x00B1D33F
		internal BdcAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, BdcServiceApplicationProxy serviceProxy)
			: this(metadataObjectStruct, settingId, true, serviceProxy)
		{
		}

		// Token: 0x06020201 RID: 131585 RVA: 0x00B1F14C File Offset: 0x00B1D34C
		internal BdcAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, BdcServiceApplicationProxy serviceProxy)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			AccessControlEntryStruct[] accessControlEntries = serviceProxy.GetAccessControlEntries(metadataObjectStruct, settingId, fallback);
			this.wssAcl = new SPAcl<BdcRightsInternal>();
			foreach (AccessControlEntryStruct accessControlEntryStruct in accessControlEntries)
			{
				try
				{
					this.AddAce(accessControlEntryStruct);
				}
				catch (Exception ex)
				{
					if (!this.IsIdentityNotMappedException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06020202 RID: 131586 RVA: 0x00B1F1E8 File Offset: 0x00B1D3E8
		internal void SaveAs(MetadataObjectStruct metadataObjectStruct, string settingId, BdcServiceApplicationProxy serviceProxy)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			AccessControlEntryStruct[] array = this.ConstructAcesToSend(true);
			serviceProxy.SetAccessControlEntries(metadataObjectStruct, array, settingId);
		}

		// Token: 0x06020203 RID: 131587 RVA: 0x00B1F228 File Offset: 0x00B1D428
		internal void SaveAs(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AccessControlEntryStruct[] array = this.ConstructAcesToSend(false);
			IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
			individuallySecurableMetadataObjectAccessor.SetAccessControlEntriesInternal(metadataObjectStruct, array, settingId, dbSessionWrapper);
		}

		// Token: 0x06020204 RID: 131588 RVA: 0x00B1F264 File Offset: 0x00B1D464
		private bool IsExempt(BdcRights rights)
		{
			return (rights == BdcRights.Execute && this.EnableSystemAccess && SPSecurity.ImpersonatingSelf) || ((rights & BdcRights.Execute) == BdcRights.None && (BdcAccessControlList.IsFarmAdministrator(SPFarm.Local, true) || (!BdcAccessControlList.CameThroughRemoteAdminService && (BdcAccessControlList.CameFromTenantAdminSite || BdcAccessControlList.IsOnTenantAdminSite())) || this.IsWfeApplicationPoolOnApplicationServer()));
		}

		// Token: 0x06020205 RID: 131589 RVA: 0x00B1F2C4 File Offset: 0x00B1D4C4
		internal static bool IsFarmAdministrator(SPFarm farm, bool allowContentApplicationAccess)
		{
			ULS.SendTraceTag(401996U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking if user is Farm Admin.");
			bool flag = farm.CurrentUserIsAdministrator(allowContentApplicationAccess);
			if (flag && BdcAccessControlList.IsAnonymousClaimsUser())
			{
				ULS.SendTraceTag(401997U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Farm Admin check cannot succeed in Anonymous Authentication.");
				return false;
			}
			return flag;
		}

		// Token: 0x06020206 RID: 131590 RVA: 0x00B1F314 File Offset: 0x00B1D514
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private static bool IsAnonymousClaimsUser()
		{
			ULS.SendTraceTag(401998U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking if user is Anonymous.");
			bool flag;
			try
			{
				IPrincipal currentPrincipal = Thread.CurrentPrincipal;
				if (currentPrincipal == null || currentPrincipal.Identity == null || !(currentPrincipal.Identity is IClaimsIdentity))
				{
					ULS.SendTraceTag(401999U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Thread.CurrentPrincipal.Identity did not exist.");
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(402000U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Thread.CurrentPrincipal.Identity existed.");
					flag = !currentPrincipal.Identity.IsAuthenticated;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(402001U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Error while checking for Administrator status: " + ex.ToString());
				flag = true;
			}
			return flag;
		}

		// Token: 0x06020207 RID: 131591 RVA: 0x00B1F3D0 File Offset: 0x00B1D5D0
		internal static bool IsOnTenantAdminSite()
		{
			return SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Site != null && SPAdministrationSiteType.TenantAdministration == SPContext.Current.Web.Site.AdministrationSiteType;
		}

		// Token: 0x06020208 RID: 131592 RVA: 0x00B1F410 File Offset: 0x00B1D610
		private bool IsWfeApplicationPoolOnApplicationServer()
		{
			bool flag2;
			lock (BdcAccessControlList.wfeAppPoolsLock)
			{
				if (BdcAccessControlList.wfeAppPools == null)
				{
					BdcAccessControlList.RefreshWebFrontEndApplicationPools();
				}
				flag2 = BdcAccessControlList.wfeAppPools.DoesUserHavePermissions(BdcRightsInternal.Edit);
			}
			return flag2;
		}

		// Token: 0x06020209 RID: 131593 RVA: 0x00B1F464 File Offset: 0x00B1D664
		internal static void RefreshWebFrontEndApplicationPools()
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			SPAcl<BdcRightsInternal> spacl = new SPAcl<BdcRightsInternal>();
			BdcService value = SPFarm.LocalOrThrow.Services.GetValue<BdcService>();
			if (value != null)
			{
				foreach (SPServiceApplication spserviceApplication in value.Applications)
				{
					BdcServiceApplication bdcServiceApplication = spserviceApplication as BdcServiceApplication;
					foreach (SecurityIdentifier securityIdentifier in bdcServiceApplication.WebFrontEndApplicationPools)
					{
						NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
						SPClaim spclaim = local.ConvertIdentifierToClaim(ntaccount.Value, SPIdentifierTypes.WindowsSamAccountName);
						string text = local.EncodeClaim(spclaim);
						spacl.Add(text, BdcRightsInternal.Edit | BdcRightsInternal.SetPermissions | BdcRightsInternal.SelectableInClients, BdcRightsInternal.None);
					}
				}
			}
			BdcAccessControlList.wfeAppPools = spacl;
		}

		// Token: 0x0602020A RID: 131594 RVA: 0x00B1F568 File Offset: 0x00B1D768
		internal static void ClearWebFrontEndApplicationPools()
		{
			lock (BdcAccessControlList.wfeAppPoolsLock)
			{
				BdcAccessControlList.wfeAppPools = null;
			}
		}

		// Token: 0x0602020B RID: 131595 RVA: 0x00B1F5A8 File Offset: 0x00B1D7A8
		internal static bool IsSystemAce(AccessControlEntryStruct ace)
		{
			return ace.Rights == BdcAccessControlList.ExecuteRightsValue && string.CompareOrdinal(ace.PrincipalName, "Sharepoint\\SYSTEM") == 0;
		}

		// Token: 0x1700A4C5 RID: 42181
		// (get) Token: 0x0602020C RID: 131596 RVA: 0x00B1F5CC File Offset: 0x00B1D7CC
		private static AccessControlEntryStruct SystemAce
		{
			get
			{
				return new AccessControlEntryStruct("Sharepoint\\SYSTEM", null, null, BdcAccessControlList.ExecuteRightsValue);
			}
		}

		// Token: 0x0602020D RID: 131597 RVA: 0x00B1F5E0 File Offset: 0x00B1D7E0
		private AccessControlEntryStruct[] ConstructAcesToSend(bool populateDisplayName)
		{
			int num = this.wssAcl.Count;
			if (this.EnableSystemAccess)
			{
				num++;
			}
			AccessControlEntryStruct[] array = new AccessControlEntryStruct[num];
			for (int i = 0; i < this.wssAcl.Count; i++)
			{
				array[i] = new AccessControlEntryStruct(this.wssAcl[i].PrincipalName, populateDisplayName ? this.wssAcl[i].DisplayName : null, this.wssAcl[i].RawSid, (ulong)this.wssAcl[i].GrantRightsMask);
			}
			if (this.EnableSystemAccess)
			{
				array[num - 1] = BdcAccessControlList.SystemAce;
			}
			return array;
		}

		// Token: 0x0602020E RID: 131598 RVA: 0x00B1F688 File Offset: 0x00B1D888
		private void AddAce(AccessControlEntryStruct ace)
		{
			if (BdcAccessControlList.IsSystemAce(ace))
			{
				this.EnableSystemAccess = true;
				return;
			}
			this.wssAcl.Add(ace.PrincipalName, ace.PrincipalDisplayName, ace.PrincipalBinaryForm, (BdcRightsInternal)ace.Rights, (BdcRightsInternal)Convert.ToUInt64(BdcRights.None, CultureInfo.InvariantCulture));
		}

		// Token: 0x0602020F RID: 131599 RVA: 0x00B1F6DC File Offset: 0x00B1D8DC
		public void Add(IAccessControlEntry ace)
		{
			if (ace == null)
			{
				throw new ArgumentNullException("ace");
			}
			if (ace is IndividualAccessControlEntry)
			{
				ULS.SendTraceTag(962998378U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Concat(new string[]
				{
					"Adding WSS ACE with Identity '",
					ace.IdentityName,
					"' and Rights '",
					ace.Rights.ToString(),
					"'"
				}));
				try
				{
					this.wssAcl.Add(ace.IdentityName, (BdcRightsInternal)Convert.ToUInt64(ace.Rights, CultureInfo.InvariantCulture), (BdcRightsInternal)Convert.ToUInt64(BdcRights.None, CultureInfo.InvariantCulture));
					goto IL_0101;
				}
				catch (Exception ex)
				{
					if (!this.IsIdentityNotMappedException(ex))
					{
						throw;
					}
					goto IL_0101;
				}
				goto IL_00B5;
				IL_0101:
				this.aces = null;
				return;
			}
			IL_00B5:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_BadAceType"), new object[]
			{
				ace.GetType().ToString(),
				typeof(IndividualAccessControlEntry).ToString()
			}), "ace");
		}

		// Token: 0x06020210 RID: 131600 RVA: 0x00B1F804 File Offset: 0x00B1DA04
		public void Clear()
		{
			this.wssAcl.Clear();
			this.aces = null;
		}

		// Token: 0x06020211 RID: 131601 RVA: 0x00B1F818 File Offset: 0x00B1DA18
		public IAccessControlList Clone()
		{
			BdcAccessControlList bdcAccessControlList = new BdcAccessControlList();
			SPAcl<BdcRightsInternal> spacl = new SPAcl<BdcRightsInternal>();
			foreach (SPAce<BdcRightsInternal> space in this.wssAcl)
			{
				spacl.Add(space.PrincipalName, space.GrantRightsMask, space.DenyRightsMask);
			}
			bdcAccessControlList.wssAcl = spacl;
			return bdcAccessControlList;
		}

		// Token: 0x06020212 RID: 131602 RVA: 0x00B1F88C File Offset: 0x00B1DA8C
		public IEnumerator<IAccessControlEntry> GetEnumerator()
		{
			if (this.aces == null)
			{
				lock (this.syncRoot)
				{
					if (this.aces == null)
					{
						this.aces = new List<IAccessControlEntry>();
						foreach (SPAce<BdcRightsInternal> space in this.wssAcl)
						{
							if (space.IsWindowsAuthenticationMode)
							{
								this.aces.Add(new WindowsAccessControlEntry(space.PrincipalName, (BdcRights)space.GrantRightsMask));
							}
							else
							{
								this.aces.Add(new IndividualAccessControlEntry(space.PrincipalName, (BdcRights)space.GrantRightsMask));
							}
						}
					}
				}
			}
			return this.aces.GetEnumerator();
		}

		// Token: 0x06020213 RID: 131603 RVA: 0x00B1F968 File Offset: 0x00B1DB68
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<IAccessControlEntry>)this).GetEnumerator();
		}

		// Token: 0x06020214 RID: 131604 RVA: 0x00B1F970 File Offset: 0x00B1DB70
		public bool AccessCheck(BdcRights rights)
		{
			BdcAccessControlList.accessCheckCasPerms.Assert();
			bool flag;
			try
			{
				try
				{
					foreach (SPAce<BdcRightsInternal> space in this.wssAcl)
					{
						if (space.PrincipalName.Equals(BdcAccessControlList.EncodedAnonymousUsers, StringComparison.Ordinal))
						{
							this.wssAcl.AnonymousPermissionMask = space.GrantRightsMask & BdcRightsInternal.Execute;
						}
						else if (space.PrincipalName.Equals(BdcAccessControlList.EncodedNtAuthUsers, StringComparison.Ordinal) && new SPAcl<BdcRightsInternal> { 
						{
							BdcAccessControlList.EncodedAllAuthenticatedUsers,
							space.GrantRightsMask,
							space.DenyRightsMask
						} }.DoesUserHavePermissions((BdcRightsInternal)Convert.ToUInt64(rights, CultureInfo.CurrentCulture)))
						{
							return true;
						}
					}
					flag = this.wssAcl.DoesUserHavePermissions((BdcRightsInternal)Convert.ToUInt64(rights, CultureInfo.CurrentCulture)) || this.IsExempt(rights);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			finally
			{
				this.wssAcl.AnonymousPermissionMask = BdcRightsInternal.None;
			}
			return flag;
		}

		// Token: 0x1700A4C6 RID: 42182
		// (get) Token: 0x06020215 RID: 131605 RVA: 0x00B1FA90 File Offset: 0x00B1DC90
		internal static string EncodedNtAuthUsers
		{
			get
			{
				if (BdcAccessControlList.encodedNtAuthUsers == null)
				{
					SPClaimProviderManager local = SPClaimProviderManager.Local;
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
					SPClaim spclaim = local.ConvertIdentifierToClaim(securityIdentifier.Value, SPIdentifierTypes.WindowsSecurityGroupSid);
					BdcAccessControlList.encodedNtAuthUsers = local.EncodeClaim(spclaim);
				}
				return BdcAccessControlList.encodedNtAuthUsers;
			}
		}

		// Token: 0x1700A4C7 RID: 42183
		// (get) Token: 0x06020216 RID: 131606 RVA: 0x00B1FAD4 File Offset: 0x00B1DCD4
		public static string EncodedAnonymousUsers
		{
			get
			{
				if (BdcAccessControlList.encodedAnonymousUsers == null)
				{
					SPClaimProviderManager local = SPClaimProviderManager.Local;
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null);
					SPClaim spclaim = local.ConvertIdentifierToClaim(securityIdentifier.Value, SPIdentifierTypes.WindowsSecurityGroupSid);
					BdcAccessControlList.encodedAnonymousUsers = local.EncodeClaim(spclaim);
				}
				return BdcAccessControlList.encodedAnonymousUsers;
			}
		}

		// Token: 0x06020217 RID: 131607 RVA: 0x00B1FB18 File Offset: 0x00B1DD18
		public static string TranslateAceToFriendlyString(AccessControlEntryStruct ace)
		{
			if (ace == null)
			{
				throw new ArgumentNullException("ace");
			}
			string principalName = ace.PrincipalName;
			if (principalName.Equals(BdcAccessControlList.EncodedNtAuthUsers, StringComparison.Ordinal))
			{
				return BdcAccessControlList.DecodedNtAuthUsers;
			}
			if (principalName.Equals(BdcAccessControlList.EncodedAnonymousUsers, StringComparison.Ordinal))
			{
				return "NT Authority\\Anonymous Logon";
			}
			SPClaim spclaim = SPClaimProviderManager.Local.DecodeClaim(principalName);
			if (spclaim.OriginalIssuer.ToUpperInvariant() == "WINDOWS")
			{
				if (spclaim.ClaimType == SPClaimTypes.UserLogonName)
				{
					return spclaim.Value;
				}
				if (spclaim.ClaimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid")
				{
					return BdcAccessControlList.TranslateSidToName(spclaim.Value);
				}
			}
			if (!SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, spclaim.OriginalIssuer) || !(spclaim.ClaimType == SPClaimTypes.UserLogonName))
			{
				return string.Concat(new string[] { "STS|", spclaim.OriginalIssuer, "|", spclaim.ClaimType, "|", spclaim.Value, "|", spclaim.ValueType });
			}
			string[] array = spclaim.OriginalIssuer.Split(new char[] { ':' });
			if (array.Length != 2 || array[0] != "Forms")
			{
				ULS.SendTraceTag(1718448181U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "OriginalIssuer " + spclaim.OriginalIssuer + " is an unrecognized format of FBA issuer.");
				throw new InvalidOperationException();
			}
			return array[1] + ":" + spclaim.Value;
		}

		// Token: 0x06020218 RID: 131608 RVA: 0x00B1FCA9 File Offset: 0x00B1DEA9
		private static string TranslateSidToName(string sid)
		{
			return new SecurityIdentifier(sid).Translate(typeof(NTAccount)).Value;
		}

		// Token: 0x06020219 RID: 131609 RVA: 0x00B1FCC8 File Offset: 0x00B1DEC8
		public static string TranslateFriendlyStringToEncodedClaimUsingContext(string friendly, ParseContext pc)
		{
			if (friendly == null)
			{
				throw new ArgumentNullException("friendly");
			}
			string text;
			if (!pc.ClaimsMap.TryGetValue(friendly, out text))
			{
				text = BdcAccessControlList.TranslateFriendlyStringToEncodedClaim(friendly);
				pc.ClaimsMap.Add(friendly, text);
			}
			return text;
		}

		// Token: 0x0602021A RID: 131610 RVA: 0x00B1FD08 File Offset: 0x00B1DF08
		public static string TranslateFriendlyStringToEncodedClaim(string friendly)
		{
			if (friendly == null)
			{
				throw new ArgumentNullException("friendly");
			}
			if (friendly.Equals(BdcAccessControlList.DecodedNtAuthUsers, StringComparison.OrdinalIgnoreCase))
			{
				return BdcAccessControlList.EncodedNtAuthUsers;
			}
			if (friendly.Equals("NT Authority\\Anonymous Logon", StringComparison.OrdinalIgnoreCase))
			{
				return BdcAccessControlList.EncodedAnonymousUsers;
			}
			string text;
			if (friendly.IndexOf('|') < 0)
			{
				if (friendly.IndexOf(':') < 0)
				{
					text = BdcAccessControlList.TranslateWindowsString(friendly);
				}
				else
				{
					text = BdcAccessControlList.TranslateMembershipString(friendly);
				}
			}
			else
			{
				string[] array = friendly.Split(new char[] { '|' });
				if (!BdcAccessControlList.VerifyFriendlyStringParts(array))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnrecognizedClaimType"), new object[]
					{
						array[0],
						friendly
					}));
				}
				string text2;
				if ((text2 = array[0].ToUpperInvariant()) != null)
				{
					if (text2 == "WINDOWS")
					{
						return BdcAccessControlList.TranslateWindowsString(array[1]);
					}
					if (text2 == "MEMBERSHIP")
					{
						return BdcAccessControlList.TranslateMembershipString(array[1]);
					}
					if (text2 == "ROLE")
					{
						return BdcAccessControlList.TranslateRolesString(array[1]);
					}
					if (text2 == "STS")
					{
						string text3 = array[1];
						string text4 = array[2];
						string text5 = array[3];
						string text6 = array[4];
						return BdcAccessControlList.Encode(new SPClaim(text4, text5, text6, text3));
					}
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnrecognizedClaimType"), new object[]
				{
					array[0],
					friendly
				}));
			}
			return text;
		}

		// Token: 0x0602021B RID: 131611 RVA: 0x00B1FE93 File Offset: 0x00B1E093
		private static string TranslateMembershipString(string membershipString)
		{
			return BdcAccessControlList.Encode(SPClaimProviderManager.Local.ConvertIdentifierToClaim(membershipString, SPIdentifierTypes.FormsUser));
		}

		// Token: 0x0602021C RID: 131612 RVA: 0x00B1FEA6 File Offset: 0x00B1E0A6
		private static string TranslateRolesString(string rolesString)
		{
			return BdcAccessControlList.Encode(SPClaimProviderManager.Local.ConvertIdentifierToClaim(rolesString, SPIdentifierTypes.FormsRole));
		}

		// Token: 0x0602021D RID: 131613 RVA: 0x00B1FEBC File Offset: 0x00B1E0BC
		private static string TranslateWindowsString(string windowsString)
		{
			AdvApi.SID sid;
			SPClaim spclaim;
			if (BdcAccessControlList.IsGroup(windowsString, out sid))
			{
				string text = BdcAccessControlList.ConvertSidToString(sid);
				spclaim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(text, SPIdentifierTypes.WindowsSecurityGroupSid);
			}
			else
			{
				spclaim = SPClaimProviderManager.Local.ConvertIdentifierToClaim(windowsString, SPIdentifierTypes.WindowsSamAccountName);
			}
			return BdcAccessControlList.Encode(spclaim);
		}

		// Token: 0x0602021E RID: 131614 RVA: 0x00B1FEFC File Offset: 0x00B1E0FC
		private static string ConvertSidToString(AdvApi.SID sid)
		{
			IntPtr intPtr;
			AdvApi.ConvertSidToStringSid(ref sid, out intPtr);
			string text = null;
			try
			{
				text = Marshal.PtrToStringAuto(intPtr);
			}
			finally
			{
				AdvApi.LocalFree(intPtr);
			}
			return text;
		}

		// Token: 0x0602021F RID: 131615 RVA: 0x00B1FF38 File Offset: 0x00B1E138
		public static string Encode(SPClaim claim)
		{
			return SPClaimProviderManager.Local.EncodeClaim(claim);
		}

		// Token: 0x06020220 RID: 131616 RVA: 0x00B1FF48 File Offset: 0x00B1E148
		private static bool IsGroup(string strAccountName, out AdvApi.SID outSid)
		{
			if (string.IsNullOrEmpty(strAccountName) || strAccountName.Length < 4 || strAccountName.IndexOf('\\') < 1)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[] { strAccountName }));
			}
			StringBuilder stringBuilder = null;
			int num = 0;
			int num2 = 0;
			AdvApi.SID sid = default(AdvApi.SID);
			AdvApi.SID_NAME_USE sid_NAME_USE;
			try
			{
				AdvApi.LookupAccountName(null, strAccountName, out sid, ref num, stringBuilder, ref num2, out sid_NAME_USE);
			}
			catch (Win32Exception)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[] { strAccountName }));
			}
			if (num == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[] { strAccountName }));
			}
			stringBuilder = new StringBuilder(num2);
			try
			{
				AdvApi.LookupAccountName(null, strAccountName, out sid, ref num, stringBuilder, ref num2, out sid_NAME_USE);
			}
			catch (Win32Exception)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameDidNotResolve"), new object[] { strAccountName }));
			}
			outSid = sid;
			if (sid_NAME_USE == AdvApi.SID_NAME_USE.SidTypeGroup || sid_NAME_USE == AdvApi.SID_NAME_USE.SidTypeWellKnownGroup)
			{
				return true;
			}
			if (sid_NAME_USE == AdvApi.SID_NAME_USE.SidTypeUser)
			{
				return false;
			}
			if (sid_NAME_USE == AdvApi.SID_NAME_USE.SidTypeAlias)
			{
				return true;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_NameResolvedToWrongType"), new object[] { strAccountName }));
		}

		// Token: 0x06020221 RID: 131617 RVA: 0x00B200D0 File Offset: 0x00B1E2D0
		internal static bool IsFriendlyWindowsClaim(ref string friendly)
		{
			if (friendly == null)
			{
				throw new ArgumentNullException("friendly");
			}
			if (friendly.IndexOf('|') < 0)
			{
				return friendly.IndexOf(':') < 0;
			}
			string[] array = friendly.Split(new char[] { '|' });
			if (!BdcAccessControlList.VerifyFriendlyStringParts(array))
			{
				return false;
			}
			string text;
			if ((text = array[0].ToUpperInvariant()) != null)
			{
				if (text == "WINDOWS")
				{
					friendly = array[1];
					return true;
				}
				if (text == "STS")
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x06020222 RID: 131618 RVA: 0x00B2015C File Offset: 0x00B1E35C
		private static bool VerifyFriendlyStringParts(string[] parts)
		{
			string text;
			if ((text = parts[0].ToUpperInvariant()) != null)
			{
				if (!(text == "WINDOWS"))
				{
					if (!(text == "MEMBERSHIP"))
					{
						if (!(text == "ROLE"))
						{
							if (text == "STS")
							{
								if (parts.Length == 5)
								{
									return true;
								}
							}
						}
						else if (parts.Length == 2)
						{
							return true;
						}
					}
					else if (parts.Length == 2)
					{
						return true;
					}
				}
				else if (parts.Length == 2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06020223 RID: 131619 RVA: 0x00B201CC File Offset: 0x00B1E3CC
		private bool IsIdentityNotMappedException(Exception exception)
		{
			bool flag = exception is IdentityNotMappedException || exception is NotSupportedException || exception is ActiveDirectoryObjectNotFoundException;
			if (flag)
			{
				return flag;
			}
			for (Exception ex = exception.InnerException; ex != null; ex = ex.InnerException)
			{
				flag = ex is IdentityNotMappedException || ex is NotSupportedException || ex is ActiveDirectoryObjectNotFoundException;
				if (flag)
				{
					break;
				}
			}
			return flag;
		}

		// Token: 0x0401A47C RID: 107644
		private const string decodedNtAuthUsers = "NT Authority\\Authenticated Users";

		// Token: 0x0401A47D RID: 107645
		internal const string DecodedAnonymousUsers = "NT Authority\\Anonymous Logon";

		// Token: 0x0401A47E RID: 107646
		internal const string CameFromTenantAdminSiteHeaderName = "IsTenantAdmin";

		// Token: 0x0401A47F RID: 107647
		internal const string CameFromTenantAdminSiteHeaderNamespace = "Bdc";

		// Token: 0x0401A480 RID: 107648
		internal const string SystemAccountName = "Sharepoint\\SYSTEM";

		// Token: 0x0401A481 RID: 107649
		internal const string CameThroughRemoteAdminServiceHeaderName = "CameThroughRemoteAdminService";

		// Token: 0x0401A482 RID: 107650
		internal const string CameThroughRemoteAdminServiceHeaderNamespace = "Bdc";

		// Token: 0x0401A483 RID: 107651
		private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);

		// Token: 0x0401A484 RID: 107652
		private static EnvironmentPermission envPermission = new EnvironmentPermission(PermissionState.Unrestricted);

		// Token: 0x0401A485 RID: 107653
		private static PermissionSet accessCheckCasPerms = new PermissionSet(PermissionState.None);

		// Token: 0x0401A486 RID: 107654
		private static readonly string localizedAnonymousUsers = new SecurityIdentifier(WellKnownSidType.AnonymousSid, null).Translate(typeof(NTAccount)).Value;

		// Token: 0x0401A487 RID: 107655
		private static readonly string localizedNtAuthUsers = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;

		// Token: 0x0401A488 RID: 107656
		[ThreadStatic]
		internal static bool CameFromTenantAdminSite;

		// Token: 0x0401A489 RID: 107657
		private object syncRoot = new object();

		// Token: 0x0401A48A RID: 107658
		private IList<IAccessControlEntry> aces;

		// Token: 0x0401A48B RID: 107659
		private SPAcl<BdcRightsInternal> wssAcl;

		// Token: 0x0401A48C RID: 107660
		private static SPAcl<BdcRightsInternal> wfeAppPools;

		// Token: 0x0401A48D RID: 107661
		private static object wfeAppPoolsLock = new object();

		// Token: 0x0401A48E RID: 107662
		[ThreadStatic]
		internal static bool CameThroughRemoteAdminService;

		// Token: 0x0401A48F RID: 107663
		private static string encodedNtAuthUsers;

		// Token: 0x0401A490 RID: 107664
		private static string encodedAnonymousUsers;

		// Token: 0x0401A491 RID: 107665
		private static readonly string EncodedAllAuthenticatedUsers = SPClaimProviderManager.Local.EncodeClaim(SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true));

		// Token: 0x0401A492 RID: 107666
		private static readonly ulong ExecuteRightsValue = Convert.ToUInt64(BdcRights.Execute, CultureInfo.InvariantCulture);
	}
}
