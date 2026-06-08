using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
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
public class WizardCustomizeChartPage : ChartAdminPageBase
{
	protected TreeView treeNavigation;

	protected WizardStepControl step1;

	protected WizardStepControl step2;

	protected WizardStepControl step3;

	protected Button buttonNext;

	protected Button buttonPrevious;

	protected Button buttonOK;

	protected Button buttonCancel;

	private List<WizardStepControl> stepList = new List<WizardStepControl>();

	private string processKey;

	private string chartWebPartUrl;

	private string chartWebPartID;

	private SPLimitedWebPartManager webPartCollection;

	private ChartWebPart chartWebPart;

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

	public string ProcessKey => processKey;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		stepList.Add(step1);
		stepList.Add(step2);
		stepList.Add(step3);
		treeNavigation.SelectedNodeChanged += treeNavigation_SelectedNodeChanged;
		buttonPrevious.Click += buttonPrevious_Click;
		buttonNext.Click += buttonNext_Click;
		buttonOK.Click += buttonOK_Click;
		buttonCancel.Click += buttonCancel_Click;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		LoadModel();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!((Page)(object)this).IsPostBack)
		{
			stepList[CurrentStep].LoadFromModel();
		}
		LoadUI();
	}

	protected override void preRenderCompleteHandler(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsCallback)
		{
			SaveInCurrentWorkingSet(processKey + "ChartWebPart", chartWebPart);
		}
		base.preRenderCompleteHandler(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		base.OnUnload(e);
	}

	private void LoadModel()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		if (!((Page)(object)this).IsPostBack)
		{
			chartWebPartID = ((Page)(object)this).Request["skey"].ToString();
			if (((Page)(object)this).Request["pkey"] == null)
			{
				processKey = Guid.NewGuid().ToString();
				chartWebPartUrl = ((Page)(object)this).Request.UrlReferrer.ToString();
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
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			SetDefaults();
		}
		else
		{
			chartWebPartUrl = ((Control)(object)this).ViewState["CWP-Url"].ToString();
			chartWebPartID = ((Control)(object)this).ViewState["CWP-StorageKey"].ToString();
			processKey = (string)((Control)(object)this).ViewState["CWP-ProcessKey"];
			chartWebPart = (ChartWebPart)FetchFromCurrentWorkingSet(processKey + "ChartWebPart");
		}
	}

	private void SetDefaults()
	{
		if (ChartWebPart.Chart.Titles.Count == 0)
		{
			ChartWebPart.Chart.Titles.Add("");
		}
		if (ChartWebPart.Chart.Legends.Count == 0)
		{
			ChartWebPart.Chart.Legends.Add("");
		}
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
			chartWebPart.IsCustomized = true;
			chartWebPart.DesignerTemplateId = this.chartWebPart.DesignerTemplateId;
			chartWebPart.DesignerChartTheme = this.chartWebPart.DesignerChartTheme;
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
			TreeNode treeNode = treeNavigation.FindNode(string.Format(CultureInfo.InvariantCulture, "{0}-0/{0}-{1}", new object[2]
			{
				CurrentStep + 1,
				CurrentSubStep + 1
			}));
			if (treeNode != null && treeNode.Parent != null)
			{
				treeNode.Parent.Expand();
				treeNode.Parent.Select();
			}
			buttonNext.Enabled = CurrentStep < stepList.Count - 1;
			buttonPrevious.Enabled = CurrentStep > 0;
		}
	}

	protected void treeNavigation_SelectedNodeChanged(object sender, EventArgs args)
	{
		string[] array = treeNavigation.SelectedNode.Value.Split('-');
		checked
		{
			int num = Convert.ToInt32(array[0], CultureInfo.InvariantCulture) - 1;
			int num2 = Convert.ToInt32(array[1], CultureInfo.InvariantCulture) - 1;
			if (num != CurrentStep)
			{
				stepList[CurrentStep].SaveToModel();
				CurrentStep = num;
				stepList[CurrentStep].LoadFromModel();
			}
			if (num2 > -1)
			{
				CurrentSubStep = num2;
			}
		}
	}

	protected void buttonPrevious_Click(object sender, EventArgs e)
	{
		checked
		{
			if (CurrentStep > 0)
			{
				stepList[CurrentStep].SaveToModel();
				CurrentStep--;
				stepList[CurrentStep].LoadFromModel();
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
				CurrentStep++;
				stepList[CurrentStep].LoadFromModel();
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
}
