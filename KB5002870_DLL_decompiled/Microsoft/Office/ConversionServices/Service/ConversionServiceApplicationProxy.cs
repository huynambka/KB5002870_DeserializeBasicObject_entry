using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.ConversionServices.Service;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ConversionServiceApplicationProxy : SPIisWebServiceApplicationProxy, IFormattable
{
	[Persisted]
	internal Microsoft.Office.Word.Server.Service.LoadBalancer m_loadBalancer;

	[Persisted]
	private bool m_deserialized;

	[Persisted]
	private int m_maxGroupSize;

	[Persisted]
	private int m_maxItemCount;

	private static ConfigChannelFactory<IConversionServiceApplication> m_factoryHttp;

	private static ConfigChannelFactory<IConversionServiceApplication> m_factoryHttps;

	internal int MaximumGroupSize
	{
		get
		{
			if (m_maxGroupSize > 10485760)
			{
				m_maxGroupSize = 10485760;
			}
			if (m_maxGroupSize < 131072)
			{
				m_maxGroupSize = 131072;
			}
			return m_maxGroupSize;
		}
		set
		{
			if (value < 131072 || value > 10485760)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxGroupSize = value;
		}
	}

	internal int MaximumItemCount
	{
		get
		{
			if (m_maxItemCount <= 0)
			{
				return 9000;
			}
			return m_maxItemCount;
		}
		set
		{
			if (value < 1 || value > 40960)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxItemCount = value;
		}
	}

	internal IEnumerable<Uri> Endpoints => m_loadBalancer.Endpoints;

	protected abstract ConversionServiceApplication ServiceApp { get; }

	internal ConversionServiceApplicationProxy()
	{
	}

	internal ConversionServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, serviceProxy, serviceApplicationAddress)
	{
		Log.TraceTag(1832023350u, Log.Category.ServiceInit, Log.Level.Info, "Creating new service application proxy '{0}' on Farm '{1}' at {2}", name, ((SPPersistedObject)serviceProxy).Farm, serviceApplicationAddress);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		m_deserialized = true;
		m_loadBalancer = new Microsoft.Office.Word.Server.Service.LoadBalancer(serviceApplicationAddress);
		SPServiceApplicationProxyUtilities.SetPartitionOptions((SPServiceApplicationProxy)(object)this, SPPartitionOptions.UnPartitioned);
	}

	internal static WordServiceApplicationProxy Create(string name, WordServiceProxy serviceProxy, Uri serviceApplicationUri)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)serviceProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceProxy");
		}
		if (serviceApplicationUri == null)
		{
			throw new ArgumentNullException("serviceApplicationUri");
		}
		WordServiceApplicationProxy wordServiceApplicationProxy = new WordServiceApplicationProxy(name, serviceProxy, serviceApplicationUri);
		wordServiceApplicationProxy.MaximumGroupSize = 2097152;
		wordServiceApplicationProxy.MaximumItemCount = 9000;
		return wordServiceApplicationProxy;
	}

	internal void ResetLoadBalancer()
	{
		Log.TraceTag(1832023351u, Log.Category.BackupRestore, Log.Level.Verbose, "{0:T}:  Resetting the {1} so it can be reprovisioned", this, "Load Balancer");
		m_loadBalancer = new Microsoft.Office.Word.Server.Service.LoadBalancer(((SPIisWebServiceApplicationProxy)this).ServiceEndpointUri);
	}

	public override void Provision()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832023352u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Begin provisioning", this);
		Log.TraceTag(1832023353u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to provisioning (was {1})", this, ((SPPersistedObject)this).Status);
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		((SPPersistedObject)this).Update();
		Log.TraceTag(1832023393u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Provision load balancer", this);
		((SPServiceLoadBalancer)m_loadBalancer).Provision();
		Log.TraceTag(1832023394u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Provision core", this);
		((SPServiceApplicationProxy)this).Provision();
		Log.TraceTag(1832023395u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to online", this);
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		ConversionServiceApplication serviceApp = ServiceApp;
		if ((SPPersistedObject)(object)serviceApp != (SPPersistedObject)null)
		{
			Log.TraceTag(1058820u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Setting timer job status to online", this);
			((SPPersistedObject)serviceApp.QueueJob).Status = (SPObjectStatus)0;
			((SPPersistedObject)serviceApp.QueueJob).Update();
		}
		Log.TraceTag(1832023396u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: End provisioning", this);
	}

	public override void Unprovision(bool deleteData)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832023397u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Begin unprovisioning", this);
		Log.TraceTag(1832023398u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to unprovisioning (was {1})", this, ((SPPersistedObject)this).Status);
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		((SPPersistedObject)this).Update();
		Log.TraceTag(1832023399u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Unprovision load balancer", this);
		if (m_loadBalancer != null)
		{
			((SPServiceLoadBalancer)m_loadBalancer).Unprovision();
		}
		Log.TraceTag(1832023400u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Unprovision core", this);
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		Log.TraceTag(1832023401u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting status to disabled", this);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
		Log.TraceTag(1832023402u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: End unprovisioning", this);
	}

	internal int Ping(out DateTime receiveTime, out DateTime responseTime)
	{
		ThrowIfNotValid(checkOnline: true);
		Log.TraceTag(1832023403u, Log.Category.Generic, Log.Level.Info, "Ping");
		PingRequest request = new PingRequest();
		PingResponse response = null;
		ExecuteOnChannel(delegate(IConversionServiceApplication channel)
		{
			response = channel.Ping(request);
		});
		receiveTime = response.Received;
		responseTime = response.Responded;
		return response.Count;
	}

	internal void CancelJob(Ucid ucid, Guid? subscriptionId)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023404u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: CancelJob {1}", this, ucid);
			CancelJobRequest request = new CancelJobRequest();
			request.JobId = ucid.JobId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				channel.CancelJob(request);
				stopwatch.Stop();
			});
			Log.TraceTag(1832023405u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: CancelJob {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
		}
	}

	internal int GetJobStatus(Ucid ucid, Guid? subscriptionId, out int notSubmitted, out int notStarted, out int inProgress, out int canceled, out int succeeded, out int failed, out string name)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023406u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetJobStatus {1}", this, ucid);
			GetJobStatusRequest request = new GetJobStatusRequest();
			request.JobId = ucid.JobId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			GetJobStatusResponse response = null;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				response = channel.GetJobStatus(request);
				stopwatch.Stop();
			});
			notSubmitted = response.NotSubmitted;
			notStarted = response.NotStarted;
			inProgress = response.InProgress;
			succeeded = response.Succeeded;
			failed = response.Failed;
			canceled = response.Canceled;
			name = response.Name;
			Log.TraceTag(1832023407u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetJobStatus {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
			return response.Count;
		}
	}

	internal BatchGetSyncJobStatusResponse BatchGetSyncJobStatus(ICollection<Ucid> ucids, Uri endpointAddress)
	{
		ThrowIfNotValid(checkOnline: true);
		Log.TraceTag(81943u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: BatchGetSyncJobStatus", this);
		BatchGetSyncJobStatusRequest request = new BatchGetSyncJobStatusRequest();
		request.JobIds = Helper.JobIdsFromUcids(ucids);
		Stopwatch stopwatch = null;
		BatchGetSyncJobStatusResponse response = null;
		ExecuteOnChannel(endpointAddress, delegate(IConversionServiceApplication channel)
		{
			stopwatch = Log.StartPerfStopwatch();
			response = channel.BatchGetSyncJobStatus(request);
			stopwatch.Stop();
		});
		Log.TraceTag(81944u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: BatchGetSyncJobStatus complete; time={1:N} ms", this, stopwatch.ElapsedMilliseconds);
		return response;
	}

	internal AddSyncJobResponse AddSyncJob(Ucid ucid, Guid? subscriptionId, SPUserToken userToken, ConversionJobSettings settings, string inputUrl, string outputUrl, out Uri endpointAddress)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(81945u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddSyncJob {1}", this, ucid);
			AddSyncJobRequest request = new AddSyncJobRequest();
			request.JobId = ucid.JobId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			request.UserToken = ((userToken == null) ? null : userToken.BinaryToken);
			request.Settings = settings;
			request.inputUrl = inputUrl;
			request.outputUrl = outputUrl;
			AddSyncJobResponse response = null;
			Stopwatch stopwatch = null;
			endpointAddress = ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				response = channel.AddSyncJob(request);
				stopwatch.Stop();
			});
			Log.TraceTag(81946u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddSyncJob {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
			return response;
		}
	}

	internal AddSyncStreamJobResponse AddSyncStreamJob(Ucid ucid, Guid? subscriptionId, ConversionJobSettings settings, List<byte[]> inputStream, out Uri endpointAddress)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(104457u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddSyncStreamJob {1}", this, ucid);
			AddSyncStreamJobRequest request = new AddSyncStreamJobRequest();
			AddSyncStreamJobResponse response = null;
			endpointAddress = null;
			request.JobId = ucid.JobId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			request.Settings = settings;
			for (int i = 0; i < inputStream.Count; i++)
			{
				request.InputStreamInBytes = inputStream[i];
				request.MoreBytesToReceive = i < inputStream.Count - 1;
				Stopwatch stopwatch = null;
				endpointAddress = ExecuteOnChannel(endpointAddress, delegate(IConversionServiceApplication channel)
				{
					stopwatch = Log.StartPerfStopwatch();
					response = channel.AddSyncStreamJob(request);
					stopwatch.Stop();
				});
				Log.TraceTag(104461u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddSyncStreamJob {1} complete; time={2:N} ms; This is {3}th time we call it to send input file. Remaining byte chunks to send: {4}", this, ucid, stopwatch.ElapsedMilliseconds, i + 1, inputStream.Count - i - 1);
				if (response.ErrorCode == 12 || response.ErrorCode == 11)
				{
					break;
				}
			}
			return response;
		}
	}

	internal GetSyncStreamOutputBytesResponse GetSyncStreamOutputBytes(Ucid ucid, IConversionServiceApplication channel, int bytesReceived)
	{
		GetSyncStreamOutputBytesRequest getSyncStreamOutputBytesRequest = new GetSyncStreamOutputBytesRequest();
		getSyncStreamOutputBytesRequest.JobId = ucid.JobId;
		getSyncStreamOutputBytesRequest.BytesReceived = bytesReceived;
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		GetSyncStreamOutputBytesResponse syncStreamOutputBytes = channel.GetSyncStreamOutputBytes(getSyncStreamOutputBytesRequest);
		stopwatch.Stop();
		Log.TraceTag(104462u, Log.Category.ObjectModel, Log.Level.Verbose, "GetSyncStreamOutputBytes called for ucid: {0}; time:{1:N} ms", ucid, stopwatch.ElapsedMilliseconds);
		return syncStreamOutputBytes;
	}

	internal bool AddJob(Ucid ucid, Guid? subscriptionId, SPUserToken userToken, ConversionJobSettings settings, string name, int itemCount)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023408u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddJob {1}", this, ucid);
			AddJobRequest request = new AddJobRequest();
			request.JobId = ucid.JobId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			request.UserToken = ((userToken == null) ? null : userToken.BinaryToken);
			request.Settings = settings;
			request.Name = name;
			AddJobResponse response = null;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				response = channel.AddJob(request);
				stopwatch.Stop();
			});
			Log.TraceTag(1832023409u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddJob {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
			return true;
		}
	}

	internal void AddGroup(Ucid ucid, string inputRoot, string outputRoot, ICollection<string> itemUrls)
	{
		if (itemUrls.Count == 0)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmStartMaxGroupSizeTooSmall));
		}
		using (new Correlator(ucid))
		{
			ThrowIfNotValid(checkOnline: true);
			Log.TraceTag(1832023410u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddGroup {1}: inputRoot={2}; outputRoot={3}", this, ucid, inputRoot, outputRoot);
			AddGroupRequest request = new AddGroupRequest();
			request.JobId = ucid.JobId;
			request.GroupId = ucid.GroupId;
			request.InputRoot = inputRoot;
			request.OutputRoot = outputRoot;
			request.Items = itemUrls;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				channel.AddGroup(request);
				stopwatch.Stop();
			});
			Log.TraceTag(1832023411u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddGroup {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
		}
	}

	internal void AddItems(Ucid ucid, ICollection<string> inputUrls, ICollection<string> outputUrls)
	{
		if (inputUrls.Count == 0 || outputUrls.Count == 0)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmStartMaxGroupSizeTooSmall));
		}
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023412u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: AddItems {1}", this, ucid);
			AddItemsRequest request = new AddItemsRequest();
			request.JobId = ucid.JobId;
			request.GroupId = ucid.GroupId;
			request.InputUrls = inputUrls;
			request.OutputUrls = outputUrls;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				channel.AddItems(request);
				stopwatch.Stop();
			});
			Log.TraceTag(1832023413u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddItems {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
		}
	}

	internal void SubmitJob(Ucid ucid)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023414u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: SubmitJob {1}", this, ucid);
			SubmitJobRequest request = new SubmitJobRequest();
			request.JobId = ucid.JobId;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				channel.SubmitJob(request);
				stopwatch.Stop();
			});
			Log.TraceTag(1832023415u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: SubmitJob {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
		}
	}

	internal ICollection<GetJobsJob> GetJobs(Guid? subscriptionId, SPUserToken userToken, bool activeOnly, bool submittedOnly)
	{
		ThrowIfNotValid(checkOnline: true);
		Log.TraceTag(1832023416u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetJobs", this);
		GetJobsRequest request = new GetJobsRequest();
		request.PartitionId = GetRawPartitionId(subscriptionId);
		request.UserToken = ((userToken == null) ? null : userToken.BinaryToken);
		request.ActiveOnly = activeOnly;
		request.SubmittedOnly = submittedOnly;
		GetJobsResponse response = null;
		Stopwatch stopwatch = null;
		ExecuteOnChannel(delegate(IConversionServiceApplication channel)
		{
			stopwatch = Log.StartPerfStopwatch();
			response = channel.GetJobs(request);
			stopwatch.Stop();
		});
		Log.TraceTag(1832023417u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetJobs complete; time={1:N} ms; job count={2}", this, stopwatch.ElapsedMilliseconds, (response.Jobs != null) ? response.Jobs.Count : 0);
		return response.Jobs;
	}

	internal ICollection<GetGroupsGroup> GetGroups(Ucid ucid, Guid? subscriptionId, out DateTime createTime, out DateTime? cancelTime, out bool notSubmitted, out ConversionJobSettings settings)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023418u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetGroups {1}", this, ucid);
			GetGroupsRequest request = new GetGroupsRequest();
			request.JobId = ucid.JobId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			GetGroupsResponse response = null;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				response = channel.GetGroups(request);
				stopwatch.Stop();
			});
			createTime = response.CreateTime;
			cancelTime = response.CancelTime;
			notSubmitted = response.NotSubmitted;
			settings = response.Settings;
			Log.TraceTag(1832023600u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetGroups {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds, (response.Groups != null) ? response.Groups.Count : 0);
			return response.Groups;
		}
	}

	internal ICollection<GetItemsItem> GetItems(Ucid ucid, Guid? subscriptionId, bool notSubmitted, bool notStarted, bool inProgress, bool succeeded, bool failed, bool canceled)
	{
		ThrowIfNotValid(checkOnline: true);
		using (new Correlator(ucid))
		{
			Log.TraceTag(1832023601u, Log.Category.ObjectModel, Log.Level.Info, "{0:T}: GetItems {1}", this, ucid);
			GetItemsRequest request = new GetItemsRequest();
			request.JobId = ucid.JobId;
			request.GroupId = ucid.GroupId;
			request.PartitionId = GetRawPartitionId(subscriptionId);
			request.NotSubmitted = notSubmitted;
			request.NotStarted = notStarted;
			request.InProgress = inProgress;
			request.Succeeded = succeeded;
			request.Failed = failed;
			request.Canceled = canceled;
			GetItemsResponse response = null;
			Stopwatch stopwatch = null;
			ExecuteOnChannel(delegate(IConversionServiceApplication channel)
			{
				stopwatch = Log.StartPerfStopwatch();
				response = channel.GetItems(request);
				stopwatch.Stop();
			});
			Log.TraceTag(1832023602u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: GetItems {1} complete; time={2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds, (response.Items != null) ? response.Items.Count : 0);
			return response.Items;
		}
	}

	internal void ThrowIfNotValid(bool checkOnline)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!m_deserialized)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppProxyInvalidObject));
		}
		if (checkOnline && (int)((SPPersistedObject)this).Status != 0)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppProxyNotOnline_Name, ((SPPersistedObject)this).Name));
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return ((SPPersistedObject)(object)this).ToTraceString(format, "Proxy", formatProvider);
	}

	internal Guid? GetRawPartitionId(Guid? subscriptionId)
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832023603u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Getting raw partition id from subscription id {1}", this, subscriptionId);
		Guid? guid = SPServiceApplicationProxyUtilities.GetRawPartitionId((SPServiceApplicationProxy)(object)this, subscriptionId ?? Guid.Empty);
		if (guid == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			guid = null;
		}
		Log.TraceTag(1832023604u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Raw partition id returned {1}", this, guid);
		return guid;
	}

	internal void SetPartitionOptions(SPPartitionOptions partitionOptions)
	{
		ThrowIfNotValid(checkOnline: false);
		Log.TraceTag(1832023605u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Setting partition options to {1}", this, partitionOptions);
		SPServiceApplicationProxyUtilities.SetPartitionOptions((SPServiceApplicationProxy)(object)this, partitionOptions);
		Log.TraceTag(1832023606u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Partition options set", this);
	}

	internal Uri ExecuteOnChannel(Action<IConversionServiceApplication> action)
	{
		return ExecuteOnChannel(null, action);
	}

	internal Uri ExecuteOnChannel(Uri endpointAddress, Action<IConversionServiceApplication> action)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		SPServiceLoadBalancerContext val = null;
		IChannel channel = null;
		if (endpointAddress == null)
		{
			val = ((SPServiceLoadBalancer)m_loadBalancer).BeginOperation();
			endpointAddress = val.EndpointAddress;
		}
		try
		{
			channel = GetChannel(endpointAddress);
			action((IConversionServiceApplication)channel);
			channel.CloseAndLog();
			return endpointAddress;
		}
		catch (FaultException<ReadOnlyFault>)
		{
			Log.TraceTag(1859666u, Log.Category.Generic, Log.Level.Info, "{0:T}: Request not completed because service is in read-only mode", this);
			throw new SPException(ResourceHelper.GetString(LocStringId.ConversionServiceUnavailable));
		}
		catch (CommunicationException ex2)
		{
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			Log.TraceTag(856931u, Log.Category.Generic, Log.Level.Error, "{0:T}: Exception connecting to service application: {1}", this, ex2);
			throw new SPException(ResourceHelper.GetString(LocStringId.ConversionServiceUnavailable));
		}
		catch (TimeoutException ex3)
		{
			if (val != null)
			{
				val.Status = (SPServiceLoadBalancerStatus)1;
			}
			Log.TraceTag(856960u, Log.Category.Generic, Log.Level.Error, "{0:T}: Exception connecting to service application: {1}", this, ex3);
			throw new SPException(ResourceHelper.GetString(LocStringId.ConversionServiceUnavailable));
		}
		finally
		{
			if (channel != null && channel.State != CommunicationState.Closed)
			{
				channel.AbortAndLog();
			}
			if (val != null)
			{
				val.EndOperation();
			}
		}
	}

	internal static IChannel GetChannel(Uri uri)
	{
		ConfigChannelFactory<IConversionServiceApplication> configChannelFactory;
		if (string.Compare(uri.Scheme, "http", StringComparison.OrdinalIgnoreCase) == 0)
		{
			configChannelFactory = m_factoryHttp;
			if (configChannelFactory == null)
			{
				configChannelFactory = ConfigChannelFactory<IConversionServiceApplication>.Create("WordServer-", "http");
				Interlocked.CompareExchange(ref m_factoryHttp, configChannelFactory, null);
			}
		}
		else
		{
			configChannelFactory = m_factoryHttps;
			if (configChannelFactory == null)
			{
				configChannelFactory = ConfigChannelFactory<IConversionServiceApplication>.Create("WordServer-", "https");
				Interlocked.CompareExchange(ref m_factoryHttps, configChannelFactory, null);
			}
		}
		return (IChannel)configChannelFactory.CreateChannel(new EndpointAddress(uri));
	}
}
