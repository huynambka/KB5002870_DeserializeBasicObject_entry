using System;
using System.Collections;
using System.Collections.Generic;
using System.Workflow.ComponentModel;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class EvaluateEmailParametersActivity : BaseAccessServicesActionActivity
{
	public static DependencyProperty ToExpressionProperty = DependencyProperty.Register("ToExpression", typeof(string), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty ToProperty = DependencyProperty.Register("To", typeof(ArrayList), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty CcExpressionProperty = DependencyProperty.Register("CcExpression", typeof(string), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty CcProperty = DependencyProperty.Register("Cc", typeof(ArrayList), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty BccExpressionProperty = DependencyProperty.Register("BccExpression", typeof(string), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty BccProperty = DependencyProperty.Register("Bcc", typeof(ArrayList), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty BodyExpressionProperty = DependencyProperty.Register("BodyExpression", typeof(string), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty BodyProperty = DependencyProperty.Register("Body", typeof(string), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty SubjectExpressionProperty = DependencyProperty.Register("SubjectExpression", typeof(string), typeof(EvaluateEmailParametersActivity));

	public static DependencyProperty SubjectProperty = DependencyProperty.Register("Subject", typeof(string), typeof(EvaluateEmailParametersActivity));

	public ArrayList To
	{
		get
		{
			return (ArrayList)GetValue(ToProperty);
		}
		set
		{
			SetValue(ToProperty, value);
		}
	}

	public string ToExpression
	{
		get
		{
			return (string)GetValue(ToExpressionProperty);
		}
		set
		{
			SetValue(ToExpressionProperty, value);
		}
	}

	public ArrayList Cc
	{
		get
		{
			return (ArrayList)GetValue(CcProperty);
		}
		set
		{
			SetValue(CcProperty, value);
		}
	}

	public string CcExpression
	{
		get
		{
			return (string)GetValue(CcExpressionProperty);
		}
		set
		{
			SetValue(CcExpressionProperty, value);
		}
	}

	public ArrayList Bcc
	{
		get
		{
			return (ArrayList)GetValue(BccProperty);
		}
		set
		{
			SetValue(BccProperty, value);
		}
	}

	public string BccExpression
	{
		get
		{
			return (string)GetValue(BccExpressionProperty);
		}
		set
		{
			SetValue(BccExpressionProperty, value);
		}
	}

	public string Subject
	{
		get
		{
			return (string)GetValue(SubjectProperty);
		}
		set
		{
			SetValue(SubjectProperty, value);
		}
	}

	public string SubjectExpression
	{
		get
		{
			return (string)GetValue(SubjectExpressionProperty);
		}
		set
		{
			SetValue(SubjectExpressionProperty, value);
		}
	}

	public string Body
	{
		get
		{
			return (string)GetValue(BodyProperty);
		}
		set
		{
			SetValue(BodyProperty, value);
		}
	}

	public string BodyExpression
	{
		get
		{
			return (string)GetValue(BodyExpressionProperty);
		}
		set
		{
			SetValue(BodyExpressionProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			SPWeb web = base.__Context.Web;
			base.__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_SendEmail);
			string text = MacroExecutionHelper.EvaluateActionArgumentAsString(ToExpression, web, base.__MacroExecutionContext);
			To = new ArrayList(text.Split(';'));
			if (!string.IsNullOrEmpty(BodyExpression))
			{
				Body = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(MacroExecutionHelper.EvaluateActionArgumentAsString(BodyExpression, web, base.__MacroExecutionContext));
			}
			if (!string.IsNullOrEmpty(CcExpression))
			{
				string text2 = MacroExecutionHelper.EvaluateActionArgumentAsString(CcExpression, web, base.__MacroExecutionContext);
				Cc = new ArrayList(text2.Split(';'));
			}
			if (!string.IsNullOrEmpty(BccExpression))
			{
				string text3 = MacroExecutionHelper.EvaluateActionArgumentAsString(BccExpression, web, base.__MacroExecutionContext);
				Bcc = new ArrayList(text3.Split(';'));
			}
			if (!string.IsNullOrEmpty(SubjectExpression))
			{
				Subject = MacroExecutionHelper.EvaluateActionArgumentAsString(SubjectExpression, web, base.__MacroExecutionContext);
			}
			SPOutboundMailServiceInstance outboundMailServiceInstance = web.Site.WebApplication.OutboundMailServiceInstance;
			if ((SPPersistedObject)(object)outboundMailServiceInstance == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1681208929u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Outbound mail not configured.");
				throw MacroExecutionException.CreateMacroExecutionException(-20324, AccessServerMessageId.MacroExecutionException_OutboundEmailNotConfigured);
			}
		}
		catch (Exception ex)
		{
			MacroExecutionHelper.LogActivityFailureIntoUls(ex, "EvaluateEmailParametersActivity '{0}'failed.", base.Name);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_SendEmail, new List<string>(5) { ToExpression, CcExpression, BccExpression, SubjectExpression, BodyExpression }, -8985, AccessServerMessageId.MacroExecutionException_FailedToConfigureSendEmail);
		}
		return ActivityExecutionStatus.Closed;
	}

	private static string EvaluateExpression(string expression, ExpressionContext expressionContext)
	{
		expression = expression.Trim();
		if (expression.StartsWith("=", StringComparison.Ordinal))
		{
			object obj = MacroExecutionContext.EvaluateExpression(expressionContext, expression);
			if (obj != null)
			{
				return obj.ToString();
			}
			return "";
		}
		return expression;
	}
}
