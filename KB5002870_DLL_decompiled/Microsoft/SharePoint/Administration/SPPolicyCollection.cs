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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPolicyCollection : SPAutoSerializingObject, IEnumerable
{
	private struct PolicyEntry
	{
		public string loginName;

		public SPIdentifierType binaryIdentifierType;

		public string binaryId;

		public SPBasePermissions grantRightsMask;

		public SPBasePermissions denyRightsMask;
	}

	internal static int PolicyCacheFieldsPerPrincipal = 4;

	internal static int PolicyCacheFieldsExtra = 3;

	[Persisted]
	private SPAnonymousPolicy m_AnonymousPolicy;

	[Persisted]
	private List<SPPolicy> m_Policies;

	[Persisted]
	private Dictionary<string, int> m_PoliciesIds;

	[Persisted]
	private Dictionary<string, int> m_PoliciesUserNames;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private object[] m_PolicyCache;

	[Persisted]
	internal int m_ZoneId;

	internal SPWebApplication m_Parent;

	internal List<object> m_EventCache;

	private bool m_bIsPolicyCacheDirty;

	private int PolicyCacheSpecialPolicies => 3 + (m_Parent.UseClaimsAuthentication ? 2 : 0);

	public SPAnonymousPolicy AnonymousPolicy
	{
		get
		{
			return m_AnonymousPolicy;
		}
		set
		{
			if (!m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (m_AnonymousPolicy != value)
			{
				m_AnonymousPolicy = value;
				EventLogAdd(null, null, PolicyChangeType.Modify);
				DirtyPolicyCache();
			}
		}
	}

	public AuthenticationMode AuthenticationMode
	{
		get
		{
			if (m_ZoneId != -1)
			{
				return m_Parent.GetIisSettingsWithFallback((SPUrlZone)m_ZoneId).AuthenticationMode;
			}
			if (m_Parent.UseClaimsAuthentication)
			{
				return AuthenticationMode.Forms;
			}
			return AuthenticationMode.Windows;
		}
	}

	public int Count => m_Policies.Count;

	internal SPWebApplication Parent => m_Parent;

	internal static object[] NullPolicyCache => new object[3]
	{
		SPBasePermissions.FullMask,
		SPBasePermissions.EmptyMask,
		SPBasePermissions.EmptyMask
	};

	internal object[] PolicyCache
	{
		get
		{
			SPWebApplication parent = Parent;
			int num = 0;
			SPBasePermissions rightsMask = parent.RightsMask;
			m_PolicyCache[num] = rightsMask;
			num += PolicyCacheFieldsExtra;
			m_PolicyCache[num] = parent.ApplicationPool.RawSid;
			num += PolicyCacheFieldsPerPrincipal;
			if (m_Parent.UseClaimsAuthentication)
			{
				SPClaim sPClaim = SPClaimProviderManager.CreateUserClaim(m_Parent.ApplicationPool.Username, SPOriginalIssuerType.Windows);
				m_PolicyCache[num] = SPUtility.GetBinaryUserId(sPClaim.ToEncodedString());
				num += PolicyCacheFieldsPerPrincipal;
				sPClaim = SPClaimProviderManager.CreateUserClaim(SPAdministrationWebApplication.Local.ApplicationPool.Username, SPOriginalIssuerType.Windows);
				m_PolicyCache[num] = SPUtility.GetBinaryUserId(sPClaim.ToEncodedString());
				num += PolicyCacheFieldsPerPrincipal;
			}
			m_PolicyCache[num] = SPAdministrationWebApplication.Local.ApplicationPool.RawSid;
			num += PolicyCacheFieldsPerPrincipal;
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);
			byte[] array = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(array, 0);
			m_PolicyCache[num] = array;
			object[] array2 = new object[m_PolicyCache.Length];
			m_PolicyCache.CopyTo(array2, 0);
			SPIisSettings iisSettingsWithFallback = m_Parent.GetIisSettingsWithFallback((SPUrlZone)m_ZoneId);
			if (iisSettingsWithFallback != null)
			{
				if (!iisSettingsWithFallback.EnableClientIntegration)
				{
					rightsMask &= (SPBasePermissions)9223371968135299071uL;
					array2[0] = rightsMask;
				}
				if (!iisSettingsWithFallback.AllowAnonymous)
				{
					array2[2] = SPBasePermissions.FullMask;
				}
			}
			int policyCacheFieldsExtra = PolicyCacheFieldsExtra;
			policyCacheFieldsExtra += PolicyCacheSpecialPolicies * PolicyCacheFieldsPerPrincipal;
			policyCacheFieldsExtra += Count * PolicyCacheFieldsPerPrincipal;
			policyCacheFieldsExtra += Parent.Policies.Count * PolicyCacheFieldsPerPrincipal;
			ULS.SendTraceTag(4585303u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Policy Cache object in WebApplication: {0} Zone: {1} has expected size {2}, actual size {3}.", m_Parent.Id, m_ZoneId, policyCacheFieldsExtra, array2.Length);
			SPFarm farm = Parent.Farm;
			if (policyCacheFieldsExtra != array2.Length)
			{
				ULS.SendTraceTag(4585304u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} possibly corrupt. It has expected size {2}, actual size {3}.", m_Parent.Id, m_ZoneId, policyCacheFieldsExtra, array2.Length);
				if (farm != null)
				{
					ISet<int> serverDebugFlags = farm.ServerDebugFlags;
					if (serverDebugFlags.Contains(24))
					{
						ValidatePolicyCache(array2);
					}
				}
			}
			if (farm != null)
			{
				ISet<int> serverDebugFlags2 = farm.ServerDebugFlags;
				if (serverDebugFlags2.Contains(25))
				{
					LogPolicyObjectContents(array2);
				}
			}
			return array2;
		}
	}

	public SPPolicy this[int index] => m_Policies[index];

	public SPPolicy this[string name]
	{
		get
		{
			SPPolicy result = null;
			if (m_PoliciesUserNames.TryGetValue(name.ToLowerInvariant(), out var value))
			{
				result = m_Policies[value];
			}
			return result;
		}
	}

	public SPPolicyCollection()
	{
	}

	internal SPPolicyCollection(SPWebApplication parent, int zoneId)
	{
		m_Policies = new List<SPPolicy>();
		m_PoliciesUserNames = new Dictionary<string, int>();
		m_PoliciesIds = new Dictionary<string, int>();
		m_AnonymousPolicy = SPAnonymousPolicy.None;
		m_Parent = parent;
		m_ZoneId = zoneId;
	}

	public SPPolicy Add(string userName, string displayName)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicy sPPolicy = new SPPolicy(userName, displayName, this);
		if (sPPolicy.IsWindowsAuthenticationMode != (AuthenticationMode.Windows == AuthenticationMode) && !m_Parent.UseClaimsAuthentication)
		{
			throw new SPException(SPResource.GetString("PolicyAuthenticationModeMismatch"));
		}
		if (m_PoliciesIds.TryGetValue(sPPolicy.Id, out var value))
		{
			return this[value];
		}
		m_Policies.Add(sPPolicy);
		sPPolicy.Initialize(this);
		sPPolicy.PolicyRoleBindings.RecalculatePolicyRights();
		UpdateDictionaries();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("DisplayName", sPPolicy.DisplayName);
		dictionary.Add("ZoneId", Convert.ToString(m_ZoneId));
		Dictionary<string, string> dictionary2 = dictionary;
		if (Parent != null)
		{
			dictionary2["WebApplication"] = Parent.DisplayName;
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Add", userName, dictionary2);
		return sPPolicy;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		return m_Policies.GetEnumerator();
	}

	public void Remove(int index)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicy sPPolicy = m_Policies[index];
		EventLogAdd(sPPolicy, null, PolicyChangeType.Delete);
		m_Policies.RemoveAt(index);
		DirtyPolicyCache();
		UpdateDictionaries();
		if (sPPolicy != null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("DisplayName", sPPolicy.DisplayName);
			dictionary.Add("ZoneId", Convert.ToString(m_ZoneId));
			Dictionary<string, string> dictionary2 = dictionary;
			if (Parent != null)
			{
				dictionary2["WebApplication"] = Parent.DisplayName;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Remove", sPPolicy.UserName, dictionary2);
		}
	}

	public void Remove(string name)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicy sPPolicy = this[name];
		if (sPPolicy == null)
		{
			throw new SPException(SPResource.GetString("PolicyNotFound"));
		}
		EventLogAdd(sPPolicy, null, PolicyChangeType.Delete);
		if (sPPolicy != null)
		{
			m_Policies.Remove(sPPolicy);
		}
		DirtyPolicyCache();
		UpdateDictionaries();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("DisplayName", sPPolicy.DisplayName);
		dictionary.Add("ZoneId", Convert.ToString(m_ZoneId));
		Dictionary<string, string> dictionary2 = dictionary;
		if (Parent != null)
		{
			dictionary2["WebApplication"] = Parent.DisplayName;
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.WebApplication.UserPolicy.Remove", name, dictionary2);
	}

	internal void DirtyPolicyCache()
	{
		if (m_ZoneId == -1)
		{
			foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
			{
				Parent.ZonePolicies(value).DirtyPolicyCache();
			}
			return;
		}
		m_bIsPolicyCacheDirty = true;
	}

	internal void EventLogAdd(SPPolicy policy, SPPolicyRole role, PolicyChangeType type)
	{
		if (m_Parent.m_bDisablePolicyLogging)
		{
			return;
		}
		if (m_EventCache == null)
		{
			m_EventCache = new List<object>();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPResource.GetString("EventLogWebApplication", m_Parent.Name));
		stringBuilder.AppendLine();
		string text = ((m_ZoneId != -1) ? ((SPUrlZone)m_ZoneId).ToString() : SPResource.GetString("PolicyAllZones"));
		stringBuilder.Append(SPResource.GetString("EventLogZone", text));
		stringBuilder.AppendLine();
		switch (type)
		{
		case PolicyChangeType.Add:
			stringBuilder.Append(SPResource.GetString("PolicyBindingAddedEvent", policy.UserName, role.Name));
			break;
		case PolicyChangeType.Delete:
			if (role != null)
			{
				stringBuilder.Append(SPResource.GetString("PolicyBindingRemovedEvent", policy.UserName, role.Name));
			}
			else
			{
				stringBuilder.Append(SPResource.GetString("PolicyRemovedEvent", policy.UserName));
			}
			break;
		case PolicyChangeType.Modify:
			stringBuilder.Append(SPResource.GetString("PolicyAnonChangeEvent", AnonymousPolicy.ToString()));
			break;
		}
		if (role != null || policy != null)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append(SPResource.GetString("PolicyRightsGrantedText", SPUtility.PermissionName(role?.GrantRightsMask ?? policy.GrantRightsMask)));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append(SPResource.GetString("PolicyRightsDeniedText", SPUtility.PermissionName(role?.DenyRightsMask ?? policy.DenyRightsMask)));
		}
		m_EventCache.Add(stringBuilder.ToString());
		m_EventCache.Add(type);
	}

	internal void EventLogWrite()
	{
		if (m_EventCache == null)
		{
			return;
		}
		string @string = null;
		using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
		{
			@string = windowsIdentity.Name;
		}
		for (int i = 0; i < m_EventCache.Count; i += 2)
		{
			switch ((PolicyChangeType)m_EventCache[i + 1])
			{
			case PolicyChangeType.Add:
				ULSEvent.eventULS6753.Send(@string, m_EventCache[i].ToString());
				break;
			case PolicyChangeType.Delete:
				ULSEvent.eventULS6754.Send(@string, m_EventCache[i].ToString());
				break;
			case PolicyChangeType.Modify:
				ULSEvent.eventULS6755.Send(@string, m_EventCache[i].ToString());
				break;
			}
		}
		m_EventCache.Clear();
	}

	internal string GetSidForMigration(string oldLogin, string[] sidHistory)
	{
		foreach (string text in sidHistory)
		{
			if (m_PoliciesIds.TryGetValue(text, out var value) && string.Equals(this[value].UserName, oldLogin, StringComparison.InvariantCultureIgnoreCase))
			{
				return text;
			}
		}
		return null;
	}

	private void CalculateAnonymousPermissions(ref SPBasePermissions grantPermission, ref SPBasePermissions denyPermission)
	{
		switch (AnonymousPolicy)
		{
		case SPAnonymousPolicy.None:
			grantPermission = grantPermission;
			denyPermission = denyPermission;
			break;
		case SPAnonymousPolicy.DenyWrite:
			grantPermission = grantPermission;
			denyPermission |= (SPBasePermissions)4611685812065333150uL;
			break;
		case SPAnonymousPolicy.DenyAll:
			grantPermission = grantPermission;
			denyPermission |= SPBasePermissions.FullMask;
			break;
		default:
			grantPermission = grantPermission;
			denyPermission |= SPBasePermissions.FullMask;
			break;
		}
	}

	internal SPPolicy GetById(string id)
	{
		SPPolicy sPPolicy = null;
		if (m_PoliciesIds.TryGetValue(id, out var value))
		{
			sPPolicy = m_Policies[value];
			sPPolicy.Initialize(this);
		}
		return sPPolicy;
	}

	internal void Initialize(SPWebApplication parent)
	{
		m_Parent = parent;
		foreach (SPPolicy policy in m_Policies)
		{
			policy.Initialize(this);
		}
	}

	internal void UnbindRoleFromAllPolicies(Guid id)
	{
		List<string> list = new List<string>();
		foreach (SPPolicy policy in m_Policies)
		{
			bool flag = false;
			foreach (SPPolicyRole policyRoleBinding in policy.PolicyRoleBindings)
			{
				if (policyRoleBinding.Id == id)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				policy.PolicyRoleBindings.RemoveById(id);
				if (policy.PolicyRoleBindings.Count == 0)
				{
					list.Add(policy.UserName);
				}
			}
		}
		foreach (string item in list)
		{
			Remove(item);
		}
	}

	internal void UpdateDictionaries()
	{
		m_PoliciesIds.Clear();
		m_PoliciesUserNames.Clear();
		for (int i = 0; i < m_Policies.Count; i++)
		{
			SPPolicy sPPolicy = m_Policies[i];
			m_PoliciesIds[sPPolicy.Id] = i;
			m_PoliciesUserNames[sPPolicy.UserName.ToLowerInvariant()] = i;
		}
	}

	internal bool UpdatePolicyCache()
	{
		if (!m_bIsPolicyCacheDirty)
		{
			return false;
		}
		SPPolicyCollection policies = m_Parent.Policies;
		SPBasePermissions grantPermission = SPBasePermissions.EmptyMask;
		SPBasePermissions denyPermission = SPBasePermissions.EmptyMask;
		CalculateAnonymousPermissions(ref grantPermission, ref denyPermission);
		policies.CalculateAnonymousPermissions(ref grantPermission, ref denyPermission);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		int policyCacheFieldsExtra = PolicyCacheFieldsExtra;
		policyCacheFieldsExtra += PolicyCacheSpecialPolicies * PolicyCacheFieldsPerPrincipal;
		foreach (SPPolicy policy in m_Policies)
		{
			dictionary[policy.Id] = policyCacheFieldsExtra;
			policyCacheFieldsExtra += PolicyCacheFieldsPerPrincipal;
		}
		int num = policyCacheFieldsExtra;
		foreach (SPPolicy item in policies)
		{
			if (!dictionary.ContainsKey(item.Id))
			{
				dictionary[item.Id] = policyCacheFieldsExtra;
				policyCacheFieldsExtra += PolicyCacheFieldsPerPrincipal;
			}
		}
		object[] array = new object[policyCacheFieldsExtra];
		byte[] array2 = new byte[1] { 0 };
		policyCacheFieldsExtra = PolicyCacheFieldsExtra;
		for (int i = 0; i < PolicyCacheSpecialPolicies; i++)
		{
			array[policyCacheFieldsExtra++] = array2;
			array[policyCacheFieldsExtra++] = (PolicyCacheFlags)7;
			array[policyCacheFieldsExtra++] = SPBasePermissions.FullMask;
			array[policyCacheFieldsExtra++] = SPBasePermissions.EmptyMask;
		}
		foreach (SPPolicy policy2 in m_Policies)
		{
			if (policy2.BinaryId != null)
			{
				array[policyCacheFieldsExtra++] = policy2.BinaryId;
			}
			else
			{
				array[policyCacheFieldsExtra++] = SPUtility.ByteArrayFromString(policy2.UserName.ToLowerInvariant());
				ULS.SendTraceTag(898119u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", policy2.UserName);
			}
			array[policyCacheFieldsExtra++] = policy2.Flags;
			array[policyCacheFieldsExtra++] = policy2.GrantRightsMask;
			array[policyCacheFieldsExtra++] = policy2.DenyRightsMask;
			denyPermission |= policy2.DenyRightsMask;
		}
		foreach (SPPolicy item2 in policies)
		{
			policyCacheFieldsExtra = dictionary[item2.Id];
			if (policyCacheFieldsExtra < num)
			{
				policyCacheFieldsExtra++;
				array[policyCacheFieldsExtra] = (PolicyCacheFlags)array[policyCacheFieldsExtra] | item2.Flags;
				policyCacheFieldsExtra++;
				array[policyCacheFieldsExtra++] = (SPBasePermissions)array[policyCacheFieldsExtra] | item2.GrantRightsMask;
				array[policyCacheFieldsExtra] = (SPBasePermissions)array[policyCacheFieldsExtra] | item2.DenyRightsMask;
			}
			else
			{
				if (item2.BinaryId != null)
				{
					array[policyCacheFieldsExtra++] = item2.BinaryId;
				}
				else
				{
					array[policyCacheFieldsExtra++] = SPUtility.ByteArrayFromString(item2.UserName.ToLowerInvariant());
					ULS.SendTraceTag(898120u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Policy {0} is not properly resolved. This policy will not be effective.", item2.UserName);
				}
				array[policyCacheFieldsExtra++] = item2.Flags;
				array[policyCacheFieldsExtra++] = item2.GrantRightsMask;
				array[policyCacheFieldsExtra] = item2.DenyRightsMask;
			}
			denyPermission |= item2.DenyRightsMask;
		}
		policyCacheFieldsExtra = 0;
		array[policyCacheFieldsExtra++] = SPBasePermissions.EmptyMask;
		array[policyCacheFieldsExtra++] = grantPermission;
		array[policyCacheFieldsExtra++] = denyPermission;
		m_PolicyCache = array;
		m_bIsPolicyCacheDirty = false;
		return true;
	}

	internal void ValidatePolicyCache(object[] policyCache)
	{
		try
		{
			if ((policyCache.Length - PolicyCacheFieldsExtra) % PolicyCacheFieldsPerPrincipal == 0)
			{
				Hashtable hashtable = new Hashtable(policyCache.Length);
				int num = (policyCache.Length - PolicyCacheFieldsExtra) / PolicyCacheFieldsPerPrincipal;
				for (int i = 0; i < num; i++)
				{
					byte[] bytes = (byte[])policyCache[PolicyCacheFieldsExtra + i * PolicyCacheFieldsPerPrincipal];
					if (!hashtable.Contains(HexStringConverter.FromByteArray(bytes)))
					{
						hashtable.Add(HexStringConverter.FromByteArray(bytes), "");
					}
				}
				foreach (SPPolicy policy in m_Policies)
				{
					if (policy.BinaryId != null && !hashtable.Contains(HexStringConverter.FromByteArray(policy.BinaryId)))
					{
						ULS.SendTraceTag(4585305u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} is missing. User: {2} SID: {3}", m_Parent.Id, m_ZoneId, policy.UserName, HexStringConverter.FromByteArray(policy.BinaryId));
					}
				}
				{
					foreach (SPPolicy policy2 in m_Parent.Policies)
					{
						if (policy2.BinaryId != null && !hashtable.Contains(HexStringConverter.FromByteArray(policy2.BinaryId)))
						{
							ULS.SendTraceTag(4585306u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} is missing. User: {1} SID: {2}", m_Parent.Id, policy2.UserName, HexStringConverter.FromByteArray(policy2.BinaryId));
						}
					}
					return;
				}
			}
			ULS.SendTraceTag(4585307u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} possibly corrupt. Length {2} does not contain an integer number of policies", m_Parent.Id, m_ZoneId, policyCache.Length);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4585308u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "{0}", ex.Message);
		}
	}

	internal void LogPolicyObjectContents(object[] policyCache)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Policy settings for WebApplication: {0} Zone: {1}.", new object[2] { m_Parent.Id, m_ZoneId });
			stringBuilder.AppendLine();
			if ((policyCache.Length - PolicyCacheFieldsExtra) % PolicyCacheFieldsPerPrincipal == 0)
			{
				int num = (policyCache.Length - PolicyCacheFieldsExtra) / PolicyCacheFieldsPerPrincipal;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Policy cache for WebApplication: {0} Zone: {1}.", new object[2] { m_Parent.Id, m_ZoneId });
				stringBuilder.AppendLine();
				for (int i = 0; i < num; i++)
				{
					int num2 = PolicyCacheFieldsExtra + i * PolicyCacheFieldsPerPrincipal;
					byte[] bytes = (byte[])policyCache[num2];
					SPBasePermissions sPBasePermissions = (SPBasePermissions)policyCache[num2 + 2];
					SPBasePermissions sPBasePermissions2 = (SPBasePermissions)policyCache[num2 + 3];
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Policy cache entry SID: {0} Grant: {1} Deny: {2}.", new object[3]
					{
						HexStringConverter.FromByteArray(bytes),
						sPBasePermissions.ToString(),
						sPBasePermissions2.ToString()
					});
					stringBuilder.AppendLine();
				}
			}
			else
			{
				ULS.SendTraceTag(4585309u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "Policy Cache object in WebApplication: {0} Zone: {1} possibly corrupt. Length {2} does not contain an integer number of policies", m_Parent.Id, m_ZoneId, policyCache.Length);
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Zone policies for WebApplication: {0} Zone: {1}.", new object[2] { m_Parent.Id, m_ZoneId });
			stringBuilder.AppendLine();
			foreach (SPPolicy policy in m_Policies)
			{
				if (policy.BinaryId != null)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Zone policy User: {0} SID: {1} Grant: {2} Deny: {3}.", HexStringConverter.FromByteArray(policy.BinaryId), policy.UserName, policy.GrantRightsMask.ToString(), policy.DenyRightsMask.ToString());
					stringBuilder.AppendLine();
				}
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Web app policies for WebApplication: {0} Zone: {1}.", new object[2] { m_Parent.Id, m_ZoneId });
			stringBuilder.AppendLine();
			foreach (SPPolicy policy2 in m_Parent.Policies)
			{
				if (policy2.BinaryId != null)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Web app policy User: {0} SID: {1} Grant: {2} Deny: {3}.", HexStringConverter.FromByteArray(policy2.BinaryId), policy2.UserName, policy2.GrantRightsMask.ToString(), policy2.DenyRightsMask.ToString());
					stringBuilder.AppendLine();
				}
			}
			ULS.SendTraceTag(4585310u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Medium, "{0}", stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4585311u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Unexpected, "{0}", ex.Message);
		}
	}

	internal void GetXmlAcrossZones(XmlTextWriter w)
	{
		Dictionary<string, PolicyEntry> dictionary = new Dictionary<string, PolicyEntry>();
		SPBasePermissions grantPermission = SPBasePermissions.EmptyMask;
		SPBasePermissions denyPermission = SPBasePermissions.EmptyMask;
		foreach (SPPolicyCollection value in m_Parent.m_SecurityPolicies.Values)
		{
			value.CalculateAnonymousPermissions(ref grantPermission, ref denyPermission);
			foreach (SPPolicy item in value)
			{
				SPBasePermissions grantRightsMask = item.GrantRightsMask;
				if (item.IsSiteAdmin || item.IsSystemUser)
				{
					grantRightsMask = SPBasePermissions.FullMask;
				}
				IncludePolicyInDictionary(dictionary, item.BinaryIdType, item.BinaryId, item.UserName, grantRightsMask, item.DenyRightsMask);
			}
		}
		IncludePolicyInDictionary(dictionary, SPIdentifierType.SecurityIdentifier, m_Parent.ApplicationPool.RawSid, m_Parent.ApplicationPool.Username, SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
		if (m_Parent.UseClaimsAuthentication)
		{
			SPClaim sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(m_Parent.ApplicationPool.Username);
			string userSid = SPGlobal.ConvertSidToStringSid(m_Parent.ApplicationPool.RawSid);
			string fullUserKeyFromUserSid = SPActiveDirectoryClaimProvider.GetFullUserKeyFromUserSid(userSid);
			byte[] binaryId = SPUtility.ByteArrayFromString(fullUserKeyFromUserSid);
			IncludePolicyInDictionary(dictionary, SPIdentifierType.UserKey, binaryId, sPClaim.ToEncodedString(), SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
			sPClaim = SPActiveDirectoryClaimProvider.CreateUserClaim(SPAdministrationWebApplication.Local.ApplicationPool.Username);
			userSid = SPGlobal.ConvertSidToStringSid(SPAdministrationWebApplication.Local.ApplicationPool.RawSid);
			fullUserKeyFromUserSid = SPActiveDirectoryClaimProvider.GetFullUserKeyFromUserSid(userSid);
			binaryId = SPUtility.ByteArrayFromString(fullUserKeyFromUserSid);
			IncludePolicyInDictionary(dictionary, SPIdentifierType.UserKey, binaryId, sPClaim.ToEncodedString(), SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
		}
		IncludePolicyInDictionary(dictionary, SPIdentifierType.SecurityIdentifier, SPAdministrationWebApplication.Local.ApplicationPool.RawSid, SPAdministrationWebApplication.Local.ApplicationPool.Username, SPBasePermissions.FullMask, SPBasePermissions.EmptyMask);
		w.WriteStartElement("Policies");
		w.WriteAttributeString("AnonymousGrantMask", grantPermission.ToString("d"));
		w.WriteAttributeString("AnonymousDenyMask", denyPermission.ToString("d"));
		foreach (PolicyEntry value2 in dictionary.Values)
		{
			w.WriteStartElement("PolicyUser");
			w.WriteAttributeString("LoginName", value2.loginName);
			w.WriteAttributeString("BinaryIdentifier", value2.binaryId);
			switch (value2.binaryIdentifierType)
			{
			case SPIdentifierType.SecurityIdentifier:
				w.WriteAttributeString("Sid", value2.binaryId);
				w.WriteAttributeString("BinaryIdentifierType", "SecurityIdentifier");
				break;
			case SPIdentifierType.UserKey:
				w.WriteAttributeString("Sid", string.Empty);
				w.WriteAttributeString("BinaryIdentifierType", "UserKey");
				break;
			}
			w.WriteAttributeString("GrantMask", value2.grantRightsMask.ToString("d"));
			w.WriteAttributeString("DenyMask", value2.denyRightsMask.ToString("d"));
			w.WriteEndElement();
		}
		w.WriteEndElement();
	}

	private void IncludePolicyInDictionary(Dictionary<string, PolicyEntry> policyDict, SPIdentifierType binaryIdentifierType, byte[] binaryId, string loginName, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask)
	{
		string text = null;
		text = binaryIdentifierType switch
		{
			SPIdentifierType.SecurityIdentifier => SPGlobal.ConvertSidToStringSid(binaryId), 
			SPIdentifierType.UserKey => SPUtility.StringFromByteArray(binaryId), 
			_ => throw new ArgumentException(null, "binaryIdentifierType"), 
		};
		if (policyDict.TryGetValue(text, out var value))
		{
			value.grantRightsMask |= grantRightsMask;
			value.denyRightsMask |= denyRightsMask;
		}
		else
		{
			value.grantRightsMask = grantRightsMask;
			value.denyRightsMask = denyRightsMask;
			value.loginName = loginName;
			value.binaryIdentifierType = binaryIdentifierType;
			value.binaryId = text;
		}
		policyDict[text] = value;
	}
}
