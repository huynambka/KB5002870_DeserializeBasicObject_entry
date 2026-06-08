using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.TranslationServices.Parsing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.TranslationServices.AdminUI;

public class Manage : GlobalAdminPageBase, IFormattable
{
	private TranslationServiceApplication m_serviceApp;

	private List<CheckBox> m_extensionCheckBoxes;

	private bool m_delegatedAdmin;

	private PlaceHolder m_enabledFileExtensionsPlaceHolder;

	private Panel m_requestTimerPanel;

	private Label m_serviceTitle;

	private RadioButton m_disableBinaryFileScanYes;

	private RadioButton m_disableBinaryFileScanNo;

	private TextBox m_recycleThreshold;

	private InputFormRangeValidator m_recycleThresholdValidator;

	private TextBox m_totalActiveProcesses;

	private InputFormRangeValidator m_totalActiveProcessesValidator;

	private TextBox m_requestTimer;

	private InputFormRangeValidator m_requestTimerValidator;

	private TextBox m_maxJobsPerWorker;

	private InputFormRangeValidator m_maxJobsPerWorkerValidator;

	private TextBox m_maximumConversionAttempts;

	private InputFormRangeValidator m_maximumConversionAttemptsValidator;

	private TextBox m_maximumSyncConversionRequests;

	private InputFormRangeValidator m_maximumSyncConversionRequestsValidator;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected Label ServiceTitle
	{
		get
		{
			return m_serviceTitle;
		}
		set
		{
			m_serviceTitle = value;
		}
	}

	protected RadioButton DisableBinaryFileScanYes
	{
		get
		{
			return m_disableBinaryFileScanYes;
		}
		set
		{
			m_disableBinaryFileScanYes = value;
		}
	}

	protected RadioButton DisableBinaryFileScanNo
	{
		get
		{
			return m_disableBinaryFileScanNo;
		}
		set
		{
			m_disableBinaryFileScanNo = value;
		}
	}

	protected TextBox RecycleThreshold
	{
		get
		{
			return m_recycleThreshold;
		}
		set
		{
			m_recycleThreshold = value;
		}
	}

	protected InputFormRangeValidator RecycleThresholdValidator
	{
		get
		{
			return m_recycleThresholdValidator;
		}
		set
		{
			m_recycleThresholdValidator = value;
		}
	}

	protected TextBox TotalActiveProcesses
	{
		get
		{
			return m_totalActiveProcesses;
		}
		set
		{
			m_totalActiveProcesses = value;
		}
	}

	protected InputFormRangeValidator TotalActiveProcessesValidator
	{
		get
		{
			return m_totalActiveProcessesValidator;
		}
		set
		{
			m_totalActiveProcessesValidator = value;
		}
	}

	protected PlaceHolder EnabledFileExtensionsPlaceHolder
	{
		get
		{
			return m_enabledFileExtensionsPlaceHolder;
		}
		set
		{
			m_enabledFileExtensionsPlaceHolder = value;
		}
	}

	protected Panel RequestTimerPanel
	{
		get
		{
			return m_requestTimerPanel;
		}
		set
		{
			m_requestTimerPanel = value;
		}
	}

	protected TextBox RequestTimer
	{
		get
		{
			return m_requestTimer;
		}
		set
		{
			m_requestTimer = value;
		}
	}

	protected InputFormRangeValidator RequestTimerValidator
	{
		get
		{
			return m_requestTimerValidator;
		}
		set
		{
			m_requestTimerValidator = value;
		}
	}

	protected TextBox MaxJobsPerWorker
	{
		get
		{
			return m_maxJobsPerWorker;
		}
		set
		{
			m_maxJobsPerWorker = value;
		}
	}

	protected InputFormRangeValidator MaxJobsPerWorkerValidator
	{
		get
		{
			return m_maxJobsPerWorkerValidator;
		}
		set
		{
			m_maxJobsPerWorkerValidator = value;
		}
	}

	protected TextBox MaximumConversionAttempts
	{
		get
		{
			return m_maximumConversionAttempts;
		}
		set
		{
			m_maximumConversionAttempts = value;
		}
	}

	protected InputFormRangeValidator MaximumConversionAttemptsValidator
	{
		get
		{
			return m_maximumConversionAttemptsValidator;
		}
		set
		{
			m_maximumConversionAttemptsValidator = value;
		}
	}

	protected TextBox MaximumSyncConversionRequests
	{
		get
		{
			return m_maximumSyncConversionRequests;
		}
		set
		{
			m_maximumSyncConversionRequests = value;
		}
	}

	protected InputFormRangeValidator MaximumSyncConversionRequestsValidator
	{
		get
		{
			return m_maximumSyncConversionRequestsValidator;
		}
		set
		{
			m_maximumSyncConversionRequestsValidator = value;
		}
	}

	protected TextBox MaximumBinaryFileSize { get; set; }

	protected InputFormRangeValidator MaximumBinaryFileSizeValidator { get; set; }

	protected TextBox MaximumTextFileSize { get; set; }

	protected InputFormRangeValidator MaximumTextFileSizeValidator { get; set; }

	protected TextBox MaximumWordCharacterCount { get; set; }

	protected InputFormRangeValidator MaximumWordCharacterCountValidator { get; set; }

	protected RadioButton NoExpirationButton { get; set; }

	protected RadioButton JobExpirationDaysButton { get; set; }

	protected TextBox JobExpirationDays { get; set; }

	protected InputFormRangeValidator JobExpirationDaysValidator { get; set; }

	protected RadioButton MaxItemsPerDayNoLimitButton { get; set; }

	protected RadioButton MaxItemsPerDayButton { get; set; }

	protected TextBox MaxItemsPerDay { get; set; }

	protected InputFormRangeValidator MaxItemsPerDayValidator { get; set; }

	protected RadioButton MaxItemsPerPartitionPerDayNoLimitButton { get; set; }

	protected RadioButton MaxItemsPerPartitionPerDayButton { get; set; }

	protected TextBox MaxItemsPerPartitionPerDay { get; set; }

	protected InputFormRangeValidator MaxItemsPerPartitionPerDayValidator { get; set; }

	protected RadioButton UseDefaultInternetSettings { get; set; }

	protected RadioButton UseProxy { get; set; }

	protected TextBox ProxyAddress { get; set; }

	protected TextBox ProxyPort { get; set; }

	protected InputFormCustomValidator ProxyAddressValidator { get; set; }

	protected InputFormRangeValidator ProxyPortValidator { get; set; }

	protected override void OnInit(EventArgs e)
	{
		((Page)this).OnInit(e);
		TranslationService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<TranslationService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, SPFarm.Local));
		}
		Guid guid = new Guid(((Page)this).Request.QueryString["id"]);
		m_serviceApp = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<TranslationServiceApplication>(guid);
		if ((SPPersistedObject)(object)m_serviceApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppProxyNotFound_Id, guid));
		}
		m_serviceApp.DemandAdministrationAccess();
		m_enabledFileExtensionsPlaceHolder.Controls.Add(CreateEnabledFileExtensionsControl());
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		m_delegatedAdmin = !SPFarm.Local.CurrentUserIsAdministrator();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			m_disableBinaryFileScanNo.Checked = !m_serviceApp.DisableBinaryFileScan;
			m_disableBinaryFileScanYes.Checked = m_serviceApp.DisableBinaryFileScan;
			m_recycleThreshold.Text = m_serviceApp.RecycleProcessThreshold.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_recycleThresholdValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 1000);
			((BaseCompareValidator)(object)m_recycleThresholdValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_recycleThresholdValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_recycleThresholdValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			m_totalActiveProcesses.Text = m_serviceApp.TotalActiveProcesses.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_totalActiveProcessesValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 5);
			((BaseCompareValidator)(object)m_totalActiveProcessesValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_totalActiveProcessesValidator).MaximumValue = 5.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_totalActiveProcessesValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			if (m_delegatedAdmin)
			{
				m_requestTimerPanel.Visible = false;
				m_requestTimerPanel.Enabled = false;
			}
			else
			{
				m_requestTimer.Text = m_serviceApp.TimerJobFrequency.TotalMinutes.ToString(CultureInfo.CurrentUICulture);
				((BaseValidator)(object)m_requestTimerValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, (int)Constants.TimerJobFrequencyMin.TotalMinutes, (int)Constants.TimerJobFrequencyMax.TotalMinutes);
				((RangeValidator)(object)m_requestTimerValidator).MaximumValue = ((int)Constants.TimerJobFrequencyMax.TotalMinutes).ToString(CultureInfo.CurrentUICulture);
				((RangeValidator)(object)m_requestTimerValidator).MinimumValue = ((int)Constants.TimerJobFrequencyMin.TotalMinutes).ToString(CultureInfo.CurrentUICulture);
				((BaseCompareValidator)(object)m_requestTimerValidator).Type = ValidationDataType.Integer;
			}
			m_maxJobsPerWorker.Text = m_serviceApp.ConversionsPerInstance.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maxJobsPerWorkerValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 1000);
			((BaseCompareValidator)(object)m_maxJobsPerWorkerValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maxJobsPerWorkerValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maxJobsPerWorkerValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			m_maximumConversionAttempts.Text = m_serviceApp.MaximumConversionAttempts.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maximumConversionAttemptsValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 10);
			((BaseCompareValidator)(object)m_maximumConversionAttemptsValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maximumConversionAttemptsValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maximumConversionAttemptsValidator).MaximumValue = 10.ToString(CultureInfo.CurrentUICulture);
			m_maximumSyncConversionRequests.Text = m_serviceApp.MaximumSyncTranslationRequests.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maximumSyncConversionRequestsValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 0, 300);
			((BaseCompareValidator)(object)m_maximumSyncConversionRequestsValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maximumSyncConversionRequestsValidator).MinimumValue = 0.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maximumSyncConversionRequestsValidator).MaximumValue = 300.ToString(CultureInfo.CurrentUICulture);
			MaximumBinaryFileSize.Text = m_serviceApp.MaximumBinaryFileSize.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)MaximumBinaryFileSizeValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 100, 524288);
			((BaseCompareValidator)(object)MaximumBinaryFileSizeValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)MaximumBinaryFileSizeValidator).MinimumValue = 100.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)MaximumBinaryFileSizeValidator).MaximumValue = 524288.ToString(CultureInfo.CurrentUICulture);
			MaximumTextFileSize.Text = m_serviceApp.MaximumTextFileSize.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)MaximumTextFileSizeValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 100, 15360);
			((BaseCompareValidator)(object)MaximumTextFileSizeValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)MaximumTextFileSizeValidator).MinimumValue = 100.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)MaximumTextFileSizeValidator).MaximumValue = 15360.ToString(CultureInfo.CurrentUICulture);
			MaximumWordCharacterCount.Text = m_serviceApp.MaximumWordCharacterCount.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)MaximumWordCharacterCountValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 10000, 10000000);
			((BaseCompareValidator)(object)MaximumWordCharacterCountValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)MaximumWordCharacterCountValidator).MinimumValue = 10000.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)MaximumWordCharacterCountValidator).MaximumValue = 10000000.ToString(CultureInfo.CurrentUICulture);
			if (m_serviceApp.JobExpirationDays == 0)
			{
				NoExpirationButton.Checked = true;
			}
			else
			{
				JobExpirationDaysButton.Checked = true;
				JobExpirationDays.Text = m_serviceApp.JobExpirationDays.ToString(CultureInfo.CurrentUICulture);
			}
			((BaseValidator)(object)JobExpirationDaysValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 1000);
			((BaseCompareValidator)(object)JobExpirationDaysValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)JobExpirationDaysValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)JobExpirationDaysValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
			if (m_serviceApp.MaximumItemsPerDay == 0)
			{
				MaxItemsPerDayNoLimitButton.Checked = true;
			}
			else
			{
				MaxItemsPerDayButton.Checked = true;
				MaxItemsPerDay.Text = m_serviceApp.MaximumItemsPerDay.ToString(CultureInfo.CurrentUICulture);
			}
			((BaseValidator)(object)MaxItemsPerDayValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 100, 1000000);
			((BaseCompareValidator)(object)MaxItemsPerDayValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)MaxItemsPerDayValidator).MinimumValue = 100.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)MaxItemsPerDayValidator).MaximumValue = 1000000.ToString(CultureInfo.CurrentUICulture);
			if (m_serviceApp.MaximumItemsPerPartitionPerDay == 0)
			{
				MaxItemsPerPartitionPerDayNoLimitButton.Checked = true;
			}
			else
			{
				MaxItemsPerPartitionPerDayButton.Checked = true;
				MaxItemsPerPartitionPerDay.Text = m_serviceApp.MaximumItemsPerPartitionPerDay.ToString(CultureInfo.CurrentUICulture);
			}
			((BaseValidator)(object)MaxItemsPerPartitionPerDayValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 100, 1000000);
			((BaseCompareValidator)(object)MaxItemsPerPartitionPerDayValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)MaxItemsPerPartitionPerDayValidator).MinimumValue = 100.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)MaxItemsPerPartitionPerDayValidator).MaximumValue = 1000000.ToString(CultureInfo.CurrentUICulture);
			if (m_serviceApp.MachineTranslationWebProxyAddress == null)
			{
				UseDefaultInternetSettings.Checked = true;
			}
			else
			{
				Uri uri = new Uri(m_serviceApp.MachineTranslationWebProxyAddress);
				UseProxy.Checked = true;
				ProxyAddress.Text = uri.Host;
				ProxyPort.Text = uri.Port.ToString(CultureInfo.CurrentUICulture);
			}
			((BaseValidator)(object)ProxyAddressValidator).ErrorMessage = ResourceHelper.GetString(LocStringId.AdminUiInvalidProxyAddress);
			((BaseValidator)(object)ProxyPortValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 0, 65535);
			((BaseCompareValidator)(object)ProxyPortValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)ProxyPortValidator).MinimumValue = 0.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)ProxyPortValidator).MaximumValue = 65535.ToString(CultureInfo.CurrentUICulture);
		}
		((CustomValidator)(object)ProxyAddressValidator).ServerValidate += ValidateWebProxyAddress;
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest())
		{
			throw new UnauthorizedAccessException();
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137182u, Microsoft.Office.ConversionServices.Log.Category.AdminUI, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T}: Beginning to change {1:T}", this, m_serviceApp);
		try
		{
			m_serviceApp.DisableBinaryFileScan = !m_disableBinaryFileScanNo.Checked;
			m_serviceApp.RecycleProcessThreshold = int.Parse(m_recycleThreshold.Text, CultureInfo.CurrentCulture);
			m_serviceApp.TotalActiveProcesses = int.Parse(m_totalActiveProcesses.Text, CultureInfo.CurrentCulture);
			m_serviceApp.TranslationsPerInstance = int.Parse(m_maxJobsPerWorker.Text, CultureInfo.CurrentCulture);
			m_serviceApp.MaximumTranslationAttempts = int.Parse(m_maximumConversionAttempts.Text, CultureInfo.CurrentUICulture);
			m_serviceApp.MaximumSyncTranslationRequests = int.Parse(m_maximumSyncConversionRequests.Text, CultureInfo.CurrentUICulture);
			m_serviceApp.MaximumBinaryFileSize = int.Parse(MaximumBinaryFileSize.Text, CultureInfo.CurrentUICulture);
			m_serviceApp.MaximumTextFileSize = int.Parse(MaximumTextFileSize.Text, CultureInfo.CurrentUICulture);
			m_serviceApp.MaximumWordCharacterCount = int.Parse(MaximumWordCharacterCount.Text, CultureInfo.CurrentUICulture);
			if (NoExpirationButton.Checked || JobExpirationDays.Text.Length == 0)
			{
				m_serviceApp.JobExpirationDays = 0;
			}
			else
			{
				m_serviceApp.JobExpirationDays = int.Parse(JobExpirationDays.Text, CultureInfo.CurrentUICulture);
			}
			if (MaxItemsPerDayNoLimitButton.Checked || MaxItemsPerDay.Text.Length == 0)
			{
				m_serviceApp.MaximumItemsPerDay = 0;
			}
			else
			{
				m_serviceApp.MaximumItemsPerDay = int.Parse(MaxItemsPerDay.Text, CultureInfo.CurrentUICulture);
			}
			if (MaxItemsPerPartitionPerDayNoLimitButton.Checked || MaxItemsPerPartitionPerDay.Text.Length == 0)
			{
				m_serviceApp.MaximumItemsPerPartitionPerDay = 0;
			}
			else
			{
				m_serviceApp.MaximumItemsPerPartitionPerDay = int.Parse(MaxItemsPerPartitionPerDay.Text, CultureInfo.CurrentUICulture);
			}
			if (UseDefaultInternetSettings.Checked)
			{
				m_serviceApp.MachineTranslationWebProxyAddress = null;
			}
			else
			{
				Uri uri = new Uri("http://" + ProxyAddress.Text);
				int num = uri.Port;
				if (ProxyPort.Text.Length > 0)
				{
					num = int.Parse(ProxyPort.Text, CultureInfo.CurrentUICulture);
				}
				m_serviceApp.MachineTranslationWebProxyAddress = "http://" + uri.Host + ":" + num;
			}
			if (!m_delegatedAdmin)
			{
				m_serviceApp.UpdateTimerJobFrequency(new TimeSpan(0, int.Parse(m_requestTimer.Text, CultureInfo.CurrentCulture), 0));
			}
			m_serviceApp.SetEnabledFileExtensions(EnumerateEnabledExtensions());
			Microsoft.Office.ConversionServices.Log.TraceTag(137183u, Microsoft.Office.ConversionServices.Log.Category.AdminUI, Microsoft.Office.ConversionServices.Log.Level.Info, "{0:T}: Updating {1:T}", this, m_serviceApp);
			((SPPersistedObject)m_serviceApp).Update();
		}
		catch (Exception ex)
		{
			Microsoft.Office.ConversionServices.Log.TraceTag(2143120u, Microsoft.Office.ConversionServices.Log.Category.AdminUI, Microsoft.Office.ConversionServices.Log.Level.Error, "{0:T}: Error updating: {1}", this, ex);
			throw;
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137185u, Microsoft.Office.ConversionServices.Log.Category.AdminUI, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T}: Finished changing {1:T}", this, m_serviceApp);
		((GlobalAdminPageBase)this).RedirectOnOK();
	}

	private WebControl CreateEnabledFileExtensionsControl()
	{
		HorizontalAlign horizontalAlign = ((!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		Table table = new Table();
		table.CellPadding = 3;
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.Text = ResourceHelper.GetString(LocStringId.EnabledFileExtensionsParser);
		tableHeaderCell.Style.Add("font-weight", "bold");
		tableHeaderCell.HorizontalAlign = horizontalAlign;
		tableHeaderCell.Scope = TableHeaderScope.Column;
		tableHeaderRow.Cells.Add(tableHeaderCell);
		TableHeaderCell tableHeaderCell2 = new TableHeaderCell();
		tableHeaderCell2.Text = ResourceHelper.GetString(LocStringId.EnabledFileExtensionsFileFormat);
		tableHeaderCell2.Style.Add("font-weight", "bold");
		tableHeaderCell2.HorizontalAlign = horizontalAlign;
		tableHeaderCell2.Scope = TableHeaderScope.Column;
		tableHeaderRow.Cells.Add(tableHeaderCell2);
		table.Rows.Add(tableHeaderRow);
		m_extensionCheckBoxes = new List<CheckBox>();
		foreach (Type item in TranslationService.EnumerateParsers())
		{
			IDocumentParser documentParser = (IDocumentParser)Activator.CreateInstance(item);
			bool flag = true;
			foreach (string supportedFileExtension in documentParser.SupportedFileExtensions)
			{
				TableCell tableCell = new TableCell();
				if (flag)
				{
					tableCell.Text = documentParser.DisplayName;
					flag = false;
				}
				TableCell tableCell2 = new TableCell();
				CheckBox checkBox = new CheckBox();
				checkBox.Text = supportedFileExtension;
				checkBox.Checked = m_serviceApp.IsFileExtensionEnabled(supportedFileExtension);
				tableCell2.Controls.Add(checkBox);
				m_extensionCheckBoxes.Add(checkBox);
				TableRow tableRow = new TableRow();
				tableRow.Cells.Add(tableCell);
				tableRow.Cells.Add(tableCell2);
				table.Rows.Add(tableRow);
			}
		}
		return table;
	}

	private IEnumerable<string> EnumerateEnabledExtensions()
	{
		foreach (CheckBox checkBox in m_extensionCheckBoxes)
		{
			if (checkBox.Checked)
			{
				yield return checkBox.Text;
			}
		}
	}

	private void ValidateWebProxyAddress(object source, ServerValidateEventArgs e)
	{
		if (UseProxy.Checked)
		{
			e.IsValid = ProxyAddress.Text.Length > 0 && Uri.TryCreate("http://" + ProxyAddress.Text, UriKind.Absolute, out var result) && result.AbsolutePath.Length <= 1 && result.Fragment.Length == 0 && result.Query.Length == 0;
		}
		else
		{
			e.IsValid = true;
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Manage", formatProvider);
	}
}
