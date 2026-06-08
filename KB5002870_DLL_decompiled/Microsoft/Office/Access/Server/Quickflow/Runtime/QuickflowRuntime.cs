using System;
using System.Globalization;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Quickflow.Runtime;

internal abstract class QuickflowRuntime
{
	public static void RaiseError(QuickflowContext context, string errorNumber, string errorDescription)
	{
		if (!context.ShouldExecute)
		{
			return;
		}
		try
		{
			int errorNumber2 = MacroExecutionHelper.EvaluateActionArgumentAsInt(errorNumber, context.Web, context.ExecContext);
			string errorDescription2 = ((errorDescription != null) ? MacroExecutionHelper.EvaluateActionArgumentAsString(errorDescription, context.Web, context.ExecContext) : StringManager.GetString(StringManager.StringId.Validation_DefaultValidationMessage, StringManager.EncodingType.NoEncoding));
			context.ExecContext.MacroError.RaiseError(context.MacroName, new ValidationException(errorNumber2, errorDescription2));
			if (context.OnErrorBehavior == OnErrorBehavior.OnErrorFail)
			{
				context.ShouldStop = true;
			}
			else
			{
				context.ExecContext.MacroError.MarkErrorAsHandled();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1664250721u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception executing RaiseError with number '{0}' and description '{1}' in macro '{2}'.", errorNumber, errorDescription, context.MacroName);
			HandleExecutionException(context, ex);
		}
	}

	public static void ClearMacroError(QuickflowContext context)
	{
		if (context.ShouldExecute)
		{
			try
			{
				context.ExecContext.MacroError.ClearError();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1664250722u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception in ClearError in macro '{0}'", context.MacroName);
				HandleExecutionException(context, ex);
			}
		}
	}

	public static void SetField(QuickflowContext context, string field, string value)
	{
		if (context.ShouldExecute)
		{
			try
			{
				MacroExecutionHelper.SetField(context.Web, context.ExecContext, field, value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667657272u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception in SetField in macro '{0}' trying to set field '{1}' to value '{2}'.", context.MacroName, field, value);
				HandleExecutionException(context, ex);
			}
		}
	}

	public static bool EvaluateIfCondition(QuickflowContext context, string conditionExpression)
	{
		bool result = true;
		if (context.ShouldExecute)
		{
			try
			{
				result = ConditionExpressionEvaluator.EvaluateBooleanExpression(context.Web, context.ExecContext, conditionExpression);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651061811u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception trying to evaluate if condition '{0}' in macro '{1}'. Exception: {2}", conditionExpression, context.MacroName, ex);
				HandleExecutionException(context, ex);
			}
		}
		return result;
	}

	public static void OnError(QuickflowContext context, OnErrorBehavior onErrorBehavior)
	{
		if (context.ShouldExecute)
		{
			context.OnErrorBehavior = onErrorBehavior;
		}
	}

	public static void StopMacro(QuickflowContext context)
	{
		if (context.ShouldExecute)
		{
			context.ShouldStop = true;
		}
	}

	public static void SetLocalVar(QuickflowContext context, string name, string value)
	{
		if (context.ShouldExecute)
		{
			try
			{
				MacroExecutionHelper.SetLocalVar(context.Web, context.ExecContext, name, value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651061812u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception in SetLocalVar trying to set local '{0}' to '{1}' in macro '{2}'", name, value, context.MacroName);
				HandleExecutionException(context, ex);
			}
		}
	}

	public static void BeginLookupRecordBlock(QuickflowContext context, string alias, string reference, string whereCondition)
	{
		if (!context.ShouldExecute)
		{
			return;
		}
		try
		{
			string whereCondition2 = whereCondition;
			if (!string.IsNullOrEmpty(whereCondition))
			{
				whereCondition2 = MacroExecutionHelper.ResolveVariablesInExpression(context.Web, context.ExecContext, whereCondition, alias);
			}
			if (alias == null || string.IsNullOrEmpty(alias.Trim()))
			{
				alias = reference;
			}
			using (new DataMacroHttpContext(context.Web, context.ExecContext.MacroLimit, context.ExecContext.SessionId))
			{
				QueryItemStackEntry queryItemStackEntry = new QueryItemStackEntry(context.Web, reference, alias, whereCondition2);
				if (queryItemStackEntry.ReturnedRows)
				{
					context.ExecContext.ItemStack.Push(queryItemStackEntry, isForEachRecord: false);
				}
				else
				{
					context.ExitLookupRecord = true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667708983u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception in the beginning of LookupRecord block on item with alias '{0}', list name  '{1}', WhereCondition '{2}' in macro '{3}'", alias, reference, whereCondition, context.MacroName);
			HandleExecutionException(context, ex);
		}
	}

	public static void EndLookupRecordBlock(QuickflowContext context)
	{
		if (context.ShouldExecute)
		{
			try
			{
				context.ExecContext.ItemStack.Pop();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667708984u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "End LookupRecord failure. Macro name: '{0}'", context.MacroName);
				HandleExecutionException(context, ex);
			}
		}
		context.ExitLookupRecord = false;
	}

	private static void HandleExecutionException(QuickflowContext context, Exception ex)
	{
		if (!(ex is AccessServerMessageIdException))
		{
			ULS.SendExceptionTag(5275745u, ULSCat.msoulscat_ACCSRV14_Data, ex, "QuickflowRuntime.HandleExecutionException: Unexpected error during quickflow execution.");
		}
		if (ex is ValidationException)
		{
			throw ex;
		}
		if (context.OnErrorBehavior != OnErrorBehavior.OnErrorFail)
		{
			return;
		}
		string text = string.Empty;
		int num = -20324;
		if (ex is AccessServerMessageIdException)
		{
			text = ex.Message;
			if (ex is MacroExecutionException ex2)
			{
				num = ex2.ErrorNumber;
			}
		}
		string format = StringManager.GetString(StringManager.StringId.ValidationException_ValidationMacroError, StringManager.EncodingType.NoEncoding);
		RaiseError(context, num.ToString(new CultureInfo(context.Web.GetAccessDataLCID())), string.Format(CultureInfo.CurrentCulture, format, new object[1] { text }));
	}
}
