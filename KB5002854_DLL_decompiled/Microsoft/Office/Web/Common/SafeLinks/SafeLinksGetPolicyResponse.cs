using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.SafeLinks;

[DataContract]
public class SafeLinksGetPolicyResponse : ASafeLinksServiceResponse
{
	[DataContract]
	public struct TenantPolicyProperties
	{
		[DataMember(Name = "trackClicks")]
		public bool TrackClicks { get; set; }

		[DataMember(Name = "allowClickThrough")]
		public bool AllowClickThrough { get; set; }

		[DataMember(Name = "wacEnabled")]
		public bool WacEnabled { get; set; }

		public TenantPolicyProperties(bool trackClicks, bool allowClickThrough, bool wacEnabled)
		{
			TrackClicks = trackClicks;
			AllowClickThrough = allowClickThrough;
			WacEnabled = wacEnabled;
		}
	}

	[DataContract]
	public struct UserPolicyProperties
	{
		[DataMember(Name = "enabled")]
		public bool Enabled { get; set; }

		public UserPolicyProperties(bool enabled)
		{
			Enabled = enabled;
		}
	}

	[DataContract]
	public struct SafeLinksDiagnosticsData
	{
		[DataMember(Name = "correlationId")]
		public string CorrelationId { get; set; }

		[DataMember(Name = "serverName")]
		public string ServerName { get; set; }

		[DataMember(Name = "serverVersion")]
		public string ServerVersion { get; set; }

		[DataMember(Name = "serverLatency")]
		public int ServerLatency { get; set; }

		public SafeLinksDiagnosticsData(string correlationId, string serverName, string serverVersion, int serverLatency)
		{
			CorrelationId = correlationId;
			ServerName = serverName;
			ServerVersion = serverVersion;
			ServerLatency = serverLatency;
		}
	}

	[DataMember(Name = "policyCookie")]
	public string PolicyCookie { get; set; }

	[DataMember(Name = "affinitizedUrl")]
	public string AffinitizedUrl { get; set; }

	[DataMember(Name = "webAffinitizedUrl")]
	public string WebAffinitizedUrl { get; private set; }

	[DataMember(Name = "policyTTL")]
	public int PolicyTtl { get; private set; }

	[DataMember(Name = "tenantId")]
	public string TenantId { get; private set; }

	[DataMember(Name = "user")]
	public string User { get; set; }

	[DataMember(Name = "userPolicyProperties")]
	public UserPolicyProperties safeLinksUserPolicyProperties { get; set; }

	[DataMember(Name = "tenantPolicyProperties")]
	public TenantPolicyProperties safeLinksTenantPolicyProperties { get; set; }

	[DataMember(Name = "diagnostics")]
	public SafeLinksDiagnosticsData safeLinksDiagnostics { get; set; }

	public SafeLinksGetPolicyResponse(bool success)
		: base(success)
	{
	}

	public SafeLinksGetPolicyResponse(bool success, HttpStatusCode code)
		: base(success)
	{
		base.StatusCode = code;
	}

	public SafeLinksGetPolicyResponse(bool success, HttpStatusCode code, string errorText)
		: base(success)
	{
		base.StatusCode = code;
		base.ErrorText = errorText;
	}

	public SafeLinksGetPolicyResponse(string webAffinitizedUrl, int policyTTL)
		: this(!string.IsNullOrEmpty(webAffinitizedUrl))
	{
		WebAffinitizedUrl = webAffinitizedUrl;
		PolicyTtl = policyTTL;
	}

	public override void Serialize(IWireSerializer serializer)
	{
		base.Serialize(serializer);
		serializer.AddValue("PolicyCookie", PolicyCookie);
		serializer.AddValue("AffinitizedUrl", AffinitizedUrl);
		serializer.AddValue("WebAffinitizedUrl", WebAffinitizedUrl);
		serializer.AddValue("PolicyTtl", PolicyTtl);
		serializer.AddValue("TenantId", TenantId);
		serializer.AddValue("User", User);
		serializer.AddValue("Enabled", safeLinksUserPolicyProperties.Enabled);
		serializer.AddValue("TrackClicks", safeLinksTenantPolicyProperties.TrackClicks);
		serializer.AddValue("AllowClickThrough", safeLinksTenantPolicyProperties.AllowClickThrough);
		serializer.AddValue("WacEnabled", safeLinksTenantPolicyProperties.WacEnabled);
		serializer.AddValue("CorrelationId", safeLinksDiagnostics.CorrelationId);
		serializer.AddValue("ServerName", safeLinksDiagnostics.ServerName);
		serializer.AddValue("ServerVersion", safeLinksDiagnostics.ServerVersion);
		serializer.AddValue("ServerLatency", safeLinksDiagnostics.ServerLatency);
	}
}
