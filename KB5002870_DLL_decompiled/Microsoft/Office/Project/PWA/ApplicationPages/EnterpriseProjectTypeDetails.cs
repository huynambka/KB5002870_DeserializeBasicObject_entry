using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class EnterpriseProjectTypeDetails : PJWebPage
{
	private class PDPInfo : IComparable<PDPInfo>
	{
		public Guid Uid { get; set; }

		public int ID { get; set; }

		public string Name { get; set; }

		public bool IsCreatePDP { get; set; }

		public int Position { get; set; }

		public int PageType { get; set; }

		public int CompareTo(PDPInfo PDP)
		{
			return Uid.CompareTo(PDP.Uid);
		}
	}

	private class WorkspaceInfo : IComparable<WorkspaceInfo>
	{
		private string name;

		private string title;

		private string languageId;

		public string NAME => name;

		public string TITLE => title;

		public string LANGUAGEID => languageId;

		public WorkspaceInfo(string n, string t, string l)
		{
			name = n;
			title = t;
			languageId = l;
		}

		public int CompareTo(WorkspaceInfo WI)
		{
			return title.CompareTo(WI.TITLE);
		}
	}

	protected WorkflowDataSet dsWorkflowDataSet;

	protected WorkflowDataSet WorkflowListDS;

	protected ProjectDataSet ProjectPlanListDS;

	protected WorkflowDataSet ExistingProjectTypesDS;

	protected string sProjectTypeUid;

	protected Guid projectTypeUid;

	protected string projectTypeName;

	protected string originalProjectTypeName;

	protected string originalProjectTypeDescription;

	protected string projectTypeNameTruncated;

	protected bool projectTypeIsNew;

	protected bool bShowAllPDPs;

	protected bool bManagedMode;

	protected byte autoCreateWeb;

	private List<PDPInfo> PDPList;

	private List<PDPInfo> ExistingPDPList;

	private List<WorkspaceInfo> WorkspaceList;

	private WorkflowDataSet.EnterpriseProjectTypeRow projectTypeRow;

	private List<Guid> DepartmentGuids;

	private Dictionary<Guid, string> DepartmentGuidNamesMap;

	private List<Guid> ExistingDep;

	protected string sExistingDepartmentNames;

	protected string sExistingDepartmentUids;

	protected string currency;

	protected char _listSeperator;

	protected HtmlInputHidden idError;

	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionSystemIdentificationData;

	protected InputFormSection idFormSectionSiteWorkflowAssociation;

	protected InputFormSection idFormSectionPlanTemplate;

	protected InputFormSection idFormSectionProjectId;

	protected InputFormSection idFormSectionProjectSiteLocation;

	protected TextBox idName;

	protected HtmlTextArea idDescription;

	protected TextBox idPrefix;

	protected TextBox idSeed;

	protected TextBox idPostfix;

	protected TextBox idMindigit;

	protected RegularExpressionValidator idPrefixValidator;

	protected RegularExpressionValidator idPostfixValidator;

	protected RangeValidator idSeedValidator;

	protected RangeValidator idMindigitValidator;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idSiteWorkflowAssociationUid;

	protected HtmlInputHidden idCreatePDPUid;

	protected HtmlInputHidden idCheckBoxDefault;

	protected HtmlInputHidden idCheckBoxVisibility;

	protected HtmlInputHidden idProjectPlanUid;

	protected HtmlInputHidden idWorkspaceUid;

	protected HtmlInputHidden idCheckBoxMakeLast;

	protected HtmlInputHidden idInsertBeforeProjectTypeUid;

	protected HtmlInputHidden idSelectedPDPValues;

	protected HtmlInputHidden idProjectSiteLanguageUid;

	protected HtmlInputHidden idCheckBoxProjectSiteUserSync;

	protected HtmlInputHidden idCheckBoxProjectSiteTaskSync;

	protected HtmlInputHidden idRadioAutoWeb;

	protected HtmlInputHidden idDataSet;

	protected HtmlInputHidden idWorkflowListDataSet;

	protected HtmlInputHidden idPDPListDataSet;

	protected HtmlInputHidden idExistingPDPListDataSet;

	protected HtmlInputHidden idProjectPlanDataSet;

	protected HtmlInputHidden idWorkspaceDataSet;

	protected HtmlInputHidden idExistingProjectTypesDataSet;

	protected HtmlInputHidden idDepartments;

	protected HtmlInputHidden idExistingDepartmentGuids;

	protected HtmlInputHidden idSelectedDepartmentGuids;

	protected TreePickerDropper DepartmentTreePicker;

	protected PWAButton BtnSaveTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnSaveBottom;

	protected PWAButton BtnCancelBottom;

	protected DropDownList cboWorkflows;

	protected DropDownList cboCreatePDPs;

	protected CheckBox chkDefault;

	protected Literal litCurrentDefaultProjectType;

	protected Literal litDefaultExplanation;

	protected DropDownList cboProjectPlans;

	protected DropDownList cboWorkspaces;

	protected CheckBox chkMakeItLast;

	protected DropDownList cboExistingProjectTypes;

	protected TextBox idImageUrl;

	protected CustomValidator idUriValidator;

	protected ItemSwapper itemSwapperAllPDPs;

	protected Literal lblGuidValue;

	protected CheckBox chkVisibility;

	protected DropDownList cboLanguageDropdown;

	protected CheckBox chkUserSync;

	protected CheckBox chkTaskSync;

	protected TextBox idLocationUrl;

	protected CustomValidator idLocationUrlValidator;

	protected string DepartmentNameSeperator => string.Format(CultureInfo.InvariantCulture, "{0} ", new object[1] { _listSeperator });

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EnterpriseProjectTypeDetails;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ENTERPRISEPROJECTTYPEDETAILS");
		projectTypeUid = Guid.Empty;
		sProjectTypeUid = GetQS("entProjectTypeUid");
		if (string.IsNullOrEmpty(sProjectTypeUid))
		{
			projectTypeIsNew = true;
		}
		else
		{
			projectTypeIsNew = false;
		}
		if (projectTypeIsNew)
		{
			projectTypeNameTruncated = string.Empty;
			idPageProperty.Title = PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_PAGE_TITLE");
			if (!((Control)(object)this).Page.IsPostBack)
			{
				lblGuidValue.Text = PSUtility.NewSequentialUid().ToString("D");
				idSeed.Text = base.PjTextConverter.String.ToString(0);
				idMindigit.Text = base.PjTextConverter.String.ToString(1);
			}
		}
		else if (!LoadGuid(sProjectTypeUid, out projectTypeUid))
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
		try
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				ReadDataFromServer();
			}
			else
			{
				RebuildDataSetFromXml();
			}
		}
		catch (SoapException e2)
		{
			PSClientError pSClientError = new PSClientError(e2);
			if (pSClientError.HasErrors)
			{
				PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					PJUtility.SendTraceTag(880308793u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrors[i].ErrId.ToString());
				}
			}
			throw;
		}
		if (!projectTypeIsNew && dsWorkflowDataSet.EnterpriseProjectType.Count == 0)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		if (!projectTypeIsNew)
		{
			lblGuidValue.Text = projectTypeUid.ToString("D");
		}
		if (!Guid.Empty.Equals(projectTypeUid))
		{
			WorkflowDataSet.EnterpriseProjectTypeRow row = dsWorkflowDataSet.EnterpriseProjectType[0];
			if (!((Control)(object)this).Page.IsPostBack)
			{
				idName.Text = PSDataTable.GetColumnAsString(row, "ENTERPRISE_PROJECT_TYPE_NAME");
				idDescription.Value = PSDataTable.GetColumnAsString(row, "ENTERPRISE_PROJECT_TYPE_DESCRIPTION");
				idPrefix.Text = PSDataTable.GetColumnAsString(row, "PROJ_IDENTIFIER_PREFIX");
				idSeed.Text = base.PjTextConverter.String.ToString(PSDataTable.GetColumnAsInt32(row, "PROJ_IDENTIFIER_SEED"));
				idPostfix.Text = PSDataTable.GetColumnAsString(row, "PROJ_IDENTIFIER_POSTFIX");
				idMindigit.Text = base.PjTextConverter.String.ToString(PSDataTable.GetColumnAsInt32(row, "PROJ_IDENTIFIER_MINDIGIT"));
			}
			projectTypeName = (originalProjectTypeName = PSDataTable.GetColumnAsString(row, "ENTERPRISE_PROJECT_TYPE_NAME"));
			originalProjectTypeDescription = PSDataTable.GetColumnAsString(row, "ENTERPRISE_PROJECT_TYPE_DESCRIPTION");
			projectTypeNameTruncated = ((projectTypeName.Length > 60) ? (projectTypeName.Substring(0, 60) + "...") : projectTypeName);
			idPageProperty.Title = projectTypeNameTruncated;
		}
		_listSeperator = base.PjContext.PSI.AdminWebService.ReadServerListSeparator();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			InitializeControls();
		}
		InitTreePicker();
		idFormSectionSystemIdentificationData.Collapsed = true;
		BtnCancelTop.AccessKey = "C";
		idPrefixValidator.ValidationExpression = "^(.){0," + 10 + "}";
		idPostfixValidator.ValidationExpression = "^(.){0," + 10 + "}";
		idSeedValidator.MinimumValue = base.PjTextConverter.String.ToString(0);
		idSeedValidator.MaximumValue = base.PjTextConverter.String.ToString(999999999);
		idMindigitValidator.MinimumValue = base.PjTextConverter.String.ToString(1);
		idMindigitValidator.MaximumValue = base.PjTextConverter.String.ToString(9);
		((Control)(object)idFormSectionProjectId).Visible = true;
		LogUserEngagement("EnterpriseProjectTypeDetails");
	}

	private void ReadDataFromServer()
	{
		dsWorkflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadEnterpriseProjectType(projectTypeUid);
		WorkflowListDS = base.PjContext.PSI.WorkflowWebService.ReadWorkflows();
		PDPListItem[] allPdpListItems = PDPListItem.GetAllPdpListItems(PJUtility.GetPDPListObject(base.PjContext));
		PDPList = new List<PDPInfo>();
		PDPList.Capacity = allPdpListItems.Length;
		PDPListItem[] array = allPdpListItems;
		foreach (PDPListItem pDPListItem in array)
		{
			PDPList.Add(new PDPInfo
			{
				Uid = pDPListItem.UniqueId,
				ID = pDPListItem.ID,
				Name = pDPListItem.DisplayName,
				PageType = Convert.ToInt32(pDPListItem.PageType)
			});
		}
		ExistingPDPList = new List<PDPInfo>();
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in dsWorkflowDataSet.EnterpriseProjectTypePDPs)
		{
			if (!enterpriseProjectTypePDP.IS_CREATE_PDP)
			{
				ExistingPDPList.Add(new PDPInfo
				{
					Uid = enterpriseProjectTypePDP.PDP_UID,
					ID = enterpriseProjectTypePDP.PDP_ID,
					Name = enterpriseProjectTypePDP.PDP_NAME,
					IsCreatePDP = enterpriseProjectTypePDP.IS_CREATE_PDP,
					Position = enterpriseProjectTypePDP.PDP_POSITION
				});
			}
		}
		ProjectPlanListDS = base.PjContext.PSI.PWAWebService.ProjectReadProjectSummaries(new Microsoft.Office.Project.Server.Library.Project.ProjectType[1] { Microsoft.Office.Project.Server.Library.Project.ProjectType.Template }, DataStoreEnum.WorkingStore);
		ExistingProjectTypesDS = base.PjContext.PSI.WorkflowWebService.ReadEnterpriseProjectTypeList();
		DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadWssInstalledLanguagesAndWebTempalates();
		DataView defaultView = dataSet.Tables["WebTemplates"].DefaultView;
		WorkspaceList = new List<WorkspaceInfo>();
		WorkspaceList.Capacity = defaultView.Count;
		if (KillSwitch.EnterpriseProjectTypeSiteTemplateKillSwitch_IsActivated)
		{
			foreach (DataRowView item in defaultView)
			{
				WorkspaceList.Add(new WorkspaceInfo(item["TemplateName"].ToString(), item["TemplateTitle"].ToString(), null));
			}
		}
		else
		{
			foreach (DataRowView item2 in defaultView)
			{
				WorkspaceList.Add(new WorkspaceInfo(item2["TemplateName"].ToString(), item2["TemplateTitle"].ToString(), item2["LanguageId"].ToString()));
			}
		}
		PrefillLanguageDropDown(dataSet);
		PersistData();
	}

	private void PrefillLanguageDropDown(DataSet wssServerInfo)
	{
		if (wssServerInfo == null && wssServerInfo.Tables["Languages"] == null)
		{
			return;
		}
		cboLanguageDropdown.DataSource = wssServerInfo.Tables["Languages"];
		cboLanguageDropdown.DataTextField = "LanguageName";
		cboLanguageDropdown.DataValueField = "LanguageId";
		cboLanguageDropdown.DataBind();
		if (!projectTypeIsNew)
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(projectTypeUid);
			if (enterpriseProjectTypeRow != null && !enterpriseProjectTypeRow.IsWSS_DEFAULT_LANGUAGENull())
			{
				cboLanguageDropdown.SelectedValue = enterpriseProjectTypeRow.WSS_DEFAULT_LANGUAGE.ToString(CultureInfo.InvariantCulture);
			}
		}
		else
		{
			WssSettingsDataSet wssSettingsDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssSettings();
			WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin[0];
			cboLanguageDropdown.SelectedValue = wssAdminRow.WADMIN_STS_TEMPLATE_LCID.ToString(CultureInfo.InvariantCulture);
		}
	}

	private static bool LoadGuid(string sGuid, out Guid guid)
	{
		guid = Guid.Empty;
		try
		{
			guid = new Guid(sGuid);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}

	private void InitializeControls()
	{
		ReadWorkflows();
		ReadExistingProjectTypes();
		ReadCreatePDPs();
		ReadExistingPDPs();
		ReadDepartments();
		ReadProjectPlans();
		ReadWorkspaceTemplates();
		ReadImageUrl();
		ReadProjectSiteSettings();
	}

	private void ReadWorkflows()
	{
		DataView defaultView = WorkflowListDS.WorkflowAssociation.DefaultView;
		defaultView.Sort = "WORKFLOW_ASSOCIATION_NAME";
		cboWorkflows.DataSource = defaultView;
		cboWorkflows.DataValueField = "WORKFLOW_ASSOCIATION_UID";
		cboWorkflows.DataTextField = "WORKFLOW_ASSOCIATION_NAME";
		cboWorkflows.DataBind();
		ListItem item = new ListItem(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_SITE_WORKFLOW_NO_WORKFLOW_OPTION"), "-1");
		cboWorkflows.Items.Add(item);
		if (!((Control)(object)this).Page.IsPostBack && !Guid.Empty.Equals(projectTypeUid))
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(projectTypeUid);
			if (enterpriseProjectTypeRow == null)
			{
				return;
			}
			if (enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
			{
				cboWorkflows.Items[cboWorkflows.Items.Count - 1].Selected = true;
				bShowAllPDPs = true;
				return;
			}
			item = cboWorkflows.Items.FindByValue(enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_UID.ToString());
			if (item != null)
			{
				item.Selected = true;
			}
			else
			{
				cboWorkflows.Items[cboWorkflows.Items.Count - 1].Selected = true;
			}
			bShowAllPDPs = false;
		}
		else
		{
			bShowAllPDPs = cboWorkflows.Items.Count == 1;
		}
	}

	private void ReadExistingProjectTypes()
	{
		DataView defaultView = ExistingProjectTypesDS.EnterpriseProjectType.DefaultView;
		defaultView.Sort = "ENTERPRISE_PROJECT_TYPE_ORDER";
		cboExistingProjectTypes.DataSource = defaultView;
		cboExistingProjectTypes.DataValueField = "ENTERPRISE_PROJECT_TYPE_UID";
		cboExistingProjectTypes.DataTextField = "ENTERPRISE_PROJECT_TYPE_NAME";
		cboExistingProjectTypes.DataBind();
		bool flag = false;
		if (!((Control)(object)this).Page.IsPostBack && !Guid.Empty.Equals(projectTypeUid))
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(projectTypeUid);
			if (enterpriseProjectTypeRow == null)
			{
				return;
			}
			ListItem item = cboExistingProjectTypes.Items.FindByValue(projectTypeUid.ToString());
			cboExistingProjectTypes.Items.Remove(item);
			Guid guid = Guid.Empty;
			for (int i = 0; i < defaultView.Count; i++)
			{
				WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = defaultView[i].Row as WorkflowDataSet.EnterpriseProjectTypeRow;
				if (enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER < enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_ORDER)
				{
					guid = enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID;
					break;
				}
				if (i == defaultView.Count - 1 && enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID == enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID)
				{
					flag = true;
				}
			}
			item = null;
			if (!guid.Equals(Guid.Empty))
			{
				item = cboExistingProjectTypes.Items.FindByValue(guid.ToString());
				if (item != null)
				{
					item.Selected = true;
				}
			}
			else if (flag && cboExistingProjectTypes.Items.Count > 1)
			{
				cboExistingProjectTypes.Items[cboExistingProjectTypes.Items.Count - 1].Selected = true;
			}
		}
		if (projectTypeIsNew)
		{
			cboExistingProjectTypes.Enabled = false;
			chkMakeItLast.Checked = true;
			chkVisibility.Checked = false;
			bManagedMode = true;
			if (ExistingProjectTypesDS.EnterpriseProjectType.Count == 0)
			{
				chkDefault.Checked = true;
				chkDefault.Enabled = false;
				litDefaultExplanation.Visible = false;
				litDefaultExplanation.Text = string.Empty;
			}
		}
		else
		{
			if (flag)
			{
				cboExistingProjectTypes.Enabled = false;
				chkMakeItLast.Checked = true;
			}
			else
			{
				cboExistingProjectTypes.Enabled = true;
				chkMakeItLast.Checked = false;
			}
			chkDefault.Checked = dsWorkflowDataSet.EnterpriseProjectType[0].IS_DEFAULT_PROJECT_TYPE;
			bManagedMode = dsWorkflowDataSet.EnterpriseProjectType[0].IS_MANAGED_PROJECT;
			chkVisibility.Checked = !bManagedMode;
			if (chkDefault.Checked)
			{
				chkDefault.Enabled = false;
				litDefaultExplanation.Visible = true;
				litDefaultExplanation.Text = PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_DEFAULT_EXPLANATION");
			}
			else
			{
				chkDefault.Enabled = true;
				litDefaultExplanation.Visible = false;
				litDefaultExplanation.Text = string.Empty;
			}
		}
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow item2 in ExistingProjectTypesDS.EnterpriseProjectType)
		{
			if (item2.IS_DEFAULT_PROJECT_TYPE)
			{
				litCurrentDefaultProjectType.Text = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_DEFAULT_CURRENT"), new object[1] { HttpUtility.HtmlEncode(item2.ENTERPRISE_PROJECT_TYPE_NAME) });
				break;
			}
		}
	}

	private void ReadCreatePDPs()
	{
		List<PDPInfo> list = PDPList.FindAll((PDPInfo p) => p.PageType == 2);
		list.Sort((PDPInfo p1, PDPInfo p2) => p1.Name.CompareTo(p2.Name));
		cboCreatePDPs.DataSource = list;
		cboCreatePDPs.DataTextField = "Name";
		cboCreatePDPs.DataValueField = "Uid";
		cboCreatePDPs.DataBind();
		if (((Control)(object)this).Page.IsPostBack || Guid.Empty.Equals(projectTypeUid))
		{
			return;
		}
		Guid guid = Guid.Empty;
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in dsWorkflowDataSet.EnterpriseProjectTypePDPs)
		{
			if (enterpriseProjectTypePDP.ENTERPRISE_PROJECT_TYPE_UID == projectTypeUid && enterpriseProjectTypePDP.IS_CREATE_PDP)
			{
				guid = enterpriseProjectTypePDP.PDP_UID;
				break;
			}
		}
		if (!(guid == Guid.Empty))
		{
			ListItem listItem = cboCreatePDPs.Items.FindByValue(guid.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
		}
	}

	private void ReadExistingPDPs()
	{
		List<PDPInfo> list = new List<PDPInfo>(PDPList.Count);
		List<PDPInfo> list2 = new List<PDPInfo>(ExistingPDPList.Count);
		foreach (PDPInfo pDP in PDPList)
		{
			if (pDP.PageType == 3)
			{
				continue;
			}
			if (dsWorkflowDataSet.EnterpriseProjectTypePDPs.Count == 0)
			{
				list.Add(pDP);
				continue;
			}
			WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow = dsWorkflowDataSet.EnterpriseProjectTypePDPs.FindByENTERPRISE_PROJECT_TYPE_UIDPDP_UIDIS_CREATE_PDP(projectTypeUid, pDP.Uid, IS_CREATE_PDP: false);
			if (enterpriseProjectTypePDPsRow != null)
			{
				list2.Add(new PDPInfo
				{
					Uid = enterpriseProjectTypePDPsRow.PDP_UID,
					ID = enterpriseProjectTypePDPsRow.PDP_ID,
					Name = pDP.Name,
					IsCreatePDP = false,
					Position = enterpriseProjectTypePDPsRow.PDP_POSITION
				});
			}
			else
			{
				list.Add(pDP);
			}
		}
		list.Sort((PDPInfo p1, PDPInfo p2) => p1.Name.CompareTo(p2.Name));
		list2.Sort((PDPInfo p1, PDPInfo p2) => p1.Position - p2.Position);
		itemSwapperAllPDPs.AlphaSelect.DataSource = list;
		itemSwapperAllPDPs.AlphaSelect.DataTextField = "Name";
		itemSwapperAllPDPs.AlphaSelect.DataValueField = "Uid";
		itemSwapperAllPDPs.BetaSelect.DataSource = list2;
		itemSwapperAllPDPs.BetaSelect.DataTextField = "Name";
		itemSwapperAllPDPs.BetaSelect.DataValueField = "Uid";
		itemSwapperAllPDPs.ListWidth = "15em";
		itemSwapperAllPDPs.LblAlphaList.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_PDP_ITEM_SWAPPER_ALPHA_TITLE");
		itemSwapperAllPDPs.LblBetaList.Text = string.Empty;
		itemSwapperAllPDPs.ShowBetaUpDownButtons = true;
		if (((Control)(object)this).Page.IsPostBack && dsWorkflowDataSet.EnterpriseProjectType.Count > 0)
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType[0];
			if (enterpriseProjectTypeRow.IsWORKFLOW_ASSOCIATION_UIDNull())
			{
				bShowAllPDPs = true;
			}
			else
			{
				bShowAllPDPs = cboWorkflows.Items.Count == 1;
			}
		}
	}

	private void ReadDepartments()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LookupTableDataSet lookupTableDataSet = PJContext.Current.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { LookupTables.DEPARTMENTS_LT_UID }, autoCheckOut: false, base.PjContext.PageLCID);
			DepartmentGuids = (from row in lookupTableDataSet.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>()
				select row.LT_STRUCT_UID).ToList();
			DepartmentGuidNamesMap = lookupTableDataSet.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>().ToDictionary((LookupTableDataSet.LookupTableTreesRow row) => row.LT_STRUCT_UID, (LookupTableDataSet.LookupTableTreesRow row) => row.LT_VALUE_FULL);
			ExistingDep = (from row in dsWorkflowDataSet.EnterpriseProjectTypeDepartments.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
				select row.DEPARTMENT_UID).ToList();
			ExistingDep.Sort();
			sExistingDepartmentUids = PSDBUtility.EnumerableToString(ExistingDep, "; ");
			List<string> list = new List<string>(ExistingDep.Count);
			foreach (Guid item in ExistingDep)
			{
				if (DepartmentGuidNamesMap.TryGetValue(item, out var value))
				{
					list.Add(value);
				}
			}
			sExistingDepartmentNames = PSDBUtility.EnumerableToString(list, DepartmentNameSeperator);
		}
		else
		{
			if (dsWorkflowDataSet.EnterpriseProjectTypeDepartments.Count <= 0)
			{
				return;
			}
			List<Guid> list2 = (from row in dsWorkflowDataSet.EnterpriseProjectTypeDepartments.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
				where row.RowState != DataRowState.Deleted
				select row.DEPARTMENT_UID).ToList();
			sExistingDepartmentUids = PSDBUtility.EnumerableToString(list2, "; ");
			List<string> list3 = new List<string>();
			foreach (Guid item2 in list2)
			{
				if (DepartmentGuidNamesMap.TryGetValue(item2, out var value2))
				{
					list3.Add(value2);
				}
			}
			sExistingDepartmentNames = PSDBUtility.EnumerableToString(list3, DepartmentNameSeperator);
		}
	}

	private void InitTreePicker()
	{
		DepartmentTreePicker.TargetDivID = "idDivDepartmentTree";
		DepartmentTreePicker.FieldName = PJUtility.GetLocalizedString("CUSTFLD_DEPARTMENTCOL");
		DepartmentTreePicker.Model = new TreePickerLookupTableModelDropper("idDivDepartmentTree", LookupTables.DEPARTMENTS_LT_UID);
		DepartmentTreePicker.SelectionMode = SelectionModel.MultiSelectWithOkCancel;
		DepartmentTreePicker.SelectionOptions = SelectionOptions.AllNodes;
		DepartmentTreePicker.Preselected = ArrayList.Adapter(ExistingDep);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idDivDepartmentTree", "txtDepartment");
		CustomFieldUtil.WriteDefaultTreePickerCallback(((Control)(object)this).Page, dictionary, base.PjContext);
	}

	private void ReadProjectPlans()
	{
		DataView defaultView = ProjectPlanListDS.Project.DefaultView;
		defaultView.Sort = "PROJ_NAME";
		cboProjectPlans.DataSource = defaultView;
		cboProjectPlans.DataTextField = "PROJ_NAME";
		cboProjectPlans.DataValueField = "PROJ_UID";
		cboProjectPlans.DataBind();
		ListItem item = new ListItem(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_PROJECT_PLAN_TEMPLATE_NO_TEMPLATE_OPTION"), "-1");
		cboProjectPlans.Items.Insert(0, item);
		if (((Control)(object)this).Page.IsPostBack || Guid.Empty.Equals(projectTypeUid))
		{
			return;
		}
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(projectTypeUid);
		if (enterpriseProjectTypeRow == null)
		{
			return;
		}
		if (enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE)
		{
			cboProjectPlans.Items[0].Selected = true;
			cboProjectPlans.Enabled = false;
		}
		else
		{
			cboProjectPlans.Enabled = true;
		}
		if (!enterpriseProjectTypeRow.IsENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull())
		{
			item = cboProjectPlans.Items.FindByValue(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID.ToString());
			if (item != null)
			{
				item.Selected = true;
			}
		}
	}

	private void ReadWorkspaceTemplates()
	{
		if (KillSwitch.EnterpriseProjectTypeSiteTemplateKillSwitch_IsActivated)
		{
			WorkspaceList.Sort();
			cboWorkspaces.DataSource = WorkspaceList;
		}
		else
		{
			List<WorkspaceInfo> list = new List<WorkspaceInfo>();
			foreach (WorkspaceInfo workspace in WorkspaceList)
			{
				if (workspace.LANGUAGEID.Equals(cboLanguageDropdown.SelectedValue))
				{
					list.Add(workspace);
				}
			}
			list.Sort();
			cboWorkspaces.DataSource = list;
		}
		cboWorkspaces.DataTextField = "TITLE";
		cboWorkspaces.DataValueField = "NAME";
		cboWorkspaces.DataBind();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ListItem listItem = cboWorkspaces.Items.FindByText(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_PROJECT_WORKSPACE_TEMPLATE_NAME_DEFAULT"));
			if (listItem != null)
			{
				cboWorkspaces.ClearSelection();
				listItem.Selected = true;
			}
		}
		if (((Control)(object)this).Page.IsPostBack || Guid.Empty.Equals(projectTypeUid))
		{
			return;
		}
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(projectTypeUid);
		if (enterpriseProjectTypeRow != null)
		{
			ListItem listItem2 = cboWorkspaces.Items.FindByValue(enterpriseProjectTypeRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME);
			if (listItem2 != null)
			{
				cboWorkspaces.ClearSelection();
				listItem2.Selected = true;
			}
		}
	}

	private void ReadImageUrl()
	{
		if (!((Control)(object)this).Page.IsPostBack && !projectTypeIsNew && !dsWorkflowDataSet.EnterpriseProjectType[0].IsENTERPRISE_PROJECT_TYPE_IMAGE_URLNull())
		{
			idImageUrl.Text = dsWorkflowDataSet.EnterpriseProjectType[0].ENTERPRISE_PROJECT_TYPE_IMAGE_URL;
		}
	}

	private void ReadProjectSiteSettings()
	{
		if (base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
		{
			chkUserSync.Enabled = false;
			((Control)(object)idFormSectionProjectSiteLocation).Visible = false;
		}
		if (!projectTypeIsNew)
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = dsWorkflowDataSet.EnterpriseProjectType[0];
			if (!enterpriseProjectTypeRow.IsWSS_SERVER_URLNull())
			{
				idLocationUrl.Text = enterpriseProjectTypeRow.WSS_SERVER_URL;
			}
			chkUserSync.Checked = !enterpriseProjectTypeRow.IsSYNC_USERS_TO_PROJECT_SITENull() && enterpriseProjectTypeRow.SYNC_USERS_TO_PROJECT_SITE;
			chkTaskSync.Checked = !enterpriseProjectTypeRow.IsSYNC_TASKS_TO_TASKLISTNull() && enterpriseProjectTypeRow.SYNC_TASKS_TO_TASKLIST;
			autoCreateWeb = (byte)(enterpriseProjectTypeRow.IsAUTO_CREATE_SUBWEBSNull() ? 2 : enterpriseProjectTypeRow.AUTO_CREATE_SUBWEBS);
		}
		else
		{
			idLocationUrl.Text = base.PjContext.Site.Url;
			chkUserSync.Checked = false;
			chkTaskSync.Checked = false;
			autoCreateWeb = 2;
		}
	}

	private void SaveData()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			ReadDepartments();
			ReadExistingPDPs();
			return;
		}
		base.PjContext.TryPSITag(914519u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			Guid guid = Guid.Empty;
			if (projectTypeIsNew)
			{
				if (lblGuidValue.Text.Length > 0 && !LoadGuid(lblGuidValue.Text, out guid))
				{
					guid = PSUtility.NewSequentialUid();
				}
			}
			else
			{
				guid = projectTypeUid;
			}
			if (projectTypeIsNew)
			{
				dsWorkflowDataSet = new WorkflowDataSet();
				projectTypeRow = dsWorkflowDataSet.EnterpriseProjectType.NewEnterpriseProjectTypeRow();
				projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID = guid;
				projectTypeUid = guid;
			}
			else
			{
				projectTypeRow = dsWorkflowDataSet.EnterpriseProjectType[0];
			}
			projectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME = PJUtility.RemoveUnsafeControlCharacters(idName.Text.Trim());
			string text = PJUtility.RemoveUnsafeControlCharacters(idDescription.Value.Trim());
			if (text.Length > 0)
			{
				projectTypeRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION = text;
			}
			else
			{
				projectTypeRow.SetENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull();
			}
			AddWorkspaceTemplate();
			if (projectTypeIsNew)
			{
				dsWorkflowDataSet.EnterpriseProjectType.AddEnterpriseProjectTypeRow(projectTypeRow);
			}
			SetDefault();
			SetManaged();
			SetProjectIdentifierSchema();
			AddCreatePDP();
			AddExistingPDPs();
			AddDepartmentCustomFieldToDataset();
			AddSiteWorkflowAssociation();
			if (!AddImageUrl())
			{
				ReadDepartments();
				ReadExistingPDPs();
				dsWorkflowDataSet.EnterpriseProjectTypeDepartments.RejectChanges();
				dsWorkflowDataSet.EnterpriseProjectTypePDPs.RejectChanges();
			}
			else
			{
				AddProjectPlanTemplate();
				AddPosition();
				AddProjectSiteCreation();
				if (!AddProjectSiteLocationUrl())
				{
					ReadDepartments();
					ReadExistingPDPs();
					dsWorkflowDataSet.EnterpriseProjectTypeDepartments.RejectChanges();
					dsWorkflowDataSet.EnterpriseProjectTypePDPs.RejectChanges();
				}
				else
				{
					AddProjectSiteSyncronizationSettings();
					AddProjectSiteLanguage();
					if (projectTypeIsNew)
					{
						psi.WorkflowWebService.CreateEnterpriseProjectType(dsWorkflowDataSet);
					}
					else
					{
						psi.WorkflowWebService.UpdateEnterpriseProjectType(dsWorkflowDataSet);
					}
					base.PjContext.RedirectPWAPage("Admin/EnterpriseProjectTypes.aspx");
				}
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_TITLE"));
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrorsUnique = PJUtility.GetAllErrorsUnique(errors.GetAllErrors());
				for (int i = 0; i < allErrorsUnique.Length; i++)
				{
					PJUtility.SendTraceTag(880308834u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrorsUnique[i].ErrId.ToString());
					switch (allErrorsUnique[i].ErrId)
					{
					case PSErrorID.GeneralDuplicatedNames:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_DUPLICATE_NAME"));
						break;
					case PSErrorID.GeneralNameTooLong:
						AddPageError(string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_WORKFLOW_SHARED_ERROR_NAME_TOO_LONG"), new object[1] { 255 }));
						break;
					case PSErrorID.GeneralDescTooLong:
						AddPageError(string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_WORKFLOW_SHARED_ERROR_DESC_TOO_LONG"), new object[1] { 512 }));
						break;
					case PSErrorID.EnterpriseProjectTypeCannotCreateEnterpriseProjectType:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_CANNOT_CREATE"));
						break;
					case PSErrorID.EnterpriseProjectTypeCannotUpdateEnterpriseProjectType:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_CANNOT_UPDATE"));
						break;
					case PSErrorID.EnterpriseProjectTypeCreatePDPIsRequired:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_NEW_PROJECT_PDP_IS_REQUIRED"));
						break;
					case PSErrorID.EnterpriseProjectTypeProjectSiteLocationInvalidURL:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_EMPTY_LOCATION_VALIDATOR"));
						break;
					default:
						AddPageError(PJUtility.GetLocalizedString("SHARED_UNKNOWN_ERROR"));
						break;
					}
				}
				ReadDepartments();
				ReadExistingPDPs();
				dsWorkflowDataSet.EnterpriseProjectTypeDepartments.RejectChanges();
				dsWorkflowDataSet.EnterpriseProjectTypePDPs.RejectChanges();
			}
		}, () => false);
	}

	private void AddProjectSiteCreation()
	{
		string text = idRadioAutoWeb.Value.Trim();
		if (text.Length > 0)
		{
			projectTypeRow.AUTO_CREATE_SUBWEBS = (byte)base.PjTextConverter.Number.Parse(text);
		}
		else
		{
			projectTypeRow.SetAUTO_CREATE_SUBWEBSNull();
		}
	}

	private void AddProjectSiteSyncronizationSettings()
	{
		projectTypeRow.SYNC_USERS_TO_PROJECT_SITE = idCheckBoxProjectSiteUserSync.Value.Trim() == "1";
		projectTypeRow.SYNC_TASKS_TO_TASKLIST = idCheckBoxProjectSiteTaskSync.Value.Trim() == "1";
	}

	private void AddProjectSiteLanguage()
	{
		string text = idProjectSiteLanguageUid.Value.Trim();
		if (text.Length > 0)
		{
			projectTypeRow.WSS_DEFAULT_LANGUAGE = (int)base.PjTextConverter.Number.Parse(text);
		}
		else
		{
			projectTypeRow.SetWSS_DEFAULT_LANGUAGENull();
		}
	}

	private void AddSiteWorkflowAssociation()
	{
		string text = idSiteWorkflowAssociationUid.Value.Trim();
		if (text.Length > 0 && text != "-1")
		{
			Guid guid = Guid.Empty;
			if (LoadGuid(text, out guid))
			{
				projectTypeRow.WORKFLOW_ASSOCIATION_UID = guid;
			}
		}
		if (!projectTypeIsNew && text == "-1")
		{
			projectTypeRow.SetWORKFLOW_ASSOCIATION_UIDNull();
			projectTypeRow.SetWORKFLOW_ASSOCIATION_NAMENull();
		}
	}

	private void AddCreatePDP()
	{
		string text = idCreatePDPUid.Value.Trim();
		if (text.Length <= 0)
		{
			return;
		}
		Guid guid = Guid.Empty;
		if (!LoadGuid(text, out guid))
		{
			return;
		}
		int num = PDPList.BinarySearch(new PDPInfo
		{
			Uid = guid
		});
		if (num < 0)
		{
			return;
		}
		PDPInfo pDPInfo = PDPList[num];
		bool flag = true;
		if (!projectTypeIsNew)
		{
			foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in dsWorkflowDataSet.EnterpriseProjectTypePDPs)
			{
				if (enterpriseProjectTypePDP.IS_CREATE_PDP && enterpriseProjectTypePDP.ENTERPRISE_PROJECT_TYPE_UID == projectTypeUid)
				{
					if (guid == enterpriseProjectTypePDP.PDP_UID)
					{
						flag = false;
					}
					else
					{
						enterpriseProjectTypePDP.Delete();
					}
					break;
				}
			}
		}
		if (flag)
		{
			WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow2 = dsWorkflowDataSet.EnterpriseProjectTypePDPs.NewEnterpriseProjectTypePDPsRow();
			enterpriseProjectTypePDPsRow2.ENTERPRISE_PROJECT_TYPE_UID = projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
			enterpriseProjectTypePDPsRow2.PDP_UID = pDPInfo.Uid;
			enterpriseProjectTypePDPsRow2.PDP_ID = pDPInfo.ID;
			enterpriseProjectTypePDPsRow2.PDP_NAME = pDPInfo.Name;
			dsWorkflowDataSet.EnterpriseProjectTypePDPs.AddEnterpriseProjectTypePDPsRow(enterpriseProjectTypePDPsRow2);
		}
	}

	private void AddExistingPDPs()
	{
		string text = idSiteWorkflowAssociationUid.Value.Trim();
		if (text.Length > 0 && text != "-1")
		{
			if (projectTypeIsNew)
			{
				return;
			}
			{
				foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in dsWorkflowDataSet.EnterpriseProjectTypePDPs)
				{
					if (enterpriseProjectTypePDP.RowState != DataRowState.Deleted && !enterpriseProjectTypePDP.IS_CREATE_PDP)
					{
						enterpriseProjectTypePDP.Delete();
					}
				}
				return;
			}
		}
		string text2 = idSelectedPDPValues.Value.Trim();
		string[] array = text2.Split(',');
		if (array.Length != 1 || array[0].Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Guid guid = new Guid(array[i]);
				WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow2 = dsWorkflowDataSet.EnterpriseProjectTypePDPs.FindByENTERPRISE_PROJECT_TYPE_UIDPDP_UIDIS_CREATE_PDP(projectTypeUid, guid, IS_CREATE_PDP: false);
				if (enterpriseProjectTypePDPsRow2 != null)
				{
					enterpriseProjectTypePDPsRow2.PDP_POSITION = i;
					continue;
				}
				int num = PDPList.BinarySearch(new PDPInfo
				{
					Uid = guid
				});
				if (num >= 0)
				{
					enterpriseProjectTypePDPsRow2 = dsWorkflowDataSet.EnterpriseProjectTypePDPs.NewEnterpriseProjectTypePDPsRow();
					enterpriseProjectTypePDPsRow2.ENTERPRISE_PROJECT_TYPE_UID = projectTypeUid;
					enterpriseProjectTypePDPsRow2.PDP_UID = guid;
					enterpriseProjectTypePDPsRow2.PDP_ID = PDPList[num].ID;
					enterpriseProjectTypePDPsRow2.PDP_NAME = PDPList[num].Name;
					enterpriseProjectTypePDPsRow2.IS_CREATE_PDP = false;
					enterpriseProjectTypePDPsRow2.PDP_POSITION = i;
					dsWorkflowDataSet.EnterpriseProjectTypePDPs.AddEnterpriseProjectTypePDPsRow(enterpriseProjectTypePDPsRow2);
				}
			}
		}
		for (int num2 = dsWorkflowDataSet.EnterpriseProjectTypePDPs.Count - 1; num2 >= 0; num2--)
		{
			if (dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].RowState == DataRowState.Unchanged && PDPList.BinarySearch(new PDPInfo
			{
				Uid = dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].PDP_UID
			}) < 0)
			{
				dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].Delete();
			}
			else if ((dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].RowState == DataRowState.Deleted || !dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].IS_CREATE_PDP) && dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].RowState != DataRowState.Deleted)
			{
				if (array.Length != 1 || array[0].Length != 0)
				{
					bool flag = true;
					for (int j = 0; j < array.Length; j++)
					{
						if (dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].PDP_UID == new Guid(array[j]))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].Delete();
					}
				}
				else
				{
					dsWorkflowDataSet.EnterpriseProjectTypePDPs[num2].Delete();
				}
			}
		}
	}

	private void SetDefault()
	{
		string text = idCheckBoxDefault.Value.Trim();
		if (text == "1")
		{
			projectTypeRow.IS_DEFAULT_PROJECT_TYPE = true;
		}
		else
		{
			projectTypeRow.IS_DEFAULT_PROJECT_TYPE = false;
		}
	}

	private void SetProjectIdentifierSchema()
	{
		if (idPrefix.Text.Trim() != "")
		{
			projectTypeRow.PROJ_IDENTIFIER_PREFIX = idPrefix.Text.Trim();
		}
		else
		{
			projectTypeRow.SetPROJ_IDENTIFIER_PREFIXNull();
		}
		projectTypeRow.PROJ_IDENTIFIER_SEED = (int)base.PjTextConverter.Number.Parse(idSeed.Text.Trim());
		projectTypeRow.PROJ_IDENTIFIER_MINDIGIT = (int)base.PjTextConverter.Number.Parse(idMindigit.Text.Trim());
		if (idPostfix.Text.Trim() != "")
		{
			projectTypeRow.PROJ_IDENTIFIER_POSTFIX = idPostfix.Text.Trim();
		}
		else
		{
			projectTypeRow.SetPROJ_IDENTIFIER_POSTFIXNull();
		}
	}

	private void SetManaged()
	{
		projectTypeRow.IS_MANAGED_PROJECT = idCheckBoxVisibility.Value.Trim() == "0";
	}

	private void AddProjectPlanTemplate()
	{
		string text = idProjectPlanUid.Value.Trim();
		if (text.Length > 0 && text != "-1")
		{
			Guid guid = Guid.Empty;
			if (LoadGuid(text, out guid))
			{
				projectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID = guid;
			}
		}
		if (!projectTypeIsNew && text == "-1")
		{
			projectTypeRow.SetENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull();
		}
	}

	private void AddWorkspaceTemplate()
	{
		string text = idWorkspaceUid.Value.Trim();
		if (text.Length > 0)
		{
			projectTypeRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = text;
		}
	}

	private bool AddImageUrl()
	{
		string sImageUrl = idImageUrl.Text.Trim();
		if (sImageUrl.Length == 0)
		{
			if (!projectTypeIsNew)
			{
				projectTypeRow.SetENTERPRISE_PROJECT_TYPE_IMAGE_URLNull();
			}
			return true;
		}
		string errorMessage = string.Empty;
		string errorHeader = string.Empty;
		if (IsValidUri(ref sImageUrl, SPUtility.GetWebLayoutsFolder(base.PjContext.Web), ref errorMessage, ref errorHeader))
		{
			projectTypeRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL = sImageUrl;
			return true;
		}
		projectTypeRow.SetENTERPRISE_PROJECT_TYPE_IMAGE_URLNull();
		idUriValidator.ErrorMessage = errorMessage;
		idUriValidator.IsValid = false;
		SetPageErrorHeader(errorHeader);
		AddPageError(idUriValidator.ErrorMessage);
		return false;
	}

	private bool AddProjectSiteLocationUrl()
	{
		if (projectTypeRow.AUTO_CREATE_SUBWEBS == 2)
		{
			projectTypeRow.WSS_SERVER_URL = base.PjContext.Site.Url;
			return true;
		}
		string sImageUrl = idLocationUrl.Text.Trim();
		if (sImageUrl.Length == 0)
		{
			idLocationUrlValidator.IsValid = false;
			SetPageErrorHeader(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_TITLE"));
			AddPageError(PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_EMPTY_LOCATION_VALIDATOR"));
			return false;
		}
		string errorMessage = string.Empty;
		string errorHeader = string.Empty;
		if (IsValidUri(ref sImageUrl, string.Empty, ref errorMessage, ref errorHeader))
		{
			projectTypeRow.WSS_SERVER_URL = sImageUrl;
			return true;
		}
		projectTypeRow.SetWSS_SERVER_URLNull();
		idLocationUrlValidator.ErrorMessage = errorMessage;
		idLocationUrlValidator.IsValid = false;
		SetPageErrorHeader(errorHeader);
		AddPageError(idLocationUrlValidator.ErrorMessage);
		return false;
	}

	private bool IsValidUri(ref string sImageUrl, string baseWebPath, ref string errorMessage, ref string errorHeader)
	{
		switch (PSUtility.ValidateHttpUri(sImageUrl, baseWebPath))
		{
		case HttpUriValidationResult.Valid:
			return true;
		case HttpUriValidationResult.NotHttpBased:
			errorMessage = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_INVALID_URI"), new object[1] { sImageUrl });
			errorHeader = PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_TITLE");
			return false;
		default:
			errorMessage = PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_INVALID_URI_BAD_PROTOCOL");
			errorHeader = PJUtility.GetLocalizedString("ADMIN_ENTERPRISE_PROJECT_TYPE_DETAILS_ERROR_TITLE");
			return false;
		}
	}

	private void AddDepartmentCustomFieldToDataset()
	{
		if (projectTypeRow.IS_DEFAULT_PROJECT_TYPE)
		{
			foreach (WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartment in dsWorkflowDataSet.EnterpriseProjectTypeDepartments)
			{
				enterpriseProjectTypeDepartment.Delete();
			}
			return;
		}
		string[] source = (string.IsNullOrEmpty(idSelectedDepartmentGuids.Value) ? new string[0] : idSelectedDepartmentGuids.Value.TrimEnd(';').Split(';'));
		HashSet<Guid> hashSet = new HashSet<Guid>(source.Select((string str) => new Guid(str)));
		IEnumerable<Guid> collection = (from row in dsWorkflowDataSet.EnterpriseProjectTypeDepartments.Rows.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
			where row.RowState != DataRowState.Deleted
			select row.DEPARTMENT_UID).Distinct();
		HashSet<Guid> hashSet2 = new HashSet<Guid>(collection);
		foreach (Guid item in RelativeCompliment(hashSet, hashSet2))
		{
			WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartmentsRow2 = dsWorkflowDataSet.EnterpriseProjectTypeDepartments.NewEnterpriseProjectTypeDepartmentsRow();
			enterpriseProjectTypeDepartmentsRow2.ENTERPRISE_PROJECT_TYPE_UID = projectTypeUid;
			enterpriseProjectTypeDepartmentsRow2.DEPARTMENT_UID = item;
			dsWorkflowDataSet.EnterpriseProjectTypeDepartments.AddEnterpriseProjectTypeDepartmentsRow(enterpriseProjectTypeDepartmentsRow2);
		}
		foreach (Guid item2 in RelativeCompliment(hashSet2, hashSet))
		{
			WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartmentsRow3 = dsWorkflowDataSet.EnterpriseProjectTypeDepartments.FindByENTERPRISE_PROJECT_TYPE_UIDDEPARTMENT_UID(projectTypeUid, item2);
			if (enterpriseProjectTypeDepartmentsRow3.RowState == DataRowState.Unchanged)
			{
				enterpriseProjectTypeDepartmentsRow3.Delete();
			}
		}
	}

	private IEnumerable<T> RelativeCompliment<T>(HashSet<T> a, HashSet<T> b) where T : IComparable
	{
		return a.Where((T element) => !b.Contains(element));
	}

	private void AddPosition()
	{
		string text = idCheckBoxMakeLast.Value.Trim();
		DataView defaultView = ExistingProjectTypesDS.EnterpriseProjectType.DefaultView;
		defaultView.Sort = "ENTERPRISE_PROJECT_TYPE_ORDER";
		if (text == "1")
		{
			if (defaultView.Count > 0)
			{
				if (projectTypeIsNew)
				{
					projectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = Convert.ToInt32(defaultView[defaultView.Count - 1]["ENTERPRISE_PROJECT_TYPE_ORDER"], CultureInfo.InvariantCulture) + 1;
					return;
				}
				WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = defaultView[defaultView.Count - 1].Row as WorkflowDataSet.EnterpriseProjectTypeRow;
				if (enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID != projectTypeUid)
				{
					projectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = Convert.ToInt32(defaultView[defaultView.Count - 1]["ENTERPRISE_PROJECT_TYPE_ORDER"], CultureInfo.InvariantCulture) + 1;
				}
			}
			else
			{
				projectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = 0;
			}
			return;
		}
		text = idInsertBeforeProjectTypeUid.Value.Trim();
		if (text.Length <= 0)
		{
			return;
		}
		Guid guid = Guid.Empty;
		if (LoadGuid(text, out guid))
		{
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = ExistingProjectTypesDS.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(guid);
			if (enterpriseProjectTypeRow2 != null)
			{
				bool flag = true;
				for (int i = 1; i < defaultView.Count; i++)
				{
					WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow3 = defaultView[i].Row as WorkflowDataSet.EnterpriseProjectTypeRow;
					WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow4 = defaultView[i - 1].Row as WorkflowDataSet.EnterpriseProjectTypeRow;
					if (enterpriseProjectTypeRow3.ENTERPRISE_PROJECT_TYPE_UID == enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID && enterpriseProjectTypeRow4.ENTERPRISE_PROJECT_TYPE_UID == projectTypeRow.ENTERPRISE_PROJECT_TYPE_UID)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					projectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_ORDER;
				}
			}
			else
			{
				projectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = ExistingProjectTypesDS.EnterpriseProjectType.Count;
			}
		}
		else
		{
			projectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = ExistingProjectTypesDS.EnterpriseProjectType.Count;
		}
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Save")
		{
			SaveData();
		}
	}

	protected void WriteIsDefault()
	{
		if (dsWorkflowDataSet.EnterpriseProjectType.Count > 0 && dsWorkflowDataSet.EnterpriseProjectType[0].IS_DEFAULT_PROJECT_TYPE)
		{
			((Page)(object)this).Response.Write("document.getElementById ('btnDepartmentTree').disabled = true;");
		}
	}

	private void PersistData()
	{
		idDataSet.Value = GetWorkflowDataSet();
		idWorkflowListDataSet.Value = GetWorkflowListDataSet();
		idPDPListDataSet.Value = GetPDPLibrary();
		idExistingPDPListDataSet.Value = GetExistingPDPLibrary();
		idProjectPlanDataSet.Value = GetProjectPlanLibrary();
		idWorkspaceDataSet.Value = GetWorkspaceLibrary();
		idExistingProjectTypesDataSet.Value = GetExistingProjectListDataSet();
		idDepartments.Value = GetDepartments();
		idExistingDepartmentGuids.Value = GetExistingDepartmentGuids();
	}

	protected string GetWorkflowDataSet()
	{
		if (dsWorkflowDataSet == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dsWorkflowDataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetWorkflowListDataSet()
	{
		if (WorkflowListDS == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		WorkflowListDS.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetExistingProjectListDataSet()
	{
		if (ExistingProjectTypesDS == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		ExistingProjectTypesDS.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetPDPLibrary()
	{
		if (PDPList == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("UID", typeof(Guid));
		dataTable.Columns.Add("NAME", typeof(string));
		dataTable.Columns.Add("ID", typeof(int));
		dataTable.Columns.Add("PAGETYPE", typeof(int));
		dataSet.Tables.Add(dataTable);
		foreach (PDPInfo pDP in PDPList)
		{
			dataTable.Rows.Add(pDP.Uid, pDP.Name, pDP.ID, pDP.PageType);
		}
		if (dataTable.Rows.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetExistingPDPLibrary()
	{
		if (ExistingPDPList == null || ExistingPDPList.Count == 0)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("UID", typeof(Guid));
		dataTable.Columns.Add("NAME", typeof(string));
		dataTable.Columns.Add("ID", typeof(int));
		dataTable.Columns.Add("ISCREATEPDP", typeof(bool));
		dataTable.Columns.Add("POSITION", typeof(int));
		dataTable.Columns.Add("PAGETYPE", typeof(int));
		dataSet.Tables.Add(dataTable);
		foreach (PDPInfo existingPDP in ExistingPDPList)
		{
			dataTable.Rows.Add(existingPDP.Uid, existingPDP.Name, existingPDP.ID, existingPDP.IsCreatePDP, existingPDP.Position, existingPDP.PageType);
		}
		if (dataTable.Rows.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetProjectPlanLibrary()
	{
		if (ProjectPlanListDS == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		ProjectPlanListDS.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetWorkspaceLibrary()
	{
		if (WorkspaceList == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("NAME", typeof(string));
		dataTable.Columns.Add("TITLE", typeof(string));
		if (!KillSwitch.EnterpriseProjectTypeSiteTemplateKillSwitch_IsActivated)
		{
			dataTable.Columns.Add("LANGUAGEID", typeof(string));
		}
		dataSet.Tables.Add(dataTable);
		if (KillSwitch.EnterpriseProjectTypeSiteTemplateKillSwitch_IsActivated)
		{
			foreach (WorkspaceInfo workspace in WorkspaceList)
			{
				dataTable.Rows.Add(workspace.NAME, workspace.TITLE);
			}
		}
		else
		{
			foreach (WorkspaceInfo workspace2 in WorkspaceList)
			{
				dataTable.Rows.Add(workspace2.NAME, workspace2.TITLE, workspace2.LANGUAGEID);
			}
		}
		if (dataTable.Rows.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetDepartments()
	{
		if (DepartmentGuidNamesMap == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("UID", typeof(Guid));
		dataTable.Columns.Add("NAME", typeof(string));
		dataSet.Tables.Add(dataTable);
		foreach (KeyValuePair<Guid, string> item in DepartmentGuidNamesMap)
		{
			dataTable.Rows.Add(item.Key, item.Value);
		}
		if (dataTable.Rows.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetExistingDepartmentGuids()
	{
		if (ExistingDep == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("UID", typeof(Guid));
		dataSet.Tables.Add(dataTable);
		foreach (Guid item in ExistingDep)
		{
			dataTable.Rows.Add(item);
		}
		if (dataTable.Rows.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private void RebuildDataSetFromXml()
	{
		string value = idDataSet.Value;
		dsWorkflowDataSet = new WorkflowDataSet();
		if (value.Length > 0)
		{
			using StringReader reader = new StringReader(value);
			dsWorkflowDataSet.ReadXml(reader);
			dsWorkflowDataSet.AcceptChanges();
		}
		value = idWorkflowListDataSet.Value;
		WorkflowListDS = new WorkflowDataSet();
		if (value.Length > 0)
		{
			using StringReader reader2 = new StringReader(value);
			WorkflowListDS.ReadXml(reader2);
			WorkflowListDS.AcceptChanges();
		}
		value = idExistingProjectTypesDataSet.Value;
		ExistingProjectTypesDS = new WorkflowDataSet();
		if (value.Length > 0)
		{
			using StringReader reader3 = new StringReader(value);
			ExistingProjectTypesDS.ReadXml(reader3);
			ExistingProjectTypesDS.AcceptChanges();
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		value = idPDPListDataSet.Value;
		if (value.Length > 0)
		{
			using StringReader reader4 = new StringReader(value);
			dataSet.ReadXml(reader4);
			dataSet.AcceptChanges();
		}
		PDPList = new List<PDPInfo>();
		if (dataSet.Tables.Count > 0)
		{
			PDPList.Capacity = dataSet.Tables[0].Rows.Count;
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				DataRow dataRow = dataSet.Tables[0].Rows[i];
				PDPList.Add(new PDPInfo
				{
					Uid = new Guid(dataRow["UID"].ToString()),
					ID = Convert.ToInt32(dataRow["ID"], CultureInfo.InvariantCulture),
					Name = dataRow["NAME"].ToString(),
					PageType = Convert.ToInt32(dataRow["PAGETYPE"], CultureInfo.InvariantCulture)
				});
			}
		}
		PDPList.Sort();
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		value = idExistingPDPListDataSet.Value;
		if (value.Length > 0)
		{
			using StringReader reader5 = new StringReader(value);
			dataSet.ReadXml(reader5);
			dataSet.AcceptChanges();
		}
		ExistingPDPList = new List<PDPInfo>();
		if (dataSet.Tables.Count > 0)
		{
			ExistingPDPList.Capacity = dataSet.Tables[0].Rows.Count;
			for (int j = 0; j < dataSet.Tables[0].Rows.Count; j++)
			{
				DataRow dataRow2 = dataSet.Tables[0].Rows[j];
				ExistingPDPList.Add(new PDPInfo
				{
					Uid = new Guid(dataRow2["UID"].ToString()),
					ID = Convert.ToInt32(dataRow2["ID"], CultureInfo.InvariantCulture),
					Name = dataRow2["NAME"].ToString(),
					IsCreatePDP = Convert.ToBoolean(dataRow2["ISCREATEPDP"], CultureInfo.InvariantCulture),
					Position = Convert.ToInt32(dataRow2["POSITION"], CultureInfo.InvariantCulture),
					PageType = Convert.ToInt32(dataRow2["PageType"], CultureInfo.InvariantCulture)
				});
			}
		}
		ExistingPDPList.Sort();
		value = idProjectPlanDataSet.Value;
		ProjectPlanListDS = new ProjectDataSet();
		if (value.Length > 0)
		{
			using StringReader reader6 = new StringReader(value);
			ProjectPlanListDS.ReadXml(reader6);
			ProjectPlanListDS.AcceptChanges();
		}
		value = idDepartments.Value;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		if (value.Length > 0)
		{
			using StringReader reader7 = new StringReader(value);
			dataSet.ReadXml(reader7);
			dataSet.AcceptChanges();
		}
		DepartmentGuidNamesMap = new Dictionary<Guid, string>();
		DepartmentGuids = new List<Guid>();
		if (dataSet.Tables.Count > 0)
		{
			for (int k = 0; k < dataSet.Tables[0].Rows.Count; k++)
			{
				Guid guid = new Guid(dataSet.Tables[0].Rows[k]["UID"].ToString());
				string value2 = dataSet.Tables[0].Rows[k]["NAME"].ToString();
				DepartmentGuids.Add(guid);
				DepartmentGuidNamesMap.Add(guid, value2);
			}
		}
		value = idExistingDepartmentGuids.Value;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		if (value.Length > 0)
		{
			using StringReader reader8 = new StringReader(value);
			dataSet.ReadXml(reader8);
			dataSet.AcceptChanges();
		}
		ExistingDep = new List<Guid>();
		if (dataSet.Tables.Count > 0)
		{
			for (int l = 0; l < dataSet.Tables[0].Rows.Count; l++)
			{
				ExistingDep.Add(new Guid(dataSet.Tables[0].Rows[l]["UID"].ToString()));
			}
		}
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		value = idWorkspaceDataSet.Value;
		if (value.Length > 0)
		{
			using StringReader reader9 = new StringReader(value);
			dataSet.ReadXml(reader9);
			dataSet.AcceptChanges();
		}
		WorkspaceList = new List<WorkspaceInfo>();
		if (dataSet.Tables.Count <= 0)
		{
			return;
		}
		WorkspaceList.Capacity = dataSet.Tables[0].Rows.Count;
		if (KillSwitch.EnterpriseProjectTypeSiteTemplateKillSwitch_IsActivated)
		{
			for (int m = 0; m < dataSet.Tables[0].Rows.Count; m++)
			{
				DataRow dataRow3 = dataSet.Tables[0].Rows[m];
				WorkspaceList.Add(new WorkspaceInfo(dataRow3["NAME"].ToString(), dataRow3["TITLE"].ToString(), null));
			}
		}
		else
		{
			for (int n = 0; n < dataSet.Tables[0].Rows.Count; n++)
			{
				DataRow dataRow4 = dataSet.Tables[0].Rows[n];
				WorkspaceList.Add(new WorkspaceInfo(dataRow4["NAME"].ToString(), dataRow4["TITLE"].ToString(), dataRow4["LANGUAGEID"].ToString()));
			}
		}
		WorkspaceList.Sort();
	}
}
