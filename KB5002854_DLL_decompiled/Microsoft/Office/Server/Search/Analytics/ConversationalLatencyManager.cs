using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.External.ContentApi;
using Microsoft.Ceres.External.ContentApi.DocumentFeeder;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics;

internal class ConversationalLatencyManager
{
	private static ConversationalLatencyManager _ConversationalLatencyFeeder;

	internal static readonly Guid DefaultTenantId = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");

	private static object lockObject = null;

	private static TimeSpan submitDocTimeout = TimeSpan.FromSeconds(10.0);

	private Dictionary<Guid, DocumentFeeder> documentFeeders;

	private static object LockObject
	{
		get
		{
			if (lockObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockObject, value, null);
			}
			return lockObject;
		}
	}

	private ConversationalLatencyManager()
	{
		documentFeeders = new Dictionary<Guid, DocumentFeeder>();
	}

	private DocumentFeeder GetDocumentFeeder(SearchServiceApplication app, int batchSizeKb = 0, int batchSubmissionTimeout = 0)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		if (!documentFeeders.ContainsKey(((SPPersistedObject)app).Id))
		{
			lock (LockObject)
			{
				if (!documentFeeders.ContainsKey(((SPPersistedObject)app).Id))
				{
					SPReliabilityMonitor val = new SPReliabilityMonitor("ConversationalLatencyCreateFeeder", TaggingUtilities.ReserveTag(7882627u), TaggingUtilities.ReserveTag(7882628u), TaggingUtilities.ReserveTag(7882629u), (SPLogType)0, (Dictionary<string, object>)null);
					try
					{
						string connectorProperty = app.SearchApi.GetConnectorProperty("ContentDistributor");
						DocumentFeederOptions options = new DocumentFeederOptions(connectorProperty.Split(','), "Microsoft.ConversationalLatencyFlow");
						options.Causality = (Causality)2;
						options.BatchSubmissionTimeout = TimeSpan.FromSeconds(5.0);
						options.MaxPendingCallbacks = 1000;
						if (batchSizeKb > 0)
						{
							options.BatchSizeKb = batchSizeKb;
						}
						if (batchSubmissionTimeout > 0)
						{
							options.BatchSubmissionTimeout = TimeSpan.FromSeconds(batchSubmissionTimeout);
						}
						options.NumberOfSessions = 1;
						SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
						{
							//IL_0006: Unknown result type (might be due to invalid IL or missing references)
							//IL_000c: Expected O, but got Unknown
							DocumentFeeder val2 = new DocumentFeeder(options);
							val2.CompletedCallbackHandlers += FeedSuccessful;
							val2.FailedCallbackHandlers += FeedFailed;
							val2.ActiveDocsSizeLimitMb = 10;
							val2.DocumentTimeout = TimeSpan.FromMinutes(1.0);
							val2.MaxActiveDocs = 1000;
							val2.MaxRetries = 1;
							documentFeeders[((SPPersistedObject)app).Id] = val2;
						});
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7882630u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "ConversationalLatencyManager: Unexpected failure while creating a document feeder - {0}", ex.ToString());
						((SPReliabilityMonitorBase)val).UnexpectedFailure(ex.ToString(), (Dictionary<string, object>)null);
						throw;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		return documentFeeders[((SPPersistedObject)app).Id];
	}

	private static void FeedSuccessful(object sender, DocumentCallback e)
	{
		ULS.SendTraceTag(5825040u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "ConversationalLatencyManager: feed successful {0}.", e.DocumentID);
	}

	private static void FeedFailed(object sender, DocumentCallback e)
	{
		ULS.SendTraceTag(5825041u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "ConversationalLatencyManager: feed failed {0} in node {1}.", e.DocumentID, e.NodeName);
		foreach (Message message in e.Messages)
		{
			ULS.SendTraceTag(5825042u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "ConversationalLatencyManager: Failure message {0}.", ((object)message).ToString());
		}
	}

	internal static ConversationalLatencyManager GetInstance()
	{
		if (_ConversationalLatencyFeeder == null)
		{
			lock (LockObject)
			{
				if (_ConversationalLatencyFeeder == null)
				{
					_ConversationalLatencyFeeder = new ConversationalLatencyManager();
				}
			}
		}
		return _ConversationalLatencyFeeder;
	}

	internal void WriteConversationalLatencySignals(SearchServiceApplication app, IList<AnalyticsSignal> clSignals)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("ConversationalLatency", TaggingUtilities.ReserveTag(5825043u), TaggingUtilities.ReserveTag(5825044u), TaggingUtilities.ReserveTag(5825045u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				ULS.SendTraceTag(5825046u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "ConversationalLatencyManager: Started.");
				if (clSignals.Count > 0)
				{
					DocumentFeeder documentFeeder = GetDocumentFeeder(app);
					foreach (AnalyticsSignal clSignal in clSignals)
					{
						PushConversationalLatencySignal(documentFeeder, clSignal);
					}
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5825047u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "ConversationalLatencyManager: Unexpected failure - {0}", ex.ToString());
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex.ToString(), (Dictionary<string, object>)null);
			}
			finally
			{
				ULS.SendTraceTag(5825048u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "ConversationalLatencyManager: Completed.");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void PushConversationalLatencySignal(DocumentFeeder feeder, AnalyticsSignal signal)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		Guid guid = signal.Actor.TenantId;
		if (guid == Guid.Empty)
		{
			guid = DefaultTenantId;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "signal_{0}{1}{2}", new object[3]
		{
			guid,
			signal.Action.ActionType,
			signal.Item.Id
		});
		Document val = new Document(text, Operation.Insert);
		val.SetGuid("CorrelationId", ULS.CorrelationGet());
		val.SetGuid("TenantId", guid);
		val.SetString("Source", signal.Source);
		val.SetString("Actor", signal.Actor.Id);
		val.SetString("Action", signal.Action.ActionType);
		val.SetString("Item", signal.Item.Id);
		val.SetDateTime("UserTime", (DateTime?)signal.Action.UserTime);
		val.SetInteger("Timeout", (int?)10000);
		SetSignalProperties(val, "ActorProperties", signal.Actor.Properties);
		SetSignalProperties(val, "ActionProperties", signal.Action.Properties);
		SetSignalProperties(val, "ItemProperties", signal.Item.Properties);
		ULS.SendTraceTag(5825049u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "ConversationalLatencyManager: Submit signal to conversational latency flow.");
		long num = feeder.SubmitDocument(val, submitDocTimeout);
		ULS.SendTraceTag(5825050u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "ConversationalLatencyManager: Signal submit group {0}.", num);
	}

	private static void SetSignalProperties(Document document, string propertyName, Dictionary<string, string> properties)
	{
		if (properties != null)
		{
			Dictionary<string, string>.KeyCollection keys = properties.Keys;
			Dictionary<string, string>.ValueCollection values = properties.Values;
			document.SetStringList(propertyName + "Keys", new List<string>(keys));
			document.SetStringList(propertyName + "Values", new List<string>(values));
		}
		else
		{
			document.SetStringList(propertyName + "Keys", new List<string>());
			document.SetStringList(propertyName + "Values", new List<string>());
		}
	}
}
