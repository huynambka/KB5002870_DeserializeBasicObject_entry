namespace Microsoft.SharePoint.FileSync;

internal class SyncQueryResults : SyncRecordCollection
{
	private SiteQuota m_sq;

	public static SyncQueryResults ResyncNeeded
	{
		get
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			syncQueryResults.SyncStatus = SyncStatus.ResyncNeeded;
			return syncQueryResults;
		}
	}

	internal SiteQuota SiteQuota
	{
		get
		{
			return m_sq;
		}
		set
		{
			ThrowIfReadOnly();
			m_sq = value;
		}
	}

	internal QuotaState QuotaState
	{
		get
		{
			if (m_sq != null)
			{
				return m_sq.QuotaState;
			}
			return QuotaState.NotSet;
		}
	}

	public SyncStatus SyncStatus { get; set; }

	internal ResyncNeededType ResyncNeededType { get; set; }

	internal SyncRestrictedFeatures SyncRestrictions { get; set; }

	internal string ResyncReason { get; set; }

	internal IrmState IrmState { get; set; }
}
