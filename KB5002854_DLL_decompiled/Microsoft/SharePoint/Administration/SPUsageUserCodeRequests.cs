using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("0FABA053-4E38-45c5-9BA0-05C6A8AEDC67")]
[Obsolete("Use SPUsageSandboxRequestProvider instead.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageUserCodeRequests : SPUsageProvider
{
	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "SandboxedRequests";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("UsagePID", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SolutionId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SolutionHash", SqlDbType.NVarChar, 44));
				list.Add(new SPColumnDefinition("RequestId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Tier", SqlDbType.NVarChar, 30));
				list.Add(new SPColumnDefinition("WorkerPID", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ProxyPID", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPUsageUserCodeRequestsEntry);

	public override string Description => SPResource.GetString("SPUsageUserCodeRequestsDescription");

	public SPUsageUserCodeRequests()
	{
	}

	public SPUsageUserCodeRequests(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPUsageUserCodeRequestsEntry(value);
	}
}
