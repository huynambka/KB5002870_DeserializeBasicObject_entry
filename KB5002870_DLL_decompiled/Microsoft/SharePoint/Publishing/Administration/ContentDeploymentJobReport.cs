using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentJobReport : JobReportBase
{
	private const string NumberOfRemoteMessagesMergedProperty = "NumberOfRemoteMessagesMerged";

	private const string ImportLogServerNameProperty = "ImportLogServerName";

	private const string ImportLogFileLocationProperty = "ImportLogFileLocation";

	private const string ExportLogServerNameProperty = "ExportLogServerName";

	private const string ExportLogFileLocationProperty = "ExportLogFileLocation";

	public ContentDeploymentJob Job => ContentDeploymentJob.GetInstance(base.JobId);

	public ContentDeploymentJobStatus Status
	{
		get
		{
			return (ContentDeploymentJobStatus)base.GenericStatus;
		}
		internal set
		{
			base.GenericStatus = (int)value;
		}
	}

	internal string ImportLogServerName
	{
		get
		{
			return CommonUtilities.GetStringProperty(ListItem.Properties, "ImportLogServerName", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(ListItem.Properties, "ImportLogServerName", (value == null) ? string.Empty : value);
		}
	}

	internal string ImportLogFileLocation
	{
		get
		{
			return CommonUtilities.GetStringProperty(ListItem.Properties, "ImportLogFileLocation", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(ListItem.Properties, "ImportLogFileLocation", (value == null) ? string.Empty : value);
		}
	}

	internal string ExportLogServerName
	{
		get
		{
			return CommonUtilities.GetStringProperty(ListItem.Properties, "ExportLogServerName", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(ListItem.Properties, "ExportLogServerName", (value == null) ? string.Empty : value);
		}
	}

	internal string ExportLogFileLocation
	{
		get
		{
			return CommonUtilities.GetStringProperty(ListItem.Properties, "ExportLogFileLocation", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(ListItem.Properties, "ExportLogFileLocation", (value == null) ? string.Empty : value);
		}
	}

	internal int NumberOfRemoteMessagesMerged
	{
		get
		{
			return CommonUtilities.GetIntProperty(ListItem.Properties, "NumberOfRemoteMessagesMerged", 0);
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			CommonUtilities.SetIntProperty(ListItem.Properties, "NumberOfRemoteMessagesMerged", value);
		}
	}

	internal override void Initialize(JobReportType reportType, Guid jobId, SPListItem jobReportItem, bool isNewlyCreated)
	{
		ULS.SendTraceTag(828860270u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentReport.Initialize(): Begin.");
		base.Initialize(JobReportType.Default, jobId, jobReportItem, isNewlyCreated);
		if (isNewlyCreated)
		{
			Status = ContentDeploymentJobStatus.NotAvailable;
		}
		ULS.SendTraceTag(828860271u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentReport.Initialize(): End.");
	}

	internal ContentDeploymentJobReport()
	{
	}

	private static void PurgeReportsIfNecessary(SPList jobReportsList, Guid jobId)
	{
		uint defaultReportsPerJob = ContentDeploymentConfiguration.GetInstance().DefaultReportsPerJob;
		List<SPListItem> jobsReports = new List<SPListItem>();
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "JobId_Guid", (SPFieldType)14, jobId.ToString(), CamlHelper.BuiltInOrderBy.NVPField);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(jobReportsList, camlQuery, delegate(SPListItem listItem)
		{
			jobsReports.Add(listItem);
		}, delegate(SPListItem listItem, Exception e)
		{
			ULS.SendTraceWithCallStackTag(1668116272u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobReport.PurgeReportsIfNecessary(): Caught exception: '{0}'", (e == null) ? "NULL" : e.ToString());
			return true;
		});
		int count = jobsReports.Count;
		if (count > defaultReportsPerJob)
		{
			ULS.SendTraceTag(828860272u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentReport.PurgingOldReports: Begin. JobId: '{0}'", jobId.ToString());
			jobsReports.Sort(CompareReports);
			uint num = checked(75 * defaultReportsPerJob) / 100;
			checked
			{
				for (int num2 = jobsReports.Count - (int)num - 1; num2 >= 0; num2--)
				{
					((SPItem)jobsReports[num2]).Delete();
				}
				ULS.SendTraceTag(828860273u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentReport.PurgingOldReports: End. JobId: '{0}'. Reports Purged: '{1}'", jobId.ToString(), ((int)(count - num)).ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	private static int CompareReports(SPListItem reportOne, SPListItem reportTwo)
	{
		int result = 0;
		if (reportOne == null && reportTwo == null)
		{
			result = 0;
		}
		else if (reportOne != null && reportTwo != null)
		{
			DateTime dateTime = ((((SPItem)reportOne)["EndTime"] == null) ? DateTime.MinValue : ((DateTime)((SPItem)reportOne)["EndTime"]));
			DateTime dateTime2 = ((((SPItem)reportTwo)["EndTime"] == null) ? DateTime.MinValue : ((DateTime)((SPItem)reportTwo)["EndTime"]));
			result = Math.Sign(checked(dateTime.Ticks - dateTime2.Ticks));
		}
		else if (reportOne != null)
		{
			result = 1;
		}
		else if (reportTwo != null)
		{
			result = -1;
		}
		return result;
	}

	internal static ContentDeploymentJobReport CreateNew(Guid jobId)
	{
		ULS.SendTraceTag(828860274u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentReport.CreateNew(): Begin. JobId: '{0}'", jobId.ToString());
		ContentDeploymentJobReport contentDeploymentJobReport = null;
		SPWeb adminRootWeb = Store.GetAdminRootWeb();
		try
		{
			SPList cDReportsList = DeploymentFeatureHandler.GetCDReportsList(adminRootWeb);
			PurgeReportsIfNecessary(cDReportsList, jobId);
			SPListItem val = cDReportsList.AddItem();
			contentDeploymentJobReport = new ContentDeploymentJobReport();
			contentDeploymentJobReport.Initialize(JobReportType.Default, jobId, val, isNewlyCreated: true);
			ULS.SendTraceTag(828860275u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentReport.CreateNew(): End. JobId: '{0}'", jobId.ToString());
			return contentDeploymentJobReport;
		}
		catch
		{
			if (adminRootWeb != null)
			{
				adminRootWeb.Dispose();
			}
			throw;
		}
	}

	internal static ContentDeploymentJobReport GetInstance(Guid jobReportId)
	{
		ULS.SendTraceTag(862616182u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentReport.GetInstance(): Begin. JobReportId: '{0}'", jobReportId.ToString());
		ContentDeploymentJobReport contentDeploymentJobReport = null;
		SPWeb adminRootWeb = Store.GetAdminRootWeb();
		try
		{
			SPList cDReportsList = DeploymentFeatureHandler.GetCDReportsList(adminRootWeb);
			SPListItem itemByUniqueId = cDReportsList.GetItemByUniqueId(jobReportId);
			if (itemByUniqueId == null)
			{
				throw new ArgumentOutOfRangeException("jobReportId", Resources.GetFormattedString("CDJobReportIdNotFound", jobReportId.ToString("B", CultureInfo.InvariantCulture)));
			}
			contentDeploymentJobReport = new ContentDeploymentJobReport();
			contentDeploymentJobReport.Initialize(itemByUniqueId, isNewlyCreated: false);
			ULS.SendTraceTag(862616183u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentReport.CreateNew(): End. JobReportId: '{0}'", jobReportId.ToString());
			return contentDeploymentJobReport;
		}
		catch
		{
			if (adminRootWeb != null)
			{
				adminRootWeb.Dispose();
			}
			throw;
		}
	}

	internal override void Validate()
	{
	}
}
