using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000AE1 RID: 2785
	[ClientCallableType(Name = "SecurableObject", ServerTypeId = "{1B1BF348-994E-44FD-823F-0748F5AD94C8}")]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.UnsupportedSPType, ExcludeInterface = typeof(ISecurableObject))]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSecurableObject : ISecurableObject
	{
		// Token: 0x17002211 RID: 8721
		// (get) Token: 0x06007575 RID: 30069
		internal abstract SPSecurableObjectImpl SecurableObjectImpl { get; }

		// Token: 0x06007576 RID: 30070 RVA: 0x003607F2 File Offset: 0x0035E9F2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPSecurableObject()
		{
		}

		// Token: 0x17002212 RID: 8722
		// (get) Token: 0x06007577 RID: 30071 RVA: 0x003607FA File Offset: 0x0035E9FA
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public virtual SPRoleAssignmentCollection RoleAssignments
		{
			get
			{
				return this.SecurableObjectImpl.RoleAssignments;
			}
		}

		// Token: 0x17002213 RID: 8723
		// (get) Token: 0x06007578 RID: 30072 RVA: 0x00360807 File Offset: 0x0035EA07
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public virtual bool HasUniqueRoleAssignments
		{
			get
			{
				return this.SecurableObjectImpl.HasUniqueRoleAssignments;
			}
		}

		// Token: 0x17002214 RID: 8724
		// (get) Token: 0x06007579 RID: 30073 RVA: 0x00360814 File Offset: 0x0035EA14
		public virtual SPRoleDefinitionBindingCollection AllRolesForCurrentUser
		{
			get
			{
				return this.SecurableObjectImpl.AllRolesForCurrentUser;
			}
		}

		// Token: 0x0600757A RID: 30074 RVA: 0x00360821 File Offset: 0x0035EA21
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "There are uncommited changes for the Site object and this method is called.", ErrorType = typeof(InvalidOperationException))]
		[ClientCallable]
		public virtual void ResetRoleInheritance()
		{
			this.SecurableObjectImpl.ResetRoleInheritance();
		}

		// Token: 0x0600757B RID: 30075 RVA: 0x0036082E File Offset: 0x0035EA2E
		public virtual void BreakRoleInheritance(bool copyRoleAssignments)
		{
			this.BreakRoleInheritance(copyRoleAssignments, false);
		}

		// Token: 0x0600757C RID: 30076 RVA: 0x00360838 File Offset: 0x0035EA38
		public virtual bool DoesUserHavePermissions(SPBasePermissions permissionMask)
		{
			return permissionMask == SPBasePermissions.EmptyMask || (this.EffectiveBasePermissions & permissionMask) == permissionMask;
		}

		// Token: 0x0600757D RID: 30077 RVA: 0x0036084C File Offset: 0x0035EA4C
		public virtual void CheckPermissions(SPBasePermissions permissionMask)
		{
			if (!this.DoesUserHavePermissions(permissionMask))
			{
				ULS.SendTraceTag(2409236U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Permission check failed. asking for 0x{0:x}, have 0x{1:x}", new object[]
				{
					(ulong)permissionMask,
					(ulong)this.EffectiveBasePermissions
				});
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}

		// Token: 0x17002215 RID: 8725
		// (get) Token: 0x0600757E RID: 30078
		public abstract SPBasePermissions EffectiveBasePermissions { get; }

		// Token: 0x17002216 RID: 8726
		// (get) Token: 0x0600757F RID: 30079
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public abstract SPReusableAcl ReusableAcl { get; }

		// Token: 0x06007580 RID: 30080
		internal abstract SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache);

		// Token: 0x17002217 RID: 8727
		// (get) Token: 0x06007581 RID: 30081 RVA: 0x003608A2 File Offset: 0x0035EAA2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("Use FirstUniqueAncestorSecurableObject instead")]
		public ISecurableObject FirstUniqueAncestor
		{
			get
			{
				return this.FirstUniqueAncestorSecurableObject;
			}
		}

		// Token: 0x17002218 RID: 8728
		// (get) Token: 0x06007582 RID: 30082
		[ClientCallableProperty]
		public abstract SPSecurableObject FirstUniqueAncestorSecurableObject { get; }

		// Token: 0x06007583 RID: 30083 RVA: 0x003608AA File Offset: 0x0035EAAA
		[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", ErrorType = typeof(InvalidOperationException), Condition = "There are uncommitted changes for this securable object when this method is called.", ErrorCode = 0)]
		[ClientCallable]
		public virtual void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
		{
			this.SecurableObjectImpl.BreakRoleInheritance(copyRoleAssignments, clearSubscopes, false);
		}

		// Token: 0x06007584 RID: 30084
		public abstract SPBasePermissions GetUserEffectivePermissions(string userName);

		// Token: 0x06007585 RID: 30085
		internal abstract SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user);

		// Token: 0x06007586 RID: 30086
		public abstract SPPermissionInfo GetUserEffectivePermissionInfo(string userName);

		// Token: 0x06007587 RID: 30087 RVA: 0x003608BC File Offset: 0x0035EABC
		[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3", "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal bool TryParseForLogging(out SPWeb web, out SPList list, out SPListItem listItem, out string resourceUrl, out string resourceName, out ItemType itemType)
		{
			bool flag = false;
			listItem = null;
			list = null;
			web = null;
			resourceUrl = string.Empty;
			resourceName = string.Empty;
			itemType = ItemType.Invalid;
			try
			{
				SPListItem splistItem;
				listItem = (splistItem = this as SPListItem);
				if (splistItem != null)
				{
					itemType = ((listItem.FileSystemObjectType == SPFileSystemObjectType.File) ? ItemType.File : ((SPFileSystemObjectType.Folder == listItem.FileSystemObjectType) ? ItemType.Folder : ItemType.Invalid));
					list = listItem.ParentList;
					web = list.ParentWeb;
					resourceUrl = ((web != null) ? string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[] { web.Url, listItem.Url }) : listItem.Url);
					resourceName = listItem.Name;
					flag = true;
				}
				else
				{
					SPList splist;
					list = (splist = this as SPList);
					if (splist != null)
					{
						itemType = ((list.BaseTemplate == SPListTemplateType.DocumentLibrary) ? ItemType.DocumentLibrary : ItemType.List);
						web = list.ParentWeb;
						resourceUrl = ((web != null) ? string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[] { web.Url, list.RootFolderUrl }) : list.RootFolderUrl);
						resourceName = list.TitleOrFolderName;
						flag = true;
					}
					else
					{
						SPWeb spweb;
						web = (spweb = this as SPWeb);
						if (spweb != null)
						{
							itemType = ItemType.Web;
							resourceUrl = web.Url;
							if (web.PropertiesInited)
							{
								resourceName = web.Title;
							}
							else
							{
								ULS.SendTraceTag(20812769U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "TryParseForLogging: SPWeb object not initialized");
							}
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(17672282U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "TryExtractSecurableObject: Invalid SPSecurableObject type: '{0}'.", new object[] { base.GetType() });
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17672283U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "TryExtractSecurableObject: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06007588 RID: 30088 RVA: 0x00360AAC File Offset: 0x0035ECAC
		internal bool IsPrincipalAssignedToRole(int principalId, int roleId)
		{
			this.CheckPermissions(SPBasePermissions.EnumeratePermissions);
			if (!this.SecurableObjectImpl.Web.Site.ContentDatabase.SupportsIsPrincipalAssignedToRole)
			{
				throw new NotImplementedException();
			}
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IsPrincipalAssignedToRole(new Guid?(this.SecurableObjectImpl.Web.Site.ID), new Guid?(this.SecurableObjectImpl.ScopeId), new int?(roleId), new int?(principalId)))
			{
				this.SecurableObjectImpl.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 1)
				{
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}
	}
}
