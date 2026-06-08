using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BFF RID: 7167
	internal class SPUserTrackedItemSyncJobConfiguration
	{
		// Token: 0x170056EC RID: 22252
		// (get) Token: 0x06011CF9 RID: 72953 RVA: 0x006E3E94 File Offset: 0x006E2094
		// (set) Token: 0x06011CFA RID: 72954 RVA: 0x006E3E9C File Offset: 0x006E209C
		public int MinTimeInMinutesBetweenRuns
		{
			get
			{
				return this.minTimeInMinutesBetweenRuns;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", "MinTimeInMinutesBetweenRuns cannot be less than 1 minute.");
				}
				this.minTimeInMinutesBetweenRuns = value;
			}
		}

		// Token: 0x170056ED RID: 22253
		// (get) Token: 0x06011CFB RID: 72955 RVA: 0x006E3EB9 File Offset: 0x006E20B9
		// (set) Token: 0x06011CFC RID: 72956 RVA: 0x006E3EC1 File Offset: 0x006E20C1
		public int MaxTimeInMinutesBetweenRuns
		{
			get
			{
				return this.maxTimeInMinutesBetweenRuns;
			}
			set
			{
				if (value < 1440)
				{
					throw new ArgumentOutOfRangeException("value", "MaxTimeInMinutesBetweenRuns cannot be less than 1440 minutes.");
				}
				this.maxTimeInMinutesBetweenRuns = value;
			}
		}

		// Token: 0x170056EE RID: 22254
		// (get) Token: 0x06011CFD RID: 72957 RVA: 0x006E3EE2 File Offset: 0x006E20E2
		// (set) Token: 0x06011CFE RID: 72958 RVA: 0x006E3EEA File Offset: 0x006E20EA
		public int MaxRunPerWorkItem
		{
			get
			{
				return this.maxRunPerWorkItem;
			}
			set
			{
				this.maxRunPerWorkItem = value;
			}
		}

		// Token: 0x170056EF RID: 22255
		// (get) Token: 0x06011CFF RID: 72959 RVA: 0x006E3EF3 File Offset: 0x006E20F3
		// (set) Token: 0x06011D00 RID: 72960 RVA: 0x006E3EFB File Offset: 0x006E20FB
		public int InaccessibleReferenceTTLInMinutes
		{
			get
			{
				return this.inaccessibleReferenceTTLInMinutes;
			}
			set
			{
				this.inaccessibleReferenceTTLInMinutes = value;
			}
		}

		// Token: 0x06011D01 RID: 72961 RVA: 0x006E3F04 File Offset: 0x006E2104
		public static SPUserTrackedItemSyncJobConfiguration GetConfiguration()
		{
			return SPUserTrackedItemSyncJobConfiguration.GetConfiguration(SPFarm.Local.InitializationSettings);
		}

		// Token: 0x06011D02 RID: 72962 RVA: 0x006E3F18 File Offset: 0x006E2118
		internal static SPUserTrackedItemSyncJobConfiguration GetConfiguration(Dictionary<string, string> initializationSettings)
		{
			try
			{
				string text;
				if (initializationSettings.TryGetValue("_VTI_IR_SyncJobConfiguration", out text) && !string.IsNullOrWhiteSpace(text))
				{
					return SPUserTrackedItemSyncJobConfiguration.Deserialize(text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36284191U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot parse the configuration for tracked item sync job. Error: {0}", new object[] { ex });
			}
			return new SPUserTrackedItemSyncJobConfiguration();
		}

		// Token: 0x06011D03 RID: 72963 RVA: 0x006E3F84 File Offset: 0x006E2184
		internal static SPUserTrackedItemSyncJobConfiguration Deserialize(string text)
		{
			return JsonConvert.DeserializeObject<SPUserTrackedItemSyncJobConfiguration>(text);
		}

		// Token: 0x06011D04 RID: 72964 RVA: 0x006E3F8C File Offset: 0x006E218C
		internal string Searilize()
		{
			return JsonConvert.SerializeObject(this);
		}

		// Token: 0x0400BA78 RID: 47736
		private const string ConfigurationKey = "_VTI_IR_SyncJobConfiguration";

		// Token: 0x0400BA79 RID: 47737
		private int minTimeInMinutesBetweenRuns = 360;

		// Token: 0x0400BA7A RID: 47738
		private int maxTimeInMinutesBetweenRuns = 5760;

		// Token: 0x0400BA7B RID: 47739
		private int inaccessibleReferenceTTLInMinutes = 43200;

		// Token: 0x0400BA7C RID: 47740
		private int maxRunPerWorkItem = 10;

		// Token: 0x0400BA7D RID: 47741
		internal static readonly SPUserTrackedItemSyncJobConfiguration Default = new SPUserTrackedItemSyncJobConfiguration();
	}
}
