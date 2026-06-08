using System.Collections.Generic;
using System.Globalization;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Runtime;
using Microsoft.SharePoint.WorkflowActions;

namespace Microsoft.Office.Access.Server.Macro.Compiler.Actions;

internal class SendEmailActionCompiler : ActionCompilerBase
{
	private const string ToArgument = "To";

	private const string CcArgument = "Cc";

	private const string BccArgument = "Bcc";

	private const string BodyArgument = "Body";

	private const string SubjectArgument = "Subject";

	private static Dictionary<string, ActionArgument> s_takenArguments = new Dictionary<string, ActionArgument>
	{
		{
			"To",
			new ActionArgument("To", isRequired: true)
		},
		{
			"Cc",
			new ActionArgument("Cc", isRequired: false)
		},
		{
			"Bcc",
			new ActionArgument("Bcc", isRequired: false)
		},
		{
			"Subject",
			new ActionArgument("Subject", isRequired: false)
		},
		{
			"Body",
			new ActionArgument("Body", isRequired: false)
		}
	};

	public override Dictionary<string, ActionArgument> TakenArguments => s_takenArguments;

	public override string ActionName => "SendEmail";

	public override Activity CompileAction(AxlMacroCompilationContext context, Dictionary<string, string> arguments)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		ContextAwareSequenceActivity contextAwareSequenceActivity = AxlFragmentCompiler.CreateSequenceActivity<ContextAwareSequenceActivity>(context);
		EvaluateEmailParametersActivity evaluateEmailParametersActivity = ActionCompilerBase.CreateActionActivity<EvaluateEmailParametersActivity>(context);
		evaluateEmailParametersActivity.ToExpression = arguments["To"];
		if (arguments.ContainsKey("Body"))
		{
			evaluateEmailParametersActivity.BodyExpression = arguments["Body"];
		}
		if (arguments.ContainsKey("Cc"))
		{
			evaluateEmailParametersActivity.CcExpression = arguments["Cc"];
		}
		if (arguments.ContainsKey("Bcc"))
		{
			evaluateEmailParametersActivity.BccExpression = arguments["Bcc"];
		}
		if (arguments.ContainsKey("Subject"))
		{
			evaluateEmailParametersActivity.SubjectExpression = arguments["Subject"];
		}
		EmailActivity val = new EmailActivity();
		((Activity)(object)val).Name = context.GetNextActivityID().ToString(CultureInfo.InvariantCulture);
		((DependencyObject)(object)val).SetBinding(EmailActivity.__ContextProperty, new ActivityBind(((Activity)(object)context.RootActivity).Name, "__context"));
		((DependencyObject)(object)val).SetBinding(EmailActivity.ToProperty, new ActivityBind(evaluateEmailParametersActivity.Name, "To"));
		((DependencyObject)(object)val).SetBinding(EmailActivity.CCProperty, new ActivityBind(evaluateEmailParametersActivity.Name, "Cc"));
		((DependencyObject)(object)val).SetBinding(EmailActivity.BCCProperty, new ActivityBind(evaluateEmailParametersActivity.Name, "Bcc"));
		((DependencyObject)(object)val).SetBinding(EmailActivity.SubjectProperty, new ActivityBind(evaluateEmailParametersActivity.Name, "Subject"));
		((DependencyObject)(object)val).SetBinding(EmailActivity.BodyProperty, new ActivityBind(evaluateEmailParametersActivity.Name, "Body"));
		contextAwareSequenceActivity.Activities.Add(evaluateEmailParametersActivity);
		contextAwareSequenceActivity.Activities.Add((Activity)(object)val);
		return contextAwareSequenceActivity;
	}
}
