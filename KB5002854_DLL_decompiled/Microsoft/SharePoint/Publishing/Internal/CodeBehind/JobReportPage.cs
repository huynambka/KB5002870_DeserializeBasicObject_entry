using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class JobReportPage : ContentDeploymentPageBase, IPostBackEventHandler
{
	public const string ReportIdQueryStringKey = "ReportId";

	public const string CancelJobPostBackArgument = "CancelJob";

	private const string SeverityImageFormatString = "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />";

	private const string ErrorImage = "DeployReportError.gif";

	private const string WarningImage = "DeployReportWarning.gif";

	private const string InformationImage = "DeployReportInfo.gif";

	private const string SCRIPTID = "DeployReportPageRefreshJavaScriptID";

	private const string DeployReportRunningJobScriptTemplate1 = "\tsetTimeout('doRefresh();', ";

	private const string DeployReportRunningJobScriptTemplate2 = ");\n\tfunction doRefresh()\n\t{\n\t\twindow.location.href = window.location.href;\n\t}\n";

	protected const int RunningJobRefreshTimeoutInSeconds = 30;

	protected const string EventDetailsLinkFormatString = "<a href=\"{0}\" alt=\"{1}\">{2}</a>";

	protected JobReportBase reportObject;

	protected SPGridView errorsAndWarningsGridView;

	protected Literal name;

	protected Literal description;

	protected Literal pathName;

	protected Literal migrationSourceServer;

	protected Literal migrationSourceDatabase;

	protected Literal runStatus;

	protected Literal testStatusDescription;

	protected Literal phase;

	protected Literal errorCount;

	protected Literal warningCount;

	protected Literal sourceUrl;

	protected Literal destinationUrl;

	protected Literal objectsDeployedMigratedLabel;

	protected Literal objectsDeployedMigrated;

	protected Literal objectsExported;

	protected Literal objectsImported;

	protected Literal contentSizeLabel;

	protected Literal contentSize;

	protected Literal durationLabel;

	protected Literal duration;

	protected Literal startTime;

	protected Literal endTime;

	protected Button cancelJobButton;

	protected HyperLink downLoadReport;

	protected LinksTable reportDownloadLinks;

	protected Literal downloadreportLabel;

	protected TableRow nameRow;

	protected TableRow descriptionRow;

	protected TableRow pathRow;

	protected TableRow sourceServerRow;

	protected TableRow sourceDatabaseRow;

	protected TableRow runStatusRow;

	protected TableRow testStatusDescriptionRow;

	protected TableRow phaseRow;

	protected TableRow errorCountRow;

	protected TableRow warningCountRow;

	protected TableRow sourceUrlRow;

	protected TableRow destinationUrlRow;

	protected TableRow objectsDeployedMigratedRow;

	protected TableRow objectsExportedRow;

	protected TableRow objectsImportedRow;

	protected TableRow contentSizeRow;

	protected TableRow durationRow;

	protected TableRow startTimeRow;

	protected TableRow endTimeRow;

	protected TableRow cancelJobButtonRow;

	private int messageIndex;

	protected abstract JobReportBase Report { get; }

	protected int MessageIndex => checked(messageIndex++);

	public void RaisePostBackEvent(string eventArgument)
	{
		string text;
		if ((text = eventArgument) != null)
		{
			_ = text == "CancelJob";
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(862616167u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeploymentJobHistoryPage.OnInit", null);
		ShowControls();
		LoadValues();
		BindToErrorsAndWarnings();
	}

	protected virtual void ShowControls()
	{
		nameRow.Visible = true;
		descriptionRow.Visible = true;
		runStatusRow.Visible = true;
		warningCountRow.Visible = true;
		errorCountRow.Visible = true;
		destinationUrlRow.Visible = true;
		startTimeRow.Visible = true;
		durationRow.Visible = true;
		contentSizeRow.Visible = Report.IsContentSizeSet;
		((Control)(object)reportDownloadLinks).Visible = true;
		if (Report.AttachmentMessageFile != null)
		{
			downLoadReport.Enabled = true;
			downLoadReport.NavigateUrl = Report.AttachmentFileUrl;
			if (Report.ReportMessages.Count > 100)
			{
				downloadreportLabel.Visible = true;
			}
		}
	}

	protected virtual void LoadValues()
	{
		errorCount.Text = SPHttpUtility.NoEncode(Report.ErrorCount.ToString(CultureInfo.CurrentUICulture));
		warningCount.Text = SPHttpUtility.NoEncode(Report.WarningCount.ToString(CultureInfo.CurrentUICulture));
		objectsDeployedMigrated.Text = SPHttpUtility.NoEncode(Report.ImportedObjectCount.ToString(CultureInfo.CurrentUICulture));
		objectsExported.Text = SPHttpUtility.NoEncode(Report.ExportedObjectCount.ToString(CultureInfo.CurrentUICulture));
		objectsImported.Text = SPHttpUtility.NoEncode(Report.ImportedObjectCount.ToString(CultureInfo.CurrentUICulture));
		if (Report.UseCompression)
		{
			contentSizeLabel.Text = SPHttpUtility.NoEncode(Resources.GetString("DeployMigrationCompressedContentSizeLabel"));
		}
		else
		{
			contentSizeLabel.Text = SPHttpUtility.NoEncode(Resources.GetString("DeployMigrationContentSizeLabel"));
		}
		decimal d = (decimal)((double)Report.ContentSize / 1048576.0);
		d = decimal.Round(d, 2);
		contentSize.Text = SPHttpUtility.NoEncode(d.ToString(NumberFormatInfo.CurrentInfo));
		startTime.Text = SPHttpUtility.NoEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(Report.StartTime));
		endTime.Text = SPHttpUtility.NoEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(Report.EndTime));
		TimeSpan timeSpan = ((!string.IsNullOrEmpty(endTime.Text)) ? Report.EndTime.Subtract(Report.StartTime) : DateTime.UtcNow.Subtract(Report.StartTime));
		duration.Text = SPHttpUtility.NoEncode(Resources.GetFormattedString("DeployMigrationReportDurationFormat", checked((int)timeSpan.TotalHours), timeSpan.Minutes, timeSpan.Seconds));
	}

	protected static string GetErrorWarningImage(int severity)
	{
		return (MessageSeverity)severity switch
		{
			MessageSeverity.Error => string.Format(CultureInfo.InvariantCulture, "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode("DeployReportError.gif"),
				HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployJobReportErrorMessageAltText"))
			}), 
			MessageSeverity.Warning => string.Format(CultureInfo.InvariantCulture, "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode("DeployReportWarning.gif"),
				HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployJobReportWarningMessageAltText"))
			}), 
			MessageSeverity.Informational => string.Format(CultureInfo.InvariantCulture, "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode("DeployReportInfo.gif"),
				HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployJobReportInformationMessageAltText"))
			}), 
			_ => throw new ContentDeploymentException(Resources.GetFormattedString("DeployJobReportUnknownMessageSeverity")), 
		};
	}

	protected void GenerateRefreshScript(int timeoutInSeconds)
	{
		if (timeoutInSeconds >= 2147483)
		{
			throw new ArgumentOutOfRangeException("timeoutInSeconds", Resources.GetFormattedString("DeployReportScriptTimeoutRange", 2147483));
		}
		string text = "\tsetTimeout('doRefresh();', " + checked(timeoutInSeconds * 1000).ToString(CultureInfo.InvariantCulture) + ");\n\tfunction doRefresh()\n\t{\n\t\twindow.location.href = window.location.href;\n\t}\n";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "DeployReportPageRefreshJavaScriptID", text);
	}

	protected static string ConvertDateTimeToLocalTimeZone(object o)
	{
		string result = string.Empty;
		try
		{
			if (o != null)
			{
				DateTime dt = (DateTime)o;
				result = DeployUtilities.UTCDateTimeToLocalTimeZone(dt);
			}
		}
		catch (InvalidCastException)
		{
		}
		return result;
	}

	protected abstract string GetEventDetailLink(string title);

	protected virtual string GetObjectNameForGridView(object name)
	{
		return (string)name;
	}

	protected abstract void OnCancelJobButtonClick(object sender, CommandEventArgs e);

	private void BindToErrorsAndWarnings()
	{
		((BaseDataBoundControl)(object)errorsAndWarningsGridView).DataSource = Report.VisibleReportMessages;
		((Control)(object)errorsAndWarningsGridView).DataBind();
	}
}
