using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class EventDetailsPage : ContentDeploymentPageBase
{
	protected const string EventIndexQueryStringKey = "EventIndex";

	private const string PreviousNextEventImageUrl = "/_layouts/{0}/images/{1}";

	private const string PreviousEventImageFileName = "prevevent.gif";

	private const string NextEventImageFileName = "nextevent.gif";

	protected JobReportBase reportObject;

	protected HyperLink previousEventLinkImage;

	protected HyperLink nextEventLinkText;

	protected HyperLink nextEventLinkImage;

	protected HyperLink previousEventLinkText;

	protected Literal eventTopTitle;

	protected Literal name;

	protected Literal migrationSourceServer;

	protected Literal migrationSourceDatabase;

	protected Literal jobDescription;

	protected Literal pathName;

	protected Literal phase;

	protected Literal sourceUrl;

	protected Literal destinationUrl;

	protected Literal time;

	protected Literal eventTitle;

	protected Literal severity;

	protected Literal eventDescription;

	protected Literal recommendation;

	protected Literal objectValue;

	protected TableRow nameRow;

	protected TableRow jobDescriptionRow;

	protected TableRow pathRow;

	protected TableRow sourceServerRow;

	protected TableRow sourceDatabaseRow;

	protected TableRow phaseRow;

	protected TableRow sourceUrlRow;

	protected TableRow destinationUrlRow;

	protected TableRow timeRow;

	protected TableRow titleRow;

	protected TableRow severityRow;

	protected TableRow eventDescriptionRow;

	protected TableRow recommendationRow;

	protected TableRow objectRow;

	private ReportMessage eventMessage;

	private int eventIndex = -1;

	protected abstract JobReportBase Report { get; }

	protected ReportMessage EventMessage
	{
		get
		{
			if (eventMessage == null)
			{
				string value = ((Page)(object)this).Request.QueryString["EventIndex"];
				if (string.IsNullOrEmpty(value))
				{
					throw new ContentDeploymentException(Resources.GetString("DeployEventDetailsEventIndexRequired"));
				}
				int num = -1;
				try
				{
					num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				}
				catch (FormatException innerException)
				{
					throw new ContentDeploymentException(Resources.GetString("DeployEventDetailsEventIndexIncorrectFormat"), innerException);
				}
				catch (OverflowException innerException2)
				{
					throw new ContentDeploymentException(Resources.GetString("DeployEventDetailsEventIndexOverflow"), innerException2);
				}
				eventMessage = Report.VisibleReportMessages[num];
			}
			return eventMessage;
		}
	}

	protected int EventIndex
	{
		get
		{
			if (eventIndex == -1)
			{
				string value = ((Page)(object)this).Request.QueryString["EventIndex"];
				if (string.IsNullOrEmpty(value))
				{
					throw new ContentDeploymentException(Resources.GetString("DeployEventDetailsEventIndexRequired"));
				}
				try
				{
					eventIndex = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				}
				catch (FormatException innerException)
				{
					throw new ContentDeploymentException(Resources.GetString("DeployEventDetailsEventIndexIncorrectFormat"), innerException);
				}
				catch (OverflowException innerException2)
				{
					throw new ContentDeploymentException(Resources.GetString("DeployEventDetailsEventIndexOverflow"), innerException2);
				}
			}
			return eventIndex;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(862616165u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeploymentJobHistoryPage.OnInit", null);
		previousEventLinkImage.ImageUrl = string.Format(CultureInfo.InvariantCulture, "/_layouts/{0}/images/{1}", new object[2]
		{
			Thread.CurrentThread.CurrentUICulture.LCID,
			"prevevent.gif"
		});
		nextEventLinkImage.ImageUrl = string.Format(CultureInfo.InvariantCulture, "/_layouts/{0}/images/{1}", new object[2]
		{
			Thread.CurrentThread.CurrentUICulture.LCID,
			"nextevent.gif"
		});
		ShowControls();
		LoadValues();
	}

	protected virtual void ShowControls()
	{
		nameRow.Visible = true;
		jobDescriptionRow.Visible = true;
		destinationUrlRow.Visible = true;
		timeRow.Visible = true;
		titleRow.Visible = true;
		severityRow.Visible = true;
		eventDescriptionRow.Visible = true;
		recommendationRow.Visible = true;
		objectRow.Visible = true;
	}

	protected virtual void LoadValues()
	{
		eventTopTitle.Text = SPHttpUtility.HtmlEncode(EventMessage.Title);
		time.Text = SPHttpUtility.HtmlEncode(DeployUtilities.UTCDateTimeToLocalTimeZone(EventMessage.Time));
		eventTitle.Text = SPHttpUtility.HtmlEncode(EventMessage.Title);
		severity.Text = SPHttpUtility.NoEncode(DeployUtilities.GetStringFromSeverity(EventMessage.Severity));
		eventDescription.Text = SPHttpUtility.HtmlEncode(EventMessage.Description);
		recommendation.Text = SPHttpUtility.NoEncode(EventMessage.Recommendation);
		objectValue.Text = SPHttpUtility.HtmlEncode(EventMessage.ObjectName);
		phase.Text = SPHttpUtility.HtmlEncode(EventMessage.Phase);
	}
}
