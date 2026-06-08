using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TokenStore
{
	private Dictionary<string, TokenInfo> _dictToken;

	private int _nextTokenID;

	public TokenStore(bool ignoreCase)
	{
		_nextTokenID = 1;
		_dictToken = new Dictionary<string, TokenInfo>(ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
	}

	public TokenInfo AddToken(string token)
	{
		if (!_dictToken.TryGetValue(token, out var value))
		{
			int nextTokenID = _nextTokenID;
			value = new TokenInfo(nextTokenID, token);
			_dictToken.Add(token, value);
			_nextTokenID++;
		}
		return value;
	}
}
