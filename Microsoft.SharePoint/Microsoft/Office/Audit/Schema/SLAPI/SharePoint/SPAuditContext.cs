using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x020002A1 RID: 673
	public class SPAuditContext
	{
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x001DA656 File Offset: 0x001D8856
		public SPAuditEventData EventData
		{
			get
			{
				if (this.m_EventData == null)
				{
					this.m_EventData = new SPAuditEventData();
				}
				return this.m_EventData;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x001DA671 File Offset: 0x001D8871
		internal SPAuditModifiedProperties ModifiedProperties
		{
			get
			{
				if (this.m_ModifiedProperties == null)
				{
					this.m_ModifiedProperties = new SPAuditModifiedProperties();
				}
				return this.m_ModifiedProperties;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x001DA68C File Offset: 0x001D888C
		// (set) Token: 0x06002160 RID: 8544 RVA: 0x001DA694 File Offset: 0x001D8894
		internal string CurrentUserName
		{
			get
			{
				return this.m_CurrentUserName;
			}
			set
			{
				this.m_CurrentUserName = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x001DA69D File Offset: 0x001D889D
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x001DA6A5 File Offset: 0x001D88A5
		internal string CurrentUserKey
		{
			get
			{
				return this.m_CurrentUserKey;
			}
			set
			{
				this.m_CurrentUserKey = value;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x001DA6AE File Offset: 0x001D88AE
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x001DA6B6 File Offset: 0x001D88B6
		internal string ClientIP
		{
			get
			{
				return this.m_ClientIP;
			}
			set
			{
				this.m_ClientIP = value;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x001DA6BF File Offset: 0x001D88BF
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x001DA6C7 File Offset: 0x001D88C7
		internal string UserAgent
		{
			get
			{
				return this.m_UserAgent;
			}
			set
			{
				this.m_UserAgent = value;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x001DA6D0 File Offset: 0x001D88D0
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x001DA6D8 File Offset: 0x001D88D8
		internal string GroupId
		{
			get
			{
				return this.m_GroupId;
			}
			set
			{
				this.m_GroupId = value;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x001DA6E1 File Offset: 0x001D88E1
		// (set) Token: 0x0600216A RID: 8554 RVA: 0x001DA6E9 File Offset: 0x001D88E9
		internal string AADUserId
		{
			get
			{
				return this.m_AADUserId;
			}
			set
			{
				this.m_AADUserId = value;
			}
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x001DA6FA File Offset: 0x001D88FA
		internal void SetData(SharePointAuditRecord auditRecord)
		{
			this.SetData(auditRecord, null);
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x001DA704 File Offset: 0x001D8904
		internal void SetData(SharePointAuditRecord auditRecord, Dictionary<string, KeyValuePair<bool, string>> additionalProperties)
		{
			if (auditRecord == null)
			{
				return;
			}
			this.SetEventData(auditRecord);
			this.SetModifiedProperties(auditRecord);
			this.SetCurrentUser(auditRecord);
			this.SetClientIP(auditRecord);
			this.SetUserAgent(auditRecord);
			this.SetGroupId(additionalProperties);
			this.SetAADUserId(additionalProperties);
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x001DA73C File Offset: 0x001D893C
		public void SetCurrentUserAsOriginatingUser()
		{
			SPSecurity.IdentityLoggingInfo identityLoggingInfo = null;
			if (SPSecurity.TryGetOriginatingUserData(out identityLoggingInfo) && identityLoggingInfo != null && !string.IsNullOrEmpty(identityLoggingInfo.Name) && !string.IsNullOrEmpty(identityLoggingInfo.UserKey))
			{
				this.CurrentUserName = identityLoggingInfo.Name;
				this.CurrentUserKey = identityLoggingInfo.UserKey;
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x001DA789 File Offset: 0x001D8989
		internal void SetCurrentUserAsAnonymous()
		{
			this.CurrentUserName = SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo.Name;
			this.CurrentUserKey = SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo.UserKey;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x001DA7AC File Offset: 0x001D89AC
		internal void SetCurrentUserFromWeb(SPWeb web, bool ignoreSystemAccount = false)
		{
			if (web == null || web.CurrentUser == null)
			{
				return;
			}
			if (ignoreSystemAccount && SPSecurity.IsSystemAccountName(web.CurrentUser.LoginName))
			{
				ULS.SendTraceTag(17847680U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SetCurrentUserFromWeb: web.CurrentUser is system account. Ignoring it.");
				return;
			}
			this.CurrentUserName = web.CurrentUser.LoginName;
			this.CurrentUserKey = web.CurrentUser.SystemUserKey;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x001DA813 File Offset: 0x001D8A13
		private void SetEventData(SharePointAuditRecord auditRecord)
		{
			if (auditRecord == null || this.m_EventData == null)
			{
				return;
			}
			if (auditRecord.EventData != null)
			{
				return;
			}
			auditRecord.EventData = this.m_EventData.Result;
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x001DA83B File Offset: 0x001D8A3B
		private void SetModifiedProperties(SharePointAuditRecord auditRecord)
		{
			if (auditRecord == null || this.m_ModifiedProperties == null)
			{
				return;
			}
			if (auditRecord.ModifiedProperties != null)
			{
				return;
			}
			auditRecord.ModifiedProperties = this.m_ModifiedProperties.AuditData;
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x001DA863 File Offset: 0x001D8A63
		private void SetCurrentUser(SharePointAuditRecord auditRecord)
		{
			if (auditRecord == null || !string.IsNullOrEmpty(auditRecord.UserId) || this.CurrentUserName == null)
			{
				return;
			}
			auditRecord.SetUserProperties(this.CurrentUserName, this.CurrentUserKey);
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x001DA890 File Offset: 0x001D8A90
		private void SetClientIP(SharePointAuditRecord auditRecord)
		{
			if (auditRecord == null || this.ClientIP == null)
			{
				return;
			}
			auditRecord.ClientIP = this.ClientIP;
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x001DA8AA File Offset: 0x001D8AAA
		private void SetUserAgent(SharePointAuditRecord auditRecord)
		{
			if (auditRecord == null || this.UserAgent == null)
			{
				return;
			}
			auditRecord.UserAgent = this.UserAgent;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x001DA8C4 File Offset: 0x001D8AC4
		private void SetGroupId(Dictionary<string, KeyValuePair<bool, string>> additionalProperties)
		{
			if (additionalProperties == null)
			{
				additionalProperties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			if (!string.IsNullOrWhiteSpace(this.GroupId) && !additionalProperties.ContainsKey("GroupId"))
			{
				additionalProperties.Add("GroupId", new KeyValuePair<bool, string>(false, this.GroupId));
			}
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x001DA901 File Offset: 0x001D8B01
		private void SetAADUserId(Dictionary<string, KeyValuePair<bool, string>> additionalProperties)
		{
			if (additionalProperties == null)
			{
				additionalProperties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			if (!string.IsNullOrWhiteSpace(this.AADUserId) && !additionalProperties.ContainsKey("AADUserId"))
			{
				additionalProperties.Add("AADUserId", new KeyValuePair<bool, string>(false, this.AADUserId));
			}
		}

		// Token: 0x040016B8 RID: 5816
		private SPAuditEventData m_EventData;

		// Token: 0x040016B9 RID: 5817
		private SPAuditModifiedProperties m_ModifiedProperties;

		// Token: 0x040016BA RID: 5818
		private string m_CurrentUserName;

		// Token: 0x040016BB RID: 5819
		private string m_CurrentUserKey;

		// Token: 0x040016BC RID: 5820
		private string m_ClientIP;

		// Token: 0x040016BD RID: 5821
		private string m_UserAgent;

		// Token: 0x040016BE RID: 5822
		private string m_GroupId;

		// Token: 0x040016BF RID: 5823
		private string m_AADUserId;
	}
}
