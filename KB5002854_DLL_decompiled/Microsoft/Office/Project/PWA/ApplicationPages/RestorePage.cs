using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class RestorePage : PJWebPage
{
	private enum RestoreItemSelect
	{
		Projects,
		ERP,
		CustomFields,
		EnterpriseGlobals,
		ViewDefinitions,
		CatGrpSettings
	}

	protected XmlGrid _grid;

	protected DropDownList _itemType;

	protected Button _backupButton;

	protected Button _cancelButton;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Restore;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new SPException("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RESTORE");
		_backupButton.AccessKey = "R";
		AddClientIDReferences();
		InitXmlGrid();
		_cancelButton.Click += Cancel_Click;
		if (base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
		{
			_itemType.Items.Remove(_itemType.Items.FindByValue(5.ToString()));
		}
		LogUserEngagement("Restore");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_itemType);
		AddClientIDReference(_backupButton);
		AddClientIDReference(_cancelButton);
	}

	private void InitXmlGrid()
	{
		ArchivedProjectsDataSet archivedProjectsDataSet = base.PjContext.InProc.Archive.ElevatedReadArchivedProjectsList();
		BuildGroupingColumn(archivedProjectsDataSet);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_grid.GridStructure = GetGridStruct();
		}
		_grid.HeaderStyle.Height = new Unit(22);
		_grid.PagerStyle.Mode = PagerMode.NumericPages;
		_grid.AllowSorting = false;
		_grid.PagingMode = XmlGrid.XmlGridPagingMode.PageDropdown;
		_grid.PageSize = 200;
		_grid.DataSource = archivedProjectsDataSet;
		_grid.DataBind();
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Height = "400px";
		XmlGridTextColumn value = new XmlGridTextColumn("ProjName", PJUtility.GetLocalizedString("ADMIN_RESTORE_PROJECT_NAME"), "PROJ_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("ProjDescr", PJUtility.GetLocalizedString("ADMIN_RESTORE_VERSION_DESCRIPTION"), "PROJ_VERSION_DESCRIPTION", editable: false, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn("ProjVersionDate", PJUtility.GetLocalizedString("ADMIN_RESTORE_VERSION_DATE"), "PROJ_VERSION_DATE", editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = "PROJ_UID";
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.GroupDisplayColumn = "ProjName";
		xmlGridStructure.AddGroupColumn("GROUP_NAME", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	protected void RestoreButton_OnClick(object sender, EventArgs e)
	{
		RestoreItemSelect restoreItemSelect = (RestoreItemSelect)Enum.Parse(typeof(RestoreItemSelect), _itemType.Items[_itemType.SelectedIndex].Value);
		try
		{
			switch (restoreItemSelect)
			{
			case RestoreItemSelect.Projects:
			{
				ArchivedProjectsDataSet archivedProjectsDataSet = base.PjContext.InProc.Archive.ElevatedReadArchivedProjectsList();
				if (_grid.SelectedRowIDs.Length > 0)
				{
					Guid pROJ_UID = new Guid(_grid.SelectedRowIDs[0]);
					ArchivedProjectsDataSet.ProjectsRow projectsRow = archivedProjectsDataSet.Projects.FindByPROJ_UID(pROJ_UID);
					base.PjContext.InProc.Archive.ElevatedQueueRestoreProject(PSUtility.NewSequentialUid(), projectsRow.PROJ_VERSION_UID, projectsRow.PROJ_UID);
				}
				break;
			}
			case RestoreItemSelect.ERP:
				base.PjContext.InProc.Archive.ElevatedQueueRestoreResources(PSUtility.NewSequentialUid());
				break;
			case RestoreItemSelect.CustomFields:
				base.PjContext.InProc.Archive.ElevatedQueueRestoreCustomFields(PSUtility.NewSequentialUid());
				break;
			case RestoreItemSelect.EnterpriseGlobals:
				base.PjContext.InProc.Archive.ElevatedQueueRestoreGlobalProject(PSUtility.NewSequentialUid());
				break;
			case RestoreItemSelect.ViewDefinitions:
				base.PjContext.InProc.Archive.ElevatedQueueRestoreViews(PSUtility.NewSequentialUid());
				break;
			case RestoreItemSelect.CatGrpSettings:
				base.PjContext.InProc.Archive.ElevatedQueueRestoreCategories(PSUtility.NewSequentialUid());
				break;
			}
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
		}
		catch (SoapException e2)
		{
			AddPageError(new PSClientError(e2));
		}
	}

	private void Cancel_Click(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
	}

	private static void BuildGroupingColumn(ArchivedProjectsDataSet ds)
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		ds.Projects.Columns.Add("GROUP_NAME", typeof(string));
		foreach (ArchivedProjectsDataSet.ProjectsRow project in ds.Projects)
		{
			Guid pROJ_VERSION_UID = project.PROJ_VERSION_UID;
			if (dictionary.ContainsKey(pROJ_VERSION_UID))
			{
				project["GROUP_NAME"] = dictionary[pROJ_VERSION_UID];
				continue;
			}
			string value = (string)(project["GROUP_NAME"] = project.PROJ_NAME + " ('" + project.PROJ_VERSION_UID.ToString() + "')");
			dictionary.Add(pROJ_VERSION_UID, value);
		}
	}
}
