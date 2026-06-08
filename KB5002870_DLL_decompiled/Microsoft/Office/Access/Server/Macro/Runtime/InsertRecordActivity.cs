using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class InsertRecordActivity : BaseAccessServicesSequenceActivity
{
	public static DependencyProperty ListNameProperty = DependencyProperty.Register("ListName", typeof(string), typeof(InsertRecordActivity));

	public static DependencyProperty AliasProperty = DependencyProperty.Register("Alias", typeof(string), typeof(InsertRecordActivity));

	[ValidationOption(ValidationOption.Required)]
	public string ListName
	{
		get
		{
			return (string)GetValue(ListNameProperty);
		}
		set
		{
			SetValue(ListNameProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Alias
	{
		get
		{
			return (string)GetValue(AliasProperty);
		}
		set
		{
			SetValue(AliasProperty, value);
		}
	}

	protected override ActivityExecutionStatus OnStart(ActivityExecutionContext executionContext)
	{
		SPList val;
		try
		{
			base.__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_InsertRecord);
			if (base.__MacroExecutionContext.ItemStack.InForEachRecord)
			{
				throw MacroExecutionException.CreateMacroExecutionException(-20340, AccessServerMessageId.MacroExecutionException_InvalidCreateRecordInForEachRecord);
			}
			val = base.__Context.Web.Lists[ListName];
		}
		catch (ArgumentException)
		{
			throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_InvalidObject, ListName);
		}
		string text = Alias;
		if (string.IsNullOrEmpty(text))
		{
			text = val.Title;
		}
		ListItemStackEntry listItemStackEntry = new ListItemStackEntry(val, text, (StringComparer)base.__MacroExecutionContext.Stack.Peek().Locals.Comparer);
		ItemStack itemStack = base.__MacroExecutionContext.ItemStack;
		listItemStackEntry.UnlockForEdit();
		itemStack.Push(listItemStackEntry, isForEachRecord: false);
		return ActivityExecutionStatus.Executing;
	}

	protected override void OnStop()
	{
		DataItemStackEntry dataItemStackEntry = null;
		try
		{
			dataItemStackEntry = base.__MacroExecutionContext.ItemStack.Pop() as DataItemStackEntry;
			if (!base.__MacroExecutionContext.MacroError.IsUnhandledError && base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior != NextInstructionBehavior.CancelRecordChange)
			{
				dataItemStackEntry.UpdateItem(base.__Context.Web, base.__MacroExecutionContext);
				base.__MacroExecutionContext.ListItemsChanged = true;
			}
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogMacroRecursionLimitException(base.__Context.Web, base.__MacroExecutionContext, Alias, ex);
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "InsertRecordActivity '{0}' failed to insert a record into the list '{1}'", base.Name, ListName);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_InsertRecord, new List<string>(2) { ListName, Alias }, -20324, AccessServerMessageId.MacroExecutionException_InsertRecordFailed, ListName);
		}
		finally
		{
			dataItemStackEntry?.LockForEdit();
			if (base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior == NextInstructionBehavior.CancelRecordChange)
			{
				base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.NextStatement;
			}
		}
	}
}
