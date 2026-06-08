using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DeploymentObjectStatusPage : ContentDeploymentPageBase
{
	private const string StatusImageFormatString = "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />";

	private const string ErrorImage = "DeployReportError.gif";

	private const string WarningImage = "DeployReportWarning.gif";

	private const string InformationImage = "DeployReportInfo.gif";

	protected TextBox objectUrlText;

	protected Button getStatusButton;

	protected Label invalidObjUrlMessage;

	protected Literal objectUrl;

	protected Table objectStatusTable;

	protected Table objectTable;

	protected Literal lastMajorVersion;

	protected Literal lastMajorModified;

	protected Literal lastMinorVersion;

	protected Literal lastMinorModified;

	protected Literal scheduleStart;

	protected Literal scheduleStop;

	protected SPGridView deployStatusGridView;

	protected Table destinationObjectStatusTable;

	protected Label depPathNotFoundMessage;

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(862616118u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeploymentObjectStatusPage.OnInit", null);
	}

	protected void OnGetStatusButtonClick(object sender, CommandEventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			ULS.SendTraceTag(862616119u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeploymentStatusPage.OnGetStatusButtonClick:  Page.IsValid == false");
			return;
		}
		string text = objectUrlText.Text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			LoadValues(text);
		}
	}

	protected string GetStatusImage(DateTime majorDateTime, DateTime minorDateTime)
	{
		if (majorDateTime != DateTime.MinValue || minorDateTime != DateTime.MinValue)
		{
			string text = DeployUtilities.UTCDateTimeToLocalTimeZone(majorDateTime);
			string text2 = DeployUtilities.UTCDateTimeToLocalTimeZone(minorDateTime);
			if (string.IsNullOrEmpty(text) || majorDateTime == DateTime.MinValue)
			{
				text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
			}
			if (string.IsNullOrEmpty(text2) || minorDateTime == DateTime.MinValue)
			{
				text2 = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
			}
			if (string.Equals(text, lastMajorModified.Text, StringComparison.Ordinal) && string.Equals(text2, lastMinorModified.Text, StringComparison.Ordinal))
			{
				return string.Format(CultureInfo.InvariantCulture, "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />", new object[2]
				{
					SPHttpUtility.HtmlUrlAttributeEncode("DeployReportInfo.gif"),
					HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployStatusInformationMessageAltText"))
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />", new object[2]
			{
				SPHttpUtility.HtmlUrlAttributeEncode("DeployReportWarning.gif"),
				HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployStatusWarningMessageAltText"))
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "<img src=\"/_layouts/images/{0}\" alt=\"{1}\" />", new object[2]
		{
			SPHttpUtility.HtmlUrlAttributeEncode("DeployReportError.gif"),
			HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("DeployStatusErrorMessageAltText"))
		});
	}

	protected static string GetDestinationTime(DateTime datetime)
	{
		if (datetime != DateTime.MinValue)
		{
			return SPHttpUtility.HtmlEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(datetime));
		}
		return SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
	}

	protected static string GetDestinationObjectLink(DateTime majorDateTime, DateTime minorDateTime, string url)
	{
		if (majorDateTime != DateTime.MinValue || minorDateTime != DateTime.MinValue)
		{
			return SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(url, Resources.GetString("DeployStatusDestinationUrlAltText")));
		}
		return SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusObjectNotFound"));
	}

	private void LoadValues(string url)
	{
		PublishingObjectStatus objectStatus = PublishingObjectStatus.GetObjectStatus(url);
		if (objectStatus.ObjectType == PublishingObjectType.FileNotFound || objectStatus.ObjectType == PublishingObjectType.Undefined)
		{
			invalidObjUrlMessage.Visible = true;
			invalidObjUrlMessage.ForeColor = Color.Red;
			objectStatusTable.Visible = true;
			objectTable.Visible = false;
			destinationObjectStatusTable.Visible = false;
			return;
		}
		invalidObjUrlMessage.Visible = false;
		objectStatusTable.Visible = false;
		objectTable.Visible = true;
		objectUrl.Text = SPHttpUtility.NoEncode(CommonUtilities.GetUrlLink(objectStatus.Url, Resources.GetString("DeployStatusLocalUrlAltText")));
		if (objectStatus.LastMajorVersion != 0m)
		{
			lastMajorVersion.Text = SPHttpUtility.HtmlEncode(objectStatus.LastMajorVersion.ToString(CultureInfo.CurrentUICulture));
			lastMajorModified.Text = SPHttpUtility.HtmlEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(objectStatus.LastMajorModifiedTime));
		}
		else
		{
			lastMajorVersion.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNoneVersion"));
			lastMajorModified.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
		}
		if (objectStatus.LastMinorVersion != 0m)
		{
			lastMinorVersion.Text = SPHttpUtility.HtmlEncode(objectStatus.LastMinorVersion.ToString(CultureInfo.CurrentUICulture));
			lastMinorModified.Text = SPHttpUtility.HtmlEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(objectStatus.LastMinorModifiedTime));
		}
		else
		{
			lastMinorVersion.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNoneVersion"));
			lastMinorModified.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
		}
		if (objectStatus.ScheduledStartTime == ScheduledItem.ImmediateDate || objectStatus.ScheduledStartTime == DateTime.UtcNow)
		{
			scheduleStart.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNowTime"));
		}
		else if (objectStatus.ScheduledStartTime == ScheduledItem.NeverEndDate || objectStatus.ScheduledStartTime == DateTime.MinValue || objectStatus.ScheduledStartTime == DateTime.MaxValue)
		{
			scheduleStart.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
		}
		else
		{
			scheduleStart.Text = SPHttpUtility.HtmlEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(objectStatus.ScheduledStartTime));
		}
		if (objectStatus.ScheduledEndTime == ScheduledItem.NeverEndDate || objectStatus.ScheduledEndTime == DateTime.MaxValue)
		{
			scheduleStop.Text = SPHttpUtility.HtmlEncode(Resources.GetString("DeployStatusNeverTime"));
		}
		else
		{
			scheduleStop.Text = SPHttpUtility.HtmlEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(objectStatus.ScheduledEndTime));
		}
		BindToDeployDesitnations(url);
	}

	private void BindToDeployDesitnations(string url)
	{
		Collection<PublishingObjectStatus> deploymentObjectStatusCollection = PublishingObjectStatus.GetDeploymentObjectStatusCollection(url);
		if (deploymentObjectStatusCollection.Count == 0)
		{
			destinationObjectStatusTable.Visible = true;
			depPathNotFoundMessage.ForeColor = Color.Red;
		}
		else
		{
			destinationObjectStatusTable.Visible = false;
			((BaseDataBoundControl)(object)deployStatusGridView).DataSource = deploymentObjectStatusCollection;
			((Control)(object)deployStatusGridView).DataBind();
		}
	}
}
