using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ForceCheckinPage : PJWebPage
{
	protected Toolbar _toolbar;

	protected ToolbarButton _btnCheckin;

	protected PWAButton _btnEvent;

	protected XmlGrid _itemGrid;

	protected Literal _itemRadiosLabel;

	protected DropDownList _itemRadios;

	protected bool _selectionChanged;

	protected PageProperty _pageProperty;

	private SoapException _ex;

	private bool _showProjectCheckinOnly;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ForceCheckin;
		}
	}

	private XmlGridStructure CalendersGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.AllowMultiSelect = true;
			xmlGridStructure.Height = "60%";
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_NAME"), "CAL_NAME", editable: false, base.PjContext);
			XmlGridTextColumn value = new XmlGridTextColumn("User", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECKED_OUT_BY"), "RES_NAME", editable: false, base.PjContext);
			XmlGridDateColumn value2 = new XmlGridDateColumn("Checkout", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECK_OUT"), "CAL_CHECKOUTDATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
			xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
			xmlGridStructure.KeyColumn = "CAL_UID";
			xmlGridStructure.Columns.Add(xmlGridTextColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
			xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
			xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	private XmlGridStructure LookupTablesGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.AllowMultiSelect = true;
			xmlGridStructure.Height = "60%";
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_NAME"), "LT_NAME", editable: false, base.PjContext);
			XmlGridTextColumn value = new XmlGridTextColumn("User", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECKED_OUT_BY"), "RES_NAME", editable: false, base.PjContext);
			XmlGridDateColumn value2 = new XmlGridDateColumn("Checkout", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECK_OUT"), "LT_CHECKOUTDATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
			xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
			xmlGridStructure.KeyColumn = "LT_UID";
			xmlGridStructure.Columns.Add(xmlGridTextColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
			xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
			xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	private XmlGridStructure ResourcePlanGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.AllowMultiSelect = true;
			xmlGridStructure.Height = "60%";
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_NAME"), "PROJ_NAME", editable: false, base.PjContext);
			XmlGridTextColumn value = new XmlGridTextColumn("User", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECKED_OUT_BY"), "RES_NAME", editable: false, base.PjContext);
			XmlGridDateColumn value2 = new XmlGridDateColumn("Checkout", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECK_OUT"), "RESPLAN_CHECKOUTDATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
			xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
			xmlGridStructure.KeyColumn = "PROJ_UID";
			xmlGridStructure.Columns.Add(xmlGridTextColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
			xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
			xmlGridStructure.AddSortColumn("PROJ_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_FORCECHECKIN");
		AddClientIDReferences();
		InitMisc();
		InitToolbar();
		LogUserEngagement("ForceCheckin");
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		UpdateUIForRMFeatures();
		ForceCheckinSelection forceCheckinSelection = (ForceCheckinSelection)_itemRadios.SelectedIndex;
		if (forceCheckinSelection != ForceCheckinSelection.Project && _showProjectCheckinOnly)
		{
			forceCheckinSelection = ForceCheckinSelection.Project;
			_itemRadios.SelectedIndex = (int)forceCheckinSelection;
			_selectionChanged = true;
		}
		if (_selectionChanged)
		{
			InitXmlGrid(forceCheckinSelection, initGridStruct: true);
		}
		else
		{
			InitXmlGrid(forceCheckinSelection, !((Control)(object)this).Page.IsPostBack);
		}
		if (_ex != null)
		{
			AddPageError(new PSClientError(_ex));
		}
	}

	private void InitMisc()
	{
		_selectionChanged = false;
		_showProjectCheckinOnly = true;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text = ((Page)(object)this).Request.QueryString["option"];
			int result;
			if (string.IsNullOrEmpty(text))
			{
				_itemRadios.SelectedIndex = 0;
			}
			else if (int.TryParse(text, out result))
			{
				_itemRadios.SelectedIndex = result;
			}
			else
			{
				_itemRadios.SelectedIndex = 0;
			}
		}
		if (base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageCheckIns])
		{
			_pageProperty.Title = PJUtility.GetLocalizedString("FCI_TITLE");
			_itemRadiosLabel.Visible = true;
			_itemRadios.Visible = true;
			_showProjectCheckinOnly = false;
		}
		else
		{
			_pageProperty.Title = PJUtility.GetLocalizedString("FCI_TITLE_MY_PROJECTS");
			_itemRadiosLabel.Visible = false;
			_itemRadios.Visible = false;
		}
	}

	private void InitToolbar()
	{
		_btnCheckin = new ToolbarButton("btnCheckin", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECKIN"), null, "C", PJUtility.PWAImagePath("PWAToo39.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		_btnCheckin.OnClientClick = "if( !ValidateSubmit()) return false;";
		_btnCheckin.ServerClick += CheckinClick;
		_btnCheckin.UseCallback = true;
		_btnCheckin.Enabled = false;
		_toolbar.PjContext = base.PjContext;
		_toolbar.Add(_btnCheckin);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_toolbar);
		AddClientIDReference(_itemGrid);
		AddClientIDReference(_itemRadios);
	}

	private void UpdateUIForRMFeatures()
	{
		if (base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
		{
			_itemRadios.Items[5].Enabled = false;
		}
	}

	private void InitXmlGrid(ForceCheckinSelection sel, bool initGridStruct)
	{
		_itemGrid.HeaderStyle.Height = new Unit(22);
		_itemGrid.PagerStyle.Mode = PagerMode.NumericPages;
		_itemGrid.PageSize = 200;
		_itemGrid.PagingMode = XmlGrid.XmlGridPagingMode.PageDropdown;
		_itemGrid.AllowPaging = true;
		_itemGrid.AllowSorting = true;
		switch (sel)
		{
		case ForceCheckinSelection.NoSelection:
		case ForceCheckinSelection.Project:
		{
			if (initGridStruct)
			{
				_itemGrid.GridStructure = GetProjectGridStruct();
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutEnterpriseProjects();
			ConvertDateTimeColumnToLocal(dataSet, "PROJ_CHECKOUTDATE");
			AddProjectQueueStateToDataSet(dataSet);
			_itemGrid.DataSource = dataSet;
			_itemGrid.DataBind();
			break;
		}
		case ForceCheckinSelection.Resource:
		{
			if (initGridStruct)
			{
				_itemGrid.GridStructure = GetResourcesGridStruct();
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutEnterpriseResources();
			ConvertDateTimeColumnToLocal(dataSet, "RES_CHECKOUTDATE");
			_itemGrid.DataSource = dataSet;
			_itemGrid.DataBind();
			break;
		}
		case ForceCheckinSelection.CustomField:
		{
			if (initGridStruct)
			{
				_itemGrid.GridStructure = GetCustomFieldsGridStruct();
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutCustomFields();
			ConvertDateTimeColumnToLocal(dataSet, "MD_PROP_CHECKOUTDATE");
			for (int num = dataSet.Tables[0].Rows.Count - 1; num >= 0; num--)
			{
				Guid guid = new Guid(dataSet.Tables[0].Rows[num]["MD_PROP_UID"].ToString());
				if (guid.Equals(CustomField.PROJECT_IMPACT_MD_PROP_UID) || guid.Equals(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
				{
					dataSet.Tables[0].Rows.RemoveAt(num);
				}
			}
			_itemGrid.DataSource = dataSet;
			_itemGrid.DataBind();
			break;
		}
		case ForceCheckinSelection.Calendar:
		{
			if (initGridStruct)
			{
				_itemGrid.GridStructure = CalendersGridStruct;
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutCalendars();
			ConvertDateTimeColumnToLocal(dataSet, "CAL_CHECKOUTDATE");
			_itemGrid.DataSource = dataSet;
			_itemGrid.DataBind();
			break;
		}
		case ForceCheckinSelection.LookupTable:
		{
			if (initGridStruct)
			{
				_itemGrid.GridStructure = LookupTablesGridStruct;
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutLookupTables();
			ConvertDateTimeColumnToLocal(dataSet, "LT_CHECKOUTDATE");
			for (int num2 = dataSet.Tables[0].Rows.Count - 1; num2 >= 0; num2--)
			{
				Guid guid2 = new Guid(dataSet.Tables[0].Rows[num2]["LT_UID"].ToString());
				if (guid2.Equals(LookupTables.PROJECT_IMPACT_LT_UID) || guid2.Equals(LookupTables.RELATIVE_IMPORTANCE_LT_UID))
				{
					dataSet.Tables[0].Rows.RemoveAt(num2);
				}
			}
			_itemGrid.DataSource = dataSet;
			_itemGrid.DataBind();
			break;
		}
		case ForceCheckinSelection.ResourcePlan:
		{
			if (initGridStruct)
			{
				_itemGrid.GridStructure = ResourcePlanGridStruct;
			}
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutEnterpriseResourcePlans();
			ConvertDateTimeColumnToLocal(dataSet, "RESPLAN_CHECKOUTDATE");
			_itemGrid.DataSource = dataSet;
			_itemGrid.DataBind();
			break;
		}
		}
	}

	private XmlGridStructure GetProjectGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.Height = "60%";
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_NAME"), "PROJ_NAME", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("Type", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_TYPE"), "PROJ_TYPE", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("User", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_USER"), "RES_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("Email", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_EMAIL"), "WRES_EMAIL", editable: false, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn("Checkout", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECK_OUT"), "PROJ_CHECKOUTDATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		XmlGridTextColumn value4 = new XmlGridTextColumn("State", PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_STATE"), "QUEUE_STATE", editable: false, base.PjContext);
		xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
		xmlGridStructure.KeyColumn = "PROJ_UID";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridTextColumn2.AddTranslation(-1, "Void");
		xmlGridTextColumn2.AddTranslation(0, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_PROJECT"));
		xmlGridTextColumn2.AddTranslation(1, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_TEMPLATE"));
		xmlGridTextColumn2.AddTranslation(2, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(3, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_RESOURCE_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(4, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_MAINTENANCE_PROJECT"));
		xmlGridTextColumn2.AddTranslation(5, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_SUB_PROJECT"));
		xmlGridTextColumn2.AddTranslation(6, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_MASTER_PROJECT"));
		xmlGridTextColumn2.AddTranslation(100, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_PROJECT"));
		xmlGridTextColumn2.AddTranslation(101, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_TEMPLATE"));
		xmlGridTextColumn2.AddTranslation(102, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(103, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_RESOURCE_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(1000, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_INACTIVE_PROJECT"));
		xmlGridTextColumn2.AddTranslation(1001, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_INACTIVE_TEMPLATE"));
		xmlGridTextColumn2.AddTranslation(1002, PJUtility.GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_INACTIVE_GLOBAL"));
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AddSortColumn("PROJ_NAME", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	private XmlGridStructure GetResourcesGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.Height = "60%";
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_NAME"), "RES_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("User", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECKED_OUT_BY"), "RES_CHECKEDOUTBYNAME", editable: false, base.PjContext);
		XmlGridDateColumn value2 = new XmlGridDateColumn("Checkout", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECK_OUT"), "RES_CHECKOUTDATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
		xmlGridStructure.KeyColumn = "RES_UID";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	private XmlGridStructure GetCustomFieldsGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.Height = "60%";
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_NAME"), "MD_PROP_NAME", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("EntityCol", GetLocalizedString("CUSTFLD_ENTITY"), "MD_ENT_TYPE_UID", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn3 = new XmlGridTextColumn("Type", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_TYPE"), "MD_PROP_TYPE_ENUM", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("User", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECKED_OUT_BY"), "RES_NAME", editable: false, base.PjContext);
		XmlGridDateColumn value2 = new XmlGridDateColumn("Checkout", PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_CHECK_OUT"), "MD_PROP_CHECKOUTDATE", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		xmlGridTextColumn.PageDropdownTemplate = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
		xmlGridStructure.KeyColumn = "MD_PROP_UID";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridTextColumn2.AddTranslation(new Guid(EntityCollection.Entities.TaskEntity.UniqueId), GetLocalizedString("CUSTFLD_TASKTYPE"));
		xmlGridTextColumn2.AddTranslation(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), GetLocalizedString("CUSTFLD_RESOURCETYPE"));
		xmlGridTextColumn2.AddTranslation(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), GetLocalizedString("CUSTFLD_ASSIGNMENTTYPE"));
		xmlGridTextColumn2.AddTranslation(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId), GetLocalizedString("CUSTFLD_PROJECTTYPE"));
		xmlGridStructure.Columns.Add(xmlGridTextColumn3);
		xmlGridTextColumn3.AddTranslation(9, GetLocalizedString("CUSTFLD_COSTTYPE"));
		xmlGridTextColumn3.AddTranslation(4, GetLocalizedString("CUSTFLD_DATETYPE"));
		xmlGridTextColumn3.AddTranslation(6, GetLocalizedString("CUSTFLD_DURATIONTYPE"));
		xmlGridTextColumn3.AddTranslation(17, GetLocalizedString("CUSTFLD_FLAGTYPE"));
		xmlGridTextColumn3.AddTranslation(15, GetLocalizedString("CUSTFLD_NUMBERTYPE"));
		xmlGridTextColumn3.AddTranslation(21, GetLocalizedString("CUSTFLD_TEXTTYPE"));
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	protected void CheckinClick(object sender, CommandEventArgs e)
	{
		ForceCheckinSelection selectedIndex = (ForceCheckinSelection)_itemRadios.SelectedIndex;
		_ex = CheckinItems(selectedIndex);
		if (_ex != null)
		{
			AddPageError(new PSClientError(_ex));
		}
		else
		{
			base.CallbackScript.Add(new RedirectPWAPageAction("Admin/ForceCheckin.aspx?option=" + _itemRadios.SelectedIndex));
		}
	}

	private SoapException CheckinItems(ForceCheckinSelection sel)
	{
		SoapException result = null;
		try
		{
			List<string> list = new List<string>();
			string[] selectedRowIDs = _itemGrid.SelectedRowIDs;
			foreach (string text in selectedRowIDs)
			{
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				switch (sel)
				{
				case ForceCheckinSelection.Project:
				{
					AdminCheckedOutProjectsDataSet adminCheckedOutProjectsDataSet = base.PjContext.PSI.PWAWebService.AdminReadCheckedOutEnterpriseProjects();
					foreach (string item in list)
					{
						AdminCheckedOutProjectsDataSet.CheckedOutProjectsRow checkedOutProjectsRow = adminCheckedOutProjectsDataSet.CheckedOutProjects.FindByPROJ_UID(new Guid(item));
						if (checkedOutProjectsRow == null)
						{
							return result;
						}
						if (checkedOutProjectsRow.PROJ_TYPE == 2)
						{
							base.PjContext.PSI.PWAWebService.ProjectForceCheckInEnterpriseGlobalProject();
							continue;
						}
						Guid jobUid = PSUtility.NewSequentialUid();
						base.PjContext.PSI.PWAWebService.ProjectQueueCheckInProject(jobUid, new Guid(item), force: true, Guid.Empty, PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_FORCECHECKIN_FORCE_CHECKIN_BY"), base.PjContext.UserName));
					}
					break;
				}
				case ForceCheckinSelection.Resource:
					base.PjContext.PSI.ResourceWebService.CheckInResources(StringArrayToGuidArray(list.ToArray()), force: true);
					break;
				case ForceCheckinSelection.CustomField:
					base.PjContext.PSI.CustomFieldsWebService.CheckInCustomFields(StringArrayToGuidArray(list.ToArray()), force: true);
					break;
				case ForceCheckinSelection.Calendar:
					base.PjContext.PSI.CalendarWebService.CheckInCalendars(StringArrayToGuidArray(list.ToArray()), force: true);
					break;
				case ForceCheckinSelection.LookupTable:
					base.PjContext.PSI.LookupTableWebService.CheckInLookupTables(StringArrayToGuidArray(list.ToArray()), force: true);
					break;
				case ForceCheckinSelection.ResourcePlan:
				{
					string[] array = list.ToArray();
					foreach (string g in array)
					{
						base.PjContext.PSI.ResourcePlanWebService.QueueCheckInResourcePlans(new Guid[1]
						{
							new Guid(g)
						}, force: true, new Guid[1] { PSUtility.NewSequentialUid() });
					}
					break;
				}
				case ForceCheckinSelection.NoSelection:
					break;
				}
			}
		}
		catch (SoapException ex)
		{
			result = ex;
		}
		return result;
	}

	private static void AddProjectQueueStateToDataSet(DataSet ds)
	{
		ds.Tables[0].Columns.Add("QUEUE_STATE", typeof(string));
		foreach (DataRow row in ds.Tables[0].Rows)
		{
			row["QUEUE_STATE"] = GetQueueStatusString((QueueConstants.JobState)row["QUEUE_STATUS"]);
		}
	}

	private static string GetQueueStatusString(QueueConstants.JobState jobState)
	{
		return jobState switch
		{
			QueueConstants.JobState.ReadyForProcessing => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORPROCESSING"), 
			QueueConstants.JobState.SendIncomplete => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SENDINCOMPLETE"), 
			QueueConstants.JobState.Processing => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_PROCESSING"), 
			QueueConstants.JobState.Success => "", 
			QueueConstants.JobState.Failed => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILED"), 
			QueueConstants.JobState.FailedNotBlocking => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILEDNOTBLOCKING"), 
			QueueConstants.JobState.ProcessingDeferred => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SKIPPED"), 
			QueueConstants.JobState.CorrelationBlocked => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CORRELATIONBLOCKED"), 
			QueueConstants.JobState.Canceled => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CANCELLED"), 
			QueueConstants.JobState.OnHold => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_ONHOLD"), 
			QueueConstants.JobState.Sleeping => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SLEEPING"), 
			QueueConstants.JobState.ReadyForLaunch => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORLAUNCH"), 
			_ => "", 
		};
	}

	private static Guid[] StringArrayToGuidArray(string[] rows)
	{
		List<Guid> list = new List<Guid>();
		foreach (string g in rows)
		{
			list.Add(new Guid(g));
		}
		return list.ToArray();
	}

	private static void ConvertDateTimeColumnToLocal(DataSet ds, string columnName)
	{
		if (ds == null)
		{
			return;
		}
		foreach (DataTable table in ds.Tables)
		{
			if (!table.Columns.Contains(columnName) || !(table.Columns[columnName].DataType == typeof(DateTime)))
			{
				continue;
			}
			foreach (DataRow row in table.Rows)
			{
				if (!row.IsNull(columnName))
				{
					row[columnName] = PJUtility.ConvertUtcToLocal(row.Field<DateTime>(columnName));
				}
			}
		}
	}
}
