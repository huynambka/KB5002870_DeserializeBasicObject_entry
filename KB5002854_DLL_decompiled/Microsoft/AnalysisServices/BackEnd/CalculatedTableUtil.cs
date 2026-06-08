using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class CalculatedTableUtil : IDisposable
{
	private bool disposed;

	private DataModelingSandbox sandbox;

	private static readonly string[] queryReservedKeyWords = new string[2] { "EVALUATE", "DEFINE" };

	protected DataModelingSandbox Sandbox => sandbox;

	protected CalculatedTableUtil(DataModelingSandbox sandbox)
	{
		Util.VerifyArgument(sandbox != null, "sandbox");
		this.sandbox = sandbox;
	}

	public static CalculatedTableUtil CreateInstance(DataModelingSandbox sandbox)
	{
		if (sandbox.IsTabularMetadata)
		{
			return new CalculatedTableUtilTabular((DataModelingSandboxTabular)sandbox.Impl);
		}
		return new CalculatedTableUtilAmo((DataModelingSandboxAmo)sandbox.Impl);
	}

	public string CreateTable(string tableName, string description, string query)
	{
		Util.VerifyArgument(!string.IsNullOrEmpty(tableName), "tableName");
		return CreateTableInternal(tableName, description, query);
	}

	public bool TryGetPossibleColumnNames(string query, out List<string> result, out string warning)
	{
		//IL_00d8: Expected O, but got Unknown
		//IL_00e8: Expected O, but got Unknown
		result = new List<string>();
		string commandText = (IsEvaluatableExpression(query) ? query : string.Format(CultureInfo.InvariantCulture, "Evaluate {0}", query));
		warning = null;
		try
		{
			using (new GeminiAdomdCommand())
			{
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText, null, CommandBehavior.SchemaOnly);
				try
				{
					DataTable schemaTable = val.GetSchemaTable();
					foreach (DataRow row in schemaTable.Rows)
					{
						string columnNameFromFullyQualifiedName = GetColumnNameFromFullyQualifiedName(row["ColumnName"].ToString());
						if (columnNameFromFullyQualifiedName != null)
						{
							result.Add(columnNameFromFullyQualifiedName);
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return true;
		}
		catch (AdomdConnectionException ex)
		{
			AdomdConnectionException ex2 = ex;
			warning = ((Exception)(object)ex2).Message;
			return false;
		}
		catch (AdomdErrorResponseException ex3)
		{
			AdomdErrorResponseException ex4 = ex3;
			warning = ((Exception)(object)ex4).Message;
			return false;
		}
	}

	private bool IsEvaluatableExpression(string query)
	{
		if (string.IsNullOrEmpty(query))
		{
			return false;
		}
		query = query.Trim();
		return queryReservedKeyWords.Any((string s) => query.StartsWith(s, StringComparison.OrdinalIgnoreCase) && char.IsWhiteSpace(query, s.Length));
	}

	private static string GetColumnNameFromFullyQualifiedName(string fullQualifiedName)
	{
		_ = string.Empty;
		string empty = string.Empty;
		Regex regex = new Regex("^(([a-zA-Z_]|[$])[a-zA-Z_0-9]*)(\\[([^\\]]|(\\]\\]))*\\])", RegexOptions.CultureInvariant);
		Match match = regex.Match(fullQualifiedName.Trim());
		if (match.Success && match.Groups.Count >= 3)
		{
			_ = match.Groups[1].Value;
			return match.Groups[3].Value.Trim('[', ']');
		}
		Regex regex2 = new Regex("^('([^'']|'''')*')(\\[([^\\]]|(\\]\\]))*\\])", RegexOptions.CultureInvariant);
		Match match2 = regex2.Match(fullQualifiedName.Trim());
		if (match2.Success && match2.Groups.Count >= 3)
		{
			_ = match2.Groups[1].Value;
			return match2.Groups[3].Value.Trim('[', ']');
		}
		Regex regex3 = new Regex("^(\\[([^\\]]|(\\]\\]))*\\])", RegexOptions.CultureInvariant);
		Match match3 = regex3.Match(fullQualifiedName.Trim());
		if (match3.Success && match3.Groups.Count >= 1)
		{
			return match3.Groups[1].Value.Trim('[', ']');
		}
		return null;
	}

	public static string GetDefaultTableName()
	{
		return StorageSR.DefaultCalcTableName;
	}

	protected abstract string CreateTableInternal(string tableName, string description, string query);

	public abstract void UpdateCalcTableQuery(string tableName, string query);

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			sandbox = null;
			disposed = true;
		}
	}
}
