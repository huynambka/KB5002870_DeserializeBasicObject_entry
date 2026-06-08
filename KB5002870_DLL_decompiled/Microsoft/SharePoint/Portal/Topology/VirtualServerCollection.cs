using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class VirtualServerCollection : TopologyObjectCollectionBase
{
	public VirtualServer this[Guid virtualServerId]
	{
		get
		{
			if (Guid.Empty == virtualServerId)
			{
				return null;
			}
			VirtualServer result = null;
			SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)base.Farm.Services).GetValue<SPWebService>(string.Empty);
			SPWebApplication value2 = ((SPPersistedObjectCollection<SPWebApplication>)(object)value.WebApplications).GetValue<SPWebApplication>(virtualServerId);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value2)
			{
				result = (VirtualServer)CreateCollectionItem(value2);
			}
			return result;
		}
	}

	internal VirtualServerCollection(TopologyManager tm)
		: base(tm)
	{
	}

	protected override SqlDataReader InitializeSqlCollection()
	{
		throw new NotSupportedException();
	}

	protected override object CreateSqlCollectionItem(SqlDataReader dr)
	{
		throw new NotSupportedException();
	}

	protected override IEnumerator InitializeCollection()
	{
		SPWebService spWssService = ((SPPersistedObjectCollection<SPService>)(object)base.Farm.Services).GetValue<SPWebService>(string.Empty);
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)spWssService.WebApplications)
		{
			yield return item;
		}
	}

	protected override object CreateCollectionItem(object spWssWebApplication)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new VirtualServer(base.TopologyManager, (SPWebApplication)spWssWebApplication);
	}

	public VirtualServer Add(VirtualServer virtualServer)
	{
		throw new NotSupportedException();
	}

	public void Remove(Guid virtualServerId)
	{
		if (Guid.Empty == virtualServerId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "virtualServerId");
		}
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)base.Farm.Services).GetValue<SPWebService>(string.Empty);
		((SPPersistedChildCollection<SPWebApplication>)(object)value.WebApplications).Remove(virtualServerId);
	}
}
