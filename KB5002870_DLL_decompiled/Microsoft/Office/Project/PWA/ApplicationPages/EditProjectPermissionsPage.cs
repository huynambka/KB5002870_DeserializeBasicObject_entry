using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EditProjectPermissionsPage : ProjectPermissionsBase
{
	public class FormData
	{
		public EditMode Mode;

		public bool CanOpen;

		public bool CanSave;

		public bool CanPublish;

		public bool CanViewSummary;

		public bool CanViewDetails;

		public bool CanViewWorkspace;

		public bool CanEditSummaryFields;

		public List<Guid> Users = new List<Guid>();

		public List<Guid> Groups = new List<Guid>();

		public List<Guid> Permissions = new List<Guid>();
	}

	protected ItemSwapper idSwpUsersAndGroups;

	protected CheckBox chkOpen;

	protected CheckBox chkSave;

	protected CheckBox chkPublish;

	protected CheckBox chkViewSummary;

	protected CheckBox chkViewDetails;

	protected CheckBox chkViewWorkspace;

	protected CheckBox chkEditSummaryFields;

	protected PWAButton idSaveBtnTop;

	protected PWAButton idSaveBtnBottom;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnCancelBottom;

	protected Literal idMultipleSelectionsWarning;

	protected HtmlInputHidden _hiddenMode;

	protected HtmlInputHidden _hiddenUsersAndGroups;

	protected HtmlContainerControl idSetPermissions_Container;

	protected FormData _formData;

	protected EditMode _eMode;

	protected SecurityCategoriesDataSet _category;

	protected string _groupGuids;

	protected List<Guid> _usersAndGroups = new List<Guid>();

	private IList<CheckBox> _checkBoxes = new List<CheckBox>();

	protected bool _bOneOrMoreUserGroupSelected;

	protected bool _bOneOrMoreRuleSelected;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EditProjectPermissions;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public override bool CheckPagePermission()
	{
		return true;
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		CheckUserPagePermissions();
		InitMemberVariables();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_EDITPROJECTPERMISSIONS");
		AddClientIDReferences();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PopulateItemSwapper();
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("EditProjectPermissions");
	}

	private void PopulateItemSwapper()
	{
		ExtractUsersAndGroups();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_formData = ExtractFormData();
		}
		InitControls();
		InitUsersAndGroupsSwapper();
		SetSaveButtonEnabledState();
	}

	private void SetSaveButtonEnabledState()
	{
		idSaveBtnTop.CssClassDisabled = idSaveBtnTop.CssClass;
		idSaveBtnBottom.CssClassDisabled = idSaveBtnBottom.CssClass;
		idSaveBtnTop.Enabled = _bOneOrMoreUserGroupSelected && _bOneOrMoreUserGroupSelected && OneCheckboxChecked();
		idSaveBtnBottom.Enabled = idSaveBtnTop.Enabled;
	}

	private void CheckUserPagePermissions()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ExtractProjectUID();
		if (!PJContext.Current.Security.AccessCheckProject(PSSecurityCategoryPermission.ManageBasicProjectSecurity, _projectUID.Value))
		{
			throw new SPException(AccessDeniedErrorMessage);
		}
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (e.CommandName == "Save")
		{
			PersistChanges();
		}
	}

	private void InitMemberVariables()
	{
		int result;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			result = PJUtility.GetFormNumber(((Page)(object)this).Request, "_hiddenMode");
		}
		else
		{
			int.TryParse(_hiddenMode.Value, out result);
		}
		_hiddenMode.Value = result.ToString();
		_eMode = (EditMode)result;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_hiddenReturnLocation.Value = ProjectPermissionsBase.GetReturnLocationFromRequest(((Page)(object)this).Request).ToString();
		}
		ProjectPermissionsBase.PageTitleToken = "VIEWS_EDITPROJECTPERMISSIONS_EDIT_PERMISSIONS_PAGE_TITLE";
		Guid[] projUids = new Guid[1] { _projectUID.Value };
		_securityGroupsDS = base.PjContext.PSI.PWAWebService.SecurityReadGroupListUsingCategoryPermissionCheck(projUids);
		foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in _securityGroupsDS.SecurityGroups)
		{
			_groups.Add(securityGroup.WSEC_GRP_UID);
		}
		Guid wSEC_CAT_UID = PSUtility.NewSequentialUid();
		_category = new SecurityCategoriesDataSet();
		SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = _category.SecurityCategories.NewSecurityCategoriesRow();
		securityCategoriesRow.WSEC_CAT_UID = wSEC_CAT_UID;
		securityCategoriesRow.WSEC_CAT_NAME = "";
		securityCategoriesRow.WSEC_CAT_DESC = "";
		_category.SecurityCategories.Rows.Add(securityCategoriesRow);
		AddCheckBoxesToList();
	}

	private void AddCheckBoxesToList()
	{
		_checkBoxes.Add(chkOpen);
		_checkBoxes.Add(chkSave);
		_checkBoxes.Add(chkPublish);
		_checkBoxes.Add(chkViewSummary);
		_checkBoxes.Add(chkViewDetails);
		_checkBoxes.Add(chkViewWorkspace);
		_checkBoxes.Add(chkEditSummaryFields);
	}

	private bool OneCheckboxChecked()
	{
		bool result = false;
		foreach (CheckBox checkBox in _checkBoxes)
		{
			if (checkBox.Checked)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void ExtractProjectUID()
	{
		string empty = string.Empty;
		_projectUID = ProjectPermissionsBase.GetProjectUIDFromRequest(propertyName: ((Control)(object)this).Page.IsPostBack ? _hiddenProjectUID.UniqueID : "_hiddenProjectUID", request: ((Page)(object)this).Request);
		if (!_projectUID.HasValue)
		{
			ProjectPermissionsBase.ThrowInvalidFormDataSPException();
		}
	}

	private void ExtractUsersAndGroups()
	{
		string text;
		if (((Control)(object)this).Page.IsPostBack)
		{
			text = _hiddenUsersAndGroups.Value;
		}
		else
		{
			text = PJUtility.GetForm(((Page)(object)this).Request, "_hiddenUsersAndGroups");
			_hiddenUsersAndGroups.Value = text;
		}
		string[] array = text.Split(',');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				_usersAndGroups.Add(new Guid(text2));
			}
		}
	}

	private FormData ExtractFormData()
	{
		FormData formData = new FormData();
		if (chkOpen.Checked)
		{
			formData.CanOpen = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.OpenProject);
		}
		if (chkPublish.Checked)
		{
			formData.CanPublish = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.PublishProject);
		}
		if (chkSave.Checked)
		{
			formData.CanSave = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.SaveProject);
		}
		if (chkViewDetails.Checked)
		{
			formData.CanViewDetails = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
		}
		if (chkViewSummary.Checked)
		{
			formData.CanViewSummary = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter);
		}
		if (chkViewWorkspace.Checked)
		{
			formData.CanViewWorkspace = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.ViewProjectWorkspace);
		}
		if (chkEditSummaryFields.Checked)
		{
			formData.CanEditSummaryFields = true;
			formData.Permissions.Add(PSSecurityCategoryPermission.EditProjectProperties);
		}
		string value = _hiddenUsersAndGroups.Value;
		if (!string.IsNullOrEmpty(value))
		{
			string[] array = value.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				Guid item = new Guid(array[i]);
				if (_groups.Contains(item))
				{
					formData.Groups.Add(item);
				}
				else
				{
					formData.Users.Add(item);
				}
			}
		}
		return formData;
	}

	private void PersistChanges()
	{
		_formData = ExtractFormData();
		SecurityProjectCategoriesDataSet ds = new SecurityProjectCategoriesDataSet();
		ds = base.PjContext.PSI.SecurityWebService.ReadProjectCategory(_projectUID.Value);
		SecurityProjectCategoriesDataSet.ProjectCategoriesDataTable projectCategories = ds.ProjectCategories;
		SecurityProjectCategoriesDataSet.UserRelationsDataTable userRelations = ds.UserRelations;
		SecurityProjectCategoriesDataSet.GroupRelationsDataTable groupRelations = ds.GroupRelations;
		SecurityProjectCategoriesDataSet.UserPermissionsDataTable userPermissions = ds.UserPermissions;
		SecurityProjectCategoriesDataSet.GroupPermissionsDataTable groupPermissions = ds.GroupPermissions;
		Guid guid;
		if (ds.ProjectCategories.Rows.Count == 0)
		{
			guid = PSUtility.NewSequentialUid();
			SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategoriesRow = projectCategories.NewProjectCategoriesRow();
			projectCategoriesRow.WSEC_CAT_UID = guid;
			projectCategoriesRow.PROJ_UID = _projectUID.Value;
			projectCategories.AddProjectCategoriesRow(projectCategoriesRow);
		}
		else
		{
			guid = (Guid)projectCategories.Rows[0]["WSEC_CAT_UID"];
			_eMode = EditMode.Modify;
		}
		foreach (Guid user in _formData.Users)
		{
			SecurityProjectCategoriesDataSet.UserRelationsRow[] array = (SecurityProjectCategoriesDataSet.UserRelationsRow[])userRelations.Select(PJUtility.FormatString("{0} = '{1}'", "RES_UID", user));
			if (array.Length == 0 && _formData.Permissions.Count > 0)
			{
				SecurityProjectCategoriesDataSet.UserRelationsRow userRelationsRow = userRelations.NewUserRelationsRow();
				userRelationsRow.WSEC_CAT_UID = guid;
				userRelationsRow.RES_UID = user;
				userRelations.AddUserRelationsRow(userRelationsRow);
			}
			else
			{
				SecurityProjectCategoriesDataSet.UserPermissionsRow[] array2 = (SecurityProjectCategoriesDataSet.UserPermissionsRow[])userPermissions.Select(PJUtility.FormatString("{0} = '{1}'", "RES_UID", user));
				SecurityProjectCategoriesDataSet.UserPermissionsRow[] array3 = array2;
				foreach (SecurityProjectCategoriesDataSet.UserPermissionsRow userPermissionsRow in array3)
				{
					if (!_formData.Permissions.Contains(userPermissionsRow.WSEC_FEA_ACT_UID))
					{
						userPermissionsRow.Delete();
					}
				}
			}
			if (_formData.Permissions.Count == 0)
			{
				SecurityProjectCategoriesDataSet.UserRelationsRow userRelationsRow2 = (SecurityProjectCategoriesDataSet.UserRelationsRow)userRelations.Select(PJUtility.FormatString("{0} = '{1}'", "RES_UID", user))[0];
				userRelationsRow2.Delete();
				continue;
			}
			foreach (Guid permission in _formData.Permissions)
			{
				SecurityProjectCategoriesDataSet.UserPermissionsRow[] array4 = (SecurityProjectCategoriesDataSet.UserPermissionsRow[])userPermissions.Select(PJUtility.FormatString("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}'", "RES_UID", user, "WSEC_CAT_UID", guid, "WSEC_FEA_ACT_UID", permission));
				if (array4.Length == 0)
				{
					SecurityProjectCategoriesDataSet.UserPermissionsRow userPermissionsRow2 = userPermissions.NewUserPermissionsRow();
					userPermissionsRow2.RES_UID = user;
					userPermissionsRow2.WSEC_CAT_UID = guid;
					userPermissionsRow2.WSEC_FEA_ACT_UID = permission;
					userPermissions.AddUserPermissionsRow(userPermissionsRow2);
				}
			}
		}
		foreach (Guid group in _formData.Groups)
		{
			SecurityProjectCategoriesDataSet.GroupRelationsRow[] array5 = (SecurityProjectCategoriesDataSet.GroupRelationsRow[])groupRelations.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_GRP_UID", group));
			if (array5.Length == 0 && _formData.Permissions.Count > 0)
			{
				SecurityProjectCategoriesDataSet.GroupRelationsRow groupRelationsRow = groupRelations.NewGroupRelationsRow();
				groupRelationsRow.WSEC_CAT_UID = guid;
				groupRelationsRow.WSEC_GRP_UID = group;
				groupRelations.AddGroupRelationsRow(groupRelationsRow);
			}
			else
			{
				SecurityProjectCategoriesDataSet.GroupPermissionsRow[] array6 = (SecurityProjectCategoriesDataSet.GroupPermissionsRow[])groupPermissions.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_GRP_UID", group));
				SecurityProjectCategoriesDataSet.GroupPermissionsRow[] array7 = array6;
				foreach (SecurityProjectCategoriesDataSet.GroupPermissionsRow groupPermissionsRow in array7)
				{
					if (!_formData.Permissions.Contains(groupPermissionsRow.WSEC_FEA_ACT_UID))
					{
						groupPermissionsRow.Delete();
					}
				}
			}
			if (_formData.Permissions.Count == 0)
			{
				SecurityProjectCategoriesDataSet.GroupRelationsRow groupRelationsRow2 = (SecurityProjectCategoriesDataSet.GroupRelationsRow)groupRelations.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_GRP_UID", group))[0];
				groupRelationsRow2.Delete();
				continue;
			}
			foreach (Guid permission2 in _formData.Permissions)
			{
				SecurityProjectCategoriesDataSet.GroupPermissionsRow[] array8 = (SecurityProjectCategoriesDataSet.GroupPermissionsRow[])groupPermissions.Select(PJUtility.FormatString("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}'", "WSEC_GRP_UID", group, "WSEC_CAT_UID", guid, "WSEC_FEA_ACT_UID", permission2));
				if (array8.Length == 0)
				{
					SecurityProjectCategoriesDataSet.GroupPermissionsRow groupPermissionsRow2 = groupPermissions.NewGroupPermissionsRow();
					groupPermissionsRow2.WSEC_GRP_UID = group;
					groupPermissionsRow2.WSEC_CAT_UID = guid;
					groupPermissionsRow2.WSEC_FEA_ACT_UID = permission2;
					groupPermissions.AddGroupPermissionsRow(groupPermissionsRow2);
				}
			}
		}
		base.PjContext.TryPSITag(1622469u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			switch (_eMode)
			{
			case EditMode.Create:
				psi.SecurityWebService.CreateProjectCategories(ds);
				break;
			case EditMode.Modify:
				psi.SecurityWebService.UpdateProjectCategories(ds);
				break;
			}
			base.PjContext.RedirectPWAPage(PJUtility.FormatString("Views/ProjectPermissions.aspx?ProjectUID={0}&ret={1}", _projectUID.Value.ToString(), _hiddenReturnLocation.Value.ToString()));
		}, delegate(PSI psi, PSClientError err)
		{
			ProcessError(PJUtility.GetLocalizedString("VIEWS_PROJECTPERMISSIONS_ERROR_TITLE"), err);
			PopulateItemSwapper();
		}, () => false);
	}

	private void InitControls()
	{
		_hiddenProjectUID.Value = _projectUID.Value.ToString();
		string key = "onclick";
		string value = "Checkbox_OnClick(this);";
		chkOpen.Attributes.Add(key, value);
		chkSave.Attributes.Add(key, value);
		chkPublish.Attributes.Add(key, value);
		chkViewSummary.Attributes.Add(key, value);
		chkViewDetails.Attributes.Add(key, value);
		chkViewWorkspace.Attributes.Add(key, value);
		chkEditSummaryFields.Attributes.Add(key, value);
		switch (_usersAndGroups.Count)
		{
		case 1:
			SetPermissionsCheckboxes();
			break;
		default:
			idMultipleSelectionsWarning.Text = PJUtility.GetLocalizedString("VIEWS_EDITPROJECTPERMISSIONS_MULTIPLE_SELECTION_WARNING_TEXT");
			break;
		case 0:
			break;
		}
	}

	private void SetPermissionsCheckboxes()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			chkOpen.Checked = _formData.CanOpen;
			chkSave.Checked = _formData.CanSave;
			chkPublish.Checked = _formData.CanPublish;
			chkViewDetails.Checked = _formData.CanViewDetails;
			chkViewSummary.Checked = _formData.CanViewSummary;
			chkViewWorkspace.Checked = _formData.CanViewWorkspace;
			chkEditSummaryFields.Checked = _formData.CanEditSummaryFields;
			return;
		}
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = new SecurityProjectCategoriesDataSet();
		securityProjectCategoriesDataSet = base.PjContext.PSI.SecurityWebService.ReadProjectCategory(_projectUID.Value);
		DataRow[] array = ((!_groups.Contains(_usersAndGroups[0])) ? securityProjectCategoriesDataSet.UserPermissions.Select(PJUtility.FormatString("{0} = '{1}'", "RES_UID", _usersAndGroups[0].ToString())) : securityProjectCategoriesDataSet.GroupPermissions.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_GRP_UID", _usersAndGroups[0].ToString())));
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.OpenProject)
			{
				chkOpen.Checked = true;
			}
			else if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.SaveProject)
			{
				chkSave.Checked = true;
			}
			else if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.PublishProject)
			{
				chkPublish.Checked = true;
			}
			else if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter)
			{
				chkViewDetails.Checked = true;
			}
			else if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.ViewProjectSummaryInProjectCenter)
			{
				chkViewSummary.Checked = true;
			}
			else if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.ViewProjectWorkspace)
			{
				chkViewWorkspace.Checked = true;
			}
			else if ((Guid)dataRow["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.EditProjectProperties)
			{
				chkEditSummaryFields.Checked = true;
			}
		}
	}

	private DataTable GetResourceNames(DataRow[] current, string guidCol)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (current != null || current.Length > 0)
		{
			Guid[] projUids = new Guid[1] { _projectUID.Value };
			DataSet dataSet = base.PjContext.PSI.PWAWebService.ResourceGuidsToNamesUsingCategoryPermissionCheck(PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(current, guidCol), projUids);
			if (dataSet != null)
			{
				dataTable = dataSet.Tables[0];
			}
		}
		return dataTable;
	}

	private void InitUsersAndGroupsSwapper()
	{
		Guid[] projUids = new Guid[1] { _projectUID.Value };
		bool flag = base.PjContext.PSI.PWAWebService.ResourceReadResourceCountUsingCategoryPermissionCheck(usersOnly: true, projUids) > 1000;
		idSwpUsersAndGroups.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_CATEGORIES_AVAILABLE_USERS_AND_GROUPS"));
		idSwpUsersAndGroups.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_CATEGORIES_USERS_AND_GROUPS_WITH_PERMISSIONS"));
		idSwpUsersAndGroups.ListWidth = "15em";
		idSwpUsersAndGroups.AlphaListID = "usersAndGroups_Alpha";
		idSwpUsersAndGroups.BetaListID = "usersAndGroups_Beta";
		RenameSwapperButtons(idSwpUsersAndGroups);
		ResourceDataSet resourceDataSet = ((!flag) ? base.PjContext.PSI.PWAWebService.ResourceReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter.All, projUids) : new ResourceDataSet());
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		int ordinal = dataTable.Columns.Add("VALUE", typeof(string)).Ordinal;
		int ordinal2 = dataTable.Columns.Add("NAME", typeof(string)).Ordinal;
		DataTable dataTable2 = new DataTable();
		dataTable2.Locale = CultureInfo.InvariantCulture;
		ordinal = dataTable2.Columns.Add("VALUE", typeof(string)).Ordinal;
		ordinal2 = dataTable2.Columns.Add("NAME", typeof(string)).Ordinal;
		_groupGuids = PSDBUtility.GuidArrayToCommaDelimitedString(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(_securityGroupsDS.SecurityGroups, "WSEC_GRP_UID"));
		if (!flag)
		{
			foreach (SecurityGroupsDataSet.SecurityGroupsRow row in _securityGroupsDS.SecurityGroups.Rows)
			{
				DataRow dataRow = dataTable2.NewRow();
				dataRow[ordinal2] = "*" + row.WSEC_GRP_NAME;
				dataRow[ordinal] = row.WSEC_GRP_UID;
				dataTable2.Rows.Add(dataRow);
			}
			foreach (ResourceDataSet.ResourcesRow row2 in resourceDataSet.Resources.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2[ordinal2] = row2.RES_NAME ?? "";
				dataRow2[ordinal] = row2.RES_UID;
				dataTable2.Rows.Add(dataRow2);
			}
		}
		if (_usersAndGroups.Count > 0)
		{
			foreach (Guid usersAndGroup in _usersAndGroups)
			{
				if (_groups.Contains(usersAndGroup))
				{
					if (!flag)
					{
						DataRow[] array = dataTable2.Select(PJUtility.FormatString("{0} = '{1}'", "VALUE", usersAndGroup.ToString()));
						if (array.Length > 0)
						{
							dataTable.ImportRow(array[0]);
							array[0].Delete();
						}
					}
					else
					{
						if (_formData.Groups.Count <= 0)
						{
							continue;
						}
						foreach (Guid group in _formData.Groups)
						{
							SecurityGroupsDataSet.SecurityGroupsRow[] array2 = (SecurityGroupsDataSet.SecurityGroupsRow[])_securityGroupsDS.SecurityGroups.Select(PJUtility.FormatString("{0}='{1}'", "WSEC_GRP_UID", group));
							if (array2.Length > 0)
							{
								DataRow dataRow3 = dataTable.NewRow();
								dataRow3[ordinal2] = "*" + array2[0].WSEC_GRP_NAME;
								dataRow3[ordinal] = array2[0].WSEC_GRP_UID;
								dataTable.Rows.Add(dataRow3);
							}
						}
					}
				}
				else if (!flag)
				{
					DataRow[] array3 = dataTable2.Select(PJUtility.FormatString("{0} = '{1}'", "VALUE", usersAndGroup.ToString()));
					if (array3.Length > 0)
					{
						dataTable.ImportRow(array3[0]);
						array3[0].Delete();
					}
				}
				else
				{
					if (_formData.Users.Count <= 0)
					{
						continue;
					}
					Guid[] array4 = new Guid[_formData.Users.Count];
					_formData.Users.CopyTo(array4);
					if (array4 == null)
					{
						continue;
					}
					ResourceDataSet resourceDataSet2 = base.PjContext.PSI.PWAWebService.ResourceUserGuidsToNames(array4);
					foreach (ResourceDataSet.ResourcesRow row3 in resourceDataSet2.Resources.Rows)
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4[ordinal2] = row3.RES_NAME ?? "";
						dataRow4[ordinal] = row3.RES_UID;
						dataTable.Rows.Add(dataRow4);
					}
				}
			}
		}
		_bOneOrMoreUserGroupSelected = dataTable.Rows.Count > 0;
		ItemSwapper.SetSortedSource(dataTable2, "NAME", idSwpUsersAndGroups.AlphaSelect);
		idSwpUsersAndGroups.AlphaSelect.DataTextField = "NAME";
		idSwpUsersAndGroups.AlphaSelect.DataValueField = "VALUE";
		ItemSwapper.SetSortedSource(dataTable, "NAME", idSwpUsersAndGroups.BetaSelect);
		idSwpUsersAndGroups.BetaSelect.DataTextField = "NAME";
		idSwpUsersAndGroups.BetaSelect.DataValueField = "VALUE";
		idSwpUsersAndGroups.BetaSelect.Multiple = false;
		idSwpUsersAndGroups.EnableFiltering = flag;
		idSwpUsersAndGroups.FilterPSICallIsPwaWebMethod = true;
		idSwpUsersAndGroups.FilterPSIMethod = "AdminReadFilteredUsersAndGroups";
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

	private void AddClientIDReferences()
	{
		AddClientIDReference(chkOpen);
		AddClientIDReference(chkSave);
		AddClientIDReference(chkPublish);
		AddClientIDReference(chkViewSummary);
		AddClientIDReference(chkViewDetails);
		AddClientIDReference(chkViewWorkspace);
		AddClientIDReference(chkEditSummaryFields);
		AddClientIDReference(_hiddenProjectUID);
		AddClientIDReference(_hiddenMode);
		AddClientIDReference(_hiddenUsersAndGroups);
		AddClientIDReference(_hiddenReturnLocation);
		AddClientIDReference(idSwpUsersAndGroups);
	}
}
