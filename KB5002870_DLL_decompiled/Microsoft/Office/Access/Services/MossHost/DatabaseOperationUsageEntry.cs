using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class DatabaseOperationUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private DatabaseOperationUsageData m_usageData;

	private DatabaseOperationUsageData UsageData
	{
		get
		{
			if (m_usageData == null)
			{
				m_usageData = new DatabaseOperationUsageData();
			}
			return m_usageData;
		}
	}

	public override Type ParentType => typeof(DatabaseOperationUsageProvider);

	public DatabaseOperationUsageEntry(DatabaseOperationUsageData usageData)
	{
		m_usageData = usageData;
		((SPUsageEntry)this).CorrelationId = ULS.CorrelationGetVisibleID();
	}

	public DatabaseOperationUsageEntry(object[] value)
		: base(value)
	{
		UsageData.DatabaseName = (string)value[SPUsageEntry.CommonColumnCount];
		UsageData.Operation = (string)value[SPUsageEntry.CommonColumnCount + 1];
		UsageData.PackageType = (string)value[SPUsageEntry.CommonColumnCount + 2];
		UsageData.PackageSource = (string)value[SPUsageEntry.CommonColumnCount + 3];
		UsageData.AppInstanceId = (Guid)value[SPUsageEntry.CommonColumnCount + 4];
		UsageData.Collation = (string)value[SPUsageEntry.CommonColumnCount + 5];
		UsageData.TimeZone = (string)value[SPUsageEntry.CommonColumnCount + 6];
		((SPUsageEntry)this).CorrelationId = ULS.CorrelationGetVisibleID();
	}

	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DatabaseName", (object)UsageData.DatabaseName);
		info.AddValue("Operation", (object)UsageData.Operation);
		info.AddValue("PackageType", (object)UsageData.PackageType);
		info.AddValue("PackageSource", (object)UsageData.PackageSource);
		info.AddValue("AppInstanceId", (object)UsageData.AppInstanceId);
		info.AddValue("Collation", (object)UsageData.Collation);
		info.AddValue("TimeZone", (object)UsageData.TimeZone);
	}
}
