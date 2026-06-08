using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RteDialogPage : RteDialogPageBase
{
	protected Literal PageTitle;

	protected Label FirstCaption;

	protected Label FirstTitle;

	protected Label SecondCaption;

	protected Label SecondTitle;

	protected Literal PageName;

	protected PlaceHolder PlaceHolderFirstLine;

	protected TextBox StrFirst;

	protected TextBox StrSecond;

	protected HyperLink TryLink;

	private bool m_bOneLineForm;

	protected bool OneLineForm => m_bOneLineForm;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		bool? value = SPRequestParameterUtility.GetValue<bool?>(((Page)(object)this).Request, "OneLineForm");
		if (value.HasValue)
		{
			m_bOneLineForm = value.Value;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Dialog");
		PageName.Text = SPHttpUtility.EcmaScriptStringLiteralEncode(value2);
		if (!string.IsNullOrEmpty(value2))
		{
			switch (value2)
			{
			case "CreateLink":
			case "InsertImage":
			case "InsertTable":
			{
				PageTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("RteDialog_" + value2 + "_PageTitle", new object[0]));
				FirstCaption.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("RteDialog_" + value2 + "_FirstCaption", new object[0]));
				SecondCaption.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("RteDialog_" + value2 + "_SecondCaption", new object[0]));
				string value3;
				if ((value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Param1")) != null)
				{
					StrFirst.Text = value3;
				}
				if ((value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Param2")) != null)
				{
					StrSecond.Text = value3;
				}
				if ((value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Caption1")) != null)
				{
					FirstCaption.Text = SPHttpUtility.HtmlEncode(value3);
				}
				if ((value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Caption2")) != null)
				{
					SecondCaption.Text = SPHttpUtility.HtmlEncode(value3);
				}
				if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					TryLink.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("RteDialog_TryLinkText", new object[0]));
					string value4 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "EditableUrl");
					bool flag = false;
					if (!string.IsNullOrEmpty(value4) && !bool.Parse(value4))
					{
						StrSecond.ReadOnly = true;
						StrSecond.Enabled = false;
						flag = true;
					}
					else if (value2 != "CreateLink")
					{
						flag = true;
					}
					if (flag)
					{
						TryLink.Enabled = false;
						TryLink.Visible = false;
					}
				}
				break;
			}
			}
		}
		string value5 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FirstLine");
		if (!string.IsNullOrEmpty(value5) && string.Compare(value5, "false", StringComparison.OrdinalIgnoreCase) == 0)
		{
			PlaceHolderFirstLine.Visible = false;
		}
		StrFirst.Focus();
	}
}
