using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SecurableObject", ServerTypeId = "{1B1BF348-994E-44FD-823F-0748F5AD94C8}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.UnsupportedSPType, ExcludeInterface = typeof(ISecurableObject))]
[SubsetCallableType]
public abstract class SPSecurableObject : ISecurableObject
{
	internal abstract SPSecurableObjectImpl SecurableObjectImpl { get; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public virtual SPRoleAssignmentCollection RoleAssignments => SecurableObjectImpl.RoleAssignments;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public virtual bool HasUniqueRoleAssignments => SecurableObjectImpl.HasUniqueRoleAssignments;

	public virtual SPRoleDefinitionBindingCollection AllRolesForCurrentUser => SecurableObjectImpl.AllRolesForCurrentUser;

	public abstract SPBasePermissions EffectiveBasePermissions { get; }

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public abstract SPReusableAcl ReusableAcl { get; }

	[Obsolete("Use FirstUniqueAncestorSecurableObject instead")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public ISecurableObject FirstUniqueAncestor => FirstUniqueAncestorSecurableObject;

	[ClientCallableProperty]
	public abstract SPSecurableObject FirstUniqueAncestorSecurableObject { get; }

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPSecurableObject()
	{
	}

	[ClientCallableExceptionConstraint(FixedId = "1", Condition = "There are uncommited changes for the Site object and this method is called.", ErrorType = typeof(InvalidOperationException))]
	[ClientCallable]
	public virtual void ResetRoleInheritance()
	{
		SecurableObjectImpl.ResetRoleInheritance();
	}

	public virtual void BreakRoleInheritance(bool copyRoleAssignments)
	{
		BreakRoleInheritance(copyRoleAssignments, clearSubscopes: false);
	}

	public virtual bool DoesUserHavePermissions(SPBasePermissions permissionMask)
	{
		if (permissionMask == SPBasePermissions.EmptyMask)
		{
			return true;
		}
		return (EffectiveBasePermissions & permissionMask) == permissionMask;
	}

	public virtual void CheckPermissions(SPBasePermissions permissionMask)
	{
		if (!DoesUserHavePermissions(permissionMask))
		{
			ULS.SendTraceTag(2409236u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Permission check failed. asking for 0x{0:x}, have 0x{1:x}", (ulong)permissionMask, (ulong)EffectiveBasePermissions);
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
	}

	internal abstract SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache);

	[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", ErrorType = typeof(InvalidOperationException), Condition = "There are uncommitted changes for this securable object when this method is called.", ErrorCode = 0)]
	[ClientCallable]
	public virtual void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
	{
		SecurableObjectImpl.BreakRoleInheritance(copyRoleAssignments, clearSubscopes, dontCopyLimitedPerms: false);
	}

	public abstract SPBasePermissions GetUserEffectivePermissions(string userName);

	internal abstract SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user);

	public abstract SPPermissionInfo GetUserEffectivePermissionInfo(string userName);

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3", "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	internal bool TryParseForLogging(out SPWeb web, out SPList list, out SPListItem listItem, out string resourceUrl, out string resourceName, out ItemType itemType)
	{
		bool result = false;
		listItem = null;
		list = null;
		web = null;
		resourceUrl = string.Empty;
		resourceName = string.Empty;
		itemType = ItemType.Invalid;
		try
		{
			if ((listItem = this as SPListItem) != null)
			{
				itemType = ((listItem.FileSystemObjectType == SPFileSystemObjectType.File) ? ItemType.File : ((SPFileSystemObjectType.Folder == listItem.FileSystemObjectType) ? ItemType.Folder : ItemType.Invalid));
				list = listItem.ParentList;
				web = list.ParentWeb;
				resourceUrl = ((web != null) ? string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { web.Url, listItem.Url }) : listItem.Url);
				resourceName = listItem.Name;
				result = true;
			}
			else if ((list = this as SPList) != null)
			{
				itemType = ((list.BaseTemplate == SPListTemplateType.DocumentLibrary) ? ItemType.DocumentLibrary : ItemType.List);
				web = list.ParentWeb;
				resourceUrl = ((web != null) ? string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { web.Url, list.RootFolderUrl }) : list.RootFolderUrl);
				resourceName = list.TitleOrFolderName;
				result = true;
			}
			else if ((web = this as SPWeb) != null)
			{
				itemType = ItemType.Web;
				resourceUrl = web.Url;
				if (web.PropertiesInited)
				{
					resourceName = web.Title;
				}
				else
				{
					ULS.SendTraceTag(20812769u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "TryParseForLogging: SPWeb object not initialized");
				}
				result = true;
			}
			else
			{
				ULS.SendTraceTag(17672282u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "TryExtractSecurableObject: Invalid SPSecurableObject type: '{0}'.", GetType());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17672283u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "TryExtractSecurableObject: Exception encountered: '{0}'.", ex.ToString());
		}
		return result;
	}

	internal bool IsPrincipalAssignedToRole(int principalId, int roleId)
	{
		CheckPermissions(SPBasePermissions.EnumeratePermissions);
		if (!SecurableObjectImpl.Web.Site.ContentDatabase.SupportsIsPrincipalAssignedToRole)
		{
			throw new NotImplementedException();
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_IsPrincipalAssignedToRole(SecurableObjectImpl.Web.Site.ID, SecurableObjectImpl.ScopeId, roleId, principalId);
		SecurableObjectImpl.Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue == 1)
		{
			return true;
		}
		return false;
	}
}
