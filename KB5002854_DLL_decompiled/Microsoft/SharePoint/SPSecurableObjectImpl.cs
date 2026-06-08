using System;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal class SPSecurableObjectImpl
{
	private SPWeb m_web;

	private SPSecurableObject m_parent;

	private Guid m_guid;

	private string m_strObjectId;

	private bool m_bHasUniquePerm;

	private string m_strListName;

	private SPObjectType m_objectType;

	private SPRoleAssignmentCollection m_roleAssignments;

	internal Guid ScopeId => m_guid;

	internal SPWeb Web => m_web;

	internal string ObjectId => m_strObjectId;

	internal SPObjectType ObjectType => m_objectType;

	internal SPRoleAssignmentCollection RoleAssignments
	{
		get
		{
			if (m_roleAssignments == null)
			{
				m_roleAssignments = new SPRoleAssignmentCollection(m_web, m_parent, m_guid);
			}
			return m_roleAssignments;
		}
	}

	internal bool HasUniqueRoleAssignments => m_bHasUniquePerm;

	internal SPRoleDefinitionBindingCollection AllRolesForCurrentUser => m_web.GetAllRolesForCurrentUserAtScope(m_guid);

	private void RevertRoleInheritance(bool copyRoleAssignments, bool clearSubScopes, bool dontCopyLimitedPerms, bool dontCopyLimitedPermsV2)
	{
		if (m_objectType == SPObjectType.Web && m_web.IsDirty)
		{
			throw new InvalidOperationException(SPResource.GetString("SPWebHasUnCommittedChange"));
		}
		if (m_strListName != null)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, m_strListName);
		}
		m_web.Request.ResetSecurityScope(m_web.Url, (uint)m_objectType, m_strObjectId, Guid.Empty, !m_bHasUniquePerm, copyRoleAssignments, clearSubScopes, out m_guid, out var _, dontCopyLimitedPerms, dontCopyLimitedPermsV2);
		if (SPAuditLog.Enabled)
		{
			try
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				if (!m_bHasUniquePerm)
				{
					sPAuditContext.EventData.Add("copyRoleAssignments", copyRoleAssignments.ToString());
					sPAuditContext.EventData.Add("clearSubScopes", clearSubScopes.ToString());
				}
				SharePointAuditOperation operation = (m_bHasUniquePerm ? SharePointAuditOperation.SharingInheritanceReset : SharePointAuditOperation.SharingInheritanceBroken);
				SharePointSharingOperationAuditRecord.WriteItem(operation, m_parent, null, sPAuditContext, ignoreSystemAccount: true, default(Guid));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23212949u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event SharingInheritanceReset/SharingInheritanceBroken. Web: '{0}'. Object: '{1}'. Exception: '{2}'.", m_web.ID.ToString(), (m_strObjectId == null) ? m_web.ID.ToString() : m_strObjectId, ex.ToString());
			}
		}
		m_bHasUniquePerm = !m_bHasUniquePerm;
		m_roleAssignments = null;
		if (m_bHasUniquePerm && m_objectType == SPObjectType.Item)
		{
			((SPListItem)m_parent).ParentList.DirtyProps();
		}
		if (m_objectType == SPObjectType.Web)
		{
			m_web.Invalidate();
		}
		else if (m_objectType == SPObjectType.List)
		{
			m_web.Request.ClearListCache();
		}
	}

	internal SPSecurableObjectImpl(SPWeb web, SPSecurableObject parent, Guid guidScopeId, string objectId, bool hasUniquePerm, SPObjectType objType, string listName)
	{
		m_web = web;
		m_parent = parent;
		m_guid = guidScopeId;
		m_strObjectId = objectId;
		m_bHasUniquePerm = hasUniquePerm;
		m_strListName = listName;
		m_objectType = objType;
	}

	internal void ResetRoleInheritance()
	{
		if (m_bHasUniquePerm)
		{
			RevertRoleInheritance(copyRoleAssignments: true, clearSubScopes: false, dontCopyLimitedPerms: false, dontCopyLimitedPermsV2: false);
		}
	}

	internal void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes, bool dontCopyLimitedPerms)
	{
		if (m_bHasUniquePerm)
		{
			return;
		}
		bool flag = DontCopyLimitedPermsV2Enabled();
		RevertRoleInheritance(copyRoleAssignments, clearSubscopes, dontCopyLimitedPerms, flag);
		if (flag)
		{
			if (dontCopyLimitedPerms)
			{
				ULS.SendTraceTag(22163595u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "BreakRoleInheritance() on file with dontCopyLimitedPermsV2 behavior.");
			}
			else
			{
				ULS.SendTraceTag(22163596u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "BreakRoleInheritance() on folder with dontCopyLimitedPermsV2 behavior.");
			}
		}
	}

	private static bool DontCopyLimitedPermsV2Enabled()
	{
		return !SPKillSwitch.IsActivated(new Guid("136F9627-DF64-4CAC-8D6B-65204E10BCB6"), "08/31/2017", "SNAP_DontCopyLimitedPermsV2Enabled");
	}

	internal void BreakRoleDefinitionsInheritance(bool CopyRoleDefinitions, bool KeepRoleAssignments)
	{
		if (m_parent != m_web)
		{
			throw new ArgumentException();
		}
		if (m_web.IsRootWeb)
		{
			throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", m_web.Url));
		}
		if (m_web.HasUniqueRoleDefinitions)
		{
			return;
		}
		if (!CopyRoleDefinitions && KeepRoleAssignments)
		{
			throw new ArgumentException();
		}
		m_web.Request.BreakRoleDefsInheritance(m_web.Url, CopyRoleDefinitions, KeepRoleAssignments, out m_guid);
		m_bHasUniquePerm = true;
		if (SPAuditLog.Enabled)
		{
			try
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.EventData.Add("CopyRoleDefinitions", CopyRoleDefinitions.ToString());
				sPAuditContext.EventData.Add("KeepRoleAssignments", KeepRoleAssignments.ToString());
				SharePointAuditRecord.WriteItem(SharePointAuditOperation.PermissionLevelInheritanceBroken, m_parent, sPAuditContext, ignoreSystemAccount: true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23212950u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event PermissionLevelInheritanceBroken. Web: '{0}'. Exception: '{1}'.", m_web.ID.ToString(), ex.ToString());
			}
		}
		m_web.Invalidate();
		m_roleAssignments = null;
	}
}
