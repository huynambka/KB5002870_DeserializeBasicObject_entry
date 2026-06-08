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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPJobState
{
	private static readonly Guid s_POP_TimerService_doNotPauseJobsKillSwitch = new Guid("9CB2FFF7-07E0-4786-AF0E-7D8E8D82D4EE");

	private Hashtable m_properties;

	private bool m_shouldStop;

	private bool m_isExecuting;

	private bool m_resumeOnCompletion;

	private Guid m_jobId;

	private Guid m_targetInstanceId;

	private object m_lock = new object();

	public bool ShouldStop => m_shouldStop;

	internal bool IsExecuting
	{
		get
		{
			return m_isExecuting;
		}
		set
		{
			lock (m_lock)
			{
				if (!m_isExecuting && value && m_resumeOnCompletion)
				{
					m_resumeOnCompletion = false;
				}
				m_isExecuting = value;
			}
		}
	}

	internal bool ResumeOnCompletion => m_resumeOnCompletion;

	internal Guid JobId => m_jobId;

	internal Guid TargetInstanceId => m_targetInstanceId;

	public object this[string key]
	{
		get
		{
			return m_properties[key];
		}
		set
		{
			lock (m_properties.SyncRoot)
			{
				m_properties[key] = value;
			}
		}
	}

	internal SPJobState(Guid jobId, Guid targetInstanceId)
	{
		m_jobId = jobId;
		m_targetInstanceId = targetInstanceId;
		LoadState();
	}

	internal void Pause()
	{
		lock (m_lock)
		{
			m_resumeOnCompletion = false;
			m_shouldStop = true;
			if (IsExecuting)
			{
				if (!SPKillSwitch.IsActivated(s_POP_TimerService_doNotPauseJobsKillSwitch, "4/12/2017", "doNotPauseJobs"))
				{
					if (SPJobStateManager.ShouldRunJobWhenBusy(m_jobId))
					{
						ULS.SendTraceTag(22570715u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "The following Pausable Timer Job will Not be Paused: JobId: {0}, TargetInstanceId {1}", m_jobId.ToString(), m_targetInstanceId.ToString());
						return;
					}
					SPTimerStore.UpdateRunningJobStatus(m_jobId, 6, 1);
					ULS.SendTraceTag(846035508u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Attempting to update the job status to Pausing. JobId: {0}, TargetInstanceId {1}", m_jobId.ToString(), m_targetInstanceId.ToString());
				}
				else
				{
					SPTimerStore.UpdateRunningJobStatus(m_jobId, 6, 1);
					ULS.SendTraceTag(22616142u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Attempting to update the job status to Pausing. JobId: {0}, TargetInstanceId {1}", m_jobId.ToString(), m_targetInstanceId.ToString());
				}
			}
			ULS.SendTraceTag(846035513u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Pausing timer job. JobId: {0}, TargetInstanceId {1}", m_jobId.ToString(), m_targetInstanceId.ToString());
		}
	}

	internal void AllowResume()
	{
		lock (m_lock)
		{
			if (m_shouldStop)
			{
				if (IsExecuting)
				{
					ULS.SendTraceTag(846035564u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "A timer job is in the pausing state and will be resumed upon completion. JobId: {0}, TargetInstanceId {1}", m_jobId.ToString(), m_targetInstanceId.ToString());
					m_resumeOnCompletion = true;
				}
				else
				{
					m_shouldStop = false;
				}
			}
		}
	}

	public void Remove(string key)
	{
		lock (m_properties.SyncRoot)
		{
			m_properties.Remove(key);
		}
	}

	public void Clear()
	{
		lock (m_properties.SyncRoot)
		{
			m_properties.Clear();
		}
	}

	public void SetProperties(Dictionary<string, object> properties)
	{
		lock (m_properties.SyncRoot)
		{
			foreach (KeyValuePair<string, object> property in properties)
			{
				m_properties[property.Key] = property.Value;
			}
		}
	}

	internal void SaveState()
	{
		lock (m_properties.SyncRoot)
		{
			if (m_properties.Count == 0)
			{
				SPTimerStore.UpdateTargetInstanceState(m_jobId, m_targetInstanceId, null);
				return;
			}
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			try
			{
				binaryFormatter.Serialize(memoryStream, m_properties);
				SPTimerStore.UpdateTargetInstanceState(m_jobId, m_targetInstanceId, memoryStream.GetBuffer());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846035565u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to save paused job state. JobId: {0}, TargetInstanceId {1}, Exception: {2}", m_jobId.ToString(), m_targetInstanceId.ToString(), ex.ToString());
				throw;
			}
		}
	}

	private void LoadState()
	{
		byte[] targetInstanceState = SPTimerStore.GetTargetInstanceState(m_jobId, m_targetInstanceId);
		if (targetInstanceState != null)
		{
			using MemoryStream serializationStream = new MemoryStream(targetInstanceState);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = new SafeSerialization.ExplicitReferenceSerializationBinder<Hashtable>("Hashtable Deserialization");
			try
			{
				if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, new Type[1] { typeof(Hashtable) }, allowAllEnums: false, null, "LoadState"))
				{
					ULS.SendTraceTag(594605474u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "SPJobState: Unsafe type found in target instance state. JobId: {0}, TargetInstanceId {1}", m_jobId.ToString(), m_targetInstanceId.ToString());
					throw new InvalidOperationException();
				}
				m_properties = (Hashtable)binaryFormatter.Deserialize(serializationStream);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(846082097u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to load paused job state. JobId: {0}, TargetInstanceId {1}, Exception: {2}", m_jobId.ToString(), m_targetInstanceId.ToString(), ex.ToString());
				m_properties = null;
			}
		}
		if (m_properties == null)
		{
			m_properties = new Hashtable();
		}
	}
}
