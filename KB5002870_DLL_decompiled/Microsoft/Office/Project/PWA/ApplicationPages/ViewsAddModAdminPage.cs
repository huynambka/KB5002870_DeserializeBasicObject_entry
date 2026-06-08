using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ViewsAddModAdminPage : PJWebPage
{
	private const int BETA_LIST_FIELD_NB_ATTRIBUTES = 7;

	protected PageProperty idPageProperty;

	protected ItemSwapper idViewSecurityCategories;

	protected ItemSwapper idViewFields;

	protected RadioButton idTasksRBtn;

	protected RadioButton idResourcesRBtn;

	protected RadioButton idAssignmentsRBtn;

	protected PWAButton idSavetBtn;

	protected Label portfolioAnalysesProjectNameExplanation;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idViewUID;

	protected HtmlInputHidden idViewName;

	protected HtmlInputHidden idViewDescription;

	protected HtmlInputHidden idViewType;

	protected HtmlInputHidden idDisplayType;

	protected HtmlInputHidden idGanttSchemeUID;

	protected HtmlInputHidden idTableUID;

	protected HtmlInputHidden idGroupSchemeUID;

	protected HtmlInputHidden idGroupingSortingParams;

	protected HtmlInputHidden idViewFilterRBS;

	protected HtmlInputHidden idViewOutlineLevel;

	protected HtmlInputHidden idDividerPos;

	protected HtmlInputHidden idFieldListIsDirty;

	protected HtmlInputHidden idFieldList;

	protected HtmlInputHidden idFieldListAdditions;

	protected HtmlInputHidden idFieldListDeletions;

	protected HtmlInputHidden idSecurityCategoriesListIsDirty;

	protected HtmlInputHidden idSecurityCategoriesList;

	protected HtmlInputHidden idSecurityCategoriesListAdditions;

	protected HtmlInputHidden idSecurityCategoriesListDeletions;

	protected HtmlInputHidden idFilterXml;

	protected HtmlInputHidden idFilterXmlDataIsland;

	protected HtmlInputHidden idViewDefaultLayout;

	protected InputFormSection idFormSectionViewType;

	protected InputFormSection idFormSectionTableFields;

	protected InputFormSection idFormSectionFormatView;

	protected InputFormSection idFormSectionFilter;

	protected InputFormSection idFormSectionRBS;

	protected InputFormSection idFormSectionCategories;

	protected InputFormSection idFormSectionCustomLabel;

	protected string m_ViewUID;

	protected Guid m_gViewUID;

	protected string m_ViewName;

	protected string m_ViewDescription;

	protected string m_TableUID;

	protected Guid m_gTableUID;

	protected Guid m_GanttSchemeUID;

	protected Guid m_GroupSchemeUID;

	protected int m_DividerPosition;

	protected byte m_ViewFilterRBS;

	protected short m_ViewOutlineLevel;

	protected ViewConstants.ViewType m_ViewType;

	protected string m_GroupBy0;

	protected string m_GroupBy1;

	protected string m_GroupBy2;

	protected string m_SortBy;

	protected string m_SortByOrder;

	protected int m_DisplayType;

	protected string m_GroupingSortingXMLString;

	protected bool m_IsFieldListDirty;

	protected string[] m_FieldList;

	protected string[] m_FieldWidths;

	protected string[] m_FieldAutoSizes;

	protected string[] m_FieldCustomLabels;

	protected string[] m_FieldIsReadOnly;

	protected string[] m_FieldListDeletions;

	protected string[] m_FieldIsHiddedn;

	protected bool m_IsSecurityCategoryListDirty;

	protected string[] m_SecurityCategoryList;

	protected string[] m_SecurityCategoryDeletions;

	protected string m_FilterXml;

	protected short m_ViewDefaultLayout;

	protected bool _hasErrors;

	protected GanttSchemesDataSet ganttSchemeDS;

	protected GroupSchemesDataSet groupSchemeDS;

	protected ViewFieldList AllAvailableViewFields;

	protected HashSet<Guid> sealedMyWorkTimesheetViewFields = new HashSet<Guid>();

	private PWAViewReportsDataSet dsPreviousView;

	protected bool bDrawViewTypeSection;

	protected bool bDrawNameDescriptionSection;

	protected bool bDrawTableTypeSection;

	protected bool bDrawFieldSection;

	protected bool bDrawFieldWidthSection;

	protected bool bDrawCustomLabelSection;

	protected bool bDrawSplitterBarSection;

	protected bool bDrawGanntFormatSection;

	protected bool bDrawGroupFormatSection;

	protected bool bDrawGroupSection;

	protected bool bDrawSortSection;

	protected bool bDrawOutlineLevelsSection;

	protected bool bDrawFilterSection;

	protected bool bDrawCategoriesSection;

	protected bool bDrawRBSSection;

	protected bool bDrawReadOnlySection;

	protected bool bDrawDefaultLayoutSection;

	protected bool bDrawHideSection;

	protected bool bIdResManagementFeatureEnabled;

	private HashSet<Guid> fFlds;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ViewsAddMod;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_VIEWSADDMOD");
		idSavetBtn.AccessKey = "S";
		idTasksRBtn.AccessKey = "K";
		_hasErrors = false;
		idFormSectionViewType.Collapsible = false;
		idPageProperty.ImageUrl = string.Empty;
		AddClientIDReferences();
		if (base.IsPWAUpdate)
		{
			return;
		}
		PWAViewReportsDataSet pWAViewReportsDataSet = null;
		m_ViewUID = base.PjContext.Request["idViewUID"];
		bIdResManagementFeatureEnabled = base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
		if (string.IsNullOrEmpty(m_ViewUID))
		{
			idPageProperty.Title = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_NEW_VIEW_PAGE_TITLE");
			m_gViewUID = Guid.Empty;
			if (!_hasErrors)
			{
				m_ViewName = ((base.PjContext.Request["idViewName"] != null) ? base.PjContext.Request["idViewName"].ToString() : string.Empty);
				m_ViewDescription = ((base.PjContext.Request["idViewDescription"] != null) ? base.PjContext.Request["idViewDescription"].ToString() : string.Empty);
				m_ViewType = ((!string.IsNullOrEmpty(base.PjContext.Request["idViewType"])) ? ((ViewConstants.ViewType)Convert.ToInt32(base.PjContext.Request["idViewType"], Thread.CurrentThread.CurrentCulture)) : ViewConstants.ViewType.PROJECT);
			}
			if (m_ViewType == ViewConstants.ViewType.PROJECT)
			{
				m_GanttSchemeUID = ViewConstants.GanntSchemeUIDGanttChartViews;
				if (!_hasErrors)
				{
					m_TableUID = ((!string.IsNullOrEmpty(base.PjContext.Request["idTableUID"])) ? base.PjContext.Request["idTableUID"] : "{EBAD93E7-2149-410D-9A39-A8680738329D}");
				}
				m_gTableUID = new Guid(m_TableUID);
				if (m_gTableUID == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
				{
					m_TableUID = "{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}";
				}
				else if (m_gTableUID == new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}"))
				{
					m_TableUID = "{C8C72436-F730-4443-B82B-52341ABFF84C}";
				}
				else if (m_gTableUID == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
				{
					m_TableUID = "{EBAD93E7-2149-410D-9A39-A8680738329D}";
				}
				m_gTableUID = new Guid(m_TableUID);
			}
		}
		else
		{
			idTasksRBtn.Enabled = false;
			idResourcesRBtn.Enabled = false;
			idAssignmentsRBtn.Enabled = false;
			m_gViewUID = new Guid(m_ViewUID);
			pWAViewReportsDataSet = GetViewReportData();
			if (pWAViewReportsDataSet == null)
			{
				PJContext.Current.RedirectPWAPage("Admin/ViewsMain.aspx");
			}
			idPageProperty.Title = string.Format(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_EDIT_VIEW_PAGE_TITLE"), m_ViewName);
		}
		portfolioAnalysesProjectNameExplanation.Visible = false;
		switch (m_ViewType)
		{
		case ViewConstants.ViewType.PROJECT:
			switch (m_TableUID)
			{
			case "{EBAD93E7-2149-410D-9A39-A8680738329D}":
				idTasksRBtn.Checked = true;
				ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(2);
				SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: true, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: true, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
				m_DisplayType = 1;
				break;
			case "{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}":
				idAssignmentsRBtn.Checked = true;
				ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(2);
				SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: true, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: true, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
				m_DisplayType = 1;
				break;
			case "{C8C72436-F730-4443-B82B-52341ABFF84C}":
				idResourcesRBtn.Checked = true;
				SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: true, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: false, bDrawGanntFormatSection: false, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
				m_DisplayType = 0;
				break;
			}
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			break;
		case ViewConstants.ViewType.PORTFOLIO:
			ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(2);
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			m_DisplayType = 1;
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: true, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
			ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(1);
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			m_DisplayType = 2;
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: true, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			break;
		case ViewConstants.ViewType.RESCENTER:
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: false, bDrawGanntFormatSection: false, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: true, bDrawReadOnlySection: false);
			m_DisplayType = 0;
			break;
		case ViewConstants.ViewType.BUILDTEAM:
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: false, bDrawSplitterBarSection: false, bDrawGanntFormatSection: false, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: true, bDrawReadOnlySection: false);
			m_DisplayType = 0;
			break;
		case ViewConstants.ViewType.MYWORK:
			ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(1);
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			bDrawFieldWidthSection = m_gViewUID != ViewConstants.MyWorkDetailsViewUID;
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: true, bDrawFieldWidthSection, bDrawFieldWidthSection, bDrawFieldWidthSection, bDrawOutlineLevelsSection: true, bDrawFilterSection: false, bDrawFieldWidthSection, bDrawRBSSection: false, bDrawReadOnlySection: true, bDrawFieldWidthSection, bDrawFieldWidthSection);
			PopulateSealedMyWorkViewFields();
			break;
		case ViewConstants.ViewType.TIMESHEET:
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: false, bDrawGroupFormatSection: false, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: false, bDrawFilterSection: false, m_gViewUID != ViewConstants.MyTimesheetViewUID, bDrawRBSSection: false, bDrawReadOnlySection: true);
			m_DisplayType = 2;
			PopulateSealedMyWorkViewFields();
			break;
		case ViewConstants.ViewType.RESTEAM:
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: false, bDrawSplitterBarSection: false, bDrawGanntFormatSection: false, bDrawGroupFormatSection: false, bDrawGroupSection: false, bDrawSortSection: false, bDrawOutlineLevelsSection: false, bDrawFilterSection: false, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			m_DisplayType = 2;
			break;
		case ViewConstants.ViewType.RESPLAN:
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: false, bDrawSplitterBarSection: true, bDrawGanntFormatSection: false, bDrawGroupFormatSection: false, bDrawGroupSection: false, bDrawSortSection: false, bDrawOutlineLevelsSection: false, bDrawFilterSection: false, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			m_DisplayType = 6;
			break;
		case ViewConstants.ViewType.ANALYSIS:
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: false, bDrawSplitterBarSection: false, bDrawGanntFormatSection: false, bDrawGroupFormatSection: false, bDrawGroupSection: false, bDrawSortSection: false, bDrawOutlineLevelsSection: false, bDrawFilterSection: false, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			m_DisplayType = 2;
			portfolioAnalysesProjectNameExplanation.Visible = true;
			break;
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: false, bDrawSplitterBarSection: false, bDrawGanntFormatSection: false, bDrawGroupFormatSection: false, bDrawGroupSection: false, bDrawSortSection: true, bDrawOutlineLevelsSection: false, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			m_DisplayType = 2;
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
			ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(1);
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: false, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			m_DisplayType = 2;
			break;
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			ganttSchemeDS = base.PjContext.PSI.ViewWebService.ReadGanttSchemes(1);
			groupSchemeDS = base.PjContext.PSI.PWAWebService.AdminReadGroupSchemes();
			SetUIParameters(bDrawViewTypeSection: true, bDrawNameDescriptionSection: true, bDrawTableTypeSection: false, bDrawFieldSection: true, bDrawCustomLabelSection: true, bDrawSplitterBarSection: true, bDrawGanntFormatSection: false, bDrawGroupFormatSection: true, bDrawGroupSection: true, bDrawSortSection: true, bDrawOutlineLevelsSection: true, bDrawFilterSection: true, bDrawCategoriesSection: true, bDrawRBSSection: false, bDrawReadOnlySection: false);
			m_DisplayType = 2;
			break;
		}
		InitItemSwapperViewFields(pWAViewReportsDataSet);
		if (m_gViewUID != ViewConstants.MyWorkDetailsViewUID && base.PjContext.Security.PermissionMode != Security.PermissionMode.SharePoint)
		{
			InitItemSwapperSecurityCategories(pWAViewReportsDataSet);
		}
		if (pWAViewReportsDataSet != null && !pWAViewReportsDataSet.ViewReports[0].IsWVIEW_FILTERNull())
		{
			idFilterXmlDataIsland.Value = pWAViewReportsDataSet.ViewReports[0].WVIEW_FILTER;
		}
		SetGroupShowHideStates();
		LogUserEngagement("ViewsAddMod");
	}

	private void PopulateSealedMyWorkViewFields()
	{
		sealedMyWorkTimesheetViewFields.Add(new Guid("{8FCCC5B8-C14F-4E9E-8569-FB9995E7C072}"));
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskPCTComplete);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentActualCost);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskActualDuration);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentActualOvertimeCost);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentDelay);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentOwner);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskBaselineCost);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskBaselineDuration);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskBaselineFinish);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskBaselineStart);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskBaselineWork);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentBookingType);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.ResourceBookingType);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskConstraintDate);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskConstraintType);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskContact);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskCreated);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskDeadline);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.DelayAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskDuration);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.DurationVarianceTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.EarlyFinishTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.EarlyStartTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.EarnedValueMethodTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkAddressTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkAddressAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkAddressResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.HyperlinkHRefAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskId);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.ResourceId);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.LateFinishTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.LateStartTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.MarkedTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.MilestoneTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskOutlineNumber);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.OverAllocatedTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.OverAllocatedResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.OverAllocatedAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskPhysicalPCTComplete);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskPredecessors);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskPriority);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentProcessStatus);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TimeViewProjectNameUID);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.MyWorkDetailTaskProjectNameUID);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.RequrringTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskRemainingDuration);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentStatusManager);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskSuccessors);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentTaskId);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentTaskName);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.MyWorkDetailTaskTaskNameUID);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskUniqueId);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.AssignmentUnits);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.ACWPResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.ACWPAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.ACWPTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.BCWPTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.BCWPAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.BCWPResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.BCWSTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.BCWSAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.BCWSResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CPITask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CVTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CVAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CVResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CVPTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.EACTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.SVAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.SVResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.SVTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.SVPTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TCPITask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.VACAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.VACResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.VACTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.WBSTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.FreeSlackTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.StartSlackTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TotalSlackTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CostAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CostVarianceResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CostVarianceAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.CostVarianceTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.FixedCostTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.FixedCostAccrualTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.OvertimeCostAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.RemainingCostResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.RemainingCostAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.RemainingCostTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.RemainingOvertimeCostAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.FinishVarianceTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.FinishVarianceAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.StartVarianceAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.StartVarianceTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.WorkVarianceTask);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.WorkVarianceResource);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.WorkVarianceAssignment);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.TaskMode);
		sealedMyWorkTimesheetViewFields.Add(ViewConstants.MyWorkDetailTASK_IS_CRITICAL);
		sealedMyWorkTimesheetViewFields.Add(CustomField.TEAM_MD_PROP_UID);
		sealedMyWorkTimesheetViewFields.Add(CustomField.TASK_FLAG_STATUS_MD_PROP_UID);
		using CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity(new Guid(EntityCollection.Entities.TaskEntity.UniqueId));
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
		{
			if (!customField.IsMD_PROP_FORMULANull())
			{
				sealedMyWorkTimesheetViewFields.Add(customField.MD_PROP_UID);
			}
		}
	}

	protected void OnClickSave(object sender, CommandEventArgs e)
	{
		try
		{
			if (idOperation.Value == "AddView")
			{
				AddView();
			}
			else if (idOperation.Value == "EditView")
			{
				EditView();
			}
			if (!_hasErrors)
			{
				base.CallbackScript.Add(new RedirectPWAPageAction("Admin/ViewsMain.aspx")
				{
					ExitScript = "g_bPageIsDirty = false;"
				});
			}
		}
		catch (SoapException ex)
		{
			PSClientError pSClientError = new PSClientError(ex);
			if (!pSClientError.HasGeneralErrors)
			{
				return;
			}
			PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
			for (int i = 0; i < allGeneralErrors.Length; i++)
			{
				switch (allGeneralErrors[i].ErrId)
				{
				case PSErrorID.AdminViewNameAlreadyExists:
					AddPageError(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_VIEW_DUPLICATE_NAME_ALERT"));
					_hasErrors = true;
					break;
				case PSErrorID.AdminViewDataWasTampered:
					AddPageError(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_DATASET_WAS_TEMPERED_ALERT"));
					_hasErrors = true;
					break;
				case PSErrorID.AdminViewMaxDisplayedFieldsNumberExceeded:
					AddPageError(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_MAX_DISPLAYED_FIELDS_NUM_EXCEEDED") + 256);
					_hasErrors = true;
					break;
				case PSErrorID.GeneralSecurityAccessDenied:
					AddPageError(PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED"));
					_hasErrors = true;
					break;
				default:
					AddPageError(HttpUtility.HtmlEncode("\n" + ex.ToString() + "\n"));
					_hasErrors = true;
					break;
				}
			}
		}
	}

	private void SetGroupShowHideStates()
	{
		if (!bDrawViewTypeSection && !bDrawNameDescriptionSection)
		{
			((Control)(object)idFormSectionViewType).Visible = false;
		}
		if (!bDrawTableTypeSection && !bDrawFieldSection && !bDrawCustomLabelSection && !bDrawReadOnlySection)
		{
			((Control)(object)idFormSectionTableFields).Visible = false;
		}
		if (!bDrawGanntFormatSection && !bDrawSplitterBarSection && !bDrawOutlineLevelsSection && !bDrawGroupFormatSection && !bDrawGroupSection && !bDrawSortSection && !bDrawDefaultLayoutSection)
		{
			((Control)(object)idFormSectionFormatView).Visible = false;
		}
		if (!bDrawFilterSection)
		{
			((Control)(object)idFormSectionFilter).Visible = false;
		}
		if (!bDrawRBSSection)
		{
			((Control)(object)idFormSectionRBS).Visible = false;
		}
		if (!bDrawCategoriesSection)
		{
			((Control)(object)idFormSectionCategories).Visible = false;
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idTasksRBtn);
		AddClientIDReference(idResourcesRBtn);
		AddClientIDReference(idAssignmentsRBtn);
		AddClientIDReference(idOperation);
		AddClientIDReference(idViewUID);
		AddClientIDReference(idViewName);
		AddClientIDReference(idViewDescription);
		AddClientIDReference(idViewType);
		AddClientIDReference(idDisplayType);
		AddClientIDReference(idGanttSchemeUID);
		AddClientIDReference(idTableUID);
		AddClientIDReference(idGroupSchemeUID);
		AddClientIDReference(idGroupingSortingParams);
		AddClientIDReference(idViewFilterRBS);
		AddClientIDReference(idViewOutlineLevel);
		AddClientIDReference(idDividerPos);
		AddClientIDReference(idFieldListIsDirty);
		AddClientIDReference(idFieldList);
		AddClientIDReference(idFieldListAdditions);
		AddClientIDReference(idFieldListDeletions);
		AddClientIDReference(idSecurityCategoriesListIsDirty);
		AddClientIDReference(idSecurityCategoriesList);
		AddClientIDReference(idSecurityCategoriesListAdditions);
		AddClientIDReference(idSecurityCategoriesListDeletions);
		AddClientIDReference(idFilterXml);
		AddClientIDReference(idFilterXmlDataIsland);
		AddClientIDReference(idViewDefaultLayout);
	}

	private PWAViewReportsDataSet GetViewReportData()
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = base.PjContext.PSI.PWAWebService.ViewManagerReadView(m_gViewUID);
		if (pWAViewReportsDataSet.ViewReports.Rows.Count < 1)
		{
			return null;
		}
		m_DividerPosition = pWAViewReportsDataSet.ViewReports[0].WVIEW_SPLITTER_POS;
		m_ViewName = pWAViewReportsDataSet.ViewReports[0].WVIEW_NAME;
		m_ViewDescription = pWAViewReportsDataSet.ViewReports[0].WVIEW_DESCRIPTION;
		m_ViewFilterRBS = pWAViewReportsDataSet.ViewReports[0].WVIEW_FILTER_BY_RBS;
		m_ViewOutlineLevel = pWAViewReportsDataSet.ViewReports[0].WVIEW_OUTLINE_LEVEL;
		m_ViewType = (ViewConstants.ViewType)pWAViewReportsDataSet.ViewReports[0].WVIEW_TYPE;
		m_GanttSchemeUID = pWAViewReportsDataSet.ViewReports[0].WGANTT_SCHEME_UID;
		m_GroupSchemeUID = pWAViewReportsDataSet.ViewReports[0].WGROUP_SCHEME_UID;
		m_ViewDefaultLayout = pWAViewReportsDataSet.ViewReports[0].WVIEW_DEFAULT_LAYOUT;
		if (!pWAViewReportsDataSet.ViewReports[0].IsWVIEW_GROUPING_SORTING_PARAMSNull())
		{
			string wVIEW_GROUPING_SORTING_PARAMS = pWAViewReportsDataSet.ViewReports[0].WVIEW_GROUPING_SORTING_PARAMS;
			if (!string.IsNullOrEmpty(wVIEW_GROUPING_SORTING_PARAMS))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader reader = XmlReader.Create(new StringReader(wVIEW_GROUPING_SORTING_PARAMS)))
				{
					xmlDocument.Load(reader);
				}
				m_GroupBy0 = xmlDocument.SelectSingleNode("VIEW/GRPBY0").InnerText.ToLowerInvariant();
				m_GroupBy1 = xmlDocument.SelectSingleNode("VIEW/GRPBY1").InnerText.ToLowerInvariant();
				m_GroupBy2 = xmlDocument.SelectSingleNode("VIEW/GRPBY2").InnerText.ToLowerInvariant();
				m_SortBy = xmlDocument.SelectSingleNode("VIEW/SORTBY").InnerText.ToLowerInvariant();
				m_SortByOrder = xmlDocument.SelectSingleNode("VIEW/SORTBYORDER").InnerText.ToLowerInvariant();
			}
			else
			{
				m_GroupBy0 = "0";
				m_GroupBy1 = "0";
				m_GroupBy2 = "0";
				m_SortBy = "0";
				m_SortByOrder = "0";
			}
		}
		if (m_ViewType == ViewConstants.ViewType.PROJECT)
		{
			if (pWAViewReportsDataSet.ViewReports[0].WTABLE_UID == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
			{
				m_TableUID = "{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}";
			}
			else if (pWAViewReportsDataSet.ViewReports[0].WTABLE_UID == new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}"))
			{
				m_TableUID = "{C8C72436-F730-4443-B82B-52341ABFF84C}";
			}
			else if (pWAViewReportsDataSet.ViewReports[0].WTABLE_UID == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
			{
				m_TableUID = "{EBAD93E7-2149-410D-9A39-A8680738329D}";
			}
			m_gTableUID = new Guid(m_TableUID);
		}
		return pWAViewReportsDataSet;
	}

	private void InitItemSwapperViewFields(PWAViewReportsDataSet ViewReportDS)
	{
		idViewFields.ShowRemoveAllButton = false;
		idViewFields.ShowBetaUpDownButtons = true;
		idViewFields.ShowRestoreAllButton = true;
		idViewFields.DisplaySelectedItemText = true;
		idViewFields.ListWidth = "15em";
		idViewFields.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_AVAILABLE_FIELDS_LABEL"));
		idViewFields.LblAlphaList.AccessKey = "B";
		idViewFields.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_AVAILABLE_FIELDS_TOOLTIP");
		idViewFields.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_DISPLAYED_FIELDS_LABEL"));
		idViewFields.LblBetaList.AccessKey = "Y";
		idViewFields.LblBetaList.ToolTip = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_DISPLAYED_FIELDS_TOOLTIP");
		idViewFields.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_FIELDS_REMOVE_ALL_BUTTON_LABEL");
		idViewFields.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		idViewFields.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_FIELDS_REMOVE_BUTTON_LABEL");
		idViewFields.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		idViewFields.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_FIELDS_ADD_BUTTON_LABEL");
		idViewFields.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		idViewFields.BtnMoveBetaItemUp.Attributes.Add("title", PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_UP_BTN_LABEL"));
		idViewFields.BtnMoveBetaItemDown.Attributes.Add("title", PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_DOWN_BTN_LABEL"));
		DataTable dataTable = PopulateViewFieldsAlphaSelect(ViewReportDS);
		if (ViewReportDS != null)
		{
			idViewFields.BetaSelect.DataSource = PopulateViewFieldsBetaSelect(ViewReportDS, dataTable);
		}
		else
		{
			idViewFields.BetaSelect.DataSource = PopulateDefaultViewFieldsBetaSelect(dataTable);
		}
		idViewFields.AlphaSelect.DataSource = dataTable;
		idViewFields.BetaListMaxItems = 256;
		idViewFields.TrackBetaListChanges = true;
	}

	private void InitItemSwapperSecurityCategories(PWAViewReportsDataSet ViewReportDS)
	{
		idViewSecurityCategories.ShowRemoveAllButton = false;
		idViewSecurityCategories.ShowBetaUpDownButtons = false;
		idViewSecurityCategories.ShowRestoreAllButton = true;
		idViewSecurityCategories.DisplaySelectedItemText = true;
		idViewSecurityCategories.ListWidth = "15em";
		idViewSecurityCategories.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_CATEGORIES_AVAILABLE_LABEL"));
		idViewSecurityCategories.LblAlphaList.AccessKey = "G";
		idViewSecurityCategories.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_CATEGORIES_ALPHA_TOOLTIP");
		idViewSecurityCategories.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_CATEGORIES_BETA_LIST_LABEL"));
		idViewSecurityCategories.LblBetaList.AccessKey = "O";
		idViewSecurityCategories.LblBetaList.ToolTip = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_CATEGORIES_BETA_LIST_TOOLTIP");
		idViewSecurityCategories.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_FIELDS_REMOVE_ALL_BUTTON_LABEL");
		idViewSecurityCategories.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP"));
		idViewSecurityCategories.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_FIELDS_REMOVE_BUTTON_LABEL");
		idViewSecurityCategories.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP"));
		idViewSecurityCategories.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_FIELDS_ADD_BUTTON_LABEL");
		idViewSecurityCategories.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP"));
		idViewSecurityCategories.AlphaSelect.DataSource = PopulateSecurityCategoriesAlphaSelect(ViewReportDS);
		idViewSecurityCategories.BetaSelect.DataSource = PopulateSecurityCategoriesBetaSelect(ViewReportDS);
		idViewSecurityCategories.TrackBetaListChanges = true;
	}

	private bool IsTaskDetailsForbiddenFields(Guid fld)
	{
		if (fFlds == null)
		{
			fFlds = new HashSet<Guid>(new Guid[102]
			{
				ViewConstants.MyWorkDetailProgressUID,
				ViewConstants.MyWorkDetailTaskProjectNameUID,
				ViewConstants.MyWorkDetailWorkUID,
				ViewConstants.MyWorkDetailRES_ACWP,
				ViewConstants.MyWorkDetailASSN_ACWP,
				ViewConstants.MyWorkDetailTASK_ACWP,
				ViewConstants.MyWorkDetailASSN_OWNER_NAME,
				ViewConstants.MyWorkDetailTB_BASE_COST_0,
				ViewConstants.MyWorkDetailTB_BASE_DUR_0,
				ViewConstants.MyWorkDetailTB_BASE_FINISH_0,
				ViewConstants.MyWorkDetailTB_BASE_START_0,
				ViewConstants.MyWorkDetailTB_BASE_WORK_0,
				ViewConstants.MyWorkDetailTASK_BCWP,
				ViewConstants.MyWorkDetailASSN_BCWP,
				ViewConstants.MyWorkDetailRES_BCWP,
				ViewConstants.MyWorkDetailRES_BCWS,
				ViewConstants.MyWorkDetailASSN_BCWS,
				ViewConstants.MyWorkDetailTASK_BCWS,
				ViewConstants.MyWorkDetailASSN_BOOKING_TYPE,
				ViewConstants.MyWorkDetailRES_BOOKING_TYPE,
				ViewConstants.MyWorkDetailTASK_CONSTRAINT_DATE,
				ViewConstants.MyWorkDetailTASK_CONSTRAINT_TYPE,
				ViewConstants.MyWorkDetailTASK_CONTACT,
				ViewConstants.MyWorkDetailRES_COST_VAR,
				ViewConstants.MyWorkDetailASSN_COST_VAR,
				ViewConstants.MyWorkDetailTASK_COST_VAR,
				ViewConstants.MyWorkDetailTASK_CPI,
				ViewConstants.MyWorkDetailCREATED_DATE,
				ViewConstants.MyWorkDetailTASK_IS_CRITICAL,
				ViewConstants.MyWorkDetailTASK_CV,
				ViewConstants.MyWorkDetailASSN_CV,
				ViewConstants.MyWorkDetailRES_CV,
				ViewConstants.MyWorkDetailTaskCVP,
				ViewConstants.MyWorkDetailTASK_DEADLINE,
				ViewConstants.MyWorkDetailTASK_SCHED_DUR,
				ViewConstants.MyWorkDetailTASK_DUR_VAR,
				ViewConstants.MyWorkDetailTASK_EAC,
				ViewConstants.MyWorkDetailTASK_EARLY_FINISH,
				ViewConstants.MyWorkDetailTASK_EARLY_START,
				ViewConstants.MyWorkDetailTASK_EVMETHOD,
				ViewConstants.MyWorkDetailTASK_FINISH_VAR,
				ViewConstants.MyWorkDetailASSN_FINISH_VAR,
				ViewConstants.MyWorkDetailTASK_FIXED_COST,
				ViewConstants.MyWorkDetailTASK_FIXED_COST_ACCRUAL,
				ViewConstants.MyWorkDetailTASK_FREE_SLACK,
				ViewConstants.MyWorkDetailTASK_HYPERLINK_FRIENDLY_NAME,
				ViewConstants.MyWorkDetailASSN_HYPERLINK_FRIENDLY_NAME,
				ViewConstants.MyWorkDetailRES_HYPERLINK_FRIENDLY_NAME,
				ViewConstants.MyWorkDetailRES_HYPERLINK_ADDRESS,
				ViewConstants.MyWorkDetailASSN_HYPERLINK_ADDRESS,
				ViewConstants.MyWorkDetailTASK_HYPERLINK_ADDRESS,
				ViewConstants.MyWorkDetailAssignmentHyperlinkHref,
				ViewConstants.MyWorkDetailRES_ID,
				ViewConstants.MyWorkDetailTASK_LATE_FINISH,
				ViewConstants.MyWorkDetailTASK_LATE_START,
				ViewConstants.MyWorkDetailTASK_IS_MARKED,
				ViewConstants.MyWorkDetailTASK_IS_MILESTONE,
				ViewConstants.MyWorkDetailTASK_IS_OVERALLOCATED,
				ViewConstants.MyWorkDetailRES_IS_OVERALLOCATED,
				ViewConstants.MyWorkDetailASSN_IS_OVERALLOCATED,
				ViewConstants.MyWorkDetailPredecessors,
				ViewConstants.MyWorkDetailTASK_PRIORITY,
				ViewConstants.MyWorkDetailAssignmentProcessStatus,
				ViewConstants.MyWorkDetailTASK_IS_RECURRING,
				ViewConstants.MyWorkDetailRES_REM_COST,
				ViewConstants.MyWorkDetailASSN_REM_COST,
				ViewConstants.MyWorkDetailTASK_REM_COST,
				ViewConstants.MyWorkDetailTASK_REM_DUR,
				ViewConstants.MyWorkDetailTASK_SPI,
				ViewConstants.MyWorkDetailTASK_START_SLACK,
				ViewConstants.MyWorkDetailASSN_START_VAR,
				ViewConstants.MyWorkDetailTASK_START_VAR,
				ViewConstants.MyWorkDetailSuccessors,
				ViewConstants.MyWorkDetailASSN_SV,
				ViewConstants.MyWorkDetailRES_SV,
				ViewConstants.MyWorkDetailTASK_SV,
				ViewConstants.MyWorkDetailTaskSVP,
				ViewConstants.MyWorkDetailTASK_TCPI,
				ViewConstants.MyWorkDetailTASK_TOTAL_SLACK,
				ViewConstants.MyWorkDetailRES_VAC,
				ViewConstants.MyWorkDetailASSN_VAC,
				ViewConstants.MyWorkDetailTASK_VAC,
				ViewConstants.MyWorkDetailTASK_WBS,
				ViewConstants.MyWorkDetailTASK_WORK_VAR,
				ViewConstants.MyWorkDetailASSN_WORK_VAR,
				ViewConstants.MyWorkDetailRES_WORK_VAR,
				ViewConstants.AssignmentStatusManager,
				ViewConstants.AssignmentDelay,
				ViewConstants.TaskId,
				ViewConstants.MyWorkDetailTB_BASE_COMMITMENT_START_0,
				ViewConstants.MyWorkDetailTB_BASE_COMMITMENT_FINISH_0,
				ViewConstants.MyWorkTaskHierarchyUID,
				MyWorkDetailsViewHiddenFields.MyWorkDetailTaskDurationText,
				MyWorkDetailsViewHiddenFields.MyWorkDetailTaskFinishText,
				MyWorkDetailsViewHiddenFields.MyWorkDetailTaskStartText,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaseCost,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaseWork,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaseStart,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaseFinish,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaselineEstimatedDuration,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaselineEstimatedFinish,
				MyWorkDetailsViewHiddenFields.MyWorkDetailAssignmentBaselineEstimatedStart
			});
		}
		return fFlds.Contains(fld);
	}

	private DataTable PopulateViewFieldsAlphaSelect(PWAViewReportsDataSet ViewReportDS)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		ViewFieldList viewFieldList = FetchFieldDS();
		if (viewFieldList == null)
		{
			return dataTable;
		}
		if (m_ViewType == ViewConstants.ViewType.MYWORK || m_ViewType == ViewConstants.ViewType.TIMESHEET || m_ViewType == ViewConstants.ViewType.RESOURCEASSN || m_ViewType == ViewConstants.ViewType.RESTEAM)
		{
			AllAvailableViewFields = viewFieldList.Clone();
		}
		if (m_gViewUID == ViewConstants.MyWorkDetailsViewUID)
		{
			ViewField[] array = viewFieldList.Where((ViewField viewField2) => IsTaskDetailsForbiddenFields(viewField2.Uid)).ToArray();
			ViewField[] array2 = array;
			foreach (ViewField field in array2)
			{
				viewFieldList.Remove(field);
			}
		}
		if (m_ViewType == ViewConstants.ViewType.PORTFOLIO || m_ViewType == ViewConstants.ViewType.ANALYSIS || m_ViewType == ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION)
		{
			ViewField[] array3 = viewFieldList.Where((ViewField viewField2) => viewField2.IsMultilineText).ToArray();
			ViewField[] array4 = array3;
			foreach (ViewField field2 in array4)
			{
				viewFieldList.Remove(field2);
			}
		}
		if (ViewReportDS != null)
		{
			foreach (PWAViewReportsDataSet.ViewReportFieldsRow viewReportField in ViewReportDS.ViewReportFields)
			{
				ViewField viewField = viewFieldList[viewReportField.WFIELD_UID];
				if (viewField != null)
				{
					viewFieldList.Remove(viewField);
				}
			}
		}
		BuildViewFieldsDataTable(dataTable, viewFieldList);
		return dataTable;
	}

	private ViewFieldList FetchFieldDS()
	{
		ViewFieldList result = null;
		switch (m_ViewType)
		{
		case ViewConstants.ViewType.MYWORK:
			result = base.PjContext.PSI.ViewWebService.ReadWorkFields2();
			break;
		case ViewConstants.ViewType.TIMESHEET:
			result = base.PjContext.PSI.ViewWebService.ReadTimeSheetFields2();
			break;
		case ViewConstants.ViewType.PROJECT:
			result = base.PjContext.PSI.ViewWebService.ReadProjectFields2(m_gTableUID);
			break;
		case ViewConstants.ViewType.PORTFOLIO:
		case ViewConstants.ViewType.ANALYSIS:
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			result = base.PjContext.PSI.ViewWebService.ReadPortfolioFields2();
			break;
		case ViewConstants.ViewType.RESCENTER:
		case ViewConstants.ViewType.BUILDTEAM:
			result = base.PjContext.PSI.ViewWebService.ReadResourceCenterFields2();
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
		case ViewConstants.ViewType.RESTEAM:
			result = base.PjContext.PSI.ViewWebService.ReadResourceAssignmentFields2();
			break;
		case ViewConstants.ViewType.RESPLAN:
			result = base.PjContext.PSI.ViewWebService.ReadResourcePlanFields2();
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
			result = base.PjContext.PSI.ViewWebService.ReadEngagementsFields2();
			break;
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			result = base.PjContext.PSI.ViewWebService.ReadProjectEngagementsFields2();
			break;
		}
		return result;
	}

	private void BuildViewFieldsDataTable(DataTable dt, ViewFieldList fieldsDS)
	{
		dt.Columns.Add(new DataColumn("Value", typeof(string)));
		dt.Columns.Add(new DataColumn("Text", typeof(string)));
		dt.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		dt.PrimaryKey = new DataColumn[1] { dt.Columns[0] };
		string text = ",,,,1,1";
		string text2 = ",,,,,0";
		foreach (ViewField fieldsD in fieldsDS)
		{
			DataRow dataRow = dt.NewRow();
			dataRow[0] = fieldsD.Uid;
			if (m_ViewType == ViewConstants.ViewType.TIMESHEET)
			{
				DataRow dataRow2;
				(dataRow2 = dataRow)[0] = string.Concat(dataRow2[0], sealedMyWorkTimesheetViewFields.Contains(fieldsD.Uid) ? text : text2);
			}
			else if (m_ViewType == ViewConstants.ViewType.MYWORK)
			{
				if (m_gViewUID == ViewConstants.MyWorkDetailsViewUID && fieldsD.Uid == ViewConstants.MyWorkDetailTaskTaskNameUID)
				{
					DataRow dataRow3;
					(dataRow3 = dataRow)[0] = string.Concat(dataRow3[0], text2);
				}
				else
				{
					DataRow dataRow4;
					(dataRow4 = dataRow)[0] = string.Concat(dataRow4[0], sealedMyWorkTimesheetViewFields.Contains(fieldsD.Uid) ? text : text2);
				}
			}
			dataRow[1] = fieldsD.ConvString;
			if (m_ViewType == ViewConstants.ViewType.TIMESHEET || (m_ViewType == ViewConstants.ViewType.RESPLAN && fieldsD.FieldType == ViewConstants.FieldType.EnterpriseCustomField) || m_ViewType == ViewConstants.ViewType.MYWORK || m_ViewType == ViewConstants.ViewType.RESOURCEASSN || m_ViewType == ViewConstants.ViewType.RESTEAM)
			{
				if (!fieldsD.TableUid.HasValue)
				{
					dataRow[1] = dataRow[1];
				}
				else if (fieldsD.TableUid == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
				{
					dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_TASK_FIELD_LABEL_FORMAT"), dataRow[1]);
				}
				else if (fieldsD.TableUid == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
				{
					dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_ASSIGNMENT_LABEL_FORMAT"), dataRow[1]);
				}
				else if (fieldsD.TableUid == new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}"))
				{
					dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_RESOURCE_LABEL_FORMAT"), dataRow[1]);
				}
			}
			dataRow[2] = false;
			dt.Rows.Add(dataRow);
		}
	}

	private void CreateDefaultBetaRow(DataTable dt, ViewField fieldRow)
	{
		if (fieldRow != null)
		{
			DataRow dataRow = dt.NewRow();
			dataRow[0] = fieldRow.Uid;
			if (m_ViewType == ViewConstants.ViewType.MYWORK || m_ViewType == ViewConstants.ViewType.TIMESHEET)
			{
				DataRow dataRow2;
				(dataRow2 = dataRow)[0] = string.Concat(dataRow2[0], sealedMyWorkTimesheetViewFields.Contains(fieldRow.Uid) ? ",,,,1,1" : ",,,,,0");
			}
			dataRow[1] = fieldRow.ConvString;
			if ((fieldRow.Uid == new Guid("{4416BE74-1D09-4D29-A3C6-C3DF35D26FB7}") || fieldRow.Uid == new Guid("{514bb470-c822-4902-b56c-6c8bd1594c19}") || fieldRow.Uid == new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}") || fieldRow.Uid == new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}")) && (m_ViewType == ViewConstants.ViewType.TIMESHEET || m_ViewType == ViewConstants.ViewType.MYWORK))
			{
				dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_ASSIGNMENT_LABEL_FORMAT"), dataRow[1]);
			}
			if (fieldRow.Uid == new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}") && m_ViewType == ViewConstants.ViewType.MYWORK)
			{
				dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_TASK_FIELD_LABEL_FORMAT"), dataRow[1]);
			}
			if (fieldRow.Uid == new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}") && m_ViewType == ViewConstants.ViewType.ANALYSIS)
			{
				dataRow[1] = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_PORTFOLIO_ANALYSES_PROJECT_NAME_FIELD_LABEL");
			}
			dataRow[2] = IsFieldRequired(fieldRow.Uid);
			dt.Rows.Add(dataRow);
		}
	}

	private static void DeleteAlphaRow(DataTable alphaTable, Guid key)
	{
		alphaTable.Rows.Find(new object[1] { key.ToString() })?.Delete();
	}

	private static void DeleteMyWorkTimeSheetAlphaRow(DataTable alphaTable, Guid key)
	{
		string strA = key.ToString();
		foreach (DataRow row in alphaTable.Rows)
		{
			string strB = PSDataTable.GetColumnAsString(row, "Value").Split(',')[0];
			if (string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				row.Delete();
				break;
			}
		}
	}

	private DataTable PopulateDefaultViewFieldsBetaSelect(DataTable alphaTable)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		ViewFieldList viewFieldList = null;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		switch (m_ViewType)
		{
		case ViewConstants.ViewType.MYWORK:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadWorkFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}")]);
			DeleteMyWorkTimeSheetAlphaRow(alphaTable, new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
			if (m_gViewUID != new Guid("{3524BB38-C387-4d21-BCDC-CDBC33305AD8}"))
			{
				EnsureFieldsAreInView(alphaTable, dataTable, viewFieldList, ViewConstants.MyWorkTaskHierarchyUID);
			}
			break;
		case ViewConstants.ViewType.TIMESHEET:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadTimeSheetFields2();
			EnsureFieldsAreInView(alphaTable, dataTable, viewFieldList, TimeSheetViewOptions.FieldsToAddToView);
			break;
		case ViewConstants.ViewType.PROJECT:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadProjectFields2(m_gTableUID);
			if (m_gTableUID == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
			{
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{4416BE74-1D09-4D29-A3C6-C3DF35D26FB7}")]);
				DeleteAlphaRow(alphaTable, new Guid("{4416BE74-1D09-4D29-A3C6-C3DF35D26FB7}"));
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}")]);
				DeleteAlphaRow(alphaTable, new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}"));
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}")]);
				DeleteAlphaRow(alphaTable, new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}"));
			}
			else if (m_gTableUID == new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}"))
			{
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{F1317C4D-F1DE-422d-BD41-3443FC701329}")]);
				DeleteAlphaRow(alphaTable, new Guid("{F1317C4D-F1DE-422d-BD41-3443FC701329}"));
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}")]);
				DeleteAlphaRow(alphaTable, new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
			}
			else if (m_gTableUID == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
			{
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}")]);
				DeleteAlphaRow(alphaTable, new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}")]);
				DeleteAlphaRow(alphaTable, new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}"));
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}")]);
				DeleteAlphaRow(alphaTable, new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}"));
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{C6943DC6-26C9-463E-AE97-6CBF34DE9726}")]);
				DeleteAlphaRow(alphaTable, new Guid("{C6943DC6-26C9-463E-AE97-6CBF34DE9726}"));
			}
			break;
		case ViewConstants.ViewType.PORTFOLIO:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadPortfolioFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}")]);
			DeleteAlphaRow(alphaTable, new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}")]);
			DeleteAlphaRow(alphaTable, new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}")]);
			DeleteAlphaRow(alphaTable, new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}"));
			break;
		case ViewConstants.ViewType.RESCENTER:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadResourceCenterFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}")]);
			DeleteAlphaRow(alphaTable, new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
			break;
		case ViewConstants.ViewType.BUILDTEAM:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadResourceCenterFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}")]);
			DeleteAlphaRow(alphaTable, new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{6F0BBE1D-5BA6-491D-B616-C3EB6A03686C}")]);
			DeleteAlphaRow(alphaTable, new Guid("{6F0BBE1D-5BA6-491D-B616-C3EB6A03686C}"));
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadResourceAssignmentFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}")]);
			DeleteAlphaRow(alphaTable, new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}")]);
			DeleteAlphaRow(alphaTable, new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}")]);
			DeleteAlphaRow(alphaTable, new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}"));
			break;
		case ViewConstants.ViewType.RESPLAN:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadResourcePlanFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}")]);
			DeleteAlphaRow(alphaTable, new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.MyWorkDetailASSN_BOOKING_TYPE]);
			DeleteAlphaRow(alphaTable, ViewConstants.MyWorkDetailASSN_BOOKING_TYPE);
			break;
		case ViewConstants.ViewType.RESTEAM:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadResourceAssignmentFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}")]);
			DeleteAlphaRow(alphaTable, new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{8FCCC5B8-C14F-4E9E-8569-FB9995E7C072}")]);
			DeleteAlphaRow(alphaTable, new Guid("{8FCCC5B8-C14F-4E9E-8569-FB9995E7C072}"));
			break;
		case ViewConstants.ViewType.ANALYSIS:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadPortfolioFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}")]);
			DeleteAlphaRow(alphaTable, new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
			break;
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadPortfolioFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}")]);
			DeleteAlphaRow(alphaTable, new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadEngagementsFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.EngagementName]);
			DeleteAlphaRow(alphaTable, ViewConstants.EngagementName);
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.EngagementResName]);
			DeleteAlphaRow(alphaTable, ViewConstants.EngagementResName);
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.EngagementState]);
			DeleteAlphaRow(alphaTable, ViewConstants.EngagementState);
			break;
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadProjectEngagementsFields2();
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.EngagementName]);
			DeleteAlphaRow(alphaTable, ViewConstants.EngagementName);
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.EngagementResName]);
			DeleteAlphaRow(alphaTable, ViewConstants.EngagementResName);
			CreateDefaultBetaRow(dataTable, viewFieldList[ViewConstants.EngagementState]);
			DeleteAlphaRow(alphaTable, ViewConstants.EngagementState);
			break;
		}
		return dataTable;
	}

	private void EnsureFieldsAreInView(DataTable alphaTable, DataTable dt, ViewFieldList fieldsDS, params Guid[] fieldToBeIncludedInView)
	{
		foreach (Guid guid in fieldToBeIncludedInView)
		{
			ViewField viewField = fieldsDS[guid];
			if (viewField != null)
			{
				CreateDefaultBetaRow(dt, viewField);
				DeleteMyWorkTimeSheetAlphaRow(alphaTable, guid);
			}
		}
	}

	private DataTable PopulateViewFieldsBetaSelect(PWAViewReportsDataSet ViewReportDS, DataTable alphaTable)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (ViewReportDS == null)
		{
			return dataTable;
		}
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		if (m_ViewType == ViewConstants.ViewType.ANALYSIS)
		{
			PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow = ViewReportDS.ViewReportFields.FindByWFIELD_UIDWVIEW_UID(new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"), m_gViewUID);
			if (viewReportFieldsRow == null)
			{
				ViewFieldList viewFieldList = base.PjContext.PSI.ViewWebService.ReadPortfolioFields2();
				CreateDefaultBetaRow(dataTable, viewFieldList[new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}")]);
				DeleteAlphaRow(alphaTable, new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
			}
		}
		string text = ",1,1";
		Guid[] viewRequiredFieldUidsForView = base.PjContext.PSI.ViewWebService.GetViewRequiredFieldUidsForView((int)m_ViewType, TableConstants.GetTableTypeFromGuid(m_gTableUID), m_gViewUID);
		foreach (PWAViewReportsDataSet.ViewReportFieldsRow viewReportField in ViewReportDS.ViewReportFields)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = string.Concat(viewReportField.WFIELD_UID, ",", viewReportField.WVIEW_FIELD_WIDTH, ",", viewReportField.WVIEW_FIELD_AUTOSIZE, ",", viewReportField.IsWVIEW_FIELD_CUSTOM_LABELNull() ? string.Empty : viewReportField.WVIEW_FIELD_CUSTOM_LABEL);
			string text2 = "," + viewReportField.WVIEW_FIELD_IS_READ_ONLY + ",0";
			if (m_ViewType == ViewConstants.ViewType.TIMESHEET)
			{
				DataRow dataRow2;
				(dataRow2 = dataRow)[0] = string.Concat(dataRow2[0], sealedMyWorkTimesheetViewFields.Contains(viewReportField.WFIELD_UID) ? text : text2);
			}
			else if (m_ViewType == ViewConstants.ViewType.MYWORK)
			{
				if (m_gViewUID == ViewConstants.MyWorkDetailsViewUID && viewReportField.WFIELD_UID == ViewConstants.MyWorkDetailTaskTaskNameUID)
				{
					DataRow dataRow3;
					(dataRow3 = dataRow)[0] = string.Concat(dataRow3[0], text2);
				}
				else
				{
					DataRow dataRow4;
					(dataRow4 = dataRow)[0] = string.Concat(dataRow4[0], sealedMyWorkTimesheetViewFields.Contains(viewReportField.WFIELD_UID) ? text : text2);
				}
			}
			else
			{
				DataRow dataRow5;
				(dataRow5 = dataRow)[0] = string.Concat(dataRow5[0], text2);
			}
			DataRow dataRow6;
			(dataRow6 = dataRow)[0] = string.Concat(dataRow6[0], ",", viewReportField.WVIEW_FIELD_IS_HIDDEN ? 1 : 0);
			if (viewReportField.IsWVIEW_FIELD_CUSTOM_LABELNull() || string.IsNullOrEmpty(viewReportField.WVIEW_FIELD_CUSTOM_LABEL))
			{
				dataRow[1] = viewReportField.CONV_STRING;
			}
			else
			{
				dataRow[1] = viewReportField.WVIEW_FIELD_CUSTOM_LABEL + " - " + viewReportField.CONV_STRING;
			}
			if (m_ViewType == ViewConstants.ViewType.MYWORK || m_ViewType == ViewConstants.ViewType.TIMESHEET || m_ViewType == ViewConstants.ViewType.RESOURCEASSN || m_ViewType == ViewConstants.ViewType.RESTEAM)
			{
				Guid guid = FindTableUidForFieldUid(viewReportField.WFIELD_UID);
				if (guid == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
				{
					dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_TASK_FIELD_LABEL_FORMAT"), dataRow[1]);
				}
				else if (guid == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
				{
					dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_ASSIGNMENT_LABEL_FORMAT"), dataRow[1]);
				}
				else if (guid == new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}"))
				{
					dataRow[1] = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_RESOURCE_LABEL_FORMAT"), dataRow[1]);
				}
			}
			else if (m_ViewType == ViewConstants.ViewType.ANALYSIS && viewReportField.WFIELD_UID == new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"))
			{
				dataRow[1] = PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_PORTFOLIO_ANALYSES_PROJECT_NAME_FIELD_LABEL");
			}
			dataRow[2] = viewRequiredFieldUidsForView.Contains(viewReportField.WFIELD_UID);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private bool IsFieldRequired(Guid fieldUid)
	{
		Guid[] viewRequiredFieldUidsForView = base.PjContext.PSI.ViewWebService.GetViewRequiredFieldUidsForView((int)m_ViewType, TableConstants.GetTableTypeFromGuid(m_gTableUID), m_gViewUID);
		return viewRequiredFieldUidsForView.Contains(fieldUid);
	}

	private Guid FindTableUidForFieldUid(Guid key)
	{
		ViewField viewField = AllAvailableViewFields[key];
		if (viewField != null)
		{
			return viewField.TableUid ?? Guid.Empty;
		}
		return Guid.Empty;
	}

	private DataTable PopulateSecurityCategoriesAlphaSelect(PWAViewReportsDataSet ViewReportDS)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		SecurityCategoriesDataSet securityCategoriesDataSet = base.PjContext.PSI.SecurityWebService.ReadCategoryList();
		if (securityCategoriesDataSet == null)
		{
			return dataTable;
		}
		if (ViewReportDS != null)
		{
			foreach (PWAViewReportsDataSet.SecurityCategoryObjectsRow securityCategoryObject in ViewReportDS.SecurityCategoryObjects)
			{
				securityCategoriesDataSet.SecurityCategories.FindByWSEC_CAT_UID(securityCategoryObject.WSEC_CAT_UID)?.Delete();
			}
			securityCategoriesDataSet.AcceptChanges();
		}
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		for (int i = 0; i < securityCategoriesDataSet.SecurityCategories.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = securityCategoriesDataSet.SecurityCategories[i].WSEC_CAT_UID;
			dataRow[1] = securityCategoriesDataSet.SecurityCategories[i].WSEC_CAT_NAME;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private static DataTable PopulateSecurityCategoriesBetaSelect(PWAViewReportsDataSet ViewReportDS)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (ViewReportDS == null)
		{
			return dataTable;
		}
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		foreach (PWAViewReportsDataSet.SecurityCategoryObjectsRow securityCategoryObject in ViewReportDS.SecurityCategoryObjects)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = securityCategoryObject.WSEC_CAT_UID;
			dataRow[1] = securityCategoryObject.WSEC_CAT_NAME;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private void SetUIParameters(bool bDrawViewTypeSection, bool bDrawNameDescriptionSection, bool bDrawTableTypeSection, bool bDrawFieldSection, bool bDrawCustomLabelSection, bool bDrawSplitterBarSection, bool bDrawGanntFormatSection, bool bDrawGroupFormatSection, bool bDrawGroupSection, bool bDrawSortSection, bool bDrawOutlineLevelsSection, bool bDrawFilterSection, bool bDrawCategoriesSection, bool bDrawRBSSection, bool bDrawReadOnlySection, bool bDrawDefaultLayoutSection = false, bool bDrawHideSection = false)
	{
		this.bDrawViewTypeSection = bDrawViewTypeSection;
		this.bDrawNameDescriptionSection = bDrawNameDescriptionSection;
		this.bDrawTableTypeSection = bDrawTableTypeSection;
		this.bDrawFieldSection = bDrawFieldSection;
		this.bDrawCustomLabelSection = bDrawCustomLabelSection;
		bDrawFieldWidthSection = true;
		this.bDrawSplitterBarSection = bDrawSplitterBarSection;
		this.bDrawGanntFormatSection = bDrawGanntFormatSection;
		this.bDrawGroupFormatSection = bDrawGroupFormatSection;
		this.bDrawGroupSection = bDrawGroupSection;
		this.bDrawSortSection = bDrawSortSection;
		this.bDrawOutlineLevelsSection = bDrawOutlineLevelsSection;
		this.bDrawFilterSection = bDrawFilterSection;
		this.bDrawCategoriesSection = bDrawCategoriesSection && base.PjContext.Security.PermissionMode != Security.PermissionMode.SharePoint;
		this.bDrawRBSSection = bDrawRBSSection;
		this.bDrawReadOnlySection = bDrawReadOnlySection;
		this.bDrawDefaultLayoutSection = bDrawDefaultLayoutSection;
		this.bDrawHideSection = bDrawHideSection;
	}

	private void AddView()
	{
		PWAViewReportsDataSet dsNew = PrepareViewTypedDataSets(IsNewView: true);
		if (!_hasErrors)
		{
			base.PjContext.PSI.ViewWebService.UpdateView(dsNew);
		}
	}

	private void EditView()
	{
		m_gViewUID = new Guid(idViewUID.Value);
		dsPreviousView = base.PjContext.PSI.PWAWebService.ViewManagerReadView(m_gViewUID);
		PWAViewReportsDataSet dsNew = PrepareViewTypedDataSets(IsNewView: false);
		if (!_hasErrors)
		{
			UpdateView(dsNew, m_gViewUID);
		}
	}

	private PWAViewReportsDataSet PrepareViewTypedDataSets(bool IsNewView)
	{
		ExtractFormData(IsNewView);
		if (!ValidateFormData())
		{
			_hasErrors = true;
			return null;
		}
		PWAViewReportsDataSet pWAViewReportsDataSet = new PWAViewReportsDataSet();
		if (m_IsFieldListDirty)
		{
			if (dsPreviousView != null)
			{
				for (int i = 0; i < m_FieldListDeletions.Length; i++)
				{
					Guid wFIELD_UID = new Guid(m_FieldListDeletions[i]);
					PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow = dsPreviousView.ViewReportFields.FindByWFIELD_UIDWVIEW_UID(wFIELD_UID, m_gViewUID);
					if (viewReportFieldsRow != null)
					{
						pWAViewReportsDataSet.ViewReportFields.AddViewReportFieldsRow(wFIELD_UID, m_gViewUID, 0, 0, 0, string.Empty, 0, string.Empty, 0, string.Empty, 0, 0, 0, 0, WFIELD_IS_MULTI_VALUE: false, Guid.Empty, WVIEW_FIELD_IS_HIDDEN: false);
					}
				}
				pWAViewReportsDataSet.ViewReportFields.AcceptChanges();
				foreach (PWAViewReportsDataSet.ViewReportFieldsRow viewReportField in pWAViewReportsDataSet.ViewReportFields)
				{
					viewReportField.Delete();
				}
			}
			for (int j = 0; j < m_FieldList.Length; j++)
			{
				PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow3 = pWAViewReportsDataSet.ViewReportFields.NewViewReportFieldsRow();
				viewReportFieldsRow3.WFIELD_UID = new Guid(m_FieldList[j]);
				viewReportFieldsRow3.WVIEW_FIELD_AUTOSIZE = (byte)((!byte.TryParse(m_FieldAutoSizes[j], out var result)) ? 1 : result);
				viewReportFieldsRow3.WVIEW_FIELD_WIDTH = (int.TryParse(m_FieldWidths[j], out var result2) ? result2 : 100);
				viewReportFieldsRow3.WVIEW_FIELD_CUSTOM_LABEL = m_FieldCustomLabels[j];
				viewReportFieldsRow3.WVIEW_FIELD_IS_READ_ONLY = (byte)(byte.TryParse(m_FieldIsReadOnly[j], out var result3) ? result3 : 0);
				viewReportFieldsRow3.WVIEW_FIELD_IS_HIDDEN = byte.TryParse(m_FieldIsHiddedn[j], out var result4) && result4 == 1;
				viewReportFieldsRow3.WVIEW_FIELD_ORDER = j;
				viewReportFieldsRow3.WVIEW_UID = m_gViewUID;
				pWAViewReportsDataSet.ViewReportFields.AddViewReportFieldsRow(viewReportFieldsRow3);
			}
		}
		if (m_gViewUID != ViewConstants.MyWorkDetailsViewUID && m_IsSecurityCategoryListDirty && base.PjContext.Security.PermissionMode != Security.PermissionMode.SharePoint)
		{
			m_IsSecurityCategoryListDirty = false;
			Guid view = PSSecurityObjectType.View;
			for (int k = 0; k < m_SecurityCategoryDeletions.Length; k++)
			{
				pWAViewReportsDataSet.SecurityCategoryObjects.AddSecurityCategoryObjectsRow(new Guid(m_SecurityCategoryDeletions[k]), view, m_gViewUID, string.Empty);
			}
			pWAViewReportsDataSet.SecurityCategoryObjects.AcceptChanges();
			for (int l = 0; l < m_SecurityCategoryDeletions.Length; l++)
			{
				pWAViewReportsDataSet.SecurityCategoryObjects.FindByWSEC_CAT_UIDWSEC_OBJ_TYPE_UIDWSEC_OBJ_UID(new Guid(m_SecurityCategoryDeletions[l]), view, m_gViewUID).Delete();
			}
			for (int m = 0; m < m_SecurityCategoryList.Length; m++)
			{
				PWAViewReportsDataSet.SecurityCategoryObjectsRow securityCategoryObjectsRow = pWAViewReportsDataSet.SecurityCategoryObjects.NewSecurityCategoryObjectsRow();
				securityCategoryObjectsRow.WSEC_CAT_UID = new Guid(m_SecurityCategoryList[m]);
				securityCategoryObjectsRow.WSEC_OBJ_TYPE_UID = view;
				securityCategoryObjectsRow.WSEC_OBJ_UID = m_gViewUID;
				pWAViewReportsDataSet.SecurityCategoryObjects.AddSecurityCategoryObjectsRow(securityCategoryObjectsRow);
			}
		}
		PWAViewReportsDataSet.ViewReportsRow viewReportsRow = pWAViewReportsDataSet.ViewReports.NewViewReportsRow();
		viewReportsRow.WVIEW_UID = m_gViewUID;
		viewReportsRow.WVIEW_NAME = m_ViewName;
		viewReportsRow.WVIEW_DESCRIPTION = m_ViewDescription;
		viewReportsRow.WVIEW_TYPE = (int)m_ViewType;
		viewReportsRow.WVIEW_DISPLAY_TYPE = m_DisplayType;
		viewReportsRow.WVIEW_SPLITTER_POS = m_DividerPosition;
		viewReportsRow.WVIEW_OUTLINE_LEVEL = m_ViewOutlineLevel;
		viewReportsRow.WVIEW_DEFAULT_LAYOUT = m_ViewDefaultLayout;
		if (m_gTableUID != Guid.Empty)
		{
			viewReportsRow.WTABLE_UID = m_gTableUID;
		}
		viewReportsRow.WGANTT_SCHEME_UID = m_GanttSchemeUID;
		viewReportsRow.WGROUP_SCHEME_UID = m_GroupSchemeUID;
		viewReportsRow.WVIEW_GROUPING_SORTING_PARAMS = m_GroupingSortingXMLString;
		viewReportsRow.WVIEW_FILTER_BY_RBS = m_ViewFilterRBS;
		viewReportsRow.WVIEW_TIMESTAMP = PSUtility.NewSequentialUid();
		if (FilterUtil.TryCreateFilterFromXml(m_FilterXml, out var _))
		{
			viewReportsRow.WVIEW_FILTER = m_FilterXml;
		}
		else
		{
			viewReportsRow.WVIEW_FILTER = string.Empty;
			ULS.SendTraceTag(22381512u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Unexpected, "ViewsAddMod - PrepareViewTypedDataSets - Filter for viewUid {0} is not valid. Clearing filter value.", m_gViewUID);
		}
		pWAViewReportsDataSet.ViewReports.AddViewReportsRow(viewReportsRow);
		return pWAViewReportsDataSet;
	}

	private bool ValidateFormData()
	{
		if (m_ViewType != ViewConstants.ViewType.PROJECT && m_ViewType != ViewConstants.ViewType.PORTFOLIO && m_ViewType != ViewConstants.ViewType.RESOURCEASSN && m_ViewType != ViewConstants.ViewType.RESCENTER && m_ViewType != ViewConstants.ViewType.BUILDTEAM && m_ViewType != ViewConstants.ViewType.MYWORK && m_ViewType != ViewConstants.ViewType.TIMESHEET && m_ViewType != ViewConstants.ViewType.RESTEAM && m_ViewType != ViewConstants.ViewType.RESPLAN && m_ViewType != ViewConstants.ViewType.ANALYSIS && m_ViewType != ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION && m_ViewType != ViewConstants.ViewType.ENGAGEMENT && m_ViewType != ViewConstants.ViewType.PROJECTENGAGEMENT)
		{
			AddPageError(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_DATASET_WAS_TEMPERED_ALERT"));
			return false;
		}
		if (m_IsFieldListDirty && m_FieldList.Length > 256)
		{
			AddPageError(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_MAX_DISPLAYED_FIELDS_NUM_EXCEEDED") + 256);
			return false;
		}
		return true;
	}

	private void UpdateView(PWAViewReportsDataSet dsNew, Guid viewUID)
	{
		dsPreviousView.ViewReports.Merge(dsNew.ViewReports);
		dsPreviousView.ViewReportFields.Merge(dsNew.ViewReportFields);
		dsPreviousView.SecurityCategoryObjects.Merge(dsNew.SecurityCategoryObjects);
		base.PjContext.PSI.ViewWebService.UpdateView(dsPreviousView);
		base.PjContext.PSI.PWAWebService.AdminDeleteUserPropertiesBasedOnPersistenceKey(viewUID.ToString("D", CultureInfo.InvariantCulture));
	}

	private void ExtractFormData(bool IsNewView)
	{
		if (IsNewView)
		{
			m_gViewUID = PSUtility.NewSequentialUid();
		}
		else
		{
			m_gViewUID = new Guid(idViewUID.Value);
		}
		m_ViewUID = m_gViewUID.ToString();
		m_ViewName = idViewName.Value.Trim();
		m_ViewDescription = idViewDescription.Value;
		m_ViewType = (ViewConstants.ViewType)Convert.ToInt32(idViewType.Value, Thread.CurrentThread.CurrentCulture);
		m_DisplayType = Convert.ToInt32(idDisplayType.Value, Thread.CurrentThread.CurrentCulture);
		m_DividerPosition = Convert.ToInt32(idDividerPos.Value, Thread.CurrentThread.CurrentCulture);
		m_ViewOutlineLevel = Convert.ToInt16(idViewOutlineLevel.Value, Thread.CurrentThread.CurrentCulture);
		m_TableUID = idTableUID.Value;
		m_gTableUID = new Guid(m_TableUID);
		m_GanttSchemeUID = new Guid(idGanttSchemeUID.Value);
		m_GroupSchemeUID = new Guid(idGroupSchemeUID.Value);
		m_GroupingSortingXMLString = idGroupingSortingParams.Value;
		m_ViewFilterRBS = Convert.ToByte(idViewFilterRBS.Value, Thread.CurrentThread.CurrentCulture);
		m_IsFieldListDirty = Convert.ToBoolean(Convert.ToInt32(idFieldListIsDirty.Value, Thread.CurrentThread.CurrentCulture));
		m_IsSecurityCategoryListDirty = Convert.ToBoolean(Convert.ToInt32(idSecurityCategoriesListIsDirty.Value, Thread.CurrentThread.CurrentCulture));
		m_FilterXml = idFilterXml.Value;
		m_ViewDefaultLayout = Convert.ToInt16(idViewDefaultLayout.Value, Thread.CurrentThread.CurrentCulture);
		if (m_IsFieldListDirty)
		{
			string value = idFieldList.Value;
			if (string.IsNullOrEmpty(value))
			{
				m_FieldList = new string[0];
			}
			else
			{
				string[] array = value.Split(';');
				m_FieldList = new string[array.Length];
				m_FieldWidths = new string[array.Length];
				m_FieldAutoSizes = new string[array.Length];
				m_FieldCustomLabels = new string[array.Length];
				m_FieldIsReadOnly = new string[array.Length];
				m_FieldIsHiddedn = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(',');
					m_FieldList[i] = array2[0];
					m_FieldWidths[i] = ((array2.Length > 1) ? array2[1] : "100");
					m_FieldAutoSizes[i] = ((array2.Length > 2) ? array2[2] : "1");
					m_FieldCustomLabels[i] = ((array2.Length > 3) ? PJUtility.PJUnescape(array2[3]) : string.Empty);
					if (array2.Length > 5)
					{
						m_FieldIsReadOnly[i] = (("1" == array2[5]) ? array2[5] : array2[4]);
					}
					else
					{
						m_FieldIsReadOnly[i] = ((array2.Length > 4) ? array2[4] : "0");
					}
					m_FieldIsHiddedn[i] = ((array2.Length > 6) ? array2[6] : "0");
				}
			}
			string value2 = idFieldListDeletions.Value;
			if (string.IsNullOrEmpty(value2))
			{
				m_FieldListDeletions = new string[0];
			}
			else
			{
				string[] array3 = value2.Split(',');
				int num = array3.Length / 7;
				m_FieldListDeletions = new string[num];
				for (int j = 0; j < num; j++)
				{
					m_FieldListDeletions[j] = array3[7 * j];
				}
			}
		}
		if (!(m_gViewUID != ViewConstants.MyWorkDetailsViewUID) || !m_IsSecurityCategoryListDirty || base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
		{
			return;
		}
		string value3 = idSecurityCategoriesList.Value;
		if (string.IsNullOrEmpty(value3))
		{
			m_SecurityCategoryList = new string[0];
		}
		else
		{
			string[] array4 = value3.Split(',');
			m_SecurityCategoryList = new string[array4.Length];
			for (int k = 0; k < array4.Length; k++)
			{
				m_SecurityCategoryList[k] = array4[k];
			}
		}
		string value4 = idSecurityCategoriesListDeletions.Value;
		if (string.IsNullOrEmpty(value4))
		{
			m_SecurityCategoryDeletions = new string[0];
			return;
		}
		string[] array5 = value4.Split(',');
		m_SecurityCategoryDeletions = new string[array5.Length];
		for (int l = 0; l < array5.Length; l++)
		{
			m_SecurityCategoryDeletions[l] = array5[l];
		}
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new ViewsAddModPageCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
