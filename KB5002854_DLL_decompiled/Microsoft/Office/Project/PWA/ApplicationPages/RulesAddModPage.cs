using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class RulesAddModPage : PJWebPage
{
	protected Button idSaveBtn;

	protected Button idCancelBtn;

	protected Button idSaveBtnTop;

	protected Button idCancelBtnTop;

	protected TextBox _ruleName;

	protected TextBox _ruleDescription;

	protected CheckBox _ruleApplyAutomatically;

	protected CheckBox _ruleAutomaticallyPublish;

	protected CheckBox _requestTypeAllNewTaskAndAssignments;

	protected CheckBox _requestTypeAllDelegatorRequests;

	protected CheckBox _requestTypeAllTaskUpdates;

	protected CheckBox _requestTypeAllDeleteRequests;

	protected RadioButton _taskUpdateSettingsAllUpdates;

	protected RadioButton _taskUpdateSettingsWhereFieldMatchesField;

	protected RadioButton _taskUpdateSettingsWhereFieldMatchesStatic;

	protected CustomValidator _staticInputValueValidator;

	protected DropDownList _FieldMatchingFieldCriteriaField;

	protected DropDownList _FieldMatchingFieldCriteriaOp;

	protected DropDownList _FieldMatchingFieldCriteriaValue;

	protected DropDownList _FieldMatchingStaticCriteriaField;

	protected DropDownList _FieldMatchingStaticCriteriaOp;

	protected TextBox _FieldMatchingStaticCriteriaValue;

	protected ItemSwapper _projectsItemSwapper;

	protected RadioButton _projectsAllCurrentAndFuture;

	protected RadioButton _projectsSpecifiedOnly;

	protected CheckBox _projectsAllFuture;

	protected ItemSwapper _resourcesItemSwapper;

	protected RadioButton _resourcesAllCurrentAndFuture;

	protected RadioButton _resourcesSpecifiedOnly;

	protected CheckBox _resourcesAllFuture;

	protected ItemSwapper _delegationItemSwapper;

	protected RadioButton _delegationAllCurrentAndFuture;

	protected RadioButton _delegationSpecifiedOnly;

	protected CheckBox _delegationAllFuture;

	protected HtmlInputHidden _projectsList;

	protected HtmlInputHidden _resourcesList;

	protected HtmlInputHidden _delegationsList;

	protected HtmlInputHidden _fieldDBCompareSelection;

	protected HtmlInputHidden _opDBCompareSelection;

	protected HtmlInputHidden _valueDBCompareSelection;

	protected HtmlInputHidden _fieldTextCompareSelection;

	protected HtmlInputHidden _opTextCompareSelection;

	protected HtmlInputHidden _staticFieldValueType;

	protected HtmlInputHidden _isUpdate;

	protected HtmlInputHidden _updateUID;

	private RulesDataSet _updateDS;

	private Guid _field1UID;

	private int _operator;

	private bool _doSave;

	private bool _doCancel;

	private TextConverter _tc;

	protected bool IsUpdate
	{
		get
		{
			return _isUpdate.Value == "update";
		}
		set
		{
			if (value)
			{
				_isUpdate.Value = "update";
			}
			else
			{
				_isUpdate.Value = "";
			}
		}
	}

	protected Guid UpdateUID
	{
		get
		{
			if (_updateUID.Value != null)
			{
				return new Guid(_updateUID.Value);
			}
			return Guid.Empty;
		}
	}

	protected int ConditionType
	{
		get
		{
			if (_updateDS == null)
			{
				return 0;
			}
			if (_updateDS.Rules[0].IsRULE_CONDITION_TYPENull())
			{
				return 0;
			}
			return _updateDS.Rules[0].RULE_CONDITION_TYPE;
		}
	}

	protected Guid Field1UID
	{
		get
		{
			if (_updateDS == null && _field1UID == Guid.Empty)
			{
				return Guid.Empty;
			}
			if (_field1UID != Guid.Empty)
			{
				return _field1UID;
			}
			if (_updateDS.Rules[0].IsRULE_FIELD1_UIDNull())
			{
				return Guid.Empty;
			}
			return _updateDS.Rules[0].RULE_FIELD1_UID;
		}
	}

	protected Guid Field2UID
	{
		get
		{
			if (_updateDS == null)
			{
				return Guid.Empty;
			}
			if (_updateDS.Rules[0].IsRULE_FIELD2_UIDNull())
			{
				return Guid.Empty;
			}
			return _updateDS.Rules[0].RULE_FIELD2_UID;
		}
	}

	protected int Operator
	{
		get
		{
			if (_updateDS == null)
			{
				return _operator;
			}
			if (_updateDS.Rules[0].IsRULE_OPERATORNull())
			{
				return 0;
			}
			return _updateDS.Rules[0].RULE_OPERATOR;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.RulesAddMod;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RULESADDMOD");
		InitTextConverter();
		AddClientIDReferences();
		InitEventMarkers();
		InitializeButtonsAndValidators();
		PJContext current = PJContext.Current;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_isUpdate.Value = ((Page)(object)this).Request["operation"];
			_updateUID.Value = ((Page)(object)this).Request["rowid"];
			if (IsUpdate)
			{
				base.PjContext.TryPSITag(1979481u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
				{
					_updateDS = psi.PWAWebService.RulesReadRule(UpdateUID);
				}, delegate
				{
					IsUpdate = false;
				}, () => false);
			}
			InitializePageControls(current);
		}
		InitializeProjectsItemSwapper(current);
		InitializeResourcesItemSwapper(current);
		InitializeDelegationItemSwapper(current);
		((Control)(object)this).DataBind();
		LogUserEngagement("RulesAddMod");
	}

	private void InitTextConverter()
	{
		_tc = new TextConverter(base.PjContext);
		_tc.SetCurrency(PJContext.Current.ServerCurrency);
		_tc.Duration.DefaultFormat = DurationFormatType.Days;
		_tc.Percent.ValidateRange = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		if (_doCancel)
		{
			base.PjContext.RedirectPWAPage("rules/rules.aspx");
		}
		else if (_doSave)
		{
			Save();
		}
	}

	private void InitEventMarkers()
	{
		_doSave = false;
		_doCancel = false;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idSaveBtn);
		AddClientIDReference(idCancelBtn);
		AddClientIDReference(idSaveBtnTop);
		AddClientIDReference(idCancelBtnTop);
		AddClientIDReference(_ruleName);
		AddClientIDReference(_ruleDescription);
		AddClientIDReference(_ruleApplyAutomatically);
		AddClientIDReference(_ruleAutomaticallyPublish);
		AddClientIDReference(_projectsList);
		AddClientIDReference(_resourcesList);
		AddClientIDReference(_delegationsList);
		AddClientIDReference(_staticFieldValueType);
		AddClientIDReference(_requestTypeAllNewTaskAndAssignments);
		AddClientIDReference(_requestTypeAllDelegatorRequests);
		AddClientIDReference(_requestTypeAllTaskUpdates);
		AddClientIDReference(_requestTypeAllDeleteRequests);
		AddClientIDReference(_taskUpdateSettingsAllUpdates);
		AddClientIDReference(_taskUpdateSettingsWhereFieldMatchesField);
		AddClientIDReference(_taskUpdateSettingsWhereFieldMatchesStatic);
		AddClientIDReference(_FieldMatchingFieldCriteriaField);
		AddClientIDReference(_FieldMatchingFieldCriteriaOp);
		AddClientIDReference(_FieldMatchingFieldCriteriaValue);
		AddClientIDReference(_FieldMatchingStaticCriteriaField);
		AddClientIDReference(_FieldMatchingStaticCriteriaOp);
		AddClientIDReference(_FieldMatchingStaticCriteriaValue);
		AddClientIDReference(_staticInputValueValidator);
		AddClientIDReference(_projectsAllCurrentAndFuture);
		AddClientIDReference(_projectsSpecifiedOnly);
		AddClientIDReference(_projectsAllFuture);
		AddClientIDReference(_resourcesAllCurrentAndFuture);
		AddClientIDReference(_resourcesSpecifiedOnly);
		AddClientIDReference(_resourcesAllFuture);
		AddClientIDReference(_delegationAllCurrentAndFuture);
		AddClientIDReference(_delegationSpecifiedOnly);
		AddClientIDReference(_delegationAllFuture);
		AddClientIDReference(_fieldDBCompareSelection);
		AddClientIDReference(_opDBCompareSelection);
		AddClientIDReference(_valueDBCompareSelection);
		AddClientIDReference(_fieldTextCompareSelection);
		AddClientIDReference(_opTextCompareSelection);
		AddClientIDReference(_isUpdate);
		AddClientIDReference(_updateUID);
	}

	private void InitializeButtonsAndValidators()
	{
		idSaveBtnTop.AccessKey = "S";
		idCancelBtnTop.AccessKey = "C";
		_ruleName.AccessKey = "N";
		_ruleDescription.AccessKey = "D";
		_FieldMatchingFieldCriteriaField.AccessKey = "F";
		_FieldMatchingFieldCriteriaOp.AccessKey = "O";
		_FieldMatchingFieldCriteriaValue.AccessKey = "V";
		_FieldMatchingStaticCriteriaField.AccessKey = "F";
		_FieldMatchingStaticCriteriaOp.AccessKey = "O";
		_FieldMatchingStaticCriteriaValue.AccessKey = "V";
		idSaveBtn.AccessKey = "S";
		idCancelBtn.AccessKey = "C";
		_staticInputValueValidator.SetFocusOnError = true;
		_staticInputValueValidator.ServerValidate += _staticInputValueValidator_ServerValidate;
		_staticInputValueValidator.Display = ValidatorDisplay.Static;
		_staticInputValueValidator.ValidateEmptyText = true;
		idSaveBtnTop.CausesValidation = true;
		idCancelBtnTop.CausesValidation = false;
		idSaveBtn.CausesValidation = true;
		idCancelBtn.CausesValidation = false;
	}

	private void InitializePageControls(PJContext ctx)
	{
		_ruleDescription.TextMode = TextBoxMode.MultiLine;
		_ruleDescription.Rows = 3;
		_ruleDescription.MaxLength = 1000;
		if (IsUpdate)
		{
			InitFieldsForUpdate(ctx);
		}
		else
		{
			InitFieldsForCreate(ctx);
		}
	}

	private RulesFieldListDataSet.RulesFieldListRow GetFieldMetadata(Guid fieldUID)
	{
		RulesFieldListDataSet.RulesFieldListRow fieldMetadata = null;
		base.PjContext.TryPSITag(1979482u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			RulesFieldListDataSet rulesFieldListDataSet = psi.PWAWebService.RulesReadRulesFieldList(base.PjContext.PageLCID);
			fieldMetadata = rulesFieldListDataSet.RulesFieldList.FindByMD_PROP_UIDFIELD_SOURCE(fieldUID, 1);
			if (fieldMetadata == null)
			{
				fieldMetadata = rulesFieldListDataSet.RulesFieldList.FindByMD_PROP_UIDFIELD_SOURCE(fieldUID, 0);
			}
			if (fieldMetadata == null)
			{
				fieldMetadata = rulesFieldListDataSet.RulesFieldList.FindByMD_PROP_UIDFIELD_SOURCE(fieldUID, 2);
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
		return fieldMetadata;
	}

	private void InitFieldsForUpdate(PJContext ctx)
	{
		RulesDataSet.RulesRow rulesRow = _updateDS.Rules[0];
		_ruleName.Text = rulesRow.RULE_NAME;
		_ruleDescription.Text = (rulesRow.IsRULE_DESCRIPTIONNull() ? "" : rulesRow.RULE_DESCRIPTION);
		_ruleApplyAutomatically.Checked = rulesRow.RULE_IS_AUTOMATIC;
		_ruleAutomaticallyPublish.Checked = rulesRow["RULE_AUTOMATIC_PUBLISH"] != DBNull.Value && rulesRow.RULE_AUTOMATIC_PUBLISH;
		_requestTypeAllNewTaskAndAssignments.Checked = (rulesRow.RULE_TYPE & 1) > 0;
		_requestTypeAllDelegatorRequests.Checked = (rulesRow.RULE_TYPE & 2) > 0;
		_requestTypeAllDeleteRequests.Checked = (rulesRow.RULE_TYPE & 8) > 0;
		_requestTypeAllTaskUpdates.Checked = (rulesRow.RULE_TYPE & 4) > 0;
		_taskUpdateSettingsAllUpdates.Checked = rulesRow.RULE_CONDITION_TYPE == 0;
		_taskUpdateSettingsWhereFieldMatchesStatic.Checked = rulesRow.RULE_CONDITION_TYPE == 1;
		_taskUpdateSettingsWhereFieldMatchesField.Checked = rulesRow.RULE_CONDITION_TYPE == 2;
		if (_taskUpdateSettingsWhereFieldMatchesStatic.Checked)
		{
			if (_updateDS.Rules[0].IsRULE_VALTYPENull())
			{
				AddPageError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_INVALID_RULE_BAD_VALTYPE"));
			}
			else
			{
				try
				{
					Rules.ValueType rULE_VALTYPE = (Rules.ValueType)_updateDS.Rules[0].RULE_VALTYPE;
					RulesFieldListDataSet.RulesFieldListRow fieldMetadata = GetFieldMetadata(_updateDS.Rules[0].RULE_FIELD1_UID);
					if (fieldMetadata == null)
					{
						AddPageError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_INVALID_RULE_NULL_RULE_FIELD1"));
					}
					else
					{
						ConversionType mD_PROP_TYPE_ENUM = (ConversionType)fieldMetadata.MD_PROP_TYPE_ENUM;
						switch (rULE_VALTYPE)
						{
						case Rules.ValueType.DateType:
							if (rulesRow.IsRULE_DATE_VALNull())
							{
								AddPageError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_INVALID_RULE_BAD_RULE_DATE_VAL"));
							}
							else
							{
								_FieldMatchingStaticCriteriaValue.Text = _tc.ToString(mD_PROP_TYPE_ENUM, rulesRow.RULE_DATE_VAL);
							}
							break;
						case Rules.ValueType.DoubleType:
							if (rulesRow.IsRULE_DECIMAL_VALNull())
							{
								AddPageError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_INVALID_RULE_BAD_RULE_DECIMAL_VAL"));
							}
							else
							{
								_FieldMatchingStaticCriteriaValue.Text = _tc.ToString(mD_PROP_TYPE_ENUM, rulesRow.RULE_DECIMAL_VAL);
							}
							break;
						case Rules.ValueType.IntType:
						case Rules.ValueType.BoolType:
							if (rulesRow.IsRULE_INT_VALNull())
							{
								AddPageError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_INVALID_RULE_BAD_RULE_INT_VAL"));
							}
							else
							{
								_FieldMatchingStaticCriteriaValue.Text = _tc.ToString(mD_PROP_TYPE_ENUM, rulesRow.RULE_INT_VAL);
							}
							break;
						case Rules.ValueType.StringType:
							if (rulesRow.IsRULE_VARCHAR_VALNull())
							{
								AddPageError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_INVALID_RULE_BAD_RULE_VARCHAR_VAL"));
							}
							else
							{
								_FieldMatchingStaticCriteriaValue.Text = _tc.ToString(mD_PROP_TYPE_ENUM, rulesRow.RULE_VARCHAR_VAL);
							}
							break;
						}
					}
				}
				catch (SoapException e)
				{
					AddPageError(new PSClientError(e));
				}
			}
		}
		_projectsAllCurrentAndFuture.Checked = rulesRow.RULE_IS_EXCL_PROJECT && _updateDS.RulesLists.Select(string.Format(CultureInfo.InvariantCulture, "ITEM_TYPE = {0}", new object[1] { 0 })).Length == 0;
		_projectsSpecifiedOnly.Checked = !_projectsAllCurrentAndFuture.Checked;
		_projectsAllFuture.Checked = rulesRow.RULE_IS_EXCL_PROJECT;
		if (_projectsAllCurrentAndFuture.Checked)
		{
			_projectsItemSwapper.AlphaSelect.DataSource = ReadProjectsAlphaListForCreate(ctx);
			_projectsItemSwapper.BetaSelect.DataSource = null;
		}
		else
		{
			_projectsItemSwapper.AlphaSelect.DataSource = ReadProjectsAlphaListForUpdate(_updateDS, ctx);
			_projectsItemSwapper.BetaSelect.DataSource = ReadProjectsBetaListForUpdate(_updateDS, ctx);
		}
		_resourcesAllCurrentAndFuture.Checked = rulesRow.RULE_IS_EXCL_RESOURCE && _updateDS.RulesLists.Select(string.Format(CultureInfo.InvariantCulture, "ITEM_TYPE = {0}", new object[1] { 1 })).Length == 0;
		_resourcesSpecifiedOnly.Checked = !_resourcesAllCurrentAndFuture.Checked;
		_resourcesAllFuture.Checked = rulesRow.RULE_IS_EXCL_RESOURCE;
		if (_resourcesAllCurrentAndFuture.Checked)
		{
			_resourcesItemSwapper.AlphaSelect.DataSource = ReadResourcesAlphaListForCreate(ctx);
			_resourcesItemSwapper.BetaSelect.DataSource = null;
		}
		else
		{
			_resourcesItemSwapper.AlphaSelect.DataSource = ReadResourcesAlphaListForUpdate(_updateDS, ctx);
			_resourcesItemSwapper.BetaSelect.DataSource = ReadResourcesBetaListForUpdate(_updateDS, ctx);
		}
		_delegationAllCurrentAndFuture.Checked = rulesRow.RULE_IS_EXCL_DELEGATEE && _updateDS.RulesLists.Select(string.Format(CultureInfo.InvariantCulture, "ITEM_TYPE = {0}", new object[1] { 2 })).Length == 0;
		_delegationSpecifiedOnly.Checked = !_delegationAllCurrentAndFuture.Checked;
		_delegationAllFuture.Checked = rulesRow.RULE_IS_EXCL_DELEGATEE;
		if (_delegationAllCurrentAndFuture.Checked)
		{
			_delegationItemSwapper.AlphaSelect.DataSource = ReadResourcesAlphaListForCreate(ctx);
			_delegationItemSwapper.BetaSelect.DataSource = null;
		}
		else
		{
			_delegationItemSwapper.AlphaSelect.DataSource = ReadDelegateeAlphaListForUpdate(_updateDS, ctx);
			_delegationItemSwapper.BetaSelect.DataSource = ReadDelegateeBetaListForUpdate(_updateDS, ctx);
		}
	}

	private void InitFieldsForCreate(PJContext ctx)
	{
		_requestTypeAllTaskUpdates.Checked = true;
		_taskUpdateSettingsAllUpdates.Checked = true;
		_projectsAllCurrentAndFuture.Checked = true;
		_resourcesAllCurrentAndFuture.Checked = true;
		_delegationAllCurrentAndFuture.Checked = true;
		_projectsItemSwapper.AlphaSelect.DataSource = ReadProjectsAlphaListForCreate(ctx);
		_resourcesItemSwapper.AlphaSelect.DataSource = ReadResourcesAlphaListForCreate(ctx);
		_delegationItemSwapper.AlphaSelect.DataSource = ReadResourcesAlphaListForCreate(ctx);
		_projectsItemSwapper.BetaSelect.DataSource = null;
		_resourcesItemSwapper.BetaSelect.DataSource = null;
		_delegationItemSwapper.BetaSelect.DataSource = null;
	}

	private void InitializeProjectsItemSwapper(PJContext ctx)
	{
		_projectsItemSwapper.ShowRemoveAllButton = true;
		_projectsItemSwapper.ShowBetaUpDownButtons = false;
		_projectsItemSwapper.ShowRestoreAllButton = true;
		_projectsItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_AVAILABLE_PROJECTS_TEXT"));
		_projectsItemSwapper.LblAlphaList.AccessKey = "$";
		_projectsItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_SELECTED_PROJECTS_TEXT"));
		_projectsItemSwapper.LblBetaList.AccessKey = "$";
		_projectsItemSwapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TEXT");
		_projectsItemSwapper.BtnRestoreAll.Attributes.Add("accesskey", "L");
		_projectsItemSwapper.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		_projectsItemSwapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TEXT");
		_projectsItemSwapper.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		_projectsItemSwapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TEXT");
		_projectsItemSwapper.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		_projectsItemSwapper.BtnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TEXT");
		_projectsItemSwapper.BtnRemoveAll.Attributes.Add("accesskey", "D");
		_projectsItemSwapper.BtnRemoveAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TOOLTIP"));
	}

	private void InitializeResourcesItemSwapper(PJContext ctx)
	{
		_resourcesItemSwapper.ShowRemoveAllButton = true;
		_resourcesItemSwapper.ShowBetaUpDownButtons = false;
		_resourcesItemSwapper.ShowRestoreAllButton = true;
		_resourcesItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_AVAILABLE_RESOURCES_TEXT"));
		_resourcesItemSwapper.LblAlphaList.AccessKey = "$";
		_resourcesItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_SELECTED_RESOURCES_TEXT"));
		_resourcesItemSwapper.LblBetaList.AccessKey = "$";
		_resourcesItemSwapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TEXT");
		_resourcesItemSwapper.BtnRestoreAll.Attributes.Add("accesskey", "L");
		_resourcesItemSwapper.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		_resourcesItemSwapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TEXT");
		_resourcesItemSwapper.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		_resourcesItemSwapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TEXT");
		_resourcesItemSwapper.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		_resourcesItemSwapper.BtnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TEXT");
		_resourcesItemSwapper.BtnRemoveAll.Attributes.Add("accesskey", "D");
		_resourcesItemSwapper.BtnRemoveAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TOOLTIP"));
	}

	private void InitializeDelegationItemSwapper(PJContext ctx)
	{
		_delegationItemSwapper.ShowRemoveAllButton = true;
		_delegationItemSwapper.ShowBetaUpDownButtons = false;
		_delegationItemSwapper.ShowRestoreAllButton = true;
		_delegationItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_AVAILABLE_RESOURCES_TEXT"));
		_delegationItemSwapper.LblAlphaList.AccessKey = "$";
		_delegationItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_SELECTED_RESOURCES_TEXT"));
		_delegationItemSwapper.LblBetaList.AccessKey = "$";
		_delegationItemSwapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TEXT");
		_delegationItemSwapper.BtnRestoreAll.Attributes.Add("accesskey", "L");
		_delegationItemSwapper.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		_delegationItemSwapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TEXT");
		_delegationItemSwapper.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		_delegationItemSwapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TEXT");
		_delegationItemSwapper.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		_delegationItemSwapper.BtnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TEXT");
		_delegationItemSwapper.BtnRemoveAll.Attributes.Add("accesskey", "D");
		_delegationItemSwapper.BtnRemoveAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TOOLTIP"));
	}

	private DataTable ReadProjectsAlphaListForCreate(PJContext ctx)
	{
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979483u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = psi.PWAWebService.RulesGetProjectsForOwner();
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadResourcesAlphaListForCreate(PJContext ctx)
	{
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979484u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = psi.PWAWebService.RulesGetMgrResourcesOrderByName();
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadProjectsAlphaListForUpdate(RulesDataSet ds, PJContext ctx)
	{
		RulesDataSet.RulesRow ruleRow = ds.Rules[0];
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979485u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = (ruleRow.RULE_IS_EXCL_PROJECT ? psi.PWAWebService.RulesReadProjectsForRule(UpdateUID) : psi.PWAWebService.RulesReadRevertedProjectsForRule(UpdateUID));
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadResourcesAlphaListForUpdate(RulesDataSet ds, PJContext ctx)
	{
		RulesDataSet.RulesRow ruleRow = ds.Rules[0];
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979486u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = (ruleRow.RULE_IS_EXCL_RESOURCE ? psi.PWAWebService.RulesReadResourcesForRule(UpdateUID) : psi.PWAWebService.RulesReadRevertedResourcesForRule(UpdateUID));
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadDelegateeAlphaListForUpdate(RulesDataSet ds, PJContext ctx)
	{
		RulesDataSet.RulesRow ruleRow = ds.Rules[0];
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979487u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = (ruleRow.RULE_IS_EXCL_DELEGATEE ? psi.PWAWebService.RulesReadDelegToResourcesForRule(UpdateUID) : psi.PWAWebService.RulesReadRevertedDelegToResourcesForRule(UpdateUID));
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadProjectsBetaListForUpdate(RulesDataSet ds, PJContext ctx)
	{
		RulesDataSet.RulesRow ruleRow = ds.Rules[0];
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979488u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = (ruleRow.RULE_IS_EXCL_PROJECT ? psi.PWAWebService.RulesReadRevertedProjectsForRule(UpdateUID) : psi.PWAWebService.RulesReadProjectsForRule(UpdateUID));
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadResourcesBetaListForUpdate(RulesDataSet ds, PJContext ctx)
	{
		RulesDataSet.RulesRow ruleRow = ds.Rules[0];
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979489u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = (ruleRow.RULE_IS_EXCL_RESOURCE ? psi.PWAWebService.RulesReadRevertedResourcesForRule(UpdateUID) : psi.PWAWebService.RulesReadResourcesForRule(UpdateUID));
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	private DataTable ReadDelegateeBetaListForUpdate(RulesDataSet ds, PJContext ctx)
	{
		RulesDataSet.RulesRow ruleRow = ds.Rules[0];
		DataSet sourceData = null;
		base.PjContext.TryPSITag(1979490u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			sourceData = (ruleRow.RULE_IS_EXCL_DELEGATEE ? psi.PWAWebService.RulesReadRevertedDelegToResourcesForRule(UpdateUID) : psi.PWAWebService.RulesReadDelegToResourcesForRule(UpdateUID));
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(null, err);
		}, () => false);
		return CreateItemSwapperList(sourceData);
	}

	protected void CreateFieldListArrayVariables()
	{
		((Page)(object)this).Response.Write("var fieldNames = new Array;\r\n\t");
		((Page)(object)this).Response.Write("var fieldTypes = new Array;\r\n\t");
	}

	protected void CreateStringValueTable(Collection<string> values, Collection<string> types)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("var fieldCount = {0};\r\n\t", values.Count);
		stringBuilder.AppendLine("\t");
		for (int i = 0; i < values.Count; i++)
		{
			stringBuilder.AppendFormat("fieldNames[{0}]= \"{1}\"; \r\n\t", i.ToString(CultureInfo.InvariantCulture), SPHttpUtility.HtmlEncode(values[i]));
			stringBuilder.AppendFormat("fieldTypes[{0}]= \"{1}\"; \r\n\t", i.ToString(CultureInfo.InvariantCulture), types[i]);
		}
		stringBuilder.AppendLine("\t");
		((Page)(object)this).Response.Write(stringBuilder.ToString());
	}

	protected void InitializeFieldLists()
	{
		Collection<string> collection = new Collection<string>();
		Collection<string> collection2 = new Collection<string>();
		RulesFieldListDataSet rulesFieldListDataSet = base.PjContext.PSI.PWAWebService.RulesReadRulesFieldList(base.PjContext.PageLCID);
		DataView dataView = new DataView(rulesFieldListDataSet.RulesFieldList, null, "MD_PROP_NAME", DataViewRowState.CurrentRows);
		foreach (DataRowView item3 in dataView)
		{
			string item = (string)item3["MD_PROP_NAME"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(item3["MD_PROP_UID"].ToString());
			stringBuilder.Append(",");
			stringBuilder.Append(item3["MD_PROP_TYPE_ENUM"].ToString());
			stringBuilder.Append(",");
			stringBuilder.Append(item3["FIELD_SOURCE"].ToString());
			stringBuilder.Append(",");
			stringBuilder.Append(item3["VALIDATION_TYPE"].ToString());
			string item2 = stringBuilder.ToString();
			stringBuilder = null;
			collection.Add(item);
			collection2.Add(item2);
		}
		CreateStringValueTable(collection, collection2);
	}

	protected void SaveButton_OnClick(object sender, EventArgs e)
	{
		_doSave = true;
	}

	protected void CancelButton_OnClick(object sender, EventArgs e)
	{
		_doCancel = true;
	}

	private void _staticInputValueValidator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		if (string.IsNullOrEmpty(_fieldTextCompareSelection.Value))
		{
			string[] array = _fieldTextCompareSelection.Value.Split(',');
			_field1UID = new Guid(array[0]);
		}
		_operator = ((!string.IsNullOrEmpty(_opTextCompareSelection.Value)) ? int.Parse(_opTextCompareSelection.Value, Thread.CurrentThread.CurrentCulture) : 0);
		if (_requestTypeAllTaskUpdates.Checked && _taskUpdateSettingsWhereFieldMatchesStatic.Checked)
		{
			ConversionType type = (ConversionType)int.Parse(_staticFieldValueType.Value, Thread.CurrentThread.CurrentCulture);
			args.IsValid = _tc.TryParse(type, args.Value, out var _, out var localizedErrorMessage);
			_staticInputValueValidator.ErrorMessage = localizedErrorMessage;
		}
		else
		{
			args.IsValid = true;
		}
	}

	private void Save()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		Guid ruleUID = PSUtility.NewSequentialUid();
		RulesDataSet ds = new RulesDataSet();
		CreateRule(ds, ruleUID);
		CreateRuleList(ds, ruleUID);
		base.PjContext.TryPSITag(1979491u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (IsUpdate)
			{
				psi.PWAWebService.RulesReplaceRule(UpdateUID, ds);
			}
			else
			{
				psi.PWAWebService.RulesCreateRules(ds);
			}
			base.PjContext.RedirectPWAPage("rules/rules.aspx");
		}, delegate(PSI psi, PSClientError err)
		{
			PrepareError(PJUtility.GetLocalizedString("RULES_RULESADDMOD_ERR_HEADER"), err);
		}, () => false);
	}

	private void CreateRule(RulesDataSet ds, Guid ruleUID)
	{
		PJContext current = PJContext.Current;
		RulesDataSet.RulesRow rulesRow = ds.Rules.NewRulesRow();
		rulesRow.RULE_UID = ruleUID;
		rulesRow.RES_UID_MGR = current.UserGuid;
		rulesRow.RULE_NAME = _ruleName.Text;
		rulesRow.RULE_DESCRIPTION = _ruleDescription.Text;
		rulesRow.RULE_IS_AUTOMATIC = _ruleApplyAutomatically.Checked;
		rulesRow.RULE_AUTOMATIC_PUBLISH = _ruleAutomaticallyPublish.Checked;
		rulesRow.RULE_TYPE = GetRuleType();
		rulesRow.RULE_IS_EXCL_PROJECT = !_projectsSpecifiedOnly.Checked || _projectsAllFuture.Checked;
		rulesRow.RULE_IS_EXCL_RESOURCE = !_resourcesSpecifiedOnly.Checked || _resourcesAllFuture.Checked;
		rulesRow.RULE_IS_EXCL_DELEGATEE = !_delegationSpecifiedOnly.Checked || _delegationAllFuture.Checked;
		rulesRow.RULE_CONDITION_TYPE = GetConditionType(rulesRow.RULE_TYPE);
		switch (rulesRow.RULE_CONDITION_TYPE)
		{
		case 0:
			rulesRow.SetRULE_FIELD1_UIDNull();
			rulesRow.SetRULE_FIELD2_UIDNull();
			rulesRow.SetRULE_OPERATORNull();
			rulesRow.SetRULE_VALTYPENull();
			rulesRow.SetRULE_INT_VALNull();
			rulesRow.SetRULE_DATE_VALNull();
			rulesRow.SetRULE_DECIMAL_VALNull();
			rulesRow.SetRULE_VARCHAR_VALNull();
			break;
		case 1:
		{
			string[] array = _fieldTextCompareSelection.Value.Split(',');
			Guid rULE_FIELD1_UID = new Guid(array[0]);
			int rULE_VALTYPE = int.Parse(array[1], Thread.CurrentThread.CurrentCulture);
			rulesRow.RULE_FIELD1_UID = rULE_FIELD1_UID;
			rulesRow.SetRULE_FIELD2_UIDNull();
			rulesRow.RULE_OPERATOR = int.Parse(_opTextCompareSelection.Value, Thread.CurrentThread.CurrentCulture);
			rulesRow.SetRULE_VARCHAR_VALNull();
			rulesRow.SetRULE_INT_VALNull();
			rulesRow.SetRULE_DATE_VALNull();
			rulesRow.SetRULE_DECIMAL_VALNull();
			object obj = _tc.Parse((ConversionType)rULE_VALTYPE, _FieldMatchingStaticCriteriaValue.Text);
			Type type = obj.GetType();
			if (type == typeof(bool))
			{
				bool flag = (bool)obj;
				rulesRow.RULE_INT_VAL = (flag ? 1 : 0);
				rulesRow.RULE_VALTYPE = 4;
			}
			else if (type == typeof(DateTime))
			{
				rulesRow.RULE_DATE_VAL = (DateTime)obj;
				rulesRow.RULE_VALTYPE = 2;
			}
			else if (type == typeof(double))
			{
				rulesRow.RULE_DECIMAL_VAL = (decimal)(double)obj;
				rulesRow.RULE_VALTYPE = 3;
			}
			else if (type == typeof(int))
			{
				rulesRow.RULE_INT_VAL = int.Parse(_FieldMatchingStaticCriteriaValue.Text, Thread.CurrentThread.CurrentCulture);
				rulesRow.RULE_VALTYPE = 1;
			}
			else if (type == typeof(string))
			{
				rulesRow.RULE_VARCHAR_VAL = _FieldMatchingStaticCriteriaValue.Text;
				rulesRow.RULE_VALTYPE = 0;
			}
			break;
		}
		case 2:
		{
			string[] array = _fieldDBCompareSelection.Value.Split(',');
			Guid rULE_FIELD1_UID = new Guid(array[0]);
			int rULE_VALTYPE = int.Parse(array[3], Thread.CurrentThread.CurrentCulture);
			string[] array2 = _valueDBCompareSelection.Value.Split(',');
			Guid rULE_FIELD2_UID = new Guid(array2[0]);
			rulesRow.RULE_FIELD1_UID = rULE_FIELD1_UID;
			rulesRow.RULE_FIELD2_UID = rULE_FIELD2_UID;
			rulesRow.RULE_VALTYPE = rULE_VALTYPE;
			rulesRow.RULE_OPERATOR = int.Parse(_opDBCompareSelection.Value, Thread.CurrentThread.CurrentCulture);
			rulesRow.SetRULE_INT_VALNull();
			rulesRow.SetRULE_DATE_VALNull();
			rulesRow.SetRULE_DECIMAL_VALNull();
			rulesRow.SetRULE_VARCHAR_VALNull();
			break;
		}
		}
		ds.Rules.AddRulesRow(rulesRow);
	}

	private void CreateRuleList(RulesDataSet ds, Guid ruleUID)
	{
		string[] array = _projectsList.Value.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = _resourcesList.Value.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array3 = _delegationsList.Value.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array4 = array;
		foreach (string g in array4)
		{
			RulesDataSet.RulesListsRow rulesListsRow = ds.RulesLists.NewRulesListsRow();
			rulesListsRow.RULE_UID = ruleUID;
			rulesListsRow.ITEM_TYPE = 0;
			rulesListsRow.ITEM_UID = new Guid(g);
			ds.RulesLists.AddRulesListsRow(rulesListsRow);
		}
		string[] array5 = array2;
		foreach (string g2 in array5)
		{
			RulesDataSet.RulesListsRow rulesListsRow = ds.RulesLists.NewRulesListsRow();
			rulesListsRow.RULE_UID = ruleUID;
			rulesListsRow.ITEM_TYPE = 1;
			rulesListsRow.ITEM_UID = new Guid(g2);
			ds.RulesLists.AddRulesListsRow(rulesListsRow);
		}
		string[] array6 = array3;
		foreach (string g3 in array6)
		{
			RulesDataSet.RulesListsRow rulesListsRow = ds.RulesLists.NewRulesListsRow();
			rulesListsRow.RULE_UID = ruleUID;
			rulesListsRow.ITEM_TYPE = 2;
			rulesListsRow.ITEM_UID = new Guid(g3);
			ds.RulesLists.AddRulesListsRow(rulesListsRow);
		}
	}

	private int GetConditionType(int ruleType)
	{
		Rules.ConditionType conditionType = Rules.ConditionType.ConditionTypeNone;
		if ((ruleType & 4) == 0)
		{
			return 0;
		}
		if (_taskUpdateSettingsWhereFieldMatchesField.Checked)
		{
			return 2;
		}
		if (_taskUpdateSettingsWhereFieldMatchesStatic.Checked)
		{
			return 1;
		}
		return 0;
	}

	private int GetRuleType()
	{
		Rules.RuleType ruleType = Rules.RuleType.RuleTypeNone;
		if (_requestTypeAllNewTaskAndAssignments.Checked)
		{
			ruleType |= Rules.RuleType.RuleTypeNewTaskAndAssignments;
		}
		if (_requestTypeAllDelegatorRequests.Checked)
		{
			ruleType |= Rules.RuleType.RuleTypeDelegations;
		}
		if (_requestTypeAllDeleteRequests.Checked)
		{
			ruleType |= Rules.RuleType.RuleTypeDeletes;
		}
		if (_requestTypeAllTaskUpdates.Checked)
		{
			ruleType |= Rules.RuleType.RuleTypeUpdateTasks;
		}
		return (int)ruleType;
	}

	private static DataTable CreateItemSwapperList(DataSet sourceData)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		if (sourceData != null)
		{
			for (int i = 0; i < sourceData.Tables[0].Rows.Count; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = sourceData.Tables[0].Rows[i][0];
				dataRow[1] = sourceData.Tables[0].Rows[i][1];
				dataRow[2] = false;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	private void PrepareError(string errHeader, PSClientError e)
	{
		if (errHeader != null)
		{
			SetPageErrorHeader(errHeader);
		}
		AddPageError(e);
	}
}
