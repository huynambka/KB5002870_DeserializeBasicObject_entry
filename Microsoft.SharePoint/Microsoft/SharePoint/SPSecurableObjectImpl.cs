using System;
using System.Web;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020011CA RID: 4554
	internal class SPSecurableObjectImpl
	{
		// Token: 0x170036D2 RID: 14034
		// (get) Token: 0x0600B61F RID: 46623 RVA: 0x004924C1 File Offset: 0x004906C1
		internal Guid ScopeId
		{
			get
			{
				return this.m_guid;
			}
		}

		// Token: 0x170036D3 RID: 14035
		// (get) Token: 0x0600B620 RID: 46624 RVA: 0x004924C9 File Offset: 0x004906C9
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x170036D4 RID: 14036
		// (get) Token: 0x0600B621 RID: 46625 RVA: 0x004924D1 File Offset: 0x004906D1
		internal string ObjectId
		{
			get
			{
				return this.m_strObjectId;
			}
		}

		// Token: 0x170036D5 RID: 14037
		// (get) Token: 0x0600B622 RID: 46626 RVA: 0x004924D9 File Offset: 0x004906D9
		internal SPObjectType ObjectType
		{
			get
			{
				return this.m_objectType;
			}
		}

		// Token: 0x170036D6 RID: 14038
		// (get) Token: 0x0600B623 RID: 46627 RVA: 0x004924E1 File Offset: 0x004906E1
		internal SPRoleAssignmentCollection RoleAssignments
		{
			get
			{
				if (this.m_roleAssignments == null)
				{
					this.m_roleAssignments = new SPRoleAssignmentCollection(this.m_web, this.m_parent, this.m_guid);
				}
				return this.m_roleAssignments;
			}
		}

		// Token: 0x170036D7 RID: 14039
		// (get) Token: 0x0600B624 RID: 46628 RVA: 0x0049250E File Offset: 0x0049070E
		internal bool HasUniqueRoleAssignments
		{
			get
			{
				return this.m_bHasUniquePerm;
			}
		}

		// Token: 0x170036D8 RID: 14040
		// (get) Token: 0x0600B625 RID: 46629 RVA: 0x00492516 File Offset: 0x00490716
		internal SPRoleDefinitionBindingCollection AllRolesForCurrentUser
		{
			get
			{
				return this.m_web.GetAllRolesForCurrentUserAtScope(this.m_guid);
			}
		}

		// Token: 0x0600B626 RID: 46630 RVA: 0x0049252C File Offset: 0x0049072C
		private void RevertRoleInheritance(bool copyRoleAssignments, bool clearSubScopes, bool dontCopyLimitedPerms, bool dontCopyLimitedPermsV2)
		{
			if (this.m_objectType == SPObjectType.Web && this.m_web.IsDirty)
			{
				throw new InvalidOperationException(SPResource.GetString("SPWebHasUnCommittedChange", new object[0]));
			}
			if (this.m_strListName != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_strListName);
			}
			int num;
			this.m_web.Request.ResetSecurityScope(this.m_web.Url, (uint)this.m_objectType, this.m_strObjectId, Guid.Empty, !this.m_bHasUniquePerm, copyRoleAssignments, clearSubScopes, out this.m_guid, out num, dontCopyLimitedPerms, dontCopyLimitedPermsV2);
			if (SPAuditLog.Enabled)
			{
				try
				{
					SPAuditContext spauditContext = new SPAuditContext();
					if (!this.m_bHasUniquePerm)
					{
						spauditContext.EventData.Add("copyRoleAssignments", copyRoleAssignments.ToString());
						spauditContext.EventData.Add("clearSubScopes", clearSubScopes.ToString());
					}
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation = (this.m_bHasUniquePerm ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInheritanceReset : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingInheritanceBroken);
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, this.m_parent, null, spauditContext, true, default(Guid));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23212949U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event SharingInheritanceReset/SharingInheritanceBroken. Web: '{0}'. Object: '{1}'. Exception: '{2}'.", new object[]
					{
						this.m_web.ID.ToString(),
						(this.m_strObjectId == null) ? this.m_web.ID.ToString() : this.m_strObjectId,
						ex.ToString()
					});
				}
			}
			this.m_bHasUniquePerm = !this.m_bHasUniquePerm;
			this.m_roleAssignments = null;
			if (this.m_bHasUniquePerm && this.m_objectType == SPObjectType.Item)
			{
				((SPListItem)this.m_parent).ParentList.DirtyProps();
			}
			if (this.m_objectType == SPObjectType.Web)
			{
				this.m_web.Invalidate();
				return;
			}
			if (this.m_objectType == SPObjectType.List)
			{
				this.m_web.Request.ClearListCache();
			}
		}

		// Token: 0x0600B627 RID: 46631 RVA: 0x00492728 File Offset: 0x00490928
		internal SPSecurableObjectImpl(SPWeb web, SPSecurableObject parent, Guid guidScopeId, string objectId, bool hasUniquePerm, SPObjectType objType, string listName)
		{
			this.m_web = web;
			this.m_parent = parent;
			this.m_guid = guidScopeId;
			this.m_strObjectId = objectId;
			this.m_bHasUniquePerm = hasUniquePerm;
			this.m_strListName = listName;
			this.m_objectType = objType;
		}

		// Token: 0x0600B628 RID: 46632 RVA: 0x00492765 File Offset: 0x00490965
		internal void ResetRoleInheritance()
		{
			if (this.m_bHasUniquePerm)
			{
				this.RevertRoleInheritance(true, false, false, false);
			}
		}

		// Token: 0x0600B629 RID: 46633 RVA: 0x0049277C File Offset: 0x0049097C
		internal void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes, bool dontCopyLimitedPerms)
		{
			if (!this.m_bHasUniquePerm)
			{
				bool flag = SPSecurableObjectImpl.DontCopyLimitedPermsV2Enabled();
				this.RevertRoleInheritance(copyRoleAssignments, clearSubscopes, dontCopyLimitedPerms, flag);
				if (flag)
				{
					if (dontCopyLimitedPerms)
					{
						ULS.SendTraceTag(22163595U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "BreakRoleInheritance() on file with dontCopyLimitedPermsV2 behavior.");
						return;
					}
					ULS.SendTraceTag(22163596U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "BreakRoleInheritance() on folder with dontCopyLimitedPermsV2 behavior.");
				}
			}
		}

		// Token: 0x0600B62A RID: 46634 RVA: 0x004927D4 File Offset: 0x004909D4
		private static bool DontCopyLimitedPermsV2Enabled()
		{
			return !SPKillSwitch.IsActivated(new Guid("136F9627-DF64-4CAC-8D6B-65204E10BCB6"), "08/31/2017", "SNAP_DontCopyLimitedPermsV2Enabled");
		}

		// Token: 0x0600B62B RID: 46635 RVA: 0x004927F4 File Offset: 0x004909F4
		internal void BreakRoleDefinitionsInheritance(bool CopyRoleDefinitions, bool KeepRoleAssignments)
		{
			if (this.m_parent != this.m_web)
			{
				throw new ArgumentException();
			}
			if (this.m_web.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", new object[] { this.m_web.Url }));
			}
			if (this.m_web.HasUniqueRoleDefinitions)
			{
				return;
			}
			if (!CopyRoleDefinitions && KeepRoleAssignments)
			{
				throw new ArgumentException();
			}
			this.m_web.Request.BreakRoleDefsInheritance(this.m_web.Url, CopyRoleDefinitions, KeepRoleAssignments, out this.m_guid);
			this.m_bHasUniquePerm = true;
			if (SPAuditLog.Enabled)
			{
				try
				{
					SPAuditContext spauditContext = new SPAuditContext();
					spauditContext.EventData.Add("CopyRoleDefinitions", CopyRoleDefinitions.ToString());
					spauditContext.EventData.Add("KeepRoleAssignments", KeepRoleAssignments.ToString());
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PermissionLevelInheritanceBroken, this.m_parent, spauditContext, true, null, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, default(Guid), false);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23212950U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event PermissionLevelInheritanceBroken. Web: '{0}'. Exception: '{1}'.", new object[]
					{
						this.m_web.ID.ToString(),
						ex.ToString()
					});
				}
			}
			this.m_web.Invalidate();
			this.m_roleAssignments = null;
		}

		// Token: 0x04006AF2 RID: 27378
		private SPWeb m_web;

		// Token: 0x04006AF3 RID: 27379
		private SPSecurableObject m_parent;

		// Token: 0x04006AF4 RID: 27380
		private Guid m_guid;

		// Token: 0x04006AF5 RID: 27381
		private string m_strObjectId;

		// Token: 0x04006AF6 RID: 27382
		private bool m_bHasUniquePerm;

		// Token: 0x04006AF7 RID: 27383
		private string m_strListName;

		// Token: 0x04006AF8 RID: 27384
		private SPObjectType m_objectType;

		// Token: 0x04006AF9 RID: 27385
		private SPRoleAssignmentCollection m_roleAssignments;
	}
}
