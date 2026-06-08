using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class TenantCookieCollection : IEnumerable<TenantCookie>, IEnumerable
{
	[DataMember]
	private Dictionary<Guid, TenantCookie> tenantCookies = new Dictionary<Guid, TenantCookie>();

	[DataMember]
	public Workload Workload { get; private set; }

	[DataMember]
	public ConfigurationObjectType ObjectType { get; private set; }

	[DataMember]
	public string Instance { get; private set; }

	public TenantCookie this[Guid tenantId]
	{
		get
		{
			return tenantCookies[tenantId];
		}
		set
		{
			tenantCookies[tenantId] = value;
		}
	}

	public TenantCookieCollection(Workload workload, ConfigurationObjectType objectType)
		: this(workload, objectType, string.Empty)
	{
	}

	public TenantCookieCollection(Workload workload, ConfigurationObjectType objectType, string instance)
	{
		Workload = workload;
		ObjectType = objectType;
		Instance = instance;
	}

	public bool TryGetCookie(Guid tenantId, out TenantCookie tenantCookie)
	{
		return tenantCookies.TryGetValue(tenantId, out tenantCookie);
	}

	IEnumerator<TenantCookie> IEnumerable<TenantCookie>.GetEnumerator()
	{
		return tenantCookies.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<TenantCookie>)this).GetEnumerator();
	}
}
