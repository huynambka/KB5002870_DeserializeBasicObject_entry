namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class ReadRangeResult
{
	private int _cBytesRead;

	private bool _wasAborted;

	public int BytesRead
	{
		get
		{
			return _cBytesRead;
		}
		set
		{
			_cBytesRead = value;
		}
	}

	public bool OperationAborted
	{
		get
		{
			return _wasAborted;
		}
		set
		{
			_wasAborted = value;
		}
	}
}
