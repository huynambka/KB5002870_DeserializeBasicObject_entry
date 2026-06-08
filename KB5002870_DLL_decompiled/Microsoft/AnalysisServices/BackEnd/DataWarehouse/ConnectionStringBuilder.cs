using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse;

internal class ConnectionStringBuilder
{
	private const char parameterDelimiter = ';';

	private const char parameterNameValueDelimiter = '=';

	private const char parameterValueQuote = '"';

	private const char parameterSingleQuote = '\'';

	private const string parameterValueQuoteAsString = "\"";

	private static char[] reservedCharacters = new char[3] { ';', '"', '\'' };

	private ListDictionary parameters = new ListDictionary(StringComparer.OrdinalIgnoreCase);

	internal string this[string name]
	{
		get
		{
			return (string)parameters[name];
		}
		set
		{
			parameters[name] = value;
		}
	}

	internal int ParameterCount => parameters.Count;

	internal ConnectionStringBuilder()
	{
	}

	internal ConnectionStringBuilder(string provider, string serverName, string hostAppName)
	{
		this["Provider"] = provider;
		if (!string.IsNullOrEmpty(serverName))
		{
			this["Data Source"] = serverName;
		}
		this["Application Name"] = hostAppName;
	}

	internal ConnectionStringBuilder(string connectionString)
	{
		ParseConnectionString(connectionString);
	}

	internal ConnectionStringBuilder(string[,] connectionParameters)
	{
		if (connectionParameters.GetLength(1) != 2)
		{
			throw new ArgumentException("The second dimension of connectionParamters must have a length of two", "connectionParameters");
		}
		for (int i = 0; i < connectionParameters.GetLength(0); i++)
		{
			parameters.Add(connectionParameters[i, 0], connectionParameters[i, 1]);
		}
	}

	public override string ToString()
	{
		int parameterCount = ParameterCount;
		StringBuilder stringBuilder = new StringBuilder(parameterCount * 100);
		Tuple<string, string>[] array = GetParameters().ToArray();
		for (int i = 0; i < parameterCount; i++)
		{
			if (array[i].Item2 != null)
			{
				stringBuilder.Append(array[i].Item1);
				stringBuilder.Append('=');
				if (array[i].Item1 == "Data Source")
				{
					stringBuilder.Append(array[i].Item2);
				}
				else
				{
					stringBuilder.Append(QuoteParameterValueIfNecessary(array[i].Item2));
				}
				if (i < parameterCount - 1)
				{
					stringBuilder.Append(';');
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal void AddParameter(string name, string value)
	{
		if (parameters.Contains(name))
		{
			throw new ArgumentException("paramter name already exists", "name");
		}
		parameters.Add(name, value);
	}

	internal void RemoveParameter(string name)
	{
		if (!parameters.Contains(name))
		{
			throw new ArgumentException("parameter not found", "name");
		}
		parameters.Remove(name);
	}

	internal IEnumerable<Tuple<string, string>> GetParameters()
	{
		return from string parameterName in parameters.Keys
			select new Tuple<string, string>(parameterName, (string)parameters[parameterName]);
	}

	internal void ClearParameters()
	{
		parameters.Clear();
	}

	internal bool ContainsParameter(string name)
	{
		return parameters.Contains(name);
	}

	private static string QuoteParameterValueIfNecessary(string parameterValue)
	{
		if (parameterValue.IndexOfAny(reservedCharacters) != -1)
		{
			StringBuilder stringBuilder = new StringBuilder(parameterValue.Length + 2);
			stringBuilder.Append(parameterValue);
			stringBuilder.Replace("\"", "\"\"");
			stringBuilder.Insert(0, '"');
			stringBuilder.Append('"');
			return stringBuilder.ToString();
		}
		return parameterValue;
	}

	private void ParseConnectionString(string connectionString)
	{
		Regex regex = new Regex("(?<pname>[^;=]+)\\=(?:(?:\\\"(?<pvaluequoted>(?:(?:\\\"\\\")|[^\\\"])*)\\\")|(?:'(?<pvaluesinglequoted>(?:(?:'')|[^'])*)')|(?<pvalue>[^;]*))(?:;|\\z)", RegexOptions.Compiled);
		parameters.Clear();
		Match match = regex.Match(connectionString);
		while (match.Success)
		{
			string value = match.Groups["pname"].Value;
			string value2 = (match.Groups["pvaluequoted"].Success ? UndoubleQuotes(match.Groups["pvaluequoted"].Value, "\"") : ((!match.Groups["pvaluesinglequoted"].Success) ? match.Groups["pvalue"].Value : UndoubleQuotes(match.Groups["pvaluesinglequoted"].Value, "'")));
			if (!parameters.Contains(value))
			{
				parameters.Add(value, value2);
			}
			match = match.NextMatch();
		}
	}

	private static string UndoubleQuotes(string parameterValue, string quoteString)
	{
		return new StringBuilder(parameterValue).Replace(quoteString + quoteString, quoteString).ToString();
	}
}
