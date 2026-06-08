using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
public class MacroExecutionContext
{
	internal const string IdentityLocalVariableName = "LastCreateRecordIdentity";

	private const int MaxFrames = 20;

	private const int GeneralMacroExecutionErrorNumber = 1;

	private Stack<MacroExecutionContextFrame> m_stack;

	private ItemStack m_itemStack;

	private int m_macroLimit;

	private int m_itemId = -1;

	private long m_creationTicks;

	private BeforeEventOperation m_beforeEventOperation;

	private MacroErrorItemStackEntry m_macroError;

	private string m_associatedistTitle;

	private string m_sessionId;

	private string m_macroInstanceId;

	private string m_macroName;

	private int m_macroRestarted;

	private bool m_listItemsChanged;

	internal BeforeEventOperation Operation => m_beforeEventOperation;

	internal Stack<MacroExecutionContextFrame> Stack => m_stack;

	internal ItemStack ItemStack => m_itemStack;

	internal long CreationTicks => m_creationTicks;

	internal string AssociatedListTitle => m_associatedistTitle;

	internal string MacroName => m_macroName;

	internal int MacroLimit
	{
		get
		{
			return m_macroLimit;
		}
		set
		{
			m_macroLimit = value;
		}
	}

	internal int ItemID => m_itemId;

	internal string SessionId => m_sessionId;

	internal MacroErrorItemStackEntry MacroError => m_macroError;

	public string MacroInstanceId => m_macroInstanceId;

	internal int MacroRestarted => m_macroRestarted;

	internal bool ListItemsChanged
	{
		get
		{
			return m_listItemsChanged;
		}
		set
		{
			m_listItemsChanged = value;
		}
	}

	public MacroExecutionContext(string rootListTitle, StringComparer comparer, BeforeEventOperation beforeEventOperation)
		: this(rootListTitle, comparer)
	{
		m_associatedistTitle = rootListTitle;
		m_beforeEventOperation = beforeEventOperation;
	}

	public MacroExecutionContext(string rootListTitle, StringComparer comparer, WorkflowInitiationData initData)
		: this(rootListTitle, comparer)
	{
		if (initData == null)
		{
			throw new ArgumentNullException("initData");
		}
		m_macroInstanceId = initData.MacroInstanceId;
		m_macroLimit = initData.MacroLimit;
		m_itemId = initData.ItemID;
		m_sessionId = initData.SessionId;
		m_macroName = initData.MacroName;
	}

	private MacroExecutionContext(string listTitle, StringComparer comparer)
	{
		m_stack = new Stack<MacroExecutionContextFrame>(20);
		m_itemStack = new ItemStack();
		m_creationTicks = DateTime.Now.Ticks;
		m_associatedistTitle = listTitle;
		m_macroError = new MacroErrorItemStackEntry(comparer);
		m_itemStack.Push(m_macroError, isForEachRecord: false);
	}

	internal void PushInitialFrame(StringComparer comparer, Dictionary<string, object> parameters)
	{
		MacroExecutionContextFrame item = new MacroExecutionContextFrame(parameters, comparer);
		m_stack.Push(item);
	}

	internal static void HandleActivityException(MacroExecutionContext macroExecutionContext, Exception innerException, StringManager.StringId actionNameStringId, List<string> actionArguments, int errorNumber, AccessServerMessageId defaultMessageId, params object[] defaultMessageFormatArgs)
	{
		MacroExecutionException ex = MacroExecutionException.CreateMacroExecutionException(innerException, actionNameStringId, actionArguments, errorNumber, defaultMessageId, defaultMessageFormatArgs);
		HandleActivityException(ex, macroExecutionContext);
	}

	internal static void HandleActivityException(MacroExecutionException ex, MacroExecutionContext macroExecutionContext)
	{
		try
		{
			macroExecutionContext.MacroError.RaiseError(macroExecutionContext.GetFullMacroName(), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(926251369u, ULSCat.msoulscat_ACCSRV14_Data, ex2, "HandleActivityException has thrown an exception.");
		}
	}

	internal void EnsureNoEditableEntry(StringManager.StringId actionName)
	{
		if (ItemStack.IsEditOperation())
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8418, AccessServerMessageId.MacroExecutionException_OperationNotAllowedInEditRecordBlock, actionName);
		}
	}

	internal ItemStackEntryBase GetItemStackEntry(SPWeb web, string alias)
	{
		ItemStackEntryBase itemStackEntryBase = ItemStack.FindItemWithAlias(alias);
		itemStackEntryBase?.EnsureInitialized(web, this);
		return itemStackEntryBase;
	}

	internal DataItemStackEntry GetModifiableItemStackEntry(SPWeb web, string alias)
	{
		if (!string.IsNullOrEmpty(alias))
		{
			alias = StringUtilities.Unbracket(alias.Trim());
		}
		DataItemStackEntry dataItemStackEntry = null;
		EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_EditRecord);
		ItemStackEntryBase itemStackEntry = GetItemStackEntry(web, alias);
		if (itemStackEntry == null)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8992, AccessServerMessageId.MacroExecutionException_CannotFindItemWithAlias, MacroExecutionHelper.FormatAliasArgument(alias));
		}
		if (itemStackEntry is MacroErrorItemStackEntry)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-20328, AccessServerMessageId.MacroExecutionException_NoDataContext);
		}
		if (!(itemStackEntry is DataItemStackEntry result))
		{
			throw MacroExecutionException.CreateMacroExecutionException(-8422, AccessServerMessageId.MacroExecutionException_CannotUpdateReadOnlyItem, MacroExecutionHelper.FormatAliasArgument(alias));
		}
		return result;
	}

	internal static object EvaluateExpression(ExpressionContext expressionContext, string expression)
	{
		ULS.SendTraceTag(1630615605u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Evaluating expression: '{0}'", expression);
		object result;
		try
		{
			AbstractSyntaxTreeExternalFunction[] functions = new AbstractSyntaxTreeExternalFunction[1]
			{
				new AbstractSyntaxTreeExternalFunction
				{
					Name = "Updated",
					RequiredArgumentCount = 1,
					OptionalArgumentCount = 0,
					Callback = delegate(object[] args, out CalcAstEvaluateType updatedEvalType, out object updatedEvalResult)
					{
						updatedEvalResult = false;
						updatedEvalType = CalcAstEvaluateType.Boolean;
						string text = (string)args[0];
						string objectName;
						string propertyName;
						if (!text.Contains("."))
						{
							objectName = expressionContext.ExecutionContext.AssociatedListTitle;
							propertyName = StringUtilities.Unbracket(text.Trim());
						}
						else
						{
							StringUtilities.ParseObjectAndProperty(text, out objectName, out propertyName);
						}
						if (!string.IsNullOrEmpty(objectName) && !objectName.Equals(expressionContext.ExecutionContext.AssociatedListTitle, StringComparison.CurrentCultureIgnoreCase) && !objectName.Equals("Old", StringComparison.CurrentCultureIgnoreCase))
						{
							throw MacroExecutionException.CreateMacroExecutionException(-20338, AccessServerMessageId.MacroExecutionException_InvalidUpdatedFunction, expressionContext.ExecutionContext.AssociatedListTitle);
						}
						BeforeEventOperation operation = expressionContext.ExecutionContext.Operation;
						if (operation == BeforeEventOperation.Insert || operation == BeforeEventOperation.Delete || (!string.IsNullOrEmpty(expressionContext.ExecutionContext.MacroName) && (expressionContext.ExecutionContext.MacroName.Equals("AfterInsert", StringComparison.OrdinalIgnoreCase) || expressionContext.ExecutionContext.MacroName.Equals("AfterDelete", StringComparison.OrdinalIgnoreCase))))
						{
							updatedEvalResult = true;
						}
						else if (objectName.Equals("Old", StringComparison.CurrentCultureIgnoreCase))
						{
							updatedEvalResult = false;
						}
						else
						{
							try
							{
								if (!expressionContext.TryGetPropertyValue(MacroExecutionHelper.FormatFullObjectName("Old", propertyName), out var result2))
								{
									ULS.SendTraceTag(1651849063u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Failed to retrieve column {0} from entry {1}", propertyName, "Old");
									throw MacroExecutionException.CreateMacroExecutionException(-20338, AccessServerMessageId.MacroExecutionException_InvalidUpdatedFunction, expressionContext.ExecutionContext.AssociatedListTitle);
								}
								if (!expressionContext.TryGetPropertyValue(MacroExecutionHelper.FormatFullObjectName(expressionContext.ExecutionContext.AssociatedListTitle, propertyName), out var result3))
								{
									ULS.SendTraceTag(1651849064u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Failed to retrieve column {0} from entry {1}", propertyName, expressionContext.ExecutionContext.AssociatedListTitle);
									throw MacroExecutionException.CreateMacroExecutionException(-20338, AccessServerMessageId.MacroExecutionException_InvalidUpdatedFunction, expressionContext.ExecutionContext.AssociatedListTitle);
								}
								if (result3 == null)
								{
									updatedEvalResult = result2 != null;
								}
								else
								{
									updatedEvalResult = !result3.Equals(result2);
								}
							}
							catch (MacroExecutionException ex3)
							{
								if (ex3.ExceptionMessage.Id == AccessServerMessageId.MacroExecutionException_CannotReferenceMVOrAttachmentFields)
								{
									throw MacroExecutionException.CreateMacroExecutionException(-20342, AccessServerMessageId.MacroExecutionException_ComplexFieldInUpdatedFunc);
								}
								throw;
							}
						}
						return true;
					}
				}
			};
			AbstractSyntaxTreeNode.EvaluateExpression(expressionContext.Web, expressionContext, functions, expressionContext.ExpressionLocale, expressionContext.ExpressionCollationLocale, expression.Trim(), out var _, out result);
		}
		catch (Exception ex)
		{
			if (ex is MacroExecutionException)
			{
				ULS.SendTraceTag(1700948534u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Failed to evaluate an expression '{0}'", expression);
				throw;
			}
			ULS.SendTraceTag(1650995256u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Failed to evaluate an expression '{0}'. Exception: {1}", expression, ex);
			MacroExecutionException ex2 = MacroExecutionException.CreateMacroExecutionException(ex, null, new List<string> { expression }, -8084, AccessServerMessageId.MacroExecutionException_FailedToEvaluateExpression, expression);
			throw ex2;
		}
		int errorNumber;
		if (result is AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError)
		{
			errorNumber = abstractSyntaxTreeInternalError.ErrorCode switch
			{
				CalcAstErrorCodes.EvaluateDiv0 => 11, 
				CalcAstErrorCodes.EvaluateValue => 13, 
				_ => -8990, 
			};
		}
		else
		{
			if (!(result is ErrorType))
			{
				ULS.SendTraceTag(1630615606u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Expression '{0}' evaluated.", expression);
				return result;
			}
			errorNumber = -8990;
		}
		throw MacroExecutionException.CreateMacroExecutionException(errorNumber, AccessServerMessageId.MacroExecutionException_KnownExpressionEvaluationErrorCode, expression, result);
	}

	internal static object EvaluateExpression(SPWeb web, MacroExecutionContext executionContext, string expression)
	{
		return EvaluateExpression(new ExpressionContext(web, executionContext), expression);
	}

	internal string GetFullMacroName()
	{
		return MacroExecutionHelper.FormatFullObjectName(AssociatedListTitle, MacroName);
	}

	[OnDeserialized]
	private void OnMacroExecutionContextDeserialized(StreamingContext context)
	{
		m_macroRestarted++;
		ULS.SendTraceTag(1718105958u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "Data Macro is restarting.  Instance ID='{0}'.  MacroRestarted={1}.", MacroInstanceId, m_macroRestarted);
	}
}
