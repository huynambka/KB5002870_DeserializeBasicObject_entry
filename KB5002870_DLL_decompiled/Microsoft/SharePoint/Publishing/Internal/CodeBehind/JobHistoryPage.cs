using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class JobHistoryPage : ContentDeploymentPageBase
{
	public const string JobIdQueryStringKey = "JobId";

	protected SPDataSource jobHistoryDataSource;

	protected TableRow nameRow;

	protected TableRow descriptionRow;

	protected TableRow jobPathRow;

	protected TableRow jobSourceUrlRow;

	protected TableRow destinationUrlRow;

	protected TableRow sourceServerRow;

	protected TableRow sourceDatabaseRow;

	protected Literal jobDetailsTitle;

	protected Literal name;

	protected Literal description;

	protected Literal jobPathName;

	protected Literal jobSourceUrl;

	protected Literal jobDestinationUrl;

	protected Literal historyGridViewHeaderLabel;

	protected abstract string ListName { get; }

	protected abstract string SelectQuery { get; }

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(862616166u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "JobHistoryPage.OnInit", null);
		ShowControls();
		LoadValues();
	}

	protected virtual void ShowControls()
	{
		nameRow.Visible = true;
		descriptionRow.Visible = true;
		destinationUrlRow.Visible = true;
	}

	protected virtual void LoadValues()
	{
		jobHistoryDataSource.SelectParameters.Add("ListName", ListName);
		string text = SelectQuery;
		if (!text.StartsWith("<query>", StringComparison.CurrentCultureIgnoreCase))
		{
			text = string.Format(CultureInfo.InvariantCulture, "<query>{0}</query>", new object[1] { text });
		}
		jobHistoryDataSource.SelectCommand = text;
	}

	protected static string CalculateDuration(DateTime start, DateTime end)
	{
		string result = string.Empty;
		if (end != DateTime.MinValue && end != DateTime.MaxValue && start != DateTime.MinValue && start != DateTime.MaxValue)
		{
			TimeSpan timeSpan = end - start;
			result = ((!(timeSpan.TotalHours > 1.0)) ? Resources.GetFormattedString("DeployMigrationReportDurationNoHoursFormat", timeSpan.Minutes, timeSpan.Seconds) : Resources.GetFormattedString("DeployMigrationReportDurationFormat", checked((int)timeSpan.TotalHours), timeSpan.Minutes, timeSpan.Seconds));
		}
		return result;
	}

	protected static string CalculateContentSize(object objContentSize)
	{
		if (objContentSize == null)
		{
			return string.Empty;
		}
		long result = 0L;
		if (!long.TryParse((string)objContentSize, out result))
		{
			result = 0L;
		}
		double num = (double)result / 1048576.0;
		decimal d = (decimal)num;
		return decimal.Round(d, 2).ToString(NumberFormatInfo.CurrentInfo);
	}

	protected abstract string CalculateReportLink(string listItemId, int status);

	protected static string GetCount(object o)
	{
		int num = 0;
		if (o != null)
		{
			return o.ToString();
		}
		return num.ToString(CultureInfo.InvariantCulture);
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
}
