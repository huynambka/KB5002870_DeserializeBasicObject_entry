using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000974 RID: 2420
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPolicy : SPAutoSerializingObject
	{
		// Token: 0x17001C4C RID: 7244
		// (get) Token: 0x06006407 RID: 25607 RVA: 0x002F2728 File Offset: 0x002F0928
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x17001C4D RID: 7245
		// (get) Token: 0x06006408 RID: 25608 RVA: 0x002F2735 File Offset: 0x002F0935
		internal SPPolicyCollection Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x17001C4E RID: 7246
		// (get) Token: 0x06006409 RID: 25609 RVA: 0x002F273D File Offset: 0x002F093D
		internal bool IsWindowsAuthenticationMode
		{
			get
			{
				return SPIdentifierType.SecurityIdentifier == this.m_BinaryIdType;
			}
		}

		// Token: 0x17001C4F RID: 7247
		// (get) Token: 0x0600640A RID: 25610 RVA: 0x002F2748 File Offset: 0x002F0948
		// (set) Token: 0x0600640B RID: 25611 RVA: 0x002F2750 File Offset: 0x002F0950
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			set
			{
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new SPException(SPResource.GetString("PolicyDisplayNameEmpty", new object[0]));
				}
				if (value.Length > 512)
				{
					throw new SPException(SPResource.GetString("PropertyLengthExceeded", new object[] { "DisplayName", 512 }));
				}
				if (this.m_DisplayName != value)
				{
					this.m_DisplayName = value;
					this.Details["DisplayName"] = value;
					if (this.m_IsUpdate)
					{
						SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Update", this.UserName, this.Details);
					}
				}
			}
		}

		// Token: 0x17001C50 RID: 7248
		// (get) Token: 0x0600640C RID: 25612 RVA: 0x002F2826 File Offset: 0x002F0A26
		internal SPBasePermissions DenyRightsMask
		{
			get
			{
				return this.m_DenyRightsMask;
			}
		}

		// Token: 0x17001C51 RID: 7249
		// (get) Token: 0x0600640D RID: 25613 RVA: 0x002F2830 File Offset: 0x002F0A30
		internal PolicyCacheFlags Flags
		{
			get
			{
				PolicyCacheFlags policyCacheFlags = PolicyCacheFlags.None;
				if (this.IsSiteAdmin)
				{
					policyCacheFlags |= PolicyCacheFlags.SiteAdmin;
				}
				if (this.IsSiteAuditor)
				{
					policyCacheFlags |= PolicyCacheFlags.SiteAuditor;
				}
				if (this.IsSystemUser)
				{
					policyCacheFlags |= PolicyCacheFlags.Hidden;
				}
				return policyCacheFlags;
			}
		}

		// Token: 0x17001C52 RID: 7250
		// (get) Token: 0x0600640E RID: 25614 RVA: 0x002F2867 File Offset: 0x002F0A67
		internal SPBasePermissions GrantRightsMask
		{
			get
			{
				return this.m_GrantRightsMask;
			}
		}

		// Token: 0x17001C53 RID: 7251
		// (get) Token: 0x0600640F RID: 25615 RVA: 0x002F286F File Offset: 0x002F0A6F
		internal string Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17001C54 RID: 7252
		// (get) Token: 0x06006410 RID: 25616 RVA: 0x002F2877 File Offset: 0x002F0A77
		internal bool IsSiteAdmin
		{
			get
			{
				return this.m_IsSiteAdmin;
			}
		}

		// Token: 0x17001C55 RID: 7253
		// (get) Token: 0x06006411 RID: 25617 RVA: 0x002F287F File Offset: 0x002F0A7F
		internal bool IsSiteAuditor
		{
			get
			{
				return this.m_IsSiteAuditor;
			}
		}

		// Token: 0x17001C56 RID: 7254
		// (get) Token: 0x06006412 RID: 25618 RVA: 0x002F2887 File Offset: 0x002F0A87
		// (set) Token: 0x06006413 RID: 25619 RVA: 0x002F2890 File Offset: 0x002F0A90
		public bool IsSystemUser
		{
			get
			{
				return this.m_IsSystemUser;
			}
			set
			{
				if (value == this.m_IsSystemUser)
				{
					return;
				}
				if (!this.m_Parent.Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				bool flag = false;
				if (this.m_Parent.m_ZoneId == -1)
				{
					string text = this.UserName;
					if (SPClaimEncodingManager.IsEncodedClaim(text))
					{
						SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(text);
						if (SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer) == SPOriginalIssuerType.Windows)
						{
							text = spclaim.Value;
						}
					}
					string text2;
					SPAdvApi32.SID_NAME_USE sid_NAME_USE;
					SPAdvApi32.LookupAccountName(text, out text2, out sid_NAME_USE);
					if (SPAdvApi32.SID_NAME_USE.SidTypeUser == sid_NAME_USE)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new SPException(SPResource.GetString("PolicyUserCannotSetAsSystem", new object[0]));
				}
				foreach (SPPolicyCollection sppolicyCollection in this.m_Parent.Parent.m_SecurityPolicies.Values)
				{
					SPPolicy sppolicy = sppolicyCollection[this.UserName];
					if (sppolicy != null && sppolicy.PolicyRoleBindings.Count != 0 && (sppolicy.PolicyRoleBindings.Count > 1 || sppolicy.PolicyRoleBindings[0].Type != SPPolicyRoleType.FullControl))
					{
						this.m_Parent.Parent.Uncache();
						throw new SPException(SPResource.GetString("PolicySystemMustBeFullControl", new object[0]));
					}
				}
				if (this.m_IsSystemUser != value)
				{
					this.m_IsSystemUser = value;
					this.Details["IsSystemUser"] = Convert.ToString(value);
					if (this.m_IsUpdate)
					{
						SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Update", this.UserName, this.Details);
					}
				}
				this.m_Parent.DirtyPolicyCache();
			}
		}

		// Token: 0x17001C57 RID: 7255
		// (get) Token: 0x06006414 RID: 25620 RVA: 0x002F2A48 File Offset: 0x002F0C48
		internal SPPolicyRoleCollection PolicyRoles
		{
			get
			{
				if (this.m_Parent != null)
				{
					return this.m_Parent.Parent.PolicyRoles;
				}
				return null;
			}
		}

		// Token: 0x17001C58 RID: 7256
		// (get) Token: 0x06006415 RID: 25621 RVA: 0x002F2A64 File Offset: 0x002F0C64
		public SPPolicy.SPPolicyRoleBindingCollection PolicyRoleBindings
		{
			get
			{
				if (this.m_PolicyRoleBindings == null && this.m_Parent != null)
				{
					this.m_PolicyRoleBindings = new SPPolicy.SPPolicyRoleBindingCollection(this);
				}
				return this.m_PolicyRoleBindings;
			}
		}

		// Token: 0x17001C59 RID: 7257
		// (get) Token: 0x06006416 RID: 25622 RVA: 0x002F2A88 File Offset: 0x002F0C88
		internal byte[] BinaryId
		{
			get
			{
				return this.m_BinaryId;
			}
		}

		// Token: 0x17001C5A RID: 7258
		// (get) Token: 0x06006417 RID: 25623 RVA: 0x002F2A90 File Offset: 0x002F0C90
		internal string BinaryIdString
		{
			get
			{
				string text = null;
				if (this.m_BinaryId != null)
				{
					if (this.m_BinaryIdType == SPIdentifierType.SecurityIdentifier)
					{
						text = SPGlobal.ConvertSidToStringSid(this.m_BinaryId);
					}
					else if (SPIdentifierType.UserKey == this.m_BinaryIdType)
					{
						text = SPUtility.StringFromByteArray(this.m_BinaryId);
					}
				}
				return text;
			}
		}

		// Token: 0x17001C5B RID: 7259
		// (get) Token: 0x06006418 RID: 25624 RVA: 0x002F2AD3 File Offset: 0x002F0CD3
		internal SPIdentifierType BinaryIdType
		{
			get
			{
				return this.m_BinaryIdType;
			}
		}

		// Token: 0x17001C5C RID: 7260
		// (get) Token: 0x06006419 RID: 25625 RVA: 0x002F2ADB File Offset: 0x002F0CDB
		public string UserName
		{
			get
			{
				return this.m_UserName;
			}
		}

		// Token: 0x0600641A RID: 25626 RVA: 0x002F2AEA File Offset: 0x002F0CEA
		public SPPolicy()
		{
		}

		// Token: 0x0600641B RID: 25627 RVA: 0x002F2B28 File Offset: 0x002F0D28
		internal SPPolicy(string userName, string displayName, SPPolicyCollection parent)
		{
			this.m_IsUpdate = false;
			this.m_Parent = parent;
			this.m_PolicyRoleIds = new List<Guid>();
			this.m_UserName = SPSecurity.ResolveUser(userName, ref displayName, ref this.m_SidBytes);
			this.DisplayName = displayName;
			if (this.m_SidBytes != null)
			{
				this.m_BinaryId = this.m_SidBytes;
				this.m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
			}
			else
			{
				this.m_BinaryId = SPUtility.GetBinaryUserId(this.m_UserName);
				this.m_BinaryIdType = SPIdentifierType.UserKey;
				if (this.m_BinaryId == null)
				{
					throw new SPException(SPResource.GetString("PolicyUserNotFound", new object[0]));
				}
			}
			this.RefreshId();
			SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.New", this.UserName, this.Details);
			this.m_IsUpdate = true;
		}

		// Token: 0x0600641C RID: 25628 RVA: 0x002F2C14 File Offset: 0x002F0E14
		internal void Initialize(SPPolicyCollection parent)
		{
			this.m_Parent = parent;
		}

		// Token: 0x0600641D RID: 25629 RVA: 0x002F2C20 File Offset: 0x002F0E20
		internal bool MigrateUser(string newLogin, byte[] binaryIdentifier)
		{
			bool flag = false;
			string userName = this.m_UserName;
			if (binaryIdentifier == null)
			{
				try
				{
					byte[] binaryUserId = SPUtility.GetBinaryUserId(newLogin);
					this.m_BinaryId = binaryUserId;
					this.m_BinaryIdType = SPIdentifierType.UserKey;
					this.m_UserName = newLogin;
					this.m_SidBytes = null;
					flag = true;
					goto IL_0108;
				}
				catch
				{
					ULS.SendTraceTag(898116U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "New user login {0} could not be properly resolved. Policy {1} was not migrated.", new object[] { newLogin, userName });
					flag = false;
					goto IL_0108;
				}
			}
			if (binaryIdentifier != null && !SPUser.IsWindowsAccount(newLogin))
			{
				this.m_BinaryId = binaryIdentifier;
				this.m_BinaryIdType = SPIdentifierType.UserKey;
				this.m_UserName = newLogin;
				this.m_SidBytes = null;
				flag = true;
			}
			else if (this.m_SidBytes != null || (SPUser.IsWindowsAccount(newLogin) && !SPUser.IsWindowsAccount(userName)))
			{
				byte[] array = new byte[binaryIdentifier.Length];
				binaryIdentifier.CopyTo(array, 0);
				this.m_UserName = newLogin;
				this.m_SidBytes = binaryIdentifier;
				this.m_BinaryId = binaryIdentifier;
				this.m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(1431235U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Could not determine type of new user login {0}. Policy {1} was not migrated.", new object[] { newLogin, userName });
				flag = false;
			}
			IL_0108:
			this.RefreshId();
			return flag;
		}

		// Token: 0x0600641E RID: 25630 RVA: 0x002F2D4C File Offset: 0x002F0F4C
		internal void RefreshId()
		{
			byte[] array;
			if (this.m_BinaryId != null)
			{
				array = this.m_BinaryId;
			}
			else
			{
				ULS.SendTraceTag(898117U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", new object[] { this.UserName });
				array = SPUtility.ByteArrayFromString(this.UserName.ToLowerInvariant());
			}
			StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.AppendFormat("{0:X2}", array[i]);
			}
			this.m_Id = stringBuilder.ToString();
		}

		// Token: 0x0600641F RID: 25631 RVA: 0x002F2DE0 File Offset: 0x002F0FE0
		protected override void OnDeserialization()
		{
			if (this.m_SidBytes != null && this.m_BinaryId == null)
			{
				this.m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
				this.m_BinaryId = this.m_SidBytes;
				return;
			}
			if (this.m_SidBytes == null && this.m_BinaryId == null)
			{
				if (this.m_Id != null && this.m_Id.Length % 2 == 0)
				{
					byte[] array = new byte[this.m_Id.Length / 2];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = byte.Parse(this.m_Id.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					}
					this.m_BinaryIdType = SPIdentifierType.UserKey;
					this.m_BinaryId = array;
					return;
				}
				ULS.SendTraceTag(898118U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", new object[] { this.UserName });
			}
		}

		// Token: 0x06006420 RID: 25632 RVA: 0x002F2EB8 File Offset: 0x002F10B8
		internal void RefreshUserName()
		{
			if (this.m_SidBytes != null)
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(this.m_SidBytes, 0);
				try
				{
					this.m_UserName = ((NTAccount)securityIdentifier.Translate(typeof(NTAccount))).ToString();
				}
				catch (IdentityNotMappedException)
				{
				}
			}
		}

		// Token: 0x06006421 RID: 25633 RVA: 0x002F2F10 File Offset: 0x002F1110
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.Id))
			{
				text = this.Id;
			}
			return text.GetHashCode();
		}

		// Token: 0x06006422 RID: 25634 RVA: 0x002F2F40 File Offset: 0x002F1140
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			SPPolicy sppolicy = o as SPPolicy;
			if (sppolicy == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(this.Id))
			{
				this.RefreshId();
			}
			if (string.IsNullOrEmpty(sppolicy.Id))
			{
				sppolicy.RefreshId();
			}
			return string.Equals(this.Id, sppolicy.Id, StringComparison.Ordinal) && string.Equals(this.UserName, sppolicy.UserName, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04003BAF RID: 15279
		private const int MaxLengthDisplayName = 512;

		// Token: 0x04003BB0 RID: 15280
		[Persisted]
		private string m_DisplayName;

		// Token: 0x04003BB1 RID: 15281
		[Persisted]
		private string m_UserName;

		// Token: 0x04003BB2 RID: 15282
		[Persisted]
		private byte[] m_SidBytes;

		// Token: 0x04003BB3 RID: 15283
		[Persisted]
		private byte[] m_BinaryId;

		// Token: 0x04003BB4 RID: 15284
		[Persisted]
		private SPIdentifierType m_BinaryIdType;

		// Token: 0x04003BB5 RID: 15285
		[Persisted]
		private SPBasePermissions m_DenyRightsMask;

		// Token: 0x04003BB6 RID: 15286
		[Persisted]
		private SPBasePermissions m_GrantRightsMask;

		// Token: 0x04003BB7 RID: 15287
		[Persisted]
		private bool m_IsSiteAdmin;

		// Token: 0x04003BB8 RID: 15288
		[Persisted]
		private bool m_IsSiteAuditor;

		// Token: 0x04003BB9 RID: 15289
		[Persisted]
		private string m_Id;

		// Token: 0x04003BBA RID: 15290
		[Persisted]
		private bool m_IsSystemUser;

		// Token: 0x04003BBB RID: 15291
		[Persisted]
		private List<Guid> m_PolicyRoleIds;

		// Token: 0x04003BBC RID: 15292
		private SPPolicyCollection m_Parent;

		// Token: 0x04003BBD RID: 15293
		private SPPolicy.SPPolicyRoleBindingCollection m_PolicyRoleBindings;

		// Token: 0x04003BBE RID: 15294
		private bool m_IsUpdate = true;

		// Token: 0x04003BBF RID: 15295
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x02000975 RID: 2421
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public class SPPolicyRoleBindingCollection : SPBaseCollection
		{
			// Token: 0x17001C5D RID: 7261
			// (get) Token: 0x06006425 RID: 25637 RVA: 0x002F2FAC File Offset: 0x002F11AC
			public override int Count
			{
				[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
				get
				{
					return this.m_Policy.m_PolicyRoleIds.Count;
				}
			}

			// Token: 0x17001C5E RID: 7262
			// (get) Token: 0x06006426 RID: 25638 RVA: 0x002F2FBE File Offset: 0x002F11BE
			internal override bool IsDirty
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001C5F RID: 7263
			public SPPolicyRole this[int index]
			{
				get
				{
					return this.m_Policy.PolicyRoles.GetById(this.m_Policy.m_PolicyRoleIds[index]);
				}
			}

			// Token: 0x17001C60 RID: 7264
			public SPPolicyRole this[SPPolicyRole policyRole]
			{
				get
				{
					if (policyRole == null)
					{
						throw new ArgumentNullException("policyRole");
					}
					SPPolicyRole sppolicyRole = null;
					foreach (Guid guid in this.m_Policy.m_PolicyRoleIds)
					{
						if (guid == policyRole.Id)
						{
							sppolicyRole = this.m_Policy.PolicyRoles.GetById(policyRole.Id);
							break;
						}
					}
					return sppolicyRole;
				}
			}

			// Token: 0x06006429 RID: 25641 RVA: 0x002F3070 File Offset: 0x002F1270
			internal SPPolicyRoleBindingCollection(SPPolicy policy)
			{
				this.m_Policy = policy;
			}

			// Token: 0x0600642A RID: 25642 RVA: 0x002F3080 File Offset: 0x002F1280
			internal bool ContainsById(Guid id)
			{
				bool flag = false;
				if (this.m_Policy.m_PolicyRoleIds.Contains(id))
				{
					flag = true;
				}
				return flag;
			}

			// Token: 0x0600642B RID: 25643 RVA: 0x002F30A5 File Offset: 0x002F12A5
			public void Add(SPPolicyRole policyRole)
			{
				if (policyRole == null)
				{
					throw new ArgumentNullException("policyRole");
				}
				this.AddById(policyRole.Id);
			}

			// Token: 0x0600642C RID: 25644 RVA: 0x002F30C4 File Offset: 0x002F12C4
			public void AddById(Guid id)
			{
				if (!this.m_Policy.m_Parent.m_Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				SPPolicyRole byId = this.m_Policy.PolicyRoles.GetById(id);
				if (id == Guid.Empty || byId == null)
				{
					throw new SPException(SPResource.GetString("PolicyRoleNotFound", new object[0]));
				}
				foreach (SPPolicyCollection sppolicyCollection in this.m_Policy.m_Parent.Parent.m_SecurityPolicies.Values)
				{
					SPPolicy sppolicy = sppolicyCollection[this.m_Policy.UserName];
					if (sppolicy != null && sppolicy.IsSystemUser && byId.Type != SPPolicyRoleType.FullControl)
					{
						this.m_Policy.m_Parent.Parent.Uncache();
						throw new SPException(SPResource.GetString("PolicySystemMustBeFullControl", new object[0]));
					}
				}
				if (!this.m_Policy.m_PolicyRoleIds.Contains(id))
				{
					this.m_Policy.m_PolicyRoleIds.Add(id);
					this.m_Policy.m_Parent.EventLogAdd(this.m_Policy, this.m_Policy.PolicyRoles.GetById(id), PolicyChangeType.Add);
					this.RecalculatePolicyRights();
				}
			}

			// Token: 0x0600642D RID: 25645 RVA: 0x002F3234 File Offset: 0x002F1434
			public void Remove(int index)
			{
				this.RemoveById(this.m_Policy.m_PolicyRoleIds[index]);
			}

			// Token: 0x0600642E RID: 25646 RVA: 0x002F3250 File Offset: 0x002F1450
			public void RemoveById(Guid id)
			{
				if (!this.m_Policy.m_Parent.m_Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_Policy.m_PolicyRoleIds.Remove(id);
				SPPolicyRole byId = this.m_Policy.PolicyRoles.GetById(id);
				this.m_Policy.m_Parent.EventLogAdd(this.m_Policy, byId, PolicyChangeType.Delete);
				this.RecalculatePolicyRights();
			}

			// Token: 0x0600642F RID: 25647 RVA: 0x002F32D4 File Offset: 0x002F14D4
			public void RemoveAll()
			{
				if (!this.m_Policy.m_Parent.m_Parent.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				foreach (Guid guid in this.m_Policy.m_PolicyRoleIds)
				{
					SPPolicyRole byId = this.m_Policy.PolicyRoles.GetById(guid);
					this.m_Policy.m_Parent.EventLogAdd(this.m_Policy, byId, PolicyChangeType.Delete);
				}
				this.m_Policy.m_PolicyRoleIds.Clear();
				this.RecalculatePolicyRights();
			}

			// Token: 0x06006430 RID: 25648 RVA: 0x002F3398 File Offset: 0x002F1598
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.m_Policy.m_PolicyRoleIds.Count; i++)
				{
					stringBuilder.Append(this.m_Policy.PolicyRoles.GetById(this.m_Policy.m_PolicyRoleIds[i]).Name);
					if (i != this.m_Policy.m_PolicyRoleIds.Count - 1)
					{
						stringBuilder.Append(", ");
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06006431 RID: 25649 RVA: 0x002F341A File Offset: 0x002F161A
			internal override object ItemAtIndex(int index)
			{
				return this[index];
			}

			// Token: 0x06006432 RID: 25650 RVA: 0x002F3424 File Offset: 0x002F1624
			internal void RecalculatePolicyRights()
			{
				SPBasePermissions grantRightsMask = this.m_Policy.GrantRightsMask;
				SPBasePermissions denyRightsMask = this.m_Policy.DenyRightsMask;
				bool isSiteAdmin = this.m_Policy.IsSiteAdmin;
				bool isSiteAuditor = this.m_Policy.IsSiteAuditor;
				this.m_Policy.m_DenyRightsMask = SPBasePermissions.EmptyMask;
				this.m_Policy.m_GrantRightsMask = SPBasePermissions.EmptyMask;
				this.m_Policy.m_IsSiteAdmin = false;
				this.m_Policy.m_IsSiteAuditor = false;
				foreach (Guid guid in this.m_Policy.m_PolicyRoleIds)
				{
					SPPolicyRole byId = this.m_Policy.PolicyRoles.GetById(guid);
					this.m_Policy.m_DenyRightsMask |= byId.DenyRightsMask;
					this.m_Policy.m_GrantRightsMask |= byId.GrantRightsMask;
					this.m_Policy.m_IsSiteAdmin |= byId.IsSiteAdmin;
					this.m_Policy.m_IsSiteAuditor |= byId.IsSiteAuditor;
				}
				this.m_Policy.RefreshUserName();
				if (this.m_Policy.m_DenyRightsMask != denyRightsMask || this.m_Policy.m_GrantRightsMask != grantRightsMask || this.m_Policy.m_IsSiteAdmin != isSiteAdmin || this.m_Policy.m_IsSiteAuditor != isSiteAuditor)
				{
					this.m_Policy.m_Parent.DirtyPolicyCache();
				}
			}

			// Token: 0x06006433 RID: 25651 RVA: 0x002F35AC File Offset: 0x002F17AC
			internal override void Undirty()
			{
			}

			// Token: 0x04003BC2 RID: 15298
			private SPPolicy m_Policy;
		}
	}
}
