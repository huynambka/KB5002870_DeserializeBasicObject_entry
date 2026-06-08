using System;
using Microsoft.Office.Audit.Schema.AeD;
using Microsoft.Office.Audit.Schema.AzureActiveDirectory;
using Microsoft.Office.Audit.Schema.CRM;
using Microsoft.Office.Audit.Schema.Compliance.DLP;
using Microsoft.Office.Audit.Schema.DataCenterSecurity;
using Microsoft.Office.Audit.Schema.Discovery;
using Microsoft.Office.Audit.Schema.ExchangeAdmin;
using Microsoft.Office.Audit.Schema.ExchangeMailbox;
using Microsoft.Office.Audit.Schema.MailSubmission;
using Microsoft.Office.Audit.Schema.MicrosoftFlow;
using Microsoft.Office.Audit.Schema.MicrosoftStream;
using Microsoft.Office.Audit.Schema.MicrosoftTeams;
using Microsoft.Office.Audit.Schema.Monitoring;
using Microsoft.Office.Audit.Schema.OneDrive;
using Microsoft.Office.Audit.Schema.PowerBI;
using Microsoft.Office.Audit.Schema.SecurityComplianceCenter;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SkypeForBusiness;
using Microsoft.Office.Audit.Schema.Sway;
using Microsoft.Office.Audit.Schema.ThreatFinder;
using Microsoft.Office.Audit.Schema.ThreatIntelligence;
using Microsoft.Office.Audit.Schema.Yammer;

namespace Microsoft.Office.Audit.Schema;

public class DefaultRecordTypeResolver : IRecordTypeResolver
{
	private static IRecordTypeResolver instance = new DefaultRecordTypeResolver();

	public static IRecordTypeResolver Instance => instance;

	public Type GetAuditRecordType(AuditLogRecordType recordType)
	{
		return recordType switch
		{
			AuditLogRecordType.AzureActiveDirectory => typeof(AzureActiveDirectoryAuditRecord), 
			AuditLogRecordType.AzureActiveDirectoryAccountLogon => typeof(AzureActiveDirectoryAccountLogonAuditRecord), 
			AuditLogRecordType.CRM => typeof(CRMEntityOperationAuditRecord), 
			AuditLogRecordType.ExchangeAdmin => typeof(ExchangeAdminAuditRecord), 
			AuditLogRecordType.ExchangeItem => typeof(ExchangeMailboxAuditRecord), 
			AuditLogRecordType.ExchangeItemGroup => typeof(ExchangeMailboxAuditGroupRecord), 
			AuditLogRecordType.ExchangeAggregatedOperation => typeof(ExchangeAggregatedOperationRecord), 
			AuditLogRecordType.DataCenterSecurityCmdlet => typeof(DataCenterSecurityCmdletAuditRecord), 
			AuditLogRecordType.SecurityComplianceCenterEOPCmdlet => typeof(SecurityComplianceCenterEOPCmdletAuditRecord), 
			AuditLogRecordType.SharePoint => typeof(SharePointAuditRecord), 
			AuditLogRecordType.SyntheticProbe => typeof(SyntheticProbeAuditRecord), 
			AuditLogRecordType.SharePointFileOperation => typeof(SharePointFileOperationAuditRecord), 
			AuditLogRecordType.SharePointSharingOperation => typeof(SharePointSharingOperationAuditRecord), 
			AuditLogRecordType.OneDrive => typeof(OneDriveAuditRecord), 
			AuditLogRecordType.ComplianceDLPSharePoint => typeof(ComplianceDLPSharePointAuditRecord), 
			AuditLogRecordType.ComplianceDLPExchange => typeof(ComplianceDLPExchangeAuditRecord), 
			AuditLogRecordType.Sway => typeof(SwayAuditRecord), 
			AuditLogRecordType.SkypeForBusinessUsersBlocked => typeof(SkypeForBusinessUsersBlockedAuditRecord), 
			AuditLogRecordType.AzureActiveDirectoryStsLogon => typeof(AzureActiveDirectoryStsLogonAuditRecord), 
			AuditLogRecordType.SkypeForBusinessPSTNUsage => typeof(SkypeForBusinessPSTNUsageAuditRecord), 
			AuditLogRecordType.SkypeForBusinessCmdlets => typeof(SkypeForBusinessCmdletsAuditRecord), 
			AuditLogRecordType.PowerBIAudit => typeof(PowerBIAuditRecord), 
			AuditLogRecordType.Yammer => typeof(YammerAuditRecord), 
			AuditLogRecordType.Discovery => typeof(DiscoveryAuditRecord), 
			AuditLogRecordType.MicrosoftStream => typeof(MicrosoftStreamAuditRecord), 
			AuditLogRecordType.MicrosoftTeams => typeof(MicrosoftTeamsAuditRecord), 
			AuditLogRecordType.MicrosoftTeamsAddOns => typeof(MicrosoftTeamsAddOnsAuditRecord), 
			AuditLogRecordType.MicrosoftTeamsSettingsOperation => typeof(MicrosoftTeamsSettingsOperationAuditRecord), 
			AuditLogRecordType.ThreatFinder => typeof(ThreatFinderAuditRecord), 
			AuditLogRecordType.ThreatIntelligence => typeof(ThreatIntelligenceMailData), 
			AuditLogRecordType.MailSubmission => typeof(MailSubmissionData), 
			AuditLogRecordType.MicrosoftFlow => typeof(MicrosoftFlowAuditRecord), 
			AuditLogRecordType.AeD => typeof(AeDAuditRecord), 
			AuditLogRecordType.ComplianceDLPSharePointClassification => typeof(ComplianceDLPSharePointClassificationAuditRecord), 
			AuditLogRecordType.Project => typeof(ProjectAuditRecord), 
			AuditLogRecordType.SharePointListOperation => typeof(SharePointListOperationAuditRecord), 
			_ => throw new ArgumentException("Invalid AuditLogRecordType: " + recordType, "recordType"), 
		};
	}
}
