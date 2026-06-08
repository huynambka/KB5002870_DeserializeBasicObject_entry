using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
internal class SPHealthScoreThrottlingThresholds : SPAutoSerializingObject
{
	internal const int c_defaultBudgetedThrottlingThreshold = 7;

	internal const int c_defaultFullThrottlingThreshold = 8;

	internal const int c_defaultSyncVerificationFarmHealthScoreThreshold = 10;

	internal const int c_defaultSyncVerificationSqlCPUThreshold = 100;

	internal const int c_defaultSyncVerificationBackoffSeconds = 120;

	internal const int c_defaultSyncVerificationRetryTimesThreshold = 15;

	internal const int c_defaultFileThrottlingFarmHealthScoreThreshold = 10;

	internal const int c_defaultFileThrottlingSqlCPUThreshold = 100;

	internal const int c_defaultFileThrottlingBackoffSeconds = 120;

	internal const int c_defaultFileThrottlingRetryTimesThreshold = 15;

	[Persisted]
	private int m_budgetedThrottlingThreshold;

	[Persisted]
	private int m_fullThrottlingThreshold;

	[Persisted]
	private int m_syncVerificationFarmHealthScoreThreshold;

	[Persisted]
	private int m_syncVerificationSqlCPUThreshold;

	[Persisted]
	private int m_syncVerificationBackoffSeconds;

	[Persisted]
	private int m_syncVerificationRetryTimesThreshold;

	[Persisted]
	private int m_fileThrottlingFarmHealthScoreThreshold;

	[Persisted]
	private int m_fileThrottlingSqlCPUThreshold;

	[Persisted]
	private int m_fileThrottlingBackoffSeconds;

	[Persisted]
	private int m_fileThrottlingRetryTimesThreshold;

	[Persisted]
	private string m_fileThrottlingExtensions;

	private SPFileExtensionsCollection m_fileExtensionsCollection;

	private SPPersistedObject m_persistedObject;

	public int BudgetedThrottlingThreshold
	{
		get
		{
			return m_budgetedThrottlingThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_budgetedThrottlingThreshold = value;
		}
	}

	public int FullThrottlingThreshold
	{
		get
		{
			return m_fullThrottlingThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_fullThrottlingThreshold = value;
		}
	}

	public int SyncVerificationFarmScoreThreshold
	{
		get
		{
			return m_syncVerificationFarmHealthScoreThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_syncVerificationFarmHealthScoreThreshold = value;
		}
	}

	public int SyncVerificationSqlCPUThreshold
	{
		get
		{
			return m_syncVerificationSqlCPUThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_syncVerificationSqlCPUThreshold = value;
		}
	}

	public int SyncVerificationBackoffSeconds
	{
		get
		{
			return m_syncVerificationBackoffSeconds;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_syncVerificationBackoffSeconds = value;
		}
	}

	public int SyncVerificationRetryTimesThreshold
	{
		get
		{
			return m_syncVerificationRetryTimesThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_syncVerificationRetryTimesThreshold = value;
		}
	}

	public int FileThrottlingFarmScoreThreshold
	{
		get
		{
			return m_fileThrottlingFarmHealthScoreThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_fileThrottlingFarmHealthScoreThreshold = value;
		}
	}

	public int FileThrottlingSqlCPUThreshold
	{
		get
		{
			return m_fileThrottlingSqlCPUThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_fileThrottlingSqlCPUThreshold = value;
		}
	}

	public int FileThrottlingBackoffSeconds
	{
		get
		{
			return m_fileThrottlingBackoffSeconds;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_fileThrottlingBackoffSeconds = value;
		}
	}

	public int FileThrottlingRetryTimesThreshold
	{
		get
		{
			return m_fileThrottlingRetryTimesThreshold;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_fileThrottlingRetryTimesThreshold = value;
		}
	}

	public SPFileExtensionsCollection FileThrottlingExtensions
	{
		get
		{
			if (m_fileExtensionsCollection == null)
			{
				IList<string> fileExtensions = (string.IsNullOrEmpty(m_fileThrottlingExtensions) ? new List<string>() : new List<string>(m_fileThrottlingExtensions.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries)));
				m_fileExtensionsCollection = new SPFileExtensionsCollection(fileExtensions, writeRequireFarmAdmin: true);
			}
			return m_fileExtensionsCollection;
		}
	}

	public SPHealthScoreThrottlingThresholds()
	{
		Init();
	}

	private SPHealthScoreThrottlingThresholds(SPPersistedObject persistedObject, int budgetedThrottlingThreshold, int fullThrottlingThreshold)
	{
		m_persistedObject = persistedObject;
		m_budgetedThrottlingThreshold = budgetedThrottlingThreshold;
		m_fullThrottlingThreshold = fullThrottlingThreshold;
		Init();
	}

	private void Init()
	{
		m_budgetedThrottlingThreshold = 7;
		m_fullThrottlingThreshold = 8;
		m_syncVerificationFarmHealthScoreThreshold = 10;
		m_syncVerificationSqlCPUThreshold = 100;
		m_syncVerificationRetryTimesThreshold = 15;
		m_syncVerificationBackoffSeconds = 120;
		m_fileThrottlingFarmHealthScoreThreshold = 10;
		m_fileThrottlingSqlCPUThreshold = 100;
		m_fileThrottlingBackoffSeconds = 120;
		m_fileThrottlingRetryTimesThreshold = 15;
		m_fileThrottlingExtensions = string.Empty;
		m_fileExtensionsCollection = null;
	}

	protected override void OnDeserialization()
	{
		m_persistedObject = m_ContainingObject;
		base.OnDeserialization();
	}

	public static SPHealthScoreThrottlingThresholds GetDefault(SPPersistedObject persistedObject)
	{
		return new SPHealthScoreThrottlingThresholds(persistedObject, 7, 8);
	}

	private void AssertCurrentUserIsAdministrator()
	{
		if (!m_persistedObject.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	public HealthScoreThrottingState GetHealthScoreThrottingState(SPWebApplication webApp)
	{
		int healthScore = GetHealthScore(webApp);
		if (healthScore >= m_fullThrottlingThreshold)
		{
			ULS.SendTraceTag(20709450u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|GetHealthScore|FullThrottlingState: HealthScore = {0}.", healthScore.ToString());
			return HealthScoreThrottingState.FullThrottlingState;
		}
		if (healthScore >= m_budgetedThrottlingThreshold)
		{
			ULS.SendTraceTag(20709449u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|GetHealthScore|BudgetedThrottlingState: HealthScore = {0}.", healthScore.ToString());
			return HealthScoreThrottingState.BudgetedThrottlingState;
		}
		ULS.SendTraceTag(20709451u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|GetHealthScore|NoneThrottling: HealthScore = {0}.", healthScore.ToString());
		return HealthScoreThrottingState.NoneThrottlingState;
	}

	public int GetHealthScore(SPWebApplication webApp)
	{
		if (webApp != null)
		{
			SPPerformanceInspector inspector = SPPerformanceInspector.GetInspector(webApp);
			if (inspector != null)
			{
				return inspector.HealthScore;
			}
		}
		ULS.SendTraceTag(20709452u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SkySyncThrottling|SPHealthScoreThrottlingThresholds|GetHealthScore: Can't find WebApp or SPPerformanceInspector.");
		return 0;
	}

	internal void Update()
	{
		if (m_fileExtensionsCollection != null)
		{
			m_fileThrottlingExtensions = string.Join("|", m_fileExtensionsCollection);
		}
	}
}
