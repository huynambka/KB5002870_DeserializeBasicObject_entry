using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class UpdatePropertiesWebPartDataSet
{
	private byte[] _allUserProperties;

	private byte[] _perUserProperties;

	private string _webPartIdProperty;

	private bool _safeAgainstScript;

	public byte[] AllUsersProperties => _allUserProperties;

	public byte[] PerUserProperties => _perUserProperties;

	public string WebPartIdProperty => _webPartIdProperty;

	public bool SafeAgainstScript
	{
		get
		{
			return _safeAgainstScript;
		}
		internal set
		{
			_safeAgainstScript = value;
		}
	}
}
