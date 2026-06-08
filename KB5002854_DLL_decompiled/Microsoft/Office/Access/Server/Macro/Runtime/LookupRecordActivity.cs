using System;
using System.Collections.Generic;
using System.Data;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class LookupRecordActivity : BaseAccessServicesSequenceActivity
{
	public static DependencyProperty AliasProperty = DependencyProperty.Register("Alias", typeof(string), typeof(LookupRecordActivity));

	public static DependencyProperty QueryProperty = DependencyProperty.Register("Query", typeof(string), typeof(LookupRecordActivity));

	public static DependencyProperty ListNameProperty = DependencyProperty.Register("ListName", typeof(string), typeof(LookupRecordActivity));

	public static DependencyProperty WhereConditionProperty = DependencyProperty.Register("WhereCondition", typeof(string), typeof(LookupRecordActivity));

	public static DependencyProperty ParametersProperty = DependencyProperty.Register("Parameters", typeof(string), typeof(LookupRecordActivity));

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

	[ValidationOption(ValidationOption.Required)]
	public string Query
	{
		get
		{
			return (string)GetValue(QueryProperty);
		}
		set
		{
			SetValue(QueryProperty, value);
		}
	}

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
	public string WhereCondition
	{
		get
		{
			return (string)GetValue(WhereConditionProperty);
		}
		set
		{
			SetValue(WhereConditionProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Parameters
	{
		get
		{
			return (string)GetValue(ParametersProperty);
		}
		set
		{
			SetValue(ParametersProperty, value);
		}
	}

	protected override ActivityExecutionStatus OnStart(ActivityExecutionContext executionContext)
	{
		string text = Query;
		ActivityExecutionStatus result = ActivityExecutionStatus.Closed;
		DataTable dataTable = null;
		AdsSessionManager adsSessionManager = null;
		ItemStackEntryBase itemStackEntryBase = null;
		ULS.SendTraceTag(1718105957u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "LookupRecordActivity.OnStart: Looking up record in macro instance '{0}'.", base.__MacroExecutionContext.MacroInstanceId);
		try
		{
			string text2 = (string.IsNullOrEmpty(Alias) ? null : Alias.Trim());
			base.__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_LookupRecord);
			if (string.IsNullOrEmpty(text))
			{
				text = ListName;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = ListName;
				}
			}
			adsSessionManager = new AdsSessionManager(base.__Context, base.Name);
			using (new DataMacroHttpContext(base.__Context.Web, base.__MacroExecutionContext.MacroLimit, base.__MacroExecutionContext.SessionId))
			{
				dataTable = adsSessionManager.ExecuteQuery(text, WhereCondition, text2, Parameters, base.__Context.Web, base.__MacroExecutionContext);
				if (dataTable.Rows.Count > 0)
				{
					itemStackEntryBase = new CachedRowItemStackEntry(base.__Context.Web, text, WhereCondition, Parameters, dataTable, text2, adsSessionManager);
					base.__MacroExecutionContext.ItemStack.Push(itemStackEntryBase, isForEachRecord: false);
					result = ActivityExecutionStatus.Executing;
				}
			}
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "LookupRecordActivity {0} failed. Executing query '{1}'", base.Name, text);
			MacroExecutionException ex2 = null;
			ex2 = (string.IsNullOrEmpty(ListName) ? MacroExecutionException.CreateMacroExecutionException(ex, StringManager.StringId.DataMacroActionName_LookupRecord, new List<string>(3) { Query, WhereCondition, Alias }, -3204, AccessServerMessageId.MacroExecutionException_FailedToExecuteQuery, Query) : MacroExecutionException.CreateMacroExecutionException(ex, StringManager.StringId.DataMacroActionName_LookupRecord, new List<string>(3) { ListName, WhereCondition, Alias }, -3204, AccessServerMessageId.MacroExecutionException_FailedToEnumerateList, ListName));
			MacroExecutionContext.HandleActivityException(ex2, base.__MacroExecutionContext);
		}
		finally
		{
			if (itemStackEntryBase == null || dataTable.Rows.Count == 0)
			{
				adsSessionManager?.Dispose();
			}
		}
		return result;
	}

	protected override void OnStop()
	{
		base.__MacroExecutionContext.ItemStack.Pop();
	}
}
