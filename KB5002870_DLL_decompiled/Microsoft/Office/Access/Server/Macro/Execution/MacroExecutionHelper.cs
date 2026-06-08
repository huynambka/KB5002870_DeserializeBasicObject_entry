using System;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal static class MacroExecutionHelper
{
	private const string FullNameFormat = "[{0}].[{1}]";

	internal static void SetField(SPWeb web, MacroExecutionContext executionContext, string fieldName, string expression)
	{
		string alias = null;
		string[] array = ExpressionContext.SplitVariableName(fieldName, ExpressionContext.DotSeparator);
		ULS.SendTraceTag(1731228208u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Setting field: FieldName '{0}', Expression '{1}', MacroName '{2}', MacroInstanceId '{3}'.", fieldName, expression, executionContext.MacroName, executionContext.MacroInstanceId);
		if (array.Length == 1)
		{
			fieldName = array[0];
		}
		else
		{
			alias = array[0];
			fieldName = array[1];
		}
		ItemStackEntryBase itemStackEntry = executionContext.GetItemStackEntry(web, alias);
		if (itemStackEntry == null)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8992, AccessServerMessageId.MacroExecutionException_CannotFindItemWithAlias, FormatAliasArgument(alias));
		}
		IModifiableItemStackEntry modifiableItemStackEntry = itemStackEntry as IModifiableItemStackEntry;
		DataItemStackEntry dataItemStackEntry = itemStackEntry as DataItemStackEntry;
		if (modifiableItemStackEntry == null || (dataItemStackEntry != null && !dataItemStackEntry.UnlockedForEdit))
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8420, AccessServerMessageId.MacroExecutionException_CannotUpdateReadOnlyItem, FormatAliasArgument(alias));
		}
		modifiableItemStackEntry.SetFieldValue(fieldName, MacroExecutionContext.EvaluateExpression(web, executionContext, expression));
	}

	internal static XElement GetXElementFromXml(string parameters)
	{
		XElement xElement = null;
		using StringReader textReader = new StringReader(parameters);
		return XElement.Load(textReader);
	}

	internal static DataMacroInstanceState GetMacroInstance(MacroExecutionContext executionContext)
	{
		DataMacroInstanceState instance = null;
		DataMacrosHelper.GetMacroStateDelegate(executionContext.SessionId, executionContext.MacroInstanceId, out instance);
		return instance;
	}

	internal static string ResolveQuery(SPWeb web, MacroExecutionContext executionContext, string query)
	{
		XElement xElementFromXml = GetXElementFromXml(query);
		XNamespace xNamespace = "http://schemas.microsoft.com/office/accessservices/2009/11/application";
		string text = null;
		foreach (XElement item in xElementFromXml.Descendants(xNamespace + "Restriction"))
		{
			text = ResolveVariablesInExpression(web, executionContext, item.Value.Trim(), null);
			item.Value = text;
		}
		return xElementFromXml.ToString();
	}

	internal static void SetLocalVar(SPWeb web, MacroExecutionContext executionContext, string name, string value)
	{
		string key = StringUtilities.Unbracket(name);
		object value2 = MacroExecutionContext.EvaluateExpression(web, executionContext, value);
		MacroExecutionContextFrame macroExecutionContextFrame = executionContext.Stack.Peek();
		if (macroExecutionContextFrame.Locals.ContainsKey(key))
		{
			macroExecutionContextFrame.Locals[key] = value2;
		}
		else
		{
			macroExecutionContextFrame.Locals.Add(key, value2);
		}
	}

	internal static void SetReturnVar(SPWeb web, MacroExecutionContext executionContext, string name, string value)
	{
		string text = StringUtilities.Unbracket(name);
		object obj = MacroExecutionContext.EvaluateExpression(web, executionContext, value);
		if (obj is string { Length: >2048 })
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8434, AccessServerMessageId.MacroExecutionException_ReturnVarTooLong, name, 2048);
		}
		MacroExecutionContextFrame macroExecutionContextFrame = executionContext.Stack.Peek();
		if (macroExecutionContextFrame.ReturnVarsBlock.ContainsKey(text))
		{
			macroExecutionContextFrame.ReturnVarsBlock[text] = obj;
			return;
		}
		if (!DataUtilities.IsObjectNameValid(text, isSystemQuery: false))
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8433, AccessServerMessageId.MacroExecutionException_InvalidReturnVarName);
		}
		if (macroExecutionContextFrame.ReturnVarsBlock.Count >= 255)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-20343, AccessServerMessageId.MacroExecutionException_TooManyReturnVars);
		}
		macroExecutionContextFrame.ReturnVarsBlock.Add(text, obj);
	}

	internal static string FormatAliasArgument(string alias)
	{
		string result = alias;
		if (string.IsNullOrEmpty(alias))
		{
			result = StringManager.GetString(StringManager.StringId.MacroItemAlias_AliasNotSpecified, StringManager.EncodingType.NoEncoding);
		}
		return result;
	}

	internal static string ResolveVariablesInExpression(SPWeb web, MacroExecutionContext executionContext, string expression, string alias)
	{
		string text = null;
		ULS.SendTraceTag(1731228209u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Resolving variables in expression: Expression '{0}', MacroName '{1}', MacroInstanceId '{2}'.", expression, executionContext.MacroName, executionContext.MacroInstanceId);
		MacroVariableNameResolver macroVariableNameResolver = new MacroVariableNameResolver(new ExpressionContext(web, executionContext), alias);
		object result = null;
		if (!AbstractSyntaxTreeNode.CreateTree(null, 0, expression, null, out result))
		{
			ULS.SendTraceTag(1667708979u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "ForEachRecordActivity.Execute: Failed to parse restriction into an AST.");
			throw MacroExecutionException.CreateMacroExecutionException(-8997, AccessServerMessageId.MacroExecutionException_FailedToResolveExpression, expression);
		}
		if (!(result is AbstractSyntaxTreeNode node))
		{
			ULS.SendTraceTag(1667708980u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "ForEachRecordActivity.Execute: Successfully created AST but root node was invalid.");
			throw MacroExecutionException.CreateMacroExecutionException(-8997, AccessServerMessageId.MacroExecutionException_FailedToResolveExpression, expression);
		}
		return macroVariableNameResolver.GetExpression(node);
	}

	internal static void LogActivityFailureIntoUls(Exception ex, string ulsFormat, params object[] ulsArgs)
	{
		if (ex is AccessServerMessageIdException)
		{
			ULS.SendTraceTag(1700948529u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, ulsFormat + ". Exception message: " + ex.Message, ulsArgs);
		}
		else
		{
			ULS.SendExceptionTag(1700948530u, ULSCat.msoulscat_ACCSRV14_Data, ex, ulsFormat, ulsArgs);
		}
	}

	internal static int EvaluateActionArgumentAsInt(string argumentValue, SPWeb web, MacroExecutionContext macroExecutionContext)
	{
		int result = 0;
		if (argumentValue == null)
		{
			result = 0;
		}
		else
		{
			ULS.SendTraceTag(1731228210u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Evaluating argument as integer: Value '{0}', MacroName '{1}', MacroInstanceId '{2}'.", argumentValue, macroExecutionContext.MacroName, macroExecutionContext.MacroInstanceId);
			object obj = EvaluateActionArgument(argumentValue, web, macroExecutionContext);
			if (obj == null)
			{
				result = 0;
			}
			else if (obj is int || obj is double)
			{
				result = (int)(double)obj;
			}
			else
			{
				string s = obj as string;
				if (obj != null)
				{
					if (!double.TryParse(s, NumberStyles.Number, web.Locale, out var result2))
					{
						throw MacroExecutionException.CreateMacroExecutionException(-8405, AccessServerMessageId.MacroExecutionException_IntegerExpressionExpected, argumentValue);
					}
					result = (int)result2;
				}
			}
		}
		return result;
	}

	internal static object GetCalculatedFieldValue(string calculatedValue)
	{
		object obj = null;
		int num = calculatedValue.IndexOf(";#", StringComparison.Ordinal);
		string text = calculatedValue.Substring(0, num);
		string text2 = calculatedValue.Substring(num + ";#".Length);
		ULS.SendTraceTag(1731228211u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Converting calculated value: Value '{0}', Type '{1}'.", text2, text);
		if (text.Equals("float", StringComparison.OrdinalIgnoreCase))
		{
			double result = 0.0;
			if (double.TryParse(text2, out result))
			{
				return result;
			}
			ULS.SendTraceTag(1698182961u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "We expected a float as a result of calculated column value, but failed to parse it: Value '{0}'", text2);
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		if (text.Equals("datetime", StringComparison.OrdinalIgnoreCase))
		{
			DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text2);
			return dateTime;
		}
		if (text.Equals("boolean", StringComparison.OrdinalIgnoreCase))
		{
			bool flag = false;
			if (text2.Equals("true", StringComparison.OrdinalIgnoreCase) || text2.Equals("1", StringComparison.OrdinalIgnoreCase) || text2.Equals("-1", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}
		if (text.Equals("error", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return text2;
	}

	internal static string EvaluateActionArgumentAsString(string argumentValue, SPWeb web, MacroExecutionContext macroExecutionContext)
	{
		string text = argumentValue;
		object obj = EvaluateActionArgument(argumentValue, web, macroExecutionContext);
		ULS.SendTraceTag(1731228212u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Evaluating argument: Value '{0}', MacroName '{1}', MacroInstanceId '{2}'.", argumentValue, macroExecutionContext.MacroName, macroExecutionContext.MacroInstanceId);
		if (obj == null)
		{
			text = string.Empty;
		}
		else if (obj is string text2)
		{
			text = text2;
		}
		else if (obj is DateTime dateTime)
		{
			text = dateTime.ToString(web.Locale);
		}
		else if (obj is int num)
		{
			text = num.ToString(web.Locale);
		}
		else if (obj is double num2)
		{
			text = num2.ToString(web.Locale);
		}
		else if (obj is bool)
		{
			text = ((!(bool)obj) ? StringManager.GetString(StringManager.StringId.ConstantValue_BooleanFalse) : StringManager.GetString(StringManager.StringId.ConstantValue_BooleanTrue));
		}
		ULS.SendTraceTag(1731228213u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Evaluated argument as string: Value '{0}' String '{1}', MacroName '{2}', MacroInstanceId '{3}'.", argumentValue, text, macroExecutionContext.MacroName, macroExecutionContext.MacroInstanceId);
		return text;
	}

	internal static SPFieldUrlValue ConvertToUrlValue(object accessUrlValue, CultureInfo locale)
	{
		SPFieldUrlValue val = null;
		string text = accessUrlValue as string;
		if (text == null)
		{
			text = Convert.ChangeType(accessUrlValue, typeof(string), locale) as string;
		}
		return DataUtilities.ConvertToUrlValue(text);
	}

	internal static object CoerceValueToFieldType(CultureInfo locale, Type destinationType, string fieldOrParamName, object value)
	{
		if (value == null)
		{
			return null;
		}
		object obj = value;
		bool flag = value is bool;
		bool flag2 = value is DateTime;
		bool flag3 = IsValueANumber(value);
		try
		{
			if (destinationType == typeof(SPFieldUrlValue))
			{
				if (flag3 || flag2)
				{
					throw new InvalidCastException();
				}
				return ConvertToUrlValue(value, locale);
			}
			if (destinationType == typeof(DateTime) && flag3)
			{
				return DateTime.FromOADate(Convert.ToDouble(value, CultureInfo.InvariantCulture));
			}
			if ((destinationType == typeof(double) || destinationType == typeof(int)) && flag2)
			{
				return ((DateTime)value).ToOADate();
			}
			if ((destinationType == typeof(string) && (flag3 || flag2)) || ((destinationType == typeof(int) || destinationType == typeof(double) || destinationType == typeof(DateTime)) && value is string) || (destinationType == typeof(bool) && !flag) || (destinationType != typeof(bool) && flag))
			{
				throw new InvalidCastException();
			}
			return Convert.ChangeType(value, destinationType, locale);
		}
		catch (Exception ex)
		{
			if (ex is InvalidCastException || ex is FormatException || ex is OverflowException)
			{
				throw MacroExecutionException.CreateMacroExecutionException(-8978, AccessServerMessageId.MacroExecutionException_TypeMismatch, fieldOrParamName);
			}
			throw;
		}
	}

	internal static string FormatFullObjectName(string entityName, string objectName)
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[2]
		{
			StringUtilities.Unbracket(entityName),
			StringUtilities.Unbracket(objectName)
		});
	}

	internal static bool IsValueANumber(object value)
	{
		if (!(value is double))
		{
			return value is int;
		}
		return true;
	}

	private static object EvaluateActionArgument(string argumentValue, SPWeb web, MacroExecutionContext macroExecutionContext)
	{
		object obj = null;
		string text = argumentValue.Trim();
		if (text[0] == '=')
		{
			return MacroExecutionContext.EvaluateExpression(web, macroExecutionContext, argumentValue);
		}
		return text;
	}

	internal static void LogMacroRecursionLimitException(SPWeb web, MacroExecutionContext macroExecutionContext, string entryALias, Exception ex)
	{
		if (ex is MacroRecursionLimitException)
		{
			LogMacroErrorEvent(web, macroExecutionContext, -4001, StringManager.GetString(StringManager.StringId.MacroExecutionException_MacroRecursionLimitExceeded), StringManager.GetString(StringManager.StringId.DataMacroActionName_EditRecord) + " " + entryALias);
		}
	}

	internal static void LogMacroErrorEvent(SPWeb web, MacroExecutionContext macroExecutionContext, int errorNumber, string description, string context)
	{
		LoggingTable.LogEvent(web, LoggingCategory.Execution, AccessServerObjectType.Macro, macroExecutionContext.GetFullMacroName(), description, new Guid(macroExecutionContext.MacroInstanceId), errorNumber, context);
	}
}
