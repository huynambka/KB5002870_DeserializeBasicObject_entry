using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("045a844d-8f07-4116-bd0e-25fff31e18da")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPImportUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "ImportUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "ImportUsage";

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

	public override Type UsageEntryType => typeof(SPImportUsageEntry);

	public override string Description => SPResource.GetString("ImportUsageDefinitionDescription");

	public static SPImportUsageDefinition Local => SPUsageDefinition.GetLocal<SPImportUsageDefinition>();

	public SPImportUsageDefinition()
	{
	}

	public SPImportUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		return new SPImportUsageEntry(objArray);
	}
}
