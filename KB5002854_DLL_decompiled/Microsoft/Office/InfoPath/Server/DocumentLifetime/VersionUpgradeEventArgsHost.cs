namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class VersionUpgradeEventArgsHost : VersionUpgradeEventArgs
{
	private XmlFormCancelEventArgs _cancel;

	private string _documentVersion;

	private string _solutionVersion;

	public override string DocumentVersion
	{
		get
		{
			if (_documentVersion == null)
			{
				return string.Empty;
			}
			return _documentVersion;
		}
	}

	public override string FormTemplateVersion
	{
		get
		{
			if (_solutionVersion == null)
			{
				return string.Empty;
			}
			return _solutionVersion;
		}
	}

	public override XmlFormCancelEventArgs CancelableArgs
	{
		get
		{
			if (_cancel == null)
			{
				_cancel = (XmlFormCancelEventArgs)(object)new XmlFormCancelEventArgsHost();
			}
			return _cancel;
		}
	}

	internal VersionUpgradeEventArgsHost(string documentVersion, string solutionVersion)
	{
		_documentVersion = documentVersion;
		_solutionVersion = solutionVersion;
	}
}
