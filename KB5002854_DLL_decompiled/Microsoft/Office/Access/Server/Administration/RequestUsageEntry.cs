using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Administration;

[CLSCompliant(false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RequestUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	[NonSerialized]
	private RequestUsageData m_usageData;

	private RequestUsageData UsageData
	{
		get
		{
			if (m_usageData == null)
			{
				m_usageData = new RequestUsageData();
			}
			return m_usageData;
		}
		set
		{
			m_usageData = value;
		}
	}

	public override Type ParentType => typeof(RequestUsageProvider);

	public RequestUsageEntry(RequestUsageData usageData)
	{
		UsageData = usageData;
	}

	public RequestUsageEntry(object[] value)
		: base(value)
	{
		InitializeWithObject(value);
	}

	[CLSCompliant(false)]
	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("Subsystem", (object)UsageData.Subsystem.ToString());
		info.AddValue("Operation", (object)UsageData.Operation.ToString());
		info.AddValue("WebUrl", (object)UsageData.WebUrl);
		info.AddValue("StartTime", (object)UsageData.StartTime);
		info.AddValue("EndTime", (object)UsageData.EndTime);
		info.AddValue("Error", (object)UsageData.Error);
		info.AddValue("ErrorType", (object)UsageData.ErrorType);
		info.AddValue("ErrorCode", (object)UsageData.ErrorCode);
	}

	private void InitializeWithObject(object[] value)
	{
		string value2 = (string)value[SPUsageEntry.CommonColumnCount];
		if (!Enum.TryParse<AccessServicesSubsystem>(value2, out var result))
		{
			result = AccessServicesSubsystem.Unknown;
		}
		UsageData.Subsystem = result;
		UsageData.Operation = (string)value[SPUsageEntry.CommonColumnCount + 1];
		UsageData.WebUrl = (string)value[SPUsageEntry.CommonColumnCount + 2];
		UsageData.StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 3];
		UsageData.EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
		UsageData.Error = (string)value[SPUsageEntry.CommonColumnCount + 5];
		UsageData.ErrorType = (string)value[SPUsageEntry.CommonColumnCount + 6];
		UsageData.ErrorCode = (string)value[SPUsageEntry.CommonColumnCount + 7];
	}
}
