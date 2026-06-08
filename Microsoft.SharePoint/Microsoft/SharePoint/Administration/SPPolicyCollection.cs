using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web.Configuration;
using System.Xml;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000977 RID: 2423
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPolicyCollection : SPAutoSerializingObject, IEnumerable
	{
		// Token: 0x17001C61 RID: 7265
		// (get) Token: 0x06006434 RID: 25652 RVA: 0x002F35AE File Offset: 0x002F17AE
		private int PolicyCacheSpecialPolicies
		{
			get
			{
				return 3 + (this.m_Parent.UseClaimsAuthentication ? 2 : 0);
			}
		}

		// Token: 0x17001C62 RID: 7266
		// (get) Token: 0x06006435 RID: 25653 RVA: 0x002F35C3 File Offset: 0x002F17C3
		// (set) Token: 0x06006436 RID: 25654 RVA: 0x002F35CC File Offset: 0x002F17CC
		public SPAnonymousPolicy AnonymousPolicy
		{
			get
			{
				return this.m_AnonymousPolicy;
			}
			set
			{
				if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (this.m_AnonymousPolicy != value)
				{
					this.m_AnonymousPolicy = value;
					this.EventLogAdd(null, null, PolicyChangeType.Modify);
					this.DirtyPolicyCache();
				}
			}
		}

		// Token: 0x17001C63 RID: 7267
		// (get) Token: 0x06006437 RID: 25655 RVA: 0x002F3620 File Offset: 0x002F1820
		public AuthenticationMode AuthenticationMode
		{
			get
			{
				if (this.m_ZoneId != -1)
				{
					return this.m_Parent.GetIisSettingsWithFallback((SPUrlZone)this.m_ZoneId).AuthenticationMode;
				}
				if (this.m_Parent.UseClaimsAuthentication)
				{
					return AuthenticationMode.Forms;
				}
				return AuthenticationMode.Windows;
			}
		}

		// Token: 0x17001C64 RID: 7268
		// (get) Token: 0x06006438 RID: 25656 RVA: 0x002F3652 File Offset: 0x002F1852
		public int Count
		{
			get
			{
				return this.m_Policies.Count;
			}
		}

		// Token: 0x17001C65 RID: 7269
		// (get) Token: 0x06006439 RID: 25657 RVA: 0x002F365F File Offset: 0x002F185F
		internal SPWebApplication Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x17001C66 RID: 7270
		// (get) Token: 0x0600643A RID: 25658 RVA: 0x002F3668 File Offset: 0x002F1868
		internal static object[] NullPolicyCache
		{
			get
			{
				return new object[]
				{
					SPBasePermissions.FullMask,
					SPBasePermissions.EmptyMask,
					SPBasePermissions.EmptyMask
				};
			}
		}

		// Token: 0x17001C67 RID: 7271
		// (get) Token: 0x0600643B RID: 25659 RVA: 0x002F36A4 File Offset: 0x002F18A4
		internal object[] PolicyCache
		{
			get
			{
				SPWebApplication parent = this.Parent;
				int num = 0;
				SPBasePermissions spbasePermissions = parent.RightsMask;
				this.m_PolicyCache[num] = spbasePermissions;
				num += SPPolicyCollection.PolicyCacheFieldsExtra;
				this.m_PolicyCache[num] = parent.ApplicationPool.RawSid;
				num += SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				if (this.m_Parent.UseClaimsAuthentication)
				{
					SPClaim spclaim = SPClaimProviderManager.CreateUserClaim(this.m_Parent.ApplicationPool.Username, SPOriginalIssuerType.Windows);
					this.m_PolicyCache[num] = SPUtility.GetBinaryUserId(spclaim.ToEncodedString());
					num += SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
					spclaim = SPClaimProviderManager.CreateUserClaim(SPAdministrationWebApplication.Local.ApplicationPool.Username, SPOriginalIssuerType.Windows);
					this.m_PolicyCache[num] = SPUtility.GetBinaryUserId(spclaim.ToEncodedString());
					num += SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				}
				this.m_PolicyCache[num] = SPAdministrationWebApplication.Local.ApplicationPool.RawSid;
				num += SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);
				byte[] array = new byte[securityIdentifier.BinaryLength];
				securityIdentifier.GetBinaryForm(array, 0);
				this.m_PolicyCache[num] = array;
				object[] array2 = new object[this.m_PolicyCache.Length];
				this.m_PolicyCache.CopyTo(array2, 0);
				SPIisSettings iisSettingsWithFallback = this.m_Parent.GetIisSettingsWithFallback((SPUrlZone)this.m_ZoneId);
				if (iisSettingsWithFallback != null)
				{
					if (!iisSettingsWithFallback.EnableClientIntegration)
					{
						spbasePermissions &= (SPBasePermissions)9223371968135299071UL;
						array2[0] = spbasePermissions;
					}
					if (!iisSettingsWithFallback.AllowAnonymous)
					{
						array2[2] = SPBasePermissions.FullMask;
					}
				}
				int num2 = SPPolicyCollection.PolicyCacheFieldsExtra;
				num2 += this.PolicyCacheSpecialPolicies * SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				num2 += this.Count * SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				num2 += this.Parent.Policies.Count * SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				ULS.SendTraceTag(4585303U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Policy Cache object in WebApplication: {0} Zone: {1} has expected size {2}, actual size {3}.", new object[]
				{
					this.m_Parent.Id,
					this.m_ZoneId,
					num2,
					array2.Length
				});
				SPFarm farm = this.Parent.Farm;
				if (num2 != array2.Length)
				{
					ULS.SendTraceTag(4585304U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} possibly corrupt. It has expected size {2}, actual size {3}.", new object[]
					{
						this.m_Parent.Id,
						this.m_ZoneId,
						num2,
						array2.Length
					});
					if (farm != null)
					{
						ISet<int> serverDebugFlags = farm.ServerDebugFlags;
						if (serverDebugFlags.Contains(24))
						{
							this.ValidatePolicyCache(array2);
						}
					}
				}
				if (farm != null)
				{
					ISet<int> serverDebugFlags2 = farm.ServerDebugFlags;
					if (serverDebugFlags2.Contains(25))
					{
						this.LogPolicyObjectContents(array2);
					}
				}
				return array2;
			}
		}

		// Token: 0x17001C68 RID: 7272
		public SPPolicy this[int index]
		{
			get
			{
				return this.m_Policies[index];
			}
		}

		// Token: 0x17001C69 RID: 7273
		public SPPolicy this[string name]
		{
			get
			{
				SPPolicy sppolicy = null;
				int num;
				if (this.m_PoliciesUserNames.TryGetValue(name.ToLowerInvariant(), out num))
				{
					sppolicy = this.m_Policies[num];
				}
				return sppolicy;
			}
		}

		// Token: 0x0600643E RID: 25662 RVA: 0x002F39BE File Offset: 0x002F1BBE
		public SPPolicyCollection()
		{
		}

		// Token: 0x0600643F RID: 25663 RVA: 0x002F39C6 File Offset: 0x002F1BC6
		internal SPPolicyCollection(SPWebApplication parent, int zoneId)
		{
			this.m_Policies = new List<SPPolicy>();
			this.m_PoliciesUserNames = new Dictionary<string, int>();
			this.m_PoliciesIds = new Dictionary<string, int>();
			this.m_AnonymousPolicy = SPAnonymousPolicy.None;
			this.m_Parent = parent;
			this.m_ZoneId = zoneId;
		}

		// Token: 0x06006440 RID: 25664 RVA: 0x002F3A04 File Offset: 0x002F1C04
		public SPPolicy Add(string userName, string displayName)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicy sppolicy = new SPPolicy(userName, displayName, this);
			if (sppolicy.IsWindowsAuthenticationMode != (AuthenticationMode.Windows == this.AuthenticationMode) && !this.m_Parent.UseClaimsAuthentication)
			{
				throw new SPException(SPResource.GetString("PolicyAuthenticationModeMismatch", new object[0]));
			}
			int num;
			if (this.m_PoliciesIds.TryGetValue(sppolicy.Id, out num))
			{
				return this[num];
			}
			this.m_Policies.Add(sppolicy);
			sppolicy.Initialize(this);
			sppolicy.PolicyRoleBindings.RecalculatePolicyRights();
			this.UpdateDictionaries();
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "DisplayName", sppolicy.DisplayName },
				{
					"ZoneId",
					Convert.ToString(this.m_ZoneId)
				}
			};
			if (this.Parent != null)
			{
				dictionary["WebApplication"] = this.Parent.DisplayName;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Add", userName, dictionary);
			return sppolicy;
		}

		// Token: 0x06006441 RID: 25665 RVA: 0x002F3B17 File Offset: 0x002F1D17
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return this.m_Policies.GetEnumerator();
		}

		// Token: 0x06006442 RID: 25666 RVA: 0x002F3B2C File Offset: 0x002F1D2C
		public void Remove(int index)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicy sppolicy = this.m_Policies[index];
			this.EventLogAdd(sppolicy, null, PolicyChangeType.Delete);
			this.m_Policies.RemoveAt(index);
			this.DirtyPolicyCache();
			this.UpdateDictionaries();
			if (sppolicy != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "DisplayName", sppolicy.DisplayName },
					{
						"ZoneId",
						Convert.ToString(this.m_ZoneId)
					}
				};
				if (this.Parent != null)
				{
					dictionary["WebApplication"] = this.Parent.DisplayName;
				}
				SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Remove", sppolicy.UserName, dictionary);
			}
		}

		// Token: 0x06006443 RID: 25667 RVA: 0x002F3BF8 File Offset: 0x002F1DF8
		public void Remove(string name)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicy sppolicy = this[name];
			if (sppolicy == null)
			{
				throw new SPException(SPResource.GetString("PolicyNotFound", new object[0]));
			}
			this.EventLogAdd(sppolicy, null, PolicyChangeType.Delete);
			if (sppolicy != null)
			{
				this.m_Policies.Remove(sppolicy);
			}
			this.DirtyPolicyCache();
			this.UpdateDictionaries();
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "DisplayName", sppolicy.DisplayName },
				{
					"ZoneId",
					Convert.ToString(this.m_ZoneId)
				}
			};
			if (this.Parent != null)
			{
				dictionary["WebApplication"] = this.Parent.DisplayName;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Remove", name, dictionary);
		}

		// Token: 0x06006444 RID: 25668 RVA: 0x002F3CD4 File Offset: 0x002F1ED4
		internal void DirtyPolicyCache()
		{
			if (this.m_ZoneId == -1)
			{
				using (IEnumerator enumerator = Enum.GetValues(typeof(SPUrlZone)).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPUrlZone spurlZone = (SPUrlZone)obj;
						this.Parent.ZonePolicies(spurlZone).DirtyPolicyCache();
					}
					return;
				}
			}
			this.m_bIsPolicyCacheDirty = true;
		}

		// Token: 0x06006445 RID: 25669 RVA: 0x002F3D50 File Offset: 0x002F1F50
		internal void EventLogAdd(SPPolicy policy, SPPolicyRole role, PolicyChangeType type)
		{
			if (this.m_Parent.m_bDisablePolicyLogging)
			{
				return;
			}
			if (this.m_EventCache == null)
			{
				this.m_EventCache = new List<object>();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("EventLogWebApplication", new object[] { this.m_Parent.Name }));
			stringBuilder.AppendLine();
			string text;
			if (this.m_ZoneId == -1)
			{
				text = SPResource.GetString("PolicyAllZones", new object[0]);
			}
			else
			{
				text = ((SPUrlZone)this.m_ZoneId).ToString();
			}
			stringBuilder.Append(SPResource.GetString("EventLogZone", new object[] { text }));
			stringBuilder.AppendLine();
			switch (type)
			{
			case PolicyChangeType.Add:
				stringBuilder.Append(SPResource.GetString("PolicyBindingAddedEvent", new object[] { policy.UserName, role.Name }));
				break;
			case PolicyChangeType.Delete:
				if (role != null)
				{
					stringBuilder.Append(SPResource.GetString("PolicyBindingRemovedEvent", new object[] { policy.UserName, role.Name }));
				}
				else
				{
					stringBuilder.Append(SPResource.GetString("PolicyRemovedEvent", new object[] { policy.UserName }));
				}
				break;
			case PolicyChangeType.Modify:
				stringBuilder.Append(SPResource.GetString("PolicyAnonChangeEvent", new object[] { this.AnonymousPolicy.ToString() }));
				break;
			}
			if (role != null || policy != null)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				stringBuilder.Append(SPResource.GetString("PolicyRightsGrantedText", new object[] { SPUtility.PermissionName((role != null) ? role.GrantRightsMask : policy.GrantRightsMask) }));
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				stringBuilder.Append(SPResource.GetString("PolicyRightsDeniedText", new object[] { SPUtility.PermissionName((role != null) ? role.DenyRightsMask : policy.DenyRightsMask) }));
			}
			this.m_EventCache.Add(stringBuilder.ToString());
			this.m_EventCache.Add(type);
		}

		// Token: 0x06006446 RID: 25670 RVA: 0x002F3F90 File Offset: 0x002F2190
		internal void EventLogWrite()
		{
			if (this.m_EventCache != null)
			{
				string text = null;
				using (WindowsIdentity current = WindowsIdentity.GetCurrent())
				{
					text = current.Name;
				}
				for (int i = 0; i < this.m_EventCache.Count; i += 2)
				{
					switch ((PolicyChangeType)this.m_EventCache[i + 1])
					{
					case PolicyChangeType.Add:
						ULSEvent.eventULS6753.Send(text, this.m_EventCache[i].ToString());
						break;
					case PolicyChangeType.Delete:
						ULSEvent.eventULS6754.Send(text, this.m_EventCache[i].ToString());
						break;
					case PolicyChangeType.Modify:
						ULSEvent.eventULS6755.Send(text, this.m_EventCache[i].ToString());
						break;
					}
				}
				this.m_EventCache.Clear();
			}
		}

		// Token: 0x06006447 RID: 25671 RVA: 0x002F407C File Offset: 0x002F227C
		internal string GetSidForMigration(string oldLogin, string[] sidHistory)
		{
			foreach (string text in sidHistory)
			{
				int num;
				if (this.m_PoliciesIds.TryGetValue(text, out num) && string.Equals(this[num].UserName, oldLogin, StringComparison.InvariantCultureIgnoreCase))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x06006448 RID: 25672 RVA: 0x002F40D0 File Offset: 0x002F22D0
		private void CalculateAnonymousPermissions(ref SPBasePermissions grantPermission, ref SPBasePermissions denyPermission)
		{
			switch (this.AnonymousPolicy)
			{
			case SPAnonymousPolicy.None:
				grantPermission = grantPermission;
				denyPermission = denyPermission;
				return;
			case SPAnonymousPolicy.DenyWrite:
				grantPermission = grantPermission;
				denyPermission |= (SPBasePermissions)4611685812065333150UL;
				return;
			case SPAnonymousPolicy.DenyAll:
				grantPermission = grantPermission;
				denyPermission |= SPBasePermissions.FullMask;
				return;
			default:
				grantPermission = grantPermission;
				denyPermission |= SPBasePermissions.FullMask;
				return;
			}
		}

		// Token: 0x06006449 RID: 25673 RVA: 0x002F413C File Offset: 0x002F233C
		internal SPPolicy GetById(string id)
		{
			SPPolicy sppolicy = null;
			int num;
			if (this.m_PoliciesIds.TryGetValue(id, out num))
			{
				sppolicy = this.m_Policies[num];
				sppolicy.Initialize(this);
			}
			return sppolicy;
		}

		// Token: 0x0600644A RID: 25674 RVA: 0x002F4170 File Offset: 0x002F2370
		internal void Initialize(SPWebApplication parent)
		{
			this.m_Parent = parent;
			foreach (SPPolicy sppolicy in this.m_Policies)
			{
				sppolicy.Initialize(this);
			}
		}

		// Token: 0x0600644B RID: 25675 RVA: 0x002F41CC File Offset: 0x002F23CC
		internal void UnbindRoleFromAllPolicies(Guid id)
		{
			List<string> list = new List<string>();
			foreach (SPPolicy sppolicy in this.m_Policies)
			{
				bool flag = false;
				foreach (object obj in sppolicy.PolicyRoleBindings)
				{
					SPPolicyRole sppolicyRole = (SPPolicyRole)obj;
					if (sppolicyRole.Id == id)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					sppolicy.PolicyRoleBindings.RemoveById(id);
					if (sppolicy.PolicyRoleBindings.Count == 0)
					{
						list.Add(sppolicy.UserName);
					}
				}
			}
			foreach (string text in list)
			{
				this.Remove(text);
			}
		}

		// Token: 0x0600644C RID: 25676 RVA: 0x002F42EC File Offset: 0x002F24EC
		internal void UpdateDictionaries()
		{
			this.m_PoliciesIds.Clear();
			this.m_PoliciesUserNames.Clear();
			for (int i = 0; i < this.m_Policies.Count; i++)
			{
				SPPolicy sppolicy = this.m_Policies[i];
				this.m_PoliciesIds[sppolicy.Id] = i;
				this.m_PoliciesUserNames[sppolicy.UserName.ToLowerInvariant()] = i;
			}
		}

		// Token: 0x0600644D RID: 25677 RVA: 0x002F435C File Offset: 0x002F255C
		internal bool UpdatePolicyCache()
		{
			if (!this.m_bIsPolicyCacheDirty)
			{
				return false;
			}
			SPPolicyCollection policies = this.m_Parent.Policies;
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			SPBasePermissions spbasePermissions2 = SPBasePermissions.EmptyMask;
			this.CalculateAnonymousPermissions(ref spbasePermissions, ref spbasePermissions2);
			policies.CalculateAnonymousPermissions(ref spbasePermissions, ref spbasePermissions2);
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			int num = SPPolicyCollection.PolicyCacheFieldsExtra;
			num += this.PolicyCacheSpecialPolicies * SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
			foreach (SPPolicy sppolicy in this.m_Policies)
			{
				dictionary[sppolicy.Id] = num;
				num += SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
			}
			int num2 = num;
			foreach (object obj in policies)
			{
				SPPolicy sppolicy2 = (SPPolicy)obj;
				if (!dictionary.ContainsKey(sppolicy2.Id))
				{
					dictionary[sppolicy2.Id] = num;
					num += SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
				}
			}
			object[] array = new object[num];
			byte[] array2 = new byte[] { 0 };
			num = SPPolicyCollection.PolicyCacheFieldsExtra;
			for (int i = 0; i < this.PolicyCacheSpecialPolicies; i++)
			{
				array[num++] = array2;
				array[num++] = (PolicyCacheFlags)7;
				array[num++] = SPBasePermissions.FullMask;
				array[num++] = SPBasePermissions.EmptyMask;
			}
			foreach (SPPolicy sppolicy3 in this.m_Policies)
			{
				if (sppolicy3.BinaryId != null)
				{
					array[num++] = sppolicy3.BinaryId;
				}
				else
				{
					array[num++] = SPUtility.ByteArrayFromString(sppolicy3.UserName.ToLowerInvariant());
					ULS.SendTraceTag(898119U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", new object[] { sppolicy3.UserName });
				}
				array[num++] = sppolicy3.Flags;
				array[num++] = sppolicy3.GrantRightsMask;
				array[num++] = sppolicy3.DenyRightsMask;
				spbasePermissions2 |= sppolicy3.DenyRightsMask;
			}
			foreach (object obj2 in policies)
			{
				SPPolicy sppolicy4 = (SPPolicy)obj2;
				num = dictionary[sppolicy4.Id];
				if (num < num2)
				{
					num++;
					array[num] = (PolicyCacheFlags)array[num] | sppolicy4.Flags;
					num++;
					array[num++] = (SPBasePermissions)array[num] | sppolicy4.GrantRightsMask;
					array[num] = (SPBasePermissions)array[num] | sppolicy4.DenyRightsMask;
				}
				else
				{
					if (sppolicy4.BinaryId != null)
					{
						array[num++] = sppolicy4.BinaryId;
					}
					else
					{
						array[num++] = SPUtility.ByteArrayFromString(sppolicy4.UserName.ToLowerInvariant());
						ULS.SendTraceTag(898120U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", new object[] { sppolicy4.UserName });
					}
					array[num++] = sppolicy4.Flags;
					array[num++] = sppolicy4.GrantRightsMask;
					array[num] = sppolicy4.DenyRightsMask;
				}
				spbasePermissions2 |= sppolicy4.DenyRightsMask;
			}
			num = 0;
			array[num++] = SPBasePermissions.EmptyMask;
			array[num++] = spbasePermissions;
			array[num++] = spbasePermissions2;
			this.m_PolicyCache = array;
			this.m_bIsPolicyCacheDirty = false;
			return true;
		}

		// Token: 0x0600644E RID: 25678 RVA: 0x002F47D0 File Offset: 0x002F29D0
		internal void ValidatePolicyCache(object[] policyCache)
		{
			try
			{
				if ((policyCache.Length - SPPolicyCollection.PolicyCacheFieldsExtra) % SPPolicyCollection.PolicyCacheFieldsPerPrincipal == 0)
				{
					Hashtable hashtable = new Hashtable(policyCache.Length);
					int num = (policyCache.Length - SPPolicyCollection.PolicyCacheFieldsExtra) / SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
					for (int i = 0; i < num; i++)
					{
						byte[] array = (byte[])policyCache[SPPolicyCollection.PolicyCacheFieldsExtra + i * SPPolicyCollection.PolicyCacheFieldsPerPrincipal];
						if (!hashtable.Contains(HexStringConverter.FromByteArray(array)))
						{
							hashtable.Add(HexStringConverter.FromByteArray(array), "");
						}
					}
					foreach (SPPolicy sppolicy in this.m_Policies)
					{
						if (sppolicy.BinaryId != null && !hashtable.Contains(HexStringConverter.FromByteArray(sppolicy.BinaryId)))
						{
							ULS.SendTraceTag(4585305U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} is missing. User: {2} SID: {3}", new object[]
							{
								this.m_Parent.Id,
								this.m_ZoneId,
								sppolicy.UserName,
								HexStringConverter.FromByteArray(sppolicy.BinaryId)
							});
						}
					}
					using (IEnumerator enumerator2 = this.m_Parent.Policies.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj = enumerator2.Current;
							SPPolicy sppolicy2 = (SPPolicy)obj;
							if (sppolicy2.BinaryId != null && !hashtable.Contains(HexStringConverter.FromByteArray(sppolicy2.BinaryId)))
							{
								ULS.SendTraceTag(4585306U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} is missing. User: {1} SID: {2}", new object[]
								{
									this.m_Parent.Id,
									sppolicy2.UserName,
									HexStringConverter.FromByteArray(sppolicy2.BinaryId)
								});
							}
						}
						goto IL_021F;
					}
				}
				ULS.SendTraceTag(4585307U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} possibly corrupt. Length {2} does not contain an integer number of policies", new object[]
				{
					this.m_Parent.Id,
					this.m_ZoneId,
					policyCache.Length
				});
				IL_021F:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4585308U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600644F RID: 25679 RVA: 0x002F4A7C File Offset: 0x002F2C7C
		internal void LogPolicyObjectContents(object[] policyCache)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Policy settings for WebApplication: {0} Zone: {1}.", new object[]
				{
					this.m_Parent.Id,
					this.m_ZoneId
				});
				stringBuilder.AppendLine();
				if ((policyCache.Length - SPPolicyCollection.PolicyCacheFieldsExtra) % SPPolicyCollection.PolicyCacheFieldsPerPrincipal == 0)
				{
					int num = (policyCache.Length - SPPolicyCollection.PolicyCacheFieldsExtra) / SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Policy cache for WebApplication: {0} Zone: {1}.", new object[]
					{
						this.m_Parent.Id,
						this.m_ZoneId
					});
					stringBuilder.AppendLine();
					for (int i = 0; i < num; i++)
					{
						int num2 = SPPolicyCollection.PolicyCacheFieldsExtra + i * SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
						byte[] array = (byte[])policyCache[num2];
						SPBasePermissions spbasePermissions = (SPBasePermissions)policyCache[num2 + 2];
						SPBasePermissions spbasePermissions2 = (SPBasePermissions)policyCache[num2 + 3];
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Policy cache entry SID: {0} Grant: {1} Deny: {2}.", new object[]
						{
							HexStringConverter.FromByteArray(array),
							spbasePermissions.ToString(),
							spbasePermissions2.ToString()
						});
						stringBuilder.AppendLine();
					}
				}
				else
				{
					ULS.SendTraceTag(4585309U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} possibly corrupt. Length {2} does not contain an integer number of policies", new object[]
					{
						this.m_Parent.Id,
						this.m_ZoneId,
						policyCache.Length
					});
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Zone policies for WebApplication: {0} Zone: {1}.", new object[]
				{
					this.m_Parent.Id,
					this.m_ZoneId
				});
				stringBuilder.AppendLine();
				foreach (SPPolicy sppolicy in this.m_Policies)
				{
					if (sppolicy.BinaryId != null)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Zone policy User: {0} SID: {1} Grant: {2} Deny: {3}.", new object[]
						{
							HexStringConverter.FromByteArray(sppolicy.BinaryId),
							sppolicy.UserName,
							sppolicy.GrantRightsMask.ToString(),
							sppolicy.DenyRightsMask.ToString()
						});
						stringBuilder.AppendLine();
					}
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Web app policies for WebApplication: {0} Zone: {1}.", new object[]
				{
					this.m_Parent.Id,
					this.m_ZoneId
				});
				stringBuilder.AppendLine();
				foreach (object obj in this.m_Parent.Policies)
				{
					SPPolicy sppolicy2 = (SPPolicy)obj;
					if (sppolicy2.BinaryId != null)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Web app policy User: {0} SID: {1} Grant: {2} Deny: {3}.", new object[]
						{
							HexStringConverter.FromByteArray(sppolicy2.BinaryId),
							sppolicy2.UserName,
							sppolicy2.GrantRightsMask.ToString(),
							sppolicy2.DenyRightsMask.ToString()
						});
						stringBuilder.AppendLine();
					}
				}
				ULS.SendTraceTag(4585310U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Medium, "{0}", new object[] { stringBuilder.ToString() });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4585311U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "{0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06006450 RID: 25680 RVA: 0x002F4EA8 File Offset: 0x002F30A8
		internal void GetXmlAcrossZones(XmlTextWriter w)
		{
			Dictionary<string, SPPolicyCollection.PolicyEntry> dictionary = new Dictionary<string, SPPolicyCollection.PolicyEntry>();
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			SPBasePermissions spbasePermissions2 = SPBasePermissions.EmptyMask;
			foreach (SPPolicyCollection sppolicyCollection in this.m_Parent.m_SecurityPolicies.Values)
			{
				sppolicyCollection.CalculateAnonymousPermissions(ref spbasePermissions, ref spbasePermissions2);
				foreach (object obj in sppolicyCollection)
				{
					SPPolicy sppolicy = (SPPolicy)obj;
					SPBasePermissions spbasePermissions3 = sppolicy.GrantRightsMask;
					if (sppolicy.IsSiteAdmin || sppolicy.IsSystemUser)
					{
						spbasePermissions3 = SPBasePermissions.FullMask;
					}
					this.IncludePolicyInDictionary(dictionary, sppolicy.BinaryIdType, sppolicy.BinaryId, sppolicy.UserName, spbasePermissions3, sppolicy.DenyRightsMask);
				}
			}
			this.IncludePolicyInDictionary(dictionary, SPIdentifierType.SecurityIdentifier, this.m_Parent.ApplicationPool.RawSid, this.m_Parent.ApplicationPool.Username, SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
			if (this.m_Parent.UseClaimsAuthentication)
			{
				SPClaim spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(this.m_Parent.ApplicationPool.Username);
				string text = SPGlobal.ConvertSidToStringSid(this.m_Parent.ApplicationPool.RawSid);
				string text2 = SPActiveDirectoryClaimProvider.GetFullUserKeyFromUserSid(text);
				byte[] array = SPUtility.ByteArrayFromString(text2);
				this.IncludePolicyInDictionary(dictionary, SPIdentifierType.UserKey, array, spclaim.ToEncodedString(), SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
				spclaim = SPActiveDirectoryClaimProvider.CreateUserClaim(SPAdministrationWebApplication.Local.ApplicationPool.Username);
				text = SPGlobal.ConvertSidToStringSid(SPAdministrationWebApplication.Local.ApplicationPool.RawSid);
				text2 = SPActiveDirectoryClaimProvider.GetFullUserKeyFromUserSid(text);
				array = SPUtility.ByteArrayFromString(text2);
				this.IncludePolicyInDictionary(dictionary, SPIdentifierType.UserKey, array, spclaim.ToEncodedString(), SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
			}
			this.IncludePolicyInDictionary(dictionary, SPIdentifierType.SecurityIdentifier, SPAdministrationWebApplication.Local.ApplicationPool.RawSid, SPAdministrationWebApplication.Local.ApplicationPool.Username, SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
			w.WriteStartElement("Policies");
			w.WriteAttributeString("AnonymousGrantMask", spbasePermissions.ToString("d"));
			w.WriteAttributeString("AnonymousDenyMask", spbasePermissions2.ToString("d"));
			foreach (SPPolicyCollection.PolicyEntry policyEntry in dictionary.Values)
			{
				w.WriteStartElement("PolicyUser");
				w.WriteAttributeString("LoginName", policyEntry.loginName);
				w.WriteAttributeString("BinaryIdentifier", policyEntry.binaryId);
				switch (policyEntry.binaryIdentifierType)
				{
				case SPIdentifierType.SecurityIdentifier:
					w.WriteAttributeString("Sid", policyEntry.binaryId);
					w.WriteAttributeString("BinaryIdentifierType", "SecurityIdentifier");
					break;
				case SPIdentifierType.UserKey:
					w.WriteAttributeString("Sid", string.Empty);
					w.WriteAttributeString("BinaryIdentifierType", "UserKey");
					break;
				}
				w.WriteAttributeString("GrantMask", policyEntry.grantRightsMask.ToString("d"));
				w.WriteAttributeString("DenyMask", policyEntry.denyRightsMask.ToString("d"));
				w.WriteEndElement();
			}
			w.WriteEndElement();
		}

		// Token: 0x06006451 RID: 25681 RVA: 0x002F5234 File Offset: 0x002F3434
		private void IncludePolicyInDictionary(Dictionary<string, SPPolicyCollection.PolicyEntry> policyDict, SPIdentifierType binaryIdentifierType, byte[] binaryId, string loginName, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask)
		{
			string text;
			switch (binaryIdentifierType)
			{
			case SPIdentifierType.SecurityIdentifier:
				text = SPGlobal.ConvertSidToStringSid(binaryId);
				break;
			case SPIdentifierType.UserKey:
				text = SPUtility.StringFromByteArray(binaryId);
				break;
			default:
				throw new ArgumentException(null, "binaryIdentifierType");
			}
			SPPolicyCollection.PolicyEntry policyEntry;
			if (policyDict.TryGetValue(text, out policyEntry))
			{
				policyEntry.grantRightsMask |= grantRightsMask;
				policyEntry.denyRightsMask |= denyRightsMask;
			}
			else
			{
				policyEntry.grantRightsMask = grantRightsMask;
				policyEntry.denyRightsMask = denyRightsMask;
				policyEntry.loginName = loginName;
				policyEntry.binaryIdentifierType = binaryIdentifierType;
				policyEntry.binaryId = text;
			}
			policyDict[text] = policyEntry;
		}

		// Token: 0x04003BC8 RID: 15304
		internal static int PolicyCacheFieldsPerPrincipal = 4;

		// Token: 0x04003BC9 RID: 15305
		internal static int PolicyCacheFieldsExtra = 3;

		// Token: 0x04003BCA RID: 15306
		[Persisted]
		private SPAnonymousPolicy m_AnonymousPolicy;

		// Token: 0x04003BCB RID: 15307
		[Persisted]
		private List<SPPolicy> m_Policies;

		// Token: 0x04003BCC RID: 15308
		[Persisted]
		private Dictionary<string, int> m_PoliciesIds;

		// Token: 0x04003BCD RID: 15309
		[Persisted]
		private Dictionary<string, int> m_PoliciesUserNames;

		// Token: 0x04003BCE RID: 15310
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private object[] m_PolicyCache;

		// Token: 0x04003BCF RID: 15311
		[Persisted]
		internal int m_ZoneId;

		// Token: 0x04003BD0 RID: 15312
		internal SPWebApplication m_Parent;

		// Token: 0x04003BD1 RID: 15313
		internal List<object> m_EventCache;

		// Token: 0x04003BD2 RID: 15314
		private bool m_bIsPolicyCacheDirty;

		// Token: 0x02000978 RID: 2424
		private struct PolicyEntry
		{
			// Token: 0x04003BD3 RID: 15315
			public string loginName;

			// Token: 0x04003BD4 RID: 15316
			public SPIdentifierType binaryIdentifierType;

			// Token: 0x04003BD5 RID: 15317
			public string binaryId;

			// Token: 0x04003BD6 RID: 15318
			public SPBasePermissions grantRightsMask;

			// Token: 0x04003BD7 RID: 15319
			public SPBasePermissions denyRightsMask;
		}
	}
}
