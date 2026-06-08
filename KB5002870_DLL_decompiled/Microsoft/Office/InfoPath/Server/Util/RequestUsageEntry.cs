using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

public sealed class RequestUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	public string Location { get; set; }

	public string Operation { get; set; }

	public string RequestUrl { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public string Error { get; set; }

	public string ErrorType { get; set; }

	public string ErrorCode { get; set; }

	public override Type ParentType => typeof(RequestUsageProvider);

	public RequestUsageEntry()
	{
		InitializeValues();
	}

	public RequestUsageEntry(object[] value)
		: base(value)
	{
		InitializeWithObject(value);
	}

	[CLSCompliant(false)]
	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("Location", (object)Location);
		info.AddValue("Operation", (object)Operation);
		info.AddValue("RequestUrl", (object)RequestUrl);
		info.AddValue("StartTime", (object)StartTime);
		info.AddValue("EndTime", (object)EndTime);
		info.AddValue("Error", (object)Error);
		info.AddValue("ErrorType", (object)ErrorType);
		info.AddValue("ErrorCode", (object)ErrorCode);
	}

	private void InitializeWithObject(object[] value)
	{
		Location = (string)value[SPUsageEntry.CommonColumnCount];
		Operation = (string)value[SPUsageEntry.CommonColumnCount + 1];
		RequestUrl = (string)value[SPUsageEntry.CommonColumnCount + 2];
		StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 3];
		EndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 4];
		Error = (string)value[SPUsageEntry.CommonColumnCount + 5];
		ErrorType = (string)value[SPUsageEntry.CommonColumnCount + 6];
		ErrorCode = (string)value[SPUsageEntry.CommonColumnCount + 7];
	}

	private void InitializeValues()
	{
		Location = string.Empty;
		Operation = string.Empty;
		RequestUrl = string.Empty;
		StartTime = DateTime.MinValue;
		EndTime = DateTime.MinValue;
		Error = string.Empty;
		ErrorType = string.Empty;
		ErrorCode = string.Empty;
	}
}
