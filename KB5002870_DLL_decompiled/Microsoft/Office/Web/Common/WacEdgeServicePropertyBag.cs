using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

internal class WacEdgeServicePropertyBag
{
	private string _clientId;

	private string _uiCulture;

	private string _environment;

	private string _host;

	private string _application;

	private string _ownerId;

	private string _firstRelease;

	private IReadOnlyDictionary<string, string> _characteristics;

	public string ClientId => _clientId;

	public string UICulture => _uiCulture;

	public string Environment => _environment;

	public string Host => _host;

	public string Application => _application;

	public string OwnerId => _ownerId;

	public string FirstRelease => _firstRelease;

	public string EdgeCacheKey => ClientId + "|" + string.Join("|", _characteristics.Values);

	public string LoggableEdgeCacheKey => (string.IsNullOrEmpty(ClientId) ? "userId:<>|" : "userId:<IREDACTED>|") + UICulture + "|" + Host + "|" + Environment + "|" + Application + "|" + (string.IsNullOrEmpty(OwnerId) ? "ownerId:<>|" : "ownerId:<IREDACTED>|") + FirstRelease;

	public WacEdgeServicePropertyBag(string clientId, IReadOnlyDictionary<string, string> characteristics)
	{
		_clientId = clientId;
		_characteristics = characteristics;
		characteristics.TryGetValue("ui", out _uiCulture);
		characteristics.TryGetValue("env", out _environment);
		characteristics.TryGetValue("host", out _host);
		characteristics.TryGetValue("app", out _application);
		characteristics.TryGetValue("ownerId", out _ownerId);
		characteristics.TryGetValue("firstRelease", out _firstRelease);
	}
}
