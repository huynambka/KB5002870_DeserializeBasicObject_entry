using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FormServerConfigPage : AdminPageBase
{
	private CheckBox _enableUserSolutionActivationChoice;

	private CheckBox _enableUserSolutionRenderingChoice;

	private TextBox _dataDefaultConnectionTimeoutTextBox;

	private TextBox _dataMaxConnectionTimeoutTextBox;

	private TextBox _dataMaxConnectionResponseSizeTextBox;

	private CheckBox _dataRequireSslChoice;

	private CheckBox _dataAllowEmbeddedSqlChoice;

	private CheckBox _dataAllowUdcAuthChoice;

	private CheckBox _dataAllowIWCrossDomain;

	private TextBox _dataSessionStateSizeDefaultThreshold;

	private TextBox _dataPostbacksPerSessionDefaultThreshold;

	private TextBox _dataActionsPerPostbackDefaultThreshold;

	private TextBox _dataActiveSessionsTimeout;

	protected CheckBox EnableUserSolutionActivationChoice
	{
		get
		{
			return _enableUserSolutionActivationChoice;
		}
		set
		{
			_enableUserSolutionActivationChoice = value;
		}
	}

	protected CheckBox EnableUserSolutionRenderingChoice
	{
		get
		{
			return _enableUserSolutionRenderingChoice;
		}
		set
		{
			_enableUserSolutionRenderingChoice = value;
		}
	}

	protected TextBox DataDefaultConnectionTimeoutTextBox
	{
		get
		{
			return _dataDefaultConnectionTimeoutTextBox;
		}
		set
		{
			_dataDefaultConnectionTimeoutTextBox = value;
		}
	}

	protected TextBox DataMaxConnectionTimeoutTextBox
	{
		get
		{
			return _dataMaxConnectionTimeoutTextBox;
		}
		set
		{
			_dataMaxConnectionTimeoutTextBox = value;
		}
	}

	protected TextBox DataMaxConnectionResponseSizeTextBox
	{
		get
		{
			return _dataMaxConnectionResponseSizeTextBox;
		}
		set
		{
			_dataMaxConnectionResponseSizeTextBox = value;
		}
	}

	protected CheckBox DataRequireSslChoice
	{
		get
		{
			return _dataRequireSslChoice;
		}
		set
		{
			_dataRequireSslChoice = value;
		}
	}

	protected CheckBox DataAllowEmbeddedSqlChoice
	{
		get
		{
			return _dataAllowEmbeddedSqlChoice;
		}
		set
		{
			_dataAllowEmbeddedSqlChoice = value;
		}
	}

	protected CheckBox DataAllowUdcAuthChoice
	{
		get
		{
			return _dataAllowUdcAuthChoice;
		}
		set
		{
			_dataAllowUdcAuthChoice = value;
		}
	}

	protected CheckBox DataAllowIWCrossDomainChoice
	{
		get
		{
			return _dataAllowIWCrossDomain;
		}
		set
		{
			_dataAllowIWCrossDomain = value;
		}
	}

	protected TextBox DataSessionStateSizeDefaultThreshold
	{
		get
		{
			return _dataSessionStateSizeDefaultThreshold;
		}
		set
		{
			_dataSessionStateSizeDefaultThreshold = value;
		}
	}

	protected TextBox DataPostbacksPerSessionDefaultThreshold
	{
		get
		{
			return _dataPostbacksPerSessionDefaultThreshold;
		}
		set
		{
			_dataPostbacksPerSessionDefaultThreshold = value;
		}
	}

	protected TextBox DataActionsPerPostbackDefaultThreshold
	{
		get
		{
			return _dataActionsPerPostbackDefaultThreshold;
		}
		set
		{
			_dataActionsPerPostbackDefaultThreshold = value;
		}
	}

	protected TextBox ActiveSessionsTimeout
	{
		get
		{
			return _dataActiveSessionsTimeout;
		}
		set
		{
			_dataActiveSessionsTimeout = value;
		}
	}

	private static int ConvertFromTextToInt(string text)
	{
		return Convert.ToInt32(text, CultureInfo.InvariantCulture);
	}

	private static string ConvertFromIntToText(int num)
	{
		return Convert.ToString(num, CultureInfo.InvariantCulture);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			FormsService local = FormsService.GetLocal();
			EnableUserSolutionActivationChoice.Checked = local.AllowUserFormBrowserEnabling;
			EnableUserSolutionRenderingChoice.Checked = local.AllowUserFormBrowserRendering;
			DataDefaultConnectionTimeoutTextBox.Text = ConvertFromIntToText(local.DefaultDataConnectionTimeout);
			DataMaxConnectionTimeoutTextBox.Text = ConvertFromIntToText(local.MaxDataConnectionTimeout);
			DataMaxConnectionResponseSizeTextBox.Text = ConvertFromIntToText(local.MaxDataConnectionResponseSize);
			DataRequireSslChoice.Checked = local.RequireSslForDataConnections;
			DataAllowEmbeddedSqlChoice.Checked = local.AllowEmbeddedSqlForDataConnections;
			DataAllowUdcAuthChoice.Checked = local.AllowUdcAuthenticationForDataConnections;
			DataAllowIWCrossDomainChoice.Checked = local.AllowUserFormCrossDomainDataConnections;
			DataSessionStateSizeDefaultThreshold.Text = ConvertFromIntToText(local.MaxSizeOfUserFormState / 1024);
			DataPostbacksPerSessionDefaultThreshold.Text = ConvertFromIntToText(local.MaxPostbacksPerSession);
			DataActionsPerPostbackDefaultThreshold.Text = ConvertFromIntToText(local.MaxUserActionsPerPostback);
			ActiveSessionsTimeout.Text = ConvertFromIntToText(local.ActiveSessionsTimeout);
		}
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		FormsService local = FormsService.GetLocal();
		bool flag = false;
		bool allowUserFormBrowserEnabling = local.AllowUserFormBrowserEnabling;
		bool allowUserFormBrowserRendering = local.AllowUserFormBrowserRendering;
		if (EnableUserSolutionActivationChoice.Checked != allowUserFormBrowserEnabling)
		{
			local.AllowUserFormBrowserEnabling = EnableUserSolutionActivationChoice.Checked;
			flag = true;
		}
		if (EnableUserSolutionRenderingChoice.Checked != allowUserFormBrowserRendering)
		{
			local.AllowUserFormBrowserRendering = EnableUserSolutionRenderingChoice.Checked;
			flag = true;
		}
		int num = ConvertFromTextToInt(DataDefaultConnectionTimeoutTextBox.Text);
		int num2 = ConvertFromTextToInt(DataMaxConnectionTimeoutTextBox.Text);
		if (num != local.DefaultDataConnectionTimeout || num2 != local.MaxDataConnectionTimeout)
		{
			if (num2 < local.DefaultDataConnectionTimeout)
			{
				local.DefaultDataConnectionTimeout = num;
				local.MaxDataConnectionTimeout = num2;
			}
			else
			{
				local.MaxDataConnectionTimeout = num2;
				local.DefaultDataConnectionTimeout = num;
			}
			flag = true;
		}
		int num3 = ConvertFromTextToInt(DataMaxConnectionResponseSizeTextBox.Text);
		if (num3 != local.MaxDataConnectionResponseSize)
		{
			local.MaxDataConnectionResponseSize = num3;
			flag = true;
		}
		if (DataRequireSslChoice.Checked != local.RequireSslForDataConnections)
		{
			local.RequireSslForDataConnections = DataRequireSslChoice.Checked;
			flag = true;
		}
		if (DataAllowEmbeddedSqlChoice.Checked != local.AllowEmbeddedSqlForDataConnections)
		{
			local.AllowEmbeddedSqlForDataConnections = DataAllowEmbeddedSqlChoice.Checked;
			flag = true;
		}
		if (DataAllowUdcAuthChoice.Checked != local.AllowUdcAuthenticationForDataConnections)
		{
			local.AllowUdcAuthenticationForDataConnections = DataAllowUdcAuthChoice.Checked;
			flag = true;
		}
		if (DataAllowIWCrossDomainChoice.Checked != local.AllowUserFormCrossDomainDataConnections)
		{
			local.AllowUserFormCrossDomainDataConnections = DataAllowIWCrossDomainChoice.Checked;
			flag = true;
		}
		int num4 = ConvertFromTextToInt(DataSessionStateSizeDefaultThreshold.Text) * 1024;
		if (num4 != local.MaxSizeOfUserFormState && num4 >= 0)
		{
			local.MaxSizeOfUserFormState = num4;
			flag = true;
		}
		int num5 = ConvertFromTextToInt(DataPostbacksPerSessionDefaultThreshold.Text);
		if (num5 != local.MaxPostbacksPerSession && num5 >= 0)
		{
			local.MaxPostbacksPerSession = num5;
			flag = true;
		}
		int num6 = ConvertFromTextToInt(DataActionsPerPostbackDefaultThreshold.Text);
		if (num6 != local.MaxUserActionsPerPostback && num6 >= 0)
		{
			local.MaxUserActionsPerPostback = num6;
			flag = true;
		}
		int num7 = ConvertFromTextToInt(ActiveSessionsTimeout.Text);
		if (num7 != local.ActiveSessionsTimeout && num7 >= 0)
		{
			local.ActiveSessionsTimeout = num7;
			flag = true;
		}
		if (flag)
		{
			((SPPersistedObject)local).Update();
		}
		HandleFinish();
	}
}
