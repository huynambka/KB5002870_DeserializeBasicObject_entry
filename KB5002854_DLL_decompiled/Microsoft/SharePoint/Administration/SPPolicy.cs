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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPolicy : SPAutoSerializingObject
{
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPPolicyRoleBindingCollection : SPBaseCollection
	{
		private SPPolicy m_Policy;

		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return m_Policy.m_PolicyRoleIds.Count;
			}
		}

		internal override bool IsDirty => false;

		public SPPolicyRole this[int index] => m_Policy.PolicyRoles.GetById(m_Policy.m_PolicyRoleIds[index]);

		public SPPolicyRole this[SPPolicyRole policyRole]
		{
			get
			{
				if (policyRole == null)
				{
					throw new ArgumentNullException("policyRole");
				}
				SPPolicyRole result = null;
				foreach (Guid policyRoleId in m_Policy.m_PolicyRoleIds)
				{
					if (policyRoleId == policyRole.Id)
					{
						result = m_Policy.PolicyRoles.GetById(policyRole.Id);
						break;
					}
				}
				return result;
			}
		}

		internal SPPolicyRoleBindingCollection(SPPolicy policy)
		{
			m_Policy = policy;
		}

		internal bool ContainsById(Guid id)
		{
			bool result = false;
			if (m_Policy.m_PolicyRoleIds.Contains(id))
			{
				result = true;
			}
			return result;
		}

		public void Add(SPPolicyRole policyRole)
		{
			if (policyRole == null)
			{
				throw new ArgumentNullException("policyRole");
			}
			AddById(policyRole.Id);
		}

		public void AddById(Guid id)
		{
			if (!m_Policy.m_Parent.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			SPPolicyRole byId = m_Policy.PolicyRoles.GetById(id);
			if (id == Guid.Empty || byId == null)
			{
				throw new SPException(SPResource.GetString("PolicyRoleNotFound"));
			}
			foreach (SPPolicyCollection value in m_Policy.m_Parent.Parent.m_SecurityPolicies.Values)
			{
				SPPolicy sPPolicy = value[m_Policy.UserName];
				if (sPPolicy != null && sPPolicy.IsSystemUser && byId.Type != SPPolicyRoleType.FullControl)
				{
					m_Policy.m_Parent.Parent.Uncache();
					throw new SPException(SPResource.GetString("PolicySystemMustBeFullControl"));
				}
			}
			if (!m_Policy.m_PolicyRoleIds.Contains(id))
			{
				m_Policy.m_PolicyRoleIds.Add(id);
				m_Policy.m_Parent.EventLogAdd(m_Policy, m_Policy.PolicyRoles.GetById(id), PolicyChangeType.Add);
				RecalculatePolicyRights();
			}
		}

		public void Remove(int index)
		{
			RemoveById(m_Policy.m_PolicyRoleIds[index]);
		}

		public void RemoveById(Guid id)
		{
			if (!m_Policy.m_Parent.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_Policy.m_PolicyRoleIds.Remove(id);
			SPPolicyRole byId = m_Policy.PolicyRoles.GetById(id);
			m_Policy.m_Parent.EventLogAdd(m_Policy, byId, PolicyChangeType.Delete);
			RecalculatePolicyRights();
		}

		public void RemoveAll()
		{
			if (!m_Policy.m_Parent.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			foreach (Guid policyRoleId in m_Policy.m_PolicyRoleIds)
			{
				SPPolicyRole byId = m_Policy.PolicyRoles.GetById(policyRoleId);
				m_Policy.m_Parent.EventLogAdd(m_Policy, byId, PolicyChangeType.Delete);
			}
			m_Policy.m_PolicyRoleIds.Clear();
			RecalculatePolicyRights();
		}

		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < m_Policy.m_PolicyRoleIds.Count; i++)
			{
				stringBuilder.Append(m_Policy.PolicyRoles.GetById(m_Policy.m_PolicyRoleIds[i]).Name);
				if (i != m_Policy.m_PolicyRoleIds.Count - 1)
				{
					stringBuilder.Append(", ");
				}
			}
			return stringBuilder.ToString();
		}

		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		internal void RecalculatePolicyRights()
		{
			SPBasePermissions grantRightsMask = m_Policy.GrantRightsMask;
			SPBasePermissions denyRightsMask = m_Policy.DenyRightsMask;
			bool isSiteAdmin = m_Policy.IsSiteAdmin;
			bool isSiteAuditor = m_Policy.IsSiteAuditor;
			m_Policy.m_DenyRightsMask = SPBasePermissions.EmptyMask;
			m_Policy.m_GrantRightsMask = SPBasePermissions.EmptyMask;
			m_Policy.m_IsSiteAdmin = false;
			m_Policy.m_IsSiteAuditor = false;
			foreach (Guid policyRoleId in m_Policy.m_PolicyRoleIds)
			{
				SPPolicyRole byId = m_Policy.PolicyRoles.GetById(policyRoleId);
				m_Policy.m_DenyRightsMask |= byId.DenyRightsMask;
				m_Policy.m_GrantRightsMask |= byId.GrantRightsMask;
				m_Policy.m_IsSiteAdmin |= byId.IsSiteAdmin;
				m_Policy.m_IsSiteAuditor |= byId.IsSiteAuditor;
			}
			m_Policy.RefreshUserName();
			if (m_Policy.m_DenyRightsMask != denyRightsMask || m_Policy.m_GrantRightsMask != grantRightsMask || m_Policy.m_IsSiteAdmin != isSiteAdmin || m_Policy.m_IsSiteAuditor != isSiteAuditor)
			{
				m_Policy.m_Parent.DirtyPolicyCache();
			}
		}

		internal override void Undirty()
		{
		}
	}

	private const int MaxLengthDisplayName = 512;

	[Persisted]
	private string m_DisplayName;

	[Persisted]
	private string m_UserName;

	[Persisted]
	private byte[] m_SidBytes;

	[Persisted]
	private byte[] m_BinaryId;

	[Persisted]
	private SPIdentifierType m_BinaryIdType;

	[Persisted]
	private SPBasePermissions m_DenyRightsMask;

	[Persisted]
	private SPBasePermissions m_GrantRightsMask;

	[Persisted]
	private bool m_IsSiteAdmin;

	[Persisted]
	private bool m_IsSiteAuditor;

	[Persisted]
	private string m_Id;

	[Persisted]
	private bool m_IsSystemUser;

	[Persisted]
	private List<Guid> m_PolicyRoleIds;

	private SPPolicyCollection m_Parent;

	private SPPolicyRoleBindingCollection m_PolicyRoleBindings;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	private Dictionary<string, string> Details => m_Details.Value;

	internal SPPolicyCollection Parent => m_Parent;

	internal bool IsWindowsAuthenticationMode => SPIdentifierType.SecurityIdentifier == m_BinaryIdType;

	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		set
		{
			if (!m_Parent.Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new SPException(SPResource.GetString("PolicyDisplayNameEmpty"));
			}
			if (value.Length > 512)
			{
				throw new SPException(SPResource.GetString("PropertyLengthExceeded", "DisplayName", 512));
			}
			if (m_DisplayName != value)
			{
				m_DisplayName = value;
				Details["DisplayName"] = value;
				if (m_IsUpdate)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Update", UserName, Details);
				}
			}
		}
	}

	internal SPBasePermissions DenyRightsMask => m_DenyRightsMask;

	internal PolicyCacheFlags Flags
	{
		get
		{
			PolicyCacheFlags policyCacheFlags = PolicyCacheFlags.None;
			if (IsSiteAdmin)
			{
				policyCacheFlags |= PolicyCacheFlags.SiteAdmin;
			}
			if (IsSiteAuditor)
			{
				policyCacheFlags |= PolicyCacheFlags.SiteAuditor;
			}
			if (IsSystemUser)
			{
				policyCacheFlags |= PolicyCacheFlags.Hidden;
			}
			return policyCacheFlags;
		}
	}

	internal SPBasePermissions GrantRightsMask => m_GrantRightsMask;

	internal string Id => m_Id;

	internal bool IsSiteAdmin => m_IsSiteAdmin;

	internal bool IsSiteAuditor => m_IsSiteAuditor;

	public bool IsSystemUser
	{
		get
		{
			return m_IsSystemUser;
		}
		set
		{
			if (value == m_IsSystemUser)
			{
				return;
			}
			if (!m_Parent.Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			bool flag = false;
			if (m_Parent.m_ZoneId == -1)
			{
				string text = UserName;
				if (SPClaimEncodingManager.IsEncodedClaim(text))
				{
					SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(text);
					if (SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer) == SPOriginalIssuerType.Windows)
					{
						text = sPClaim.Value;
					}
				}
				SPAdvApi32.LookupAccountName(text, out var _, out var sidUse);
				if (SPAdvApi32.SID_NAME_USE.SidTypeUser == sidUse)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new SPException(SPResource.GetString("PolicyUserCannotSetAsSystem"));
			}
			foreach (SPPolicyCollection value2 in m_Parent.Parent.m_SecurityPolicies.Values)
			{
				SPPolicy sPPolicy = value2[UserName];
				if (sPPolicy != null && sPPolicy.PolicyRoleBindings.Count != 0 && (sPPolicy.PolicyRoleBindings.Count > 1 || sPPolicy.PolicyRoleBindings[0].Type != SPPolicyRoleType.FullControl))
				{
					m_Parent.Parent.Uncache();
					throw new SPException(SPResource.GetString("PolicySystemMustBeFullControl"));
				}
			}
			if (m_IsSystemUser != value)
			{
				m_IsSystemUser = value;
				Details["IsSystemUser"] = Convert.ToString(value);
				if (m_IsUpdate)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Update", UserName, Details);
				}
			}
			m_Parent.DirtyPolicyCache();
		}
	}

	internal SPPolicyRoleCollection PolicyRoles
	{
		get
		{
			if (m_Parent != null)
			{
				return m_Parent.Parent.PolicyRoles;
			}
			return null;
		}
	}

	public SPPolicyRoleBindingCollection PolicyRoleBindings
	{
		get
		{
			if (m_PolicyRoleBindings == null && m_Parent != null)
			{
				m_PolicyRoleBindings = new SPPolicyRoleBindingCollection(this);
			}
			return m_PolicyRoleBindings;
		}
	}

	internal byte[] BinaryId => m_BinaryId;

	internal string BinaryIdString
	{
		get
		{
			string result = null;
			if (m_BinaryId != null)
			{
				if (m_BinaryIdType == SPIdentifierType.SecurityIdentifier)
				{
					result = SPGlobal.ConvertSidToStringSid(m_BinaryId);
				}
				else if (SPIdentifierType.UserKey == m_BinaryIdType)
				{
					result = SPUtility.StringFromByteArray(m_BinaryId);
				}
			}
			return result;
		}
	}

	internal SPIdentifierType BinaryIdType => m_BinaryIdType;

	public string UserName => m_UserName;

	public SPPolicy()
	{
	}

	internal SPPolicy(string userName, string displayName, SPPolicyCollection parent)
	{
		m_IsUpdate = false;
		m_Parent = parent;
		m_PolicyRoleIds = new List<Guid>();
		m_UserName = SPSecurity.ResolveUser(userName, ref displayName, ref m_SidBytes);
		DisplayName = displayName;
		if (m_SidBytes != null)
		{
			m_BinaryId = m_SidBytes;
			m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
		}
		else
		{
			m_BinaryId = SPUtility.GetBinaryUserId(m_UserName);
			m_BinaryIdType = SPIdentifierType.UserKey;
			if (m_BinaryId == null)
			{
				throw new SPException(SPResource.GetString("PolicyUserNotFound"));
			}
		}
		RefreshId();
		SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.New", UserName, Details);
		m_IsUpdate = true;
	}

	internal void Initialize(SPPolicyCollection parent)
	{
		m_Parent = parent;
	}

	internal bool MigrateUser(string newLogin, byte[] binaryIdentifier)
	{
		bool flag = false;
		string userName = m_UserName;
		if (binaryIdentifier == null)
		{
			try
			{
				byte[] binaryUserId = SPUtility.GetBinaryUserId(newLogin);
				m_BinaryId = binaryUserId;
				m_BinaryIdType = SPIdentifierType.UserKey;
				m_UserName = newLogin;
				m_SidBytes = null;
				flag = true;
			}
			catch
			{
				ULS.SendTraceTag(898116u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "New user login {0} could not be properly resolved. Policy {1} was not migrated.", newLogin, userName);
				flag = false;
			}
		}
		else if (binaryIdentifier != null && !SPUser.IsWindowsAccount(newLogin))
		{
			m_BinaryId = binaryIdentifier;
			m_BinaryIdType = SPIdentifierType.UserKey;
			m_UserName = newLogin;
			m_SidBytes = null;
			flag = true;
		}
		else if (m_SidBytes != null || (SPUser.IsWindowsAccount(newLogin) && !SPUser.IsWindowsAccount(userName)))
		{
			byte[] array = new byte[binaryIdentifier.Length];
			binaryIdentifier.CopyTo(array, 0);
			m_UserName = newLogin;
			m_SidBytes = binaryIdentifier;
			m_BinaryId = binaryIdentifier;
			m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(1431235u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "Could not determine type of new user login {0}. Policy {1} was not migrated.", newLogin, userName);
			flag = false;
		}
		RefreshId();
		return flag;
	}

	internal void RefreshId()
	{
		byte[] array = null;
		if (m_BinaryId != null)
		{
			array = m_BinaryId;
		}
		else
		{
			ULS.SendTraceTag(898117u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", UserName);
			array = SPUtility.ByteArrayFromString(UserName.ToLowerInvariant());
		}
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.AppendFormat("{0:X2}", array[i]);
		}
		m_Id = stringBuilder.ToString();
	}

	protected override void OnDeserialization()
	{
		if (m_SidBytes != null && m_BinaryId == null)
		{
			m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
			m_BinaryId = m_SidBytes;
		}
		else
		{
			if (m_SidBytes != null || m_BinaryId != null)
			{
				return;
			}
			if (m_Id != null && m_Id.Length % 2 == 0)
			{
				byte[] array = new byte[m_Id.Length / 2];
				int num = 0;
				for (num = 0; num < array.Length; num++)
				{
					array[num] = byte.Parse(m_Id.Substring(num * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
				}
				m_BinaryIdType = SPIdentifierType.UserKey;
				m_BinaryId = array;
			}
			else
			{
				ULS.SendTraceTag(898118u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", UserName);
			}
		}
	}

	internal void RefreshUserName()
	{
		if (m_SidBytes != null)
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(m_SidBytes, 0);
			try
			{
				m_UserName = ((NTAccount)securityIdentifier.Translate(typeof(NTAccount))).ToString();
			}
			catch (IdentityNotMappedException)
			{
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(Id))
		{
			text = Id;
		}
		return text.GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object o)
	{
		if (o == null)
		{
			return false;
		}
		if (!(o is SPPolicy sPPolicy))
		{
			return false;
		}
		if (string.IsNullOrEmpty(Id))
		{
			RefreshId();
		}
		if (string.IsNullOrEmpty(sPPolicy.Id))
		{
			sPPolicy.RefreshId();
		}
		if (string.Equals(Id, sPPolicy.Id, StringComparison.Ordinal))
		{
			return string.Equals(UserName, sPPolicy.UserName, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
