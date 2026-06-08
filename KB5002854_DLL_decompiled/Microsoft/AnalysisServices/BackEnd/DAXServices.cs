using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DAXServices
{
	private static CodeParser parser;

	private DataModelingSandbox sandbox;

	internal CodeParser Parser => parser;

	static DAXServices()
	{
		parser = new CodeParser(LocaleManager.CurrentUICulture);
		BackEndUnloader.Unloading = (EventHandler)Delegate.Combine(BackEndUnloader.Unloading, new EventHandler(BackEndUnloader_Unloading));
	}

	internal DAXServices(DataModelingSandbox inputSandbox)
	{
		sandbox = inputSandbox;
	}

	public IList<SandboxError> CheckMeasureFormulaSemantics(string measureName, string associatedTable, string formula)
	{
		//IL_00e0: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WITH MEASURE '");
		stringBuilder.Append(associatedTable);
		stringBuilder.Append("'[");
		if (sandbox.NameValidators.MeasureName().IsNameValid(measureName, out var error) || error == NameValidationError.DuplicatedName)
		{
			stringBuilder.Append(SandboxNameValidators.EscapeCharacters(measureName, ']'));
		}
		else
		{
			stringBuilder.Append(Guid.NewGuid().ToString());
		}
		stringBuilder.Append("]=");
		int length = stringBuilder.Length;
		stringBuilder.Append(formula);
		stringBuilder.Append(" SELECT {} ON 0 FROM [");
		stringBuilder.Append(sandbox.ModelName);
		stringBuilder.Append("]");
		using (new GeminiAdomdCommand())
		{
			try
			{
				sandbox.AdomdConnectionManager.ExecuteCellSet(stringBuilder.ToString());
			}
			catch (AdomdConnectionException)
			{
				return new List<SandboxError>();
			}
			catch (AdomdErrorResponseException ex2)
			{
				AdomdErrorResponseException ex3 = ex2;
				List<SandboxError> list = new List<SandboxError>(ex3.Errors.Count);
				Enumerator enumerator = ex3.Errors.GetEnumerator();
				while (((Enumerator)(ref enumerator)).MoveNext())
				{
					AdomdError current = ((Enumerator)(ref enumerator)).Current;
					list.Add(GetSandboxErrorFromAdomdError(current, length, formula.Length));
				}
				return list;
			}
		}
		return new List<SandboxError>();
	}

	public IList<SandboxError> CheckDAXExpressionRoleFilterFormulaSemantics(string tableName, string formula)
	{
		//IL_007d: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Evaluate ");
		stringBuilder.AppendLine("Filter");
		stringBuilder.AppendLine("(");
		stringBuilder.AppendLine(tableName + ",");
		stringBuilder.AppendLine(formula);
		stringBuilder.AppendLine(")");
		using (new GeminiAdomdCommand())
		{
			try
			{
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(stringBuilder.ToString());
				try
				{
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (AdomdErrorResponseException ex)
			{
				AdomdErrorResponseException ex2 = ex;
				List<SandboxError> list = new List<SandboxError>(ex2.Errors.Count);
				Enumerator enumerator = ex2.Errors.GetEnumerator();
				while (((Enumerator)(ref enumerator)).MoveNext())
				{
					AdomdError current = ((Enumerator)(ref enumerator)).Current;
					list.Add(new SandboxError(null, null, null, RemoveLocationFromMessage(current.Message), 0L));
				}
				return list;
			}
			catch (AdomdConnectionException)
			{
				return new List<SandboxError>();
			}
		}
		return new List<SandboxError>();
	}

	public IList<SandboxError> CheckDAXExpressionRoleFilterForBoolean(string tableName, string formula)
	{
		//IL_0121: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		string text = Guid.NewGuid().ToString();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Evaluate");
		stringBuilder.AppendLine("AddColumns");
		stringBuilder.AppendLine("(");
		stringBuilder.AppendLine("'" + tableName + "',");
		stringBuilder.AppendLine("\"" + text + "\",");
		stringBuilder.AppendLine(formula);
		stringBuilder.AppendLine(")");
		_ = stringBuilder.Length;
		using (new GeminiAdomdCommand())
		{
			try
			{
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(stringBuilder.ToString(), null, CommandBehavior.SchemaOnly);
				try
				{
					DataTable schemaTable = val.GetSchemaTable();
					DataRow[] array = schemaTable.Select("ColumnName='[" + text + "]'");
					if ((Type)array[0]["DataType"] != typeof(bool))
					{
						List<SandboxError> list = new List<SandboxError>();
						list.Add(new SandboxError(StorageSR.RoleLeveSecurity_DAXExpression_ShouldBe_Boolean));
						return list;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (AdomdConnectionException)
			{
				return new List<SandboxError>();
			}
			catch (AdomdErrorResponseException ex2)
			{
				AdomdErrorResponseException ex3 = ex2;
				List<SandboxError> list2 = new List<SandboxError>(ex3.Errors.Count);
				Enumerator enumerator = ex3.Errors.GetEnumerator();
				while (((Enumerator)(ref enumerator)).MoveNext())
				{
					AdomdError current = ((Enumerator)(ref enumerator)).Current;
					list2.Add(new SandboxError(null, null, null, RemoveLocationFromMessage(current.Message), 0L));
				}
				return list2;
			}
		}
		return new List<SandboxError>();
	}

	[DllImport("msmdlocal_xl.dll", CharSet = CharSet.Auto)]
	private static extern int MSMDParseXLFormulaExpression(int lcid, [MarshalAs(UnmanagedType.BStr)] string expression, out uint startLine, out uint startCol, out uint endLine, out uint endCol, [MarshalAs(UnmanagedType.BStr)] out string errorMsg);

	public static bool CheckFormulaSyntax(string formula, out SandboxError error)
	{
		if (!CheckExpression(formula, out error))
		{
			return false;
		}
		if (MSMDParseXLFormulaExpression(Thread.CurrentThread.CurrentUICulture.LCID, formula, out var startLine, out var startCol, out var endLine, out var endCol, out var errorMsg) == 0)
		{
			return true;
		}
		error = GetSandboxErrorFromParseError(errorMsg, (int)startLine, (int)startCol, (int)endLine, (int)endCol);
		return false;
	}

	public static bool CheckExpression(string expression, out SandboxError error)
	{
		error = null;
		int length = expression.Length;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		for (int i = 0; i < length; i++)
		{
			bool flag4 = false;
			int start = 0;
			char c = expression[i];
			if (c == '"')
			{
				if (flag2)
				{
					continue;
				}
				if (!flag3)
				{
					flag = !flag;
					continue;
				}
				flag4 = true;
				start = i;
			}
			if (flag)
			{
				continue;
			}
			if (c == '[' || c == ']')
			{
				if ((c != ']' || flag2) && !flag3)
				{
					if (c != '[' || !flag2)
					{
						if (i + 1 < length && c == ']' && expression[i + 1] == ']')
						{
							i++;
						}
						else
						{
							flag2 = !flag2;
						}
					}
					continue;
				}
				flag4 = true;
				start = i;
			}
			if (!flag2)
			{
				if (c == '\'')
				{
					flag3 = !flag3;
				}
				else if (flag4)
				{
					error = new SandboxError(null, null, new SandboxError.ErrorLocation(start, 1), StorageSR.FormulaContainsInvalidCharacter(c), 0L);
					return false;
				}
			}
		}
		return true;
	}

	private static SandboxError GetSandboxErrorFromParserException(Exception parserException)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(StorageSR.SyntaxErrorFromParser);
		stringBuilder.AppendLine(RemoveLocationFromMessage(parserException.Message));
		return new SandboxError(null, null, null, stringBuilder.ToString(), 0L);
	}

	private static SandboxError GetSandboxErrorFromParseError(string errorMsg, int startLine, int startCol, int endLine, int endCol)
	{
		SandboxError.ErrorLocation errLocation = new SandboxError.ErrorLocation(startCol - 1, endCol - startCol + 1);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(StorageSR.SyntaxErrorFromParser);
		stringBuilder.AppendLine(RemoveLocationFromMessage(errorMsg));
		return new SandboxError(null, null, errLocation, stringBuilder.ToString(), 0L);
	}

	private static SandboxError GetSandboxErrorFromAdomdError(AdomdError adomdError, int formulaStartOffset, int formulaLength)
	{
		SandboxError.ErrorLocation errLocation;
		if (adomdError.Location != null)
		{
			int num = adomdError.Location.LineOffset + adomdError.Location.StartColumn - 1;
			int num2 = Math.Max(num - formulaStartOffset, 0);
			int len = Math.Min(adomdError.Location.TextLength, formulaLength - num2);
			errLocation = new SandboxError.ErrorLocation(num2, len);
		}
		else
		{
			errLocation = null;
		}
		return new SandboxError(null, null, errLocation, RemoveLocationFromMessage(adomdError.Message), 0L);
	}

	private static string RemoveLocationFromMessage(string message)
	{
		if (!message.StartsWith("Query (", StringComparison.Ordinal))
		{
			return message;
		}
		int num = message.IndexOf(")", StringComparison.Ordinal);
		if (num == -1)
		{
			return message;
		}
		string text = message.Substring(num + ")".Length);
		return text.TrimStart(' ', ':', '\t', '\n');
	}

	private static void BackEndUnloader_Unloading(object sender, EventArgs e)
	{
		if (parser != null)
		{
			try
			{
				parser.Dispose();
			}
			catch (Exception)
			{
			}
			parser = null;
		}
	}
}
