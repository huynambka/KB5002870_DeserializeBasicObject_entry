using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

internal class TokenDictionary
{
	private Dictionary<string, List<TokenTreeNode>> _tokens = new Dictionary<string, List<TokenTreeNode>>();

	private int allTokensLength;

	private bool[] matchedTokens;

	private bool[] matchedTokenPositions;

	public int CountMatchedTokens
	{
		get
		{
			int num = 0;
			for (int i = 0; i < allTokensLength; i++)
			{
				if (matchedTokens[i])
				{
					num++;
				}
			}
			return num;
		}
	}

	public int CountMatchedPositionTokens
	{
		get
		{
			int num = 0;
			for (int i = 0; i < allTokensLength; i++)
			{
				if (matchedTokenPositions[i])
				{
					num++;
				}
			}
			return num;
		}
	}

	public int Count
	{
		get
		{
			if (matchedTokens != null)
			{
				return matchedTokens.Length;
			}
			return 0;
		}
	}

	public IEnumerable<string> TokenKeys => _tokens.Keys;

	public void AddToken(TokenTreeNode node)
	{
		if (_tokens.ContainsKey(node.Token))
		{
			_tokens[node.Token].Add(node);
		}
		else
		{
			List<TokenTreeNode> list = new List<TokenTreeNode>();
			list.Add(node);
			_tokens.Add(node.Token, list);
		}
		if (node.Position + node.Length - 1 > allTokensLength)
		{
			allTokensLength = node.Position + node.Length - 1;
		}
	}

	public void PrepareMatching()
	{
		if (matchedTokens == null || matchedTokens.Length < allTokensLength)
		{
			matchedTokens = new bool[allTokensLength];
			matchedTokenPositions = new bool[allTokensLength];
		}
		for (int i = 0; i < allTokensLength; i++)
		{
			matchedTokens[i] = false;
			matchedTokenPositions[i] = false;
		}
	}

	private void UpdateMatch(List<TokenTreeNode> tokens, int position)
	{
		foreach (TokenTreeNode token in tokens)
		{
			for (int i = token.Position - 1; i < token.Position - 1 + token.Length; i++)
			{
				matchedTokens[i] = true;
			}
			if (position == token.Position)
			{
				matchedTokenPositions[position - 1] = true;
			}
		}
	}

	public bool MatchTokenForRanking(string token, int position, bool fPrefixMatch)
	{
		bool result = false;
		List<TokenTreeNode> value;
		if (fPrefixMatch)
		{
			foreach (KeyValuePair<string, List<TokenTreeNode>> token2 in _tokens)
			{
				if (token.StartsWith(token2.Key, StringComparison.OrdinalIgnoreCase))
				{
					UpdateMatch(token2.Value, position);
				}
			}
		}
		else if (_tokens.TryGetValue(token, out value))
		{
			result = true;
			UpdateMatch(value, position);
		}
		return result;
	}

	public bool MatchToken(TokenTreeNode token, bool fPrefixMatch, out int iLongestMatchingToken)
	{
		bool result = false;
		iLongestMatchingToken = 0;
		if (fPrefixMatch)
		{
			iLongestMatchingToken = 0;
			foreach (KeyValuePair<string, List<TokenTreeNode>> token2 in _tokens)
			{
				if (token.Token.StartsWith(token2.Key, StringComparison.OrdinalIgnoreCase))
				{
					result = true;
					if (iLongestMatchingToken < token2.Key.Length)
					{
						iLongestMatchingToken = token2.Key.Length;
					}
				}
			}
		}
		else if (_tokens.ContainsKey(token.Token))
		{
			result = true;
			iLongestMatchingToken = token.SrcLen;
		}
		return result;
	}

	public bool ContainsUniqueTerm(TokenDictionary other)
	{
		bool flag = false;
		foreach (string key in _tokens.Keys)
		{
			if (!other._tokens.ContainsKey(key))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return true;
		}
		foreach (string key2 in other._tokens.Keys)
		{
			if (!_tokens.ContainsKey(key2))
			{
				flag = true;
				break;
			}
		}
		return flag;
	}
}
