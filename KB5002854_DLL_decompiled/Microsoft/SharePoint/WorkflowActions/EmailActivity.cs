using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(EmailActivityValidator))]
[ToolboxItem(false)]
public class EmailActivity : Activity
{
	private const int breakLineAt = 72;

	private const int maxLineLength = 2040;

	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(EmailActivity));

	public static DependencyProperty ToProperty = DependencyProperty.Register("To", typeof(ArrayList), typeof(EmailActivity));

	public static DependencyProperty SubjectProperty = DependencyProperty.Register("Subject", typeof(string), typeof(EmailActivity));

	public static DependencyProperty BodyProperty = DependencyProperty.Register("Body", typeof(string), typeof(EmailActivity));

	public static DependencyProperty CCProperty = DependencyProperty.Register("CC", typeof(ArrayList), typeof(EmailActivity));

	public static DependencyProperty BCCProperty = DependencyProperty.Register("BCC", typeof(ArrayList), typeof(EmailActivity));

	[ValidationOption(ValidationOption.Optional)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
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

	[ValidationOption(ValidationOption.Required)]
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

	[ValidationOption(ValidationOption.Optional)]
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

	[ValidationOption(ValidationOption.Optional)]
	public ArrayList CC
	{
		get
		{
			return (ArrayList)GetValue(CCProperty);
		}
		set
		{
			SetValue(CCProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Optional)]
	public ArrayList BCC
	{
		get
		{
			return (ArrayList)GetValue(BCCProperty);
		}
		set
		{
			SetValue(BCCProperty, value);
		}
	}

	private string ParseSendTo(ArrayList curArray)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		List<string> list = new List<string>();
		for (int i = 0; i < curArray.Count; i++)
		{
			if (curArray[i] != null)
			{
				string[] array = curArray[i].ToString().Split(';');
				string[] array2 = array;
				foreach (string item in array2)
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(string.Empty);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null)
			{
				if (flag)
				{
					stringBuilder.Append(";");
				}
				else
				{
					flag = true;
				}
				stringBuilder.Append(Helper.ResolveToEmailName(__Context, list[i]));
			}
		}
		return stringBuilder.ToString();
	}

	private string BreakBody(string body)
	{
		StringBuilder stringBuilder = new StringBuilder((body.Length / 10 + 1) * 11);
		int num = 0;
		int num2 = 0;
		bool flag = false;
		for (int i = 0; i < body.Length; i++)
		{
			if ('\r' == body[i] || ('\n' == body[i] && (i == 0 || '\r' != body[i - 1])))
			{
				stringBuilder.Append("<br>");
				num += 4;
				num2 += 4;
			}
			if ('<' == body[i])
			{
				flag = true;
			}
			if ('>' == body[i])
			{
				flag = false;
			}
			if ((' ' == body[i] || '\r' == body[i] || '\n' == body[i]) && num >= 72 && !flag)
			{
				stringBuilder.Append("\r");
				num = 0;
				num2 = 0;
			}
			else
			{
				stringBuilder.Append(body[i]);
				num++;
				num2++;
			}
			if (char.IsWhiteSpace(body[i]))
			{
				num2 = 0;
			}
			if (num2 > 2040 && !char.IsHighSurrogate(body[i]))
			{
				stringBuilder.Append("\r");
				num = 0;
				num2 = 0;
			}
		}
		return stringBuilder.ToString();
	}

	private string SetLinkBase(string body)
	{
		if (__Context == null)
		{
			return body;
		}
		SPWeb web = __Context.Web;
		string text = web.Site.MakeFullUrl(web.ServerRelativeUrl);
		return "<html><head><base href='" + text + "' /></head><body>" + body + "</body></html>";
	}

	protected virtual void AddAdditionalHeaders(StringDictionary headers)
	{
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		ISharePointService val = (ISharePointService)context.GetService(typeof(ISharePointService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		StringDictionary stringDictionary = new StringDictionary();
		stringDictionary["to"] = ParseSendTo(To);
		stringDictionary["subject"] = Subject;
		if (null != CC)
		{
			stringDictionary["cc"] = ParseSendTo(CC);
		}
		if (null != BCC)
		{
			stringDictionary["bcc"] = ParseSendTo(BCC);
		}
		AddAdditionalHeaders(stringDictionary);
		string text = null;
		if (null != Body)
		{
			string body = ((!Body.Contains("[%") || !Body.Contains("%]")) ? Body : Helper.DynamicString(__Context, context.Activity, Body));
			text = BreakBody(body);
		}
		if (text == null || 0 == text.Length)
		{
			text = " ";
		}
		text = SetLinkBase(text);
		val.SendEmail(base.WorkflowInstanceId, false, stringDictionary, text);
		return ActivityExecutionStatus.Closed;
	}
}
