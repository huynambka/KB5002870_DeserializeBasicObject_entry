using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A26 RID: 2598
	[Serializable]
	internal class SPHealthScoreThrottlingThresholds : SPAutoSerializingObject
	{
		// Token: 0x06006CA7 RID: 27815 RVA: 0x0032F2D0 File Offset: 0x0032D4D0
		public SPHealthScoreThrottlingThresholds()
		{
			this.Init();
		}

		// Token: 0x06006CA8 RID: 27816 RVA: 0x0032F2DE File Offset: 0x0032D4DE
		private SPHealthScoreThrottlingThresholds(SPPersistedObject persistedObject, int budgetedThrottlingThreshold, int fullThrottlingThreshold)
		{
			this.m_persistedObject = persistedObject;
			this.m_budgetedThrottlingThreshold = budgetedThrottlingThreshold;
			this.m_fullThrottlingThreshold = fullThrottlingThreshold;
			this.Init();
		}

		// Token: 0x06006CA9 RID: 27817 RVA: 0x0032F304 File Offset: 0x0032D504
		private void Init()
		{
			this.m_budgetedThrottlingThreshold = 7;
			this.m_fullThrottlingThreshold = 8;
			this.m_syncVerificationFarmHealthScoreThreshold = 10;
			this.m_syncVerificationSqlCPUThreshold = 100;
			this.m_syncVerificationRetryTimesThreshold = 15;
			this.m_syncVerificationBackoffSeconds = 120;
			this.m_fileThrottlingFarmHealthScoreThreshold = 10;
			this.m_fileThrottlingSqlCPUThreshold = 100;
			this.m_fileThrottlingBackoffSeconds = 120;
			this.m_fileThrottlingRetryTimesThreshold = 15;
			this.m_fileThrottlingExtensions = string.Empty;
			this.m_fileExtensionsCollection = null;
		}

		// Token: 0x06006CAA RID: 27818 RVA: 0x0032F371 File Offset: 0x0032D571
		protected override void OnDeserialization()
		{
			this.m_persistedObject = this.m_ContainingObject;
			base.OnDeserialization();
		}

		// Token: 0x17001ECE RID: 7886
		// (get) Token: 0x06006CAB RID: 27819 RVA: 0x0032F385 File Offset: 0x0032D585
		// (set) Token: 0x06006CAC RID: 27820 RVA: 0x0032F38D File Offset: 0x0032D58D
		public int BudgetedThrottlingThreshold
		{
			get
			{
				return this.m_budgetedThrottlingThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_budgetedThrottlingThreshold = value;
			}
		}

		// Token: 0x17001ECF RID: 7887
		// (get) Token: 0x06006CAD RID: 27821 RVA: 0x0032F39C File Offset: 0x0032D59C
		// (set) Token: 0x06006CAE RID: 27822 RVA: 0x0032F3A4 File Offset: 0x0032D5A4
		public int FullThrottlingThreshold
		{
			get
			{
				return this.m_fullThrottlingThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_fullThrottlingThreshold = value;
			}
		}

		// Token: 0x17001ED0 RID: 7888
		// (get) Token: 0x06006CAF RID: 27823 RVA: 0x0032F3B3 File Offset: 0x0032D5B3
		// (set) Token: 0x06006CB0 RID: 27824 RVA: 0x0032F3BB File Offset: 0x0032D5BB
		public int SyncVerificationFarmScoreThreshold
		{
			get
			{
				return this.m_syncVerificationFarmHealthScoreThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_syncVerificationFarmHealthScoreThreshold = value;
			}
		}

		// Token: 0x17001ED1 RID: 7889
		// (get) Token: 0x06006CB1 RID: 27825 RVA: 0x0032F3CA File Offset: 0x0032D5CA
		// (set) Token: 0x06006CB2 RID: 27826 RVA: 0x0032F3D2 File Offset: 0x0032D5D2
		public int SyncVerificationSqlCPUThreshold
		{
			get
			{
				return this.m_syncVerificationSqlCPUThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_syncVerificationSqlCPUThreshold = value;
			}
		}

		// Token: 0x17001ED2 RID: 7890
		// (get) Token: 0x06006CB3 RID: 27827 RVA: 0x0032F3E1 File Offset: 0x0032D5E1
		// (set) Token: 0x06006CB4 RID: 27828 RVA: 0x0032F3E9 File Offset: 0x0032D5E9
		public int SyncVerificationBackoffSeconds
		{
			get
			{
				return this.m_syncVerificationBackoffSeconds;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_syncVerificationBackoffSeconds = value;
			}
		}

		// Token: 0x17001ED3 RID: 7891
		// (get) Token: 0x06006CB5 RID: 27829 RVA: 0x0032F3F8 File Offset: 0x0032D5F8
		// (set) Token: 0x06006CB6 RID: 27830 RVA: 0x0032F400 File Offset: 0x0032D600
		public int SyncVerificationRetryTimesThreshold
		{
			get
			{
				return this.m_syncVerificationRetryTimesThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_syncVerificationRetryTimesThreshold = value;
			}
		}

		// Token: 0x17001ED4 RID: 7892
		// (get) Token: 0x06006CB7 RID: 27831 RVA: 0x0032F40F File Offset: 0x0032D60F
		// (set) Token: 0x06006CB8 RID: 27832 RVA: 0x0032F417 File Offset: 0x0032D617
		public int FileThrottlingFarmScoreThreshold
		{
			get
			{
				return this.m_fileThrottlingFarmHealthScoreThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_fileThrottlingFarmHealthScoreThreshold = value;
			}
		}

		// Token: 0x17001ED5 RID: 7893
		// (get) Token: 0x06006CB9 RID: 27833 RVA: 0x0032F426 File Offset: 0x0032D626
		// (set) Token: 0x06006CBA RID: 27834 RVA: 0x0032F42E File Offset: 0x0032D62E
		public int FileThrottlingSqlCPUThreshold
		{
			get
			{
				return this.m_fileThrottlingSqlCPUThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_fileThrottlingSqlCPUThreshold = value;
			}
		}

		// Token: 0x17001ED6 RID: 7894
		// (get) Token: 0x06006CBB RID: 27835 RVA: 0x0032F43D File Offset: 0x0032D63D
		// (set) Token: 0x06006CBC RID: 27836 RVA: 0x0032F445 File Offset: 0x0032D645
		public int FileThrottlingBackoffSeconds
		{
			get
			{
				return this.m_fileThrottlingBackoffSeconds;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_fileThrottlingBackoffSeconds = value;
			}
		}

		// Token: 0x17001ED7 RID: 7895
		// (get) Token: 0x06006CBD RID: 27837 RVA: 0x0032F454 File Offset: 0x0032D654
		// (set) Token: 0x06006CBE RID: 27838 RVA: 0x0032F45C File Offset: 0x0032D65C
		public int FileThrottlingRetryTimesThreshold
		{
			get
			{
				return this.m_fileThrottlingRetryTimesThreshold;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_fileThrottlingRetryTimesThreshold = value;
			}
		}

		// Token: 0x17001ED8 RID: 7896
		// (get) Token: 0x06006CBF RID: 27839 RVA: 0x0032F46C File Offset: 0x0032D66C
		public SPFileExtensionsCollection FileThrottlingExtensions
		{
			get
			{
				if (this.m_fileExtensionsCollection == null)
				{
					IList<string> list = (string.IsNullOrEmpty(this.m_fileThrottlingExtensions) ? new List<string>() : new List<string>(this.m_fileThrottlingExtensions.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries)));
					this.m_fileExtensionsCollection = new SPFileExtensionsCollection(list, true);
				}
				return this.m_fileExtensionsCollection;
			}
		}

		// Token: 0x06006CC0 RID: 27840 RVA: 0x0032F4C7 File Offset: 0x0032D6C7
		public static SPHealthScoreThrottlingThresholds GetDefault(SPPersistedObject persistedObject)
		{
			return new SPHealthScoreThrottlingThresholds(persistedObject, 7, 8);
		}

		// Token: 0x06006CC1 RID: 27841 RVA: 0x0032F4D1 File Offset: 0x0032D6D1
		private void AssertCurrentUserIsAdministrator()
		{
			if (!this.m_persistedObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06006CC2 RID: 27842 RVA: 0x0032F4FC File Offset: 0x0032D6FC
		public HealthScoreThrottingState GetHealthScoreThrottingState(SPWebApplication webApp)
		{
			int healthScore = this.GetHealthScore(webApp);
			if (healthScore >= this.m_fullThrottlingThreshold)
			{
				ULS.SendTraceTag(20709450U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|GetHealthScore|FullThrottlingState: HealthScore = {0}.", new object[] { healthScore.ToString() });
				return HealthScoreThrottingState.FullThrottlingState;
			}
			if (healthScore >= this.m_budgetedThrottlingThreshold)
			{
				ULS.SendTraceTag(20709449U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|GetHealthScore|BudgetedThrottlingState: HealthScore = {0}.", new object[] { healthScore.ToString() });
				return HealthScoreThrottingState.BudgetedThrottlingState;
			}
			ULS.SendTraceTag(20709451U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SkySyncThrottling|GetHealthScore|NoneThrottling: HealthScore = {0}.", new object[] { healthScore.ToString() });
			return HealthScoreThrottingState.NoneThrottlingState;
		}

		// Token: 0x06006CC3 RID: 27843 RVA: 0x0032F5A0 File Offset: 0x0032D7A0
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
			ULS.SendTraceTag(20709452U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SkySyncThrottling|SPHealthScoreThrottlingThresholds|GetHealthScore: Can't find WebApp or SPPerformanceInspector.");
			return 0;
		}

		// Token: 0x06006CC4 RID: 27844 RVA: 0x0032F5DE File Offset: 0x0032D7DE
		internal void Update()
		{
			if (this.m_fileExtensionsCollection != null)
			{
				this.m_fileThrottlingExtensions = string.Join("|", this.m_fileExtensionsCollection);
			}
		}

		// Token: 0x04003FBB RID: 16315
		internal const int c_defaultBudgetedThrottlingThreshold = 7;

		// Token: 0x04003FBC RID: 16316
		internal const int c_defaultFullThrottlingThreshold = 8;

		// Token: 0x04003FBD RID: 16317
		internal const int c_defaultSyncVerificationFarmHealthScoreThreshold = 10;

		// Token: 0x04003FBE RID: 16318
		internal const int c_defaultSyncVerificationSqlCPUThreshold = 100;

		// Token: 0x04003FBF RID: 16319
		internal const int c_defaultSyncVerificationBackoffSeconds = 120;

		// Token: 0x04003FC0 RID: 16320
		internal const int c_defaultSyncVerificationRetryTimesThreshold = 15;

		// Token: 0x04003FC1 RID: 16321
		internal const int c_defaultFileThrottlingFarmHealthScoreThreshold = 10;

		// Token: 0x04003FC2 RID: 16322
		internal const int c_defaultFileThrottlingSqlCPUThreshold = 100;

		// Token: 0x04003FC3 RID: 16323
		internal const int c_defaultFileThrottlingBackoffSeconds = 120;

		// Token: 0x04003FC4 RID: 16324
		internal const int c_defaultFileThrottlingRetryTimesThreshold = 15;

		// Token: 0x04003FC5 RID: 16325
		[Persisted]
		private int m_budgetedThrottlingThreshold;

		// Token: 0x04003FC6 RID: 16326
		[Persisted]
		private int m_fullThrottlingThreshold;

		// Token: 0x04003FC7 RID: 16327
		[Persisted]
		private int m_syncVerificationFarmHealthScoreThreshold;

		// Token: 0x04003FC8 RID: 16328
		[Persisted]
		private int m_syncVerificationSqlCPUThreshold;

		// Token: 0x04003FC9 RID: 16329
		[Persisted]
		private int m_syncVerificationBackoffSeconds;

		// Token: 0x04003FCA RID: 16330
		[Persisted]
		private int m_syncVerificationRetryTimesThreshold;

		// Token: 0x04003FCB RID: 16331
		[Persisted]
		private int m_fileThrottlingFarmHealthScoreThreshold;

		// Token: 0x04003FCC RID: 16332
		[Persisted]
		private int m_fileThrottlingSqlCPUThreshold;

		// Token: 0x04003FCD RID: 16333
		[Persisted]
		private int m_fileThrottlingBackoffSeconds;

		// Token: 0x04003FCE RID: 16334
		[Persisted]
		private int m_fileThrottlingRetryTimesThreshold;

		// Token: 0x04003FCF RID: 16335
		[Persisted]
		private string m_fileThrottlingExtensions;

		// Token: 0x04003FD0 RID: 16336
		private SPFileExtensionsCollection m_fileExtensionsCollection;

		// Token: 0x04003FD1 RID: 16337
		private SPPersistedObject m_persistedObject;
	}
}
