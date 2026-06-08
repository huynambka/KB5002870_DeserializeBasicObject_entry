using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class StatementsFragmentCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		ContextAwareSequenceActivity contextAwareSequenceActivity = AxlFragmentCompiler.CreateSequenceActivity<ContextAwareSequenceActivity>(context);
		XmlReader xmlReader = null;
		bool flag = false;
		try
		{
			xmlReader = axlReader.ReadSubtree();
			xmlReader.ReadStartElement();
			while (xmlReader.NodeType == XmlNodeType.Element)
			{
				flag = true;
				AxlFragmentCompiler fragmentCompiler = AxlFragmentCompiler.GetFragmentCompiler(xmlReader.Name);
				if (fragmentCompiler != null)
				{
					Activity activity = fragmentCompiler.CompileXmlChunk(context, xmlReader);
					if (activity != null)
					{
						contextAwareSequenceActivity.Activities.Add(activity);
					}
					if (context.ForEachRecordCount == 0 && (activity is InsertRecordActivity || activity is EditRecordActivity || activity is DeleteRecordActivity || activity is ForEachRecordActivity))
					{
						ListItemsChangedActivityCondition listItemsChangedActivityCondition = new ListItemsChangedActivityCondition();
						listItemsChangedActivityCondition.SetBinding(ListItemsChangedActivityCondition.__MacroExecutionContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext"));
						IfElseBranchActivity ifElseBranchActivity = new IfElseBranchActivity();
						ifElseBranchActivity.Name = context.GetNextActivityID();
						ifElseBranchActivity.Condition = listItemsChangedActivityCondition;
						activity = new PersistOnCloseActivity();
						activity.Name = context.GetNextActivityID();
						activity.SetBinding(BaseAccessServicesActionActivity.__MacroExecutionContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__macroExecutionContext"));
						ifElseBranchActivity.Activities.Add(activity);
						IfElseActivity ifElseActivity = new IfElseActivity();
						ifElseActivity.Name = context.GetNextActivityID();
						ifElseActivity.Activities.Add(ifElseBranchActivity);
						contextAwareSequenceActivity.Activities.Add(ifElseActivity);
					}
				}
				else
				{
					axlReader.Skip();
				}
			}
		}
		finally
		{
			xmlReader?.Close();
		}
		if (!flag && axlReader.NodeType == XmlNodeType.Element)
		{
			axlReader.Read();
		}
		else
		{
			axlReader.ReadEndElement();
		}
		return contextAwareSequenceActivity;
	}
}
