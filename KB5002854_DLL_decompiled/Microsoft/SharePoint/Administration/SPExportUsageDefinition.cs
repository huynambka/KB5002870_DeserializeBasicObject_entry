using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("736bd5bf-58df-40df-9957-6782cc20a41f")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPExportUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "ExportUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "ExportUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Id", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Url", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("ObjectType", SqlDbType.NVarChar, 64));
				list.Add(new SPColumnDefinition("QueryCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("Duration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("SqlDuration", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPExportUsageEntry);

	public override string Description => SPResource.GetString("ExportUsageDefinitionDescription");

	public static SPExportUsageDefinition Local => SPUsageDefinition.GetLocal<SPExportUsageDefinition>();

	public SPExportUsageDefinition()
	{
	}

	public SPExportUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		return new SPExportUsageEntry(objArray);
	}
}
