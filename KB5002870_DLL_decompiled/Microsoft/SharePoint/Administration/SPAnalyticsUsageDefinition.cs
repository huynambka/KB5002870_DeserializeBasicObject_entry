using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("045B216C-CD91-45a7-9D53-9E546B898B80")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAnalyticsUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "AnalyticsUsage";

	public override string TableName => "AnalyticsUsage";

	public override bool ProvisionSchema => false;

	public override IList<SPColumnDefinition> Columns => null;

	public override Type UsageEntryType => typeof(SPAnalyticsUsageEntry);

	public override string Description => SPResource.GetString("SPAnalyticsUsageDefinitionDescription");

	public static SPAnalyticsUsageDefinition Local => SPUsageDefinition.GetLocal<SPAnalyticsUsageDefinition>();

	public SPAnalyticsUsageDefinition()
	{
	}

	public SPAnalyticsUsageDefinition(SPFarm spFarm)
		: base(spFarm)
	{
		UsageDatabaseEnabled = false;
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}

	public override object[] ParseLogFileEntry(string line)
	{
		string[] array = line.Split('\t');
		object[] array2 = new object[SPUsageEntry.CommonColumnCount + 9];
		object[] array3 = ParseLogFileCommonEntry(array);
		array3.CopyTo(array2, 0);
		int commonColumnCount = SPUsageEntry.CommonColumnCount;
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], int.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], int.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		return array2;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPAnalyticsUsageEntry(value);
	}
}
