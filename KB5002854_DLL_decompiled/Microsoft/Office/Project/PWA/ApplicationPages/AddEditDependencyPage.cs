using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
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
public class AddEditDependencyPage : PJWebPage
{
	protected Guid dependencyUid;

	protected Guid mainProjectUid;

	protected bool bEditMode;

	protected string dependencyName;

	protected string dependencyDescription;

	protected string dependencyProjectUids;

	protected bool DisplayMiddleSection;

	protected int dependencyType;

	protected int entityType;

	protected string PAGE_TITLE_LBL;

	protected string S3_LBL;

	protected string S3_DESC;

	protected ItemSwapper itemSwapperProjects;

	protected HtmlTextArea idDescription;

	protected TextBox idName;

	protected DropDownList idProjects;

	protected InputFormSection idFormSection1;

	protected InputFormSection idFormSection2;

	protected InputFormSection idFormSection3;

	protected Literal S3_DESC_CTL;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idXmlDependency;

	protected HtmlInputHidden idXmlDependencyDetails;

	protected OptimizerDependencyDataSet dsDependencies;

	protected ProjectDataSet dsProjects;

	protected AnalysisDataSet dsAnalysisProjects;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddEditDependency;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYDEPENDENCY");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_AddModifyDependency_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_AddModifyDependency_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
		AddClientIDReferences();
		ProcessParameters();
		if (bEditMode)
		{
			dsDependencies = base.PjContext.PSI.PortfolioAnalysesWebService.ReadDependency(dependencyUid);
			dependencyType = ((dsDependencies != null && dsDependencies.OptimizerDependencies.Count > 0) ? dsDependencies.OptimizerDependencies[0].DEPENDENCY_TYPE : (-1));
			dsDependencies.EnforceConstraints = false;
		}
		else
		{
			dsDependencies = new OptimizerDependencyDataSet();
		}
		dsProjects = base.PjContext.PSI.PWAWebService.ProjectReadProjectSet(DataStoreEnum.PublishedStore);
		dsProjects.EnforceConstraints = false;
		CheckForLoadErrors(dsProjects.Project);
		InitControls();
		FillControls();
		LogUserEngagement("AddModifyDependency");
	}

	private void CheckForLoadErrors(DataTable projects)
	{
		for (int i = 0; i < projects.Rows.Count; i++)
		{
			if (projects.Rows[i]["PROJ_NAME"] == null || projects.Rows[i]["PROJ_NAME"].ToString().Length == 0)
			{
				idError.Value = 29502.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	protected void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idName);
		AddClientIDReference(idDescription);
		AddClientIDReference((Control)(object)idFormSection1);
		AddClientIDReference((Control)(object)idFormSection2);
		AddClientIDReference((Control)(object)idFormSection3);
		AddClientIDReference(S3_DESC_CTL);
	}

	private void ProcessParameters()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string qS = GetQS("dependencyUid");
			if (qS.Length == 0)
			{
				dependencyUid = Guid.Empty;
				bEditMode = false;
			}
			else
			{
				dependencyUid = new Guid(qS);
				bEditMode = true;
			}
			if (!bEditMode)
			{
				int qSNumber = GetQSNumber("dependencyType");
				if (qSNumber == -1)
				{
					throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
				}
				dependencyType = qSNumber;
			}
			if (!Enum.IsDefined(typeof(Optimizer.DependencyTypes), dependencyType))
			{
				throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
	}

	private void InitControls()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text = string.Empty;
			switch (dependencyType)
			{
			case 0:
				text = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_EXCLUSION");
				S3_LBL = PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_S3_EXC");
				S3_DESC = PJUtility.GetLocalizedString("OPTIMIZER_ADDDEP_HINT_5");
				break;
			case 1:
				text = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_INCLUSION");
				S3_LBL = PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_S3_INC");
				S3_DESC = PJUtility.GetLocalizedString("OPTIMIZER_ADDDEP_HINT_4");
				break;
			case 2:
				text = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_DEPENDENCY");
				S3_LBL = PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_S3");
				S3_DESC = PJUtility.GetLocalizedString("OPTIMIZER_ADDDEP_HINT_3");
				break;
			case 7:
				text = PJUtility.GetLocalizedString("OPTIMIZER_ALTDEP_PAGE_BTN_ADD_FS");
				S3_LBL = PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_S4");
				S3_DESC = PJUtility.GetLocalizedString("OPTIMIZER_ADDDEP_HINT_6");
				break;
			}
			PAGE_TITLE_LBL = string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_PAGE_TITLE"), new object[2]
			{
				bEditMode ? PJUtility.GetLocalizedString("OPTIMIZER_EDIT_DEP_PAGE_TITLE") : PJUtility.GetLocalizedString("OPTIMIZER_ADD_DEP_PAGE_TITLE"),
				text
			});
			((Control)(object)this).DataBind();
			itemSwapperProjects.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_S3_ALPHA_PROJ_LIST"));
			itemSwapperProjects.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_ADDEDIT_DEP_S3_BETA_PROJ_LIST"));
			idFormSection3.Title = S3_LBL;
			S3_DESC_CTL.Text = SPHttpUtility.HtmlEncode(S3_DESC);
			DisplayMiddleSection = dependencyType == 2 || dependencyType == 7;
		}
	}

	private void FillControls()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (dsProjects.Project.Count == 0)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		Guid guid = Guid.Empty;
		DataTable project = dsProjects.Project;
		OptimizerDependencyDataSet.OptimizerDependencyDetailsDataTable optimizerDependencyDetailsDataTable = dsDependencies.OptimizerDependencyDetails.Copy() as OptimizerDependencyDataSet.OptimizerDependencyDetailsDataTable;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (bEditMode && !Guid.Empty.Equals(dependencyUid))
		{
			if (dsDependencies.OptimizerDependencies.Count != 1)
			{
				throw new SPException(PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_GENERAL_ITEM_DOES_NOT_EXISTS"));
			}
			OptimizerDependencyDataSet.OptimizerDependenciesRow optimizerDependenciesRow = dsDependencies.OptimizerDependencies[0];
			idDescription.Value = (optimizerDependenciesRow.IsDEPENDENCY_DESCRIPTIONNull() ? string.Empty : optimizerDependenciesRow.DEPENDENCY_DESCRIPTION);
			idName.Text = optimizerDependenciesRow.DEPENDENCY_NAME;
		}
		if (bEditMode && (dependencyType == 2 || dependencyType == 7) && bEditMode)
		{
			foreach (OptimizerDependencyDataSet.OptimizerDependencyDetailsRow row in dsDependencies.OptimizerDependencyDetails.Rows)
			{
				if (row.POSITION == 0)
				{
					guid = row.PROJ_UID;
					break;
				}
			}
		}
		idProjects.DataSource = dsProjects.Project;
		idProjects.DataTextField = "PROJ_NAME";
		idProjects.DataValueField = "PROJ_UID";
		idProjects.DataBind();
		if (dependencyType == 2 || dependencyType == 7)
		{
			if (guid == Guid.Empty)
			{
				idProjects.Items.Insert(0, string.Empty);
			}
			else if (bEditMode)
			{
				idProjects.SelectedValue = guid.ToString();
				idProjects.Enabled = false;
				DataRow dataRow = dsProjects.Project.FindByPROJ_UID(guid);
				if (dataRow == null)
				{
					throw new ProjectServerUnauthorizedAccessException();
				}
				project.Rows.Remove(dataRow);
				OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow2 = optimizerDependencyDetailsDataTable.FindByDEPENDENCY_UIDPROJ_UID(dependencyUid, guid);
				if (optimizerDependencyDetailsRow2 != null)
				{
					optimizerDependencyDetailsDataTable.Rows.Remove(optimizerDependencyDetailsRow2);
				}
			}
		}
		itemSwapperProjects.AlphaSelect.DataSource = project;
		itemSwapperProjects.AlphaSelect.DataTextField = "PROJ_NAME";
		itemSwapperProjects.AlphaSelect.DataValueField = "PROJ_UID";
		foreach (OptimizerDependencyDataSet.OptimizerDependencyDetailsRow row2 in optimizerDependencyDetailsDataTable.Rows)
		{
			if (guid != row2.PROJ_UID)
			{
				DataRow dataRow2 = dsProjects.Project.FindByPROJ_UID(row2.PROJ_UID);
				if (dataRow2 == null)
				{
					throw new ProjectServerUnauthorizedAccessException();
				}
				project.Rows.Remove(dataRow2);
			}
		}
		itemSwapperProjects.BetaSelect.DataSource = optimizerDependencyDetailsDataTable;
		itemSwapperProjects.BetaSelect.DataTextField = "PROJ_NAME";
		itemSwapperProjects.BetaSelect.DataValueField = "PROJ_UID";
		idXmlDependency.Value = GetDependencyXml();
		idXmlDependencyDetails.Value = GetDependencyDetailsXml();
	}

	private string GetDependencyXml()
	{
		if (!bEditMode)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		dsDependencies.OptimizerDependencies.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private string GetDependencyDetailsXml()
	{
		if (!bEditMode)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		dsDependencies.OptimizerDependencyDetails.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected override string ProcessCallback(string arg)
	{
		return new AddEditDependency().ProcessCallBack(arg);
	}
}
