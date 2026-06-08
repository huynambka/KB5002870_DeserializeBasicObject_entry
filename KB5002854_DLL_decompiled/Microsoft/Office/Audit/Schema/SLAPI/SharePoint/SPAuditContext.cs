using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

public class SPAuditContext
{
	private SPAuditEventData m_EventData;

	private SPAuditModifiedProperties m_ModifiedProperties;

	private string m_CurrentUserName;

	private string m_CurrentUserKey;

	private string m_ClientIP;

	private string m_UserAgent;

	private string m_GroupId;

	private string m_AADUserId;

	public SPAuditEventData EventData
	{
		get
		{
			if (m_EventData == null)
			{
				m_EventData = new SPAuditEventData();
			}
			return m_EventData;
		}
	}

	internal SPAuditModifiedProperties ModifiedProperties
	{
		get
		{
			if (m_ModifiedProperties == null)
			{
				m_ModifiedProperties = new SPAuditModifiedProperties();
			}
			return m_ModifiedProperties;
		}
	}

	internal string CurrentUserName
	{
		get
		{
			return m_CurrentUserName;
		}
		set
		{
			m_CurrentUserName = value;
		}
	}

	internal string CurrentUserKey
	{
		get
		{
			return m_CurrentUserKey;
		}
		set
		{
			m_CurrentUserKey = value;
		}
	}

	internal string ClientIP
	{
		get
		{
			return m_ClientIP;
		}
		set
		{
			m_ClientIP = value;
		}
	}

	internal string UserAgent
	{
		get
		{
			return m_UserAgent;
		}
		set
		{
			m_UserAgent = value;
		}
	}

	internal string GroupId
	{
		get
		{
			return m_GroupId;
		}
		set
		{
			m_GroupId = value;
		}
	}

	internal string AADUserId
	{
		get
		{
			return m_AADUserId;
		}
		set
		{
			m_AADUserId = value;
		}
	}

	internal void SetData(SharePointAuditRecord auditRecord)
	{
		SetData(auditRecord, null);
	}

	internal void SetData(SharePointAuditRecord auditRecord, Dictionary<string, KeyValuePair<bool, string>> additionalProperties)
	{
		if (auditRecord != null)
		{
			SetEventData(auditRecord);
			SetModifiedProperties(auditRecord);
			SetCurrentUser(auditRecord);
			SetClientIP(auditRecord);
			SetUserAgent(auditRecord);
			SetGroupId(additionalProperties);
			SetAADUserId(additionalProperties);
		}
	}

	public void SetCurrentUserAsOriginatingUser()
	{
		SPSecurity.IdentityLoggingInfo info = null;
		if (SPSecurity.TryGetOriginatingUserData(out info) && info != null && !string.IsNullOrEmpty(info.Name) && !string.IsNullOrEmpty(info.UserKey))
		{
			CurrentUserName = info.Name;
			CurrentUserKey = info.UserKey;
		}
	}

	internal void SetCurrentUserAsAnonymous()
	{
		CurrentUserName = SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo.Name;
		CurrentUserKey = SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo.UserKey;
	}

	internal void SetCurrentUserFromWeb(SPWeb web, bool ignoreSystemAccount = false)
	{
		if (web != null && web.CurrentUser != null)
		{
			if (ignoreSystemAccount && SPSecurity.IsSystemAccountName(web.CurrentUser.LoginName))
			{
				ULS.SendTraceTag(17847680u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SetCurrentUserFromWeb: web.CurrentUser is system account. Ignoring it.");
				return;
			}
			CurrentUserName = web.CurrentUser.LoginName;
			CurrentUserKey = web.CurrentUser.SystemUserKey;
		}
	}

	private void SetEventData(SharePointAuditRecord auditRecord)
	{
		if (auditRecord != null && m_EventData != null && auditRecord.EventData == null)
		{
			auditRecord.EventData = m_EventData.Result;
		}
	}

	private void SetModifiedProperties(SharePointAuditRecord auditRecord)
	{
		if (auditRecord != null && m_ModifiedProperties != null && auditRecord.ModifiedProperties == null)
		{
			auditRecord.ModifiedProperties = m_ModifiedProperties.AuditData;
		}
	}

	private void SetCurrentUser(SharePointAuditRecord auditRecord)
	{
		if (auditRecord != null && string.IsNullOrEmpty(auditRecord.UserId) && CurrentUserName != null)
		{
			auditRecord.SetUserProperties(CurrentUserName, CurrentUserKey);
		}
	}

	private void SetClientIP(SharePointAuditRecord auditRecord)
	{
		if (auditRecord != null && ClientIP != null)
		{
			auditRecord.ClientIP = ClientIP;
		}
	}

	private void SetUserAgent(SharePointAuditRecord auditRecord)
	{
		if (auditRecord != null && UserAgent != null)
		{
			auditRecord.UserAgent = UserAgent;
		}
	}

	private void SetGroupId(Dictionary<string, KeyValuePair<bool, string>> additionalProperties)
	{
		if (additionalProperties == null)
		{
			additionalProperties = new Dictionary<string, KeyValuePair<bool, string>>();
		}
		if (!string.IsNullOrWhiteSpace(GroupId) && !additionalProperties.ContainsKey("GroupId"))
		{
			additionalProperties.Add("GroupId", new KeyValuePair<bool, string>(key: false, GroupId));
		}
	}

	private void SetAADUserId(Dictionary<string, KeyValuePair<bool, string>> additionalProperties)
	{
		if (additionalProperties == null)
		{
			additionalProperties = new Dictionary<string, KeyValuePair<bool, string>>();
		}
		if (!string.IsNullOrWhiteSpace(AADUserId) && !additionalProperties.ContainsKey("AADUserId"))
		{
			additionalProperties.Add("AADUserId", new KeyValuePair<bool, string>(key: false, AADUserId));
		}
	}
}
