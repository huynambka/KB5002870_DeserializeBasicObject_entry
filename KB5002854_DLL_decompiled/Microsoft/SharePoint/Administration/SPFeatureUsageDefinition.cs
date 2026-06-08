using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("42360dc1-44c8-4d4d-a439-8f0249044894")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "FeatureUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "FeatureUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("FeatureId", SqlDbType.UniqueIdentifier));
				list.Add(new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 260));
				list.Add(new SPColumnDefinition("FeatureName", SqlDbType.NVarChar, 300));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPFeatureUsageEntry);

	public override string Description => SPResource.GetString("SPFeatureUsageDefinitionDescription");

	public static SPFeatureUsageDefinition Local => SPUsageDefinition.GetLocal<SPFeatureUsageDefinition>();

	public SPFeatureUsageDefinition()
	{
	}

	public SPFeatureUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPFeatureUsageEntry(value);
	}
}
