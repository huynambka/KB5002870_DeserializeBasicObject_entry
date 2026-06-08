using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class DLPClassificationResultLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SearchVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteCollectionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid DocumentUniqueId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DocumentFileExtension { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime DocumentCreatedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime DocumentLastModifiedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsClassified { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsProcessingAborted { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ProcessingTimeInMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ContentLength { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CharactersProcessed { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ResultCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClassificationResults { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SerializedData { get; private set; }

	public DLPClassificationResultLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SearchVersion", out var value))
		{
			SearchVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteCollectionId", out value) && value is Guid)
		{
			SiteCollectionId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("DocumentUniqueId", out value) && value is Guid)
		{
			DocumentUniqueId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("DocumentFileExtension", out value))
		{
			DocumentFileExtension = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DocumentCreatedTime", out value) && value is DateTime)
		{
			DocumentCreatedTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("DocumentLastModifiedTime", out value) && value is DateTime)
		{
			DocumentLastModifiedTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("IsClassified", out value) && value is bool)
		{
			IsClassified = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("IsProcessingAborted", out value) && value is bool)
		{
			IsProcessingAborted = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ProcessingTimeInMilliseconds", out value) && value is long)
		{
			ProcessingTimeInMilliseconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ContentLength", out value) && value is long)
		{
			ContentLength = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CharactersProcessed", out value) && value is long)
		{
			CharactersProcessed = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ResultCount", out value) && value is int)
		{
			ResultCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ClassificationResults", out value))
		{
			ClassificationResults = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SerializedData", out value))
		{
			SerializedData = value as string;
		}
	}
}
