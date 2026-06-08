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
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.ProjectDetailPagesCore;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.Project.PWA.WebParts;

public abstract class ProjectFieldPartBase : PWAPart, IWebEditable, ICallbackEventHandler, IPWAPDPPart, IProjectFieldProvider, IProjectContextProvider, IDeferredRender
{
	private class CustomFieldInformation : ICustomFieldInformation
	{
		private bool requiresFiltering;

		private string deptId = string.Empty;

		private string guidString = string.Empty;

		public bool RequiresFiltering => requiresFiltering;

		public string DepartmentUid => deptId;

		public string CustomFieldGuid => guidString;

		public CustomFieldInformation(CustomFieldDataSet.CustomFieldsRow cfRowDefinition)
		{
			if (cfRowDefinition != null && !cfRowDefinition.IsMD_PROP_DEPARTMENT_UIDNull())
			{
				requiresFiltering = true;
				deptId = cfRowDefinition.MD_PROP_DEPARTMENT_UID.ToString();
				guidString = cfRowDefinition.MD_PROP_UID.ToString();
			}
		}
	}

	internal class ProjectFieldScriptElements
	{
		private static readonly string arrayItemSeperator = "," + Environment.NewLine;

		private static readonly string arrayItemFormat = "document.getElementById(\"{0}\")" + arrayItemSeperator;

		private string scriptVariableName;

		private StringBuilder arrayContents = new StringBuilder();

		internal bool IsEmpty => 0 == arrayContents.Length;

		internal ProjectFieldScriptElements(string name)
		{
			scriptVariableName = name;
		}

		internal void AddProjectFieldInfoRange(IEnumerable<ProjectFieldClientInfo> projectFieldsCollection)
		{
			if (projectFieldsCollection == null)
			{
				return;
			}
			foreach (ProjectFieldClientInfo item in projectFieldsCollection)
			{
				if (item == null || item.ClientIds == null)
				{
					continue;
				}
				foreach (string clientId in item.ClientIds)
				{
					arrayContents.AppendFormat(arrayItemFormat, clientId);
				}
			}
		}

		internal void RegisterScriptDeclaration(Page page)
		{
			int startIndex = arrayContents.Length - arrayItemSeperator.Length;
			arrayContents.Remove(startIndex, arrayItemSeperator.Length);
			SPPageContentManager.RegisterArrayDeclaration(page, scriptVariableName, arrayContents.ToString());
		}
	}

	internal class ProjectFieldClientInfo
	{
		private List<string> clientIds = new List<string>();

		internal IEnumerable<string> ClientIds => clientIds;

		internal void Add(Control clientControl)
		{
			clientIds.Add(clientControl.ClientID);
		}

		internal void Reset()
		{
			clientIds.Clear();
		}
	}

	public const string ViewProjectDescription = "837AAFA9-FA1A-49C0-8A08-6B007865991B";

	private const int MAX_RESOURCES_WITHOUTFILTERING = 500;

	private ProjectCustomFieldRepeater cfRepeater;

	private Literal noCustomFieldHintControl;

	private ViewFieldList viewDS;

	private CustomFieldDataSet cfDS;

	private CustomFieldUtil.CFInfo _cfs;

	private ProjectCenterDataSet summaryData;

	private ProjectFieldClientInfo fieldInfo = new ProjectFieldClientInfo();

	private ProjectFieldClientInfo formulaFields = new ProjectFieldClientInfo();

	private LookupTableDataSet lookupTableDS;

	private ResourceDataSet activeUserListDS;

	private HtmlInputHidden idXmlProjectFields = new HtmlInputHidden();

	private HtmlInputHidden idXmlFieldsData = new HtmlInputHidden();

	private HtmlInputHidden idXmlCurrency = new HtmlInputHidden();

	private string projCurrency;

	private bool bValidProj;

	private bool bIsCreateMode;

	private Guid projUid;

	private Guid entProjTypeUid;

	private WorkflowDataSet wfDS;

	private bool bHasOpenProjectCatPermission;

	private bool bHasEditProjectSummaryFieldsPermission;

	private bool bHasSaveProjectCatPermission;

	private bool bMultiLineSeen;

	private List<Guid> visibleProjectFieldList;

	private Dictionary<Guid, ProjectFieldDisplayModel> cfRenderInfo;

	private char serverSeparator;

	private string lookupTableSeparator;

	private int validatorCount;

	private PDPFeature currentPDPFeature;

	private static readonly Guid InputTitleFeatureChangeKillSwitch = new Guid("29c58a04-d8bc-4ca7-b6c2-e3e272131982");

	private readonly Guid finishDateCFUid = new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}");

	private Guid[] _FieldList;

	private XmlDocument result;

	private PSClientError error;

	private SPException exc;

	private int createProjectRetVal;

	private TextConversionCallbackHandler textConversionResult;

	private bool _Editable;

	private DataStoreEnum _DataStore;

	protected override bool MinimizeRibbon => true;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_Tabs_PDP_Home;

	protected override bool CanOverWriteInitialTab => true;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_Tabs_PDP_Home };

	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(ProjectFieldPartConverter))]
	[WebBrowsable(false)]
	public virtual Guid[] FieldList
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		get
		{
			return _FieldList;
		}
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		set
		{
			_FieldList = value;
		}
	}

	private string CurrentProjCurrency
	{
		get
		{
			if (!string.IsNullOrEmpty(projCurrency))
			{
				return projCurrency;
			}
			return PjContext.ServerCurrency;
		}
	}

	private PDPFeature CurrentPDPFeature
	{
		get
		{
			if (currentPDPFeature == null)
			{
				currentPDPFeature = PDPFeature.GetCurrent(((Control)(object)this).Page);
			}
			return currentPDPFeature;
		}
	}

	protected override string GeneralErrorCtlName
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return "idProjectFieldGeneralMessagePlaceHolder";
		}
	}

	private bool IsDataEntryMode
	{
		get
		{
			if (!IsEditingAProject)
			{
				return IsCreateMode;
			}
			return true;
		}
	}

	private bool IsCreateMode => PDPFeature.IsCreateMode(((Control)(object)this).Page);

	private bool IsEditingAProject => Guid.Empty != projUid;

	public override object WebBrowsableObject
	{
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		get
		{
			return this;
		}
	}

	public virtual bool Editable
	{
		get
		{
			return _Editable;
		}
		set
		{
			_Editable = value;
		}
	}

	public virtual DataStoreEnum DataStore
	{
		get
		{
			return _DataStore;
		}
		set
		{
			_DataStore = value;
		}
	}

	public virtual Guid PDPUid
	{
		get
		{
			return (Guid)(((Control)(object)this).ViewState["PDPUid"] ?? ((object)Guid.Empty));
		}
		set
		{
			((Control)(object)this).ViewState["PDPUid"] = value;
		}
	}

	public virtual bool SaveEnabled
	{
		get
		{
			if (bIsCreateMode)
			{
				if (Guid.Empty != entProjTypeUid)
				{
					return PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.NewProject];
				}
				return false;
			}
			if (!bHasSaveProjectCatPermission)
			{
				return bHasEditProjectSummaryFieldsPermission;
			}
			return true;
		}
	}

	public bool HasRequiredFields
	{
		get
		{
			if (cfRenderInfo != null && cfRenderInfo.Values != null)
			{
				foreach (ProjectFieldDisplayModel value in cfRenderInfo.Values)
				{
					if (value.IsRequired)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	WorkflowStageSummaryData IProjectFieldProvider.CurrentStageData => CurrentPDPFeature.CurrentStageData;

	ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable IProjectFieldProvider.ProjectCustomFields => summaryData.ProjectSummaryCustomFields;

	ProjectCenterDataSet.ProjectSummariesRow IProjectFieldProvider.ProjectSummaryRow
	{
		get
		{
			if (summaryData.ProjectSummaries.Count > 0)
			{
				return summaryData.ProjectSummaries[0];
			}
			return null;
		}
	}

	bool IProjectFieldProvider.IsEditable
	{
		get
		{
			if (!((IPWAPDPPart)this).Editable && (!(Guid.Empty == projUid) || !(Guid.Empty == entProjTypeUid)))
			{
				if (CurrentPDPFeature.InVisibilityMode)
				{
					return !CurrentPDPFeature.HasMppInDocLib;
				}
				return false;
			}
			return true;
		}
	}

	bool IProjectFieldProvider.IsVisibilityMode => CurrentPDPFeature.InVisibilityMode;

	string IProjectFieldProvider.EptName => CurrentPDPFeature.EptName;

	TextConverter IProjectFieldProvider.Converter
	{
		get
		{
			TextConverter textConverter = new TextConverter(PjContext);
			textConverter.SetCurrency(CurrentProjCurrency);
			textConverter.Configuration.UtcOffsetTicks = PJUtility.CurrentTimeZoneOffset.Ticks;
			return textConverter;
		}
	}

	string IProjectFieldProvider.Currency => CurrentProjCurrency;

	public DeferredRenderPriority Priority => (DeferredRenderPriority)5000;

	private static void InsertRowInViewDS(ViewFieldList ds, EnterpriseCustomViewField dr)
	{
		int index = ds.Count;
		for (int i = 0; i < ds.Count; i++)
		{
			if (string.Compare(ds[i].ConvString, dr.ConvString, ignoreCase: true, CultureInfo.CurrentCulture) > 0)
			{
				index = i;
				break;
			}
		}
		ds.Insert(index, dr);
	}

	internal static void FixViewDataSetForMissingFields(ViewFieldList ds)
	{
		EnterpriseCustomViewField enterpriseCustomViewField = new EnterpriseCustomViewField();
		enterpriseCustomViewField.ConvString = PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_DESCRIPTION_LABEL");
		enterpriseCustomViewField.FieldType = ViewConstants.FieldType.IntrinsicField;
		enterpriseCustomViewField.IsMultiValue = false;
		enterpriseCustomViewField.SQLName = "WPROJ_DESCRIPTION";
		enterpriseCustomViewField.Uid = new Guid("837AAFA9-FA1A-49C0-8A08-6B007865991B");
		enterpriseCustomViewField.ConvType = ConversionType.String;
		InsertRowInViewDS(ds, enterpriseCustomViewField);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void InitUITemplate()
	{
		noCustomFieldHintControl = new Literal();
		noCustomFieldHintControl.Visible = false;
		noCustomFieldHintControl.ID = "idHintLiteral";
		noCustomFieldHintControl.Text = PJUtility.GetLocalizedString("LIBRARY_PWAPARTS_NO_PROJECT_FIELD_IS_VISIBLE_HINT");
		((Control)(object)this).Controls.Add(noCustomFieldHintControl);
	}

	private void CreateWPDPScriptObject(string saveCallback)
	{
		string text = "PDP Class " + ((Control)(object)this).ClientID;
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, string.Format("var WPDP_{0} =  {{}};\r\n   WPDP_{0}.Save =  function pfp_Save(ctx)\r\n   {{\r\n      ctx.PDPPart = WPDP_{0};\r\n      if (window.ProjectFieldInfo == null)\r\n      {{\r\n         ctx.Completed();\r\n      }}\r\n      else\r\n      {{\r\n         {1};\r\n      }}\r\n      WPDP_{0}.IsDirty = false;\r\n   }}\r\n\r\n   WPDP_{0}.Validate =  function pfp_Validate()\r\n   {{\r\n       return true;\r\n   }}\r\n\r\n\r\n   WPDP_{0}.IsProjectFieldPart =  function pfp_IsProjectFieldPart()\r\n   {{\r\n       return true;\r\n   }}\r\n\r\n   WPDP_{0}.IsDirty = false;\r\n", ((Control)(object)this).ClientID, saveCallback));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		if (Flighting.IsFlightEnabled(PjContext, ExpFeatureId.ProjectServer_FieldPartDeferredRender))
		{
			Page page = ((Control)(object)this).Page;
			((DeltaPage)((page is WebPartPage) ? page : null)).RegisterDeferredRenderControl((IDeferredRender)(object)this);
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		if (!PDPFeature.IsPageInPDPContext(((Control)(object)this).Page))
		{
			AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_BE_DISPLAYED_ALERT"));
			return;
		}
		projUid = PDPFeature.ReadQueryStringParam(((Control)(object)this).Page, "ProjUid");
		ObtainCategoryPermissions();
		if (bHasOpenProjectCatPermission)
		{
			if (PDPFeature.IsCreateMode(((Control)(object)this).Page))
			{
				bValidProj = true;
				bIsCreateMode = true;
				projUid = Guid.Empty;
				entProjTypeUid = PDPFeature.ReadQueryStringParam(((Control)(object)this).Page, "EntProjectTypeUid");
			}
			((IPWAPDPPart)this).Editable = CanProjectFieldPartBeEdited();
			if (!((Control)(object)this).Page.IsCallback)
			{
				cfRepeater = ProjectCustomFieldRepeater.GetInstance((Repeater)TemplateContainer.FindControl("pfp_Repeater"));
			}
			base.PWA_OnLoad(e);
			if (bIsCreateMode && Guid.Empty == entProjTypeUid)
			{
				CurrentPDPFeature.AddWorkspaceOnLoadStatement("PDP_ProjectField.PDPMethods().AddInlineError(\"" + PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_ENT_PROJTYPE_UID") + "\");");
			}
			if (!((Control)(object)this).Page.IsCallback)
			{
				RebindGrid(forceRefresh: false);
				fieldInfo.Reset();
				formulaFields.Reset();
			}
		}
	}

	private bool CanProjectFieldPartBeEdited()
	{
		if (PjContext == null || !PjContext.IsReadOnly)
		{
			if (!((IPWAPDPPart)this).Editable)
			{
				if (CurrentPDPFeature.InVisibilityMode)
				{
					return !CurrentPDPFeature.HasMppInDocLib;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void ObtainCategoryPermissions()
	{
		if (projUid != Guid.Empty)
		{
			bHasOpenProjectCatPermission = CurrentPDPFeature.HasOpenProjectPermission;
			bHasEditProjectSummaryFieldsPermission = CurrentPDPFeature.HasEditProjectPropertiesPermission;
			bHasSaveProjectCatPermission = CurrentPDPFeature.HasSaveProjectPermission;
		}
		else
		{
			bHasOpenProjectCatPermission = true;
			bHasEditProjectSummaryFieldsPermission = true;
			bHasSaveProjectCatPermission = true;
		}
	}

	private DepartmentsDataSet LoadDepartments()
	{
		if (IsCreateMode)
		{
			return new DepartmentsDataSet();
		}
		if (IsEditingAProject)
		{
			Guid entityUid = projUid;
			Guid entityTypeUid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
			return PjContext.PSI.AdminWebService.ReadDepartmentsByEntity(entityUid, entityTypeUid, PjContext.PageLCID);
		}
		return null;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void PageLoadComplete()
	{
		base.PageLoadComplete();
		if (bHasOpenProjectCatPermission && !((Control)(object)this).Page.IsCallback)
		{
			ReplacePlaceHoldersWithCustomFieldControls();
		}
	}

	private void ReplacePlaceHoldersWithCustomFieldControls()
	{
		bool bShouldSetDirty = false;
		ProjectCustomFieldControlCollection instance = ProjectCustomFieldControlCollection.GetInstance(PJUtility.GetAllControlsWithIdsInHierarchy(((Control)(object)this).Controls));
		foreach (Guid visibleProjectField in visibleProjectFieldList)
		{
			ProjectCustomFieldControl projectCustomFieldControl = instance.ControlForCustomField(visibleProjectField);
			if (projectCustomFieldControl != null)
			{
				Literal literal = new Literal();
				Literal literal2 = new Literal();
				if (projectCustomFieldControl.NamePlaceHolder != null)
				{
					projectCustomFieldControl.NamePlaceHolder.Controls.Add(literal);
					projectCustomFieldControl.NamePlaceHolder.Controls.Add(literal2);
				}
				Label label = new Label();
				label.Style.Add("white-space", "normal");
				if (projectCustomFieldControl.DescriptionPlaceHolder != null)
				{
					projectCustomFieldControl.DescriptionPlaceHolder.Controls.Add(label);
				}
				string[] containingElements = projectCustomFieldControl.ContainingElementIds();
				ProcessCustomFieldControl(visibleProjectField, literal, literal2, label, projectCustomFieldControl.ValuePlaceHolder, containingElements, ref bShouldSetDirty);
			}
		}
		if (bShouldSetDirty)
		{
			string text = "WPDP_" + ((Control)(object)this).ClientID + ".IsDirty = true;";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "SetDirtyForDefaultValue", text);
		}
	}

	private void ProcessCustomFieldControl(Guid customFieldGuid, Literal lblName, Literal requiredControl, Label lblDescription, PlaceHolder pchCFControl, string[] containingElements, ref bool bShouldSetDirty)
	{
		if (cfRenderInfo.TryGetValue(customFieldGuid, out var value))
		{
			if (value.IsReadOnly)
			{
				RenderReadOnlyProjectField(value, lblName, lblDescription, pchCFControl, containingElements);
			}
			else
			{
				RenderReadWriteProjectField(customFieldGuid, value, lblName, lblDescription, pchCFControl, containingElements, ref bShouldSetDirty);
			}
			ShowRequiredControl(requiredControl, value.IsRequired);
		}
	}

	private void RenderReadWriteProjectField(Guid customFieldGuid, ProjectFieldDisplayModel customFieldInfo, Literal lblName, Label lblDescription, PlaceHolder pchCFControl, string[] containingElements, ref bool bShouldSetDirty)
	{
		ArrayList arrayList = new ArrayList();
		ArrayList divBtnPairs = new ArrayList();
		Hashtable htValues = new Hashtable();
		string originalDataValue = null;
		ConversionType conversionType = ConversionType.Invalid;
		ViewField viewField = viewDS[customFieldGuid];
		if (viewField != null)
		{
			lblName.Text = HttpUtility.HtmlEncode(viewField.ConvString);
			TextConverter textConverter = new TextConverter(PjContext);
			textConverter.Configuration.UtcOffsetTicks = PJUtility.CurrentTimeZoneOffset.Ticks;
			textConverter.SetCurrency(CurrentProjCurrency);
			switch (viewField.FieldType)
			{
			case ViewConstants.FieldType.IntrinsicField:
			{
				if (HandleWorkflowStageRelatedField(viewField, pchCFControl, arrayList, divBtnPairs))
				{
					break;
				}
				if (IsSimpleInputField(viewField))
				{
					if (new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") == viewField.Uid)
					{
						lblName.Text = PJUtility.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FIELD_NAME_LABEL");
					}
					else if (new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}") == viewField.Uid)
					{
						lblName.Text = PJUtility.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_START_FIELD_LABEL");
						if (!SPKillSwitch.IsActivated(InputTitleFeatureChangeKillSwitch, "1/10/2018", "InputTitleChange_Feature"))
						{
							viewField.ConvString = PJUtility.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_START_FIELD_LABEL");
						}
					}
					else if (new Guid("{2D2EDD11-A80A-45E1-ACA3-31EA22728EDA}") == viewField.Uid)
					{
						lblName.Text = PJUtility.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FIELD_IDENTIFIER_LABEL");
					}
					CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
					CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = customFieldDataSet.CustomFields.NewCustomFieldsRow();
					customFieldsRow2.MD_PROP_UID = viewField.Uid;
					customFieldsRow2.MD_PROP_TYPE_ENUM = (byte)viewField.ConvType.Value;
					customFieldsRow2.MD_PROP_NAME = viewField.ConvString;
					if (new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") == viewField.Uid || new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}") == viewField.Uid)
					{
						customFieldsRow2.MD_PROP_IS_REQUIRED = true;
					}
					ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = null;
					if (summaryData.ProjectSummaries.Count > 0)
					{
						ProjectCenterDataSet.ProjectSummariesRow projectSummariesRow = summaryData.ProjectSummaries[0];
						if (projectSummariesRow != null && !projectSummariesRow.IsNull(viewField.SQLName))
						{
							ProjectDataSet projectDataSet = new ProjectDataSet();
							projectCustomFieldsRow = projectDataSet.ProjectCustomFields.NewProjectCustomFieldsRow();
							projectCustomFieldsRow.MD_PROP_UID = viewField.Uid;
							projectCustomFieldsRow.FIELD_TYPE_ENUM = (byte)viewField.ConvType.Value;
							switch (viewField.ConvType.Value)
							{
							case ConversionType.String:
								projectCustomFieldsRow.TEXT_VALUE = (string)projectSummariesRow[viewField.SQLName];
								originalDataValue = projectCustomFieldsRow.TEXT_VALUE;
								break;
							case ConversionType.Date:
								if (viewField.Uid.Equals(new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}")) || viewField.Uid.Equals(new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}")))
								{
									projectCustomFieldsRow.DATE_VALUE = PSDataTable.GetColumnAsDateTime(projectSummariesRow, viewField.SQLName).Date;
								}
								else
								{
									projectCustomFieldsRow.DATE_VALUE = PSDataTable.GetColumnAsDateTime(projectSummariesRow, viewField.SQLName);
								}
								originalDataValue = textConverter.Date.ToString(projectCustomFieldsRow.DATE_VALUE, DateFormatType.SmartShortDateTime);
								break;
							case ConversionType.Duration:
								projectCustomFieldsRow.DUR_VALUE = (int)projectSummariesRow[viewField.SQLName];
								break;
							case ConversionType.Percent:
							case ConversionType.Cost:
							case ConversionType.Number:
							case ConversionType.PercentWithDecimals:
								projectCustomFieldsRow.NUM_VALUE = (decimal)projectSummariesRow[viewField.SQLName];
								break;
							}
						}
					}
					if (bIsCreateMode && new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}") == viewField.Uid)
					{
						projectCustomFieldsRow = new ProjectDataSet().ProjectCustomFields.NewProjectCustomFieldsRow();
						projectCustomFieldsRow.MD_PROP_UID = viewField.Uid;
						projectCustomFieldsRow.FIELD_TYPE_ENUM = (byte)viewField.ConvType.Value;
						projectCustomFieldsRow.DATE_VALUE = PJUtility.GetTodaysLocalDate();
					}
					CustomFieldUtil.HtmlCFRow htmlCFRow2 = CustomFieldUtil.BuildCFInputRow(pchCFControl, customFieldsRow2, viewField.Uid.ToString(), (projectCustomFieldsRow == null) ? new Hashtable() : CustomFieldUtil.CreateCfValueHashTable(new DataRow[1] { projectCustomFieldsRow }), arrayList, divBtnPairs, useSecondaryUid: false, fieldReadOnly: false, isBulkEdit: false, CurrentProjCurrency, loadDefaultForLU: true, forceSingleValue: false, lookupTableDS, serverSeparator, ((Control)(object)this).Page, PjContext, !Editable);
					htmlCFRow2.AccessPerms = Microsoft.Office.Project.Server.Library.Security.FieldAccessID.ReadWriteAccess;
					_cfs.AddCFs(htmlCFRow2);
					if (!customFieldsRow2.MD_PROP_IS_REQUIRED || !bValidProj)
					{
						break;
					}
					foreach (Control item in arrayList)
					{
						if (!(item is HtmlInputText htmlInputText) || !IsCreateMode)
						{
							continue;
						}
						Control control4 = htmlInputText.Parent.FindControl("errs");
						if (control4 == null)
						{
							Panel panel2 = new Panel();
							panel2.ID = "errs";
							panel2.Style["display"] = "block";
							control4 = panel2;
							htmlInputText.Parent.Controls.Add(control4);
						}
						RequiredFieldValidator requiredFieldValidator2 = new RequiredFieldValidator();
						requiredFieldValidator2.ControlToValidate = htmlInputText.ID;
						requiredFieldValidator2.ErrorMessage = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_SHARED_ERROR_FIELD_NULL");
						requiredFieldValidator2.Display = ValidatorDisplay.Dynamic;
						requiredFieldValidator2.CssClass = "ms-error";
						control4.Controls.Add(requiredFieldValidator2);
						if (new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") == viewField.Uid)
						{
							htmlInputText.MaxLength = 200;
							RegularExpressionValidator regularExpressionValidator = new RegularExpressionValidator();
							regularExpressionValidator.ControlToValidate = htmlInputText.ID;
							regularExpressionValidator.ErrorMessage = PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_NAME_HAS_INVALID_CHARS");
							regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
							regularExpressionValidator.CssClass = "ms-error";
							regularExpressionValidator.ValidationExpression = "^[^\\\\#:;<>/|\\?~%\\{\\}\\.\\*\\+'\"]*$";
							control4.Controls.Add(regularExpressionValidator);
							if (bIsCreateMode)
							{
								CurrentPDPFeature.AddWorkspaceOnLoadStatement("document.getElementById(\"" + htmlInputText.ClientID + "\").focus();");
							}
						}
					}
					break;
				}
				if (new Guid("837AAFA9-FA1A-49C0-8A08-6B007865991B") == viewField.Uid)
				{
					HtmlTextArea htmlTextArea = new HtmlTextArea();
					htmlTextArea.ID = "idCF_" + viewField.Uid.ToString();
					htmlTextArea.Style[HtmlTextWriterStyle.Width] = "75%";
					htmlTextArea.Style["min-height"] = "84px";
					htmlTextArea.Style["min-width"] = "388px";
					htmlTextArea.Attributes.Add("GUID", viewField.Uid.ToString());
					htmlTextArea.Attributes.Add("class", "ms-long");
					htmlTextArea.Attributes.Add("dir", "none");
					htmlTextArea.Attributes.Add("title", viewField.ConvString.ToString());
					htmlTextArea.Attributes.Add("norte", "true");
					htmlTextArea.Disabled = true;
					if (summaryData.ProjectSummaries.Count > 0)
					{
						ProjectCenterDataSet.ProjectSummariesRow projectSummariesRow2 = summaryData.ProjectSummaries[0];
						if (projectSummariesRow2 != null && !projectSummariesRow2.IsNull(viewField.SQLName))
						{
							htmlTextArea.InnerText = textConverter.String.ToString(projectSummariesRow2[viewField.SQLName]);
						}
					}
					arrayList.Add(htmlTextArea);
					HtmlTableCell htmlTableCell = new HtmlTableCell();
					htmlTableCell.Style[HtmlTextWriterStyle.Width] = "100%";
					htmlTableCell.Controls.Add(htmlTextArea);
					CustomFieldUtil.HtmlCFRow htmlCFRow3 = new CustomFieldUtil.HtmlCFRow();
					htmlCFRow3.Cells.Add(htmlTableCell);
					htmlCFRow3.CFControl = htmlTextArea;
					htmlCFRow3.AccessPerms = Microsoft.Office.Project.Server.Library.Security.FieldAccessID.ReadWriteAccess;
					pchCFControl.Controls.Add(htmlCFRow3);
					_cfs.AddCFs(htmlCFRow3);
					break;
				}
				if (new Guid("{759C6AD4-AAA3-4B50-9522-548229854CD8}") == viewField.Uid)
				{
					HtmlGenericControl htmlGenericControl = new HtmlGenericControl("DIV");
					pchCFControl.Controls.AddAt(0, htmlGenericControl);
					HtmlInputText htmlInputText2 = new HtmlInputText();
					htmlInputText2.ID = viewField.Uid.ToString();
					htmlInputText2.Attributes["GUID"] = viewField.Uid.ToString();
					htmlInputText2.Attributes["SELECTEDGUID"] = "";
					htmlInputText2.Disabled = true;
					htmlInputText2.Style[HtmlTextWriterStyle.Width] = "315px";
					htmlInputText2.Attributes["title"] = viewField.ConvString;
					htmlInputText2.Style[HtmlTextWriterStyle.MarginLeft] = "3px";
					pchCFControl.Controls.Add(htmlInputText2);
					htmlGenericControl.Controls.Add(htmlInputText2);
					HtmlButton htmlButton = new HtmlButton();
					htmlGenericControl.Controls.Add(htmlButton);
					htmlButton.InnerText = PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_BROWSE");
					if (!KillSwitch.FocusResetKillSwitch_IsActivated)
					{
						htmlButton.Attributes["onclick"] = "ResPicker_GetOwner(event,7, '', document.getElementById('" + htmlInputText2.ClientID + "'), WPDP_" + ((Control)(object)this).ClientID + ",\"" + PJUtility.GetLocalizedString("LIBRARY_RESPICKER_TITLE") + "\"); return false;";
					}
					else
					{
						htmlButton.Attributes["onclick"] = "ResPicker_GetOwner(7, '', document.getElementById('" + htmlInputText2.ClientID + "'), WPDP_" + ((Control)(object)this).ClientID + ",\"" + PJUtility.GetLocalizedString("LIBRARY_RESPICKER_TITLE") + "\"); return false;";
					}
					htmlButton.Style.Add(HtmlTextWriterStyle.Width, "auto");
					htmlButton.Attributes["title"] = viewField.ConvString;
					htmlButton.Attributes["type"] = "button";
					htmlButton.Disabled = true;
					if (bValidProj)
					{
						ProjectCenterDataSet.ProjectSummariesRow projectSummariesRow3 = null;
						bool flag = false;
						if (summaryData.ProjectSummaries.Count > 0)
						{
							projectSummariesRow3 = summaryData.ProjectSummaries[0];
							flag = projectSummariesRow3 != null && !projectSummariesRow3.IsNull(viewField.SQLName);
						}
						if (bIsCreateMode)
						{
							htmlInputText2.Attributes["SELECTEDGUID"] = PjContext.UserGuid.ToString();
							ResourceDataSet.ResourcesRow resourcesRow = activeUserListDS.Resources.FindByRES_UID(PjContext.UserGuid);
							if (resourcesRow != null)
							{
								htmlInputText2.Value = resourcesRow.RES_NAME;
							}
						}
						else if (flag)
						{
							foreach (ResourceDataSet.ResourcesRow resource in activeUserListDS.Resources)
							{
								if (resource.RES_UID.Equals(projectSummariesRow3.WRES_UID))
								{
									htmlInputText2.Attributes["SELECTEDGUID"] = resource.RES_UID.ToString();
									htmlInputText2.Value = resource.RES_NAME;
									originalDataValue = htmlInputText2.Attributes["SELECTEDGUID"];
									break;
								}
							}
						}
					}
					arrayList.Add(htmlInputText2);
					CustomFieldUtil.HtmlCFRow htmlCFRow4 = new CustomFieldUtil.HtmlCFRow();
					htmlCFRow4.CFControl = htmlButton;
					htmlCFRow4.AccessPerms = Microsoft.Office.Project.Server.Library.Security.FieldAccessID.ReadWriteAccess;
					_cfs.AddCFs(htmlCFRow4);
					htmlCFRow4 = new CustomFieldUtil.HtmlCFRow();
					htmlCFRow4.CFControl = htmlInputText2;
					htmlCFRow4.AccessPerms = Microsoft.Office.Project.Server.Library.Security.FieldAccessID.ReadAccess;
					_cfs.AddCFs(htmlCFRow4);
					break;
				}
				if (new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}") == viewField.Uid)
				{
					lblName.Text = PJUtility.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_START_FIELD_LABEL");
				}
				if (new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}") == viewField.Uid)
				{
					lblName.Text = PJUtility.GetLocalizedString("WEBPARTS_PROJECTFIELDPART_PDP_PROJECT_FINISH_FIELD_LABEL");
				}
				if (summaryData.ProjectSummaries.Count <= 0 || summaryData.ProjectSummaries.Columns[viewField.SQLName] == null)
				{
					break;
				}
				string empty2 = string.Empty;
				ProjectCenterDataSet.ProjectSummariesRow projectSummariesRow4 = summaryData.ProjectSummaries[0];
				if (!projectSummariesRow4.IsNull(viewField.SQLName))
				{
					switch (viewField.ConvType.Value)
					{
					case ConversionType.String:
					case ConversionType.HyperlinkFriendlyName:
						empty2 = textConverter.String.ToString(projectSummariesRow4[viewField.SQLName]);
						break;
					case ConversionType.FinishDate:
						empty2 = textConverter.Date.ToString(projectSummariesRow4[viewField.SQLName], DateFormatType.ShortDate);
						break;
					case ConversionType.Date:
						empty2 = textConverter.Date.ToString(projectSummariesRow4[viewField.SQLName]);
						break;
					case ConversionType.Duration:
						empty2 = textConverter.Duration.ToString(projectSummariesRow4[viewField.SQLName]);
						break;
					case ConversionType.Cost:
						empty2 = textConverter.Cost.ToString(projectSummariesRow4[viewField.SQLName]);
						break;
					case ConversionType.Number:
						empty2 = textConverter.Number.ToString(projectSummariesRow4[viewField.SQLName]);
						break;
					case ConversionType.Percent:
					case ConversionType.PercentWithDecimals:
						empty2 = textConverter.Percent.ToString(projectSummariesRow4[viewField.SQLName]);
						break;
					default:
						empty2 = textConverter.ToString(viewField.ConvType.Value, projectSummariesRow4[viewField.SQLName]);
						break;
					}
					pchCFControl.Controls.Add(new LiteralControl(empty2));
				}
				break;
			}
			case ViewConstants.FieldType.EnterpriseCustomField:
			{
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = cfDS.CustomFields.FindByMD_PROP_UID(viewField.Uid);
				Guid empty = Guid.Empty;
				if (!customFieldsRow.IsMD_PROP_DESCRIPTIONNull())
				{
					lblDescription.Text = HttpUtility.HtmlEncode(customFieldsRow.MD_PROP_DESCRIPTION);
				}
				if (wfDS != null)
				{
					empty = WorkflowStatus.FindCurrentStageUniqueId(wfDS);
					WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = wfDS.WorkflowStageCustomFields.FindBySTAGE_UIDMD_PROP_UID(empty, viewField.Uid);
					if (workflowStageCustomFieldsRow != null)
					{
						customFieldsRow.MD_PROP_IS_REQUIRED |= workflowStageCustomFieldsRow.REQUIRED;
						if (workflowStageCustomFieldsRow.READ_ONLY)
						{
							customFieldsRow.MD_PROP_FORMULA = "";
						}
						customFieldsRow.AcceptChanges();
					}
				}
				Microsoft.Office.Project.Server.Library.Security.FieldAccessID fieldPerms = _cfs.GetFieldPerms(viewField.Uid);
				if (fieldPerms == Microsoft.Office.Project.Server.Library.Security.FieldAccessID.DenyAccess)
				{
					break;
				}
				ConversionType value = viewField.ConvType.Value;
				ProjectCenterDataSet.ProjectSummaryCustomFieldsRow cfRow = null;
				Microsoft.Office.Project.PWA.ProjectDetailPagesCore.CustomFieldData.GetCustomFieldData(customFieldGuid, textConverter, value, summaryData.ProjectSummaryCustomFields, out htValues, out cfRow, out originalDataValue);
				if (!bIsCreateMode && htValues.Count < 1 && !customFieldsRow.IsMD_PROP_DEFAULT_VALUENull() && !Guid.Empty.Equals(customFieldsRow.MD_PROP_DEFAULT_VALUE))
				{
					htValues.Add(PSUtility.NewSequentialUid(), new Guid[0]);
				}
				conversionType = GetConversionUpdateType(viewField.ConvType.Value);
				CustomFieldUtil.HtmlCFRow htmlCFRow = CustomFieldUtil.BuildCFInputRow(pchCFControl, cfDS.CustomFields.FindByMD_PROP_UID(viewField.Uid), viewField.Uid.ToString(), htValues, arrayList, divBtnPairs, useSecondaryUid: false, fieldPerms == Microsoft.Office.Project.Server.Library.Security.FieldAccessID.ReadAccess, isBulkEdit: false, CurrentProjCurrency, loadDefaultForLU: true, forceSingleValue: false, lookupTableDS, serverSeparator, ((Control)(object)this).Page, PjContext, ref bShouldSetDirty, !Editable);
				htmlCFRow.AccessPerms = fieldPerms;
				_cfs.AddCFs(htmlCFRow);
				if (customFieldInfo.IsReadOnly && cfRow != null && cfRow.RowState == DataRowState.Unchanged)
				{
					cfRow.SetModified();
				}
				if (!bMultiLineSeen && customFieldsRow.MD_PROP_IS_MULTILINE_TEXT)
				{
					bMultiLineSeen = true;
					EnableMultiLineEditOnPage();
				}
				List<string> list = new List<string>();
				if (customFieldsRow.MD_PROP_IS_REQUIRED && bValidProj && IsCreateMode)
				{
					foreach (Control item2 in arrayList)
					{
						if (item2 is HtmlInputText || item2 is HtmlTextArea)
						{
							Control control2 = item2.Parent.FindControl("errs");
							if (control2 == null)
							{
								Panel panel = new Panel();
								panel.ID = "errs";
								panel.Style["display"] = "block";
								control2 = panel;
								item2.Parent.Controls.Add(control2);
							}
							RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
							requiredFieldValidator.ControlToValidate = item2.ID;
							requiredFieldValidator.ID = GetValidatorControlId();
							requiredFieldValidator.ErrorMessage = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_SHARED_ERROR_FIELD_NULL");
							requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
							requiredFieldValidator.CssClass = "ms-error";
							control2.Controls.Add(requiredFieldValidator);
							list.Add(requiredFieldValidator.ClientID);
						}
					}
				}
				EnableDepartmentalCustomFieldFiltering(containingElements, customFieldGuid, customFieldsRow, list);
				break;
			}
			}
		}
		foreach (Control item3 in arrayList)
		{
			if (item3 is HtmlInputText || item3 is HtmlSelect || item3 is HtmlTextArea)
			{
				fieldInfo.Add(item3);
				HtmlControl htmlControl = item3 as HtmlControl;
				htmlControl.Attributes["origValue"] = originalDataValue;
				if (conversionType != ConversionType.Invalid)
				{
					htmlControl.Attributes["ConvUpdatePrefix"] = TextConversionCallbackHandler.GetCallackArgPrefix(item3.ClientID, conversionType, CurrentProjCurrency);
				}
			}
		}
		Lazy<char> serverListSeparator = new Lazy<char>(delegate
		{
			if (string.IsNullOrEmpty(lookupTableSeparator))
			{
				serverSeparator = PjContext.PSI.AdminWebService.ReadServerListSeparator();
				lookupTableSeparator = serverSeparator + " ";
			}
			return serverSeparator;
		});
		CustomFieldUtil.WriteDefaultTreePickerCallback(((Control)(object)this).Page, null, PjContext, serverListSeparator);
		CustomFieldUtil.WriteToggleDiv(((Control)(object)this).Page);
		CustomFieldUtil.AddLTBtnEvents(divBtnPairs, PsiUrl);
	}

	private bool IsSimpleInputField(ViewField field)
	{
		if (!(new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") == field.Uid) && !(new Guid("{2D2EDD11-A80A-45E1-ACA3-31EA22728EDA}") == field.Uid))
		{
			if (new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}") == field.Uid)
			{
				return !CurrentPDPFeature.InVisibilityMode;
			}
			return false;
		}
		return true;
	}

	private void RenderReadOnlyProjectField(ProjectFieldDisplayModel customFieldInfo, Literal lblName, Label lblDescription, PlaceHolder pchCFControl, string[] containingElements)
	{
		if (!string.IsNullOrEmpty(customFieldInfo.Name))
		{
			lblName.Text = HttpUtility.HtmlEncode(customFieldInfo.Name);
		}
		if (!string.IsNullOrEmpty(customFieldInfo.Description))
		{
			lblDescription.Text = HttpUtility.HtmlEncode(customFieldInfo.Description);
		}
		RenderReadOnlyDisplayValueForProjectField(customFieldInfo, pchCFControl);
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = cfDS.CustomFields.FindByMD_PROP_UID(customFieldInfo.CustomFieldUid);
		if (customFieldsRow != null)
		{
			List<string> validatorCtrlIds = new List<string>();
			EnableDepartmentalCustomFieldFiltering(containingElements, customFieldInfo.CustomFieldUid, customFieldsRow, validatorCtrlIds);
		}
	}

	private void RenderReadOnlyDisplayValueForProjectField(ProjectFieldDisplayModel customFieldInfo, PlaceHolder pchCFControl)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		HtmlControl htmlControl = new HtmlGenericControl("div");
		htmlControl.Attributes.Add("GUID", customFieldInfo.CustomFieldUid.ToString());
		Literal literal = new Literal();
		if (!string.IsNullOrEmpty(customFieldInfo.DisplayValue))
		{
			if (customFieldInfo.IsRichText)
			{
				literal.Text = SafeHtmlWrapper.MakeSafe(customFieldInfo.DisplayValue);
			}
			else
			{
				literal.Text = HttpUtility.HtmlEncode(customFieldInfo.DisplayValue);
			}
		}
		htmlControl.Controls.Add(literal);
		tableCell.Controls.Add(htmlControl);
		tableRow.Cells.Add(tableCell);
		pchCFControl.Controls.Add(tableRow);
		if (customFieldInfo.IsFormula)
		{
			formulaFields.Add(htmlControl);
		}
	}

	private string GetValidatorControlId()
	{
		validatorCount++;
		return "vldtr" + validatorCount;
	}

	private static void ShowRequiredControl(Literal requiredControl, bool show)
	{
		requiredControl.Visible = show;
		if (show)
		{
			requiredControl.Text = "<span class=\"ms-formvalidation\">&nbsp;*&nbsp;</span>";
		}
	}

	private void EnableMultiLineEditOnPage()
	{
		CurrentPDPFeature.AddWorkspaceOnLoadStatement("\r\n            RTE.CanvasEvents.registerListener(RTE.CanvasEvents.editableRegionChangedEvent, Function.createDelegate(null, function (sender, args) { if (PDP_ProjectField.Writability) WPDP_" + ((Control)(object)this).ClientID + ".IsDirty = WPDP_" + ((Control)(object)this).ClientID + ".IsDirty | RTE.DirtyBitManager.isDirty(); } )); \r\n            ");
		if (SPRibbon.GetCurrent(((Control)(object)this).Page) != null)
		{
			((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page)).CommandUIVisible = true;
			SPRibbon.GetCurrent(((Control)(object)this).Page).MakeRTEContextualTabsAvailable("WSSRTE");
			((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page)).EnableVisibilityContext("WSSRTE");
			((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page)).TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout");
			((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page)).TrimById("Ribbon.EditingTools.CPEditTab.Layout");
			((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page)).TrimById("Ribbon.EditingTools.CPInsert.WebParts");
		}
		RibbonInitializer ribbonInitializer = new RibbonInitializer(((Control)(object)this).Page);
		ribbonInitializer.VisibleTabs = new RibbonTab[1] { RibbonTab.SPRibbon_FormatTextTabId };
		ribbonInitializer.Initialize(PjContext);
	}

	private bool HandleWorkflowStageRelatedField(ViewField dr, PlaceHolder pchCFControl, ArrayList clientIdAl, ArrayList divBtnPairs)
	{
		bool flag = false;
		if (Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStageNameUid == dr.Uid || Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowPhaseNameUid == dr.Uid || Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStageInfoUid == dr.Uid || Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStateUid == dr.Uid || Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStateNameUid == dr.Uid)
		{
			flag = true;
			WorkflowStageSummaryData currentStageData = CurrentPDPFeature.CurrentStageData;
			byte b = System.Convert.ToByte(CustomField.Type.TEXT, CultureInfo.InvariantCulture);
			CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.NewCustomFieldsRow();
			customFieldsRow.MD_PROP_UID = dr.Uid;
			customFieldsRow.MD_PROP_TYPE_ENUM = b;
			customFieldsRow.MD_PROP_NAME = dr.ConvString;
			ProjectDataSet projectDataSet = new ProjectDataSet();
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = projectDataSet.ProjectCustomFields.NewProjectCustomFieldsRow();
			projectCustomFieldsRow.MD_PROP_UID = dr.Uid;
			projectCustomFieldsRow.FIELD_TYPE_ENUM = b;
			projectCustomFieldsRow.TEXT_VALUE = GetWorkflowStageValue(currentStageData, dr.Uid);
			CustomFieldUtil.HtmlCFRow htmlCFRow = CustomFieldUtil.BuildCFInputRow(pchCFControl, customFieldsRow, dr.Uid.ToString(), CustomFieldUtil.CreateCfValueHashTable(new DataRow[1] { projectCustomFieldsRow }), clientIdAl, divBtnPairs, useSecondaryUid: false, fieldReadOnly: false, isBulkEdit: false, null, loadDefaultForLU: true, forceSingleValue: false, lookupTableDS, serverSeparator, ((Control)(object)this).Page, PjContext, !Editable);
			htmlCFRow.AccessPerms = Microsoft.Office.Project.Server.Library.Security.FieldAccessID.ReadAccess;
			_cfs.AddCFs(htmlCFRow);
		}
		return flag;
	}

	private static string GetWorkflowStageValue(WorkflowStageSummaryData currentStageData, Guid customFieldUid)
	{
		if (customFieldUid == Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStageNameUid)
		{
			return currentStageData.StageName;
		}
		if (customFieldUid == Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowPhaseNameUid)
		{
			return currentStageData.PhaseName;
		}
		if (customFieldUid == Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStageInfoUid)
		{
			return currentStageData.StageInfo;
		}
		if (customFieldUid == Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStateUid || customFieldUid == Microsoft.Office.Project.Server.Library.Workflow.CustomFields.WorkflowStateNameUid)
		{
			return currentStageData.StageState;
		}
		return string.Empty;
	}

	private static ConversionType GetConversionUpdateType(ConversionType typeOfCustomField)
	{
		if (ConversionType.Cost == typeOfCustomField)
		{
			return typeOfCustomField;
		}
		return ConversionType.Invalid;
	}

	private void EnableDepartmentalCustomFieldFiltering(string[] containingElements, Guid customFieldGuid, CustomFieldDataSet.CustomFieldsRow cfRowDefinition, List<string> validatorCtrlIds)
	{
		if (IsDataEntryMode)
		{
			string departmentalFilteringStartupScript = DepartmentalCustomFields.GetDepartmentalFilteringStartupScript(new CustomFieldInformation(cfRowDefinition), HideCFForCurrentDepartment(cfRowDefinition), containingElements, validatorCtrlIds.ToArray());
			if (!string.IsNullOrEmpty(departmentalFilteringStartupScript))
			{
				string key = "cfBlock_" + GetFullClientId(customFieldGuid, cfRowDefinition.MD_PROP_ID.ToString(CultureInfo.InvariantCulture));
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), key, departmentalFilteringStartupScript, addScriptTags: true);
			}
		}
	}

	private bool HideCFForCurrentDepartment(CustomFieldDataSet.CustomFieldsRow cfRowDefinition)
	{
		if (cfRowDefinition == null || cfRowDefinition.IsMD_PROP_DEPARTMENT_UIDNull())
		{
			return false;
		}
		DepartmentsDataSet departmentsDataSet = LoadDepartments();
		if (departmentsDataSet != null)
		{
			return departmentsDataSet.Departments.FindByDEPARTMENT_UID(cfRowDefinition.MD_PROP_DEPARTMENT_UID) == null;
		}
		return false;
	}

	private string GetFullClientId(Guid customFieldUid, string controlId)
	{
		return cfRepeater.ClientIdForCustomField(customFieldUid, ((Control)(object)this).ClientID) + "_" + controlId;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void PWA_OnPreRender(EventArgs e)
	{
		if (!PDPFeature.IsPageInPDPContext(((Control)(object)this).Page) || !bHasOpenProjectCatPermission)
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "NoPerm", $"var WPDP_{((Control)(object)this).ClientID} =  {{}};");
			return;
		}
		ScriptLink.EnableScriptGlobalization = true;
		base.PWA_OnPreRender(e);
		idXmlCurrency.ID = "idXmlCurrency";
		idXmlFieldsData.ID = "idXmlFieldsData";
		idXmlProjectFields.ID = "idXmlProjectFields";
		((Control)(object)this).Controls.Add(idXmlCurrency);
		((Control)(object)this).Controls.Add(idXmlFieldsData);
		((Control)(object)this).Controls.Add(idXmlProjectFields);
		if (ShouldCustomFieldsBeEnabled())
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "startup1_" + ((Control)(object)this).ClientID, "WPDP_" + ((Control)(object)this).ClientID + ".EnablePart = function(bEnable) {\nPDP_ProjectField.Writability=bEnable;\n" + CustomFieldUtil.WriteCFEnabler(_cfs, enableControl: false) + "\n}\n", addScriptTags: true);
			if ((bIsCreateMode && entProjTypeUid != Guid.Empty) || ((IPWAPDPPart)this).Editable)
			{
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "enabler" + ((Control)(object)this).ClientID, "WPDP_" + ((Control)(object)this).ClientID + ".EnablePart(true);", addScriptTags: true);
			}
		}
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "CreateMode", "PDP_ProjectField.CreateMode = " + (bIsCreateMode ? "true" : "false") + ";");
		AddWCAlertConstants();
		IEnumerable<ProjectFieldPartBase> source = OpenProjectFieldParts();
		ProjectFieldPartBase projectFieldPartBase = source.First();
		ProjectFieldScriptElements projectFieldScriptElements = new ProjectFieldScriptElements("ProjectFieldInfo");
		ProjectFieldScriptElements projectFieldScriptElements2 = new ProjectFieldScriptElements("ProjectFormulaFields");
		if (this == projectFieldPartBase)
		{
			projectFieldScriptElements.AddProjectFieldInfoRange(source.Select((ProjectFieldPartBase pfp) => pfp.fieldInfo));
			projectFieldScriptElements2.AddProjectFieldInfoRange(source.Select((ProjectFieldPartBase pfp) => pfp.formulaFields));
		}
		if (projectFieldPartBase != this || projectFieldScriptElements.IsEmpty)
		{
			CreateWPDPScriptObject("ctx.Completed()");
		}
		else
		{
			CreateWPDPScriptObject(((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "PDP_ProjectField.RetrieveProjectFieldData(ProjectFieldInfo, false)", "PDP_ProjectField.SaveCompletedCallback", "ctx", "PDP_ProjectField.SaveErrorCallback", useAsync: false));
			projectFieldScriptElements.RegisterScriptDeclaration(((Control)(object)this).Page);
			for (int num = 0; num < summaryData.ProjectSummaryCustomFields.Count; num++)
			{
				if (summaryData.ProjectSummaryCustomFields[num].RowState == DataRowState.Modified)
				{
					summaryData.ProjectSummaryCustomFields[num].Delete();
				}
			}
			cfDS.CustomFields.AcceptChanges();
			idXmlProjectFields.Value = ConvertPJCenterDSToPJDS(summaryData).GetXml();
			idXmlFieldsData.Value = cfDS.GetXml();
			idXmlCurrency.Value = "<CURRENCY>" + CurrentProjCurrency + "</CURRENCY>";
			string text = string.Format(CultureInfo.InvariantCulture, "PDP_ProjectField.XmlInputsClientIDs = {{}}; PDP_ProjectField.XmlInputsClientIDs.idXmlProjectFields = '{0}'; PDP_ProjectField.XmlInputsClientIDs.idXmlFieldsData = '{1}'; PDP_ProjectField.XmlInputsClientIDs.idXmlCurrency = '{2}';", new object[3] { idXmlProjectFields.ClientID, idXmlFieldsData.ClientID, idXmlCurrency.ClientID });
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "XmlProjectFieldClientIDs", text);
		}
		if (!projectFieldScriptElements2.IsEmpty)
		{
			projectFieldScriptElements2.RegisterScriptDeclaration(((Control)(object)this).Page);
		}
		if (projectFieldPartBase == this)
		{
			ScriptLink.Register(((Control)(object)this).Page, PJUtility.PWALibraryPath("PDPProjectField.js"), false);
			AddCallackEventFunctions();
			if (bIsCreateMode)
			{
				HandleCreationModeStatusScript();
			}
			else if (!projectFieldScriptElements.IsEmpty)
			{
				AddSaveModeScript();
			}
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "OnChangeHanding", OnChangeScriptContents(), addScriptTags: true);
		}
	}

	private IEnumerable<ProjectFieldPartBase> OpenProjectFieldParts()
	{
		SPListItem listItem = SPContext.Current.ListItem;
		WebPartManager webPartManager = ((WebPart)(object)this).WebPartManager;
		ISharePointListItem instance = SharePointListItem.GetInstance(listItem, (SPWebPartManager)(object)((webPartManager is SPWebPartManager) ? webPartManager : null));
		return WSSWebPartUtility.GetOpenWebParts<ProjectFieldPartBase>(instance);
	}

	private void AddWCAlertConstants()
	{
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "WCAlertConstants", string.Format(CultureInfo.InvariantCulture, "var WCAlertConstants = {{ vbOKCancel: {0}, vbOK: {1}, vbQuestion: {2} }};", new object[3] { 1, 1, 32 }));
	}

	private void AddCallackEventFunctions()
	{
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ServerCallbackMethods", "\r\n            function ProjectField_RetrieveUpdatesCallbackEvent(updateRequestXml, context)\r\n            {\r\n               " + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "updateRequestXml", "PDP_ProjectField.RetrieveUpdatesCallBack", "context", useAsync: false) + "\r\n            }\r\n\r\n            function ProjectField_CancelCorrelationCallbackEvent(context)\r\n            {\r\n              " + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "'<CORRELATIONCANCELED/>'", "PDP_ProjectField.CorrelationCanceledCallBack", "context", useAsync: false) + "\r\n            }");
	}

	private void AddSaveModeScript()
	{
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "SaveWebPartMethods", "\r\n            WPDP_" + ((Control)(object)this).ClientID + ".PostSave = function(context) { PDP_ProjectField.PostSave(context); };\r\n            WPDP_" + ((Control)(object)this).ClientID + ".PreviousJobFailed = function(context) { PDP_ProjectField.PreviousJobFailed(context); };\r\n            WPDP_" + ((Control)(object)this).ClientID + ".Validate = function() { return PDP_ProjectField.ValidateFieldData(); };\r\n            ", addScriptTags: true);
	}

	private bool ShouldCustomFieldsBeEnabled()
	{
		if (!bValidProj || (!bIsCreateMode && !bHasEditProjectSummaryFieldsPermission))
		{
			return false;
		}
		return true;
	}

	private string OnChangeScriptContents()
	{
		string text = "this.style.color=''; WPDP_" + ((Control)(object)this).ClientID + ".IsDirty = true;";
		string departmentChangeScript = DepartmentalCustomFields.GetDepartmentChangeScript("this.attributes[\"LTValue\"].nodeValue");
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "this.attributes[\"ConvUpdatePrefix\"].nodeValue + this.value", "PDP_ProjectField.TextConversionCallback", "null", useAsync: false);
		return "\r\n\r\n         if (typeof(ProjectFieldInfo)!='undefined') {\r\n\r\n            for (var i = 0; i < ProjectFieldInfo.length; i++)\r\n            {\r\n               if (ProjectFieldInfo[i].attributes[\"GUID\"].nodeValue == '" + CustomField.PROJECT_DEPARTMENT_MD_PROP_UID.ToString() + "')\r\n               {\r\n                  ProjectFieldInfo[i].onchange = function() {" + text + departmentChangeScript + " }\r\n               }\r\n               else if (null != ProjectFieldInfo[i].attributes[\"ConvUpdatePrefix\"])\r\n               {\r\n                  ProjectFieldInfo[i].onchange = function() {" + text + callbackEventReference + " }\r\n               }\r\n               else\r\n               {\r\n                  ProjectFieldInfo[i].onchange = function() {" + text + " }\r\n               }\r\n               ProjectFieldInfo[i].onfocus = function(event) { var eventTarget = (window.event != null) ? window.event.srcElement : event.target; PDP_ProjectField.PDPMethods().StoreFocus(eventTarget); }\r\n            }\r\n         }\r\n         " + BuildProjectFieldUidVariable("ProjectName_GUID", "{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") + BuildProjectFieldUidVariable("ProjectStartDate_GUID", "{3317C796-5FA1-4231-9212-A4C90A2CE05F}") + BuildProjectFieldUidVariable("ProjectOwner_GUID", "{759C6AD4-AAA3-4B50-9522-548229854CD8}") + PJUtility.GenerateLocStringScript("PDP_CF_WARNING_NAME_CHANGE") + PJUtility.GenerateLocStringScript("PDP_CF_WARNING_START_CHANGE");
	}

	private static string BuildProjectFieldUidVariable(string variableName, string fieldUniqueUid)
	{
		return string.Format("PDP_ProjectField.{0} = '{1}'.toLowerCase();{2}", variableName, new Guid(fieldUniqueUid).ToString("D"), Environment.NewLine);
	}

	private void HandleCreationModeStatusScript()
	{
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "PostSaveAction", "\r\n            WPDP_" + ((Control)(object)this).ClientID + ".PostSave = function(context) { PDP_ProjectField.PollCreateStatus(context); };\r\n            PDP_ProjectField.MSG_WAITING_FOR_CREATE = unescape(\"" + PJUtility.PJEscape(PJUtility.GetLocalizedString("PDP_CF_WAITING_FOR_CREATE")) + "\");\r\n            PDP_ProjectField.MSG_WAITING_FOR_CREATE_FAILED = unescape(\"" + PJUtility.PJEscape(PJUtility.GetLocalizedString("PDP_CF_ERROR_WAITING_FOR_CREATE", PjContext.Web.ServerRelativeUrl)) + "\");\r\n            PDP_ProjectField.CheckCreateStatus = function(ctx) {\r\n              " + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "PDP_ProjectField.CreatedProjectQuery()", "PDP_ProjectField.CreateStatusCallBack", "ctx", "PDP_ProjectField.CreateStatusErrorCallBack", useAsync: false) + "\r\n         }", addScriptTags: true);
	}

	private bool IsFieldHiddenForCreate(Guid fieldUid)
	{
		return finishDateCFUid == fieldUid;
	}

	private List<Guid> GetVisibleFieldsForCurrentView()
	{
		List<Guid> list = new List<Guid>();
		if (FieldList != null)
		{
			Guid[] fieldList = FieldList;
			foreach (Guid guid in fieldList)
			{
				ViewField viewField = viewDS[guid];
				if (viewField != null && (!bIsCreateMode || !IsFieldHiddenForCreate(guid)))
				{
					list.Add(guid);
				}
			}
		}
		return list;
	}

	internal void RebindGrid(bool forceRefresh)
	{
		GatherAndLoadCFList(forceRefresh);
		_cfs = new CustomFieldUtil.CFInfo();
		visibleProjectFieldList = GetVisibleFieldsForCurrentView();
		RebindProjectFieldDisplayModel();
		if (bHasOpenProjectCatPermission)
		{
			cfRepeater.SetCustomFields(visibleProjectFieldList);
			noCustomFieldHintControl.Visible = visibleProjectFieldList.Count < 1;
		}
	}

	private void RebindProjectFieldDisplayModel()
	{
		cfRenderInfo = new Dictionary<Guid, ProjectFieldDisplayModel>();
		foreach (Guid visibleProjectField in visibleProjectFieldList)
		{
			ProjectFieldDisplayModel instance = ProjectFieldDisplayModel.GetInstance(visibleProjectField, this, PjContext, bIsCreateMode);
			if (instance != null)
			{
				cfRenderInfo.Add(visibleProjectField, instance);
			}
		}
	}

	private void GatherAndLoadCFList(bool bForceRefresh)
	{
		if (!bForceRefresh && viewDS != null)
		{
			return;
		}
		List<Guid> fieldUids = new List<Guid>();
		List<ProjectFieldPartBase> list = new List<ProjectFieldPartBase>();
		foreach (ProjectFieldPartBase item in OpenProjectFieldParts())
		{
			if (item.FieldList == null)
			{
				continue;
			}
			if (bIsCreateMode)
			{
				item.FieldList = item.FieldList.Where((Guid g) => g != new Guid("{2D2EDD11-A80A-45E1-ACA3-31EA22728EDA}")).ToArray();
			}
			list.Add(item);
			fieldUids.AddRange(item.FieldList);
		}
		if (bIsCreateMode)
		{
			bValidProj = true;
		}
		PjContext.TryPSITag(1071320u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			ProjectFieldInfo projectFieldInfo = psi.PWAWebService.WorkflowGetProjectFieldPartInformation(projUid, fieldUids.ToArray(), ((IPWAPDPPart)this).PDPUid, ((WebPart)this).StorageKey, PjContext.PageLCID);
			if (projectFieldInfo != null)
			{
				viewDS = new ViewFieldList(projectFieldInfo.ViewDS);
				cfDS = projectFieldInfo.CustomFieldDS;
				lookupTableDS = projectFieldInfo.LookupTableDS;
				summaryData = projectFieldInfo.SummaryDS;
				wfDS = projectFieldInfo.WorkflowDS;
				bValidProj = true;
				projCurrency = projectFieldInfo.ProjectCurrency;
				activeUserListDS = projectFieldInfo.ActiveUserListDS;
			}
			else
			{
				viewDS = new ViewFieldList();
				cfDS = new CustomFieldDataSet();
				summaryData = new ProjectCenterDataSet();
				wfDS = new WorkflowDataSet();
				lookupTableDS = new LookupTableDataSet();
				projCurrency = CurrentPDPFeature.ProjectCurrency;
				activeUserListDS = projectFieldInfo.ActiveUserListDS;
			}
		}, delegate
		{
			viewDS = new ViewFieldList();
			cfDS = new CustomFieldDataSet();
			summaryData = new ProjectCenterDataSet();
			wfDS = new WorkflowDataSet();
			lookupTableDS = new LookupTableDataSet();
			projCurrency = CurrentPDPFeature.ProjectCurrency;
		}, () => false);
		FixViewDataSetForMissingFields(viewDS);
		summaryData.ProjectSummaryCustomFields.DefaultView.Sort = "MD_PROP_UID";
		foreach (ProjectFieldPartBase item2 in list)
		{
			if (item2 != this)
			{
				item2.summaryData = summaryData;
				item2.viewDS = viewDS;
				item2.projCurrency = CurrentProjCurrency;
				item2.bValidProj = bValidProj;
				item2.wfDS = wfDS;
				item2.cfDS = cfDS;
				item2.lookupTableDS = lookupTableDS;
				item2.activeUserListDS = activeUserListDS;
			}
		}
	}

	private ITemplate ProjectFieldEditorTemplate()
	{
		if (PWAPartTemplates == null)
		{
			LoadTemplates();
		}
		if (PWAPartTemplates != null && PWAPartTemplates.ContainsKey(TemplateId))
		{
			return PWAPartTemplates["ProjectFieldPartEditor"].Template;
		}
		return null;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override EditorPartCollection CreateEditorParts()
	{
		List<EditorPart> list = new List<EditorPart>();
		ITemplate template = ProjectFieldEditorTemplate();
		if (template != null)
		{
			list.Add(new ProjectFieldEditor(this, template));
		}
		return new EditorPartCollection(list);
	}

	public virtual string GetCallbackResult()
	{
		if (exc != null)
		{
			return "e" + ((Exception)(object)exc).Message;
		}
		if (textConversionResult != null)
		{
			return textConversionResult.CallbackResult;
		}
		if (error != null)
		{
			PSErrorInfo[] allErrors = error.GetAllErrors();
			TextConverter textConv = new TextConverter(PjContext);
			switch (allErrors[0].ErrId)
			{
			case PSErrorID.CustomFieldInvalidID:
			case PSErrorID.CustomFieldCodeValueDoesNotMatchLookupTable:
				return "e" + PJUtility.GetLocalizedString("PDP_CF_INVALID_CUSTOMFIELDID");
			case PSErrorID.GeneralSecurityAccessDenied:
				return "e" + PJUtility.GetLocalizedString("PDP_ERROR_CANNOT_SAVE_MSG");
			case PSErrorID.CICOCheckedOutToOtherUser:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCHECKEDOUTTOOTHERUSER");
			case PSErrorID.CICOCheckedOutInOtherSession:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTINOTHERSESSION");
			case PSErrorID.ProjectInvalidOwner:
				return "e" + PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_OWNER");
			case PSErrorID.CICONotCheckedOut:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNOTCHECKEDOUTTOUSER");
			case PSErrorID.ProjectHasWriteLock:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASWRITELOCK");
			case PSErrorID.ProjectNameAlreadyExists:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEALREADYEXISTS");
			case PSErrorID.ProjectNameInvalid:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEINVALID");
			case PSErrorID.ProjectNameMissing:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEMISSING");
			case PSErrorID.ProjectNameTooLong:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMETOOLONG");
			case PSErrorID.GeneralDurationInvalid:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALDURATIONINVALID");
			case PSErrorID.GeneralNumberInvalid:
				return "e" + PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_NUMBER");
			case PSErrorID.GeneralCostInvalid:
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALCOSTINVALID");
			case PSErrorID.GeneralDateNotValid:
				return "e" + PJUtility.GetLocalizedString("LIBRARY_CUSTOM_FILTER_ERROR_MSG_DATE", ToDateString(ValidationConst.MinProjectDate, textConv), ToDateString(ValidationConst.MaxProjectDate.Date, textConv), ToDateString(PJUtility.GetTodaysLocalDate(), textConv));
			case PSErrorID.GeneralActionCanceledByEventHandler:
			{
				string text = string.Empty;
				if (allErrors[0].ErrorAttributes != null && allErrors[0].ErrorAttributes.Length > 0 && !string.IsNullOrEmpty(allErrors[0].ErrorAttributes[0]))
				{
					text = text + "<br /><br />" + allErrors[0].ErrorAttributes[0];
				}
				return "e" + PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR") + text;
			}
			default:
				return "e" + allErrors[0].ErrId;
			}
		}
		return ((createProjectRetVal > 0) ? "w" : "s") + result.OuterXml;
	}

	internal static string ToDateString(DateTime timeValue, TextConverter textConv)
	{
		return textConv.Date.ToString(timeValue, DateFormatType.ShortDate);
	}

	public virtual void RaiseCallbackEvent(string eventArgument)
	{
		//IL_000c: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(19931589u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, GeneralExceptionHandler.GetExceptionLoggingMessage((Exception)(object)ex2, "Canary token Validation failed in Project Field Part"));
			exc = ex2;
			return;
		}
		textConversionResult = TextConversionCallbackHandler.GetInstance(eventArgument);
		if (textConversionResult != null)
		{
			return;
		}
		createProjectRetVal = 0;
		using XmlReader reader = XmlReader.Create(new StringReader(eventArgument));
		XmlDocument xmlDocument = new XmlDocument();
		result = new XmlDocument();
		xmlDocument.Load(reader);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/GETUPDATES");
		if (xmlNode != null)
		{
			BuildUpdatedFormulaFieldResult(xmlDocument);
			return;
		}
		xmlNode = xmlDocument.SelectSingleNode("/CORRELATIONCANCELED");
		if (xmlNode != null)
		{
			CorrelationCanceled();
			return;
		}
		xmlNode = xmlDocument.SelectSingleNode("/CREATIONSTATUS");
		if (xmlNode != null)
		{
			HandleCreationStatusRequest(xmlNode);
			return;
		}
		result.AppendChild(result.CreateElement("RESULT"));
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//INPUT");
		ProjectDataSet pjDS = new ProjectDataSet();
		projCurrency = xmlDocument.SelectSingleNode("/CALLBACK/CURRENCY").InnerText;
		TextConverter textConverter = ConfigureTextConverter(entProjTypeUid, projUid);
		if (!bIsCreateMode)
		{
			using StringReader reader2 = new StringReader(xmlDocument.SelectSingleNode("/CALLBACK/DS").InnerXml);
			pjDS.ReadXml(reader2);
			pjDS.AcceptChanges();
		}
		else
		{
			ProjectDataSet.ProjectRow projectRow = pjDS.Project.NewProjectRow();
			projectRow.PROJ_UID = (projUid = PSUtility.NewSequentialUid());
			projectRow.PROJ_INFO_START_DATE = PJUtility.GetTodaysLocalDate();
			projectRow.ProjectOwnerID = PjContext.UserGuid;
			string currentProjCurrency = CurrentProjCurrency;
			textConverter.SetCurrency(currentProjCurrency);
			projectRow.PROJ_OPT_CURRENCY_CODE = currentProjCurrency;
			projectRow.PROJ_OPT_CURRENCY_SYMBOL = textConverter.NumberFormat.CurrencySymbol;
			projectRow.PROJ_OPT_CURRENCY_DIGITS = textConverter.NumberFormat.CurrencyDecimalDigits;
			projectRow.PROJ_OPT_CURRENCY_POSITION = textConverter.NumberFormat.CurrencyPositivePattern;
			projectRow.ENTERPRISE_PROJECT_TYPE_UID = entProjTypeUid;
			pjDS.Project.AddProjectRow(projectRow);
		}
		cfDS = new CustomFieldDataSet();
		using (StringReader reader3 = new StringReader(xmlDocument.SelectSingleNode("/CALLBACK/DSVIEW").InnerXml))
		{
			cfDS.ReadXml(reader3);
			cfDS.AcceptChanges();
		}
		Guid[] ltUidList = (from row in cfDS.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where !row.IsMD_LOOKUP_TABLE_UIDNull()
			select row.MD_LOOKUP_TABLE_UID).Distinct().ToArray();
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = PjContext.PSI.LookupTableWebService.ReadLookupTablesMultiLangByUids(ltUidList, autoCheckOut: false);
		pjDS.ProjectCustomFields.DefaultView.Sort = "MD_PROP_UID";
		bool flag = false;
		foreach (XmlNode item in xmlNodeList)
		{
			Guid guid = new Guid(item.Attributes["GUID"].Value);
			string text = item.InnerText;
			if (new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") == guid)
			{
				string text2 = text.Trim();
				if (text2.IndexOfAny(Microsoft.Office.Project.Server.Library.Project.InvalidCharacters()) != -1)
				{
					AppendErrorToResult(guid, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_NAME_LABEL"), PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_NAME_HAS_INVALID_CHARS"));
				}
				if (text2.Length == 0)
				{
					AppendErrorToResult(guid, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_NAME_LABEL"), PJUtility.GetLocalizedString("ADMIN_WORKFLOW_SHARED_ERROR_FIELD_NULL"));
				}
				pjDS.Project[0].PROJ_NAME = text2;
				continue;
			}
			if (new Guid("{2D2EDD11-A80A-45E1-ACA3-31EA22728EDA}") == guid)
			{
				string pROJ_IDENTIFIER = text.Trim();
				pjDS.Project[0].PROJ_IDENTIFIER = pROJ_IDENTIFIER;
				continue;
			}
			if (new Guid("837AAFA9-FA1A-49C0-8A08-6B007865991B") == guid)
			{
				if (text.Length > 4000)
				{
					AppendErrorToResult(guid, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_DESCRIPTION_LABEL"), string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_LENGTH"), new object[2]
					{
						PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_DESCRIPTION_LABEL"),
						4000
					}));
				}
				pjDS.Project[0].WPROJ_DESCRIPTION = text;
				continue;
			}
			if (new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}") == guid)
			{
				try
				{
					if (bIsCreateMode)
					{
						pjDS.Project[0].PROJ_INFO_START_DATE = textConverter.Date.Parse(text);
					}
					else
					{
						DateTime pROJ_INFO_START_DATE = pjDS.Project[0].PROJ_INFO_START_DATE;
						DateTime pROJ_INFO_START_DATE2 = textConverter.Date.Parse(text);
						if (textConverter.Date.HasTimePart(text))
						{
							if (!pROJ_INFO_START_DATE2.Equals(pROJ_INFO_START_DATE))
							{
								pjDS.Project[0].PROJ_INFO_START_DATE = pROJ_INFO_START_DATE2;
							}
						}
						else if (!pROJ_INFO_START_DATE2.Date.Equals(pROJ_INFO_START_DATE.Date))
						{
							pjDS.Project[0].PROJ_INFO_START_DATE = pROJ_INFO_START_DATE2;
						}
					}
					if (pjDS.Project[0].PROJ_INFO_START_DATE < ValidationConst.MinProjectDate || pjDS.Project[0].PROJ_INFO_START_DATE > ValidationConst.MaxProjectDate)
					{
						AppendErrorToResult(guid, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_START_DATE_LABEL"), PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_START_DATE"));
					}
				}
				catch (FormatException)
				{
					AppendErrorToResult(guid, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_START_DATE_LABEL"), null);
				}
				continue;
			}
			if (new Guid("{759C6AD4-AAA3-4B50-9522-548229854CD8}") == guid)
			{
				try
				{
					pjDS.Project[0].ProjectOwnerID = new Guid(text);
				}
				catch (FormatException)
				{
					AppendErrorToResult(guid, PJUtility.GetLocalizedString("PDP_CF_PROJECT_OWNER"), null);
				}
				continue;
			}
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = cfDS.CustomFields.FindByMD_PROP_UID(guid);
			if (customFieldsRow == null || !customFieldsRow.IsMD_PROP_FORMULANull())
			{
				continue;
			}
			DataRowView[] array = pjDS.ProjectCustomFields.DefaultView.FindRows(guid);
			if (array.Length == 0)
			{
				ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = pjDS.ProjectCustomFields.NewProjectCustomFieldsRow();
				if (projUid == Guid.Empty)
				{
					continue;
				}
				projectCustomFieldsRow.MD_PROP_UID = guid;
				projectCustomFieldsRow.MD_PROP_ID = customFieldsRow.MD_PROP_ID;
				projectCustomFieldsRow.FIELD_TYPE_ENUM = customFieldsRow.MD_PROP_TYPE_ENUM;
				projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
				projectCustomFieldsRow.PROJ_UID = projUid;
				pjDS.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow);
				array = pjDS.ProjectCustomFields.DefaultView.FindRows(guid);
			}
			if (customFieldsRow.MD_PROP_MAX_VALUES > 1)
			{
				for (int num = 0; num < array.Length; num++)
				{
					array[num].Delete();
				}
				string[] array2 = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length == 0 && customFieldsRow.MD_PROP_IS_REQUIRED && CurrentPDPFeature.InVisibilityMode)
				{
					if (!flag)
					{
						flag = true;
						AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_CUSTOM_FIELDS_REQUIRED_ERROR"));
					}
					continue;
				}
				string[] array3 = array2;
				foreach (string g in array3)
				{
					Guid guid2 = new Guid(g);
					LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow = lookupTableMultiLangDataSet.LookupTableStructures.FindByLT_STRUCT_UID(guid2);
					ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow2 = pjDS.ProjectCustomFields.NewProjectCustomFieldsRow();
					if (lookupTableStructuresRow != null)
					{
						projectCustomFieldsRow2.CODE_VALUE = guid2;
						projectCustomFieldsRow2.MD_PROP_UID = guid;
						projectCustomFieldsRow2.MD_PROP_ID = customFieldsRow.MD_PROP_ID;
						projectCustomFieldsRow2.FIELD_TYPE_ENUM = customFieldsRow.MD_PROP_TYPE_ENUM;
						projectCustomFieldsRow2.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
						projectCustomFieldsRow2.PROJ_UID = projUid;
						pjDS.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow2);
					}
				}
				continue;
			}
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow3 = (ProjectDataSet.ProjectCustomFieldsRow)array[0].Row;
			try
			{
				if (string.IsNullOrEmpty(text))
				{
					if (customFieldsRow.MD_PROP_IS_REQUIRED && CurrentPDPFeature.InVisibilityMode)
					{
						if (!flag)
						{
							flag = true;
							AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_CUSTOM_FIELDS_REQUIRED_ERROR"));
						}
					}
					else
					{
						projectCustomFieldsRow3.Delete();
					}
				}
				else
				{
					if (customFieldsRow == null)
					{
						continue;
					}
					if (!customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
					{
						LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow2 = lookupTableMultiLangDataSet.LookupTableStructures.FindByLT_STRUCT_UID(new Guid(text));
						if (lookupTableStructuresRow2 == null && !customFieldsRow.IsMD_PROP_DEFAULT_VALUENull())
						{
							lookupTableStructuresRow2 = lookupTableMultiLangDataSet.LookupTableStructures.FindByLT_STRUCT_UID(customFieldsRow.MD_PROP_DEFAULT_VALUE);
						}
						if (lookupTableStructuresRow2 != null)
						{
							projectCustomFieldsRow3.CODE_VALUE = lookupTableStructuresRow2.LT_STRUCT_UID;
						}
						else if (customFieldsRow.MD_PROP_IS_REQUIRED && CurrentPDPFeature.InVisibilityMode)
						{
							if (!flag)
							{
								flag = true;
								AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_CUSTOM_FIELDS_REQUIRED_ERROR"));
							}
						}
						else
						{
							projectCustomFieldsRow3.Delete();
						}
						continue;
					}
					switch ((CustomField.Type)customFieldsRow.MD_PROP_TYPE_ENUM)
					{
					case CustomField.Type.TEXT:
						if (!customFieldsRow.IsMD_PROP_IS_MULTILINE_TEXTNull() && customFieldsRow.MD_PROP_IS_MULTILINE_TEXT)
						{
							if (text.Length > 4000)
							{
								AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_LENGTH"), new object[2]
								{
									HttpUtility.HtmlEncode(customFieldsRow.MD_PROP_NAME),
									4000
								}));
								break;
							}
							if (text.StartsWith("<DIV>", StringComparison.OrdinalIgnoreCase) && text.EndsWith("</DIV>", StringComparison.OrdinalIgnoreCase))
							{
								text = text.Substring(5, text.Length - 6 - 5);
							}
							string value = SPHttpUtility.ConvertSimpleHtmlToText(text, 1000).Trim();
							if (string.IsNullOrEmpty(value))
							{
								if (customFieldsRow.MD_PROP_IS_REQUIRED && CurrentPDPFeature.InVisibilityMode)
								{
									if (!flag)
									{
										flag = true;
										AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_CUSTOM_FIELDS_REQUIRED_ERROR"));
									}
								}
								else
								{
									projectCustomFieldsRow3.Delete();
								}
								break;
							}
						}
						projectCustomFieldsRow3.TEXT_VALUE = text;
						break;
					case CustomField.Type.DATE:
					case CustomField.Type.FINISHDATE:
						projectCustomFieldsRow3.DATE_VALUE = textConverter.Date.Parse(text);
						break;
					case CustomField.Type.DURATION:
						projectCustomFieldsRow3.DUR_VALUE = textConverter.Duration.Parse(text);
						break;
					case CustomField.Type.COST:
						textConverter.SetCurrency(CurrentProjCurrency);
						projectCustomFieldsRow3.NUM_VALUE = System.Convert.ToDecimal(textConverter.Cost.Parse(text));
						break;
					case CustomField.Type.NUMBER:
						projectCustomFieldsRow3.NUM_VALUE = System.Convert.ToDecimal(textConverter.Number.Parse(text));
						break;
					case CustomField.Type.FLAG:
						projectCustomFieldsRow3.FLAG_VALUE = System.Convert.ToBoolean(text, CultureInfo.InvariantCulture);
						break;
					}
					continue;
				}
			}
			catch (FormatException)
			{
				AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, null);
			}
			catch (OverflowException)
			{
				AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, PJUtility.GetLocalizedString("PDP_CF_ERROR_OVERFLOW", customFieldsRow.MD_PROP_NAME));
			}
			catch (ArgumentOutOfRangeException)
			{
				AppendErrorToResult(guid, customFieldsRow.MD_PROP_NAME, PJUtility.GetLocalizedString("PDP_CF_ERROR_OVERFLOW", customFieldsRow.MD_PROP_NAME));
			}
		}
		PjContext.TryPSITag(1071321u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (result.ChildNodes[0].ChildNodes.Count == 0)
			{
				if (!bIsCreateMode)
				{
					if (CurrentPDPFeature.InVisibilityMode)
					{
						psi.PWAWebService.QueueUpdatePDPProjectVisibilityMode(PSUtility.NewSequentialUid(), projUid, pjDS);
					}
					else
					{
						psi.PWAWebService.ProjectQueueUpdatePDPProjectCF(pjDS, ((IPWAPDPPart)this).PDPUid, ((WebPart)this).StorageKey);
					}
					using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
					XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
					pjDS.WriteXml(stringWriter);
					xmlTextWriter.Flush();
					XmlElement xmlElement = result.CreateElement("DS");
					result.ChildNodes[0].AppendChild(xmlElement);
					xmlElement.InnerXml = stringWriter.ToString();
					return;
				}
				CreateProjectQueued(pjDS, 0);
				result.InnerXml = "<CREATIONSTATUS ProjUid=\"" + pjDS.Project[0].PROJ_UID.ToString() + "\"></CREATIONSTATUS>";
			}
		}, delegate(PSI psi, PSClientError err)
		{
			error = err;
		}, () => false);
	}

	private TextConverter ConfigureTextConverter(Guid eptUid, Guid projUid)
	{
		if (IsCreateMode)
		{
			return TextConverterFactory.GetInstanceForEPT(PjContext, eptUid);
		}
		return TextConverterFactory.GetInstanceForProject(PjContext, projUid);
	}

	private void CreateProjectQueued(ProjectDataSet pjDS, int retry)
	{
		Guid jobUid = PSUtility.NewSequentialUid();
		bool validateOnly = false;
		bool publishProject = true;
		bool rethrow = false;
		ProjectUsageLogging.ProjectUsageLogTag(6051665u, ULSCat.msoulscat_PS_ProjectOperations, PjContext, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "ProjectCenterRibbonNewEnterpriseProject", pjDS.Project[0].PROJ_UID, "JobUID", jobUid, "EPTUID", pjDS.Project[0].ENTERPRISE_PROJECT_TYPE_UID);
		PjContext.TryPSITag(1071322u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			createProjectRetVal = psi.PWAWebService.ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(jobUid, ProjectDetailPages.PDP_SESSION_GUID, "PWA PDP Create", pjDS, validateOnly, publishProject);
		}, delegate(PSI psi, PSClientError errors)
		{
			bool flag = false;
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					PSErrorID errId = allErrors[i].ErrId;
					if (errId == PSErrorID.GeneralQueueCorrelationBlocked)
					{
						flag = true;
					}
				}
			}
			if (retry > 1 || !flag)
			{
				rethrow = true;
			}
			else
			{
				PjContext.TryPSITag(1071323u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI pSI)
				{
					pSI.QueueSystemWebService.CancelCorrelation(pjDS.Project[0].PROJ_UID, cancelSendIncompleteJobs: true);
				}, null, () => false);
				CreateProjectQueued(pjDS, retry + 1);
			}
		}, () => rethrow);
	}

	private void AppendErrorToResult(Guid cfGuid, string fieldName, string errorMsg)
	{
		XmlElement xmlElement = result.CreateElement("INPUT");
		result.ChildNodes[0].AppendChild(xmlElement);
		XmlAttribute xmlAttribute = result.CreateAttribute("GUID");
		xmlAttribute.Value = cfGuid.ToString();
		xmlElement.Attributes.Append(xmlAttribute);
		xmlAttribute = result.CreateAttribute("Fail");
		xmlAttribute.Value = "true";
		xmlElement.Attributes.Append(xmlAttribute);
		xmlAttribute = result.CreateAttribute("Name");
		xmlAttribute.Value = fieldName;
		xmlElement.Attributes.Append(xmlAttribute);
		if (errorMsg == null)
		{
			errorMsg = string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_FORMAT"), new object[1] { HttpUtility.HtmlEncode(fieldName) });
		}
		xmlAttribute = result.CreateAttribute("ErrorMsg");
		xmlAttribute.Value = errorMsg;
		xmlElement.Attributes.Append(xmlAttribute);
	}

	private void BuildUpdatedFormulaFieldResult(XmlDocument doc)
	{
		cfDS = new CustomFieldDataSet();
		projCurrency = doc.SelectSingleNode("/GETUPDATES/CURRENCY").InnerText;
		using (StringReader reader = new StringReader(doc.SelectSingleNode("/GETUPDATES/DSVIEW").InnerXml))
		{
			cfDS.ReadXml(reader);
			cfDS.AcceptChanges();
		}
		List<Guid> list = new List<Guid>();
		for (int i = 0; i < cfDS.CustomFields.Count; i++)
		{
			if (!cfDS.CustomFields[i].IsMD_PROP_FORMULANull())
			{
				list.Add(cfDS.CustomFields[i].MD_PROP_UID);
			}
			else
			{
				cfDS.CustomFields[i].Delete();
			}
		}
		cfDS.CustomFields.AcceptChanges();
		TextConverter textConverter = new TextConverter(PjContext);
		textConverter.SetCurrency(CurrentProjCurrency);
		summaryData = PjContext.PSI.PWAWebService.ProjectReadPDPIntrinsicAndCustomFieldsForProject(projUid, list.ToArray(), ((IPWAPDPPart)this).PDPUid, ((WebPart)this).StorageKey);
		summaryData.ProjectSummaryCustomFields.DefaultView.Sort = "MD_PROP_UID";
		result.AppendChild(result.CreateElement("RESULT"));
		foreach (CustomFieldDataSet.CustomFieldsRow customField in cfDS.CustomFields)
		{
			string originalDataValue = null;
			Guid mD_PROP_UID = customField.MD_PROP_UID;
			ConversionType mD_PROP_TYPE_ENUM = (ConversionType)customField.MD_PROP_TYPE_ENUM;
			Hashtable htValues = new Hashtable();
			Microsoft.Office.Project.PWA.ProjectDetailPagesCore.CustomFieldData.GetCustomFieldData(mD_PROP_UID, textConverter, mD_PROP_TYPE_ENUM, summaryData.ProjectSummaryCustomFields, out htValues, out var _, out originalDataValue);
			if (originalDataValue != null)
			{
				XmlElement xmlElement = result.CreateElement("INPUT");
				result.ChildNodes[0].AppendChild(xmlElement);
				XmlAttribute xmlAttribute = result.CreateAttribute("GUID");
				xmlAttribute.Value = customField.MD_PROP_UID.ToString();
				xmlElement.Attributes.Append(xmlAttribute);
				xmlElement.InnerText = originalDataValue;
			}
		}
		XmlElement xmlElement2 = result.CreateElement("INPUT");
		result.ChildNodes[0].AppendChild(xmlElement2);
		XmlAttribute xmlAttribute2 = result.CreateAttribute("GUID");
		xmlAttribute2.Value = new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}").ToString();
		xmlElement2.Attributes.Append(xmlAttribute2);
		xmlElement2.InnerText = summaryData.ProjectSummaries[0].PROJ_NAME;
	}

	private void CorrelationCanceled()
	{
		GatherAndLoadCFList(bForceRefresh: true);
		result.AppendChild(result.CreateElement("RESULT"));
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		ConvertPJCenterDSToPJDS(summaryData).WriteXml(xmlTextWriter);
		xmlTextWriter.Flush();
		XmlElement xmlElement = result.CreateElement("DS");
		result.ChildNodes[0].AppendChild(xmlElement);
		xmlElement.InnerXml = stringWriter.ToString();
	}

	private void HandleCreationStatusRequest(XmlNode request)
	{
		if (ExtractProjectUidFromCreateStatusRequest(request) && IsProjectPublishComplete())
		{
			IsProjectCreationDone();
		}
	}

	private bool ExtractProjectUidFromCreateStatusRequest(XmlNode request)
	{
		try
		{
			projUid = new Guid(request.Attributes["ProjUid"].InnerText);
			return projUid != Guid.Empty;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
	}

	private void IsProjectCreationDone()
	{
		if (UserCanOnlyCreateProject())
		{
			result.AppendChild(result.CreateElement("CREATEONLY"));
			string localizedString = PJUtility.GetLocalizedString("PDP_CREATE_COMPLETE_FOR_USER");
			result.ChildNodes[0].InnerText = PJUtility.FormatString(localizedString, PDPFeature.GetEptName(PjContext, ((Control)(object)this).Page));
			return;
		}
		PDPItem[] array = PjContext.PSI.PWAWebService.WorkflowReadPDPsForProject(projUid);
		SPList pDPListObject = PJUtility.GetPDPListObject(PjContext);
		SPListItem val = null;
		if (array != null && array.Length != 0)
		{
			val = pDPListObject.GetItemByUniqueId(array[0].Id);
			if (val != null)
			{
				result.AppendChild(result.CreateElement("REDIRECT"));
				result.ChildNodes[0].InnerText = string.Format(CultureInfo.InvariantCulture, "ProjectDrillDown.aspx?ClearLastPage=1&ProjUid={0}", new object[1] { projUid });
			}
		}
	}

	private bool IsProjectPublishComplete()
	{
		QueueConstants.QueueMsgType[] messageTypes = new QueueConstants.QueueMsgType[3]
		{
			QueueConstants.QueueMsgType.WorkflowStartWorkflow,
			QueueConstants.QueueMsgType.ProjectPublish,
			QueueConstants.QueueMsgType.ProjectCreate
		};
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		DateTime toDate = currentLocalDateTime + new TimeSpan(1, 0, 0, 0);
		DateTime fromDate = currentLocalDateTime - new TimeSpan(7, 0, 0, 0);
		QueueStatusDataSet queueStatusDataSet = PjContext.PSI.QueueSystemWebService.ReadProjectJobStatus(new Guid[1] { projUid }, messageTypes, null, fromDate, toDate, -1, includeWaitTime: false, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Ascending);
		if (queueStatusDataSet.Tables.Count == 0 || queueStatusDataSet.Tables[0].Rows.Count == 0)
		{
			return false;
		}
		foreach (QueueStatusDataSet.StatusRow row in queueStatusDataSet.Tables[0].Rows)
		{
			switch ((QueueConstants.JobState)row.JobCompletionState)
			{
			case QueueConstants.JobState.Failed:
			case QueueConstants.JobState.FailedNotBlocking:
			case QueueConstants.JobState.CorrelationBlocked:
			case QueueConstants.JobState.Canceled:
			{
				PjContext.PSI.QueueSystemWebService.GetJobCompletionState(row.JobGUID, out var errorString);
				if (errorString.Length > 0)
				{
					PSError pSError = new PSError(errorString);
					if (pSError.HasGeneralErrors)
					{
						PSErrorInfo[] allGeneralErrors = pSError.GetAllGeneralErrors();
						if (allGeneralErrors != null && allGeneralErrors[0].ErrId == PSErrorID.GeneralActionCanceledByEventHandler && allGeneralErrors[0].ErrorAttributes[0].Length > 0)
						{
							result.AppendChild(result.CreateElement("ERRORODIALOG"));
							result.ChildNodes[0].InnerText = allGeneralErrors[0].ErrorAttributes[0];
							return false;
						}
					}
				}
				result.AppendChild(result.CreateElement("ERRORODIALOG"));
				string localizedString = PJUtility.GetLocalizedString("PDP_CREATE_PUBLISH_FAILED_ERROR_MESSAGE");
				result.ChildNodes[0].InnerText = PJUtility.FormatString(localizedString, HttpUtility.HtmlEncode(PDPFeature.GetEptName(PjContext, ((Control)(object)this).Page)));
				return false;
			}
			default:
				return false;
			case QueueConstants.JobState.Success:
				break;
			}
		}
		return true;
	}

	private bool UserCanOnlyCreateProject()
	{
		if (!PDPFeature.IsCreateMode(((Control)(object)this).Page))
		{
			return false;
		}
		return !PjContext.Security.GetProjectPermissions(projUid)[PSSecurityCategoryPermission.OpenProject];
	}

	private ProjectDataSet ConvertPJCenterDSToPJDS(ProjectCenterDataSet inDataSet)
	{
		if (inDataSet.ProjectSummaries.Count == 0)
		{
			return new ProjectDataSet();
		}
		ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ReadWorkingProjectEntitiesForPDP(inDataSet.ProjectSummaries[0].PROJ_UID);
		ProjectDataSet.ProjectRow projectRow = projectDataSet.Project[0];
		projectRow.PROJ_UID = inDataSet.ProjectSummaries[0].PROJ_UID;
		if (!inDataSet.ProjectSummaries[0].IsWRES_UIDNull())
		{
			projectRow.ProjectOwnerID = inDataSet.ProjectSummaries[0].WRES_UID;
		}
		if (!inDataSet.ProjectSummaries[0].IsPROJ_NAMENull())
		{
			projectRow.PROJ_NAME = inDataSet.ProjectSummaries[0].PROJ_NAME;
		}
		projectRow.PROJ_INFO_START_DATE = inDataSet.ProjectSummaries[0].TASK_START_DATE;
		if (inDataSet.ProjectSummaries.Columns["WPROJ_DESCRIPTION"] != null && !inDataSet.ProjectSummaries[0].IsNull("WPROJ_DESCRIPTION"))
		{
			projectRow.WPROJ_DESCRIPTION = (string)inDataSet.ProjectSummaries[0]["WPROJ_DESCRIPTION"];
		}
		if (inDataSet.ProjectSummaries[0].RowState == DataRowState.Modified)
		{
			projectDataSet.Project[0].SetModified();
		}
		if (inDataSet.ProjectSummaries[0].RowState == DataRowState.Unchanged)
		{
			projectDataSet.Project[0].AcceptChanges();
		}
		foreach (ProjectCenterDataSet.ProjectSummaryCustomFieldsRow projectSummaryCustomField in inDataSet.ProjectSummaryCustomFields)
		{
			bool flag = false;
			if (projectSummaryCustomField.RowState == DataRowState.Deleted)
			{
				projectSummaryCustomField.RejectChanges();
				flag = true;
			}
			ProjectDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = projectDataSet.ProjectCustomFields.NewProjectCustomFieldsRow();
			projectCustomFieldsRow.CUSTOM_FIELD_UID = projectSummaryCustomField.CUSTOM_FIELD_UID;
			projectCustomFieldsRow.PROJ_UID = inDataSet.ProjectSummaries[0].PROJ_UID;
			projectCustomFieldsRow.MD_PROP_UID = projectSummaryCustomField.MD_PROP_UID;
			if (!projectSummaryCustomField.IsMD_PROP_IDNull())
			{
				projectCustomFieldsRow.MD_PROP_ID = projectSummaryCustomField.MD_PROP_ID;
			}
			if (!projectSummaryCustomField.IsFIELD_TYPE_ENUMNull())
			{
				projectCustomFieldsRow.FIELD_TYPE_ENUM = projectSummaryCustomField.FIELD_TYPE_ENUM;
			}
			if (!projectSummaryCustomField.IsFLAG_VALUENull())
			{
				projectCustomFieldsRow.FLAG_VALUE = projectSummaryCustomField.FLAG_VALUE;
			}
			if (!projectSummaryCustomField.IsTEXT_VALUENull())
			{
				projectCustomFieldsRow.TEXT_VALUE = projectSummaryCustomField.TEXT_VALUE;
			}
			if (!projectSummaryCustomField.IsDATE_VALUENull())
			{
				projectCustomFieldsRow.DATE_VALUE = projectSummaryCustomField.DATE_VALUE;
			}
			if (!projectSummaryCustomField.IsCODE_VALUENull())
			{
				projectCustomFieldsRow.CODE_VALUE = projectSummaryCustomField.CODE_VALUE;
			}
			if (!projectSummaryCustomField.IsDUR_VALUENull())
			{
				projectCustomFieldsRow.DUR_VALUE = projectSummaryCustomField.DUR_VALUE;
			}
			if (!projectSummaryCustomField.IsNUM_VALUENull())
			{
				projectCustomFieldsRow.NUM_VALUE = projectSummaryCustomField.NUM_VALUE;
			}
			if (!projectSummaryCustomField.IsDUR_FMTNull())
			{
				projectCustomFieldsRow.DUR_FMT = projectSummaryCustomField.DUR_FMT;
			}
			if (!projectSummaryCustomField.IsINDICATOR_VALUENull())
			{
				projectCustomFieldsRow.INDICATOR_VALUE = projectSummaryCustomField.INDICATOR_VALUE;
			}
			projectDataSet.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow);
			if (flag)
			{
				projectSummaryCustomField.Delete();
			}
			projectCustomFieldsRow.AcceptChanges();
			if (projectSummaryCustomField.RowState == DataRowState.Added)
			{
				projectCustomFieldsRow.SetAdded();
			}
			else if (projectSummaryCustomField.RowState == DataRowState.Deleted)
			{
				projectCustomFieldsRow.Delete();
			}
			else if (projectSummaryCustomField.RowState == DataRowState.Modified)
			{
				projectCustomFieldsRow.SetModified();
			}
		}
		return projectDataSet;
	}

	ViewField IProjectFieldProvider.ViewRowForCustomField(Guid customFieldUid)
	{
		return viewDS[customFieldUid];
	}

	CustomFieldDataSet.CustomFieldsRow IProjectFieldProvider.DefinitionRowForCustomField(Guid customFieldUid)
	{
		return cfDS.CustomFields.FindByMD_PROP_UID(customFieldUid);
	}

	WorkflowDataSet.WorkflowStageCustomFieldsRow IProjectFieldProvider.WorkflowRowForCustomField(Guid customFieldUid)
	{
		if (wfDS != null)
		{
			Guid sTAGE_UID = WorkflowStatus.FindCurrentStageUniqueId(wfDS);
			return wfDS.WorkflowStageCustomFields.FindBySTAGE_UIDMD_PROP_UID(sTAGE_UID, customFieldUid);
		}
		return null;
	}

	Microsoft.Office.Project.Server.Library.Security.FieldAccessID IProjectFieldProvider.FieldPermissions(Guid customFieldUid)
	{
		return _cfs.GetFieldPerms(customFieldUid);
	}

	string IProjectFieldProvider.LookupProjectOwnerName()
	{
		Guid userGuid = PjContext.UserGuid;
		if (summaryData.ProjectSummaries.Count > 0)
		{
			ProjectCenterDataSet.ProjectSummariesRow projectSummariesRow = summaryData.ProjectSummaries[0];
			if (projectSummariesRow != null && !projectSummariesRow.IsNull("WRES_UID"))
			{
				return projectSummariesRow.RES_NAME;
			}
		}
		ResourceDataSet resourceDataSet = PjContext.PSI.PWAWebService.ResourceUserGuidsToNames(new Guid[1] { userGuid });
		if (resourceDataSet.Resources.Count > 0)
		{
			return resourceDataSet.Resources[0].RES_NAME;
		}
		return PJUtility.GetLocalizedString("PDP_BUTTON_USER_UNKNOWN");
	}

	LookupTableDataSet IProjectFieldProvider.DataSetForLookupTable(Guid lookupTableUniqueId)
	{
		if (lookupTableDS != null && lookupTableDS.LookupTables.FindByLT_UID(lookupTableUniqueId) != null)
		{
			return lookupTableDS;
		}
		return null;
	}

	string IProjectFieldProvider.LookupDisplayListSeparator()
	{
		if (string.IsNullOrEmpty(lookupTableSeparator))
		{
			serverSeparator = PjContext.PSI.AdminWebService.ReadServerListSeparator();
			lookupTableSeparator = serverSeparator + " ";
		}
		return lookupTableSeparator;
	}

	PJContext IProjectContextProvider.GetContextInstance()
	{
		return PjContext;
	}

	public void PostRender(HtmlTextWriter writer)
	{
	}
}
