using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4BB073CA-40B3-40DC-9DD1-1CDF3BBC9AE0")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RUMUsageProvider : SPUsageProvider
{
	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "RUMUsage";

	public override bool ProvisionSchema => true;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				List<RUMColl> list2 = SPRUMConstants.TsNames[0u];
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(new SPColumnDefinition(list2[i].name, list2[i].dbType));
				}
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(RUMUsageEntry);

	public override string Description => SPResource.GetString("RUMUsageProviderDescription");

	public override string DisplayName => SPResource.GetString("RUMUsageProviderTitle");

	public static RUMUsageProvider Local => SPUsageDefinition.GetLocal<RUMUsageProvider>();

	public bool CEIPRUMEnabled
	{
		get
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if (!(local != null))
			{
				return false;
			}
			return local.ClientPerformanceMeasurementEnabled;
		}
		set
		{
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if (local != null)
			{
				local.ClientPerformanceMeasurementEnabled = value;
			}
		}
	}

	public RUMUsageProvider()
	{
	}

	public RUMUsageProvider(SPFarm spFarm)
		: base(spFarm)
	{
	}

	public override object[] ParseLogFileEntry(string line)
	{
		string[] array = line.Split('\t');
		object[] array2 = new object[SPUsageEntry.CommonColumnCount + SPRUMConstants.TsNames[0u].Count];
		object[] array3 = ParseLogFileCommonEntry(array);
		array3.CopyTo(array2, 0);
		List<RUMColl> list = SPRUMConstants.TsNames[0u];
		for (int i = 0; i < list.Count; i++)
		{
			array2[i + SPUsageEntry.CommonColumnCount] = list[i].tryParseTypeOrDefaultValue(array[i + SPUsageEntry.CommonColumnCount]);
		}
		return array2;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new RUMUsageEntry(value);
	}

	public void WriteUsageEntries(Guid pageCorrelationId, Dictionary<uint, object> properties)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local != null)
		{
			RUMUsageEntry usageEntry = new RUMUsageEntry(pageCorrelationId, 0u, properties);
			local.LogUsage(usageEntry);
		}
	}

	public override void OnUnprovisioning()
	{
		SPDiagnosticsService local = SPDiagnosticsService.Local;
		if (local != null)
		{
			local.ClientPerformanceMeasurementEnabled = false;
			local.Update();
		}
		base.OnUnprovisioning();
	}

	public void SaveSettings()
	{
		SPDiagnosticsService local = SPDiagnosticsService.Local;
		if (local != null)
		{
			local.Update();
		}
	}

	internal static object TryParseULongOrDefaultValue(string aValue)
	{
		return SPUsageProvider.TryGetValueOrDefault<ulong>(aValue, ulong.TryParse);
	}

	internal static object TryParseIntOrDefaultValue(string aValue)
	{
		return SPUsageProvider.TryGetValueOrDefault<int>(aValue, int.TryParse);
	}
}
