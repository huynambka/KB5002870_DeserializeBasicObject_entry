using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDocInfoUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "DocInfoUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "DocInfoUsage";

	public override bool ProvisionSchema => false;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DocumentId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ListId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Type", SqlDbType.TinyInt));
				list.Add(new SPColumnDefinition("Size", SqlDbType.Int));
				list.Add(new SPColumnDefinition("DirName", SqlDbType.NVarChar, 256));
				list.Add(new SPColumnDefinition("Extension", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("TimeCreated", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("TimeLastModified", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("IsCurrentVersion", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("IsCheckedoutToLocal", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SampleType", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SamplePercentage", SqlDbType.Float));
				list.Add(new SPColumnDefinition("SharedPrincipalCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("MajorVersion", SqlDbType.Int));
				list.Add(new SPColumnDefinition("MinorVersion", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPDocInfoUsageEntry);

	public override string Description => SPResource.GetString("SPDocInfoUsageDefinitionDescription");

	public static SPDocInfoUsageDefinition Local => SPUsageDefinition.GetLocal<SPDocInfoUsageDefinition>();

	public SPDocInfoUsageDefinition()
	{
	}

	public SPDocInfoUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPDocInfoUsageEntry(value);
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}
}
