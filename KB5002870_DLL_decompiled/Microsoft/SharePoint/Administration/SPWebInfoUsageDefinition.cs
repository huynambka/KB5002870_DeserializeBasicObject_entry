using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("f79d4e4b-b527-48e1-8413-20d2c46d7a0a")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebInfoUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "WebInfoUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "WebInfoUsage";

	public override bool ProvisionSchema => false;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("ParentWebId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("TimeCreated", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("DayLastAccessed", SqlDbType.Date));
				list.Add(new SPColumnDefinition("WebTemplate", SqlDbType.Int));
				list.Add(new SPColumnDefinition("MasterUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("CustomMasterUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("Language", SqlDbType.Int));
				list.Add(new SPColumnDefinition("AllowMUI", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("AlternateMUICultures", SqlDbType.NVarChar));
				list.Add(new SPColumnDefinition("OverwriteMUICultures", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("ThemeDefinition", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("AlternateCssUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("CustomizedCss", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("CustomJavaScriptFileUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("AlternateHeaderUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("SiteLogoUrl", SqlDbType.NVarChar, 260));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPWebInfoUsageEntry);

	public override string Description => SPResource.GetString("SPWebInfoUsageDefinitionDescription");

	public static SPWebInfoUsageDefinition Local => SPUsageDefinition.GetLocal<SPWebInfoUsageDefinition>();

	public SPWebInfoUsageDefinition()
	{
	}

	public SPWebInfoUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPWebInfoUsageEntry(value);
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}
}
