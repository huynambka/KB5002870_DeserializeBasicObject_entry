using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(HierarchicalDesigner))]
[Obsolete("Use of this control is not recommended - use the Variations Client Side OM instead", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VariationsLabelEcbMenu : HierarchicalDataBoundControl
{
	private const string MenuId = "VariationFlagControlMenu";

	private const string MenuTemplateId = "VariationFlagControlMenuTemplate";

	private Menu dropdownMenu;

	private MenuTemplate menuTemplate;

	private PublishingWeb currentArea;

	private bool cbmode;

	private string displayText;

	private ArrayList menuitems;

	private MenuFormat menufmt = (MenuFormat)2;

	private string hovercellactive;

	private string hovercellinactive;

	public bool IsCallbackMode
	{
		get
		{
			return cbmode;
		}
		set
		{
			cbmode = value;
		}
	}

	public string DisplayText
	{
		get
		{
			return displayText;
		}
		set
		{
			displayText = value;
		}
	}

	public MenuFormat MenuFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return menufmt;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			menufmt = value;
		}
	}

	public string HoverCellActiveCssClass
	{
		get
		{
			if (!string.IsNullOrEmpty(hovercellactive))
			{
				return hovercellactive;
			}
			return "ms-menubuttonactivehover";
		}
		set
		{
			hovercellactive = value;
		}
	}

	public string HoverCellInActiveCssClass
	{
		get
		{
			if (!string.IsNullOrEmpty(hovercellinactive))
			{
				return hovercellinactive;
			}
			return "ms-menubuttoninactivehover";
		}
		set
		{
			hovercellinactive = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PerformDataBinding()
	{
		base.PerformDataBinding();
		if (!IsCallbackMode)
		{
			PopulateDataSource();
		}
		dropdownMenu.InitializeControlIds(NamingContainer);
	}

	private void PopulateDataSource()
	{
		if (!base.IsBoundUsingDataSourceID && DataSource == null)
		{
			return;
		}
		VariationHierarchicalDataSourceView variationHierarchicalDataSourceView = (VariationHierarchicalDataSourceView)GetData("DefaultView");
		if (variationHierarchicalDataSourceView != null)
		{
			IHierarchicalEnumerable hierarchicalEnumerable = variationHierarchicalDataSourceView.Select();
			int num = 0;
			foreach (object item in hierarchicalEnumerable)
			{
				IHierarchyData hierarchyData = hierarchicalEnumerable.GetHierarchyData(item);
				VariationLinkNode variationLinkNode = (VariationLinkNode)hierarchyData.Item;
				menuitems.Add(variationLinkNode);
				num = checked(num + 1);
				ULS.SendTraceTag(943289708u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "VariationsLabelEcbMenu.PerformDataBinding - added '{0}' to menuitems collection.", variationLinkNode.DisplayText);
			}
			if (num == 0)
			{
				dropdownMenu.Text = Resources.GetString("VariationNoPeers");
			}
			else
			{
				dropdownMenu.Text = currentArea.EvaluateLabelBasedOnLocation().DisplayName;
			}
			ULS.SendTraceTag(946759735u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "VariationsLabelEcbMenu.PopulateDataSource - number of items={0}", num);
		}
		else
		{
			ULS.SendTraceTag(946759736u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "VariationsLabelEcbMenu.PopulateDataSource - Missing data sourceview.");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Visible = true;
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		currentArea = PublishingWeb.GetPublishingWeb(web);
		if (currentArea != null)
		{
			DataBind();
		}
		VariationLabel variationLabel = currentArea.EvaluateLabelBasedOnLocation();
		if (variationLabel != null)
		{
			dropdownMenu.Text = variationLabel.DisplayName;
		}
		else
		{
			Visible = false;
		}
	}

	private void CallbackMenuGenerationHandler(object sender, CallbackMenuGenerationEventArgs arguments)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		PopulateDataSource();
		foreach (VariationLinkNode menuitem in menuitems)
		{
			MenuItemTemplate val = new MenuItemTemplate(menuitem.DisplayText);
			val.ClientOnClickNavigateUrl = menuitem.NavigateUrl;
			((Control)(object)arguments.CallbackTemplate).Controls.Add((Control)(object)val);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		base.CreateChildControls();
		if (Visible)
		{
			menuitems = new ArrayList();
			menuTemplate = new MenuTemplate();
			((Control)(object)menuTemplate).ID = ID + "VariationFlagControlMenuTemplate";
			Controls.Add((Control)(object)menuTemplate);
			dropdownMenu = new Menu();
			((Control)(object)dropdownMenu).ID = ID + "VariationFlagControlMenu";
			dropdownMenu.Template = menuTemplate;
			dropdownMenu.MenuFormat = MenuFormat;
			dropdownMenu.Text = DisplayText;
			dropdownMenu.HoverCellActiveCssClass = HoverCellActiveCssClass;
			dropdownMenu.HoverCellInActiveCssClass = HoverCellInActiveCssClass;
			Controls.Add((Control)(object)dropdownMenu);
			if (IsCallbackMode)
			{
				dropdownMenu.CallbackMenuGeneration += CallbackMenuGenerationHandler;
			}
			base.ChildControlsCreated = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBinding(EventArgs e)
	{
		base.OnDataBinding(e);
		ULS.SendTraceTag(947549296u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "VariationsLabelEcbMenu.OnDataBinding - executing.");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBound(EventArgs e)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		base.OnDataBound(e);
		ULS.SendTraceTag(943289709u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "VariationsLabelEcbMenu.OnDataBound - executing.");
		Visible = false;
		if (!IsCallbackMode && (menuitems == null || menuitems.Count == 0))
		{
			return;
		}
		Visible = true;
		if (IsCallbackMode)
		{
			return;
		}
		foreach (VariationLinkNode menuitem in menuitems)
		{
			MenuItemTemplate val = new MenuItemTemplate(menuitem.DisplayText);
			val.ClientOnClickNavigateUrl = menuitem.NavigateUrl;
			((Control)(object)menuTemplate).Controls.Add((Control)(object)val);
			ULS.SendTraceTag(943289710u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "VariationsLabelEcbMenu.OnDataBound - added '{0}' to menu.", menuitem.DisplayText);
		}
		dropdownMenu.InitializeControlIds(NamingContainer);
	}
}
