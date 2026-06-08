using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PatchStatusPage : OperationsPage
{
	protected MenuTemplate MenuTemplateView;

	protected Menu MenuViewSelector;

	protected AdministrationDataSourceControl PatchStatusDS;

	protected GridView GvItems;

	protected Label LabelDontUpgrade;

	private bool NeedsInstall
	{
		get
		{
			if (!(PatchStatusDS.View is PatchStatusDataSourceView patchStatusDataSourceView))
			{
				return false;
			}
			return patchStatusDataSourceView.NeedsInstall;
		}
	}

	protected string CurrentView => SPRequestParameterUtility.GetValue<string>(base.Request, "View");

	protected override void Render(HtmlTextWriter writer)
	{
		LabelDontUpgrade.Visible = NeedsInstall;
		base.Render(writer);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		UpdateViewSelector();
		if (!string.IsNullOrEmpty(CurrentView))
		{
			GvItems.Columns[0].Visible = false;
		}
	}

	private void UpdateViewSelector()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		((Control)(object)MenuTemplateView).Controls.Clear();
		MenuItemTemplate val = new MenuItemTemplate();
		val.Text = AdminUtil.GetResource("patchstatus_farm");
		val.ClientOnClickScript = "NavigateToView('')";
		((Control)(object)MenuTemplateView).Controls.Add((Control)(object)val);
		Dictionary<string, SPServer> dictionary = default(Dictionary<string, SPServer>);
		List<string> list = default(List<string>);
		SPProductVersions.SortServersByName(SPFarm.Local, ref dictionary, ref list);
		foreach (string item in list)
		{
			val = new MenuItemTemplate();
			val.Text = item;
			val.ClientOnClickScript = "NavigateToView('" + SPHttpUtility.EcmaScriptStringLiteralEncode(item.ToUpperInvariant()) + "')";
			((Control)(object)MenuTemplateView).Controls.Add((Control)(object)val);
		}
		string text = CurrentView;
		if (string.IsNullOrEmpty(text))
		{
			text = AdminUtil.GetResource("patchstatus_farm");
		}
		MenuViewSelector.Text = text;
	}
}
