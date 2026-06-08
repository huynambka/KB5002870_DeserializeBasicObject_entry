using System;
using Microsoft.Office.Audit.Schema.AeD;
using Microsoft.Office.Audit.Schema.AzureActiveDirectory;
using Microsoft.Office.Audit.Schema.Compliance.DLP;
using Microsoft.Office.Audit.Schema.CRM;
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

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x0200028B RID: 651
	public interface IAuditRecordVisitor
	{
		// Token: 0x06002069 RID: 8297
		void Visit(AuditRecord record);

		// Token: 0x0600206A RID: 8298
		void Visit(AzureActiveDirectoryAuditRecord record);

		// Token: 0x0600206B RID: 8299
		void Visit(AzureActiveDirectoryAccountLogonAuditRecord record);

		// Token: 0x0600206C RID: 8300
		void Visit(ExchangeAdminAuditRecord record);

		// Token: 0x0600206D RID: 8301
		void Visit(ExchangeMailboxAuditRecord record);

		// Token: 0x0600206E RID: 8302
		void Visit(ExchangeMailboxAuditGroupRecord record);

		// Token: 0x0600206F RID: 8303
		void Visit(ExchangeAggregatedOperationRecord record);

		// Token: 0x06002070 RID: 8304
		void Visit(DataCenterSecurityCmdletAuditRecord record);

		// Token: 0x06002071 RID: 8305
		void Visit(SecurityComplianceCenterEOPCmdletAuditRecord record);

		// Token: 0x06002072 RID: 8306
		void Visit(SharePointAuditRecord record);

		// Token: 0x06002073 RID: 8307
		void Visit(SharePointFileOperationAuditRecord record);

		// Token: 0x06002074 RID: 8308
		void Visit(SharePointSharingOperationAuditRecord record);

		// Token: 0x06002075 RID: 8309
		void Visit(SyntheticProbeAuditRecord record);

		// Token: 0x06002076 RID: 8310
		void Visit(OneDriveAuditRecord record);

		// Token: 0x06002077 RID: 8311
		void Visit(ComplianceDLPSharePointAuditRecord record);

		// Token: 0x06002078 RID: 8312
		void Visit(ComplianceDLPExchangeAuditRecord record);

		// Token: 0x06002079 RID: 8313
		void Visit(SkypeForBusinessUsersBlockedAuditRecord record);

		// Token: 0x0600207A RID: 8314
		void Visit(AzureActiveDirectoryStsLogonAuditRecord record);

		// Token: 0x0600207B RID: 8315
		void Visit(SkypeForBusinessPSTNUsageAuditRecord record);

		// Token: 0x0600207C RID: 8316
		void Visit(SwayAuditRecord record);

		// Token: 0x0600207D RID: 8317
		void Visit(PowerBIAuditRecord record);

		// Token: 0x0600207E RID: 8318
		void Visit(CRMEntityOperationAuditRecord record);

		// Token: 0x0600207F RID: 8319
		void Visit(MicrosoftTeamsAuditRecord record);

		// Token: 0x06002080 RID: 8320
		void Visit(MicrosoftStreamAuditRecord record);

		// Token: 0x06002081 RID: 8321
		void Visit(MicrosoftTeamsAddOnsAuditRecord record);

		// Token: 0x06002082 RID: 8322
		void Visit(MicrosoftTeamsSettingsOperationAuditRecord record);

		// Token: 0x06002083 RID: 8323
		void Visit(ThreatFinderAuditRecord record);

		// Token: 0x06002084 RID: 8324
		void Visit(ThreatIntelligenceMailData record);

		// Token: 0x06002085 RID: 8325
		void Visit(MailSubmissionData record);

		// Token: 0x06002086 RID: 8326
		void Visit(AeDAuditRecord record);

		// Token: 0x06002087 RID: 8327
		void Visit(ComplianceDLPSharePointClassificationAuditRecord record);

		// Token: 0x06002088 RID: 8328
		void Visit(ProjectAuditRecord record);

		// Token: 0x06002089 RID: 8329
		void Visit(SharePointListOperationAuditRecord record);
	}
}
