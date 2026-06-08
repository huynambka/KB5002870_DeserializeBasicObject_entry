using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Analytics.Reporting;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ReportingFeatureReceiver : SPFeatureReceiver
{
	private const string strReportTemplateSubPath = "Templates";

	internal const string strAnalyticsCategory = "Analytics";

	internal const string strAnalyticsSiteCategory = "AnalyticsSite";

	internal const string strAnalyticsSiteCollectionCategory = "AnalyticsSiteCollection";

	internal const string strAnalyticsSsaCategory = "AnalyticsSearch";

	internal const string strAuditingCategory = "Auditing";

	internal const string strFilePlanCategory = "FilePlan";

	internal const string strWorkflowCategory = "Workflow";

	private static readonly string strNullSubCategory = Guid.Empty.ToString("D", CultureInfo.InvariantCulture);

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException();
		}
		if (properties.Feature == null)
		{
			throw new ArgumentException();
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null || val.RootWeb == null)
		{
			throw new ArgumentException();
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(val.RootWeb))
		{
			throw new NotSupportedException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_MWSUnsupported, CultureInfo.CurrentUICulture));
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentException("properties");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new ArgumentException("site");
		}
		ReportingGallery.Delete(val.RootWeb, fThrowIfNotFound: false);
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	internal static void AddOOBReports(ReportingGallery rg)
	{
		string reportTemplatesDirectory = GetReportTemplatesDirectory(rg.Web.Site.CompatibilityLevel);
		string strFullTemplatePath = Path.Combine(reportTemplatesDirectory, "audit.xlsx");
		Hashtable[] auditReportDefaultQueries = AuditReport.GetAuditReportDefaultQueries();
		for (int i = 0; i < AuditReport.ReportIds.Length; i++)
		{
			EnsureReport(rg, AuditReport.ReportIds[i], Utility.GetResourceString(AuditReport.ReportNameIds[i]), AuditReport.ReportCategory, Utility.GetResourceString(AuditReport.ReportSubcategoryIds[i]), typeof(AuditReport).FullName, auditReportDefaultQueries[i], (auditReportDefaultQueries[i] == null) ? "auditcustomquery.ascx" : null, typeof(AuditReportGenerator).FullName, Utility.GetResourceString(AuditReport.ReportDescriptionIds[i]), strFullTemplatePath);
		}
		strFullTemplatePath = Path.Combine(reportTemplatesDirectory, "workflow.xlsx");
		EnsureReport(rg, new Guid("{CD6736AB-93EB-4c32-AABC-759EBA61A422}"), Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_OOBReportWorkflowDurationName), "Workflow", strNullSubCategory, "Microsoft.Office.RecordsManagement.Reporting.WorkflowReport", CreateWorkflowQuery((SPWorkflowHistoryEventType[])(object)new SPWorkflowHistoryEventType[5]
		{
			(SPWorkflowHistoryEventType)1,
			(SPWorkflowHistoryEventType)2,
			(SPWorkflowHistoryEventType)6,
			(SPWorkflowHistoryEventType)7,
			(SPWorkflowHistoryEventType)5
		}), null, "Microsoft.Office.RecordsManagement.Reporting.WorkflowReportGenerator", Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_OOBReportWorkflowDurationDescription), strFullTemplatePath);
		EnsureReport(rg, new Guid("{F760AB44-7586-4200-A31F-67D170FDE270}"), Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_OOBReportWorkflowErrorsName), "Workflow", strNullSubCategory, "Microsoft.Office.RecordsManagement.Reporting.WorkflowReport", CreateWorkflowQuery((SPWorkflowHistoryEventType[])(object)new SPWorkflowHistoryEventType[3]
		{
			(SPWorkflowHistoryEventType)3,
			(SPWorkflowHistoryEventType)10,
			(SPWorkflowHistoryEventType)8
		}), null, "Microsoft.Office.RecordsManagement.Reporting.WorkflowReportGenerator", Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_OOBReportWorkflowErrorsDescription), strFullTemplatePath);
		if (rg.Web.Site.CompatibilityLevel < 15)
		{
			return;
		}
		strFullTemplatePath = AnalyticsReport.GetTemplateFileName(rg.Web.Site.CompatibilityLevel);
		for (int j = 0; j < AnalyticsReport.ReportCategories.Length; j++)
		{
			EnsureReport(rg, AnalyticsReport.ReportIds[j], Utility.GetResourceString(AnalyticsReport.ReportNameId), AnalyticsReport.ReportCategories[j], Utility.GetResourceString(AnalyticsReport.ReportSubcategoryId), typeof(AnalyticsReport).FullName, null, null, typeof(AnalyticsReportGenerator).FullName, Utility.GetResourceString(AnalyticsReport.ReportDescriptionIds[j]), strFullTemplatePath);
		}
		for (int k = 0; k < SearchQueryUsageAnalyticsReport.ReportCategories.Length; k++)
		{
			EnsureReport(rg, SearchQueryUsageAnalyticsReport.ReportIds[k], Utility.GetResourceString(SearchQueryUsageAnalyticsReport.ReportNameId), SearchQueryUsageAnalyticsReport.ReportCategories[k], Utility.GetResourceString(SearchQueryUsageAnalyticsReport.ReportSubcategoryId), typeof(SearchQueryUsageAnalyticsReport).FullName, null, null, typeof(AnalyticsReportGenerator).FullName, Utility.GetResourceString(SearchQueryUsageAnalyticsReport.ReportDescriptionId), strFullTemplatePath);
		}
		for (int l = 0; l < SearchTopAnalyticsReport.ReportCategories.Length; l++)
		{
			for (int m = 0; m < SearchTopAnalyticsReport.ReportNameIds.Length; m++)
			{
				EnsureReport(rg, SearchTopAnalyticsReport.ReportIds[l * SearchTopAnalyticsReport.ReportNameIds.Length + m], Utility.GetResourceString(SearchTopAnalyticsReport.ReportNameIds[m]), SearchTopAnalyticsReport.ReportCategories[l], Utility.GetResourceString(SearchTopAnalyticsReport.ReportSubcategoryId), typeof(SearchTopAnalyticsReport).FullName, SearchTopAnalyticsReport.ReportDefaultQueries[m], null, typeof(SearchTopAnalyticsReportGenerator).FullName, Utility.GetResourceString(SearchTopAnalyticsReport.ReportDescriptionIds[m]), strFullTemplatePath);
			}
		}
	}

	private static void EnsureReport(ReportingGallery rg, Guid id, string name, string category, string subcategory, string queryClass, Hashtable defaultQuery, string queryBuilder, string generatorClass, string description, string strFullTemplatePath)
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("NamedRange_0", "_data");
		hashtable.Add("ReplaceStringResources", true);
		rg.AddGhostedGalleryItem(id, name, category, subcategory, description, queryClass, defaultQuery, queryBuilder, generatorClass, hashtable, strFullTemplatePath);
	}

	internal static Hashtable CreateAuditQuery(SPAuditEventType[] rgae)
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("EventIds", rgae);
		return hashtable;
	}

	internal static Hashtable CreateAuditQuery(SPAuditEventType[] rgae, string[] rgstrSources)
	{
		Hashtable hashtable = CreateAuditQuery(rgae);
		hashtable.Add("EventSources", rgstrSources);
		return hashtable;
	}

	private static Hashtable CreateWorkflowQuery(SPWorkflowHistoryEventType[] rghe)
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("EventIds", rghe);
		return hashtable;
	}

	internal static string GetReportTemplatesDirectory(int siteCompatibilityLevel)
	{
		return SPUtility.GetVersionedGenericSetupPath("Template\\Features\\Reporting\\Templates", siteCompatibilityLevel);
	}
}
