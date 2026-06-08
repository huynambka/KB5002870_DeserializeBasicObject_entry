using System;
using Microsoft.Office.Audit.Schema.AeD;
using Microsoft.Office.Audit.Schema.AzureActiveDirectory;
using Microsoft.Office.Audit.Schema.Compliance.DLP;
using Microsoft.Office.Audit.Schema.CRM;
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

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000294 RID: 660
	public class DefaultRecordTypeResolver : IRecordTypeResolver
	{
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x001D7055 File Offset: 0x001D5255
		public static IRecordTypeResolver Instance
		{
			get
			{
				return DefaultRecordTypeResolver.instance;
			}
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x001D705C File Offset: 0x001D525C
		public Type GetAuditRecordType(AuditLogRecordType recordType)
		{
			switch (recordType)
			{
			case AuditLogRecordType.ExchangeAdmin:
				return typeof(ExchangeAdminAuditRecord);
			case AuditLogRecordType.ExchangeItem:
				return typeof(ExchangeMailboxAuditRecord);
			case AuditLogRecordType.ExchangeItemGroup:
				return typeof(ExchangeMailboxAuditGroupRecord);
			case AuditLogRecordType.SharePoint:
				return typeof(SharePointAuditRecord);
			case AuditLogRecordType.SyntheticProbe:
				return typeof(SyntheticProbeAuditRecord);
			case AuditLogRecordType.SharePointFileOperation:
				return typeof(SharePointFileOperationAuditRecord);
			case AuditLogRecordType.OneDrive:
				return typeof(OneDriveAuditRecord);
			case AuditLogRecordType.AzureActiveDirectory:
				return typeof(AzureActiveDirectoryAuditRecord);
			case AuditLogRecordType.AzureActiveDirectoryAccountLogon:
				return typeof(AzureActiveDirectoryAccountLogonAuditRecord);
			case AuditLogRecordType.DataCenterSecurityCmdlet:
				return typeof(DataCenterSecurityCmdletAuditRecord);
			case AuditLogRecordType.ComplianceDLPSharePoint:
				return typeof(ComplianceDLPSharePointAuditRecord);
			case AuditLogRecordType.Sway:
				return typeof(SwayAuditRecord);
			case AuditLogRecordType.ComplianceDLPExchange:
				return typeof(ComplianceDLPExchangeAuditRecord);
			case AuditLogRecordType.SharePointSharingOperation:
				return typeof(SharePointSharingOperationAuditRecord);
			case AuditLogRecordType.AzureActiveDirectoryStsLogon:
				return typeof(AzureActiveDirectoryStsLogonAuditRecord);
			case AuditLogRecordType.SkypeForBusinessPSTNUsage:
				return typeof(SkypeForBusinessPSTNUsageAuditRecord);
			case AuditLogRecordType.SkypeForBusinessUsersBlocked:
				return typeof(SkypeForBusinessUsersBlockedAuditRecord);
			case AuditLogRecordType.SecurityComplianceCenterEOPCmdlet:
				return typeof(SecurityComplianceCenterEOPCmdletAuditRecord);
			case AuditLogRecordType.ExchangeAggregatedOperation:
				return typeof(ExchangeAggregatedOperationRecord);
			case AuditLogRecordType.PowerBIAudit:
				return typeof(PowerBIAuditRecord);
			case AuditLogRecordType.CRM:
				return typeof(CRMEntityOperationAuditRecord);
			case AuditLogRecordType.Yammer:
				return typeof(YammerAuditRecord);
			case AuditLogRecordType.SkypeForBusinessCmdlets:
				return typeof(SkypeForBusinessCmdletsAuditRecord);
			case AuditLogRecordType.Discovery:
				return typeof(DiscoveryAuditRecord);
			case AuditLogRecordType.MicrosoftTeams:
				return typeof(MicrosoftTeamsAuditRecord);
			case AuditLogRecordType.MicrosoftTeamsAddOns:
				return typeof(MicrosoftTeamsAddOnsAuditRecord);
			case AuditLogRecordType.MicrosoftTeamsSettingsOperation:
				return typeof(MicrosoftTeamsSettingsOperationAuditRecord);
			case AuditLogRecordType.ThreatIntelligence:
				return typeof(ThreatIntelligenceMailData);
			case AuditLogRecordType.MailSubmission:
				return typeof(MailSubmissionData);
			case AuditLogRecordType.MicrosoftFlow:
				return typeof(MicrosoftFlowAuditRecord);
			case AuditLogRecordType.AeD:
				return typeof(AeDAuditRecord);
			case AuditLogRecordType.MicrosoftStream:
				return typeof(MicrosoftStreamAuditRecord);
			case AuditLogRecordType.ComplianceDLPSharePointClassification:
				return typeof(ComplianceDLPSharePointClassificationAuditRecord);
			case AuditLogRecordType.ThreatFinder:
				return typeof(ThreatFinderAuditRecord);
			case AuditLogRecordType.Project:
				return typeof(ProjectAuditRecord);
			case AuditLogRecordType.SharePointListOperation:
				return typeof(SharePointListOperationAuditRecord);
			default:
				throw new ArgumentException("Invalid AuditLogRecordType: " + recordType, "recordType");
			}
		}

		// Token: 0x04001622 RID: 5666
		private static IRecordTypeResolver instance = new DefaultRecordTypeResolver();
	}
}
