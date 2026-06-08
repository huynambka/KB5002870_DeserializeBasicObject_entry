using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AddModifyUserPage : PJWebPage
{
	protected enum ReturnLocation
	{
		Undefined = -1,
		Admin,
		ResourceCenter,
		ResPlans,
		EffectiveRights
	}

	public enum PageSections
	{
		idFormSectionResType,
		idFormSectionIdentification,
		idFormSectionUserAuth,
		idFormSectionAssnAttributes,
		idFormSectionExchangeIntegration,
		idFormSectionDepartments,
		idFormSectionResCfs,
		idFormSectionSecurityGroups,
		idFormSectionSecurityCats,
		idFormSectionGlobalPerms,
		idFormSectionGroupFields,
		idFormSectionTeamDetails,
		idFormSectionSystemID,
		idFormSectionBulkEditAdminFields,
		idFormSectionBulkEditBuiltInCF,
		idFormSectionResourcesSelected,
		idFormSectionBulkEditResourceRequiresEngagements
	}

	public enum PageControls
	{
		idNoPermissions,
		idResType,
		idBudget,
		idGeneric,
		idCanBeAssigned,
		idCanLogon,
		idEmail,
		idMaterialLabel,
		idResInfo,
		idActive,
		idUserAuthInfo,
		idAssnInfo,
		idBookingType,
		idTimeSheetManager,
		idAssignmentOwner,
		idAvailability,
		idStandardRate,
		idOvertimeRate,
		idMaxUnits,
		idCostPerUse,
		idADInfo,
		idBETimeSheetManager,
		idBEAssignmentOwner,
		idExchangeOofSyncEnabled,
		idResourceReqEngagements
	}

	protected internal const string ALLOW = "ALLOW";

	protected internal const string DENY = "DENY";

	protected internal const string ENABLED = "ENABLED";

	protected internal const string PARENT_NAME = "PARENT_NAME";

	protected internal const string RESOURCE_DEPARTMENTS_ID = "ResourceDepartments";

	protected Guid _resUid;

	protected string _RESOURCE_UIDS = "";

	protected string _checkOutList = "";

	protected ResourceDataSet _resource;

	protected ResourceAuthorizationDataSet _user;

	protected ReturnLocation _returnLocation = ReturnLocation.Undefined;

	protected Guid _resPlanProjUid;

	protected bool _isActive;

	protected bool _canLevel;

	protected bool _canBeAssigned;

	protected bool _canBeAssignedIsEnabled;

	protected string _hireDate;

	protected string _terminationDate;

	protected string _createdDate;

	protected string _updatedDate;

	protected string _timesheetManagerName;

	protected string _assignmentOwnerName;

	protected string _checkedOutBy;

	protected string _checkedOutDate;

	internal CustomFieldUtil.CFInfo _cfs;

	protected bool _multiplePageLoads;

	protected string _SAVE_BUTTON_LBL;

	protected string _CANCEL_BUTTON_LBL;

	protected string _CANCEL_REM_BUTTON_LBL;

	protected int _orgOrdinal;

	protected char _listSeperator;

	private bool _ResourceDeleted;

	protected string _resourcePrincipalName;

	protected string _stdRate;

	protected string _ovtRate;

	protected string _maxUnits;

	protected string _costPerUse;

	protected TextConverter textConv;

	protected Guid _effectiveRightsResUid;

	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionResType;

	protected InputFormSection idFormSectionIdentification;

	protected InputFormSection idFormSectionBulkEditAdminFields;

	protected InputFormSection idFormSectionBulkEditBuiltInCF;

	protected InputFormSection idFormSectionUserAuth;

	protected InputFormSection idFormSectionTeamDetails;

	protected InputFormSection idFormSectionAssnAttributes;

	protected InputFormSection idFormSectionGroupFields;

	protected InputFormSection idFormSectionResCfs;

	protected InputFormSection idFormSectionSecurityGroups;

	protected InputFormSection idFormSectionSecurityCats;

	protected InputFormSection idFormSectionGlobalPerms;

	protected InputFormSection idFormSectionSystemID;

	protected InputFormSection idFormSectionResourcesSelected;

	protected InputFormSection idFormSectionExchangeIntegration;

	protected InputFormSection idFormSectionBulkEditResourceRequiresEngagements;

	protected XmlGrid idGrdCatPerms;

	protected XmlGrid idGrdGlobalPerms;

	protected DropDownList idDdlCatTemplates;

	protected DropDownList idDdlGlobalTemplates;

	protected ItemSwapper idSwpGroups;

	protected ItemSwapper idSwpCategories;

	protected ClientPeoplePicker idWindowsAcct;

	protected DropDownList idBaseCalendar;

	protected HtmlGenericControl idTSMgrAssignOwnerDiv;

	protected HtmlGenericControl idResReqEngagementsDiv;

	protected HtmlGenericControl idBEBuiltInCFDiv;

	protected HtmlGenericControl idRbsDiv;

	protected HtmlGenericControl idDepartmentsDiv;

	protected HtmlGenericControl idTeamMembershipDiv;

	protected HtmlGenericControl idCostTypeDiv;

	protected HtmlGenericControl idCustomFieldsFieldsDiv;

	protected HtmlGenericControl idBEResourcesSelectedDiv;

	protected Label idMaxUnitsDisabledLbl;

	protected HtmlInputHidden idXmlResource;

	protected HtmlInputHidden idXmlCategoryPermissions;

	protected HtmlInputHidden idXmlGlobalPermissions;

	protected AddModifyUserPageLayoutProvider pageLayoutProvider = new AddModifyUserPageLayoutProvider();

	protected ResourceDataSet.ResourcesRow resourceInfo;

	protected ResourceAuthorizationDataSet.ResourcesRow userInfo;

	protected override string AccessDeniedErrorMessage
	{
		get
		{
			if (_ResourceDeleted)
			{
				return PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_RES_DELETED_TXT");
			}
			return base.AccessDeniedErrorMessage;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddModifyUser;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.AddModifyUser;

	protected int NumCFs
	{
		get
		{
			if (_cfs != null)
			{
				return _cfs.CustomFieldCount;
			}
			return 0;
		}
	}

	internal CustomFieldUtil.CFInfo CustomFieldsInfo
	{
		get
		{
			try
			{
				if (_cfs == null)
				{
					SecurityObjectFacDataSet perms = null;
					Guid? objUid = _resUid;
					if (pageLayoutProvider.IsBulkEdit || pageLayoutProvider.IsNew)
					{
						objUid = null;
					}
					_cfs = (pageLayoutProvider.IsBulkEdit ? new CustomFieldUtil.CFInfo(perms, _RESOURCE_UIDS.Split(',')) : new CustomFieldUtil.CFInfo(perms, objUid));
				}
			}
			catch (Exception ex)
			{
				PJUtility.SendTraceTag(2453922u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.High, "AddModifyUser CustomFieldsInfo _RESOURCE_UIDS: {0} Exception {1}", _RESOURCE_UIDS, ex);
				throw;
			}
			return _cfs;
		}
	}

	private XmlGridStructure CatPermsGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			XmlGridTextColumn value = new XmlGridTextColumn("WSEC_FEA_ACT_NAME", GetLocalizedString("ADMIN_GROUPS_NAME_LBL"), "WSEC_FEA_ACT_NAME", editable: false, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("ALLOW", PJUtility.GetLocalizedString("ADMIN_GROUPS_ALLOW_LBL"), "ALLOW", editable: true, base.PjContext);
			xmlGridCheckboxColumn.SuperEditable = true;
			XmlGridCheckboxColumn xmlGridCheckboxColumn2 = new XmlGridCheckboxColumn("DENY", PJUtility.GetLocalizedString("ADMIN_GROUPS_DENY_LBL"), "DENY", editable: true, base.PjContext);
			xmlGridCheckboxColumn2.SuperEditable = true;
			XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("ENABLED", "", "ENABLED", base.PjContext);
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridCheckboxColumn.EnableGroupCheckbox = true;
			xmlGridCheckboxColumn2.EnableGroupCheckbox = true;
			xmlGridStructure.KeyColumn = "WSEC_FEA_ACT_UID";
			xmlGridStructure.Columns.Add(xmlGridImageColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn2);
			xmlGridStructure.ClientValidation = false;
			xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = false;
			xmlGridStructure.AllowRowDelete = false;
			xmlGridStructure.GroupDisplayColumn = "WSEC_FEA_ACT_NAME";
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	private XmlGridStructure GlobalPermsGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			XmlGridTextColumn value = new XmlGridTextColumn("WSEC_FEA_ACT_NAME", GetLocalizedString("ADMIN_GROUPS_NAME_LBL"), "WSEC_FEA_ACT_NAME", editable: false, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("ALLOW", PJUtility.GetLocalizedString("ADMIN_GROUPS_ALLOW_LBL"), "ALLOW", editable: true, base.PjContext);
			xmlGridCheckboxColumn.SuperEditable = true;
			xmlGridCheckboxColumn.Tooltip = PJUtility.GetLocalizedString("ADMIN_GROUPS_ALLOW_LBL");
			XmlGridCheckboxColumn xmlGridCheckboxColumn2 = new XmlGridCheckboxColumn("DENY", PJUtility.GetLocalizedString("ADMIN_GROUPS_DENY_LBL"), "DENY", editable: true, base.PjContext);
			xmlGridCheckboxColumn2.SuperEditable = true;
			xmlGridCheckboxColumn2.Tooltip = PJUtility.GetLocalizedString("ADMIN_GROUPS_DENY_LBL");
			XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("ENABLED", "", "ENABLED", base.PjContext);
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridCheckboxColumn.EnableGroupCheckbox = true;
			xmlGridCheckboxColumn2.EnableGroupCheckbox = true;
			xmlGridStructure.KeyColumn = "WSEC_FEA_ACT_UID";
			xmlGridStructure.Columns.Add(xmlGridImageColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn2);
			xmlGridStructure.ClientValidation = false;
			xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = false;
			xmlGridStructure.AllowRowDelete = false;
			xmlGridStructure.GroupDisplayColumn = "WSEC_FEA_ACT_NAME";
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	protected string ResourceXml
	{
		get
		{
			if (!pageLayoutProvider.HasModifyResource)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_resource.Resources.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected ResourceDataSet.ResourcesRow ResourceInfo
	{
		get
		{
			if (resourceInfo == null)
			{
				resourceInfo = _resource.Resources.FindByRES_UID(_resUid);
			}
			return resourceInfo;
		}
	}

	protected ResourceAuthorizationDataSet.ResourcesRow UserInfo
	{
		get
		{
			if (userInfo == null && _user != null)
			{
				userInfo = _user.Resources.FindByRES_UID(_resUid);
			}
			return userInfo;
		}
	}

	protected string GlobalPermissionXml
	{
		get
		{
			if (!pageLayoutProvider.HasMUG || pageLayoutProvider.SharePointSecurityMode)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_user.GlobalPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string PermissionXml
	{
		get
		{
			if (!pageLayoutProvider.HasMUG || pageLayoutProvider.SharePointSecurityMode)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_user.CategoryPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string ResCustomFieldsXml
	{
		get
		{
			if (!pageLayoutProvider.HasModifyResource)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_resource.ResourceCustomFields.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string ResRatesXml
	{
		get
		{
			if (!pageLayoutProvider.HasModifyResource)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_resource.ResourceRates.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string ResAvailXml
	{
		get
		{
			if (!pageLayoutProvider.HasModifyResource)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_resource.ResourceAvailabilities.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected bool HasAvailabilityContour => AddModifyUserPageCallBack.HasAvailabilityContour(_resource.ResourceAvailabilities);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool CheckPagePermission()
	{
		if (!base.CheckPagePermission())
		{
			return false;
		}
		GetFormData();
		pageLayoutProvider.HasMUG = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageUsersAndGroups];
		pageLayoutProvider.SharePointSecurityMode = base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint;
		_ResourceDeleted = false;
		if (pageLayoutProvider.HasMUG)
		{
			if (!pageLayoutProvider.IsBulkEdit)
			{
				if (pageLayoutProvider.IsNew)
				{
					pageLayoutProvider.HasModifyResource = true;
				}
				else
				{
					_resource = base.PjContext.PSI.ResourceWebService.ReadResource(_resUid);
					if (_resource.Resources.Count > 0)
					{
						pageLayoutProvider.HasModifyResource = true;
					}
					else
					{
						_ResourceDeleted = true;
					}
				}
			}
			else
			{
				pageLayoutProvider.HasModifyResource = true;
			}
		}
		else if (!pageLayoutProvider.IsBulkEdit)
		{
			if (pageLayoutProvider.IsNew)
			{
				pageLayoutProvider.HasModifyResource = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.NewResource];
			}
			else
			{
				_resource = base.PjContext.PSI.ResourceWebService.ReadResource(_resUid);
				if (_resource.Resources.Count > 0)
				{
					PermissionBitmask resourcePermissions = base.PjContext.Security.GetResourcePermissions(_resUid);
					if (resourcePermissions[PSSecurityCategoryPermission.EditEnterpriseResourceData] && resourcePermissions[PSSecurityCategoryPermission.ViewEnterpriseResourceData])
					{
						pageLayoutProvider.HasModifyResource = true;
					}
				}
				else
				{
					_ResourceDeleted = true;
				}
			}
		}
		else
		{
			base.PjContext.TryPSITag(914625u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				Guid[] arrayGuids = psi.PWAWebService.SecurityFilterUserObjectListPermission(PSSecurityCategoryPermission.EditEnterpriseResourceData, PSSecurityObjectType.Resource, PSDBUtility.CommaDelimitedStringToGuidArray(_RESOURCE_UIDS));
				_RESOURCE_UIDS = PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids);
			}, delegate
			{
				_RESOURCE_UIDS = string.Empty;
			}, () => false);
			pageLayoutProvider.HasModifyResource = !string.IsNullOrWhiteSpace(_RESOURCE_UIDS);
		}
		if (_returnLocation == ReturnLocation.Undefined)
		{
			_returnLocation = ((!pageLayoutProvider.HasMUG || pageLayoutProvider.SharePointSecurityMode) ? ReturnLocation.ResourceCenter : ReturnLocation.Admin);
		}
		pageLayoutProvider.ManageUsers = _returnLocation == ReturnLocation.Admin;
		if (!pageLayoutProvider.HasModifyResource)
		{
			return pageLayoutProvider.HasMUG;
		}
		return true;
	}

	protected void GetFormData()
	{
		if (base.PjContext.Request["IS_BULK_EDIT"] != null)
		{
			pageLayoutProvider.IsBulkEdit = bool.TryParse(base.PjContext.Request["IS_BULK_EDIT"], out var result) && result;
		}
		else
		{
			pageLayoutProvider.IsBulkEdit = false;
		}
		string text = base.PjContext.Request["RESOURCE_UIDS"];
		pageLayoutProvider.IsNew = text == null;
		_RESOURCE_UIDS = "";
		try
		{
			if (!pageLayoutProvider.IsNew)
			{
				if (!pageLayoutProvider.IsBulkEdit)
				{
					if (text.IndexOf(',') == -1)
					{
						_RESOURCE_UIDS = "";
						_resUid = new Guid(text);
					}
					else
					{
						_RESOURCE_UIDS = text.Substring(text.IndexOf(',') + 1, text.Length - text.IndexOf(',') - 1);
						_resUid = new Guid(text.Substring(0, text.Length - _RESOURCE_UIDS.Length - 1));
					}
				}
				else
				{
					_RESOURCE_UIDS = text;
				}
			}
		}
		catch (FormatException)
		{
			pageLayoutProvider.IsNew = true;
			_RESOURCE_UIDS = "";
		}
		string text2 = base.PjContext.Request["returnLocation"];
		short result2 = 1;
		if (!string.IsNullOrEmpty(text2) && short.TryParse(text2, out result2))
		{
			if (pageLayoutProvider.SharePointSecurityMode && result2 == 0)
			{
				result2 = 1;
			}
			_returnLocation = (ReturnLocation)result2;
			if (_returnLocation.Equals(ReturnLocation.ResPlans))
			{
				_resPlanProjUid = new Guid(base.PjContext.Request["projUid"]);
			}
			else if (_returnLocation.Equals(ReturnLocation.EffectiveRights))
			{
				Guid.TryParse(base.PjContext.Request["returnResUid"], out _effectiveRightsResUid);
			}
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		try
		{
			InitGlobals();
			InitControls();
			AddClientIdReferences();
			ScriptLink.RegisterOnDemand((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false);
			CollapseSections();
		}
		catch (SoapException e2)
		{
			PSClientError err = new PSClientError(e2);
			AddPageError(err);
		}
		AuditLogger.LogAudit(base.PjContext, base.PjContext.ContextInfo, (SharePointAuditOperation)226, (ProjectEntity)17, (ProjectAction)1);
		LogUserEngagement("AddModifyUser");
	}

	protected void InitGlobals()
	{
		textConv = new TextConverter(base.PjContext);
		_multiplePageLoads = false;
		_CANCEL_REM_BUTTON_LBL = string.Empty;
		_listSeperator = base.PjContext.PSI.AdminWebService.ReadServerListSeparator();
		WebAdminDataSet.WebAdminDataTable webAdmin = base.PjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
		if (webAdmin == null)
		{
			pageLayoutProvider.ExchangeOofEnabled = false;
		}
		else
		{
			pageLayoutProvider.ExchangeOofEnabled = !webAdmin[0].IsWADMIN_EXCHANGE_OOF_INTEGRATION_ENABLEDNull() && webAdmin[0].WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED;
		}
		pageLayoutProvider.ResReqEngagementsEnabled = base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
		if (!pageLayoutProvider.IsNew)
		{
			if (!pageLayoutProvider.IsBulkEdit)
			{
				_checkOutList = "<guid>{" + _resUid.ToString() + "}</guid>";
				if (string.IsNullOrEmpty(_RESOURCE_UIDS))
				{
					_multiplePageLoads = false;
					LoadRegularResButtonInfo();
				}
				else
				{
					_multiplePageLoads = true;
					LoadMultipleResButtonInfo();
				}
			}
			else
			{
				_multiplePageLoads = false;
				LoadRegularResButtonInfo();
				string[] array = _RESOURCE_UIDS.Split(',');
				foreach (string text in array)
				{
					_checkOutList = _checkOutList + "<guid>{" + text + "}</guid>";
				}
			}
		}
		else
		{
			_multiplePageLoads = false;
			LoadRegularResButtonInfo();
			_checkOutList = "";
		}
		if (pageLayoutProvider.IsBulkEdit)
		{
			pageLayoutProvider.WorkResCount = GetIntFromForm("WORK_RES_COUNT");
			pageLayoutProvider.MaterialResCount = GetIntFromForm("MATERIAL_RES_COUNT");
			pageLayoutProvider.CostResCount = GetIntFromForm("COST_RES_COUNT");
			pageLayoutProvider.BudgetResCount = GetIntFromForm("BUDGET_RES_COUNT");
			pageLayoutProvider.GenericResCount = GetIntFromForm("GENERIC_RES_COUNT");
		}
		if (pageLayoutProvider.IsNew || pageLayoutProvider.IsBulkEdit)
		{
			_resUid = PSUtility.NewSequentialUid();
			if (pageLayoutProvider.HasModifyResource)
			{
				_resource = new ResourceDataSet();
				ResourceDataSet.ResourcesRow resourcesRow = _resource.Resources.NewResourcesRow();
				resourcesRow.RES_UID = _resUid;
				resourcesRow.RES_NAME = "";
				resourcesRow.WRES_EMAIL = "";
				resourcesRow.RES_ACCRUE_AT = 3;
				resourcesRow.RES_TYPE = 2;
				resourcesRow.RES_CAN_LEVEL = true;
				resourcesRow.RES_REQUIRES_ENGAGEMENTS = false;
				_resource.Resources.Rows.Add(resourcesRow);
				BindResource();
			}
			if (pageLayoutProvider.HasMUG)
			{
				_user = new ResourceAuthorizationDataSet();
				ResourceAuthorizationDataSet.ResourcesRow resourcesRow2 = _user.Resources.NewResourcesRow();
				resourcesRow2.RES_UID = _resUid;
				resourcesRow2.RES_IS_WINDOWS_USER = true;
				_user.Resources.Rows.Add(resourcesRow2);
				DataRow dataRow = _user.GroupMemberships.NewRow();
				dataRow["RES_UID"] = _resUid;
				dataRow["WSEC_GRP_UID"] = PSSecurityGroup.TeamMembers;
				_user.GroupMemberships.Rows.Add(dataRow);
				BindUser();
			}
			return;
		}
		if (pageLayoutProvider.HasModifyResource)
		{
			int num = _resource.Resources[0].RES_TYPE % 100;
			if (num != 1 && num != 2)
			{
				pageLayoutProvider.HasMUG = false;
			}
			if (_resource.Resources.Rows.Count == 0)
			{
				ExitPage();
			}
			else
			{
				BindResource();
			}
		}
		if (pageLayoutProvider.HasMUG)
		{
			_user = base.PjContext.PSI.ResourceWebService.ReadResourceAuthorization(_resUid);
			if (_user.Resources.Rows.Count == 0)
			{
				ExitPage();
			}
			else
			{
				BindUser();
			}
		}
	}

	private int GetIntFromForm(string name)
	{
		if (!int.TryParse(((Control)(object)this).Context.Request[name], out var result))
		{
			return -1;
		}
		return result;
	}

	protected void LoadRegularResButtonInfo()
	{
		_SAVE_BUTTON_LBL = GetLocalizedString("ADMIN_ADDMODIFYUSER_SAVE_LBL");
		_CANCEL_BUTTON_LBL = GetLocalizedString("ADMIN_ADDMODIFYUSER_CANCEL_LBL");
		_CANCEL_REM_BUTTON_LBL = GetLocalizedString("ADMIN_ADDMODIFYUSER_CANCEL_REMAINING_LBL");
	}

	protected void LoadMultipleResButtonInfo()
	{
		_SAVE_BUTTON_LBL = GetLocalizedString("ADMIN_ADDMODIFYUSER_SAVE_AND_NEXT_LBL");
		_CANCEL_BUTTON_LBL = GetLocalizedString("ADMIN_ADDMODIFYUSER_CANCEL_AND_NEXT_LBL");
		_CANCEL_REM_BUTTON_LBL = GetLocalizedString("ADMIN_ADDMODIFYUSER_CANCEL_REMAINING_LBL");
	}

	protected void BindUser()
	{
		ResourceAuthorizationDataSet.ResourcesRow resourcesRow = _user.Resources[0];
		if (resourcesRow.IsWRES_ACCOUNTNull())
		{
			resourcesRow.WRES_ACCOUNT = string.Empty;
		}
		pageLayoutProvider.CanLogon = (!resourcesRow.IsWRES_ACCOUNTNull() && !string.IsNullOrEmpty(resourcesRow.WRES_ACCOUNT)) || _resource.Resources[0].RES_TYPE == 1;
	}

	protected void BindResource()
	{
		ResourceDataSet.ResourcesRow row = _resource.Resources[0];
		_canLevel = row.RES_CAN_LEVEL;
		if (row.IsWRES_EMAILNull())
		{
			row.WRES_EMAIL = string.Empty;
		}
		if (row.IsRES_CODENull())
		{
			row.RES_CODE = string.Empty;
		}
		if (row.IsRES_GROUPNull())
		{
			row.RES_GROUP = string.Empty;
		}
		if (row.IsRES_BOOKING_TYPENull())
		{
			row.RES_BOOKING_TYPE = 0;
		}
		if (row.IsRES_INITIALSNull())
		{
			row.RES_INITIALS = string.Empty;
		}
		if (row.IsRES_MATERIAL_LABELNull())
		{
			row.RES_MATERIAL_LABEL = string.Empty;
		}
		if (row.IsRES_PHONETICSNull())
		{
			row.RES_PHONETICS = string.Empty;
		}
		if (row.IsRES_HYPERLINK_FRIENDLY_NAMENull())
		{
			row.RES_HYPERLINK_FRIENDLY_NAME = string.Empty;
		}
		if (row.IsRES_HYPERLINK_ADDRESSNull())
		{
			row.RES_HYPERLINK_ADDRESS = string.Empty;
		}
		if (row.IsRES_EXTERNAL_IDNull())
		{
			row.RES_EXTERNAL_ID = string.Empty;
		}
		if (!row.IsRES_TIMESHEET_MGR_UIDNull())
		{
			base.PjContext.TryPSITag(914626u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				ResourceDataSet resourceDataSet2 = psi.PWAWebService.ResourceUserGuidsToNames(new Guid[1] { row.RES_TIMESHEET_MGR_UID });
				if (resourceDataSet2.Resources.Count > 0)
				{
					_timesheetManagerName = resourceDataSet2.Resources[0].RES_NAME;
				}
				else
				{
					_timesheetManagerName = string.Empty;
				}
			}, delegate
			{
				_timesheetManagerName = string.Empty;
			}, () => false);
		}
		else
		{
			row.RES_TIMESHEET_MGR_UID = Guid.Empty;
		}
		if (!row.IsRES_DEF_ASSN_OWNERNull())
		{
			base.PjContext.TryPSITag(914627u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				ResourceDataSet resourceDataSet2 = psi.PWAWebService.ResourceUserGuidsToNames(new Guid[1] { row.RES_DEF_ASSN_OWNER });
				if (resourceDataSet2.Resources.Count > 0)
				{
					_assignmentOwnerName = resourceDataSet2.Resources[0].RES_NAME;
				}
				else
				{
					_assignmentOwnerName = string.Empty;
				}
			}, delegate
			{
				_assignmentOwnerName = string.Empty;
			}, () => false);
		}
		else
		{
			row.RES_DEF_ASSN_OWNER = Guid.Empty;
		}
		if (pageLayoutProvider.IsBulkEdit)
		{
			BuiltBulkEditTimesheetAssignmentRows(this, idTSMgrAssignOwnerDiv, new string[2] { _timesheetManagerName, _assignmentOwnerName }, new string[2]
			{
				ResourceInfo.IsRES_TIMESHEET_MGR_UIDNull() ? string.Empty : ResourceInfo.RES_TIMESHEET_MGR_UID.ToString("D", CultureInfo.InvariantCulture),
				ResourceInfo.IsRES_DEF_ASSN_OWNERNull() ? string.Empty : ResourceInfo.RES_DEF_ASSN_OWNER.ToString("D", CultureInfo.InvariantCulture)
			}, new int[2] { 0, 1 });
			BuildBulkResourceRequiresEngagementsRow(this, idResReqEngagementsDiv);
		}
		if (row.IsRES_COST_CENTERNull())
		{
			row.RES_COST_CENTER = string.Empty;
		}
		if (row.IsRES_IS_TEAMNull())
		{
			row.RES_IS_TEAM = false;
		}
		if (row.IsRES_HIRE_DATENull())
		{
			_hireDate = string.Empty;
		}
		else
		{
			_hireDate = textConv.Date.ToString(row.RES_HIRE_DATE, DateFormatType.ShortDate);
		}
		if (row.IsRES_TERMINATION_DATENull())
		{
			_terminationDate = string.Empty;
		}
		else
		{
			_terminationDate = textConv.Date.ToString(row.RES_TERMINATION_DATE, DateFormatType.ShortDate);
		}
		if (row.IsRES_ACCRUE_ATNull())
		{
			row.RES_ACCRUE_AT = 3;
		}
		if (!row.IsCREATED_DATENull())
		{
			_createdDate = textConv.Date.ToString(PJUtility.ConvertUtcToLocal(row.CREATED_DATE), DateFormatType.ShortDateTime);
		}
		else
		{
			_createdDate = "-";
		}
		if (!row.IsMOD_DATENull())
		{
			_updatedDate = textConv.Date.ToString(PJUtility.ConvertUtcToLocal(row.MOD_DATE), DateFormatType.ShortDateTime);
		}
		else
		{
			_updatedDate = "-";
		}
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		DateTime date = currentLocalDateTime.Date;
		if (!row.IsRES_CHECKOUTBYNull())
		{
			Guid guid = ((Guid.Empty == row.RES_CHECKOUTBY) ? base.PjContext.UserGuid : row.RES_CHECKOUTBY);
			ResourceDataSet resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceUserGuidsToNames(new Guid[1] { guid });
			if (resourceDataSet.Resources.Count > 0)
			{
				_checkedOutBy = resourceDataSet.Resources[0].RES_NAME;
			}
			else
			{
				_checkedOutBy = string.Empty;
			}
			_checkedOutDate = textConv.Date.ToString(PJUtility.ConvertUtcToLocal(row.RES_CHECKOUTDATE), DateFormatType.ShortDateTime);
		}
		else
		{
			_checkedOutBy = ((Control)(object)this).Context.User.Identity.Name;
			_checkedOutDate = textConv.Date.ToString(currentLocalDateTime, DateFormatType.ShortDateTime);
		}
		string serverCurrency = base.PjContext.ServerCurrency;
		textConv.SetCurrency(serverCurrency);
		if (_resource.ResourceRates.Count > 0)
		{
			ResourceDataSet.ResourceRatesRow resourceRatesRowForDate = AddModifyUserPageCallBack.GetResourceRatesRowForDate(_resource.ResourceRates, date);
			_stdRate = ((ResTypeHelper.GetCoreResType((Resource.Type)row.RES_TYPE) == CoreResType.work) ? textConv.CostRate.ToString(resourceRatesRowForDate.IsRES_STD_RATENull() ? 0.0 : resourceRatesRowForDate.RES_STD_RATE, WorkFormatType.Hours) : textConv.Cost.ToString(resourceRatesRowForDate.IsRES_STD_RATENull() ? 0.0 : (resourceRatesRowForDate.RES_STD_RATE * 100.0)));
			_ovtRate = textConv.CostRate.ToString(resourceRatesRowForDate.IsRES_OVT_RATENull() ? 0.0 : resourceRatesRowForDate.RES_OVT_RATE, WorkFormatType.Hours);
			_costPerUse = textConv.Cost.ToString(resourceRatesRowForDate.IsRES_COST_PER_USENull() ? 0.0 : resourceRatesRowForDate.RES_COST_PER_USE);
		}
		if (_resource.ResourceAvailabilities.Count > 0)
		{
			ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilityRowForDate = AddModifyUserPageCallBack.GetResourceAvailabilityRowForDate(_resource.ResourceAvailabilities, date);
			_maxUnits = textConv.Units.ToString(resourceAvailabilityRowForDate.IsRES_AVAIL_UNITSNull() ? 0.0 : (resourceAvailabilityRowForDate.RES_AVAIL_UNITS * 100.0), DurationFormatType.Percent);
		}
		SetInactiveStatus((Resource.Type)row.RES_TYPE);
		SetCanBeAssigned((Resource.Type)row.RES_TYPE);
		pageLayoutProvider.CanLogon = false;
		ResourceDataSet.ResourceCustomFieldsRow[] resourceCustomFieldsRows = row.GetResourceCustomFieldsRows();
		ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow = null;
		ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow2 = null;
		ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow3 = null;
		List<ResourceDataSet.ResourceCustomFieldsRow> list = new List<ResourceDataSet.ResourceCustomFieldsRow>();
		ResourceDataSet.ResourceCustomFieldsRow[] array = resourceCustomFieldsRows;
		foreach (ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow4 in array)
		{
			if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.RBS_MD_PROP_UID))
			{
				resourceCustomFieldsRow = resourceCustomFieldsRow4;
			}
			else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.COST_TYPE_MD_PROP_UID))
			{
				resourceCustomFieldsRow3 = resourceCustomFieldsRow4;
			}
			else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.TEAM_MD_PROP_UID))
			{
				resourceCustomFieldsRow2 = resourceCustomFieldsRow4;
			}
			else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
			{
				list.Add(resourceCustomFieldsRow4);
			}
		}
		CustomFieldDataSet rescfs = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = rescfs.CustomFields.FindByMD_PROP_UID(CustomField.RBS_MD_PROP_UID);
		CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = rescfs.CustomFields.FindByMD_PROP_UID(CustomField.TEAM_MD_PROP_UID);
		CustomFieldDataSet.CustomFieldsRow customFieldsRow3 = rescfs.CustomFields.FindByMD_PROP_UID(CustomField.COST_TYPE_MD_PROP_UID);
		CustomFieldDataSet.CustomFieldsRow customFieldsRow4 = rescfs.CustomFields.FindByMD_PROP_UID(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID);
		Guid[] array2 = (from r in rescfs.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where !r.IsMD_LOOKUP_TABLE_UIDNull()
			select r.MD_LOOKUP_TABLE_UID).ToArray();
		LookupTableDataSet ltDS = null;
		if (array2.Length > 0)
		{
			ltDS = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(array2, autoCheckOut: false, base.PjContext.PageLCID);
		}
		if (pageLayoutProvider.IsBulkEdit)
		{
			CustomFieldUtil.BuildResourceBuiltInBERows(CustomFieldsInfo, this, idBEBuiltInCFDiv, new CustomFieldDataSet.CustomFieldsRow[3] { customFieldsRow, customFieldsRow2, customFieldsRow3 }, new ResourceDataSet.ResourceCustomFieldsRow[3][]
			{
				new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow },
				new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow2 },
				new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow3 }
			}, new CustomFieldType.BuiltInType[3]
			{
				CustomFieldType.BuiltInType.Rbs,
				CustomFieldType.BuiltInType.TeamMembership,
				CustomFieldType.BuiltInType.CostType
			}, serverCurrency, loadLUDefaults: false, ltDS, _listSeperator, base.PjContext);
			CustomFieldUtil.BuildResourceBuiltInBERows(CustomFieldsInfo, this, idDepartmentsDiv, new CustomFieldDataSet.CustomFieldsRow[1] { customFieldsRow4 }, new ResourceDataSet.ResourceCustomFieldsRow[1][] { list.ToArray() }, new CustomFieldType.BuiltInType[1] { CustomFieldType.BuiltInType.ResourceDepartments }, serverCurrency, loadLUDefaults: false, ltDS, _listSeperator, base.PjContext);
		}
		else
		{
			CustomFieldUtil.BuildResourceBuiltInCFRow(customFieldsRow, CustomFieldsInfo, this, idRbsDiv, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow }, pageLayoutProvider.IsBulkEdit, CustomFieldType.BuiltInType.Rbs, serverCurrency, pageLayoutProvider.IsNew, ltDS, _listSeperator, base.PjContext);
			if (ResTypeHelper.GetCoreResType((Resource.Type)row.RES_TYPE) != CoreResType.cost)
			{
				CustomFieldUtil.BuildResourceBuiltInCFRow(customFieldsRow2, CustomFieldsInfo, this, idTeamMembershipDiv, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow2 }, pageLayoutProvider.IsBulkEdit, CustomFieldType.BuiltInType.TeamMembership, serverCurrency, pageLayoutProvider.IsNew, ltDS, _listSeperator, base.PjContext);
			}
			CustomFieldUtil.BuildResourceBuiltInCFRow(customFieldsRow3, CustomFieldsInfo, this, idCostTypeDiv, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow3 }, pageLayoutProvider.IsBulkEdit, CustomFieldType.BuiltInType.CostType, serverCurrency, pageLayoutProvider.IsNew, ltDS, _listSeperator, base.PjContext);
			CustomFieldUtil.BuildResourceBuiltInCFRow(customFieldsRow4, CustomFieldsInfo, this, idDepartmentsDiv, list.ToArray(), pageLayoutProvider.IsBulkEdit, CustomFieldType.BuiltInType.ResourceDepartments, serverCurrency, pageLayoutProvider.IsNew, ltDS, _listSeperator, base.PjContext);
		}
		rescfs.CustomFields.RemoveCustomFieldsRow(customFieldsRow);
		rescfs.CustomFields.RemoveCustomFieldsRow(customFieldsRow2);
		rescfs.CustomFields.RemoveCustomFieldsRow(customFieldsRow3);
		rescfs.CustomFields.RemoveCustomFieldsRow(customFieldsRow4);
		CustomFieldDataSet.CustomFieldsRow[] array3 = new CustomFieldDataSet.CustomFieldsRow[rescfs.CustomFields.Count];
		rescfs.CustomFields.Rows.CopyTo(array3, 0);
		CustomFieldUtil.BuildResourceCustomFieldsTable(array3, CustomFieldsInfo, this, idCustomFieldsFieldsDiv, resourceCustomFieldsRows, pageLayoutProvider.IsBulkEdit, serverCurrency, pageLayoutProvider.IsNew, ltDS, _listSeperator, base.PjContext);
		(from r in _resource.ResourceCustomFields.OfType<ResourceDataSet.ResourceCustomFieldsRow>()
			where rescfs.CustomFields.FindByMD_PROP_UID(r.MD_PROP_UID) == null
			select r).Apply(delegate(ResourceDataSet.ResourceCustomFieldsRow r)
		{
			r.Delete();
		});
		_resource.AcceptChanges();
		pageLayoutProvider.HasNonDefaultCustomFields = CustomFieldsInfo.CustomFieldCount > 0;
		pageLayoutProvider.ResType = (Resource.Type)row.RES_TYPE;
	}

	private void BuildBulkResourceRequiresEngagementsRow(AddModifyUserPage addModifyUserPage, HtmlGenericControl idFieldDiv)
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 1;
		htmlTable.CellSpacing = 1;
		htmlTable.ID = idFieldDiv.ID + "tbl";
		htmlTable.Attributes.Add("role", "presentation");
		idFieldDiv.Controls.Add(htmlTable);
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlInputCheckBox htmlInputCheckBox = new HtmlInputCheckBox();
		htmlInputCheckBox.ID = "idCF_cbResReqEngagementsBulkEditCB";
		htmlInputCheckBox.Attributes.Add("aria-label", PJUtility.GetLocalizedString("ADMIN_USERS_BULKEDIT_APPLY_COLUMN_TITLE"));
		htmlInputCheckBox.Value = "1";
		htmlInputCheckBox.Disabled = false;
		htmlInputCheckBox.ClientIDMode = ClientIDMode.Static;
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Controls.Add(htmlInputCheckBox);
		htmlTableCell.RowSpan = 1;
		htmlTableCell.Align = "Center";
		htmlTableCell.VAlign = "Bottom";
		htmlTableCell.Width = "140px";
		htmlTableRow.Cells.Add(htmlTableCell);
		HtmlInputCheckBox htmlInputCheckBox2 = new HtmlInputCheckBox();
		htmlInputCheckBox2.ID = "idResourceReqEngagementsCheckBox";
		htmlInputCheckBox2.ClientIDMode = ClientIDMode.Static;
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		htmlTableCell2.Controls.Add(htmlInputCheckBox2);
		htmlTableCell2.VAlign = "Bottom";
		Label label = new Label();
		label.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_RES_REQ_ENGAGEMENTS_LBL"));
		label.Attributes.Add("nowrap", "");
		label.AssociatedControlID = htmlInputCheckBox2.ID;
		htmlTableCell2.Controls.Add(label);
		htmlTableRow.Cells.Add(htmlTableCell2);
		htmlTable.Controls.Add(htmlTableRow);
		CustomFieldUtil.AddApplyChangeHeaderRow(idFieldDiv, "0", 1, base.PjContext);
	}

	protected void SetInactiveStatus(Resource.Type res_type)
	{
		if (res_type < Resource.Type.INACTIVATED_OFFSET)
		{
			_isActive = true;
		}
		else
		{
			_isActive = false;
		}
	}

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYUSER");
		if (pageLayoutProvider.HasMUG && UserInfo != null)
		{
			string text = UserInfo.Field<string>("WRES_ACCOUNT");
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = (SPContext.Current.Site.WebApplication.UseClaimsAuthentication ? ClaimsHelper.ConvertAccountFormat(text) : ClaimsHelper.ConvertAccountToNonClaims(text));
				PJUtility.SendTraceTag(6354263u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "AddModifyUser picker InitialUserAccounts: {0}", PIIUtility.FormatForPIIScrub(text2));
				idWindowsAcct.InitialUserAccounts = text2;
			}
		}
		if (pageLayoutProvider.HasModifyResource)
		{
			InitBaseCalendarDropDown();
		}
		if (pageLayoutProvider.HasMUG && !pageLayoutProvider.SharePointSecurityMode)
		{
			InitGroupsSwapper();
			InitCatSwapper();
			InitTemplateDropDownLists();
		}
		InitCatPermsGrid();
		InitGlobalPermsGrid();
		SetupDisabledFields();
		idXmlResource.Value = ResourceXml;
		idXmlResource.ClientIDMode = ClientIDMode.Static;
		idXmlCategoryPermissions.Value = PermissionXml;
		idXmlCategoryPermissions.ClientIDMode = ClientIDMode.Static;
		idXmlGlobalPermissions.Value = GlobalPermissionXml;
		idXmlGlobalPermissions.ClientIDMode = ClientIDMode.Static;
	}

	private void SetupDisabledFields()
	{
		idMaxUnitsDisabledLbl.Visible = HasAvailabilityContour;
		idMaxUnitsDisabledLbl.Text = PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_MAXUNITS_DISABLED_LBL");
	}

	protected void SetCanBeAssigned(Resource.Type res_type)
	{
		if (pageLayoutProvider.ManageUsers && pageLayoutProvider.IsNew)
		{
			_canBeAssignedIsEnabled = true;
		}
		else
		{
			_canBeAssignedIsEnabled = res_type == Resource.Type.PureUser;
		}
		if (ResTypeHelper.GetCoreResType(res_type) != CoreResType.work)
		{
			_canBeAssigned = true;
		}
		else if ((int)res_type % 100 != 1)
		{
			_canBeAssigned = true;
		}
		else
		{
			_canBeAssigned = false;
		}
	}

	private static void RenameSwapperButtons(ItemSwapper swapper)
	{
		swapper.BtnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_ADD_ALL");
		swapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_ADD");
		swapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_REMOVE");
		swapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_REMOVE_ALL");
		swapper.BtnRemoveAll.Attributes["title"] = "";
		swapper.BtnRemoveItem.Attributes["title"] = "";
		swapper.BtnRestoreItem.Attributes["title"] = "";
		swapper.BtnRestoreAll.Attributes["title"] = "";
		swapper.LblAlphaList.ToolTip = "";
		swapper.LblBetaList.ToolTip = "";
	}

	protected void InitTemplateDropDownLists()
	{
		SecurityTemplatesDataSet dataSource = base.PjContext.PSI.SecurityWebService.ReadTemplateList();
		idDdlCatTemplates.DataSource = dataSource;
		idDdlCatTemplates.DataMember = "SecurityTemplates";
		idDdlCatTemplates.DataTextField = "WSEC_TMPL_NAME";
		idDdlCatTemplates.DataValueField = "WSEC_TMPL_UID";
		idDdlCatTemplates.DataBind();
		idDdlGlobalTemplates.DataSource = dataSource;
		idDdlGlobalTemplates.DataMember = "SecurityTemplates";
		idDdlGlobalTemplates.DataTextField = "WSEC_TMPL_NAME";
		idDdlGlobalTemplates.DataValueField = "WSEC_TMPL_UID";
		idDdlGlobalTemplates.DataBind();
	}

	protected void InitBaseCalendarDropDown()
	{
		CalendarDataSet calendarDataSet = base.PjContext.PSI.CalendarWebService.ListCalendars();
		if (calendarDataSet == null)
		{
			return;
		}
		idBaseCalendar.DataSource = calendarDataSet;
		idBaseCalendar.DataMember = calendarDataSet.Calendars.TableName;
		idBaseCalendar.DataTextField = "CAL_NAME";
		idBaseCalendar.DataValueField = "CAL_UID";
		bool flag = true;
		if (!_resource.Resources[0].IsBaseCalendarUniqueIdNull())
		{
			idBaseCalendar.SelectedValue = _resource.Resources[0].BaseCalendarUniqueId.ToString("D", CultureInfo.InvariantCulture);
			flag = false;
		}
		if (flag)
		{
			for (int i = 0; i < calendarDataSet.Calendars.Rows.Count; i++)
			{
				if (calendarDataSet.Calendars[i].CAL_IS_STANDARD_CAL)
				{
					idBaseCalendar.SelectedValue = calendarDataSet.Calendars[i].CAL_UID.ToString("D", CultureInfo.InvariantCulture);
					break;
				}
			}
		}
		idBaseCalendar.DataBind();
	}

	protected void InitGroupsSwapper()
	{
		idSwpGroups.LblAlphaList.Text = SPHttpUtility.HtmlEncode(GetLocalizedString("ADMIN_ADDMODIFYUSER_AVAILABLE_GROUPS_LBL"));
		idSwpGroups.LblAlphaList.AccessKey = "B";
		idSwpGroups.LblBetaList.Text = SPHttpUtility.HtmlEncode(GetLocalizedString("ADMIN_ADDMODIFYUSER_GROUPS_THAT_CONTAIN_THIS_USER_LBL"));
		idSwpGroups.LblBetaList.AccessKey = "$";
		idSwpGroups.ListWidth = "15em";
		idSwpGroups.AlphaListID = "groups_Alpha";
		idSwpGroups.BetaListID = "groups_Beta";
		idSwpGroups.DisplaySelectedItemText = true;
		RenameSwapperButtons(idSwpGroups);
		SecurityGroupsDataSet securityGroupsDataSet = base.PjContext.PSI.PWAWebService.SecurityReadGroupSummariesAll();
		SecurityGroupsDataSet securityGroupsDataSet2 = securityGroupsDataSet;
		SecurityGroupsDataSet securityGroupsDataSet3 = new SecurityGroupsDataSet();
		foreach (ResourceAuthorizationDataSet.GroupMembershipsRow groupMembership in _user.GroupMemberships)
		{
			SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = securityGroupsDataSet2.SecurityGroups.FindByWSEC_GRP_UID(groupMembership.WSEC_GRP_UID);
			if (securityGroupsRow != null)
			{
				SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow2 = securityGroupsDataSet3.SecurityGroups.NewSecurityGroupsRow();
				securityGroupsRow2.WSEC_GRP_UID = securityGroupsRow.WSEC_GRP_UID;
				securityGroupsRow2.WSEC_GRP_NAME = securityGroupsRow.WSEC_GRP_NAME;
				securityGroupsDataSet3.SecurityGroups.AddSecurityGroupsRow(securityGroupsRow2);
				securityGroupsDataSet2.SecurityGroups.RemoveSecurityGroupsRow(securityGroupsRow);
			}
		}
		idSwpGroups.AlphaSelect.DataSource = RepackSecurityGroupsDataTableForItemSwapper(securityGroupsDataSet2.SecurityGroups);
		idSwpGroups.BetaSelect.DataSource = RepackSecurityGroupsDataTableForItemSwapper(securityGroupsDataSet3.SecurityGroups);
		idSwpGroups.BetaSelect.Multiple = false;
	}

	private DataTable RepackSecurityGroupsDataTableForItemSwapper(SecurityGroupsDataSet.SecurityGroupsDataTable securityGroups)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add("Text", typeof(string));
		dataTable2.Columns.Add("Value", typeof(Guid));
		dataTable2.Columns.Add("Fixed", typeof(bool));
		foreach (SecurityGroupsDataSet.SecurityGroupsRow row in securityGroups.Rows)
		{
			Guid? value = row.GetValue<Guid?>("WSEC_GRP_AD_GUID");
			dataTable2.Rows.Add(row.WSEC_GRP_NAME, row.WSEC_GRP_UID, value.HasValue && value.Value != Guid.Empty);
		}
		return dataTable2;
	}

	protected void InitCatSwapper()
	{
		idSwpCategories.LblAlphaList.Text = SPHttpUtility.HtmlEncode(GetLocalizedString("ADMIN_GROUPS_AVAILABLE_CATEGORIES_LBL"));
		idSwpCategories.LblAlphaList.AccessKey = "G";
		idSwpCategories.LblBetaList.Text = SPHttpUtility.HtmlEncode(GetLocalizedString("ADMIN_GROUPS_SELECTED_CATEGORIES_LBL"));
		idSwpCategories.LblBetaList.AccessKey = "$";
		idSwpCategories.ListWidth = "15em";
		idSwpCategories.AlphaListID = "categories_Alpha";
		idSwpCategories.BetaListID = "categories_Beta";
		idSwpCategories.DisplaySelectedItemText = true;
		RenameSwapperButtons(idSwpCategories);
		SecurityCategoriesDataSet securityCategoriesDataSet = base.PjContext.PSI.SecurityWebService.ReadCategoryList();
		SecurityCategoriesDataSet securityCategoriesDataSet2 = new SecurityCategoriesDataSet();
		foreach (ResourceAuthorizationDataSet.SecurityPrincipleCategoryRelationsRow row in _user.SecurityPrincipleCategoryRelations.Rows)
		{
			SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = securityCategoriesDataSet.SecurityCategories.FindByWSEC_CAT_UID(row.WSEC_CAT_UID);
			securityCategoriesDataSet2.SecurityCategories.AddSecurityCategoriesRow(securityCategoriesRow.WSEC_CAT_UID, securityCategoriesRow.WSEC_CAT_NAME, "");
			securityCategoriesDataSet.SecurityCategories.Rows.Remove(securityCategoriesRow);
		}
		idSwpCategories.AlphaSelect.DataSource = securityCategoriesDataSet.SecurityCategories;
		idSwpCategories.AlphaSelect.DataTextField = "WSEC_CAT_NAME";
		idSwpCategories.AlphaSelect.DataValueField = "WSEC_CAT_UID";
		idSwpCategories.BetaSelect.DataSource = securityCategoriesDataSet2.SecurityCategories;
		idSwpCategories.BetaSelect.DataTextField = "WSEC_CAT_NAME";
		idSwpCategories.BetaSelect.DataValueField = "WSEC_CAT_UID";
		idSwpCategories.BetaSelect.Multiple = false;
	}

	protected void InitCatPermsGrid()
	{
		PermissionDataSet permissionDataSet = ((!pageLayoutProvider.HasMUG || pageLayoutProvider.SharePointSecurityMode) ? new PermissionDataSet() : base.PjContext.PSI.SecurityWebService.ReadCategoryPermissions());
		DataColumn dataColumn = new DataColumn("ALLOW", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("DENY", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("PARENT_NAME", typeof(string), "Parent.WSEC_FEA_ACT_NAME");
		permissionDataSet.Actions.Columns.Add(dataColumn);
		AddEnabledColumn(permissionDataSet);
		idGrdCatPerms.GridStructure = CatPermsGridStruct;
		idGrdCatPerms.HeaderStyle.Height = new Unit(22);
		idGrdCatPerms.DataSource = permissionDataSet.Actions;
		idGrdCatPerms.AllowSorting = false;
		idGrdCatPerms.AllowPaging = false;
		idGrdCatPerms.BackImageUrl = "";
		idGrdCatPerms.DataBind();
	}

	protected void InitGlobalPermsGrid()
	{
		PermissionDataSet permissionDataSet;
		if (pageLayoutProvider.HasMUG && !pageLayoutProvider.SharePointSecurityMode)
		{
			permissionDataSet = base.PjContext.PSI.SecurityWebService.ReadGlobalPermissions();
			permissionDataSet.Features.DefaultView.Sort = "WSEC_FEA_ACT_NAME";
			permissionDataSet.Actions.DefaultView.Sort = "WSEC_FEA_ACT_NAME";
		}
		else
		{
			permissionDataSet = new PermissionDataSet();
		}
		DataColumn dataColumn = new DataColumn("ALLOW", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("DENY", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("PARENT_NAME", typeof(string), "Parent.WSEC_FEA_ACT_NAME");
		permissionDataSet.Actions.Columns.Add(dataColumn);
		AddEnabledColumn(permissionDataSet);
		idGrdGlobalPerms.GridStructure = GlobalPermsGridStruct;
		idGrdGlobalPerms.HeaderStyle.Height = new Unit(22);
		idGrdGlobalPerms.DataSource = permissionDataSet.Actions.DefaultView.ToTable();
		idGrdGlobalPerms.AllowSorting = false;
		idGrdGlobalPerms.AllowPaging = false;
		idGrdGlobalPerms.BackImageUrl = "";
		idGrdGlobalPerms.DataBind();
	}

	private void AddEnabledColumn(PermissionDataSet ds)
	{
		if (pageLayoutProvider.HasMUG && !pageLayoutProvider.SharePointSecurityMode)
		{
			DataColumn dataColumn = new DataColumn("ENABLED", typeof(string));
			dataColumn.DefaultValue = "";
			ds.Actions.Columns.Add(dataColumn);
			_orgOrdinal = dataColumn.Ordinal;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		pageLayoutProvider.SetLayout();
		base.OnPreRender(e);
	}

	protected void WriteCFControlEnabler()
	{
		((Page)(object)this).Response.Write(CustomFieldUtil.WriteCFEnabler(_cfs));
	}

	private void AddClientIdReferences()
	{
		AddClientIDReference((Control)(object)idFormSectionResType);
		AddClientIDReference((Control)(object)idFormSectionIdentification);
		AddClientIDReference((Control)(object)idFormSectionBulkEditBuiltInCF);
		AddClientIDReference((Control)(object)idFormSectionBulkEditAdminFields);
		AddClientIDReference((Control)(object)idFormSectionUserAuth);
		AddClientIDReference((Control)(object)idFormSectionTeamDetails);
		AddClientIDReference((Control)(object)idFormSectionAssnAttributes);
		AddClientIDReference((Control)(object)idFormSectionGroupFields);
		AddClientIDReference((Control)(object)idFormSectionResCfs);
		AddClientIDReference((Control)(object)idFormSectionSecurityGroups);
		AddClientIDReference((Control)(object)idFormSectionSecurityCats);
		AddClientIDReference((Control)(object)idFormSectionGlobalPerms);
		AddClientIDReference((Control)(object)idFormSectionSystemID);
		AddClientIDReference((Control)(object)idFormSectionResourcesSelected);
		AddClientIDReference((Control)(object)idFormSectionExchangeIntegration);
		AddClientIDReference(idXmlResource);
		AddClientIDReference(idXmlCategoryPermissions);
		AddClientIDReference(idXmlGlobalPermissions);
		AddClientIDReference((Control)(object)idFormSectionBulkEditResourceRequiresEngagements);
	}

	private void BuildResourcesSelectedDiv(DataTable nameTable)
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 2;
		htmlTable.Attributes.Add("role", "presentation");
		foreach (DataRow row in nameTable.Rows)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode((string)row["RES_NAME"]);
			htmlTableCell.Controls.Add(label);
			htmlTableRow.Cells.Add(htmlTableCell);
			htmlTable.Rows.Add(htmlTableRow);
		}
		idBEResourcesSelectedDiv.Controls.Add(htmlTable);
	}

	internal void BuiltBulkEditTimesheetAssignmentRows(PJBasePage page, HtmlGenericControl idFieldDiv, string[] values, string[] strUids, int[] pgTypes)
	{
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 1;
		htmlTable.CellSpacing = 1;
		htmlTable.ID = idFieldDiv.ID + "tbl";
		idFieldDiv.Controls.Add(htmlTable);
		htmlTable.Attributes.Add("role", "presentation");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int num in pgTypes)
		{
			string localizedString = PJUtility.GetLocalizedString(TSMGR_ASSNOWNR._ctrlLabels[num]);
			HtmlTableRow htmlTableRow = CustomFieldUtil.BuildNameRowInternal(localizedString, isRequired: false);
			ArrayList clientIdAl = new ArrayList();
			ArrayList divBtnPairs = new ArrayList();
			HtmlTableRow htmlTableRow2 = CustomFieldUtil.BuildInputRow(null, values[num], (num == 0) ? TSMGR_ASSNOWNR._ctrlTSIds : TSMGR_ASSNOWNR._ctrlASIds, TSMGR_ASSNOWNR._ctrlTitles[num], strUids[num], clientIdAl, divBtnPairs, (num == 0) ? "GetTimeSheetManager()" : "GetAssignmentOwner()", (Page)(object)page, base.PjContext);
			CustomFieldUtil.AddApplyChangeCB(htmlTableRow, htmlTableRow2, (num == 0) ? TSMGR_ASSNOWNR._ctrlTSIds[0] : TSMGR_ASSNOWNR._ctrlASIds[0], clientIdAl, disabled: false, notCF: true);
			htmlTable.Controls.Add(htmlTableRow);
			htmlTable.Controls.Add(htmlTableRow2);
			stringBuilder.Append(((num != 0) ? "," : "") + pgTypes[num]);
		}
		string id = stringBuilder.ToString();
		CustomFieldUtil.AddApplyChangeHeaderRow(idFieldDiv, id, values.Length, base.PjContext);
	}

	private void CollapseSections()
	{
		if (pageLayoutProvider.IsBulkEdit)
		{
			string[] array = _RESOURCE_UIDS.Split(',');
			List<Guid> list = new List<Guid>();
			string[] array2 = array;
			foreach (string g in array2)
			{
				try
				{
					list.Add(new Guid(g));
				}
				catch (FormatException)
				{
				}
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.ResourceGuidsToNames(list.ToArray());
			if (list.Count > 7)
			{
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_ADDMODIFYUSER_BULK_EDIT_PAGE_TITLE_MANY_SELECTED"), list.Count);
			}
			else
			{
				string text = "";
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					text = text + (string)row["RES_NAME"] + _listSeperator;
				}
				if (text.Length > 0)
				{
					text = text.Remove(text.Length - 1);
				}
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_ADDMODIFYUSER_BULK_EDIT_PAGE_TITLE"), text);
			}
			BuildResourcesSelectedDiv(dataSet.Tables[0]);
		}
		else if (_returnLocation.Equals(ReturnLocation.Admin))
		{
			if (pageLayoutProvider.IsNew)
			{
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_ADDMODIFYUSER_NEW_USER_PAGE_TITLE"));
			}
			else
			{
				string rES_NAME = _resource.Resources[0].RES_NAME;
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_ADDMODIFYUSER_EDIT_USER_PAGE_TITLE"), rES_NAME);
			}
			if (pageLayoutProvider.HasMUG && !pageLayoutProvider.SharePointSecurityMode)
			{
				idFormSectionSecurityCats.Collapsed = true;
				idFormSectionGlobalPerms.Collapsed = true;
			}
			if (pageLayoutProvider.HasModifyResource)
			{
				idFormSectionTeamDetails.Collapsed = true;
				idFormSectionGroupFields.Collapsed = true;
				idFormSectionSystemID.Collapsed = true;
			}
		}
		else
		{
			if (pageLayoutProvider.IsNew)
			{
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_ADDMODIFYUSER_NEW_RESOURCE_PAGE_TITLE"));
			}
			else
			{
				string rES_NAME2 = _resource.Resources[0].RES_NAME;
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_ADDMODIFYUSER_EDIT_RESOURCE_PAGE_TITLE"), rES_NAME2);
			}
			if (pageLayoutProvider.HasModifyResource && !pageLayoutProvider.IsBulkEdit)
			{
				idFormSectionTeamDetails.Collapsed = true;
				idFormSectionGroupFields.Collapsed = true;
				idFormSectionSystemID.Collapsed = true;
			}
			if (pageLayoutProvider.HasMUG && !pageLayoutProvider.SharePointSecurityMode)
			{
				idFormSectionSecurityCats.Collapsed = true;
				idFormSectionGlobalPerms.Collapsed = true;
			}
		}
	}

	private void ExitPage()
	{
		switch (_returnLocation)
		{
		case ReturnLocation.ResourceCenter:
			base.PjContext.RedirectWebPartPage("Resources.aspx");
			break;
		case ReturnLocation.Admin:
			base.PjContext.RedirectPWAPage("Admin/ManageUsers.aspx");
			break;
		case ReturnLocation.ResPlans:
			base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "ResourcePlans.aspx?_projectUid={0}", new object[1] { _resPlanProjUid }));
			break;
		case ReturnLocation.EffectiveRights:
			base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "Admin/EffectiveRights.aspx?ResUid={0}", new object[1] { _effectiveRightsResUid }));
			break;
		default:
			base.PjContext.RedirectWebPartPage("Resources.aspx");
			break;
		}
	}

	protected override string ProcessCallback(string arg)
	{
		return new AddModifyUserPageCallBack().ProcessCallBack(arg);
	}
}
