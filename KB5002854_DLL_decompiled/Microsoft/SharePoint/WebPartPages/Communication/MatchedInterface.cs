namespace Microsoft.SharePoint.WebPartPages.Communication;

internal sealed class MatchedInterface
{
	private InterfaceProperties _targetInterfaceObj;

	private InterfaceProperties _sourceInterfaceObj;

	private bool _isV2Type;

	internal string XFormInfo = string.Empty;

	internal string TxType = string.Empty;

	internal bool IsXFormUINeeded;

	internal InterfaceProperties TargetInterface => _targetInterfaceObj;

	internal InterfaceProperties SourceInterface => _sourceInterfaceObj;

	internal bool IsV2Type => _isV2Type;

	public MatchedInterface(InterfaceProperties tInterface, InterfaceProperties sInterface)
		: this(tInterface, sInterface, string.Empty, string.Empty, isXFormUINeeded: false)
	{
	}

	public MatchedInterface(InterfaceProperties tInterface, InterfaceProperties sInterface, string txtype, bool isXFormUINeeded)
		: this(tInterface, sInterface, txtype, string.Empty, isXFormUINeeded)
	{
	}

	public MatchedInterface(InterfaceProperties tInterface, InterfaceProperties sInterface, string txtype, string xFormInfo, bool isXFormUINeeded)
	{
		_targetInterfaceObj = tInterface;
		_sourceInterfaceObj = sInterface;
		if (tInterface.IsV2Type && sInterface.IsV2Type)
		{
			_isV2Type = true;
		}
		XFormInfo = xFormInfo;
		TxType = txtype;
		IsXFormUINeeded = isXFormUINeeded;
	}
}
