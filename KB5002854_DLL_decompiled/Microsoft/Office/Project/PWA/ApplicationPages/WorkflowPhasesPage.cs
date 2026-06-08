using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WorkflowPhasesPage : PJWebPage
{
	protected JSGrid phasesGrid;

	protected Toolbar idToolbar;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idPhaseUID;

	protected HtmlInputHidden idError;

	protected DataTable gridDataTable;

	protected ToolbarButton btnNewPhase;

	protected ToolbarButton btnDeletePhases;

	private IDictionary<string, object> _initProperties;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.WorkflowPhases;
		}
	}

	public IDictionary<string, object> InitProperties
	{
		get
		{
			if (_initProperties == null)
			{
				_initProperties = new Dictionary<string, object>();
				_initProperties["PWASitePath"] = "";
				_initProperties["WebServiceName"] = "PWA.ASMX";
				_initProperties["ServerInReadOnlyMode"] = base.PjContext != null && base.PjContext.IsReadOnly;
			}
			return _initProperties;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		idToolbar.PjContext = base.PjContext;
		btnNewPhase.Toolbar = idToolbar;
		btnDeletePhases.Toolbar = idToolbar;
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_WORKFLOWPHASES");
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack && idOperation.Value == "DeletePhase" && DeletePhase())
		{
			base.PjContext.RedirectPWAPage("Admin/WorkflowPhases.aspx");
		}
		AddAccessKey();
		AddImages();
		PrepareDataSet();
		InitGrid();
		LogUserEngagement("WorkflowPhases");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idOperation);
		AddClientIDReference(idPhaseUID);
		AddClientIDReference(idError);
		AddClientIDReference((Control)(object)phasesGrid);
	}

	public void AddAccessKey()
	{
		btnNewPhase.AccessKey = "N";
		btnDeletePhases.AccessKey = "D";
	}

	public void AddImages()
	{
		btnNewPhase.Image = PJUtility.PWAImagePath("newitem.gif");
		btnDeletePhases.Image = PJUtility.PWAImagePath("delete.gif");
	}

	protected void PrepareDataSet()
	{
		WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadWorkflowPhaseList();
		gridDataTable = new DataTable();
		gridDataTable.Locale = CultureInfo.InvariantCulture;
		gridDataTable.Columns.Add(new DataColumn("UID", typeof(Guid)));
		gridDataTable.Columns.Add(new DataColumn("NAME", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("DESCRIPTION", typeof(string)));
		gridDataTable.Columns["NAME"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASES_PAGE_GRID_WORKFLOW_PHASES_COLUMN_TITLE");
		gridDataTable.Columns["DESCRIPTION"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASES_PAGE_GRID_DESCRIPTION_COLUMN_TITLE");
		foreach (WorkflowDataSet.WorkflowPhaseRow row in workflowDataSet.WorkflowPhase.Rows)
		{
			gridDataTable.Rows.Add(row.PHASE_UID, row.PHASE_NAME, row.IsPHASE_DESCRIPTIONNull() ? string.Empty : row.PHASE_DESCRIPTION);
		}
	}

	private void InitGrid()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		phasesGrid.JSControllerClassName = "PJ.JSPhasesGrid";
		WorkflowPhasesGridFields workflowPhasesGridFields = new WorkflowPhasesGridFields();
		GridSerializer gridDataSerializer = new GridSerializer((SerializeMode)0, gridDataTable, "UID", new FieldOrderCollection((IEnumerable<string>)new string[1] { "NAME" }), (IEnumerable<GridField>)workflowPhasesGridFields.GetGridFields(base.PjContext, gridDataTable), (IEnumerable<GridColumn>)workflowPhasesGridFields.GetGridColumns(gridDataTable));
		phasesGrid.GridDataSerializer = gridDataSerializer;
		phasesGrid.JsInitObject = InitProperties;
	}

	protected bool DeletePhase()
	{
		return base.PjContext.TryPSITag(0u, ((object)this).GetType().Name, delegate(PSI psi)
		{
			string[] array = idPhaseUID.Value.Split(',');
			Guid[] array2 = new Guid[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array2[i];
				reference = new Guid(array[i]);
			}
			psi.WorkflowWebService.DeleteWorkflowPhases(array2);
			return true;
		}, delegate(PSI psi, PSClientError errors)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASES_ERROR_TITLE"));
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					switch (allErrors[i].ErrId)
					{
					case PSErrorID.GeneralItemDoesNotExist:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASES_ERROR_WORKFLOW_PHASE_DOES_NOT_EXIST"));
						break;
					case PSErrorID.WorkflowPhasesCannotDeletePhase:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASES_ERROR_WORKFLOW_PHASE_CANNOT_DELETE"));
						break;
					case PSErrorID.WorkflowPhaseHasStages:
						AddPageError(string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASES_ERROR_WORKFLOW_PHASE_HAS_STAGES"), new object[1] { allErrors[i].ErrorAttributes[0] }));
						break;
					default:
						AddPageError(PJUtility.GetLocalizedString("SHARED_UNKNOWN_ERROR"));
						break;
					}
				}
			}
		}, () => false);
	}
}
