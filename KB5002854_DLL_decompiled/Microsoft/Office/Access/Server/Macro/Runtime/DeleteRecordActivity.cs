using System;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class DeleteRecordActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty AliasProperty = DependencyProperty.Register("Alias", typeof(string), typeof(DeleteRecordActivity));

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

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			DataItemStackEntry modifiableItemStackEntry = base.__MacroExecutionContext.GetModifiableItemStackEntry(base.__Context.Web, Alias);
			if (!base.__MacroExecutionContext.ItemStack.IsEditOk(modifiableItemStackEntry))
			{
				throw MacroExecutionException.CreateMacroExecutionException(-20339, AccessServerMessageId.MacroExecutionException_InvalidEditInForEachRecord);
			}
			modifiableItemStackEntry.DeleteItem(base.__Context.Web, base.__MacroExecutionContext);
			base.__MacroExecutionContext.ListItemsChanged = true;
			AccessServerMessageIdException exception = null;
			if (DataMacrosHelper.TryGetExceptionFromCurrentContext(out exception))
			{
				throw exception;
			}
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "Exception in DeleteRecord activity '{0}' when deleting item with alias '{1}'", base.Name, string.IsNullOrEmpty(Alias) ? "<none> (top item stack item)" : Alias);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_DeleteRecord, new List<string>(1) { Alias }, -3049, AccessServerMessageId.MacroExecutionException_FailedToDeleteRecord);
		}
		return ActivityExecutionStatus.Closed;
	}
}
