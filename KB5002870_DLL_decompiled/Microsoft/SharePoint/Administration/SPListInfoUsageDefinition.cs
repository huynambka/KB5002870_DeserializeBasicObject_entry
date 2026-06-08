using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPListInfoUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "ListInfoUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "ListInfoUsage";

	public override bool ProvisionSchema => false;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ListId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("BaseType", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ServerTemplate", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Created", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("Modified", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("Version", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Template", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ItemCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Followable", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("SampleType", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SamplePercentage", SqlDbType.Float));
				list.Add(new SPColumnDefinition("Flags", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("IrmEnabled", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("IrmExpire", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("IrmReject", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ContentTypeCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("CustomFieldsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("RequiredFieldsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ViewsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("DefaultItemOpenSetting", SqlDbType.Int));
				list.Add(new SPColumnDefinition("VersioningSetting", SqlDbType.Int));
				list.Add(new SPColumnDefinition("DefaultViewCustomized", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("HasCustomDocumentTemplate", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("HasCustomSortField", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("HasGroupByView", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("HasCustomSortFilter", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("CheckInCheckOutRequired", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("HasValidationFormulas", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("HasWorkflows", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("FieldTypesString", SqlDbType.NVarChar, 3800));
				list.Add(new SPColumnDefinition("SystemList", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("CustomFilterCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("CustomSortCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("GroupByCount", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPListInfoUsageEntry);

	public override string Description => SPResource.GetString("SPListInfoUsageDefinitionDescription");

	public static SPListInfoUsageDefinition Local => SPUsageDefinition.GetLocal<SPListInfoUsageDefinition>();

	public SPListInfoUsageDefinition()
	{
	}

	public SPListInfoUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPListInfoUsageEntry(value);
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}
}
