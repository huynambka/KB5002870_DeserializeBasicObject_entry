using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Word.Server.AdminUI;

public class Manage : GlobalAdminPageBase, IFormattable
{
	private WordServiceApplication m_sa;

	private bool m_delegatedAdmin;

	private Panel m_requestTimerPanel;

	private Label m_serviceTitle;

	private CheckBox m_openXmlDoc;

	private CheckBox m_wordOldDoc;

	private CheckBox m_richTextFile;

	private CheckBox m_webPage;

	private CheckBox m_wordXmlDoc;

	private RadioButton m_disableEmbeddedFontYes;

	private RadioButton m_disableEmbeddedFontNo;

	private RadioButton m_disableBinaryFileScanYes;

	private RadioButton m_disableBinaryFileScanNo;

	private TextBox m_maximumMemoryUsage;

	private InputFormRangeValidator m_maximumMemoryUsageValidator;

	private TextBox m_recycleThreshold;

	private InputFormRangeValidator m_recycleThresholdValidator;

	private TextBox m_totalActiveProcesses;

	private InputFormRangeValidator m_totalActiveProcessesValidator;

	private TextBox m_requestTimer;

	private InputFormRangeValidator m_requestTimerValidator;

	private TextBox m_maxJobsPerWorker;

	private InputFormRangeValidator m_maxJobsPerWorkerValidator;

	private TextBox m_jobTimeout;

	private InputFormRangeValidator m_jobTimeoutValidator;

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

	protected CheckBox OpenXmlDoc
	{
		get
		{
			return m_openXmlDoc;
		}
		set
		{
			m_openXmlDoc = value;
		}
	}

	protected CheckBox WordOldDoc
	{
		get
		{
			return m_wordOldDoc;
		}
		set
		{
			m_wordOldDoc = value;
		}
	}

	protected CheckBox RichTextFile
	{
		get
		{
			return m_richTextFile;
		}
		set
		{
			m_richTextFile = value;
		}
	}

	protected CheckBox WebPage
	{
		get
		{
			return m_webPage;
		}
		set
		{
			m_webPage = value;
		}
	}

	protected CheckBox WordXmlDoc
	{
		get
		{
			return m_wordXmlDoc;
		}
		set
		{
			m_wordXmlDoc = value;
		}
	}

	protected RadioButton DisableEmbeddedFontYes
	{
		get
		{
			return m_disableEmbeddedFontYes;
		}
		set
		{
			m_disableEmbeddedFontYes = value;
		}
	}

	protected RadioButton DisableEmbeddedFontNo
	{
		get
		{
			return m_disableEmbeddedFontNo;
		}
		set
		{
			m_disableEmbeddedFontNo = value;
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

	protected TextBox MaximumMemoryUsage
	{
		get
		{
			return m_maximumMemoryUsage;
		}
		set
		{
			m_maximumMemoryUsage = value;
		}
	}

	protected InputFormRangeValidator MaximumMemoryUsageValidator
	{
		get
		{
			return m_maximumMemoryUsageValidator;
		}
		set
		{
			m_maximumMemoryUsageValidator = value;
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

	protected TextBox JobTimeout
	{
		get
		{
			return m_jobTimeout;
		}
		set
		{
			m_jobTimeout = value;
		}
	}

	protected InputFormRangeValidator JobTimeoutValidator
	{
		get
		{
			return m_jobTimeoutValidator;
		}
		set
		{
			m_jobTimeoutValidator = value;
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

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
		Guid id = new Guid(((Page)this).Request.QueryString["id"]);
		m_sa = wordService.FindApplication(id, throwIfNotFound: true);
		m_sa.DemandAdministrationAccess();
		m_delegatedAdmin = !SPFarm.Local.CurrentUserIsAdministrator();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			m_openXmlDoc.Checked = m_sa.WordServiceFormats.OpenXmlDocument;
			m_wordOldDoc.Checked = m_sa.WordServiceFormats.Word972003Document;
			m_richTextFile.Checked = m_sa.WordServiceFormats.RichTextFormat;
			m_webPage.Checked = m_sa.WordServiceFormats.WebPage;
			m_wordXmlDoc.Checked = m_sa.WordServiceFormats.Word2003Xml;
			m_disableEmbeddedFontNo.Checked = !m_sa.DisableEmbeddedFonts;
			m_disableEmbeddedFontYes.Checked = m_sa.DisableEmbeddedFonts;
			m_disableBinaryFileScanNo.Checked = !m_sa.DisableBinaryFileScan;
			m_disableBinaryFileScanYes.Checked = m_sa.DisableBinaryFileScan;
			m_maximumMemoryUsage.Text = m_sa.MaximumMemoryUsage.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maximumMemoryUsageValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 10, 100);
			((BaseCompareValidator)(object)m_maximumMemoryUsageValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maximumMemoryUsageValidator).MaximumValue = 100.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maximumMemoryUsageValidator).MinimumValue = 10.ToString(CultureInfo.CurrentUICulture);
			m_recycleThreshold.Text = m_sa.RecycleProcessThreshold.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_recycleThresholdValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 1000);
			((BaseCompareValidator)(object)m_recycleThresholdValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_recycleThresholdValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_recycleThresholdValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			m_totalActiveProcesses.Text = m_sa.TotalActiveProcesses.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_totalActiveProcessesValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 1000);
			((BaseCompareValidator)(object)m_totalActiveProcessesValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_totalActiveProcessesValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_totalActiveProcessesValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			if (m_delegatedAdmin)
			{
				m_requestTimerPanel.Visible = false;
				m_requestTimerPanel.Enabled = false;
			}
			else
			{
				m_requestTimer.Text = m_sa.TimerJobFrequency.TotalMinutes.ToString(CultureInfo.CurrentUICulture);
				((BaseValidator)(object)m_requestTimerValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, (int)Constants.TimerJobFrequencyMin.TotalMinutes, (int)Constants.TimerJobFrequencyMax.TotalMinutes);
				((RangeValidator)(object)m_requestTimerValidator).MaximumValue = ((int)Constants.TimerJobFrequencyMax.TotalMinutes).ToString(CultureInfo.CurrentUICulture);
				((RangeValidator)(object)m_requestTimerValidator).MinimumValue = ((int)Constants.TimerJobFrequencyMin.TotalMinutes).ToString(CultureInfo.CurrentUICulture);
				((BaseCompareValidator)(object)m_requestTimerValidator).Type = ValidationDataType.Integer;
			}
			m_maxJobsPerWorker.Text = m_sa.ConversionsPerInstance.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maxJobsPerWorkerValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 1000);
			((BaseCompareValidator)(object)m_maxJobsPerWorkerValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maxJobsPerWorkerValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maxJobsPerWorkerValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			m_jobTimeout.Text = m_sa.ConversionTimeout.TotalMinutes.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_jobTimeoutValidator).MaximumValue = ((int)Constants.JobTimeoutMax.TotalMinutes).ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_jobTimeoutValidator).MinimumValue = ((int)Constants.JobTimeoutMin.TotalMinutes).ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_jobTimeoutValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, (int)Constants.JobTimeoutMin.TotalMinutes, (int)Constants.JobTimeoutMax.TotalMinutes);
			((BaseCompareValidator)(object)m_jobTimeoutValidator).Type = ValidationDataType.Integer;
			m_maximumConversionAttempts.Text = m_sa.MaximumConversionAttempts.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maximumConversionAttemptsValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 1, 10);
			((BaseCompareValidator)(object)m_maximumConversionAttemptsValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maximumConversionAttemptsValidator).MinimumValue = 1.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maximumConversionAttemptsValidator).MaximumValue = 10.ToString(CultureInfo.CurrentUICulture);
			m_maximumSyncConversionRequests.Text = m_sa.MaximumSyncConversionRequests.ToString(CultureInfo.CurrentUICulture);
			((BaseValidator)(object)m_maximumSyncConversionRequestsValidator).ErrorMessage = ResourceHelper.FormatString(LocStringId.AdminUiRangeErrorText, 0, 1000);
			((BaseCompareValidator)(object)m_maximumSyncConversionRequestsValidator).Type = ValidationDataType.Integer;
			((RangeValidator)(object)m_maximumSyncConversionRequestsValidator).MinimumValue = 0.ToString(CultureInfo.CurrentUICulture);
			((RangeValidator)(object)m_maximumSyncConversionRequestsValidator).MaximumValue = 1000.ToString(CultureInfo.CurrentUICulture);
		}
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		if (!((Page)this).IsValid)
		{
			return;
		}
		Log.TraceTag(1832023916u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Beginning to change {1:T}", this, m_sa);
		try
		{
			m_sa.WordServiceFormats.OpenXmlDocument = m_openXmlDoc.Checked;
			m_sa.WordServiceFormats.Word972003Document = m_wordOldDoc.Checked;
			m_sa.WordServiceFormats.RichTextFormat = m_richTextFile.Checked;
			m_sa.WordServiceFormats.WebPage = m_webPage.Checked;
			m_sa.WordServiceFormats.Word2003Xml = m_wordXmlDoc.Checked;
			m_sa.DisableEmbeddedFonts = !m_disableEmbeddedFontNo.Checked;
			m_sa.DisableBinaryFileScan = !m_disableBinaryFileScanNo.Checked;
			m_sa.RecycleProcessThreshold = int.Parse(m_recycleThreshold.Text, CultureInfo.CurrentCulture);
			m_sa.MaximumMemoryUsage = int.Parse(m_maximumMemoryUsage.Text, CultureInfo.CurrentCulture);
			m_sa.TotalActiveProcesses = int.Parse(m_totalActiveProcesses.Text, CultureInfo.CurrentCulture);
			m_sa.ConversionsPerInstance = int.Parse(m_maxJobsPerWorker.Text, CultureInfo.CurrentCulture);
			m_sa.ConversionTimeout = new TimeSpan(0, int.Parse(m_jobTimeout.Text, CultureInfo.CurrentCulture), 0);
			m_sa.MaximumConversionAttempts = int.Parse(m_maximumConversionAttempts.Text, CultureInfo.CurrentUICulture);
			m_sa.MaximumSyncConversionRequests = int.Parse(m_maximumSyncConversionRequests.Text, CultureInfo.CurrentUICulture);
			if (!m_delegatedAdmin)
			{
				m_sa.UpdateTimerJobFrequency(new TimeSpan(0, int.Parse(m_requestTimer.Text, CultureInfo.CurrentCulture), 0));
			}
			Log.TraceTag(1832023917u, Log.Category.AdminUI, Log.Level.Info, "{0:T}: Updating {1:T}", this, m_sa);
			((SPPersistedObject)m_sa).Update();
			((GlobalAdminPageBase)this).RedirectOnOK();
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832023918u, Log.Category.AdminUI, exc);
			throw;
		}
		Log.TraceTag(1832023919u, Log.Category.AdminUI, Log.Level.Verbose, "{0:T}: Finished changing {1:T}", this, m_sa);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Manage", formatProvider);
	}
}
