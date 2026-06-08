using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ABPendingDrainsByTypeStats : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DBName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Classification { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BlobCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long BlobSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DeadBlobCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DeadBlobSize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsAzure { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SizeReservedMB { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SizeUsedMB { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DeletedSiteCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SiteCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int UsedPagesMB { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime OldestDeletedBlob { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime OldestDeadBlob { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long EventCacheRowCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SqlServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AzureEdition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AzureServiceObjective { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AzureElasticPoolName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int AzureElasticPoolDTUs { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int AzureDBMaxDTUs { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int AzureAuditEnabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TotalPagesMB { get; private set; }

	public ABPendingDrainsByTypeStats(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DBName", out var value))
		{
			DBName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Classification", out value))
		{
			Classification = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BlobCount", out value) && value is int)
		{
			BlobCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("BlobSize", out value) && value is long)
		{
			BlobSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DeadBlobCount", out value) && value is int)
		{
			DeadBlobCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DeadBlobSize", out value) && value is long)
		{
			DeadBlobSize = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("IsAzure", out value) && value is bool)
		{
			IsAzure = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SizeReservedMB", out value) && value is int)
		{
			SizeReservedMB = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SizeUsedMB", out value) && value is int)
		{
			SizeUsedMB = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DeletedSiteCount", out value) && value is int)
		{
			DeletedSiteCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteCount", out value) && value is int)
		{
			SiteCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("UsedPagesMB", out value) && value is int)
		{
			UsedPagesMB = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("OldestDeletedBlob", out value) && value is DateTime)
		{
			OldestDeletedBlob = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("OldestDeadBlob", out value) && value is DateTime)
		{
			OldestDeadBlob = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("EventCacheRowCount", out value) && value is long)
		{
			EventCacheRowCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SqlServerName", out value))
		{
			SqlServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AzureEdition", out value))
		{
			AzureEdition = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AzureServiceObjective", out value))
		{
			AzureServiceObjective = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AzureElasticPoolName", out value))
		{
			AzureElasticPoolName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AzureElasticPoolDTUs", out value) && value is int)
		{
			AzureElasticPoolDTUs = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("AzureDBMaxDTUs", out value) && value is int)
		{
			AzureDBMaxDTUs = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("AzureAuditEnabled", out value) && value is int)
		{
			AzureAuditEnabled = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalPagesMB", out value) && value is int)
		{
			TotalPagesMB = (int)value;
		}
	}
}
