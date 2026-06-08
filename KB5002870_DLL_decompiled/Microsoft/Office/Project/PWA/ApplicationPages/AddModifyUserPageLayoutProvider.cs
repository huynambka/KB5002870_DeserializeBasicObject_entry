using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AddModifyUserPageLayoutProvider
{
	private Resource.Type _resType;

	private bool _manageUsers;

	private bool _isNew;

	private bool _isBulkEdit;

	private bool _hasMUG;

	private bool _sharePointSecurityMode;

	private bool _hasModifyResource;

	private bool _canLogon;

	private bool _hasNonDefaultCustomFields;

	private bool _exchangeOofEnabled;

	private bool _isResReqEngagementsFlightEnabled;

	private int _workResCount;

	private int _materialResCount;

	private int _costResCount;

	private int _budgetResCount;

	private int _genericResCount;

	private Dictionary<AddModifyUserPage.PageSections, bool> sections = new Dictionary<AddModifyUserPage.PageSections, bool>();

	private Dictionary<AddModifyUserPage.PageControls, bool> controls = new Dictionary<AddModifyUserPage.PageControls, bool>();

	public Resource.Type ResType
	{
		get
		{
			return _resType;
		}
		set
		{
			_resType = value;
		}
	}

	public bool ManageUsers
	{
		get
		{
			return _manageUsers;
		}
		set
		{
			_manageUsers = value;
		}
	}

	public bool IsNew
	{
		get
		{
			return _isNew;
		}
		set
		{
			_isNew = value;
		}
	}

	public bool IsBulkEdit
	{
		get
		{
			return _isBulkEdit;
		}
		set
		{
			_isBulkEdit = value;
		}
	}

	public bool HasMUG
	{
		get
		{
			return _hasMUG;
		}
		set
		{
			_hasMUG = value;
		}
	}

	public bool SharePointSecurityMode
	{
		get
		{
			return _sharePointSecurityMode;
		}
		set
		{
			_sharePointSecurityMode = value;
		}
	}

	public bool HasModifyResource
	{
		get
		{
			return _hasModifyResource;
		}
		set
		{
			_hasModifyResource = value;
		}
	}

	public bool CanLogon
	{
		get
		{
			return _canLogon;
		}
		set
		{
			_canLogon = value;
		}
	}

	public bool HasNonDefaultCustomFields
	{
		get
		{
			return _hasNonDefaultCustomFields;
		}
		set
		{
			_hasNonDefaultCustomFields = value;
		}
	}

	public bool ExchangeOofEnabled
	{
		get
		{
			return _exchangeOofEnabled;
		}
		set
		{
			_exchangeOofEnabled = value;
		}
	}

	public bool ResReqEngagementsEnabled
	{
		get
		{
			return _isResReqEngagementsFlightEnabled;
		}
		set
		{
			_isResReqEngagementsFlightEnabled = value;
		}
	}

	public int WorkResCount
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			_workResCount = value;
		}
	}

	public int MaterialResCount
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			_materialResCount = value;
		}
	}

	public int CostResCount
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			_costResCount = value;
		}
	}

	public int BudgetResCount
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			_budgetResCount = value;
		}
	}

	public int GenericResCount
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			_genericResCount = value;
		}
	}

	public Dictionary<AddModifyUserPage.PageSections, bool> Sections => sections;

	public Dictionary<AddModifyUserPage.PageControls, bool> Controls => controls;

	public void InitializeSingleEdit(Resource.Type resType, bool isNew, bool hasMUG, bool hasModifyResource, bool canLogOn, bool manageUsers, bool sharePointSecurityMode, bool exchangeOofEnabled, bool enableResReqEngagements)
	{
		_resType = resType;
		_isNew = isNew;
		_hasMUG = hasMUG;
		_hasModifyResource = hasModifyResource;
		_canLogon = canLogOn;
		_manageUsers = manageUsers;
		_sharePointSecurityMode = sharePointSecurityMode;
		_isBulkEdit = false;
		_workResCount = (_materialResCount = (_costResCount = (_budgetResCount = (_genericResCount = 0))));
		_exchangeOofEnabled = exchangeOofEnabled;
		_isResReqEngagementsFlightEnabled = enableResReqEngagements;
		SetLayout();
	}

	public void InitializeBulkEdit(bool hasMUG, bool hasModifyResource, bool sharePointSecurityMode, int workResCount, int materialResCount, int costResCount, int budgetResCount, int genericResCount, bool enableResReqEngagements)
	{
		_resType = Resource.Type.CAN_LOG_IN_MAXIMUM;
		_manageUsers = false;
		_hasMUG = hasMUG;
		_hasModifyResource = hasModifyResource;
		_sharePointSecurityMode = sharePointSecurityMode;
		_canLogon = false;
		_exchangeOofEnabled = false;
		_isBulkEdit = true;
		_isNew = false;
		_workResCount = workResCount;
		_materialResCount = materialResCount;
		_costResCount = costResCount;
		_budgetResCount = budgetResCount;
		_genericResCount = genericResCount;
		_isResReqEngagementsFlightEnabled = enableResReqEngagements;
		SetLayout();
	}

	public void SetLayout()
	{
		SetSectionsLayout();
		SetControlsLayout();
	}

	private void SetSectionsLayout()
	{
		sections.Clear();
		sections.Add(AddModifyUserPage.PageSections.idFormSectionResType, !_isBulkEdit && !_manageUsers && (_hasMUG || _hasModifyResource));
		sections.Add(AddModifyUserPage.PageSections.idFormSectionIdentification, !_isBulkEdit && (_hasMUG || _hasModifyResource));
		sections.Add(AddModifyUserPage.PageSections.idFormSectionUserAuth, !_isBulkEdit && _hasMUG);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionAssnAttributes, !_isBulkEdit && _hasModifyResource);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionExchangeIntegration, !_isBulkEdit && (_canLogon || _isNew) && _hasMUG && _exchangeOofEnabled);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionDepartments, _isBulkEdit || _hasMUG || _hasModifyResource);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionResCfs, _hasModifyResource && _hasNonDefaultCustomFields);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionSecurityGroups, !_isBulkEdit && _hasMUG && !_sharePointSecurityMode);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionSecurityCats, !_isBulkEdit && _hasMUG && !_sharePointSecurityMode);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionGlobalPerms, !_isBulkEdit && _hasMUG && !_sharePointSecurityMode);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionGroupFields, !_isBulkEdit && _hasModifyResource);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionTeamDetails, !_isBulkEdit && _hasModifyResource && ResTypeHelper.GetCoreResType(_resType) != CoreResType.cost);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionSystemID, !_isBulkEdit && _hasModifyResource);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionBulkEditAdminFields, _isBulkEdit && _budgetResCount == 0 && _costResCount == 0 && _genericResCount == 0);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionBulkEditResourceRequiresEngagements, _isBulkEdit && ResReqEngagementsEnabled && _budgetResCount == 0 && _costResCount == 0 && _materialResCount == 0);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionBulkEditBuiltInCF, _isBulkEdit);
		sections.Add(AddModifyUserPage.PageSections.idFormSectionResourcesSelected, _isBulkEdit);
	}

	private void SetControlsLayout()
	{
		controls.Clear();
		controls.Add(AddModifyUserPage.PageControls.idNoPermissions, !_hasMUG && !_hasModifyResource);
		controls.Add(AddModifyUserPage.PageControls.idResType, _isNew);
		controls.Add(AddModifyUserPage.PageControls.idBudget, _isNew);
		controls.Add(AddModifyUserPage.PageControls.idGeneric, _isNew);
		controls.Add(AddModifyUserPage.PageControls.idCanBeAssigned, _manageUsers && _hasMUG && _resType <= Resource.Type.INACTIVATED_OFFSET);
		bool flag = !_manageUsers && _hasMUG;
		bool canLogon = _canLogon;
		controls.Add(AddModifyUserPage.PageControls.idCanLogon, flag && !canLogon);
		controls.Add(AddModifyUserPage.PageControls.idEmail, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work);
		controls.Add(AddModifyUserPage.PageControls.idMaterialLabel, ResTypeHelper.GetCoreResType(_resType) == CoreResType.material);
		controls.Add(AddModifyUserPage.PageControls.idResInfo, _hasModifyResource);
		controls.Add(AddModifyUserPage.PageControls.idActive, !_isNew);
		controls.Add(AddModifyUserPage.PageControls.idUserAuthInfo, _hasMUG);
		controls.Add(AddModifyUserPage.PageControls.idResourceReqEngagements, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idAssnInfo, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idBookingType, value: true);
		controls.Add(AddModifyUserPage.PageControls.idTimeSheetManager, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work && !ResTypeHelper.IsBudgetType(_resType) && !ResTypeHelper.IsGenericType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idAssignmentOwner, (ResTypeHelper.GetCoreResType(_resType) == CoreResType.work || ResTypeHelper.GetCoreResType(_resType) == CoreResType.material) && !ResTypeHelper.IsBudgetType(_resType) && !ResTypeHelper.IsGenericType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idAvailability, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idStandardRate, (ResTypeHelper.GetCoreResType(_resType) == CoreResType.work || ResTypeHelper.GetCoreResType(_resType) == CoreResType.material) && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idOvertimeRate, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idMaxUnits, ResTypeHelper.GetCoreResType(_resType) == CoreResType.work && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idCostPerUse, (ResTypeHelper.GetCoreResType(_resType) == CoreResType.work || ResTypeHelper.GetCoreResType(_resType) == CoreResType.material) && !ResTypeHelper.IsBudgetType(_resType));
		controls.Add(AddModifyUserPage.PageControls.idADInfo, _hasMUG);
		controls.Add(AddModifyUserPage.PageControls.idBETimeSheetManager, _workResCount > 0 && _materialResCount == 0 && _budgetResCount == 0 && _costResCount == 0 && _genericResCount == 0);
		controls.Add(AddModifyUserPage.PageControls.idBEAssignmentOwner, _workResCount + _materialResCount > 0 && _budgetResCount == 0 && _costResCount == 0 && _genericResCount == 0);
		controls.Add(AddModifyUserPage.PageControls.idExchangeOofSyncEnabled, _exchangeOofEnabled);
	}
}
