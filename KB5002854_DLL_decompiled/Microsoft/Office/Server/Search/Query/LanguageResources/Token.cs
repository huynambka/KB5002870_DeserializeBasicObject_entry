using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Query.LanguageResources;

public class Token
{
	private string m_pToken;

	private uint _cwcSrcLen;

	private uint _cwcSrcPos;

	private bool _isNoiseWord;

	private TokenTypes _tokenType;

	private bool _isOriginalBuffer;

	public bool IsOriginalBuffer
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _isOriginalBuffer;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_isOriginalBuffer = value;
		}
	}

	public TokenTypes Type
	{
		get
		{
			return _tokenType;
		}
		set
		{
			_tokenType = value;
		}
	}

	public bool IsNoiseWord
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _isNoiseWord;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_isNoiseWord = value;
		}
	}

	public uint SrcPos => _cwcSrcPos;

	public uint SrcLen => _cwcSrcLen;

	public unsafe Token(uint cwc, char* pwcInBuf, uint cwcSrcLen, uint cwcSrcPos, TokenTypes tokenType)
	{
		Initialize(cwc, pwcInBuf, cwcSrcLen, cwcSrcPos, tokenType);
	}

	public string GetToken()
	{
		return m_pToken;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool Equals(object pOtherToken)
	{
		return ((Token)pOtherToken).m_pToken.Equals(m_pToken);
	}

	private unsafe void Initialize(uint cwc, char* pwcInBuf, uint cwcSrcLen, uint cwcSrcPos, TokenTypes tokenType)
	{
		string text = new string(pwcInBuf, 0, (int)cwc);
		m_pToken = text.ToUpperInvariant();
		_cwcSrcLen = cwcSrcLen;
		_cwcSrcPos = cwcSrcPos;
		_isNoiseWord = false;
		_isOriginalBuffer = false;
		_tokenType = tokenType;
	}
}
