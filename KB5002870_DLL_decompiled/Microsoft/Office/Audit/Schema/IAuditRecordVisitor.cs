using Microsoft.Office.Audit.Schema.AeD;
using Microsoft.Office.Audit.Schema.AzureActiveDirectory;
using Microsoft.Office.Audit.Schema.CRM;
using Microsoft.Office.Audit.Schema.Compliance.DLP;
using Microsoft.Office.Audit.Schema.DataCenterSecurity;
using Microsoft.Office.Audit.Schema.ExchangeAdmin;
using Microsoft.Office.Audit.Schema.ExchangeMailbox;
using Microsoft.Office.Audit.Schema.MailSubmission;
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

namespace Microsoft.Office.Audit.Schema;

public interface IAuditRecordVisitor
{
	void Visit(AuditRecord record);

	void Visit(AzureActiveDirectoryAuditRecord record);

	void Visit(AzureActiveDirectoryAccountLogonAuditRecord record);

	void Visit(ExchangeAdminAuditRecord record);

	void Visit(ExchangeMailboxAuditRecord record);

	void Visit(ExchangeMailboxAuditGroupRecord record);

	void Visit(ExchangeAggregatedOperationRecord record);

	void Visit(DataCenterSecurityCmdletAuditRecord record);

	void Visit(SecurityComplianceCenterEOPCmdletAuditRecord record);

	void Visit(SharePointAuditRecord record);

	void Visit(SharePointFileOperationAuditRecord record);

	void Visit(SharePointSharingOperationAuditRecord record);

	void Visit(SyntheticProbeAuditRecord record);

	void Visit(OneDriveAuditRecord record);

	void Visit(ComplianceDLPSharePointAuditRecord record);

	void Visit(ComplianceDLPExchangeAuditRecord record);

	void Visit(SkypeForBusinessUsersBlockedAuditRecord record);

	void Visit(AzureActiveDirectoryStsLogonAuditRecord record);

	void Visit(SkypeForBusinessPSTNUsageAuditRecord record);

	void Visit(SwayAuditRecord record);

	void Visit(PowerBIAuditRecord record);

	void Visit(CRMEntityOperationAuditRecord record);

	void Visit(MicrosoftTeamsAuditRecord record);

	void Visit(MicrosoftStreamAuditRecord record);

	void Visit(MicrosoftTeamsAddOnsAuditRecord record);

	void Visit(MicrosoftTeamsSettingsOperationAuditRecord record);

	void Visit(ThreatFinderAuditRecord record);

	void Visit(ThreatIntelligenceMailData record);

	void Visit(MailSubmissionData record);

	void Visit(AeDAuditRecord record);

	void Visit(ComplianceDLPSharePointClassificationAuditRecord record);

	void Visit(ProjectAuditRecord record);

	void Visit(SharePointListOperationAuditRecord record);
}
