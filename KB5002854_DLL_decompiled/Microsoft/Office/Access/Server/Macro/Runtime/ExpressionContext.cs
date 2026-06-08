using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

internal class ExpressionContext : IAbstractSyntaxTreeCalculationContext
{
	private const string IsInsert = "IsInsert";

	private const string MacroRestartedVariableName = "MacroRestarted";

	private const string ReturnVars = "ReturnVars";

	private SPWeb m_web;

	private MacroExecutionContext m_executionContext;

	public static char[] DotSeparator = new char[1] { '.' };

	public static char[] BangSeparator = new char[1] { '!' };

	public bool RequestIndividualProperties => false;

	public bool RethrowPropertyFunctionValueException => true;

	public SPUser CurrentUser => null;

	public int ExpressionLocale => m_web.GetAccessDataLCID();

	public int ExpressionCollationLocale => DataUtilities.CollationLCIDFromWeb(m_web);

	internal MacroExecutionContext ExecutionContext => m_executionContext;

	internal SPWeb Web => m_web;

	public ExpressionContext(SPWeb web, MacroExecutionContext executionContext)
	{
		m_executionContext = executionContext;
		m_web = web;
	}

	public object GetCollectionItem(string name)
	{
		return GetPropertyValue(name);
	}

	public object GetPropertyValue(string name)
	{
		object result = null;
		TryGetPropertyValue(name, out result, throwOnNotFound: true);
		return result;
	}

	internal static string ValueToStringForExpression(object value, int locale)
	{
		string result = string.Empty;
		if (value != null)
		{
			Type type = value.GetType();
			if (type.Equals(typeof(string)))
			{
				result = (value as string).Replace("\"", "\"\"");
				result = "\"" + result + "\"";
			}
			else if (type.Equals(typeof(DateTime)))
			{
				DateTime dateTime = (DateTime)value;
				result = string.Format(CultureInfo.GetCultureInfo(locale), "DateTime({0}, {1}, {2}, {3}, {4}, {5})", dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
			}
			else if (type.Equals(typeof(double)))
			{
				result = ((double)value).ToString(CultureInfo.GetCultureInfo(locale));
			}
			else if (type.Equals(typeof(int)))
			{
				result = ((int)value).ToString(CultureInfo.GetCultureInfo(locale));
			}
			else if (type.Equals(typeof(bool)))
			{
				result = ((bool)value).ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				ULS.ShipAssertTag(1731688757u, ULSCat.msoulscat_ACCSRV14_Data, false, "ExpressionContext.ValueToStringForExpression: Unexpected type: '{0}'; Value: '{1}'", type.FullName, value);
			}
		}
		else
		{
			result = "#NULL!";
		}
		return result;
	}

	internal static string[] SplitVariableName(string variableName, char[] separator)
	{
		string[] array = variableName.Split(separator, 2, StringSplitOptions.None);
		if (array == null || array.Length == 0 || array.Length > 2)
		{
			ULS.SendTraceTag(880441395u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "name is expected to be either in the form 'alias.field' or 'field'");
			throw MacroExecutionException.CreateMacroExecutionException(-8990, AccessServerMessageId.MacroExecutionException_WrongExpressionVariableFormat, variableName);
		}
		array[0] = StringUtilities.Unbracket(array[0].Trim());
		if (array.Length == 2)
		{
			string[] array2 = array[1].Split(separator, StringSplitOptions.None);
			StringBuilder stringBuilder = new StringBuilder();
			array[1] = null;
			for (int i = 0; i < array2.Length; i++)
			{
				stringBuilder.Append(StringUtilities.Unbracket(array2[i].Trim()));
				if (i != array2.Length - 1)
				{
					stringBuilder.Append(separator);
				}
			}
			array[1] = stringBuilder.ToString();
		}
		return array;
	}

	internal bool TryGetPropertyValue(string name, out object result)
	{
		return TryGetPropertyValue(name, out result, throwOnNotFound: false);
	}

	internal bool TryGetParamOrVariableValue(string propertyName, out object result)
	{
		bool result2 = false;
		result = null;
		MacroExecutionContextFrame macroExecutionContextFrame = m_executionContext.Stack.Peek();
		if (macroExecutionContextFrame.Locals.ContainsKey(propertyName))
		{
			result = macroExecutionContextFrame.Locals[propertyName];
			result2 = true;
		}
		else if (macroExecutionContextFrame.Parameters != null && macroExecutionContextFrame.Parameters.ContainsKey(propertyName))
		{
			result = macroExecutionContextFrame.Parameters[propertyName];
			result2 = true;
		}
		return result2;
	}

	internal bool TryGetReturnValue(string name, out object result)
	{
		bool result2 = false;
		result = null;
		string[] array = SplitVariableName(name, BangSeparator);
		if (array.Length == 2 && array[0] == "ReturnVars")
		{
			MacroExecutionContextFrame macroExecutionContextFrame = m_executionContext.Stack.Peek();
			if (macroExecutionContextFrame.ReturnVarsReceived != null && macroExecutionContextFrame.ReturnVarsReceived.ContainsKey(array[1]))
			{
				result = macroExecutionContextFrame.ReturnVarsReceived[array[1]];
				result2 = true;
			}
		}
		return result2;
	}

	private bool TryGetPropertyValue(string name, out object result, bool throwOnNotFound)
	{
		bool flag = false;
		result = null;
		ItemStackEntryBase itemStackEntryBase = null;
		string text = null;
		string text2 = null;
		if (TryGetReturnValue(name, out result))
		{
			return true;
		}
		string[] array = SplitVariableName(name, DotSeparator);
		if (array.Length == 1)
		{
			text = array[0];
			if (text == "IsInsert")
			{
				if (m_executionContext.Operation == BeforeEventOperation.Insert)
				{
					result = true;
					flag = true;
				}
				else if (m_executionContext.Operation == BeforeEventOperation.Update)
				{
					result = false;
					flag = true;
				}
				else if (throwOnNotFound)
				{
					throw MacroExecutionException.CreateMacroExecutionException(-8987, AccessServerMessageId.MacroExecutionException_CannotFindVariableOrParam, "IsInsert");
				}
			}
			else if (text == "MacroRestarted")
			{
				result = m_executionContext.MacroRestarted > 0;
				flag = true;
			}
		}
		else
		{
			text2 = array[0];
			text = array[1];
		}
		if (!flag)
		{
			if (text2 == null)
			{
				flag = TryGetParamOrVariableValue(text, out result);
			}
			if (!flag)
			{
				itemStackEntryBase = m_executionContext.GetItemStackEntry(m_web, text2);
				if (itemStackEntryBase != null)
				{
					flag = itemStackEntryBase.TryGetFieldValue(m_web, text, out result);
				}
				else if (array.Length > 1 && throwOnNotFound)
				{
					throw MacroExecutionException.CreateMacroExecutionException(-8992, AccessServerMessageId.MacroExecutionException_CannotFindItemWithAlias, array[0]);
				}
			}
			if (!flag && throwOnNotFound)
			{
				if (array.Length == 1)
				{
					throw MacroExecutionException.CreateMacroExecutionException(-8987, AccessServerMessageId.MacroExecutionException_CannotResolveIdentifier, text);
				}
				throw MacroExecutionException.CreateMacroExecutionException(-8987, AccessServerMessageId.MacroExecutionException_CannotFindField, text);
			}
		}
		return flag;
	}
}
