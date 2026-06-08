using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QuiesceFormTemplatePage : FormTemplatePropertyPageBase
{
	private Button _buttonStartQuiesce;

	private TextBox _textBoxQuiesceEndTime;

	private CustomValidator _validatorQuiesceEndTime;

	private Button _buttonStopQuiescing;

	private Label _labelQuiescingEndTime;

	private Button _buttonResetSolution;

	private Label _labelFormTemplateName;

	private Panel _panelStatusNormal;

	private Panel _panelStatusQuiescing;

	private Panel _panelStatusQuiesced;

	protected Button ButtonStartQuiesce
	{
		get
		{
			return _buttonStartQuiesce;
		}
		set
		{
			_buttonStartQuiesce = value;
		}
	}

	protected TextBox TextBoxQuiesceEndTime
	{
		get
		{
			return _textBoxQuiesceEndTime;
		}
		set
		{
			_textBoxQuiesceEndTime = value;
		}
	}

	protected CustomValidator ValidatorQuiesceEndTime
	{
		get
		{
			return _validatorQuiesceEndTime;
		}
		set
		{
			_validatorQuiesceEndTime = value;
		}
	}

	protected Button ButtonStopQuiescing
	{
		get
		{
			return _buttonStopQuiescing;
		}
		set
		{
			_buttonStopQuiescing = value;
		}
	}

	protected Label LabelQuiescingEndTime
	{
		get
		{
			return _labelQuiescingEndTime;
		}
		set
		{
			_labelQuiescingEndTime = value;
		}
	}

	protected Button ButtonResetSolution
	{
		get
		{
			return _buttonResetSolution;
		}
		set
		{
			_buttonResetSolution = value;
		}
	}

	protected Label LabelFormTemplateName
	{
		get
		{
			return _labelFormTemplateName;
		}
		set
		{
			_labelFormTemplateName = value;
		}
	}

	protected Panel PanelStatusNormal
	{
		get
		{
			return _panelStatusNormal;
		}
		set
		{
			_panelStatusNormal = value;
		}
	}

	protected Panel PanelStatusQuiescing
	{
		get
		{
			return _panelStatusQuiescing;
		}
		set
		{
			_panelStatusQuiescing = value;
		}
	}

	protected Panel PanelStatusQuiesced
	{
		get
		{
			return _panelStatusQuiesced;
		}
		set
		{
			_panelStatusQuiesced = value;
		}
	}

	protected override string HelpOverrideKey => "IFSQuiesceFormTemplateHelp";

	private string FriendlyName
	{
		get
		{
			string property = base.Template.GetProperty("Caption");
			if (!string.IsNullOrEmpty(property))
			{
				return property;
			}
			return ((SPPersistedObject)base.Template).Name;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ValidatorQuiesceEndTime.ValidateEmptyText = true;
		DisableAll();
		if ((SPPersistedObject)(object)base.Template != (SPPersistedObject)null)
		{
			FormTemplate.QuiesceMode quiesceStatus = base.Template.QuiesceStatus;
			if (quiesceStatus != FormTemplate.QuiesceMode.Normal)
			{
				QuiescingEndTime();
			}
			LabelFormTemplateName.Text = SPHttpUtility.HtmlEncode(FriendlyName);
			DisableEnableControls(quiesceStatus);
		}
		else
		{
			LabelFormTemplateName.Text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.QuiescingPageMissingTemplateError));
		}
	}

	protected override void CommitData(object sender, EventArgs e)
	{
	}

	protected override InfoPathResourceManager.Ids PageTitleFormatId()
	{
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	private void DisableAll()
	{
		PanelStatusNormal.Visible = true;
		PanelStatusQuiescing.Visible = false;
		PanelStatusQuiesced.Visible = false;
		ButtonStartQuiesce.Enabled = false;
		TextBoxQuiesceEndTime.Enabled = false;
		ButtonStopQuiescing.Enabled = false;
		ButtonResetSolution.Enabled = false;
		LabelQuiescingEndTime.Visible = false;
		LabelFormTemplateName.Text = string.Empty;
	}

	private void DisableEnableControls(FormTemplate.QuiesceMode mode)
	{
		PanelStatusNormal.Visible = false;
		PanelStatusQuiescing.Visible = false;
		PanelStatusQuiesced.Visible = false;
		switch (mode)
		{
		case FormTemplate.QuiesceMode.Normal:
			ButtonStartQuiesce.Enabled = true;
			TextBoxQuiesceEndTime.Enabled = true;
			PanelStatusNormal.Visible = true;
			break;
		case FormTemplate.QuiesceMode.Quiescing:
			ButtonStopQuiescing.Enabled = true;
			LabelQuiescingEndTime.Visible = true;
			PanelStatusQuiescing.Visible = true;
			break;
		case FormTemplate.QuiesceMode.Quiesced:
			ButtonResetSolution.Enabled = true;
			PanelStatusQuiesced.Visible = true;
			break;
		}
	}

	protected void ValidatorEndTimeServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMNullArgument));
		}
		e.IsValid = false;
		if (base.Template.QuiesceStatus == FormTemplate.QuiesceMode.Normal)
		{
			int result = 0;
			if (int.TryParse(e.Value, out result) && result >= 0 && result <= 1440)
			{
				e.IsValid = true;
			}
		}
	}

	protected void ButtonRefreshClick(object sender, EventArgs e)
	{
	}

	protected void ButtonStartQuiesceClick(object sender, EventArgs e)
	{
		((Page)(object)this).Validate();
		if (((Control)(object)this).Page.IsValid && (SPPersistedObject)(object)base.Template != (SPPersistedObject)null && base.Template.QuiesceStatus == FormTemplate.QuiesceMode.Normal && !string.IsNullOrEmpty(TextBoxQuiesceEndTime.Text) && uint.TryParse(TextBoxQuiesceEndTime.Text, out var result))
		{
			base.Template.Quiesce(new TimeSpan(0, (int)result, 0));
			QuiescingEndTime();
			((SPPersistedObject)base.Template).Update();
			DisableEnableControls(base.Template.QuiesceStatus);
		}
	}

	private void QuiescingEndTime()
	{
		DateTime dateTime = base.Template.QuiesceEndTime();
		string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.QuiescingPageQuiescingEndTime);
		LabelQuiescingEndTime.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPUtility.FormatDate(base.Web, dateTime, (SPDateFormat)0) }));
	}

	protected void ButtonStopQuiescingClick(object sender, EventArgs e)
	{
		if ((SPPersistedObject)(object)base.Template != (SPPersistedObject)null && base.Template.QuiesceStatus == FormTemplate.QuiesceMode.Quiescing)
		{
			base.Template.Unquiesce();
			((SPPersistedObject)base.Template).Update();
			DisableEnableControls(base.Template.QuiesceStatus);
		}
	}

	protected void ButtonResetSolutionClick(object sender, EventArgs e)
	{
		if ((SPPersistedObject)(object)base.Template != (SPPersistedObject)null && base.Template.QuiesceStatus == FormTemplate.QuiesceMode.Quiesced)
		{
			base.Template.Unquiesce();
			((SPPersistedObject)base.Template).Update();
			DisableEnableControls(base.Template.QuiesceStatus);
		}
	}
}
