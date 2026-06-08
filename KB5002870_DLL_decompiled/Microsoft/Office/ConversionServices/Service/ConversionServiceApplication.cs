using System;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.ConversionServices.Service;

[ServiceBehavior(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/service")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ConversionServiceApplication : SPIisWebServiceApplication, IConversionServiceApplication, IFormattable
{
	[Persisted]
	private int m_pingCount;

	[Persisted]
	private Microsoft.Office.Word.Server.Service.QueueJob m_queueJob;

	[Persisted]
	private int m_conversionsPerInstance;

	[Persisted]
	private TimeSpan m_jobTimeout;

	[Persisted]
	private int m_maxConversionAttempts;

	[Persisted]
	private int m_maximumMemoryUsage;

	[Persisted]
	private int m_recycleThreshold;

	[Persisted]
	private int m_totalActiveProcesses;

	[Persisted]
	private TimeSpan m_keepAliveTimeout;

	[Persisted]
	private TimeSpan m_maxConversionTime;

	[Persisted]
	private int m_goldenRatio;

	[Persisted]
	private TimeSpan m_batchWorkerTimeout;

	[Persisted]
	private int m_maxSyncConversionRequests;

	[Persisted]
	private int m_jobExpirationDays;

	[Persisted]
	private bool m_deserialized;

	private Stopwatch m_stopwatch;

	public abstract Microsoft.Office.Word.Server.Service.QueueDatabase Database { get; internal set; }

	internal Microsoft.Office.Word.Server.Service.QueueJob QueueJob
	{
		get
		{
			return m_queueJob;
		}
		set
		{
			m_queueJob = value;
		}
	}

	internal int ConversionsPerInstance
	{
		get
		{
			return m_conversionsPerInstance;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_conversionsPerInstance = value;
		}
	}

	internal TimeSpan ConversionTimeout
	{
		get
		{
			return m_jobTimeout;
		}
		set
		{
			if (value < Constants.JobTimeoutMin || value > Constants.JobTimeoutMax)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_jobTimeout = new TimeSpan(value.Hours, value.Minutes, 0);
		}
	}

	internal TimeSpan TimerJobFrequency
	{
		get
		{
			if ((SPPersistedObject)(object)m_queueJob == (SPPersistedObject)null)
			{
				throw new InvalidOperationException();
			}
			return m_queueJob.Frequency;
		}
	}

	internal TimeSpan KeepAliveTimeout
	{
		get
		{
			return m_keepAliveTimeout;
		}
		set
		{
			if (value < Constants.KeepAliveTimeoutMin || value > Constants.KeepAliveTimeoutMax)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_keepAliveTimeout = new TimeSpan(value.Hours, value.Minutes, value.Seconds);
		}
	}

	internal TimeSpan MaximumConversionTime
	{
		get
		{
			return m_maxConversionTime;
		}
		set
		{
			if (value < Constants.MaxConversionTimeMin || value > Constants.MaxConversionTimeMax)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxConversionTime = new TimeSpan(value.Hours, value.Minutes, value.Seconds);
		}
	}

	internal int MaximumSyncConversionRequests
	{
		get
		{
			return m_maxSyncConversionRequests;
		}
		set
		{
			if (value < 0 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxSyncConversionRequests = value;
		}
	}

	internal int MaximumConversionAttempts
	{
		get
		{
			return m_maxConversionAttempts;
		}
		set
		{
			if (value < 1 || value > 10)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxConversionAttempts = value;
		}
	}

	internal int MaximumMemoryUsage
	{
		get
		{
			return m_maximumMemoryUsage;
		}
		set
		{
			if (value < 10 || value > 100)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maximumMemoryUsage = value;
		}
	}

	internal int RecycleProcessThreshold
	{
		get
		{
			return m_recycleThreshold;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_recycleThreshold = value;
		}
	}

	internal int TotalActiveProcesses
	{
		get
		{
			return m_totalActiveProcesses;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_totalActiveProcesses = value;
		}
	}

	internal int GoldenRatio
	{
		get
		{
			if (m_goldenRatio <= 0)
			{
				return 90;
			}
			return m_goldenRatio;
		}
		set
		{
			if (value <= 0)
			{
				m_goldenRatio = 0;
			}
			else
			{
				m_goldenRatio = value;
			}
		}
	}

	internal TimeSpan BatchWorkerTimeout
	{
		get
		{
			if (m_batchWorkerTimeout.Ticks <= 0)
			{
				m_batchWorkerTimeout = Constants.BatchWorkerTimeoutDefault;
			}
			return m_batchWorkerTimeout;
		}
		set
		{
			m_batchWorkerTimeout = value;
		}
	}

	internal int JobExpirationDays
	{
		get
		{
			return m_jobExpirationDays;
		}
		set
		{
			if (value < 0 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_jobExpirationDays = value;
		}
	}

	protected override string InstallPath => Helper.ServiceAppInstallPath;

	protected override string VirtualPath => "Service.svc";

	protected override string DefaultEndpointName => "http";

	internal void UpdateTimerJobFrequency(TimeSpan value)
	{
		if ((SPPersistedObject)(object)m_queueJob == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		if (value < Constants.TimerJobFrequencyMin || value > Constants.TimerJobFrequencyMax)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		m_queueJob.Frequency = new TimeSpan(value.Hours, value.Minutes, 0);
		((SPPersistedObject)m_queueJob).Update();
	}

	internal ConversionServiceApplication()
	{
	}

	internal ConversionServiceApplication(string name, SPIisWebService service, Microsoft.Office.Word.Server.Service.QueueJob queueJob, SPIisWebServiceApplicationPool appPool)
		: base(name, service, appPool)
	{
		Log.TraceTag(1832022582u, Log.Category.ServiceInit, Log.Level.Info, "Creating new service application '{0}'", name);
		m_queueJob = queueJob;
		Init();
	}

	internal static WordServiceApplication Create(string name, WordService service, SPDatabaseParameters dbParams, SPIisWebServiceApplicationPool appPool)
	{
		return Create(name, service, dbParams, appPool, fDeferUpgradeActions: false);
	}

	internal static WordServiceApplication Create(string name, WordService service, SPDatabaseParameters dbParams, SPIisWebServiceApplicationPool appPool, bool fDeferUpgradeActions)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		if (dbParams == null)
		{
			throw new ArgumentNullException("dbParams");
		}
		Log.TraceTag(1832022583u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating service application '{0}' under {1}", name, service);
		dbParams.Validate((SPDatabaseValidation)0);
		Log.TraceTag(1832022584u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating database for service application '{0}'", name);
		Microsoft.Office.Word.Server.Service.QueueDatabase queueDatabase = QueueDatabase.Create(dbParams, fDeferUpgradeActions);
		Microsoft.Office.Word.Server.Service.QueueJob queueJob = null;
		WordServiceApplication wordServiceApplication = null;
		try
		{
			Log.TraceTag(1832022585u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating timer job '{0}' under {1:T}", name, service);
			queueJob = Microsoft.Office.ConversionServices.Service.QueueJob.Create(name, (SPService)(object)service);
			((SPPersistedObject)queueJob).Update();
			wordServiceApplication = new WordServiceApplication(name, service, queueDatabase, queueJob, appPool);
			if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
			{
				Log.TraceTag(1832022625u, Log.Category.ServiceInit, Log.Level.Info, "Successfully created {0:T} under {1:T}", wordServiceApplication, service);
			}
			else
			{
				Log.TraceTag(1832022626u, Log.Category.ServiceInit, Log.Level.Error, "Failed to create service application '{0}' under {1:T}", name, service);
			}
			Log.TraceTag(1832022627u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Begin updating config DB", wordServiceApplication);
			((SPPersistedObject)wordServiceApplication).Update();
			Log.TraceTag(1832022628u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: End updating config DB", wordServiceApplication);
			wordServiceApplication.AddEndpoint("http", (SPIisWebServiceBindingType)1);
			wordServiceApplication.AddEndpoint("https", (SPIisWebServiceBindingType)2);
			return wordServiceApplication;
		}
		catch (Exception)
		{
			try
			{
				if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
				{
					((SPPersistedObject)wordServiceApplication).Delete();
				}
				((SPPersistedObject)queueDatabase).Delete();
				if ((SPPersistedObject)(object)queueJob != (SPPersistedObject)null)
				{
					((SPPersistedObject)queueJob).Delete();
				}
			}
			catch (Exception ex2)
			{
				Log.TraceTag(2209860u, Log.Category.ServiceInit, Log.Level.Error, "Error cleaning up after failed service provisioning: {0}", ex2);
			}
			throw;
		}
	}

	internal void AddEndpoint(string name, SPIisWebServiceBindingType bindingType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(1832022629u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Begin registering endpoint '{1}' of type '{2}'", this, name, bindingType);
		((SPIisWebServiceApplication)this).AddServiceEndpoint(name, bindingType);
		Log.TraceTag(1832022630u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: End registering endpoint '{1}' of type '{2}'", this, name, bindingType);
	}

	private void Init()
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		m_deserialized = true;
		m_conversionsPerInstance = 300;
		m_maxConversionAttempts = 2;
		m_recycleThreshold = 100;
		m_totalActiveProcesses = 1;
		m_maximumMemoryUsage = 100;
		m_jobTimeout = Constants.JobTimeoutDefault;
		m_keepAliveTimeout = Constants.KeepAliveTimeoutDefault;
		m_maxConversionTime = Constants.MaxConversionTimeDefault;
		m_maxSyncConversionRequests = 25;
		m_jobExpirationDays = 7;
		SPServiceApplicationUtilities.SetPartitionOptions((SPServiceApplication)(object)this, SPPartitionOptions.UnPartitioned);
	}

	internal void UpdateDatabase(SPDatabaseParameters dbParams)
	{
		ThrowIfNotValid(checkOnline: false);
		if (dbParams.Database == ((SPPersistedObject)Database).Name && dbParams.Server == ((SPPersistedObject)((SPDatabase)Database).Server).Name)
		{
			Log.TraceTag(1832022631u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}:  Changing credentials on database", this);
			((SPDatabase)Database).Username = dbParams.Username;
			((SPDatabase)Database).Password = dbParams.Password;
			((SPPersistedObject)Database).Update();
			return;
		}
		Microsoft.Office.Word.Server.Service.QueueDatabase queueDatabase = null;
		Microsoft.Office.Word.Server.Service.QueueDatabase queueDatabase2 = null;
		bool flag = false;
		try
		{
			Log.TraceTag(1832022632u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Creating database", this);
			queueDatabase = QueueDatabase.Create(dbParams);
			Log.TraceTag(1832022633u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Provisioning database", this, Database);
			((SPPersistedObject)queueDatabase).Provision();
			queueDatabase2 = Database;
			Database = queueDatabase;
			flag = true;
			((SPPersistedObject)this).Update();
			((SPPersistedObject)queueDatabase2).Delete();
		}
		catch (Exception ex)
		{
			if ((SPPersistedObject)(object)queueDatabase != (SPPersistedObject)null && !flag)
			{
				((SPPersistedObject)queueDatabase).Unprovision();
				((SPPersistedObject)queueDatabase).Delete();
			}
			Log.TraceTag(2143112u, Log.Category.ServiceInit, Log.Level.Error, "{0:T} Error provisioning database: {1}", this, ex);
			throw;
		}
	}

	public override void Provision()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832022635u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to provisioning (was {1})", this, ((SPPersistedObject)this).Status);
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		((SPPersistedObject)this).Update();
		UpgradeEndpoints();
		Log.TraceTag(1832022636u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Provision database", this);
		((SPPersistedObject)Database).Provision();
		Log.TraceTag(1832022637u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Provision timer job", this);
		if ((SPPersistedObject)(object)m_queueJob != (SPPersistedObject)null)
		{
			((SPPersistedObject)m_queueJob).Provision();
		}
		else
		{
			Log.TraceTag(1832022638u, Log.Category.ServiceInit, Log.Level.Warning, "{0:T}: Missing queue job", this);
		}
		Log.TraceTag(1832022639u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Begin core provisioning", this);
		((SPIisWebServiceApplication)this).Provision();
		Log.TraceTag(1832022640u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: End core provisioning", this);
		Log.TraceTag(1832022641u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to online", this);
		((SPPersistedObject)Database).Status = (SPObjectStatus)0;
		((SPPersistedObject)Database).Update();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		EnsureRemoveJobHistoryTimerJob();
	}

	private void RenameHttpEndpoint()
	{
		SPIisWebServiceEndpoint endpointByName = GetEndpointByName(string.Empty);
		if (!((SPPersistedObject)(object)endpointByName == (SPPersistedObject)null))
		{
			Log.TraceTag(1832022642u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Renaming existing http endpoint {1}", this, endpointByName);
			((SPPersistedObject)endpointByName).Name = "http";
			((SPPersistedObject)endpointByName).Update();
		}
	}

	private void RemoveNetTcpEndpoint()
	{
		SPIisWebServiceEndpoint endpointByName = GetEndpointByName("netTcp");
		if (!((SPPersistedObject)(object)endpointByName == (SPPersistedObject)null))
		{
			if ((SPPersistedObject)(object)((SPIisWebServiceApplication)this).DefaultEndpoint == (SPPersistedObject)(object)endpointByName)
			{
				Log.TraceTag(1832022643u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Resetting default endpoint to http", this);
				((SPIisWebServiceApplication)this).DefaultEndpoint = GetEndpointByName("http");
				((SPPersistedObject)this).Update();
			}
			Log.TraceTag(1832022644u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Removing net.tcp endpoint {1}", this, endpointByName);
			((SPPersistedObject)endpointByName).Unprovision();
			((SPPersistedObject)endpointByName).Delete();
			Log.TraceTag(1832022645u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: net.tcp endpoint removed", this);
		}
	}

	internal void UpgradeEndpoints()
	{
		RenameHttpEndpoint();
		RemoveNetTcpEndpoint();
	}

	private SPIisWebServiceEndpoint GetEndpointByName(string endpointName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPIisWebServiceEndpoint endpoint in ((SPIisWebServiceApplication)this).Endpoints)
		{
			SPIisWebServiceEndpoint val = endpoint;
			if (string.Equals(endpointName, ((SPPersistedObject)val).Name, StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}

	private void EnsureRemoveJobHistoryTimerJob()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		SPIisWebService val = (SPIisWebService)((SPPersistedObject)this).Parent;
		Microsoft.Office.Word.Server.Service.RemoveJobHistoryJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)val).JobDefinitions).GetValue<Microsoft.Office.Word.Server.Service.RemoveJobHistoryJobDefinition>("RemoveWordConversionJobHistory");
		if (!((SPPersistedObject)(object)value != (SPPersistedObject)null))
		{
			value = new Microsoft.Office.Word.Server.Service.RemoveJobHistoryJobDefinition("RemoveWordConversionJobHistory", val);
			((SPJobDefinition)value).Schedule = (SPSchedule)new SPWeeklySchedule();
			((SPPersistedObject)value).Update();
		}
	}

	public override void Unprovision(bool deleteData)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832022646u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to unprovisioning (was {1})", this, ((SPPersistedObject)this).Status);
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		((SPPersistedObject)this).Update();
		Log.TraceTag(1832022647u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Unprovision core", this);
		((SPIisWebServiceApplication)this).Unprovision(deleteData);
		Log.TraceTag(1832022648u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Unprovision timer job", this);
		if ((SPPersistedObject)(object)m_queueJob != (SPPersistedObject)null)
		{
			((SPPersistedObject)m_queueJob).Unprovision();
			((SPPersistedObject)m_queueJob).Status = (SPObjectStatus)1;
			((SPPersistedObject)m_queueJob).Update();
		}
		Log.TraceTag(1832022649u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Unprovision database", this);
		if (deleteData && (SPPersistedObject)(object)Database != (SPPersistedObject)null)
		{
			((SPPersistedObject)Database).Unprovision();
			((SPPersistedObject)Database).Status = (SPObjectStatus)1;
			((SPPersistedObject)Database).Update();
		}
		Log.TraceTag(1832022650u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to disabled", this);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
	}

	public override void Delete()
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832022832u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Deleting", this);
		((SPIisWebServiceApplication)this).Delete();
		Log.TraceTag(1832022833u, Log.Category.ServiceInit, Log.Level.Verbose, "Deleting timer job");
		if ((SPPersistedObject)(object)m_queueJob != (SPPersistedObject)null)
		{
			((SPPersistedObject)m_queueJob).Delete();
		}
		Log.TraceTag(1832022834u, Log.Category.ServiceInit, Log.Level.Verbose, "Deleting database object");
		if ((SPPersistedObject)(object)Database != (SPPersistedObject)null)
		{
			((SPPersistedObject)Database).Delete();
		}
	}

	private void OperationStart(object request)
	{
		ThrowIfNotValid(checkOnline: true);
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (m_stopwatch == null)
		{
			m_stopwatch = Log.StartPerfStopwatch();
		}
		else if (m_stopwatch.IsRunning)
		{
			m_stopwatch.Reset();
		}
	}

	private void OperationStop()
	{
		if (m_stopwatch.IsRunning)
		{
			m_stopwatch.Stop();
		}
	}

	PingResponse IConversionServiceApplication.Ping(PingRequest request)
	{
		OperationStart(request);
		Log.TraceTag(1832022835u, Log.Category.Generic, Log.Level.Info, "{0:T}: Ping", this);
		PingResponse pingResponse = new PingResponse();
		pingResponse.Received = DateTime.Now;
		pingResponse.Count = m_pingCount++;
		((SPPersistedObject)this).Update();
		pingResponse.Responded = DateTime.Now;
		OperationStop();
		Log.TraceTag(1832022836u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Ping complete: time = {1:N} ms", this, m_stopwatch.ElapsedMilliseconds);
		return pingResponse;
	}

	CancelJobResponse IConversionServiceApplication.CancelJob(CancelJobRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022837u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: CancelJob: {1}", this, ucid);
			Guid? partitionId = GetPartitionId(request.PartitionId);
			CancelJobResponse result = new CancelJobResponse();
			Database.CancelJob(ucid, partitionId);
			OperationStop();
			Log.TraceTag(1832022838u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: CancelJob complete: {1}; time = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	GetJobStatusResponse IConversionServiceApplication.GetJobStatus(GetJobStatusRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022839u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetJobStatus: {1}", this, ucid);
			Guid? partitionId = GetPartitionId(request.PartitionId);
			GetJobStatusResponse getJobStatusResponse = new GetJobStatusResponse();
			getJobStatusResponse.Count = Database.GetJobStatus(ucid, partitionId, out var notSubmitted, out var notStarted, out var inProgress, out var canceled, out var succeeded, out var failed, out var name);
			getJobStatusResponse.NotSubmitted = notSubmitted;
			getJobStatusResponse.NotStarted = notStarted;
			getJobStatusResponse.InProgress = inProgress;
			getJobStatusResponse.Succeeded = succeeded;
			getJobStatusResponse.Failed = failed;
			getJobStatusResponse.Canceled = canceled;
			getJobStatusResponse.Name = name;
			OperationStop();
			Log.TraceTag(1832022840u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetJobStatus complete: {1}; time = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return getJobStatusResponse;
		}
	}

	BatchGetSyncJobStatusResponse IConversionServiceApplication.BatchGetSyncJobStatus(BatchGetSyncJobStatusRequest request)
	{
		ConversionServiceApplicationHost current = ConversionServiceApplicationHost.GetCurrent(this);
		LocalController localController = current.LocalController;
		BatchGetSyncJobStatusResponse batchGetSyncJobStatusResponse = new BatchGetSyncJobStatusResponse();
		batchGetSyncJobStatusResponse.JobIds = new ulong[request.JobIds.Count];
		int num = 0;
		foreach (ulong jobId in request.JobIds)
		{
			batchGetSyncJobStatusResponse.JobIds[num] = jobId;
			num++;
		}
		batchGetSyncJobStatusResponse.ErrorCodes = localController.BatchGetStatus(Helper.UcidsFromJobIds(batchGetSyncJobStatusResponse.JobIds), out var outputStreamsInBytes);
		batchGetSyncJobStatusResponse.OutputStreamsInBytes = outputStreamsInBytes;
		return batchGetSyncJobStatusResponse;
	}

	AddSyncJobResponse IConversionServiceApplication.AddSyncJob(AddSyncJobRequest request)
	{
		Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_WORDSERVICESSYNCCOUNT, 1u);
		Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_WORDSERVICESFILECOUNT, 1u);
		ConversionServiceApplicationHost current = ConversionServiceApplicationHost.GetCurrent(this);
		LocalController localController = current.LocalController;
		Ucid ucid = new Ucid(request.JobId);
		localController.RemoveDeadJobs();
		if (localController.IncrementCurrentSyncConversionRequests() > MaximumSyncConversionRequests)
		{
			AddSyncJobResponse addSyncJobResponse = new AddSyncJobResponse();
			if (MaximumSyncConversionRequests == 0)
			{
				Log.TraceTag(81940u, Log.Category.ObjectModel, Log.Level.Warning, "{0:T}: AddSyncJob: Failed because admin disabled sync job conversion {1}", this, ucid);
				addSyncJobResponse.ErrorCode = 12;
			}
			else
			{
				Log.Event.ItemExceededMaxSyncConversion.Send(((object)this).ToString(), ucid.ToString());
				Log.TraceTag(81941u, Log.Category.ObjectModel, Log.Level.Warning, "{0:T}: AddSyncJob: Failed because sync job conversion request reached maximum allowed number {1}", this, ucid);
				addSyncJobResponse.ErrorCode = 11;
			}
			localController.DecrementCurrentSyncConversionRequests();
			return addSyncJobResponse;
		}
		OperationStart(request);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832286819u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddSyncJob: {1}", this, ucid);
			AddSyncJobResponse addSyncJobResponse2 = new AddSyncJobResponse();
			Guid? partitionId = GetPartitionId(request.PartitionId);
			ConversionServiceApplicationHost currentServiceHostOrThrow = GetCurrentServiceHostOrThrow();
			IConversionUser conversionUser = new SyncConversionUser(currentServiceHostOrThrow.LocalController);
			Result? result = currentServiceHostOrThrow.LocalController.BeginConvert(ucid, request.inputUrl, request.outputUrl, null, null, request.UserToken, request.Settings, partitionId, conversionUser);
			if (result.HasValue)
			{
				addSyncJobResponse2.ErrorCode = (int)result.Value;
			}
			OperationStop();
			Log.TraceTag(81942u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddSyncJob complete: {1} = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			int? errorCode = addSyncJobResponse2.ErrorCode;
			if (errorCode.GetValueOrDefault() != 0 || !errorCode.HasValue)
			{
				localController.CleanupRequestTempDirectoryAndRecord(ucid);
				Log.TraceTag(131209u, Log.Category.ObjectModel, Log.Level.Verbose, "{0} AddSyncJob succeeds and temp files cleaned up", ucid);
			}
			return addSyncJobResponse2;
		}
	}

	AddSyncStreamJobResponse IConversionServiceApplication.AddSyncStreamJob(AddSyncStreamJobRequest request)
	{
		ConversionServiceApplicationHost current = ConversionServiceApplicationHost.GetCurrent(this);
		LocalController localController = current.LocalController;
		Ucid ucid = new Ucid(request.JobId);
		localController.RemoveDeadJobs();
		if (!localController.ImmediateConversionManager.ContainsUcid(ucid))
		{
			Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_WORDSERVICESSYNCCOUNT, 1u);
			Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_WORDSERVICESSTREAMSCOUNT, 1u);
			if (localController.IncrementCurrentSyncConversionRequests() > MaximumSyncConversionRequests)
			{
				AddSyncStreamJobResponse addSyncStreamJobResponse = new AddSyncStreamJobResponse();
				if (MaximumSyncConversionRequests == 0)
				{
					Log.TraceTag(104448u, Log.Category.ObjectModel, Log.Level.Warning, "{0:T}: AddSyncStreamJob: Failed because admin disabled sync job conversion {1}", this, ucid);
					addSyncStreamJobResponse.ErrorCode = 12;
				}
				else
				{
					Log.Event.ItemExceededMaxSyncConversion.Send(((object)this).ToString(), ucid.ToString());
					Log.TraceTag(104449u, Log.Category.ObjectModel, Log.Level.Warning, "{0:T}: AddSyncStreamJob: Failed because sync job conversion request reached maximum allowed number {1}", this, ucid);
					addSyncStreamJobResponse.ErrorCode = 11;
				}
				localController.DecrementCurrentSyncConversionRequests();
				return addSyncStreamJobResponse;
			}
		}
		localController.ImmediateConversionManager.AppendInputStreamBytes(ucid, request.InputStreamInBytes, !request.MoreBytesToReceive);
		if (!request.MoreBytesToReceive)
		{
			OperationStart(request);
			using (new Correlator(ucid))
			{
				Log.TraceTag(104450u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddSyncStreamJob: {1}", this, ucid);
				AddSyncStreamJobResponse addSyncStreamJobResponse2 = new AddSyncStreamJobResponse();
				Guid? partitionId = GetPartitionId(request.PartitionId);
				ConversionServiceApplicationHost currentServiceHostOrThrow = GetCurrentServiceHostOrThrow();
				IConversionUser conversionUser = new SyncStreamConversionUser(currentServiceHostOrThrow.LocalController);
				byte[] inputStreamBytesForUcid = localController.ImmediateConversionManager.GetInputStreamBytesForUcid(ucid);
				try
				{
					Log.TraceTag(25810010u, Log.Category.ObjectModel, Log.Level.Verbose, "AddSyncStreamJob: Attempting to log stream data");
					if (inputStreamBytesForUcid != null)
					{
						using StreamReader streamReader = new StreamReader(new MemoryStream(inputStreamBytesForUcid), detectEncodingFromByteOrderMarks: true);
						string text = streamReader.ReadToEnd();
						Log.TraceTag(25810011u, Log.Category.ObjectModel, Log.Level.Verbose, "AddSyncStreamJob: translate request fileFormat: {0} bytes: {1}", request.FileOpenFormat, text);
					}
				}
				catch (Exception)
				{
					Log.TraceTag(25810012u, Log.Category.ObjectModel, Log.Level.Error, "AddSyncStreamJob: Exception occurred");
				}
				string outputTempFile;
				Result? result = currentServiceHostOrThrow.LocalController.BeginStreamConvert(ucid, inputStreamBytesForUcid, out outputTempFile, request.Settings, partitionId, request.FileOpenFormat, conversionUser);
				if (result.HasValue)
				{
					addSyncStreamJobResponse2.ErrorCode = (int)result.Value;
				}
				if (!addSyncStreamJobResponse2.ErrorCode.HasValue)
				{
					byte[] array = StreamUtil.LoadFileIntoBytes(outputTempFile, 1677721);
					if (array == null)
					{
						Log.TraceTag(104451u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddSyncStreamJob: Job is successful but output file is too big to be sent back in one WCF call {1}", this, ucid);
						addSyncStreamJobResponse2.OutputStreamInBytes = null;
					}
					else
					{
						Log.TraceTag(131210u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddSyncStreamJob: Job is successful and sent back in one WCF call {1}; Temp file cleaned up.", this, ucid);
						addSyncStreamJobResponse2.OutputStreamInBytes = array;
						localController.CleanupRequestTempDirectoryAndRecord(ucid);
					}
				}
				else
				{
					addSyncStreamJobResponse2.OutputStreamInBytes = null;
					int? errorCode = addSyncStreamJobResponse2.ErrorCode;
					if (errorCode.GetValueOrDefault() != 0 || !errorCode.HasValue)
					{
						localController.CleanupRequestTempDirectoryAndRecord(ucid);
					}
				}
				OperationStop();
				Log.TraceTag(104453u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddSyncStreamJob complete: {1} = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
				return addSyncStreamJobResponse2;
			}
		}
		Log.TraceTag(104454u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddSyncStreamJob completed adding a new chunk of bytes: {1}", this, ucid);
		return new AddSyncStreamJobResponse();
	}

	GetSyncStreamOutputBytesResponse IConversionServiceApplication.GetSyncStreamOutputBytes(GetSyncStreamOutputBytesRequest request)
	{
		ConversionServiceApplicationHost current = ConversionServiceApplicationHost.GetCurrent(this);
		LocalController localController = current.LocalController;
		GetSyncStreamOutputBytesResponse getSyncStreamOutputBytesResponse = new GetSyncStreamOutputBytesResponse();
		Ucid ucid = new Ucid(request.JobId);
		long? outputStreamSizeForUcid = localController.ImmediateConversionManager.GetOutputStreamSizeForUcid(ucid);
		if (!outputStreamSizeForUcid.HasValue)
		{
			Log.TraceTag(1901469u, Log.Category.SyncJob, Log.Level.Error, "Output file is missing in the middle of sending its pieces back to client");
			throw new InvalidOperationException("Output file is missing in the middle of sending its pieces back to client");
		}
		int num = checked((int)outputStreamSizeForUcid.Value) - request.BytesReceived;
		if (num <= 1677721)
		{
			getSyncStreamOutputBytesResponse.MoreBytesToReceive = false;
			getSyncStreamOutputBytesResponse.OutputStreamBytes = localController.ImmediateConversionManager.GetOutputStreamBytesForUcid(ucid, request.BytesReceived, num);
			localController.CleanupRequestTempDirectoryAndRecord(ucid);
			Log.TraceTag(131211u, Log.Category.SyncJob, Log.Level.Verbose, "ServiceApp.GetSyncStreamOutputBytes called with last bytes chunk for ucid: {0}; Bytes sent: {1}; temp file cleaned up.", ucid, num);
		}
		else
		{
			getSyncStreamOutputBytesResponse.MoreBytesToReceive = true;
			getSyncStreamOutputBytesResponse.OutputStreamBytes = localController.ImmediateConversionManager.GetOutputStreamBytesForUcid(ucid, request.BytesReceived, 1677721);
			Log.TraceTag(104456u, Log.Category.SyncJob, Log.Level.Verbose, "ServiceApp.GetSyncStreamOutputBytes called with additional bytes chunk for ucid: {0}; Bytes sent: {1}", ucid, 1677721);
		}
		return getSyncStreamOutputBytesResponse;
	}

	AddJobResponse IConversionServiceApplication.AddJob(AddJobRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022841u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddJob: {1}", this, ucid);
			Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_WORDSERVICESTIMERJOBCOUNT, 1u);
			AddJobResponse result = new AddJobResponse();
			Guid? partitionId = GetPartitionId(request.PartitionId);
			Database.AddJob(ucid, request.Settings, partitionId, request.UserToken, request.Name, 0, 0, 0);
			OperationStop();
			Log.TraceTag(1832022881u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddJob complete: {1} = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	AddGroupResponse IConversionServiceApplication.AddGroup(AddGroupRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId, request.GroupId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022882u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddGroup: {1}", this, ucid);
			AddGroupResponse result = new AddGroupResponse();
			Database.AddGroup(ucid, request.InputRoot, request.OutputRoot, request.Items, request.OutputItems, MaximumConversionAttempts);
			OperationStop();
			Log.TraceTag(1832022883u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddGroup complete: {1}; time={2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	AddItemsResponse IConversionServiceApplication.AddItems(AddItemsRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId, request.GroupId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022884u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddItems: {1}", this, ucid);
			AddItemsResponse result = new AddItemsResponse();
			Database.AddGroup(ucid, null, null, request.InputUrls, request.OutputUrls, MaximumConversionAttempts);
			OperationStop();
			Log.TraceTag(1832022885u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddItems complete: {1}; time = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	SubmitJobResponse IConversionServiceApplication.SubmitJob(SubmitJobRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022886u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: SubmitJob: {1}", this, ucid);
			SubmitJobResponse result = new SubmitJobResponse();
			Database.SubmitJob(ucid);
			OperationStop();
			Log.TraceTag(1832022887u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: SubmitJob complete: {1}; time = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	GetJobsResponse IConversionServiceApplication.GetJobs(GetJobsRequest request)
	{
		OperationStart(request);
		Log.TraceTag(1832022888u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetJobs", this);
		Guid? partitionId = GetPartitionId(request.PartitionId);
		GetJobsResponse getJobsResponse = new GetJobsResponse();
		getJobsResponse.Jobs = Database.GetJobs(partitionId, request.UserToken, request.ActiveOnly, request.SubmittedOnly);
		OperationStop();
		Log.TraceTag(1832022889u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetJobsJob complete: time = {1:N} ms", this, m_stopwatch.ElapsedMilliseconds);
		return getJobsResponse;
	}

	GetGroupsResponse IConversionServiceApplication.GetGroups(GetGroupsRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022890u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetJobGroup: {1}", this, ucid);
			Guid? partitionId = GetPartitionId(request.PartitionId);
			GetGroupsResponse getGroupsResponse = new GetGroupsResponse();
			getGroupsResponse.Groups = Database.GetGroups(ucid, partitionId, out var createTime, out var cancelTime, out var notSubmitted, out var settings);
			getGroupsResponse.CreateTime = createTime;
			getGroupsResponse.CancelTime = cancelTime;
			getGroupsResponse.NotSubmitted = notSubmitted;
			getGroupsResponse.Settings = settings;
			OperationStop();
			Log.TraceTag(1832022891u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetJobGroup complete: {1}; time = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return getGroupsResponse;
		}
	}

	GetItemsResponse IConversionServiceApplication.GetItems(GetItemsRequest request)
	{
		OperationStart(request);
		Ucid ucid = new Ucid(request.JobId, request.GroupId);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832022892u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetItems: {1}", this, ucid);
			Guid? partitionId = GetPartitionId(request.PartitionId);
			GetItemsResponse getItemsResponse = new GetItemsResponse();
			getItemsResponse.Items = Database.GetItems(ucid, partitionId, request.NotSubmitted, request.NotStarted, request.InProgress, request.Succeeded, request.Failed, request.Canceled);
			OperationStop();
			Log.TraceTag(1832022893u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetItems complete: {1}; time = {2:N} ms", this, ucid, m_stopwatch.ElapsedMilliseconds);
			return getItemsResponse;
		}
	}

	internal ConversionServiceApplicationHost GetCurrentServiceHostOrThrow()
	{
		ConversionServiceApplicationHost current = ConversionServiceApplicationHost.GetCurrent(this);
		Log.ShipAssertTag(1832022894u, Log.Category.TimerJob, current != null, "{0:T}: Cannot find current WCF service host", this);
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		return current;
	}

	void IConversionServiceApplication.ConvertBatch(ConvertBatchRequest request)
	{
		OperationStart(request);
		Log.TraceTag(1832022895u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: ConvertBatch", this);
		ConversionServiceApplicationHost currentServiceHostOrThrow = GetCurrentServiceHostOrThrow();
		int assignedItemCount = currentServiceHostOrThrow.LocalController.AssignedItemCount;
		int num = currentServiceHostOrThrow.LocalController.AddAssignedItems(request.Items.Count);
		Log.TraceTag(1832022896u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Worker {1}: Assigning batch; old item count = {2}; new item count = {3}", this, currentServiceHostOrThrow.LocalController.InstanceId, assignedItemCount, num);
		IConversionUser conversionUser = new TimerJobConversionUser(currentServiceHostOrThrow.LocalController);
		foreach (ConvertBatchItem item in request.Items)
		{
			ConvertBatchJob convertBatchJob = request.Jobs[item.JobId];
			Ucid ucid = new Ucid(item.JobId, item.GroupId, item.ItemId);
			using (new Correlator(ucid))
			{
				currentServiceHostOrThrow.LocalController.BeginConvert(ucid, item.InputFile, item.OutputFile, item.InputWebUrl, item.OutputWebUrl, convertBatchJob.UserToken, convertBatchJob.Settings, convertBatchJob.PartitionId, conversionUser);
			}
		}
		OperationStop();
		Log.TraceTag(1832022897u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: ConvertBatch complete; time = {1:N} ms; item count = {2}", this, m_stopwatch.ElapsedMilliseconds, currentServiceHostOrThrow.LocalController.AssignedItemCount);
	}

	GetIdResponse IConversionServiceApplication.GetId(GetIdRequest request)
	{
		OperationStart(request);
		Log.TraceTag(1832022898u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: GetId", this);
		ConversionServiceApplicationHost currentServiceHostOrThrow = GetCurrentServiceHostOrThrow();
		currentServiceHostOrThrow.RefreshServiceApp();
		GetIdResponse getIdResponse = new GetIdResponse();
		getIdResponse.Id = currentServiceHostOrThrow.LocalController.InstanceId;
		getIdResponse.AssignedItemCount = currentServiceHostOrThrow.LocalController.AssignedItemCount;
		OperationStop();
		Log.TraceTag(1832022899u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: GetId complete: id = {1}; item count = {3}; time = {2:N}", this, getIdResponse.Id, m_stopwatch.ElapsedMilliseconds, getIdResponse.AssignedItemCount);
		return getIdResponse;
	}

	IAsyncResult IConversionServiceApplication.BeginGetId(GetIdRequest request, AsyncCallback callback, object asyncState)
	{
		Log.ShipAssertTag(1832022900u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	GetIdResponse IConversionServiceApplication.EndGetId(IAsyncResult asyncResult)
	{
		Log.ShipAssertTag(1832022901u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	internal void ThrowIfNotValid(bool checkOnline)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!m_deserialized)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppInvalidObject));
		}
		if (checkOnline && (int)((SPPersistedObject)this).Status != 0)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppNotOnline_Name, ((SPPersistedObject)this).Name));
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return ((SPPersistedObject)(object)this).ToTraceString(format, "App", formatProvider);
	}

	internal Guid? GetPartitionId(Guid? rawPartitionId)
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832022902u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Resolving raw partition id {1}", this, rawPartitionId);
		Guid? guid = SPServiceApplicationUtilities.ResolvePartitionId((SPServiceApplication)(object)this, rawPartitionId ?? SPServiceApplicationUtilities.DefaultPartitionId);
		if (guid == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			guid = null;
		}
		Log.TraceTag(1832022903u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Resolved partition id", this);
		return guid;
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		Log.TraceTag(1832022904u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Application pool and/or process identity changed. New identity = '{1}'.", this, processSecurityIdentifier);
		Database.EnsureApplicationAccess(processSecurityIdentifier);
		Log.TraceTag(1832022905u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Granting required config db access", this);
		((SPIisWebServiceApplication)this).OnProcessIdentityChanged(processSecurityIdentifier);
		Log.TraceTag(1832022906u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Process identity change complete", this);
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		((SPServiceApplication)this).OnDependentProcessIdentityChanged();
		SecurityIdentifier securityIdentifier = SPFarm.Local.DefaultServiceAccount.SecurityIdentifier;
		Log.TraceTag(1832023088u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Farm service account has changed, new identity = '{1}', updating database to grant access", this, securityIdentifier);
		Database.EnsureApplicationAccess(securityIdentifier);
	}

	internal void DemandAdministrationAccess()
	{
		try
		{
			((SPServiceApplication)this).DemandAdministrationAccess((SPCentralAdministrationRights)(-1));
		}
		catch (SecurityException ex)
		{
			Log.TraceTag(2143113u, Log.Category.ServiceInit, Log.Level.Warning, "{0:T}: Unauthorized access detected: {1}", this, ex);
			throw;
		}
	}

	internal void SetPartitionOptions(SPPartitionOptions partitionOptions)
	{
		Log.TraceTag(1832023090u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting partition options to {1}", this, partitionOptions);
		SPServiceApplicationUtilities.SetPartitionOptions((SPServiceApplication)(object)this, partitionOptions);
		Log.TraceTag(1832023091u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Partition options set", this);
	}

	internal abstract void AddWorkerSettings(LocalConversionItem convertRequest);

	internal abstract void ReportCompletedConversion(LocalConversionItem convertRequest, Result? errorCode);
}
