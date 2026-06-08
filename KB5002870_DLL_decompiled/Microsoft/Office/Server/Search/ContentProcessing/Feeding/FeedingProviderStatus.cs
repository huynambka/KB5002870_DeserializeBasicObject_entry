using System;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

public sealed class FeedingProviderStatus
{
	public bool IsDone { get; private set; }

	public DateTime StartTime { get; private set; }

	public Guid TenantId { get; private set; }

	public string ProviderName { get; private set; }

	public int Id { get; private set; }

	public int TotalDocuments { get; private set; }

	public int SucceededDocuments { get; private set; }

	public int FailedDocuments { get; private set; }

	public short FeedAttempts { get; private set; }

	public FeedingProviderStatus(IFeedingProvider provider, int totalDocuments, int succeededDocuments, int failedDocuments, Guid tenantId, DateTime startTime, short feedAttempts, bool isDone)
	{
		FeedAttempts = feedAttempts;
		StartTime = startTime;
		TenantId = tenantId;
		ProviderName = provider.Name;
		Id = provider.Id;
		TotalDocuments = totalDocuments;
		SucceededDocuments = succeededDocuments;
		FailedDocuments = failedDocuments;
		IsDone = isDone;
	}
}
