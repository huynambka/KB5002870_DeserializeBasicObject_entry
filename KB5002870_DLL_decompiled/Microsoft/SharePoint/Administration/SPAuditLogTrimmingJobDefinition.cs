using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("93219B9C-8515-443C-BB97-5E79D8894713")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPAuditLogTrimmingJobDefinition : SPAllSitesJobDefinition
{
	internal const string DefaultName = "job-audit-log-trimming";

	private DateTime m_deleteEndDate;

	public override string DisplayName => SPResource.GetString("TimerJobTitleAuditLogTrimming");

	public override string Description => SPResource.GetString("SPAuditLogTrimmingJobDescription");

	public override bool EnableBackup => true;

	public SPAuditLogTrimmingJobDefinition()
	{
	}

	public SPAuditLogTrimmingJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		m_deleteEndDate = DateTime.MinValue;
		base.Execute(contentDatabase, jobState);
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		try
		{
			if (site.TrimAuditLog)
			{
				site.Audit.TrimAuditLog(GetDeleteEndDate(site));
			}
			else
			{
				site.Audit.CheckAuditLogSize();
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSFailedTrimAuditLog_ss.Send(site.Url, ex.ToString());
		}
	}

	private DateTime GetDeleteEndDate(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		int auditLogTrimmingRetention = site.AuditLogTrimmingRetention;
		if (auditLogTrimmingRetention <= 0)
		{
			if (m_deleteEndDate == DateTime.MinValue)
			{
				DateTime now = DateTime.Now;
				DateTime dateTime = base.Schedule.NextOccurrence(now);
				DateTime dateTime2 = base.Schedule.NextOccurrence(dateTime);
				m_deleteEndDate = GetDeleteEndDateCore(now, dateTime2 - dateTime);
			}
			return m_deleteEndDate;
		}
		return GetDeleteEndDateCore(DateTime.Now, TimeSpan.FromDays(auditLogTrimmingRetention));
	}

	private DateTime GetDeleteEndDateCore(DateTime startTime, TimeSpan lookBack)
	{
		DateTime result = startTime.Subtract(lookBack);
		if (result.Kind == DateTimeKind.Local)
		{
			result = result.ToUniversalTime();
		}
		return result;
	}
}
