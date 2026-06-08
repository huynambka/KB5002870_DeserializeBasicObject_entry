using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.Reporting;

public sealed class AuditLogTrimmingReportCallout : IAuditLogTrimmingCallout
{
	private const string s_AuditLogReportStorageLocation = "_AuditLogReportStorageLocation";

	private const string s_strAuditReportExtension = ".xlsx";

	private const string s_strAuditReportTemplateFileName = "audit.xlsx";

	private const string s_strAuditReportId = "No_Site_Title";

	private static readonly Guid maintenanceLogsFeatureId = new Guid("8C6F9096-388D-4EED-96FF-698B3EC46FC4");

	private static ExcelTemplateReport GetAuditReport(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return new ExcelTemplateReport(site, Path.Combine(ReportingFeatureReceiver.GetReportTemplatesDirectory(site.CompatibilityLevel), "audit.xlsx"), typeof(AuditReport).FullName, typeof(AuditReportGenerator).FullName);
	}

	private static string GetAuditReportName(SPSite site, DateTime deleteEndDate, int reportNo)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.AuditReportDefaultReportName, string.IsNullOrWhiteSpace(site.RootWeb.Title) ? "No_Site_Title" : site.RootWeb.Title, deleteEndDate, reportNo);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IAuditLogTrimmingCallout.AuditLogTrimming(SPSite site, DateTime deleteEndDate)
	{
		bool fContinueTrimming = false;
		CultureUtility.RunWithWebCulture(site.RootWeb, delegate
		{
			SPFolder auditReportStorageLocation = GetAuditReportStorageLocation(site, fThrowIfNotExists: true);
			if (auditReportStorageLocation != null)
			{
				string text = deleteEndDate.ToString(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(830039922u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Generating audit log report for site {0} of entries that occurred before {1}.", site.Url, text);
				ExcelTemplateReport auditReport = GetAuditReport(site);
				int num = auditReport.AggregateReports(new Hashtable { ["RangeEnd"] = deleteEndDate }, auditReportStorageLocation, (int reportNo) => GetAuditReportName(site, deleteEndDate, reportNo));
				ULS.SendTraceTag(830039923u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Generated {0} audit log reports for site {1} of entries that occurred before {2}.", num, site.Url, text);
				if (num > 0)
				{
					fContinueTrimming = true;
				}
			}
			else
			{
				ULS.SendTraceTag(830039924u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Audit log reports are not being generated for site {0}.", site.Url);
				fContinueTrimming = true;
			}
		});
		return fContinueTrimming;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IAuditLogTrimmingCallout.AuditLogTrimmed(SPSite site, DateTime deleteEndDate)
	{
	}

	public static string GetAuditReportStorageLocationUrl(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return ((StringDictionary)(object)site.RootWeb.Properties)["_AuditLogReportStorageLocation"];
	}

	public static string GetAuditReportStorageLocationUrlFromMaintenanceLogs(SPSite site)
	{
		try
		{
			SPList catalog = site.GetCatalog((SPListTemplateType)175);
			if (catalog != null)
			{
				return catalog.RootFolder.ServerRelativeUrl;
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private static bool EnsureMaintenanceLogPath(SPSite site)
	{
		//IL_00cc: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(18465947u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "Auditing: Ensuring maintenance log feature for SiteUrl: {0}", site.RootWeb.Url);
			SPFeature val = site.RootWeb.Features[maintenanceLogsFeatureId];
			if (val == null)
			{
				ULS.SendTraceTag(18465948u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "Auditing: Attempting to activate maintenance log feature for SiteUrl: {0}", site.RootWeb.Url);
				site.RootWeb.Features.Add(maintenanceLogsFeatureId);
			}
		}
		catch (DuplicateNameException ex)
		{
			ULS.SendTraceTag(18465949u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Medium, "Auditing: Feature already activated on site: {0}, with message: {2}", site.RootWeb.Url, ex.Message);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(18465950u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "Auditing: Could not ensure maintenance log feature. Logging to site collection cannot occur forSiteUrl: {0}, error message: {2}", site.RootWeb.Url, ((Exception)(object)ex3).Message);
			return false;
		}
		return true;
	}

	public static SPFolder GetAuditReportStorageLocation(SPSite site, bool fThrowIfNotExists)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPFolder folder = null;
		string text = GetAuditReportStorageLocationUrl(site);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPLegacyAuditingLogLimition) && string.IsNullOrEmpty(text) && EnsureMaintenanceLogPath(site))
		{
			try
			{
				SPList catalog = site.GetCatalog((SPListTemplateType)175);
				if (catalog == null)
				{
					ULS.SendTraceTag(18465951u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Unexpected, "Could not find maintenance logs list on the parent web.");
				}
				else
				{
					text = catalog.RootFolder.ServerRelativeUrl;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19170781u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.High, "Auditing: Failed to get maintenance logs list for site {0}. Exception: {1}.", site.Url, ex);
				return null;
			}
		}
		if (!string.IsNullOrEmpty(text) && SPFolderHierarchy.TryGetFolderByUrl(site.RootWeb, text, out folder) && !folder.Exists)
		{
			folder = null;
			if (fThrowIfNotExists)
			{
				ULSEvent.eventDlcRptInvalidStgLoc_ss.Send(site.Url, text);
				throw new DirectoryNotFoundException(Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportInvalidRptStgLoc, text));
			}
		}
		return folder;
	}

	public static void SetAuditReportStorageLocation(SPSite site, string strFolder)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string auditReportStorageLocationUrl = GetAuditReportStorageLocationUrl(site);
		if (CaseInsensitiveComparer.DefaultInvariant.Compare(auditReportStorageLocationUrl, strFolder) != 0)
		{
			if (string.IsNullOrWhiteSpace(strFolder))
			{
				((StringDictionary)(object)site.RootWeb.Properties)["_AuditLogReportStorageLocation"] = string.Empty;
			}
			else
			{
				if (!SPFolderHierarchy.TryGetFolderByUrl(site.RootWeb, strFolder, out var folder) || !folder.Exists)
				{
					throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportInvalidRptStgLoc, strFolder));
				}
				((StringDictionary)(object)site.RootWeb.Properties)["_AuditLogReportStorageLocation"] = folder.ServerRelativeUrl;
			}
			site.RootWeb.Properties.Update();
		}
		if (!string.IsNullOrWhiteSpace(strFolder) && string.IsNullOrWhiteSpace(site.AuditLogTrimmingCallout))
		{
			site.AuditLogTrimmingCallout = typeof(AuditLogTrimmingReportCallout).AssemblyQualifiedName;
		}
	}
}
