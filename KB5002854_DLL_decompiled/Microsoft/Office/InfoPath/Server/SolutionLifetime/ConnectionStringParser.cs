using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ConnectionStringParser
{
	private enum ParseState
	{
		EndOfString,
		BadKeySyntax,
		EmptyKey,
		ValidKey,
		BadValueSyntax,
		ValidValue
	}

	private string _connectionString;

	private int _currentPosition;

	private StringDictionary _keyValuePairs;

	private char Current
	{
		get
		{
			if (EndOfString)
			{
				return '\0';
			}
			return _connectionString[_currentPosition];
		}
	}

	private char Next
	{
		get
		{
			if (_currentPosition + 1 >= _connectionString.Length)
			{
				return '\0';
			}
			return _connectionString[_currentPosition + 1];
		}
	}

	private bool EndOfString => _currentPosition >= _connectionString.Length;

	internal ConnectionStringParser(string connectionString)
	{
		_connectionString = connectionString;
		_keyValuePairs = new StringDictionary();
	}

	private bool Advance()
	{
		if (EndOfString)
		{
			return false;
		}
		_currentPosition++;
		return true;
	}

	internal bool ParseString()
	{
		while (!EndOfString)
		{
			string key;
			string value;
			switch (ParseKeyValue(out key, out value))
			{
			default:
				return false;
			case ParseState.BadKeySyntax:
			case ParseState.BadValueSyntax:
				return false;
			case ParseState.EndOfString:
			case ParseState.ValidValue:
				break;
			}
			if (!string.IsNullOrEmpty(key))
			{
				_keyValuePairs.Add(key, value);
			}
			if (EndOfString)
			{
				break;
			}
			if (Current == ';')
			{
				Advance();
				continue;
			}
			return false;
		}
		return true;
	}

	private ParseState ParseKeyValue(out string key, out string value)
	{
		key = null;
		value = null;
		while (!EndOfString)
		{
			ParseState parseState = ParseKey(out key);
			switch (parseState)
			{
			default:
				return ParseState.BadKeySyntax;
			case ParseState.EndOfString:
			case ParseState.BadKeySyntax:
				return parseState;
			case ParseState.ValidKey:
				Advance();
				parseState = ParseValue(key, out value);
				switch (parseState)
				{
				default:
					return ParseState.BadValueSyntax;
				case ParseState.BadValueSyntax:
				case ParseState.ValidValue:
					return parseState;
				}
			case ParseState.EmptyKey:
				break;
			}
		}
		return ParseState.EndOfString;
	}

	private ParseState ParseKey(out string key)
	{
		key = null;
		while (!EndOfString && char.IsWhiteSpace(Current))
		{
			Advance();
		}
		if (EndOfString)
		{
			return ParseState.EndOfString;
		}
		if (Current == ';')
		{
			Advance();
			return ParseState.EmptyKey;
		}
		int currentPosition = _currentPosition;
		int currentPosition2 = _currentPosition;
		do
		{
			if (Current == '=')
			{
				if (Next != '=')
				{
					break;
				}
				Advance();
				currentPosition2 = _currentPosition;
			}
			else if (!char.IsWhiteSpace(Current))
			{
				currentPosition2 = _currentPosition;
			}
		}
		while (Advance());
		if (currentPosition2 == currentPosition || Current != '=')
		{
			return ParseState.BadKeySyntax;
		}
		key = _connectionString.Substring(currentPosition, currentPosition2 - currentPosition + 1);
		return ParseState.ValidKey;
	}

	private ParseState ParseValue(string key, out string value)
	{
		value = null;
		char c = '\0';
		while (!EndOfString && char.IsWhiteSpace(Current))
		{
			Advance();
		}
		if (EndOfString)
		{
			return ParseState.ValidValue;
		}
		int currentPosition = _currentPosition;
		int currentPosition2 = _currentPosition;
		switch (Current)
		{
		case '"':
		case '\'':
			c = Current;
			Advance();
			break;
		case '{':
			if (currentPosition2 == currentPosition && string.Compare("DRIVER", key, StringComparison.OrdinalIgnoreCase) == 0)
			{
				c = '}';
				Advance();
			}
			break;
		}
		while (!EndOfString)
		{
			if (c != 0)
			{
				if (c == Current)
				{
					if (c == '}')
					{
						currentPosition2 = _currentPosition;
						break;
					}
					if (c != Next)
					{
						currentPosition2 = _currentPosition;
						break;
					}
					Advance();
				}
			}
			else
			{
				if (Current == ';')
				{
					break;
				}
				currentPosition2 = _currentPosition;
			}
			Advance();
		}
		if (c != 0)
		{
			if (c != Current)
			{
				return ParseState.BadValueSyntax;
			}
			Advance();
			while (char.IsWhiteSpace(Current))
			{
				Advance();
			}
		}
		value = _connectionString.Substring(currentPosition, currentPosition2 - currentPosition + 1);
		return ParseState.ValidValue;
	}

	internal string FindValue(string key)
	{
		return _keyValuePairs[key];
	}

	internal void SetValue(string key, string value)
	{
		if (FindValue(key) != null)
		{
			_keyValuePairs.Remove(key);
		}
		_keyValuePairs[key] = value;
	}

	internal void RemoveKey(string key)
	{
		if (FindValue(key) != null)
		{
			_keyValuePairs.Remove(key);
		}
	}

	internal string GetConnectionString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DictionaryEntry keyValuePair in _keyValuePairs)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(keyValuePair.Key);
			stringBuilder.Append("=");
			stringBuilder.Append(keyValuePair.Value);
		}
		return stringBuilder.ToString();
	}

	private static SqlConnectionStringBuilder GetSqlBuilder(string connectionString)
	{
		ConnectionStringParser connectionStringParser = new ConnectionStringParser(connectionString);
		if (connectionStringParser.ParseString())
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			{
				foreach (DictionaryEntry keyValuePair in connectionStringParser._keyValuePairs)
				{
					try
					{
						string keyword = (string)keyValuePair.Key;
						if (sqlConnectionStringBuilder.ContainsKey(keyword))
						{
							sqlConnectionStringBuilder[keyword] = (string)keyValuePair.Value;
						}
					}
					catch (KeyNotFoundException)
					{
					}
					catch (ArgumentException)
					{
					}
				}
				return sqlConnectionStringBuilder;
			}
		}
		return null;
	}

	internal static string ExtractUserId(string connectionString)
	{
		SqlConnectionStringBuilder sqlBuilder = GetSqlBuilder(connectionString);
		if (sqlBuilder != null)
		{
			return sqlBuilder.UserID;
		}
		return string.Empty;
	}

	internal static string ExtractPassword(string connectionString)
	{
		SqlConnectionStringBuilder sqlBuilder = GetSqlBuilder(connectionString);
		if (sqlBuilder != null)
		{
			return sqlBuilder.Password;
		}
		return string.Empty;
	}
}
