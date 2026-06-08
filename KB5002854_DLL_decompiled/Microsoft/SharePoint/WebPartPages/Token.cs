namespace Microsoft.SharePoint.WebPartPages;

internal class Token
{
	private SubString _str;

	private TokenType _ttype;

	internal TokenType SqlTokenType
	{
		get
		{
			return _ttype;
		}
		set
		{
			_ttype = value;
		}
	}

	internal SubString Text
	{
		get
		{
			return _str;
		}
		set
		{
			_str = value;
		}
	}

	internal Token()
	{
		_ttype = TokenType.Null;
		_str = new SubString();
	}

	internal void Assign(Token rhs)
	{
		if (rhs != null && rhs._str != null)
		{
			_str = rhs._str.Copy();
			_ttype = rhs.SqlTokenType;
		}
	}
}
