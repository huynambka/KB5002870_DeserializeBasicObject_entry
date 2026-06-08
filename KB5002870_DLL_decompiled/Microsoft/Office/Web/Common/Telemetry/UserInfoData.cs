using System;

namespace Microsoft.Office.Web.Common.Telemetry;

public class UserInfoData
{
	public bool AllowEarlyFeatures { get; set; }

	public string CanonicalUserId { get; set; }

	public string CanonicalUserIdField { get; set; }

	public string CanonicalUserIdNamespace { get; set; }

	public UserIdAndNamespace HostAuthenticationId { get; set; }

	public bool IsAnonymousUser { get; set; }

	public bool IsBusinessUser { get; set; }

	public bool IsEduUser { get; set; }

	public UserIdAndNamespace OwnerId { get; set; }

	public DateTime Time { get; set; }

	public UserIdAndNamespace UserId { get; set; }

	public string WacSessionId { get; set; }
}
