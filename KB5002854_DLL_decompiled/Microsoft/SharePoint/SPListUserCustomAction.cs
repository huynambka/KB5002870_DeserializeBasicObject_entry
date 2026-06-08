using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPListUserCustomAction : SPUserCustomAction
{
	private SPList actionList;

	public override SPUserResource TitleResource
	{
		get
		{
			if (actionList == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803242u, ULSCat.msoulscat_WSS_General, "actionList", typeof(ArgumentException));
			}
			if (string.IsNullOrEmpty(titleResourceKey))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803243u, ULSCat.msoulscat_WSS_General, "titleResourceKey", typeof(ArgumentException));
			}
			if (actionTitleResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != base.Web.UICulture.LCID)
				{
					actionTitleResource = actionList.UserResources[titleResourceKey];
				}
				if (actionTitleResource == null)
				{
					actionTitleResource = new SPUserResource(titleResourceKey, actionTitle, SPResourceType.SingleLine, actionList);
				}
				actionTitleResource.Class = SPResourceCategory.UserCustomActionTitle;
			}
			return actionTitleResource;
		}
	}

	public override SPUserResource DescriptionResource
	{
		get
		{
			if (actionList == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803244u, ULSCat.msoulscat_WSS_General, "actionList", typeof(ArgumentException));
			}
			if (string.IsNullOrEmpty(descriptionResourceKey))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803245u, ULSCat.msoulscat_WSS_General, "descriptionResourceKey", typeof(ArgumentException));
			}
			if (actionDescriptionResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != base.Web.UICulture.LCID)
				{
					actionDescriptionResource = actionList.UserResources[descriptionResourceKey];
				}
				if (actionDescriptionResource == null)
				{
					actionDescriptionResource = new SPUserResource(descriptionResourceKey, actionDescription, SPResourceType.MultiLine, actionList);
				}
				actionDescriptionResource.Class = SPResourceCategory.UserCustomActionDescription;
			}
			return actionDescriptionResource;
		}
	}

	public override SPUserResource CommandUIExtensionResource
	{
		get
		{
			if (actionList == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1668100209u, ULSCat.msoulscat_WSS_General, "actionList", typeof(ArgumentException));
			}
			if (string.IsNullOrEmpty(commandUIExtensionResourceKey))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1668100210u, ULSCat.msoulscat_WSS_General, "commandUIExtensionResourceKey", typeof(ArgumentException));
			}
			if (actionCommandUIExtensionResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != base.Web.UICulture.LCID)
				{
					actionCommandUIExtensionResource = actionList.UserResources[commandUIExtensionResourceKey];
				}
				if (actionCommandUIExtensionResource == null)
				{
					actionCommandUIExtensionResource = new SPUserResource(commandUIExtensionResourceKey, actionCommandUIXml, SPResourceType.MultiLine, actionList);
				}
				actionCommandUIExtensionResource.Class = SPResourceCategory.UserCustomActionCommandUIExtension;
			}
			return actionCommandUIExtensionResource;
		}
	}

	public override SPUserCustomActionRegistrationType RegistrationType
	{
		get
		{
			return actionRegistrationType;
		}
		set
		{
			string message = SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", actionRegistrationType.ToString());
			throw new NotSupportedException(message);
		}
	}

	public override string RegistrationId
	{
		get
		{
			return actionRegistrationId;
		}
		set
		{
			string message = SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", actionRegistrationId);
			throw new NotSupportedException(message);
		}
	}

	internal override Uri ObjectUrlPath => SPObjectUrlPath.GetUrlPath(this, actionScope, actionList);

	internal override string CanonicalId => SPObjectFactory.GetUserCustomActionCanonicalId(this, actionScope, actionList);

	internal SPListUserCustomAction(Guid id, SPList list, string xmlProperties, bool markupIsFromDataBase, string version, bool performFixup, SPUserCustomActionCollection parent, Guid solutionWebId)
	{
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565360u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
		}
		if (markupIsFromDataBase && performFixup)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603055u, ULSCat.msoulscat_WSS_General, "performFixup", typeof(ArgumentException));
		}
		actionList = list;
		InitializeFromMarkup(id, list.ID, list.ParentWeb.Site, list.ParentWeb, SPUserCustomActionScope.List, xmlProperties, markupIsFromDataBase, version, parent, solutionWebId);
		if (actionRegistrationType != SPUserCustomActionRegistrationType.List)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1647603056u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyValue", "RegistrationType", base.Id.ToString("B"), "SPUserCustomActionRegistrationType.List");
		}
		if (string.Compare(actionRegistrationId, actionList.InternalName, StringComparison.OrdinalIgnoreCase) != 0)
		{
			if (performFixup)
			{
				actionRegistrationId = actionList.InternalName;
				return;
			}
			SPUtility.ThrowSPExceptionWithTraceTag(892565361u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyValue", "RegistrationId", base.Id.ToString("B"), actionList.InternalName);
		}
	}

	internal SPListUserCustomAction(SPList list, SPUserCustomActionCollection parent)
	{
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565364u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
		}
		actionList = list;
		InitializeNew(list.ID, list.ParentWeb.Site, list.ParentWeb, SPUserCustomActionScope.List, parent);
		CheckPermissions(SPSecurity.SPOperationCode.ManageListUserCustomAction, list);
		actionRegistrationType = SPUserCustomActionRegistrationType.List;
		actionRegistrationId = list.InternalName;
	}

	public override void Update()
	{
		bool flag = false;
		if (actionList == null || base.Web == null || base.Site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565621u, ULSCat.msoulscat_WSS_General, "list | web | site", typeof(ArgumentException));
		}
		CheckPermissions(SPSecurity.SPOperationCode.ManageListUserCustomAction, actionList);
		if (string.Compare(Location, "ScriptLink", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1714974057u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyValue", "Location", base.Id.ToString("B"), "!ScriptLink");
		}
		flag = base.IsSavedYet;
		base.Update();
		if (!flag)
		{
			if (!base.Web.HasListScopedUserCustomActions)
			{
				base.Web.HasListScopedUserCustomActions = true;
			}
			if (!actionList.HasListScopedUserCustomActions)
			{
				actionList.HasListScopedUserCustomActions = true;
				actionList.Update();
			}
		}
	}

	public override void Delete()
	{
		int scopeRecordsRemaining = 0;
		int parentScopeRecordsRemaining = 0;
		if (actionList == null || base.Web == null || base.Site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565808u, ULSCat.msoulscat_WSS_General, "list | web | site", typeof(ArgumentException));
		}
		CheckPermissions(SPSecurity.SPOperationCode.ManageListUserCustomAction, actionList);
		Delete(out scopeRecordsRemaining, out parentScopeRecordsRemaining);
		if (parentScopeRecordsRemaining == 0)
		{
			base.Web.HasListScopedUserCustomActions = false;
		}
		if (scopeRecordsRemaining == 0)
		{
			actionList.HasListScopedUserCustomActions = false;
			actionList.Update();
		}
	}

	internal static void CheckPermissions(SPSecurity.SPOperationCode code, SPList list)
	{
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(926509673u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
		}
		SPSecurity.ValidateSecurityOnOperation(code, list);
	}

	internal static void UpdateListUserCustomActionFlag(SPSite site, SPWeb web, SPList list)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2365384u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
		}
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2365385u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
		}
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2365386u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentNullException));
		}
		SqlSession sqlSession = site.SqlSession;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateListCustomActionFlag(site.ID, web.ID, list.ID, true);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2365387u, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", "proc_UpdateListCustomActionFlag");
		}
	}

	internal override void CheckACPPermissionsForCurrentUser()
	{
		if (actionScope != SPUserCustomActionScope.List)
		{
			throw new ArgumentException("SPListUserCustomAction.CheckACPPermissionsForCurrentUser: Scope is not List, or actionList is null");
		}
		if (!actionList.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages, checkFolder: false))
		{
			throw new UnauthorizedAccessException();
		}
	}
}
