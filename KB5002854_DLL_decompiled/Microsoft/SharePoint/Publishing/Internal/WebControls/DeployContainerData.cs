using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class DeployContainerData : DataAdapter
{
	private string tableName;

	private Page parentPage;

	private Control postBackHandler;

	private DeployContainerData()
	{
	}

	public DeployContainerData(string tableName, Page page, Control postBackHandler)
	{
		this.tableName = tableName;
		parentPage = page;
		this.postBackHandler = postBackHandler;
	}

	public override int Fill(DataSet dataSet)
	{
		int num = 0;
		if (dataSet == null)
		{
			return num;
		}
		checked
		{
			if (dataSet.Tables[tableName] == null)
			{
				DataTable dataTable = CreateTable(tableName, dataSet);
				ContentDeploymentPathCollection allPaths = ContentDeploymentPath.GetAllPaths();
				Dictionary<Guid, List<ContentDeploymentJob>> jobsPerPath = null;
				foreach (ContentDeploymentPath item in allPaths)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[DeployPathJobDataSource.Column.IsJob.ToString()] = "0";
					dataRow[DeployPathJobDataSource.Column.TypeText.ToString()] = HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUIPath"));
					dataRow[DeployPathJobDataSource.Column.NextStartTime.ToString()] = "";
					dataRow[DeployPathJobDataSource.Column.MostRecentStartTime.ToString()] = "";
					dataRow[DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString()] = "";
					dataRow[DeployPathJobDataSource.Column.MostRecentRunStatus.ToString()] = "";
					dataRow[DeployPathJobDataSource.Column.CreatedBy.ToString()] = "";
					dataRow[DeployPathJobDataSource.Column.EditUrl.ToString()] = DeployPathPage.GetUrl(item.Id);
					dataRow[DeployPathJobDataSource.Column.CreateJobUrl.ToString()] = DeployJobPage.GetCreateUrl(item.Id);
					dataRow[DeployPathJobDataSource.Column.Id.ToString()] = item.Id.ToString();
					dataRow[DeployPathJobDataSource.Column.PostBack.ToString()] = parentPage.ClientScript.GetPostBackEventReference(postBackHandler, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
					{
						DeployPostBackHandler.Action.DeletePath.ToString(),
						Menu.AttributeListDelimiter,
						item.Id.ToString()
					}));
					dataRow[DeployPathJobDataSource.Column.HistoryUrl.ToString()] = "";
					dataRow[DeployPathJobDataSource.Column.ReportId.ToString()] = "";
					string text = DeployPostBackHandler.Action.ViewJobHistory.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.CancelJob.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.RunJob.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.TestJob.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.DeleteJob.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.CheckJobStatus.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.QuickDeploySettings.ToString();
					if (item.IsPathEnabled)
					{
						dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/deploypath.gif";
						dataRow[DeployPathJobDataSource.Column.PathName.ToString()] = item.Name;
						dataRow[DeployPathJobDataSource.Column.Name.ToString()] = item.Name;
						dataRow[DeployPathJobDataSource.Column.IsPathEnabled.ToString()] = "1";
						text = text + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.EnablePath.ToString();
					}
					else
					{
						dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/deploypathdisabled.gif";
						dataRow[DeployPathJobDataSource.Column.PathName.ToString()] = item.Name + " " + Resources.GetString("CDManageUIDisabledPathNameSuffix");
						dataRow[DeployPathJobDataSource.Column.Name.ToString()] = item.Name + " " + Resources.GetString("CDManageUIDisabledPathNameSuffix");
						dataRow[DeployPathJobDataSource.Column.IsPathEnabled.ToString()] = "0";
						text = text + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.DisablePath.ToString();
					}
					dataRow[DeployPathJobDataSource.Column.Hidden.ToString()] = text;
					dataTable.Rows.Add(dataRow);
					num++;
					List<ContentDeploymentJob> jobsForPath = GetJobsForPath(item.Id, ref jobsPerPath);
					foreach (ContentDeploymentJob item2 in jobsForPath)
					{
						string text2 = DeployPostBackHandler.Action.DeletePath.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.DisablePath.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.EnablePath.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.CreateJob.ToString();
						dataRow = dataTable.NewRow();
						dataRow[DeployPathJobDataSource.Column.IsJob.ToString()] = "1";
						if (item2.IsQuickDeployJob)
						{
							dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/qdjob.gif";
							dataRow[DeployPathJobDataSource.Column.TypeText.ToString()] = HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUIQuickDeployJob"));
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.EditJobOrPath.ToString() + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.DeleteJob.ToString();
							if (!item2.IsEnabled)
							{
								dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/qdjobdisabled.gif";
							}
						}
						else if (item2.IsRecurring && item2.IsEnabled)
						{
							dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/recurjob.gif";
							dataRow[DeployPathJobDataSource.Column.TypeText.ToString()] = HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUIRecurringJob"));
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.QuickDeploySettings.ToString();
							if (!item.IsPathEnabled)
							{
								dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/recurjobdisabled.gif";
							}
						}
						else
						{
							dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/onetimejob.gif";
							dataRow[DeployPathJobDataSource.Column.TypeText.ToString()] = HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUIOneTimeJob"));
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.QuickDeploySettings.ToString();
							if (!item.IsPathEnabled)
							{
								dataRow[DeployPathJobDataSource.Column.JobImageUrl.ToString()] = "/_layouts/images/onetimejobdisabled.gif";
							}
						}
						if (item.IsPathEnabled)
						{
							dataRow[DeployPathJobDataSource.Column.PathName.ToString()] = item.Name;
						}
						else
						{
							dataRow[DeployPathJobDataSource.Column.PathName.ToString()] = item.Name + " " + Resources.GetString("CDManageUIDisabledPathNameSuffix");
						}
						dataRow[DeployPathJobDataSource.Column.Name.ToString()] = item2.Name;
						if (!ContentDeploymentJob.IsJobRunnable(item2, item))
						{
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.RunJob.ToString();
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.TestJob.ToString();
						}
						if (item2.IsJobRunningOrPreparing() && !item2.IsQuickDeployJob)
						{
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.DeleteJob.ToString();
						}
						if (!item2.CanCheckStatus())
						{
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.CheckJobStatus.ToString();
						}
						if (!item.IsPathEnabled)
						{
							dataRow[DeployPathJobDataSource.Column.IsPathEnabled.ToString()] = "0";
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.RunJob.ToString();
						}
						else
						{
							dataRow[DeployPathJobDataSource.Column.IsPathEnabled.ToString()] = "1";
						}
						if (item2.NextRunTime == DateTime.MaxValue || !item2.IsEnabled)
						{
							dataRow[DeployPathJobDataSource.Column.NextStartTime.ToString()] = Resources.GetString("DeployManagePathsAndJobsNextRunTimeDefault");
						}
						else
						{
							dataRow[DeployPathJobDataSource.Column.NextStartTime.ToString()] = item2.NextRunTime;
						}
						if (item2.LastRunTime == DateTime.MinValue)
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentStartTime.ToString()] = Resources.GetString("DeployManagePathsAndJobsMostRecentStartTimeDefault");
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.ViewJobHistory.ToString();
						}
						else
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentStartTime.ToString()] = DeployUtilities.UTCDateTimeToLocalTimeZone(item2.LastRunTime);
						}
						string stringFromStatus = DeployUtilities.GetStringFromStatus(item2.LastStatus);
						if (!item2.IsJobCancelable())
						{
							text2 = text2 + Menu.AttributeListDelimiter + DeployPostBackHandler.Action.CancelJob.ToString();
						}
						if (item2.LastStatus == ContentDeploymentJobStatus.NotAvailable)
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString()] = "";
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatus.ToString()] = "";
						}
						else if (item2.LastStatus == ContentDeploymentJobStatus.Preparing || item2.LastReportId == Guid.Empty)
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString()] = stringFromStatus;
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatus.ToString()] = stringFromStatus;
						}
						else if (item2.LastStatus == ContentDeploymentJobStatus.Failure || item2.LastStatus == ContentDeploymentJobStatus.TestFailure)
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString()] = stringFromStatus;
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatus.ToString()] = string.Format(CultureInfo.InvariantCulture, "<a style=\"Color: {0};font-weight: bold;\" href=\"{1}\" alt=\"{2}\" title=\"{3}\">{4}</a>", HttpEncodingUtility.HtmlAttributeEncode(Color.Red.Name), SPHttpUtility.HtmlUrlAttributeEncode(DeploymentReportPage.GetUrl(item2.LastReportId)), HttpEncodingUtility.HtmlAttributeEncode(item2.LastStatusMessage), HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUILastRunStatusLinkTitle")), SPHttpUtility.HtmlEncode(stringFromStatus));
						}
						else if (item2.LastStatus == ContentDeploymentJobStatus.Success || item2.LastStatus == ContentDeploymentJobStatus.TestSuccess)
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString()] = stringFromStatus;
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatus.ToString()] = string.Format(CultureInfo.InvariantCulture, "<a style=\"Color: {0};font-weight: bold;\" href=\"{1}\" alt=\"{2}\" title=\"{3}\">{4}</a>", HttpEncodingUtility.HtmlAttributeEncode(Color.Green.Name), SPHttpUtility.HtmlUrlAttributeEncode(DeploymentReportPage.GetUrl(item2.LastReportId)), HttpEncodingUtility.HtmlAttributeEncode(item2.LastStatusMessage), HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUILastRunStatusLinkTitle")), SPHttpUtility.HtmlEncode(stringFromStatus));
						}
						else
						{
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString()] = stringFromStatus;
							dataRow[DeployPathJobDataSource.Column.MostRecentRunStatus.ToString()] = string.Format(CultureInfo.InvariantCulture, "<a style=\"Color: {0};font-weight: bold;\" href=\"{1}\" alt=\"{2}\" title=\"{3}\">{4}</a>", HttpEncodingUtility.HtmlAttributeEncode(Color.DarkBlue.Name), SPHttpUtility.HtmlUrlAttributeEncode(DeploymentReportPage.GetUrl(item2.LastReportId)), HttpEncodingUtility.HtmlAttributeEncode(item2.LastStatusMessage), HttpEncodingUtility.HtmlAttributeEncode(Resources.GetString("CDManageUILastRunStatusLinkTitle")), SPHttpUtility.HtmlEncode(stringFromStatus));
						}
						string text3 = ((SPItem)item2.ListItem)["Author"].ToString();
						if (text3.Contains("#"))
						{
							text3 = text3.Split('#')[1];
						}
						else if (text3.Contains(";"))
						{
							text3 = text3.Split(';')[1];
						}
						dataRow[DeployPathJobDataSource.Column.CreatedBy.ToString()] = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text3);
						dataRow[DeployPathJobDataSource.Column.EditUrl.ToString()] = DeployJobPage.GetUrl(item2.Id);
						dataRow[DeployPathJobDataSource.Column.CreateJobUrl.ToString()] = "";
						dataRow[DeployPathJobDataSource.Column.Id.ToString()] = item2.Id.ToString();
						dataRow[DeployPathJobDataSource.Column.PostBack.ToString()] = parentPage.ClientScript.GetPostBackEventReference(postBackHandler, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
						{
							DeployPostBackHandler.Action.DeleteJob.ToString(),
							Menu.AttributeListDelimiter,
							item2.Id.ToString()
						}));
						dataRow[DeployPathJobDataSource.Column.HistoryUrl.ToString()] = DeploymentJobHistoryPage.GetUrl(item2.Id);
						dataRow[DeployPathJobDataSource.Column.ReportId.ToString()] = item2.LastReportId.ToString("B", CultureInfo.InvariantCulture);
						dataRow[DeployPathJobDataSource.Column.Hidden.ToString()] = text2;
						dataTable.Rows.Add(dataRow);
						num++;
					}
				}
				if (jobsPerPath != null)
				{
					foreach (Guid key in jobsPerPath.Keys)
					{
						foreach (ContentDeploymentJob item3 in jobsPerPath[key])
						{
							item3.Dispose();
						}
					}
				}
				foreach (ContentDeploymentPath item4 in allPaths)
				{
					item4.Dispose();
				}
			}
			return num;
		}
	}

	private static List<ContentDeploymentJob> GetJobsForPath(Guid pathId, ref Dictionary<Guid, List<ContentDeploymentJob>> jobsPerPath)
	{
		List<ContentDeploymentJob> value = null;
		if (jobsPerPath == null)
		{
			jobsPerPath = new Dictionary<Guid, List<ContentDeploymentJob>>();
			foreach (ContentDeploymentJob allJob in ContentDeploymentJob.GetAllJobs())
			{
				List<ContentDeploymentJob> value2 = null;
				Guid pathId2 = allJob.PathId;
				if (pathId2 != Guid.Empty)
				{
					if (!jobsPerPath.TryGetValue(pathId2, out value2))
					{
						value2 = new List<ContentDeploymentJob>();
						jobsPerPath[pathId2] = value2;
					}
					value2.Add(allJob);
				}
			}
		}
		jobsPerPath.TryGetValue(pathId, out value);
		if (value == null)
		{
			value = new List<ContentDeploymentJob>();
		}
		return value;
	}

	private DataTable CreateTable(string tableName, DataSet dataSet)
	{
		DataTable dataTable = dataSet.Tables[tableName];
		if (dataTable != null)
		{
			return dataTable;
		}
		dataTable = new DataTable(tableName);
		dataTable.Locale = Thread.CurrentThread.CurrentCulture;
		dataTable.Columns.Add(DeployPathJobDataSource.Column.IsJob.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.JobImageUrl.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.TypeText.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.PathName.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.Name.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.IsPathEnabled.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.NextStartTime.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.MostRecentStartTime.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.MostRecentRunStatusText.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.MostRecentRunStatus.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.CreatedBy.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.EditUrl.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.CreateJobUrl.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.Id.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.PostBack.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.HistoryUrl.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.ReportId.ToString(), typeof(string));
		dataTable.Columns.Add(DeployPathJobDataSource.Column.Hidden.ToString(), typeof(string));
		dataSet.Tables.Add(dataTable);
		return dataTable;
	}
}
