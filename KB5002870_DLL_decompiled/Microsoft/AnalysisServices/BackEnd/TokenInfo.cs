namespace Microsoft.AnalysisServices.BackEnd;

internal class TokenInfo
{
	private const int TableNameDFMask = 2147418112;

	private const int ColumnNameDFMask = 65535;

	private const int TableNameDFOffset = 16;

	private const int ColumnNameDFOffset = 0;

	internal const int MaxTableNameDF = 32767;

	internal const int MaxColumnNameDF = 32767;

	private int _tokenID;

	private string _token;

	private int _count;

	public int TokenID => _tokenID;

	public string Token => _token;

	public int TableNameDF
	{
		get
		{
			return (_count & 0x7FFF0000) >> 16;
		}
		set
		{
			int num = ((value > 32767) ? 32767 : value);
			_count = (_count & -2147418113) | (num << 16);
		}
	}

	public int ColumnNameDF
	{
		get
		{
			return _count & 0xFFFF;
		}
		set
		{
			int num = ((value > 32767) ? 32767 : value);
			_count = (_count & -65536) | num;
		}
	}

	public TokenInfo(int tokenID, string token)
	{
		_tokenID = tokenID;
		_token = token;
		_count = 0;
	}
}
