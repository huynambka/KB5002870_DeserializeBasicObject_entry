using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("AF82E8A4-4FF9-4d63-8A43-BD3FF93E2802")]
[Obsolete("Query usage collection is no longer necessary for the new analytics platform.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPQueryUsageDefinition : SPUsageProvider
{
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

	public override Type UsageEntryType => typeof(SPQueryUsageEntry);

	public override bool Hidden => true;

	public override string Description => SPResource.GetString("SPQueryUsageDefinitionDescription");

	public static SPQueryUsageDefinition Local => SPUsageDefinition.GetLocal<SPQueryUsageDefinition>();

	public SPQueryUsageDefinition()
	{
	}

	public SPQueryUsageDefinition(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override void Update()
	{
		if (Enabled)
		{
			SPClickthroughUsageDefinition local = SPClickthroughUsageDefinition.Local;
			if (null == local)
			{
				throw new InvalidOperationException("Failed to enable Clickthrough Usage Definition");
			}
			local.Enabled = true;
			local.Update();
		}
		else
		{
			SPClickthroughUsageDefinition local2 = SPClickthroughUsageDefinition.Local;
			if (null == local2)
			{
				throw new InvalidOperationException("Failed to disable Clickthrough Usage Definition");
			}
			local2.Enabled = false;
			local2.Update();
		}
		base.Update();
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
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.DeserializeBase64String(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<bool>(array[commonColumnCount++], bool.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], int.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = TryGetDateTime(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<byte>(array[commonColumnCount++], byte.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], int.TryParse);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<int>(array[commonColumnCount++], int.TryParse);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
		array2[commonColumnCount] = SPUsageProvider.TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
		return array2;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPQueryUsageEntry(value);
	}
}
