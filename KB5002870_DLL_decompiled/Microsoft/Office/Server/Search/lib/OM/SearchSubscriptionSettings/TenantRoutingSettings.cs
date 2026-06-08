using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.REST;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;

[ClientCallableType(Name = "TenantRoutingSettings", ServerTypeId = "{55B7C36B-53A4-4549-AFF5-B83827CC7756}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract]
public class TenantRoutingSettings
{
	[DataMember]
	public Guid TenantId { get; set; }

	[DataMember]
	public Guid RealmId { get; set; }

	[DataMember]
	public QueryState QueryState { get; set; }

	[DataMember]
	public DrainingState DrainingState { get; set; }

	[DataMember]
	public int RollbackState { get; set; }

	[DataMember]
	public TenantClassification TenantClassification { get; set; }

	[DataMember]
	public DateTime LastUpdateTimeUtc { get; private set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TenantRoutingSettings(Guid tenantId, Guid realmId, QueryState queryState, DrainingState drainingState, int rollbackState, TenantClassification tenantClassification, DateTime lastUpdateTimeUtc)
	{
		TenantId = tenantId;
		RealmId = realmId;
		QueryState = queryState;
		DrainingState = drainingState;
		RollbackState = rollbackState;
		TenantClassification = tenantClassification;
		LastUpdateTimeUtc = lastUpdateTimeUtc;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TenantRoutingSettings(Guid tenantId, Guid realmId, QueryState queryState, DrainingState drainingState, int rollbackState, TenantClassification tenantClassification)
	{
		TenantId = tenantId;
		RealmId = realmId;
		QueryState = queryState;
		DrainingState = drainingState;
		RollbackState = rollbackState;
		TenantClassification = tenantClassification;
		LastUpdateTimeUtc = DateTime.UtcNow;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		if (!(obj is TenantRoutingSettings tenantRoutingSettings))
		{
			return false;
		}
		if (!TenantId.Equals(tenantRoutingSettings.TenantId) || !RealmId.Equals(tenantRoutingSettings.RealmId) || !QueryState.Equals(tenantRoutingSettings.QueryState) || !DrainingState.Equals(tenantRoutingSettings.DrainingState) || !RollbackState.Equals(tenantRoutingSettings.RollbackState) || !LastUpdateTimeUtc.Equals(tenantRoutingSettings.LastUpdateTimeUtc))
		{
			return false;
		}
		TenantClassification tenantClassification = tenantRoutingSettings.TenantClassification;
		if (tenantClassification != null && TenantClassification != null)
		{
			return TenantClassification.Equals(tenantClassification);
		}
		if (tenantClassification == null)
		{
			return TenantClassification == null;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 23;
		num = num * 19 + QueryState.GetHashCode();
		num = num * 19 + DrainingState.GetHashCode();
		num = num * 19 + RollbackState.GetHashCode();
		num = num * 19 + ((TenantClassification != null) ? TenantClassification.GetHashCode() : 0);
		return num * 19 + LastUpdateTimeUtc.GetHashCode();
	}
}
