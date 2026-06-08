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

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002441 RID: 9281
	internal class SPWebhookNotificationParallelSender
	{
		// Token: 0x06016D5D RID: 93533 RVA: 0x008B76C8 File Offset: 0x008B58C8
		public SPWebhookNotificationParallelSender(JavaScriptSerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06016D5E RID: 93534 RVA: 0x008B76FC File Offset: 0x008B58FC
		internal void QueueWebhookNotification(SPWorkItem workItem, SPWebhookWorkItemProperties workItemProperties)
		{
			SPWebhookNotificationPayload spwebhookNotificationPayload = new SPWebhookNotificationPayload();
			spwebhookNotificationPayload.AddEvent(new SPWebhookNotificationEvent(workItemProperties, workItem.WebId));
			string text = this.serializer.Serialize(spwebhookNotificationPayload);
			this.queuedRequests.Enqueue(new SPWebhookNotificationRequest(workItem.Id, text, workItemProperties));
		}

		// Token: 0x06016D5F RID: 93535 RVA: 0x008B7746 File Offset: 0x008B5946
		internal IEnumerable<SPWebhookNotificationRequest> SendWebhookNotifications()
		{
			while (this.processingRequests.Count > 0 || this.queuedRequests.Count > 0)
			{
				this.HandleCompletedProcessingRequests();
				this.ProcessQueuedRequests();
				this.WaitForAnyCompletedProcessingRequests();
			}
			return this.completedRequests;
		}

		// Token: 0x06016D60 RID: 93536 RVA: 0x008B7780 File Offset: 0x008B5980
		private void HandleCompletedProcessingRequests()
		{
			List<Guid> list = null;
			foreach (KeyValuePair<Guid, SPWebhookNotificationRequest> keyValuePair in this.processingRequests)
			{
				SPWebhookNotificationRequest value = keyValuePair.Value;
				if (value.AsyncResult == null)
				{
					SPWebhookNotificationParallelSender.HandleUnexpectedNullAsyncResult(value);
				}
				else if (value.AsyncResult.IsCompleted)
				{
					switch (value.State)
					{
					case SPWebhookNotificationRequestState.Queued:
						ULS.SendTraceTag(18478862U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered an unexpected state (Queued) for work item with ID {0}.  Request will be failed.", new object[] { value.WorkItemId });
						SPWebhookNotificationParallelSender.HandleUnexpectedRequestFailure(value);
						break;
					case SPWebhookNotificationRequestState.BeginGetRequestStream:
						SPWebhookNotificationParallelSender.HandleBeginGetRequestStreamComplete(value);
						break;
					case SPWebhookNotificationRequestState.BeginGetResponse:
						SPWebhookNotificationParallelSender.HandleBeginGetResponseComplete(value);
						break;
					case SPWebhookNotificationRequestState.Complete:
						ULS.SendTraceTag(18478861U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered an unexpected state (Complete) for work item with ID {0}.  Request should be cleaned up later.", new object[] { value.WorkItemId });
						break;
					}
				}
				else if (value.State != SPWebhookNotificationRequestState.Complete)
				{
					bool flag = SPKillSwitch.IsActivated(SPWebhookNotificationParallelSender.WebhookNotificationTimeoutKillSwitch, "5/11/2018", "WebhookNotificationTimeoutKillSwitch");
					if ((flag && value.Timeout > DateTime.Now) || (!flag && value.Timeout < DateTime.Now))
					{
						ULS.SendTraceTag(18478863U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Request for work item with ID {0} and state {1} has timed out (Timeout = {2}).  Request will be failed.", new object[] { value.WorkItemId, value.State, value.Timeout });
						SPWebhookNotificationParallelSender.HandleTimeoutFailure(value);
					}
				}
				if (value.State == SPWebhookNotificationRequestState.Complete)
				{
					ULS.SendTraceTag(18478864U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Request for work item with ID {0} and FinalStatus {1} is now complete.  Request will be put into completed list for processing later.", new object[] { value.WorkItemId, value.FinalStatus });
					if (list == null)
					{
						list = new List<Guid>();
					}
					list.Add(keyValuePair.Key);
				}
			}
			if (list != null)
			{
				foreach (Guid guid in list)
				{
					this.completedRequests.Add(this.processingRequests[guid]);
					this.processingRequests.Remove(guid);
				}
			}
		}

		// Token: 0x06016D61 RID: 93537 RVA: 0x008B7A1C File Offset: 0x008B5C1C
		private static void HandleBeginGetRequestStreamComplete(SPWebhookNotificationRequest request)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookNotificationSender_HandleBeginGetRequestStreamComplete", TaggingUtilities.ReserveTag(18478865U), TaggingUtilities.ReserveTag(18478866U), TaggingUtilities.ReserveTag(18478867U), SPLogType.Diagnostic, null))
			{
				try
				{
					ULS.SendTraceTag(18478868U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sending notification for work item with ID: [{0}]", new object[] { request.WorkItemId });
					using (StreamWriter streamWriter = new StreamWriter(request.WebRequest.EndGetRequestStream(request.AsyncResult), Encoding.UTF8))
					{
						streamWriter.Write(request.PayloadString);
					}
					ULS.SendTraceTag(18478869U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Getting response for work item with ID: [{0}]", new object[] { request.WorkItemId });
					IAsyncResult asyncResult = request.WebRequest.BeginGetResponse(null, null);
					request.AdvanceToBeginGetResponse(asyncResult);
					spreliabilityMonitor.Success(null);
				}
				catch (WebException ex)
				{
					SPWebhookNotificationStatus spwebhookNotificationStatus = SPWebhookNotificationSender.HandleNotificationWebException(ex);
					request.AdvanceToCompleted(spwebhookNotificationStatus);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478870U), "WebException sending the notification", null);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(18478871U, ULSCat.msoulscat_WSS_General, ex2, "Caught Exception sending the notification.", new object[0]);
					SPWebhookNotificationStatus spwebhookNotificationStatus2 = SPWebhookNotificationStatus.ErrorException;
					request.AdvanceToCompleted(spwebhookNotificationStatus2);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478872U), "Exception sending the notification", null);
				}
			}
		}

		// Token: 0x06016D62 RID: 93538 RVA: 0x008B7BE0 File Offset: 0x008B5DE0
		private static void HandleBeginGetResponseComplete(SPWebhookNotificationRequest request)
		{
			SPWebhookNotificationStatus spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorUnknown;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookNotificationSender_HandleBeginGetResponseComplete", TaggingUtilities.ReserveTag(18478873U), TaggingUtilities.ReserveTag(18478874U), TaggingUtilities.ReserveTag(18478875U), SPLogType.Diagnostic, null))
			{
				try
				{
					ULS.SendTraceTag(18478876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Handling response for work item with ID: [{0}]", new object[] { request.WorkItemId });
					using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.WebRequest.EndGetResponse(request.AsyncResult))
					{
						SPWebhookUtilities.LogHttpWebResponse(httpWebResponse);
						spwebhookNotificationStatus = SPWebhookNotificationSender.GetStatusFromHttpStatusCode(httpWebResponse.StatusCode, SPWebhookNotificationStatus.Success);
					}
				}
				catch (WebException ex)
				{
					spwebhookNotificationStatus = SPWebhookNotificationSender.HandleNotificationWebException(ex);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(18478877U, ULSCat.msoulscat_WSS_General, ex2, "Caught Exception handling the response.", new object[0]);
					spwebhookNotificationStatus = SPWebhookNotificationStatus.ErrorException;
				}
				switch (spwebhookNotificationStatus)
				{
				case SPWebhookNotificationStatus.Success:
					spreliabilityMonitor.Success(null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorException:
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478879U), "Caught an uncategorized Exception.", null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorWebException:
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478883U), "Caught an uncategorized WebException.", null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorRedirect:
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18478880U), "HTTP Redirect response code.", null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorClientError:
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478878U), "HTTP ClientError response code.", null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorServerError:
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18478881U), "HTTP ServerError response code.", null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorTimeout:
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251395U), "Timeout sending notification.", null);
					goto IL_01C3;
				case SPWebhookNotificationStatus.ErrorNotFound:
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251394U), "HTTP NotFound response code.", null);
					goto IL_01C3;
				}
				spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478912U), "Unknown error.", null);
				IL_01C3:
				ULS.SendTraceTag(18478913U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Work item ID: [{0}]; Final Status: [{1}]", new object[] { request.WorkItemId, spwebhookNotificationStatus });
				request.AdvanceToCompleted(spwebhookNotificationStatus);
			}
		}

		// Token: 0x06016D63 RID: 93539 RVA: 0x008B7E60 File Offset: 0x008B6060
		private void ProcessQueuedRequests()
		{
			int num = 10 - this.processingRequests.Count;
			int count = this.queuedRequests.Count;
			int num2 = Math.Min(num, count);
			ULS.SendTraceTag(18478914U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Available to start: {0}; Number of items queued: {1}; Number to start: {2}", new object[] { num, count, num2 });
			int num3 = 0;
			int num4 = 0;
			while (num3 < num2 && this.queuedRequests.Count > 0)
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ProcessQueuedRequests_BeginGetRequestStream", TaggingUtilities.ReserveTag(18478915U), TaggingUtilities.ReserveTag(18478916U), TaggingUtilities.ReserveTag(18478917U), SPLogType.Diagnostic, null))
				{
					SPWebhookNotificationRequest spwebhookNotificationRequest = this.queuedRequests.Dequeue();
					SPWebhookWorkItemProperties workItemProperties = spwebhookNotificationRequest.WorkItemProperties;
					SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(workItemProperties.TenantId));
					using (new SPServiceContextScope(context))
					{
						Uri callbackUri = workItemProperties.CallbackUri;
						HttpWebRequest httpWebRequest = SPWebhookNotificationSender.CreateNotificationWebRequest(callbackUri, workItemProperties.Context);
						try
						{
							ULS.SendTraceTag(18478918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Creating request stream for work item with ID: [{0}]", new object[] { spwebhookNotificationRequest.WorkItemId });
							IAsyncResult asyncResult = httpWebRequest.BeginGetRequestStream(null, null);
							spwebhookNotificationRequest.AdvanceToBeginGetRequestStream(httpWebRequest, asyncResult);
							spreliabilityMonitor.Success(null);
						}
						catch (WebException ex)
						{
							SPWebhookNotificationStatus spwebhookNotificationStatus = SPWebhookNotificationSender.HandleNotificationWebException(ex);
							spwebhookNotificationRequest.AdvanceToCompleted(spwebhookNotificationStatus);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478919U), "WebException setting up the request", null);
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(18478920U, ULSCat.msoulscat_WSS_General, ex2, "Caught Exception creating the request stream.", new object[0]);
							SPWebhookNotificationStatus spwebhookNotificationStatus2 = SPWebhookNotificationStatus.ErrorException;
							spwebhookNotificationRequest.AdvanceToCompleted(spwebhookNotificationStatus2);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18478921U), "Exception setting up the request", null);
						}
						if (spwebhookNotificationRequest.State == SPWebhookNotificationRequestState.Complete)
						{
							this.completedRequests.Add(spwebhookNotificationRequest);
							num4++;
						}
						else
						{
							this.processingRequests.Add(spwebhookNotificationRequest.WorkItemId, spwebhookNotificationRequest);
							num3++;
						}
					}
				}
			}
			ULS.SendTraceTag(18478922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Number started: {0}; Number failed: {1}", new object[] { num3, num4 });
		}

		// Token: 0x06016D64 RID: 93540 RVA: 0x008B8118 File Offset: 0x008B6318
		private void WaitForAnyCompletedProcessingRequests()
		{
			List<WaitHandle> list = new List<WaitHandle>();
			foreach (SPWebhookNotificationRequest spwebhookNotificationRequest in this.processingRequests.Values)
			{
				if (spwebhookNotificationRequest.AsyncResult == null)
				{
					SPWebhookNotificationParallelSender.HandleUnexpectedNullAsyncResult(spwebhookNotificationRequest);
				}
				else
				{
					list.Add(spwebhookNotificationRequest.AsyncResult.AsyncWaitHandle);
				}
			}
			if (list.Count > 0)
			{
				int num = WaitHandle.WaitAny(list.ToArray(), 5000);
				ULS.SendTraceTag(18478923U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Response after waiting for {0} items: {1}", new object[] { list.Count, num });
			}
		}

		// Token: 0x06016D65 RID: 93541 RVA: 0x008B81E4 File Offset: 0x008B63E4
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
					ULS.SendExceptionTag(18478924U, ULSCat.msoulscat_WSS_General, ex, "Caught exception aborting web request for work item with ID {0}.  Ignoring exception.", new object[] { request.WorkItemId });
				}
				request.AdvanceToCompleted(SPWebhookNotificationStatus.ErrorTimeout);
			}
		}

		// Token: 0x06016D66 RID: 93542 RVA: 0x008B8250 File Offset: 0x008B6450
		private static void HandleUnexpectedNullAsyncResult(SPWebhookNotificationRequest request)
		{
			ULS.SendTraceTag(18478925U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Encountered a request with no asynchronous request; State = {0}; Work Item ID = {1}.  Request will be failed.", new object[] { request.State, request.WorkItemId });
			SPWebhookNotificationParallelSender.HandleUnexpectedRequestFailure(request);
		}

		// Token: 0x06016D67 RID: 93543 RVA: 0x008B829D File Offset: 0x008B649D
		private static void HandleUnexpectedRequestFailure(SPWebhookNotificationRequest request)
		{
			request.AdvanceToCompleted(SPWebhookNotificationStatus.ErrorUnknown);
		}

		// Token: 0x0400E959 RID: 59737
		private const int MaxProcessingRequests = 10;

		// Token: 0x0400E95A RID: 59738
		internal const int NotificationTimeoutInMs = 5000;

		// Token: 0x0400E95B RID: 59739
		private const int RequestBatchWaitTimeoutInMs = 5000;

		// Token: 0x0400E95C RID: 59740
		private readonly Queue<SPWebhookNotificationRequest> queuedRequests = new Queue<SPWebhookNotificationRequest>();

		// Token: 0x0400E95D RID: 59741
		private readonly Dictionary<Guid, SPWebhookNotificationRequest> processingRequests = new Dictionary<Guid, SPWebhookNotificationRequest>(10);

		// Token: 0x0400E95E RID: 59742
		private readonly List<SPWebhookNotificationRequest> completedRequests = new List<SPWebhookNotificationRequest>();

		// Token: 0x0400E95F RID: 59743
		private static readonly Guid WebhookNotificationTimeoutKillSwitch = new Guid("711AF51F-7739-4320-9B8F-280BE065BCD4");

		// Token: 0x0400E960 RID: 59744
		private JavaScriptSerializer serializer;
	}
}
