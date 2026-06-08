using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks;

internal class SPWebhookNotificationParallelSender
{
	private const int MaxProcessingRequests = 10;

	internal const int NotificationTimeoutInMs = 5000;

	private const int RequestBatchWaitTimeoutInMs = 5000;

	private readonly Queue<SPWebhookNotificationRequest> queuedRequests = new Queue<SPWebhookNotificationRequest>();

	private readonly Dictionary<Guid, SPWebhookNotificationRequest> processingRequests = new Dictionary<Guid, SPWebhookNotificationRequest>(10);

	private readonly List<SPWebhookNotificationRequest> completedRequests = new List<SPWebhookNotificationRequest>();

	private static readonly Guid WebhookNotificationTimeoutKillSwitch = new Guid("711AF51F-7739-4320-9B8F-280BE065BCD4");

	private JavaScriptSerializer serializer;

	public SPWebhookNotificationParallelSender(JavaScriptSerializer serializer)
	{
		this.serializer = serializer;
	}

	internal void QueueWebhookNotification(SPWorkItem workItem, SPWebhookWorkItemProperties workItemProperties)
	{
		SPWebhookNotificationPayload sPWebhookNotificationPayload = new SPWebhookNotificationPayload();
		sPWebhookNotificationPayload.AddEvent(new SPWebhookNotificationEvent(workItemProperties, workItem.WebId));
		string payloadString = serializer.Serialize(sPWebhookNotificationPayload);
		queuedRequests.Enqueue(new SPWebhookNotificationRequest(workItem.Id, payloadString, workItemProperties));
	}

	internal IEnumerable<SPWebhookNotificationRequest> SendWebhookNotifications()
	{
		while (processingRequests.Count > 0 || queuedRequests.Count > 0)
		{
			HandleCompletedProcessingRequests();
			ProcessQueuedRequests();
			WaitForAnyCompletedProcessingRequests();
		}
		return completedRequests;
	}

	private void HandleCompletedProcessingRequests()
	{
		List<Guid> list = null;
		foreach (KeyValuePair<Guid, SPWebhookNotificationRequest> processingRequest in processingRequests)
		{
			SPWebhookNotificationRequest value = processingRequest.Value;
			if (value.AsyncResult == null)
			{
				HandleUnexpectedNullAsyncResult(value);
			}
			else if (value.AsyncResult.IsCompleted)
			{
				switch (value.State)
				{
				case SPWebhookNotificationRequestState.BeginGetRequestStream:
					HandleBeginGetRequestStreamComplete(value);
					break;
				case SPWebhookNotificationRequestState.BeginGetResponse:
					HandleBeginGetResponseComplete(value);
					break;
				case SPWebhookNotificationRequestState.Complete:
					ULS.SendTraceTag(18478861u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered an unexpected state (Complete) for work item with ID {0}.  Request should be cleaned up later.", value.WorkItemId);
					break;
				case SPWebhookNotificationRequestState.Queued:
					ULS.SendTraceTag(18478862u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered an unexpected state (Queued) for work item with ID {0}.  Request will be failed.", value.WorkItemId);
					HandleUnexpectedRequestFailure(value);
					break;
				}
			}
			else if (value.State != SPWebhookNotificationRequestState.Complete)
			{
				bool flag = SPKillSwitch.IsActivated(WebhookNotificationTimeoutKillSwitch, "5/11/2018", "WebhookNotificationTimeoutKillSwitch");
				if ((flag && value.Timeout > DateTime.Now) || (!flag && value.Timeout < DateTime.Now))
				{
					ULS.SendTraceTag(18478863u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for work item with ID {0} and state {1} has timed out (Timeout = {2}).  Request will be failed.", value.WorkItemId, value.State, value.Timeout);
					HandleTimeoutFailure(value);
				}
			}
			if (value.State == SPWebhookNotificationRequestState.Complete)
			{
				ULS.SendTraceTag(18478864u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request for work item with ID {0} and FinalStatus {1} is now complete.  Request will be put into completed list for processing later.", value.WorkItemId, value.FinalStatus);
				if (list == null)
				{
					list = new List<Guid>();
				}
				list.Add(processingRequest.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (Guid item in list)
		{
			completedRequests.Add(processingRequests[item]);
			processingRequests.Remove(item);
		}
	}

	private static void HandleBeginGetRequestStreamComplete(SPWebhookNotificationRequest request)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookNotificationSender_HandleBeginGetRequestStreamComplete", TaggingUtilities.ReserveTag(18478865u), TaggingUtilities.ReserveTag(18478866u), TaggingUtilities.ReserveTag(18478867u), SPLogType.Diagnostic);
		try
		{
			ULS.SendTraceTag(18478868u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sending notification for work item with ID: [{0}]", request.WorkItemId);
			using (StreamWriter streamWriter = new StreamWriter(request.WebRequest.EndGetRequestStream(request.AsyncResult), Encoding.UTF8))
			{
				streamWriter.Write(request.PayloadString);
			}
			ULS.SendTraceTag(18478869u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Getting response for work item with ID: [{0}]", request.WorkItemId);
			IAsyncResult asyncResult = request.WebRequest.BeginGetResponse(null, null);
			request.AdvanceToBeginGetResponse(asyncResult);
			sPReliabilityMonitor.Success();
		}
		catch (WebException webException)
		{
			SPWebhookNotificationStatus finalStatus = SPWebhookNotificationSender.HandleNotificationWebException(webException);
			request.AdvanceToCompleted(finalStatus);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478870u), "WebException sending the notification");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18478871u, ULSCat.msoulscat_WSS_General, ex, "Caught Exception sending the notification.");
			SPWebhookNotificationStatus finalStatus2 = SPWebhookNotificationStatus.ErrorException;
			request.AdvanceToCompleted(finalStatus2);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478872u), "Exception sending the notification");
		}
	}

	private static void HandleBeginGetResponseComplete(SPWebhookNotificationRequest request)
	{
		SPWebhookNotificationStatus sPWebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookNotificationSender_HandleBeginGetResponseComplete", TaggingUtilities.ReserveTag(18478873u), TaggingUtilities.ReserveTag(18478874u), TaggingUtilities.ReserveTag(18478875u), SPLogType.Diagnostic);
		try
		{
			ULS.SendTraceTag(18478876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Handling response for work item with ID: [{0}]", request.WorkItemId);
			using HttpWebResponse httpWebResponse = (HttpWebResponse)request.WebRequest.EndGetResponse(request.AsyncResult);
			SPWebhookUtilities.LogHttpWebResponse(httpWebResponse);
			sPWebhookNotificationStatus = SPWebhookNotificationSender.GetStatusFromHttpStatusCode(httpWebResponse.StatusCode, SPWebhookNotificationStatus.Success);
		}
		catch (WebException webException)
		{
			sPWebhookNotificationStatus = SPWebhookNotificationSender.HandleNotificationWebException(webException);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18478877u, ULSCat.msoulscat_WSS_General, ex, "Caught Exception handling the response.");
			sPWebhookNotificationStatus = SPWebhookNotificationStatus.ErrorException;
		}
		switch (sPWebhookNotificationStatus)
		{
		case SPWebhookNotificationStatus.Success:
			sPReliabilityMonitor.Success();
			break;
		case SPWebhookNotificationStatus.ErrorClientError:
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478878u), "HTTP ClientError response code.");
			break;
		case SPWebhookNotificationStatus.ErrorException:
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478879u), "Caught an uncategorized Exception.");
			break;
		case SPWebhookNotificationStatus.ErrorNotFound:
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251394u), "HTTP NotFound response code.");
			break;
		case SPWebhookNotificationStatus.ErrorRedirect:
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18478880u), "HTTP Redirect response code.");
			break;
		case SPWebhookNotificationStatus.ErrorServerError:
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18478881u), "HTTP ServerError response code.");
			break;
		case SPWebhookNotificationStatus.ErrorTimeout:
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251395u), "Timeout sending notification.");
			break;
		case SPWebhookNotificationStatus.ErrorWebException:
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478883u), "Caught an uncategorized WebException.");
			break;
		default:
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478912u), "Unknown error.");
			break;
		}
		ULS.SendTraceTag(18478913u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Work item ID: [{0}]; Final Status: [{1}]", request.WorkItemId, sPWebhookNotificationStatus);
		request.AdvanceToCompleted(sPWebhookNotificationStatus);
	}

	private void ProcessQueuedRequests()
	{
		int num = 10 - processingRequests.Count;
		int count = queuedRequests.Count;
		int num2 = Math.Min(num, count);
		ULS.SendTraceTag(18478914u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Available to start: {0}; Number of items queued: {1}; Number to start: {2}", num, count, num2);
		int num3 = 0;
		int num4 = 0;
		while (num3 < num2 && queuedRequests.Count > 0)
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProcessQueuedRequests_BeginGetRequestStream", TaggingUtilities.ReserveTag(18478915u), TaggingUtilities.ReserveTag(18478916u), TaggingUtilities.ReserveTag(18478917u), SPLogType.Diagnostic);
			SPWebhookNotificationRequest sPWebhookNotificationRequest = queuedRequests.Dequeue();
			SPWebhookWorkItemProperties workItemProperties = sPWebhookNotificationRequest.WorkItemProperties;
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(workItemProperties.TenantId));
			SPServiceContextScope sPServiceContextScope = new SPServiceContextScope(context);
			try
			{
				Uri callbackUri = workItemProperties.CallbackUri;
				HttpWebRequest httpWebRequest = SPWebhookNotificationSender.CreateNotificationWebRequest(callbackUri, workItemProperties.Context);
				try
				{
					ULS.SendTraceTag(18478918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Creating request stream for work item with ID: [{0}]", sPWebhookNotificationRequest.WorkItemId);
					IAsyncResult asyncResult = httpWebRequest.BeginGetRequestStream(null, null);
					sPWebhookNotificationRequest.AdvanceToBeginGetRequestStream(httpWebRequest, asyncResult);
					sPReliabilityMonitor.Success();
				}
				catch (WebException webException)
				{
					SPWebhookNotificationStatus finalStatus = SPWebhookNotificationSender.HandleNotificationWebException(webException);
					sPWebhookNotificationRequest.AdvanceToCompleted(finalStatus);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478919u), "WebException setting up the request");
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(18478920u, ULSCat.msoulscat_WSS_General, ex, "Caught Exception creating the request stream.");
					SPWebhookNotificationStatus finalStatus2 = SPWebhookNotificationStatus.ErrorException;
					sPWebhookNotificationRequest.AdvanceToCompleted(finalStatus2);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478921u), "Exception setting up the request");
				}
				if (sPWebhookNotificationRequest.State == SPWebhookNotificationRequestState.Complete)
				{
					completedRequests.Add(sPWebhookNotificationRequest);
					num4++;
				}
				else
				{
					processingRequests.Add(sPWebhookNotificationRequest.WorkItemId, sPWebhookNotificationRequest);
					num3++;
				}
			}
			finally
			{
				sPServiceContextScope?.Dispose();
			}
		}
		ULS.SendTraceTag(18478922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Number started: {0}; Number failed: {1}", num3, num4);
	}

	private void WaitForAnyCompletedProcessingRequests()
	{
		List<WaitHandle> list = new List<WaitHandle>();
		foreach (SPWebhookNotificationRequest value in processingRequests.Values)
		{
			if (value.AsyncResult == null)
			{
				HandleUnexpectedNullAsyncResult(value);
			}
			else
			{
				list.Add(value.AsyncResult.AsyncWaitHandle);
			}
		}
		if (list.Count > 0)
		{
			int num = WaitHandle.WaitAny(list.ToArray(), 5000);
			ULS.SendTraceTag(18478923u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response after waiting for {0} items: {1}", list.Count, num);
		}
	}

	private static void HandleTimeoutFailure(SPWebhookNotificationRequest request)
	{
		if (request != null && request.WebRequest != null)
		{
			try
			{
				request.WebRequest.Abort();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18478924u, ULSCat.msoulscat_WSS_General, ex, "Caught exception aborting web request for work item with ID {0}.  Ignoring exception.", request.WorkItemId);
			}
			request.AdvanceToCompleted(SPWebhookNotificationStatus.ErrorTimeout);
		}
	}

	private static void HandleUnexpectedNullAsyncResult(SPWebhookNotificationRequest request)
	{
		ULS.SendTraceTag(18478925u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered a request with no asynchronous request; State = {0}; Work Item ID = {1}.  Request will be failed.", request.State, request.WorkItemId);
		HandleUnexpectedRequestFailure(request);
	}

	private static void HandleUnexpectedRequestFailure(SPWebhookNotificationRequest request)
	{
		request.AdvanceToCompleted(SPWebhookNotificationStatus.ErrorUnknown);
	}
}
