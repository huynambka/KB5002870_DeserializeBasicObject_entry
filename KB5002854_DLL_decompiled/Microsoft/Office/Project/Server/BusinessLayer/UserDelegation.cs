using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class UserDelegation : BusinessObject
{
	private bool bCanManageMyDelegations;

	private bool bCanManageResourceDelegations;

	private ResourceDataSet activeUsers;

	private ResourceDataSet delegableUsers;

	private ResourceDataSet resCurrentUserCanManage;

	private Lazy<Security> _securityBO;

	public UserDelegation(IPlatformContext context)
		: base(context)
	{
		Func<Security> valueFactory = () => new Security(context);
		_securityBO = new Lazy<Security>(valueFactory);
	}

	public void ActivateDelegation(Guid delegationUid)
	{
		_context.Error.SendTraceTag(897200481u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, $"Calling ActivateDelegation for delegationUid {delegationUid}.");
		if (_securityBO.Value.PerformPsiSecurityModeCheck() && ValidateDelegation(delegationUid, PlatformContextUtility.GetCurrentDateTime(_context), out var resUid, out var delegateUid))
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			UserDelegationInfo delegation = new UserDelegationInfo(delegateUid, resUid);
			UserDelegationActivatePreEventArgs e = new UserDelegationActivatePreEventArgs(delegation);
			serverEventManager.UserDelegation.FireActivating(_context, e);
			if (!_context.Error.HasErrors && ValidateCanSetupDelegate(resUid, delegateUid))
			{
				_context.Dal.Operational.UserDelegation.SetDelegate(resUid, delegateUid);
				UserDelegationActivatePostEventArgs e2 = new UserDelegationActivatePostEventArgs(delegation);
				serverEventManager.UserDelegation.FireActivated(_context, e2);
			}
		}
	}

	public void DeactivateDelegation(Guid resUid)
	{
		_context.Error.SendTraceTag(897200483u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, $"Calling DeactivateDelegation for userUid {resUid}.");
		if (_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			UserDelegationInfo delegation = new UserDelegationInfo(_context.ResId, resUid);
			UserDelegationDeactivatePreEventArgs e = new UserDelegationDeactivatePreEventArgs(delegation);
			serverEventManager.UserDelegation.FireDeactivating(_context, e);
			if (!_context.Error.HasErrors && ValidateCanSetupDelegate(resUid, Guid.Empty))
			{
				_context.Dal.Operational.UserDelegation.SetDelegate(Guid.Empty, resUid);
				UserDelegationDeactivatePostEventArgs e2 = new UserDelegationDeactivatePostEventArgs(delegation);
				serverEventManager.UserDelegation.FireDeactivated(_context, e2);
			}
		}
	}

	public void DeleteDelegationsBefore(DateTime endDate)
	{
		_context.Error.SendTraceTag(897200491u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, $"Calling DeleteDelegationsBefore for end date before {endDate}.");
		if (_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)199, (ProjectEntity)28);
			_context.Dal.Operational.UserDelegation.DeleteDelegationsBefore(endDate);
		}
	}

	public ResourceDataSet ReadDelegableResources()
	{
		_context.Error.SendTraceTag(897200505u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling ReadDelegableResources.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return new ResourceDataSet();
		}
		return _context.Dal.Operational.UserDelegation.ReadAvailableDelegates_NONCLAIMSCOMPLIANT();
	}

	public ResourceDataSet ReadManageableResources()
	{
		_context.Error.SendTraceTag(897200697u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling ReadManageableResources.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return new ResourceDataSet();
		}
		ResourceDataSet allActiveUsersResCanView = _context.Dal.Operational.UserDelegation.GetAllActiveUsersResCanView(_context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.ManageResourceDelegations);
		if (allActiveUsersResCanView.Resources.FindByRES_UID(_context.ResId) == null && _securityBO.Value.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageMyDelegations))
		{
			ResourceDataSet resourceDataSet = _context.Dal.Operational.Resource.ReadResourcesWithoutFac(_context.ResId.ToString(string.Empty, CultureInfo.InvariantCulture));
			if (resourceDataSet != null)
			{
				allActiveUsersResCanView.Merge(resourceDataSet);
			}
		}
		return allActiveUsersResCanView;
	}

	public void DeleteDelegations(Guid[] delegationsUids)
	{
		Collection<UserDelegationInfo> collection = new Collection<UserDelegationInfo>();
		_context.Error.SendTraceTag(897200738u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling DeleteDelegations.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return;
		}
		if (delegationsUids == null)
		{
			_context.Error.AddGeneralErrorTag(897200739u, ULSCat.msoulscat_PS_ProjectResource, "delegationsUids", PSErrorID.GeneralParameterCannotBeNull, null);
			return;
		}
		string delegations = PSDBUtility.GuidArrayToCommaDelimitedString(delegationsUids);
		UserDelegationDataSet userDelegationDataSet = _context.Dal.Operational.UserDelegation.ReadDelegations(delegations);
		if (delegationsUids.Length != userDelegationDataSet.ResourceDelegations.Count)
		{
			_context.Error.AddGeneralErrorTag(929854051u, ULSCat.msoulscat_PS_ProjectResource, "delegationsUids", PSErrorID.GeneralItemDoesNotExist, null);
			return;
		}
		LoadSecurityData();
		foreach (UserDelegationDataSet.ResourceDelegationsRow resourceDelegation in userDelegationDataSet.ResourceDelegations)
		{
			if (!ValidateDelegationSecurity(resourceDelegation.RES_UID))
			{
				_context.Error.AddGeneralErrorTag(897201208u, ULSCat.msoulscat_PS_ProjectResource, $"The user has no right to manage delegates for resUid {resourceDelegation.RES_UID}.", PSErrorID.GeneralSecurityAccessDenied, null);
				return;
			}
			collection.Add(new UserDelegationInfo(resourceDelegation.DELEGATE_UID, resourceDelegation.RES_UID));
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		UserDelegationDeletePreEventArgs e = new UserDelegationDeletePreEventArgs(collection);
		serverEventManager.UserDelegation.FireDeleting(_context, e);
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)199, (ProjectEntity)28);
			_context.Dal.Operational.UserDelegation.DeleteDelegations(delegations);
			UserDelegationDeletePostEventArgs e2 = new UserDelegationDeletePostEventArgs(collection);
			serverEventManager.UserDelegation.FireDeleted(_context, e2);
		}
	}

	public UserDelegationDataSet ReadDelegation(Guid delegationUid)
	{
		_context.Error.SendTraceTag(897201525u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, $"Calling ReadDelegation for DelegationUid '{delegationUid}'.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return new UserDelegationDataSet();
		}
		LoadSecurityData();
		UserDelegationDataSet userDelegationDataSet = _context.Dal.Operational.UserDelegation.ReadDelegation(delegationUid);
		if (userDelegationDataSet.ResourceDelegations.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(964178810u, ULSCat.msoulscat_PS_ProjectResource, "delegationUid", PSErrorID.GeneralItemDoesNotExist, null);
		}
		return DataFilteredBySecurityAccess(userDelegationDataSet);
	}

	public UserDelegationDataSet ReadDelegations(UserDelegationConsts.DelegationFilter filter, Guid resUid)
	{
		_context.Error.SendTraceTag(913598312u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, $"Calling ReadDelegations with filter '{filter.ToString()}' for userUid '{resUid}'.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return new UserDelegationDataSet();
		}
		LoadSecurityData();
		switch (filter)
		{
		case UserDelegationConsts.DelegationFilter.ForUser:
			if (_context.ResId == resUid)
			{
				return _context.Dal.Operational.UserDelegation.ReadDelegatesFor(resUid);
			}
			return DataFilteredBySecurityAccess(_context.Dal.Operational.UserDelegation.ReadDelegatesFor(resUid));
		case UserDelegationConsts.DelegationFilter.ActingAsUser:
			return DataFilteredBySecurityAccess(_context.Dal.Operational.UserDelegation.ReadDelegatesActingFor(resUid));
		case UserDelegationConsts.DelegationFilter.All:
			return DataFilteredBySecurityAccess(_context.Dal.Operational.UserDelegation.ReadAllDelegations());
		default:
			_context.Error.AddGeneralErrorTag(897202232u, ULSCat.msoulscat_PS_ProjectResource, "UserDelegationConst.DelegationFilter", PSErrorID.UserDelegationInvalidFilter, null);
			return null;
		}
	}

	public void UpdateDelegations(UserDelegationDataSet ds)
	{
		_context.Error.SendTraceTag(897215587u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling UpdateDelegations.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		UserDelegationUpdatePreEventArgs e = new UserDelegationUpdatePreEventArgs(ds);
		Collection<UserDelegationInfo> collection = new Collection<UserDelegationInfo>();
		serverEventManager.UserDelegation.FireChanging(_context, e);
		if (_context.Error.HasErrors || !ValidateUserDelegationDataset(ds))
		{
			return;
		}
		LoadActiveUsersAndDelegableResources();
		LoadSecurityData();
		foreach (UserDelegationDataSet.ResourceDelegationsRow resourceDelegation in ds.ResourceDelegations)
		{
			if (resourceDelegation.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (resourceDelegation.RowState == DataRowState.Deleted || resourceDelegation.RowState == DataRowState.Added)
			{
				_context.Error.AddRowErrorTag(897215589u, ULSCat.msoulscat_PS_ProjectResource, resourceDelegation, "", PSErrorID.GeneralInvalidDataRowState);
				continue;
			}
			if (resourceDelegation.RES_UID == resourceDelegation.DELEGATE_UID)
			{
				_context.Error.AddRowErrorTag(1647405425u, ULSCat.msoulscat_PS_ProjectResource, resourceDelegation, "", PSErrorID.UserDelegationCannotSelfDelegate, resourceDelegation.RES_UID, resourceDelegation.DELEGATE_UID);
			}
			if (CheckDelegateRow(resourceDelegation) && CheckUserRow(resourceDelegation))
			{
				CheckDelegationDates(resourceDelegation);
				ValidateDelegationSecurityForRow(resourceDelegation);
				collection.Add(new UserDelegationInfo(resourceDelegation.DELEGATE_UID, resourceDelegation.RES_UID));
			}
		}
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)198, (ProjectEntity)28);
			_context.Dal.Operational.UserDelegation.UpdateUserDelegationViaADONET(ds);
			UserDelegationUpdatePostEventArgs e2 = new UserDelegationUpdatePostEventArgs(collection);
			serverEventManager.UserDelegation.FireChanged(_context, e2);
		}
	}

	public void CreateDelegations(UserDelegationDataSet ds)
	{
		_context.Error.SendTraceTag(897215606u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Calling CreateDelegations.");
		if (!_securityBO.Value.PerformPsiSecurityModeCheck())
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		UserDelegationCreatePreEventArgs e = new UserDelegationCreatePreEventArgs(ds);
		Collection<UserDelegationInfo> collection = new Collection<UserDelegationInfo>();
		serverEventManager.UserDelegation.FireCreating(_context, e);
		if (_context.Error.HasErrors || !ValidateUserDelegationDataset(ds))
		{
			return;
		}
		LoadActiveUsersAndDelegableResources();
		LoadSecurityData();
		foreach (UserDelegationDataSet.ResourceDelegationsRow resourceDelegation in ds.ResourceDelegations)
		{
			if (resourceDelegation.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (resourceDelegation.RowState == DataRowState.Deleted || resourceDelegation.RowState == DataRowState.Modified)
			{
				_context.Error.AddRowErrorTag(897215844u, ULSCat.msoulscat_PS_ProjectResource, resourceDelegation, "", PSErrorID.GeneralInvalidDataRowState);
				continue;
			}
			if (!_context.Dal.Operational.UserDelegation.CheckDuplicateDelegation(resourceDelegation.DELEGATION_UID))
			{
				_context.Error.AddRowErrorTag(897215849u, ULSCat.msoulscat_PS_ProjectResource, resourceDelegation, "", PSErrorID.GeneralDuplicateGUIDSpecified);
			}
			if (resourceDelegation.RES_UID == resourceDelegation.DELEGATE_UID)
			{
				_context.Error.AddRowErrorTag(897215851u, ULSCat.msoulscat_PS_ProjectResource, resourceDelegation, "", PSErrorID.UserDelegationCannotSelfDelegate, resourceDelegation.RES_UID, resourceDelegation.DELEGATE_UID);
			}
			if (CheckDelegateRow(resourceDelegation) && CheckUserRow(resourceDelegation))
			{
				CheckDelegationDates(resourceDelegation);
				ValidateDelegationSecurityForRow(resourceDelegation);
				collection.Add(new UserDelegationInfo(resourceDelegation.DELEGATE_UID, resourceDelegation.RES_UID));
			}
		}
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)198, (ProjectEntity)28);
			_context.Dal.Operational.UserDelegation.UpdateUserDelegationViaADONET(ds);
			UserDelegationCreatePostEventArgs e2 = new UserDelegationCreatePostEventArgs(collection);
			serverEventManager.UserDelegation.FireCreated(_context, e2);
		}
	}

	private bool ValidateDelegation(Guid delegationUid, DateTime requestDate, out Guid resUid, out Guid delegateUid)
	{
		resUid = (delegateUid = Guid.Empty);
		UserDelegationDataSet userDelegationDataSet = _context.Dal.Operational.UserDelegation.ReadDelegation(delegationUid);
		if (userDelegationDataSet.ResourceDelegations == null || userDelegationDataSet.ResourceDelegations.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(897215860u, ULSCat.msoulscat_PS_ProjectResource, "The selected delegation no longer exists.", PSErrorID.GeneralItemDoesNotExist);
			return false;
		}
		resUid = userDelegationDataSet.ResourceDelegations[0].RES_UID;
		delegateUid = userDelegationDataSet.ResourceDelegations[0].DELEGATE_UID;
		if (requestDate.Date < userDelegationDataSet.ResourceDelegations[0].DELEGATION_START.Date || requestDate.Date > userDelegationDataSet.ResourceDelegations[0].DELEGATION_FINISH.Date)
		{
			_context.Error.AddGeneralErrorTag(897216049u, ULSCat.msoulscat_PS_ProjectResource, "The selected delegation has expired.", PSErrorID.UserDelegationExpired, resUid, delegateUid);
			return false;
		}
		LoadActiveUsersAndDelegableResources();
		if (!CheckDelegate(delegateUid))
		{
			return false;
		}
		if (!CheckUser(resUid))
		{
			return false;
		}
		if (!_context.ContextInfo.DelegateGuid.Equals(Guid.Empty) && !_context.ContextInfo.DelegateGuid.Equals(delegateUid))
		{
			_context.Error.AddGeneralErrorTag(897216305u, ULSCat.msoulscat_PS_ProjectResource, "The current user is already acting as delegate.", PSErrorID.UserDelegationCannotDoubleDelegate);
			return false;
		}
		return true;
	}

	private bool ValidateCanSetupDelegate(Guid resUid, Guid delegateUid)
	{
		if (_context.ResId == delegateUid)
		{
			return true;
		}
		if (_context.ContextInfo.UserGuid == resUid)
		{
			return true;
		}
		_context.Error.AddGeneralErrorTag(897216306u, ULSCat.msoulscat_PS_ProjectResource, $"User is not allowed to set up or revoke delegation for the specified delegate. ResUid: {resUid}, DelegateUid: {delegateUid}", PSErrorID.GeneralSecurityAccessDenied, null);
		return false;
	}

	private void ValidateDelegationSecurityForRow(UserDelegationDataSet.ResourceDelegationsRow r)
	{
		if (!ValidateDelegationSecurity(r.RES_UID))
		{
			_context.Error.AddRowErrorTag(897216307u, ULSCat.msoulscat_PS_ProjectResource, r, "", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	private bool ValidateDelegationSecurity(Guid resUid)
	{
		if (resUid == _context.ResId)
		{
			return bCanManageMyDelegations;
		}
		if (bCanManageResourceDelegations)
		{
			return resCurrentUserCanManage.Resources.FindByRES_UID(resUid) != null;
		}
		return false;
	}

	private bool ValidateUserDelegationDataset(UserDelegationDataSet ds)
	{
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(897216308u, ULSCat.msoulscat_PS_ProjectResource, "Invalid parameter UserDelegationDataset is null.", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (ds.ResourceDelegations == null)
		{
			_context.Error.AddGeneralErrorTag(897216309u, ULSCat.msoulscat_PS_ProjectResource, "Invalid parameter UserDelegationDataset.ResourceDelegations is null.", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		try
		{
			ds.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(897216310u, ULSCat.msoulscat_PS_ProjectResource, "UserDelegationDataSet", PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		return true;
	}

	private UserDelegationDataSet DataFilteredBySecurityAccess(UserDelegationDataSet ds)
	{
		for (int num = ds.ResourceDelegations.Count - 1; num >= 0; num--)
		{
			if (!ValidateDelegationSecurity(ds.ResourceDelegations[num].RES_UID))
			{
				ds.ResourceDelegations.RemoveResourceDelegationsRow(ds.ResourceDelegations[num]);
			}
		}
		return ds;
	}

	private void CheckDelegationDates(UserDelegationDataSet.ResourceDelegationsRow r)
	{
		if (r.DELEGATION_FINISH < r.DELEGATION_START || r.DELEGATION_FINISH < PlatformContextUtility.GetTodaysDate(_context) || r.DELEGATION_FINISH < ValidationConst.MinProjectDate || r.DELEGATION_FINISH > ValidationConst.MaxProjectDate || r.DELEGATION_START < ValidationConst.MinProjectDate || r.DELEGATION_START > ValidationConst.MaxProjectDate)
		{
			_context.Error.AddRowErrorTag(897216311u, ULSCat.msoulscat_PS_ProjectResource, r, PSErrorID.UserDelegationInvalidDates);
		}
	}

	private void LoadSecurityData()
	{
		Security security = new Security(_context);
		bCanManageMyDelegations = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageMyDelegations);
		bCanManageResourceDelegations = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageMyResourceDelegations);
		resCurrentUserCanManage = security.GetAllResourcesResCanView(PSSecurityCategoryPermission.ManageResourceDelegations);
	}

	private bool CheckDelegateRow(UserDelegationDataSet.ResourceDelegationsRow delegationrow)
	{
		Guid dELEGATE_UID = delegationrow.DELEGATE_UID;
		PermissionBitmask permissionBitmask = new Security(_context).ReadGrantedGlobalPermissionsForOtherUser_NONCLAIMSCOMPLIANT(dELEGATE_UID);
		if (!permissionBitmask[PSSecurityGlobalPermission.LogOn])
		{
			_context.Error.AddRowErrorTag(897215853u, ULSCat.msoulscat_PS_ProjectResource, delegationrow, "DELEGATE_UID", PSErrorID.UserDelegationDelegateCannotLogon, dELEGATE_UID);
			return false;
		}
		ResourceDataSet.ResourcesRow resourcesRow = activeUsers.Resources.FindByRES_UID(dELEGATE_UID);
		if (resourcesRow == null)
		{
			_context.Error.AddRowErrorTag(897215857u, ULSCat.msoulscat_PS_ProjectResource, delegationrow, "DELEGATE_UID", PSErrorID.UserDelegationDelegateIsInactive, dELEGATE_UID);
			return false;
		}
		resourcesRow = delegableUsers.Resources.FindByRES_UID(dELEGATE_UID);
		if (resourcesRow == null)
		{
			_context.Error.AddRowErrorTag(897215859u, ULSCat.msoulscat_PS_ProjectResource, delegationrow, "DELEGATE_UID", PSErrorID.UserDelegationInvalidDelegate, dELEGATE_UID);
			return false;
		}
		return true;
	}

	private bool CheckUserRow(UserDelegationDataSet.ResourceDelegationsRow delegationrow)
	{
		Guid rES_UID = delegationrow.RES_UID;
		PermissionBitmask permissionBitmask = new Security(_context).ReadGrantedGlobalPermissionsForOtherUser_NONCLAIMSCOMPLIANT(rES_UID);
		if (!permissionBitmask[PSSecurityGlobalPermission.LogOn])
		{
			_context.Error.AddRowErrorTag(897215590u, ULSCat.msoulscat_PS_ProjectResource, delegationrow, "RES_UID", PSErrorID.UserDelegationUserCannotLogon, rES_UID);
			return false;
		}
		ResourceDataSet.ResourcesRow resourcesRow = activeUsers.Resources.FindByRES_UID(rES_UID);
		if (resourcesRow == null)
		{
			_context.Error.AddRowErrorTag(897215604u, ULSCat.msoulscat_PS_ProjectResource, delegationrow, "RES_UID", PSErrorID.UserDelegationUserIsInactive, rES_UID);
			return false;
		}
		return true;
	}

	private bool CheckDelegate(Guid delegateUid)
	{
		PermissionBitmask permissionBitmask = new Security(_context).ReadGrantedGlobalPermissionsForOtherUser_NONCLAIMSCOMPLIANT(delegateUid);
		if (!permissionBitmask[PSSecurityGlobalPermission.LogOn])
		{
			_context.Error.AddGeneralErrorTag(897216050u, ULSCat.msoulscat_PS_ProjectResource, "The selected delegate cannot logon.", PSErrorID.UserDelegationDelegateCannotLogon, delegateUid);
			return false;
		}
		ResourceDataSet.ResourcesRow resourcesRow = activeUsers.Resources.FindByRES_UID(delegateUid);
		if (resourcesRow == null)
		{
			_context.Error.AddGeneralErrorTag(897216111u, ULSCat.msoulscat_PS_ProjectResource, "The selected delegate is not active.", PSErrorID.UserDelegationDelegateIsInactive, delegateUid);
			return false;
		}
		resourcesRow = delegableUsers.Resources.FindByRES_UID(delegateUid);
		if (resourcesRow == null)
		{
			_context.Error.AddGeneralErrorTag(897216117u, ULSCat.msoulscat_PS_ProjectResource, "The selected delegate cannot act as a delegate.", PSErrorID.UserDelegationInvalidDelegate, delegateUid);
			return false;
		}
		return true;
	}

	private bool CheckUser(Guid userUid)
	{
		PermissionBitmask permissionBitmask = new Security(_context).ReadGrantedGlobalPermissionsForOtherUser_NONCLAIMSCOMPLIANT(userUid);
		if (!permissionBitmask[PSSecurityGlobalPermission.LogOn])
		{
			_context.Error.AddGeneralErrorTag(913667688u, ULSCat.msoulscat_PS_ProjectResource, "The selected delegate cannot logon.", PSErrorID.UserDelegationUserCannotLogon, userUid);
			return false;
		}
		ResourceDataSet.ResourcesRow resourcesRow = activeUsers.Resources.FindByRES_UID(userUid);
		if (resourcesRow == null)
		{
			_context.Error.AddGeneralErrorTag(913667690u, ULSCat.msoulscat_PS_ProjectResource, "The selected user is inactive.", PSErrorID.UserDelegationUserIsInactive, userUid);
			return false;
		}
		return true;
	}

	private void LoadActiveUsersAndDelegableResources()
	{
		activeUsers = _context.Dal.Operational.Resource.ReadUserListActive();
		delegableUsers = _context.Dal.Operational.UserDelegation.ReadAvailableDelegates_NONCLAIMSCOMPLIANT();
	}
}
