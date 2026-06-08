using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ResponseTimeUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	[NonSerialized]
	private ResponseTimeUsageData m_usageData;

	private ResponseTimeUsageData UsageData
	{
		get
		{
			if (m_usageData == null)
			{
				m_usageData = new ResponseTimeUsageData();
			}
			return m_usageData;
		}
		set
		{
			m_usageData = value;
		}
	}

	public override Type ParentType => typeof(ResponseTimeUsageProvider);

	public ResponseTimeUsageEntry(ResponseTimeUsageData usageData)
	{
		UsageData = usageData;
		((SPUsageEntry)this).CorrelationId = ULS.CorrelationGetVisibleID();
	}

	public ResponseTimeUsageEntry(object[] value)
		: base(value)
	{
		InitializeWithObject(value);
	}

	[CLSCompliant(false)]
	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DatabaseName", (object)UsageData.DatabaseName.ToString());
		info.AddValue("Subsystem", (object)UsageData.Location.ToString());
		info.AddValue("Operation", (object)UsageData.Operation.ToString());
		info.AddValue("StartTime", (object)UsageData.StartTime);
		info.AddValue("EndTime", (object)UsageData.EndTime);
		info.AddValue("ErrorDescription", (object)UsageData.ErrorDescription);
		info.AddValue("RelatedInfo", (object)UsageData.Notes);
		info.AddValue("ErrorType", (object)UsageData.ErrorType);
		info.AddValue("ErrorCode", (object)UsageData.ErrorCode);
	}

	private void InitializeWithObject(object[] value)
	{
		UsageData.DatabaseName = (string)value[SPUsageEntry.CommonColumnCount];
		string value2 = (string)value[SPUsageEntry.CommonColumnCount + 1];
		if (!Enum.TryParse<AccessServicesSubsystem>(value2, out var result))
		{
			result = AccessServicesSubsystem.Unknown;
		}
		UsageData.Location = result;
		string operation = (string)value[SPUsageEntry.CommonColumnCount + 2];
		UsageData.Operation = operation;
		UsageData.StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 3];
		UsageData.EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
		UsageData.ErrorDescription = (string)value[SPUsageEntry.CommonColumnCount + 5];
		UsageData.Notes = (string)value[SPUsageEntry.CommonColumnCount + 6];
		UsageData.ErrorType = (string)value[SPUsageEntry.CommonColumnCount + 7];
		UsageData.ErrorCode = (string)value[SPUsageEntry.CommonColumnCount + 8];
	}
}
