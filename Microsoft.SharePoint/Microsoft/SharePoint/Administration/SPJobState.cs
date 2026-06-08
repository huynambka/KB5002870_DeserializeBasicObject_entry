using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000923 RID: 2339
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPJobState
	{
		// Token: 0x06006106 RID: 24838 RVA: 0x002DD9B8 File Offset: 0x002DBBB8
		internal SPJobState(Guid jobId, Guid targetInstanceId)
		{
			this.m_jobId = jobId;
			this.m_targetInstanceId = targetInstanceId;
			this.LoadState();
		}

		// Token: 0x17001B5A RID: 7002
		// (get) Token: 0x06006107 RID: 24839 RVA: 0x002DD9DF File Offset: 0x002DBBDF
		public bool ShouldStop
		{
			get
			{
				return this.m_shouldStop;
			}
		}

		// Token: 0x17001B5B RID: 7003
		// (get) Token: 0x06006108 RID: 24840 RVA: 0x002DD9E7 File Offset: 0x002DBBE7
		// (set) Token: 0x06006109 RID: 24841 RVA: 0x002DD9F0 File Offset: 0x002DBBF0
		internal bool IsExecuting
		{
			get
			{
				return this.m_isExecuting;
			}
			set
			{
				lock (this.m_lock)
				{
					if (!this.m_isExecuting && value && this.m_resumeOnCompletion)
					{
						this.m_resumeOnCompletion = false;
					}
					this.m_isExecuting = value;
				}
			}
		}

		// Token: 0x17001B5C RID: 7004
		// (get) Token: 0x0600610A RID: 24842 RVA: 0x002DDA4C File Offset: 0x002DBC4C
		internal bool ResumeOnCompletion
		{
			get
			{
				return this.m_resumeOnCompletion;
			}
		}

		// Token: 0x17001B5D RID: 7005
		// (get) Token: 0x0600610B RID: 24843 RVA: 0x002DDA54 File Offset: 0x002DBC54
		internal Guid JobId
		{
			get
			{
				return this.m_jobId;
			}
		}

		// Token: 0x17001B5E RID: 7006
		// (get) Token: 0x0600610C RID: 24844 RVA: 0x002DDA5C File Offset: 0x002DBC5C
		internal Guid TargetInstanceId
		{
			get
			{
				return this.m_targetInstanceId;
			}
		}

		// Token: 0x0600610D RID: 24845 RVA: 0x002DDA64 File Offset: 0x002DBC64
		internal void Pause()
		{
			lock (this.m_lock)
			{
				this.m_resumeOnCompletion = false;
				this.m_shouldStop = true;
				if (this.IsExecuting)
				{
					if (!SPKillSwitch.IsActivated(SPJobState.s_POP_TimerService_doNotPauseJobsKillSwitch, "4/12/2017", "doNotPauseJobs"))
					{
						if (SPJobStateManager.ShouldRunJobWhenBusy(this.m_jobId))
						{
							ULS.SendTraceTag(22570715U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "The following Pausable Timer Job will Not be Paused: JobId: {0}, TargetInstanceId {1}", new object[]
							{
								this.m_jobId.ToString(),
								this.m_targetInstanceId.ToString()
							});
							return;
						}
						SPTimerStore.UpdateRunningJobStatus(this.m_jobId, 6, 1);
						ULS.SendTraceTag(846035508U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Attempting to update the job status to Pausing. JobId: {0}, TargetInstanceId {1}", new object[]
						{
							this.m_jobId.ToString(),
							this.m_targetInstanceId.ToString()
						});
					}
					else
					{
						SPTimerStore.UpdateRunningJobStatus(this.m_jobId, 6, 1);
						ULS.SendTraceTag(22616142U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Attempting to update the job status to Pausing. JobId: {0}, TargetInstanceId {1}", new object[]
						{
							this.m_jobId.ToString(),
							this.m_targetInstanceId.ToString()
						});
					}
				}
				ULS.SendTraceTag(846035513U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Pausing timer job. JobId: {0}, TargetInstanceId {1}", new object[]
				{
					this.m_jobId.ToString(),
					this.m_targetInstanceId.ToString()
				});
			}
		}

		// Token: 0x0600610E RID: 24846 RVA: 0x002DDC2C File Offset: 0x002DBE2C
		internal void AllowResume()
		{
			lock (this.m_lock)
			{
				if (this.m_shouldStop)
				{
					if (this.IsExecuting)
					{
						ULS.SendTraceTag(846035564U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "A timer job is in the pausing state and will be resumed upon completion. JobId: {0}, TargetInstanceId {1}", new object[]
						{
							this.m_jobId.ToString(),
							this.m_targetInstanceId.ToString()
						});
						this.m_resumeOnCompletion = true;
					}
					else
					{
						this.m_shouldStop = false;
					}
				}
			}
		}

		// Token: 0x17001B5F RID: 7007
		public object this[string key]
		{
			get
			{
				return this.m_properties[key];
			}
			set
			{
				lock (this.m_properties.SyncRoot)
				{
					this.m_properties[key] = value;
				}
			}
		}

		// Token: 0x06006111 RID: 24849 RVA: 0x002DDD2C File Offset: 0x002DBF2C
		public void Remove(string key)
		{
			lock (this.m_properties.SyncRoot)
			{
				this.m_properties.Remove(key);
			}
		}

		// Token: 0x06006112 RID: 24850 RVA: 0x002DDD78 File Offset: 0x002DBF78
		public void Clear()
		{
			lock (this.m_properties.SyncRoot)
			{
				this.m_properties.Clear();
			}
		}

		// Token: 0x06006113 RID: 24851 RVA: 0x002DDDC4 File Offset: 0x002DBFC4
		public void SetProperties(Dictionary<string, object> properties)
		{
			lock (this.m_properties.SyncRoot)
			{
				foreach (KeyValuePair<string, object> keyValuePair in properties)
				{
					this.m_properties[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x06006114 RID: 24852 RVA: 0x002DDE54 File Offset: 0x002DC054
		internal void SaveState()
		{
			lock (this.m_properties.SyncRoot)
			{
				if (this.m_properties.Count == 0)
				{
					SPTimerStore.UpdateTargetInstanceState(this.m_jobId, this.m_targetInstanceId, null);
				}
				else
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						try
						{
							binaryFormatter.Serialize(memoryStream, this.m_properties);
							SPTimerStore.UpdateTargetInstanceState(this.m_jobId, this.m_targetInstanceId, memoryStream.GetBuffer());
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(846035565U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to save paused job state. JobId: {0}, TargetInstanceId {1}, Exception: {2}", new object[]
							{
								this.m_jobId.ToString(),
								this.m_targetInstanceId.ToString(),
								ex.ToString()
							});
							throw;
						}
					}
				}
			}
		}

		// Token: 0x06006115 RID: 24853 RVA: 0x002DDF68 File Offset: 0x002DC168
		private void LoadState()
		{
			byte[] targetInstanceState = SPTimerStore.GetTargetInstanceState(this.m_jobId, this.m_targetInstanceId);
			if (targetInstanceState != null)
			{
				using (MemoryStream memoryStream = new MemoryStream(targetInstanceState))
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<Hashtable>("Hashtable Deserialization", null);
					try
					{
						if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(memoryStream, new Type[] { typeof(Hashtable) }, false, null, "LoadState"))
						{
							ULS.SendTraceTag(594605474U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "SPJobState: Unsafe type found in target instance state. JobId: {0}, TargetInstanceId {1}", new object[]
							{
								this.m_jobId.ToString(),
								this.m_targetInstanceId.ToString()
							});
							throw new InvalidOperationException();
						}
						this.m_properties = (Hashtable)binaryFormatter.Deserialize(memoryStream);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(846082097U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to load paused job state. JobId: {0}, TargetInstanceId {1}, Exception: {2}", new object[]
						{
							this.m_jobId.ToString(),
							this.m_targetInstanceId.ToString(),
							ex.ToString()
						});
						this.m_properties = null;
					}
				}
			}
			if (this.m_properties == null)
			{
				this.m_properties = new Hashtable();
			}
		}

		// Token: 0x04003A1B RID: 14875
		private static readonly Guid s_POP_TimerService_doNotPauseJobsKillSwitch = new Guid("9CB2FFF7-07E0-4786-AF0E-7D8E8D82D4EE");

		// Token: 0x04003A1C RID: 14876
		private Hashtable m_properties;

		// Token: 0x04003A1D RID: 14877
		private bool m_shouldStop;

		// Token: 0x04003A1E RID: 14878
		private bool m_isExecuting;

		// Token: 0x04003A1F RID: 14879
		private bool m_resumeOnCompletion;

		// Token: 0x04003A20 RID: 14880
		private Guid m_jobId;

		// Token: 0x04003A21 RID: 14881
		private Guid m_targetInstanceId;

		// Token: 0x04003A22 RID: 14882
		private object m_lock = new object();
	}
}
