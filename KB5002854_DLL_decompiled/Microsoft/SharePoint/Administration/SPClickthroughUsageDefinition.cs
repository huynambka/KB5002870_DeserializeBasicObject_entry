using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("09DC251C-3DE6-4dc1-8337-63EF20350089")]
[Obsolete("Query click through collection is no longer necessary for the new analytics platform.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClickthroughUsageDefinition : SPUsageProvider
{
	public enum ClickType
	{
		Search,
		PageView,
		Custom
	}

	public override string TableName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool ProvisionSchema => false;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Type UsageEntryType => typeof(SPClickthroughUsageEntry);

	public override bool Hidden => true;

	public override string Description => SPResource.GetString("SPClickthroughUsageDefinitionDescription");

	public static SPClickthroughUsageDefinition Local => SPUsageDefinition.GetLocal<SPClickthroughUsageDefinition>();

	public SPClickthroughUsageDefinition()
	{
	}

	public SPClickthroughUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
	}

	public override object[] ParseLogFileEntry(string line)
	{
		string[] array = line.Split('\t');
		object[] array2 = new object[SPUsageEntry.CommonColumnCount + 8];
		object[] array3 = ParseLogFileCommonEntry(array);
		array3.CopyTo(array2, 0);
		int commonColumnCount = SPUsageEntry.CommonColumnCount;
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = TryGetDateTime(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.DeserializeBase64String(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<bool>(array[commonColumnCount++], bool.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<long>(array[commonColumnCount++], long.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<byte>(array[commonColumnCount++], byte.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		return array2;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPClickthroughUsageEntry(value);
	}
}
