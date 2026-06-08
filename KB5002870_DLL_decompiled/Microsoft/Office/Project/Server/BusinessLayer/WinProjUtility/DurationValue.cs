namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class DurationValue
{
	private int _durValue;

	private byte _durFormat;

	internal int DurValue => _durValue;

	internal byte DurFormat => _durFormat;

	internal DurationValue(int durValue, byte durFormat)
	{
		_durValue = durValue;
		_durFormat = durFormat;
	}
}
