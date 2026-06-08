using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ConditionExpressionEvaluator
{
	public static bool EvaluateBooleanExpression(WorkflowContext context, string listId, int listItem, MacroExecutionContext executionContext, string expression)
	{
		bool result = false;
		try
		{
			if (executionContext == null || executionContext.Stack == null)
			{
				ULS.SendTraceTag(880441200u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "executionContext must have a valid Stack");
				throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
			}
			ExpressionContext expressionContext = new ExpressionContext(context.Web, executionContext);
			result = EvaluateExpressionAgainstContext(expressionContext, expression);
		}
		catch (Exception ex)
		{
			if (ex is AccessServerMessageIdException)
			{
				ULS.SendTraceTag(1700948531u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Recognized exception evaluating condition expression: '{0}'", ex.Message);
			}
			else
			{
				ULS.SendTraceTag(1700948532u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Exception evaluating condition expression: '{0}'. Exception: {1}", expression, ex);
			}
			MacroExecutionContext.HandleActivityException(executionContext, ex, StringManager.StringId.DataMacroActionName_If, new List<string>(1) { expression }, -8084, AccessServerMessageId.MacroExecutionException_FailedToEvaluateExpression, expression);
		}
		return result;
	}

	internal static bool EvaluateBooleanExpression(SPWeb web, MacroExecutionContext executionContext, string expression)
	{
		if (executionContext == null || executionContext.Stack == null)
		{
			ULS.SendTraceTag(913272372u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "executionContext must have a valid Stack");
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_ExecutionFailed);
		}
		ExpressionContext expressionContext = new ExpressionContext(web, executionContext);
		return EvaluateExpressionAgainstContext(expressionContext, expression);
	}

	private static bool EvaluateExpressionAgainstContext(ExpressionContext expressionContext, string expression)
	{
		object obj;
		try
		{
			obj = MacroExecutionContext.EvaluateExpression(expressionContext, expression);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1650948659u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Failed to evaluate expression '{0}'. Exception: {1}", expression, ex);
			throw;
		}
		if (obj == null)
		{
			return false;
		}
		if (obj.GetType() == typeof(AbstractSyntaxTreeInternalError))
		{
			ULS.SendTraceTag(912549687u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Unexpected error evaluating the expression '{0}' with value '{1}'", expression, obj);
			throw MacroExecutionException.CreateMacroExecutionException(-8084, AccessServerMessageId.MacroExecutionException_KnownExpressionEvaluationErrorCode, expression, obj);
		}
		bool result = false;
		if (bool.TryParse(obj.ToString(), out result))
		{
			return result;
		}
		int result2 = 0;
		if (int.TryParse(obj.ToString(), out result2))
		{
			if (result2 != 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
