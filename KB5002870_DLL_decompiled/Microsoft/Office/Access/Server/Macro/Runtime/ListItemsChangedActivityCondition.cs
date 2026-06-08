using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ListItemsChangedActivityCondition : ActivityCondition
{
	public static DependencyProperty __MacroExecutionContextProperty = DependencyProperty.Register("__MacroExecutionContext", typeof(MacroExecutionContext), typeof(ListItemsChangedActivityCondition));

	[ValidationOption(ValidationOption.Required)]
	public MacroExecutionContext __MacroExecutionContext
	{
		get
		{
			return (MacroExecutionContext)GetValue(__MacroExecutionContextProperty);
		}
		set
		{
			SetValue(__MacroExecutionContextProperty, value);
		}
	}

	public override bool Evaluate(Activity activity, IServiceProvider provider)
	{
		ULS.SendTraceTag(1718105955u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "ListItemsChangedActivityCondition.Evalute: __MacroExecutionContext.ListItemsChanged = {0}", __MacroExecutionContext.ListItemsChanged);
		return __MacroExecutionContext.ListItemsChanged;
	}
}
