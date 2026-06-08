using System.Collections.Specialized;

namespace Microsoft.Office.OpenWebApplication;

internal class WopiUrlData
{
	public WopiType WopiType { get; set; }

	public WopiZone Zone { get; set; }

	public string Extension { get; set; }

	public string ProgId { get; set; }

	public WopiAction Action { get; set; }

	public string WopiSrc { get; set; }

	public string AccessToken { get; set; }

	public long AccessTokenTtl { get; set; }

	public string UiCulture { get; set; }

	public string DataCulture { get; set; }

	public NameValueCollection WacDataList { get; set; }

	public bool ShowPageStats { get; set; }

	public bool EmbeddedMode { get; set; }

	public bool DisableAsyncNav { get; set; }

	public bool DisableBroadcast { get; set; }

	public bool Fullscreen { get; set; }

	public bool Recording { get; set; }

	public int ThemeId { get; set; }

	public string SessionContext { get; set; }

	public bool dchat { get; set; }

	public string ActivityNavId { get; set; }

	public bool LicensedUser { get; set; }

	public string HostSessionId { get; set; }

	public string UserIdFromFrameRequest { get; set; }

	public string OwnerIdFromFrameRequest { get; set; }

	public bool FlightingAllowEarlyFeatures { get; set; }
}
