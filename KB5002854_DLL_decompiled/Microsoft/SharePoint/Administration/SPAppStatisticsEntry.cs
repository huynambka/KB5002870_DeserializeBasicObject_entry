using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPAppStatisticsEntry : SPUsageEntry, ISerializableUsageEntry
{
	public override Type ParentType => typeof(SPAppStatisticsProvider);

	public byte[] SubscriptionId { get; set; }

	public int TemplateId { get; set; }

	public string DatabaseId { get; set; }

	public byte PackageSource { get; set; }

	public string ServerId { get; set; }

	public Guid InstanceId { get; set; }

	public string Url { get; set; }

	public string ServerName { get; set; }

	public Guid WebId { get; set; }

	public DateTime LastAccessedDate { get; set; }

	public string StorageState { get; set; }

	public string Status { get; set; }

	public DateTime CreationTime { get; set; }

	public bool InError { get; set; }

	public Guid SiteId { get; set; }

	public string HostHeader { get; set; }

	public string AppTitle { get; set; }

	public SPAppStatisticsEntry()
	{
	}

	public SPAppStatisticsEntry(List<object> values)
	{
		Initialize(values);
	}

	public SPAppStatisticsEntry(object[] values)
		: base(values)
	{
		Initialize(values, SPUsageEntry.CommonColumnCount);
	}

	private void Initialize(IList<object> values)
	{
		Initialize(values, 0);
	}

	private void Initialize(IList<object> values, int index)
	{
		SubscriptionId = Cast<byte[]>(values, index);
		DatabaseId = Cast<string>(values, index + 1);
		InstanceId = Cast<Guid>(values, index + 2);
		ServerId = Cast<string>(values, index + 3);
		PackageSource = Cast<byte>(values, index + 4);
		TemplateId = Cast<int>(values, index + 5);
		Url = Cast<string>(values, index + 6);
		ServerName = Cast<string>(values, index + 7);
		WebId = Cast<Guid>(values, index + 8);
		LastAccessedDate = Cast(values, index + 9, SqlDateTime.MinValue.Value);
		StorageState = Cast<string>(values, index + 10);
		Status = Cast<string>(values, index + 11);
		CreationTime = Cast(values, index + 12, SqlDateTime.MinValue.Value);
		InError = Cast<bool>(values, index + 13);
		SiteId = Cast<Guid>(values, index + 14);
		HostHeader = Cast<string>(values, index + 15);
		AppTitle = Cast<string>(values, index + 16);
	}

	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SubscriptionId", SubscriptionId);
		info.AddValue("DatabaseId", DatabaseId);
		info.AddValue("InstanceId", InstanceId);
		info.AddValue("ServerId", ServerId);
		info.AddValue("PackageSource", PackageSource);
		info.AddValue("AppTemplateId", TemplateId);
		info.AddValue("Url", Url);
		info.AddValue("ServerName", ServerName);
		info.AddValue("WebId", WebId);
		info.AddValue("LastAccessedDate", LastAccessedDate);
		info.AddValue("StorageState", StorageState);
		info.AddValue("Status", Status);
		info.AddValue("CreationTime", CreationTime);
		info.AddValue("InError", InError);
		info.AddValue("SiteId", SiteId);
		info.AddValue("HostHeader", HostHeader);
		info.AddValue("AppTitle", AppTitle);
	}

	private static T Cast<T>(IList<object> list, int index)
	{
		return Cast(list, index, default(T));
	}

	private static T Cast<T>(IList<object> list, int index, T defaultValue)
	{
		object obj = list[index];
		if (obj == null || Convert.IsDBNull(obj))
		{
			return defaultValue;
		}
		return (T)obj;
	}
}
