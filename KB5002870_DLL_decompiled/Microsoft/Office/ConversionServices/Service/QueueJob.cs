using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.ConversionServices.Service;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class QueueJob : SPFirstAvailableServiceJobDefinition, IFormattable
{
	internal TimeSpan Frequency
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!(((SPJobDefinition)this).Schedule is SPMinuteSchedule))
			{
				return Constants.TimerJobFrequencyMax;
			}
			return TimeSpan.FromMinutes(((SPMinuteSchedule)((SPJobDefinition)this).Schedule).Interval);
		}
		set
		{
			((SPJobDefinition)this).Schedule = (SPSchedule)(object)value.ToSPMinuteSchedule();
		}
	}

	protected abstract ConversionServiceApplication ServiceApp { get; }

	protected abstract ConversionServiceApplicationProxy ServiceAppProxy { get; }

	internal QueueJob()
	{
	}

	internal QueueJob(string name, SPService service)
		: base(name, service)
	{
		Log.TraceTag(1832022369u, Log.Category.ServiceInit, Log.Level.Info, "Creating new timer job '{0}' under {1:T}", name, service);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	internal static Microsoft.Office.Word.Server.Service.QueueJob Create(string name, SPService service)
	{
		Microsoft.Office.Word.Server.Service.QueueJob queueJob = ((SPPersistedObjectCollection<SPJobDefinition>)(object)service.JobDefinitions).GetValue<Microsoft.Office.Word.Server.Service.QueueJob>(name);
		if ((SPPersistedObject)(object)queueJob == (SPPersistedObject)null)
		{
			queueJob = new Microsoft.Office.Word.Server.Service.QueueJob(name, service);
			queueJob.Frequency = Constants.TimerJobFrequencyDefault;
			((SPPersistedObject)queueJob).Update();
		}
		return queueJob;
	}

	public override void Execute(SPJobState jobState)
	{
		Log.TraceTag(1832022370u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Begin Execute", this);
		try
		{
			Stopwatch stopwatch = Log.StartPerfStopwatch();
			ExecuteCore();
			Log.StopPerfStopwatch(stopwatch, Log.POID.ConvSrvAppInstance_Obj, ((SPPersistedObject)this).Name, Log.PCID.ConvSrvTimerJobDuration, Log.PCID.ConvSrvTimerJobDurationBase);
			Log.TraceTag(1832022371u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Execution time = {1:N} ms", this, stopwatch.Elapsed.TotalMilliseconds);
		}
		catch (FaultException<ReadOnlyFault>)
		{
			Log.TraceTag(1859658u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Failed due to read-only database", this);
		}
		catch (CommunicationException ex2)
		{
			Log.TraceTag(2143110u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Failed due to communication exception {1}", this, ex2);
		}
		catch (TimeoutException ex3)
		{
			Log.TraceTag(2143111u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Failed due to timeout exception {1}", this, ex3);
		}
		catch (SqlException ex4)
		{
			Log.TraceTag(1859659u, Log.Category.SaveDocument, Log.Level.Error, "{0:T}: Failed due to SqlException {1}", this, ex4);
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022372u, Log.Category.TimerJob, exc, "{0:T}: Unhandled exception", this);
			throw;
		}
		Log.TraceTag(1832022373u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: End Execute", this);
	}

	private void ExecuteCore()
	{
		if (!EnsureServiceApp() || !EnsureServiceAppProxy())
		{
			return;
		}
		QueueDatabase database = ServiceApp.Database;
		Log.TraceTag(1832022374u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Retrieving list of worker endpoints", this);
		IEnumerable<Uri> endpoints = ServiceAppProxy.Endpoints;
		int num = endpoints.Count();
		if (num == 0)
		{
			Log.TraceTag(1832022375u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: No worker endpoints found", this);
			return;
		}
		Log.SqmDataPointSafely1(SQM.SetDpValue, SQMDP.DATAID_WORDSERVERSERVERCOUNT, (uint)num);
		int num2 = ServiceApp.TotalActiveProcesses * ServiceApp.ConversionsPerInstance;
		int num3 = num * num2;
		bool interleaved = false;
		Log.TraceTag(1832022376u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Retrieving list of items, max {1}", this, num3);
		List<BatchItem> batch = database.GetBatch(num3, ServiceApp.ConversionTimeout, interleaved);
		if (batch == null || batch.Count == 0)
		{
			Log.TraceTag(1832022377u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: No items to process", this);
			return;
		}
		((SPJobDefinition)this).UpdateProgress(25);
		BatchWorkerCollection batchWorkerCollection = new BatchWorkerCollection(endpoints, num, num2);
		batchWorkerCollection.InitWorkersAndWait(ServiceApp.BatchWorkerTimeout);
		((SPJobDefinition)this).UpdateProgress(40);
		GetBatchItems(batch, batchWorkerCollection, num2);
		if (batch.Count == 0)
		{
			Log.TraceTag(1832022378u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: 0 new items assigned, finishing early", this);
			return;
		}
		((SPJobDefinition)this).UpdateProgress(50);
		Log.TraceTag(1832022379u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Updating batch in database", this);
		IDictionary<Ucid, BatchJob> batchJobs = database.UpdateBatch(GetBatchUpdateXml(batch));
		Log.TraceTag(1832022380u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Finished updating batch in database", this);
		DispatchBatchItems(batchWorkerCollection, batch, batchJobs);
	}

	private void GetBatchItems(List<BatchItem> items, BatchWorkerCollection endpoints, int maxJobsPerWorker)
	{
		Log.TraceTag(1832022381u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: looking at {1} items", this, items.Count);
		for (int i = 0; i < items.Count; i++)
		{
			BatchItem batchItem = items[i];
			using (new Correlator(batchItem.Ucid))
			{
				BatchWorker nextAvailableWorker = endpoints.GetNextAvailableWorker();
				if (nextAvailableWorker == null)
				{
					items.RemoveRange(i, items.Count - i);
					break;
				}
				TimeSpan timeSpan = Frequency + TimeSpan.FromMinutes(2.0);
				if (timeSpan < ServiceApp.MaximumConversionTime)
				{
					timeSpan = ServiceApp.MaximumConversionTime;
				}
				DateTime dateTime = DateTime.Now.Subtract(timeSpan);
				bool hasValue = batchItem.StartTime.HasValue;
				if (!hasValue)
				{
					goto IL_022f;
				}
				if (!batchItem.WorkerServerInstanceId.HasValue)
				{
					Log.TraceTag(1832022382u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Item is InProgress but is not assigned to a worker server instance. This item has {1} conversion attempts remaining.", batchItem, batchItem.AttemptsRemaining);
					batchItem.ErrorCode = Result.ItemNotAssignedToWorker;
					goto IL_022f;
				}
				if (!endpoints.Contains(batchItem.WorkerServerInstanceId.Value))
				{
					Log.TraceTag(1832022383u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Item is InProgress but the assigned worker server instance {1} cannot be contacted. This item has {2} conversion attempts remaining.", batchItem, batchItem.WorkerServerInstanceId, batchItem.AttemptsRemaining);
					batchItem.ErrorCode = Result.ItemAssignedWorkerDied;
					goto IL_022f;
				}
				if (batchItem.StartTime.HasValue && batchItem.StartTime.Value < dateTime)
				{
					Log.TraceTag(1832022384u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Item is InProgress but has exceeded the max conversion time of {1}. StartTime={2}. This item has {3} conversion attempts remaining.", batchItem, timeSpan, batchItem.StartTime, batchItem.AttemptsRemaining);
					batchItem.ErrorCode = Result.ItemExceededMaxConversionTime;
					batchItem.PseudoRestart = true;
					goto IL_022f;
				}
				goto end_IL_0053;
				IL_022f:
				if (batchItem.AttemptsRemaining == 0)
				{
					if (!batchItem.ErrorCode.HasValue)
					{
						batchItem.ErrorCode = Result.UnknownFailure;
					}
					continue;
				}
				if (batchItem.PseudoRestart)
				{
					batchItem.ErrorCode = null;
					Log.TraceTag(1832022385u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Pseudo-restarting InProgress item {1:T}. Item will remain assigned to worker server instance {2}.", this, batchItem, batchItem.WorkerServerInstanceId);
					continue;
				}
				batchItem.StartNewAttempt = true;
				batchItem.WorkerServerInstanceId = nextAvailableWorker.Id;
				batchItem.ErrorCode = null;
				nextAvailableWorker.OpenPositions--;
				if (hasValue)
				{
					Log.TraceTag(1832022386u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Restarting InProgress item {1:T}. Assigned to worker server instance {2}.", this, batchItem, batchItem.WorkerServerInstanceId);
				}
				else
				{
					Log.TraceTag(1832022387u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Adding NotStarted item. Assigned to worker server instance {1}.", batchItem, batchItem.WorkerServerInstanceId);
				}
				end_IL_0053:;
			}
		}
	}

	private void DispatchBatchItems(BatchWorkerCollection endpoints, List<BatchItem> batchItems, IDictionary<Ucid, BatchJob> batchJobs)
	{
		int num = batchItems.Count((BatchItem item) => item.StartNewAttempt && !item.PseudoRestart);
		Log.TraceTag(1832022388u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Dispatching {1} items to worker endpoints", this, num);
		if (num == 0)
		{
			return;
		}
		foreach (BatchWorker endpoint in endpoints)
		{
			Guid workerServerInstanceId = endpoint.Id;
			Log.TraceTag(1832022389u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Processing items assigned to worker endpoint {1}", this, workerServerInstanceId);
			IEnumerable<BatchItem> enumerable = batchItems.Where((BatchItem item) => item.StartNewAttempt && item.WorkerServerInstanceId.Value == workerServerInstanceId);
			ConvertBatchRequest convertBatchRequest = new ConvertBatchRequest();
			convertBatchRequest.Items = new LinkedList<ConvertBatchItem>();
			convertBatchRequest.Jobs = new Dictionary<ulong, ConvertBatchJob>();
			foreach (BatchItem item in enumerable)
			{
				Log.TraceTag(1832022390u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Item {1} being added to worker endpoint", this, item.Ucid);
				Ucid key = new Ucid(item.Ucid.JobId, item.Ucid.GroupId, 0);
				BatchJob batchJob = batchJobs[key];
				if (!convertBatchRequest.Jobs.ContainsKey(item.JobId))
				{
					ConvertBatchJob convertBatchJob = new ConvertBatchJob();
					convertBatchJob.Settings = batchJob.Settings;
					convertBatchJob.UserToken = batchJob.UserToken;
					convertBatchRequest.Jobs.Add(item.JobId, convertBatchJob);
				}
				ConvertBatchItem convertBatchItem = new ConvertBatchItem();
				convertBatchItem.JobId = item.JobId;
				convertBatchItem.GroupId = item.GroupId;
				convertBatchItem.ItemId = item.ItemId;
				if (batchJob.InputRoot != null)
				{
					convertBatchItem.InputFile = SPUrlUtility.CombineUrl(batchJob.InputRoot, item.InputFile);
					convertBatchItem.OutputFile = SPUrlUtility.CombineUrl(batchJob.OutputRoot, FolderIterator.GetOutputFilename(batchJob.Settings, item.InputFile));
				}
				else
				{
					convertBatchItem.InputFile = item.InputFile;
					convertBatchItem.OutputFile = item.OutputFile;
				}
				convertBatchRequest.Items.Add(convertBatchItem);
				Log.TraceTag(1832022391u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Item {1} added to request", this, item.Ucid);
			}
			Log.TraceTag(1832022392u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Creating channel at {1} for worker server instance {2}", this, endpoint.Uri, workerServerInstanceId);
			IChannel channel = ConversionServiceApplicationProxy.GetChannel(endpoint.Uri);
			try
			{
				Log.TraceTag(1832022393u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Dispatching {1} items to worker server instance {2}", this, convertBatchRequest.Items.Count, workerServerInstanceId);
				((IConversionServiceApplication)channel).ConvertBatch(convertBatchRequest);
				channel.CloseAndLog();
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.AbortAndLog();
				}
			}
			Log.TraceTag(1832022394u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Finished dispatching items to to worker server instance {1}", this, workerServerInstanceId);
		}
		Log.TraceTag(1832022576u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Finished dispatching items to worker endpoints.", this);
		Log.TraceTag(1832022577u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: End Execute", this);
	}

	private static string GetBatchUpdateXml(IEnumerable<BatchItem> batchItems)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
		{
			xmlTextWriter.WriteStartElement("batch");
			xmlTextWriter.WriteAttributeString("xmlns", null, "http://schemas.microsoft.com/office/server/word/2009/08/databaseBatchUpdate");
			xmlTextWriter.WriteStartElement("start");
			foreach (BatchItem batchItem in batchItems)
			{
				if (batchItem.StartNewAttempt || batchItem.PseudoRestart)
				{
					xmlTextWriter.WriteStartElement("item");
					xmlTextWriter.WriteAttributeString("job", ((long)batchItem.Ucid.JobId).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("group", batchItem.Ucid.GroupId.ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("id", batchItem.Ucid.ItemId.ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("wsi", batchItem.WorkerServerInstanceId.Value.ToString());
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteStartElement("failed");
			foreach (BatchItem batchItem2 in batchItems)
			{
				if (batchItem2.ErrorCode.HasValue)
				{
					xmlTextWriter.WriteStartElement("item");
					xmlTextWriter.WriteAttributeString("job", ((long)batchItem2.Ucid.JobId).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("group", batchItem2.Ucid.GroupId.ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("id", batchItem2.Ucid.ItemId.ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("error", ((int)batchItem2.ErrorCode.Value).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndElement();
		}
		return stringWriter.ToString();
	}

	internal bool CheckStatus()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)((SPPersistedObject)this).Status != 0)
			{
				Log.TraceTag(1832022578u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Not Online; Status={1}", this, ((SPPersistedObject)this).Status);
				return false;
			}
			if (((SPJobDefinition)this).IsDisabled)
			{
				Log.TraceTag(1832022579u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Disabled", this);
				return false;
			}
			DateTime lastRunTime = ((SPJobDefinition)this).LastRunTime;
			double totalMinutes = Frequency.TotalMinutes;
			if (lastRunTime.AddMinutes(2.0 * totalMinutes) < DateTime.Now)
			{
				Log.TraceTag(1832022580u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Scheduled to run every {1} minutes but has not run since {2:g}", this, (int)totalMinutes, lastRunTime);
				return false;
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(1832022581u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Unable to check status of timer job; {1}", this, ex);
		}
		return true;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return ((SPPersistedObject)(object)this).ToTraceString(format, "Timer", formatProvider);
	}

	protected abstract bool EnsureServiceApp();

	protected abstract bool EnsureServiceAppProxy();
}
