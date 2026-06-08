using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

public sealed class TenantFeedingStatus
{
	private readonly IFeedingManagerStorage storage;

	private readonly List<TenantFeedingProviderDetails> providerDetails = new List<TenantFeedingProviderDetails>();

	public Guid TenantId { get; private set; }

	public DateTime? LastUpdated { get; private set; }

	public DateTime? LastRefeedRequested { get; private set; }

	public DateTime? LastRefeedStarted { get; set; }

	public DateTime? LastMarkedAsDone { get; private set; }

	public int Size { get; private set; }

	public int DocumentsSucceeded { get; private set; }

	public int DocumentsFailed { get; private set; }

	public FeedingState State { get; set; }

	public int Priority { get; private set; }

	public IEnumerable<TenantFeedingProviderDetails> ProviderDetails => providerDetails;

	public TenantFeedingStatus(Guid tenantId, int priority, IFeedingManagerStorage storage, DateTime? lastUpdated, DateTime? lastRefeedRequested, DateTime? lastRefeedStarted, DateTime? lastMarkedAsDone, FeedingState state, int size, int documentsSucceeded, int documentsFailed)
	{
		TenantId = tenantId;
		this.storage = storage;
		Priority = priority;
		State = state;
		LastUpdated = lastUpdated;
		LastMarkedAsDone = lastMarkedAsDone;
		LastRefeedStarted = lastRefeedStarted;
		LastRefeedRequested = lastRefeedRequested;
		Size = size;
		DocumentsSucceeded = documentsSucceeded;
		DocumentsFailed = documentsFailed;
	}

	public void UpdateStatus(IEnumerable<FeedingProviderStatus> status)
	{
		bool flag = true;
		DateTime utcNow = DateTime.UtcNow;
		CleanStatus();
		foreach (FeedingProviderStatus item2 in status)
		{
			TenantFeedingProviderDetails item = new TenantFeedingProviderDetails(TenantId, item2.Id, item2.ProviderName, item2.FeedAttempts, item2.TotalDocuments, item2.SucceededDocuments, item2.FailedDocuments, utcNow, item2.IsDone);
			providerDetails.Add(item);
			DocumentsSucceeded += item2.SucceededDocuments;
			DocumentsFailed += item2.FailedDocuments;
			Size += item2.TotalDocuments;
			flag &= item2.IsDone;
			if (item2.FeedAttempts > 0)
			{
				State = FeedingState.InProgress;
			}
		}
		if (flag && (State == FeedingState.Initiated || State == FeedingState.InProgress))
		{
			State = FeedingState.Done;
			LastMarkedAsDone = utcNow;
		}
		LastUpdated = utcNow;
	}

	public void SetProviderDetails(IEnumerable<TenantFeedingProviderDetails> details)
	{
		CleanStatus();
		foreach (TenantFeedingProviderDetails detail in details)
		{
			providerDetails.Add(detail);
			DocumentsSucceeded += detail.DocumentsSucceeded;
			DocumentsFailed += detail.DocumentsFailed;
			Size += detail.Size;
		}
	}

	public void SaveChanges()
	{
		storage.Save(this);
	}

	private void CleanStatus()
	{
		providerDetails.Clear();
		DocumentsSucceeded = 0;
		DocumentsFailed = 0;
		Size = 0;
	}
}
