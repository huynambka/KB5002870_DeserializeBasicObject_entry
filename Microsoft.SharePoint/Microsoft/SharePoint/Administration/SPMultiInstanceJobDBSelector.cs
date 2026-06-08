using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ABC RID: 2748
	internal class SPMultiInstanceJobDBSelector<T> where T : SPJobDefinition, new()
	{
		// Token: 0x06007483 RID: 29827 RVA: 0x00359C6C File Offset: 0x00357E6C
		internal SPMultiInstanceJobDBSelector(T job, string defaultJobName, string jobCountOverridePropertyName, int maxJobCount)
		{
			if (job == null)
			{
				throw new ArgumentNullException("job");
			}
			if (string.IsNullOrEmpty(defaultJobName))
			{
				throw new ArgumentNullException("defaultJobName");
			}
			this.m_job = job;
			this.m_defaultJobName = defaultJobName;
			this.m_jobCountOverridePropertyName = jobCountOverridePropertyName;
			this.m_maxJobCount = maxJobCount;
		}

		// Token: 0x06007484 RID: 29828 RVA: 0x00359CD0 File Offset: 0x00357ED0
		internal static IEnumerable<string> GetJobNames(string defaultJobName, int count)
		{
			if (string.IsNullOrEmpty(defaultJobName))
			{
				throw new ArgumentNullException("defaultJobName");
			}
			List<string> list = new List<string>(count);
			for (int i = 0; i < count; i++)
			{
				list.Add(defaultJobName + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture)));
			}
			return list;
		}

		// Token: 0x06007485 RID: 29829 RVA: 0x00359D28 File Offset: 0x00357F28
		internal bool CanExecute(SPContentDatabase db)
		{
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			bool flag;
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableMultipleAntivirusJobInstances))
			{
				byte[] array = db.Id.ToByteArray();
				int num = BitConverter.ToInt32(array, 12);
				flag = this.JobIndex == Math.Abs(num % this.JobCount);
			}
			else
			{
				flag = string.Equals(this.m_job.Name, this.m_defaultJobName);
			}
			ULS.SendTraceTag(8192666U, ULSCat.msoulscat_WSS_Files, (flag || SPFarm.CheckFlag(ServerDebugFlags.EnableAVScanProgressVerboseLogs)) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "CanExecute - [Database={0}][DBId={1}][JobName={2}][shouldExecuteOnDatabase={3}]", new object[]
			{
				db.Name,
				db.Id,
				this.m_job.Name,
				flag
			});
			return flag;
		}

		// Token: 0x170021BC RID: 8636
		// (get) Token: 0x06007486 RID: 29830 RVA: 0x00359E10 File Offset: 0x00358010
		internal bool CanEnableJob
		{
			get
			{
				return this.JobIndex < this.JobCount;
			}
		}

		// Token: 0x170021BD RID: 8637
		// (get) Token: 0x06007487 RID: 29831 RVA: 0x00359E20 File Offset: 0x00358020
		private int JobIndex
		{
			get
			{
				int num = 0;
				string name = this.m_job.Name;
				if (name != null && name.Length > this.m_defaultJobName.Length && name.StartsWith(this.m_defaultJobName, StringComparison.OrdinalIgnoreCase))
				{
					string text = name.Substring(this.m_defaultJobName.Length);
					if (!int.TryParse(text, out num))
					{
						num = 0;
					}
				}
				return num;
			}
		}

		// Token: 0x170021BE RID: 8638
		// (get) Token: 0x06007488 RID: 29832 RVA: 0x00359E88 File Offset: 0x00358088
		private int JobCount
		{
			get
			{
				if (this.m_jobCount == -1)
				{
					int num = this.m_maxJobCount;
					if (!string.IsNullOrEmpty(this.m_jobCountOverridePropertyName) && SPFarm.Local.InitializationSettings.ContainsKey(this.m_jobCountOverridePropertyName))
					{
						int num2 = SPFarm.Local.InitializationSettings.GetValueOrDefault<int>(this.m_jobCountOverridePropertyName, 1);
						if (num2 > num || num2 <= 0)
						{
							ULS.SendTraceTag(8192667U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "JobCount - Override Count is above existing number of jobs. Falling back to existing number of jobs - JobType - [{0}]", new object[] { typeof(T).ToString() });
							num2 = num;
						}
						num = num2;
					}
					this.m_jobCount = num;
				}
				return this.m_jobCount;
			}
		}

		// Token: 0x170021BF RID: 8639
		// (get) Token: 0x06007489 RID: 29833 RVA: 0x00359F2C File Offset: 0x0035812C
		private SPJobDefinitionCollection JobDefinitions
		{
			get
			{
				if (this.m_job.WebApplication != null)
				{
					return this.m_job.WebApplication.JobDefinitions;
				}
				throw new NotImplementedException("Unsupported for service based jobdefinitions");
			}
		}

		// Token: 0x0400434C RID: 17228
		private string m_defaultJobName;

		// Token: 0x0400434D RID: 17229
		private string m_jobCountOverridePropertyName;

		// Token: 0x0400434E RID: 17230
		private int m_jobCount = -1;

		// Token: 0x0400434F RID: 17231
		private T m_job;

		// Token: 0x04004350 RID: 17232
		private int m_maxJobCount;
	}
}
