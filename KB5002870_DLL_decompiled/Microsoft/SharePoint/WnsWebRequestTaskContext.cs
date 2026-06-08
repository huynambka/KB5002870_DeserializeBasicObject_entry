using System;
using System.Globalization;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class WnsWebRequestTaskContext
{
	public delegate void OnTransientErrorDelegate(WnsWebRequestTaskContext wnr, bool isAuthError);

	public OnTransientErrorDelegate TransientError;

	public SPWebRequestSendResult FailedResult;

	public string WnsChannel { get; set; }

	public string SyncNotificationId { get; set; }

	public Guid DatabaseId { get; set; }

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public Guid ListId { get; set; }

	public Guid AlertId { get; set; }

	public int UserId { get; set; }

	public uint AuthFailureRetryCount { get; set; }

	public uint ConnectionFailureRetryCount { get; set; }

	public uint ChannelThrottleTimeout { get; set; }

	public Guid CorrelationId { get; set; }

	public string AccessToken { get; set; }

	public string WebPushAppServerPublicKey { get; set; }

	public WnsReasonCode ReasonCode { get; set; }

	public bool Succeeded { get; set; }

	public override string ToString()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "[S={0}][L={1}][A={2}][N={3}][R={4}][ARtr={5}][CRtr={6}]", SiteId.ToString(), ListId.ToString(), AlertId.ToString(), SyncNotificationId ?? string.Empty, ((object)ReasonCode).ToString(), AuthFailureRetryCount, ConnectionFailureRetryCount);
	}
}
