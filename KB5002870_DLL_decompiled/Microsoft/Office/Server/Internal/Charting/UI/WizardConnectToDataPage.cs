using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Charting.Data;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardConnectToDataPage : ChartAdminPageBase, IDataBindingPage
{
	protected TreeView treeNavigation;

	protected Panel pnlSteps;

	protected WizardStepControl step1;

	protected WizardStepControl step2;

	protected WizardStepControl step3;

	protected WizardStepControl step4;

	protected Panel pnlProgress;

	protected Button buttonNext;

	protected Button buttonPrevious;

	protected Button buttonOK;

	protected Button buttonCancel;

	protected Literal litJScript;

	private List<WizardStepControl> stepList = new List<WizardStepControl>();

	private string processKey;

	private string chartWebPartUrl;

	private string chartWebPartID;

	private SPLimitedWebPartManager webPartCollection;

	private ChartWebPart chartWebPart;

	private ChartDataBinding chartDataBinding;

	internal bool chartAlreadyHasBindingInfoFlag;

	private bool progressMode;

	public int CurrentStep
	{
		get
		{
			if (((Control)(object)this).ViewState["CurrentStep"] == null)
			{
				return 0;
			}
			return Convert.ToInt32(((Control)(object)this).ViewState["CurrentStep"], CultureInfo.InvariantCulture);
		}
		set
		{
			((Control)(object)this).ViewState["CurrentStep"] = value;
		}
	}

	public int CurrentSubStep
	{
		get
		{
			return stepList[CurrentStep].CurrentSubStep;
		}
		set
		{
			stepList[CurrentStep].CurrentSubStep = value;
		}
	}

	public ChartWebPart ChartWebPart => chartWebPart;

	[CLSCompliant(false)]
	public SPLimitedWebPartManager WebPartCollection => webPartCollection;

	public string ChartWebPartUrl => chartWebPartUrl;

	public string ProcessKey => processKey;

	public string CustomSessionKey => base.CustomSessionStateKey;

	public ChartDataBinding ChartDataBinding
	{
		get
		{
			return chartDataBinding;
		}
		set
		{
			chartDataBinding = value;
			SaveInCurrentWorkingSet(ProcessKey + "ChartDataBinding", chartDataBinding);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		stepList.Add(step1);
		stepList.Add(step2);
		stepList.Add(step3);
		stepList.Add(step4);
		treeNavigation.SelectedNodeChanged += treeNavigation_SelectedNodeChanged;
		buttonPrevious.Click += buttonPrevious_Click;
		buttonNext.Click += buttonNext_Click;
		buttonOK.Click += buttonOK_Click;
		buttonCancel.Click += buttonCancel_Click;
		((WizardConnectToDataStep1)step1).ChartAlreadyHasChartBindingInfo += WizardConnectToDataPage_ChartAlreadyHasChartBindingInfo;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		LoadModel();
	}

	protected override void preRenderCompleteHandler(object sender, EventArgs e)
	{
		SaveInCurrentWorkingSet(ProcessKey + "ChartDataBinding", chartDataBinding);
		base.preRenderCompleteHandler(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		base.OnUnload(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!((Page)(object)this).IsPostBack && !((Page)(object)this).IsCallback)
		{
			stepList[CurrentStep].LoadFromModel();
		}
		LoadUI();
	}

	private void LoadModel()
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		if (!((Page)(object)this).IsPostBack)
		{
			chartWebPartID = ((Page)(object)this).Request["skey"].ToString();
			if (((Page)(object)this).Request["pkey"] == null)
			{
				processKey = Guid.NewGuid().ToString();
				chartWebPartUrl = ((Page)(object)this).Request.UrlReferrer.ToString();
				SaveInCurrentWorkingSet(processKey + "CWP_Url", ((Page)(object)this).Request.UrlReferrer.ToString());
			}
			else
			{
				processKey = ((Page)(object)this).Request["pkey"];
				chartWebPartUrl = (string)FetchFromCurrentWorkingSet(processKey + "CWP_Url");
			}
			((Control)(object)this).ViewState["CWP-Url"] = chartWebPartUrl;
			((Control)(object)this).ViewState["CWP-StorageKey"] = chartWebPartID.ToString();
			((Control)(object)this).ViewState["CWP-ProcessKey"] = processKey;
			SPSite val = new SPSite(chartWebPartUrl);
			try
			{
				SPWeb val2 = val.OpenWeb();
				webPartCollection = val2.GetLimitedWebPartManager(chartWebPartUrl, PersonalizationScope.Shared);
				chartWebPart = (ChartWebPart)webPartCollection.WebParts[chartWebPartID];
				SaveInCurrentWorkingSet(processKey + "ChartWebPart", chartWebPart);
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		chartWebPartUrl = ((Control)(object)this).ViewState["CWP-Url"].ToString();
		chartWebPartID = ((Control)(object)this).ViewState["CWP-StorageKey"].ToString();
		processKey = (string)((Control)(object)this).ViewState["CWP-ProcessKey"];
		chartWebPart = (ChartWebPart)FetchFromCurrentWorkingSet(processKey + "ChartWebPart");
		chartDataBinding = (ChartDataBinding)FetchFromCurrentWorkingSet(processKey + "ChartDataBinding");
	}

	private void SaveModel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = new SPSite(chartWebPartUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			webPartCollection = val2.GetLimitedWebPartManager(chartWebPartUrl, PersonalizationScope.Shared);
			ChartWebPart chartWebPart = (ChartWebPart)webPartCollection.WebParts[chartWebPartID];
			chartWebPart.Chart = this.chartWebPart.Chart;
			chartWebPart.RealTimeInterval = this.chartWebPart.RealTimeInterval;
			chartWebPart.AlignDataPointsByAxisLabel = this.chartWebPart.AlignDataPointsByAxisLabel;
			chartWebPart.DataBindings.Clear();
			chartWebPart.DataBindings.Add(ChartDataBinding);
			chartWebPart.ListUrl = "";
			chartWebPart.UpdateListUrlProperty(chartWebPart.DataBindings);
			chartWebPart.WorkBookUrl = "";
			chartWebPart.UpdateWorkBookUrlProperty(chartWebPart.DataBindings);
			webPartCollection.SaveChanges((WebPart)chartWebPart);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void LoadUI()
	{
		checked
		{
			for (int i = 0; i < stepList.Count; i++)
			{
				stepList[i].Visible = i == CurrentStep;
			}
			GetCurrentNavigationNode()?.Select();
			for (int j = CurrentStep + 1; j < 4; j++)
			{
				treeNavigation.Nodes[j].SelectAction = ((j != CurrentStep + 1) ? TreeNodeSelectAction.None : TreeNodeSelectAction.Select);
			}
			buttonNext.Enabled = CurrentStep < stepList.Count - 1;
			buttonPrevious.Enabled = CurrentStep > 0;
			buttonOK.Enabled = (ChartDataBinding != null && ChartDataBinding.SeriesBindings.Count > 0) || CurrentStep == stepList.Count - 1;
			pnlSteps.Attributes.Add("style", (!progressMode) ? "display:block;" : "display:none;");
			pnlProgress.Attributes.Add("style", (!progressMode) ? "display:none;" : "display:block;");
		}
	}

	private TreeNode GetCurrentNavigationNode()
	{
		return treeNavigation.FindNode(string.Format(CultureInfo.InvariantCulture, "{0}-0", new object[1] { checked(CurrentStep + 1) }));
	}

	private void treeNavigation_SelectedNodeChanged(object sender, EventArgs e)
	{
		string[] array = treeNavigation.SelectedNode.Value.Split('-');
		checked
		{
			int num = Convert.ToInt32(array[0], CultureInfo.InvariantCulture) - 1;
			int num2 = Convert.ToInt32(array[1], CultureInfo.InvariantCulture) - 1;
			if (num == CurrentStep)
			{
				return;
			}
			((Control)(object)this).Page.Validate();
			bool flag = num > CurrentStep;
			if (flag)
			{
				stepList[CurrentStep].SaveToModel();
			}
			if (((Control)(object)this).Page.IsValid || !flag)
			{
				CurrentStep = num;
				stepList[CurrentStep].LoadFromModel();
				if (num2 > -1)
				{
					CurrentSubStep = num2;
				}
				chartAlreadyHasBindingInfoFlag = chartAlreadyHasBindingInfoFlag && num == 3;
			}
		}
	}

	protected void buttonPrevious_Click(object sender, EventArgs e)
	{
		checked
		{
			if (CurrentStep > 0)
			{
				CurrentStep--;
				while (CurrentStep > 0 && GetCurrentNavigationNode().SelectAction == TreeNodeSelectAction.None)
				{
					CurrentStep--;
				}
				stepList[CurrentStep].LoadFromModel();
				chartAlreadyHasBindingInfoFlag = false;
			}
		}
	}

	protected void buttonNext_Click(object sender, EventArgs e)
	{
		checked
		{
			if (((Control)(object)this).Page.IsValid && CurrentStep < stepList.Count - 1)
			{
				stepList[CurrentStep].SaveToModel();
				if (((Control)(object)this).Page.IsValid)
				{
					CurrentStep++;
					stepList[CurrentStep].LoadFromModel();
				}
			}
		}
	}

	protected void buttonOK_Click(object sender, EventArgs e)
	{
		stepList[CurrentStep].SaveToModel();
		if (((Page)(object)this).IsValid)
		{
			SaveModel();
			((Page)(object)this).Response.Redirect(chartWebPartUrl);
		}
	}

	protected void buttonCancel_Click(object sender, EventArgs e)
	{
		LoadModel();
		((Page)(object)this).Response.Redirect(chartWebPartUrl);
	}

	private void WizardConnectToDataPage_ChartAlreadyHasChartBindingInfo(object sender, EventArgs e)
	{
		CurrentStep = 3;
		LoadUI();
		if (ChartDataBinding == null || ChartDataBinding.DataSource == null || ChartDataBinding.DataSource is DataSourceWebPartTable)
		{
			treeNavigation.Nodes[1].SelectAction = TreeNodeSelectAction.None;
			treeNavigation.Nodes[2].SelectAction = TreeNodeSelectAction.None;
		}
		chartAlreadyHasBindingInfoFlag = true;
		progressMode = true;
		litJScript.Text = "<script language='javascript'>setTimeout('__doPostBack();',100); </script>";
		stepList[CurrentStep].LoadFromModel();
	}
}
