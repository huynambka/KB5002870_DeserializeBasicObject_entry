using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("27ab43a3-8a36-409b-adba-c586e7dd5b51")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientServiceRequestUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "ClientServiceRequestUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "ClientServiceRequestUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("ClientTag", SqlDbType.NVarChar, 32));
				list.Add(new SPColumnDefinition("UserAgent", SqlDbType.NVarChar, 512));
				list.Add(new SPColumnDefinition("RequestId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("AppId", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("IsRestRequest", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("Duration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ActionCount", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ExceptionDetails", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("RequestUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("ErrorCode", SqlDbType.Int));
				list.Add(new SPColumnDefinition("AppTitle", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ProductId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("AssetId", SqlDbType.NVarChar, 16));
				list.Add(new SPColumnDefinition("ContentMarket", SqlDbType.NVarChar, 10));
				list.Add(new SPColumnDefinition("AppSource", SqlDbType.TinyInt));
				list.Add(new SPColumnDefinition("ApplicationName", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("IfMatchHeader", SqlDbType.NVarChar, 512));
				list.Add(new SPColumnDefinition("ContentTypeHeader", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("AcceptHeader", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("HttpMethod", SqlDbType.NVarChar, 32));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPClientServiceRequestUsageEntry);

	public override string Description => SPResource.GetString("SPClientServiceRequestUsageDefinitionDescription");

	public static SPClientServiceRequestUsageDefinition Local => SPUsageDefinition.GetLocal<SPClientServiceRequestUsageDefinition>();

	public SPClientServiceRequestUsageDefinition()
	{
	}

	public SPClientServiceRequestUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPClientServiceRequestUsageEntry(value);
	}
}
