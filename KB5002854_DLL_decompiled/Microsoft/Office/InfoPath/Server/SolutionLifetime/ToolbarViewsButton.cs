using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class ToolbarViewsButton : ToolbarButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.view;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionView;

	protected override SQMDP SqmId => SQMDP.DATAID_IPFSCHROMENUMTOTALVIEWBUTTONS;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.Views;

	public virtual string RibbonControlId => RibbonDefinition.ViewsControlId;

	public virtual string RibbonGroupId => RibbonDefinition.ViewsGroupId;

	internal ToolbarViewsButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}

	internal override bool CanRender(Document document, XmlFormView xmlFormView)
	{
		int num = 0;
		IEnumerator<View> displayableViewsEnumerator = document.Solution.Views.GetDisplayableViewsEnumerator(alwaysIncludeDefaultView: true);
		while (displayableViewsEnumerator.MoveNext())
		{
			num++;
		}
		if (num > 1 && !ToolbarButton.IsListItemDisplayModeWebPart(document))
		{
			return base.CanRender(document, xmlFormView);
		}
		return false;
	}

	internal override string Render(Document document, string formID, string verticalPosition, int order, string tabIndexAttribute, string accessKeyAttribute)
	{
		string format = "<span class=\"ToolbarButton\"><span class=\"ToolbarViewDropdown\">{1}&nbsp;<select {2} title='{1}' id='{3}__toolbar_{0}_viewdropdown' onkeydown='Toolbar.ViewsOnKeyDown(\"{3}\", event);' onfocus=\"Toolbar.OnFocus('{3}', this);\" onblur=\"Toolbar.ViewsOnBlur('{3}', this);\" class=\"ToolbarViewDropdownSelect\" style='position:relative;top:-1px;vertical-align:middle;width:100px' onchange='Toolbar.HandleViewDropdown(\"{3}\", this);'>";
		string format2 = "</select></span></span>";
		string format3 = "<option value='{0}'{2}>{1}</option>";
		string name = document.CurrentView.Name;
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		string name2 = document.Solution.Views.DefaultView.Name;
		string value = "";
		IEnumerator<View> displayableViewsEnumerator = document.Solution.Views.GetDisplayableViewsEnumerator(alwaysIncludeDefaultView: true);
		while (displayableViewsEnumerator.MoveNext())
		{
			View current = displayableViewsEnumerator.Current;
			string text = "";
			if (current.Name == name)
			{
				text = " selected";
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, format3, SPHttpUtility.HtmlEncode(current.Name), SPHttpUtility.HtmlEncode(current.Caption), text, formID);
			if (current.Name == name2)
			{
				value = text2;
			}
			else
			{
				stringBuilder.Append(text2);
			}
			num++;
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		if (num > 1)
		{
			stringBuilder2.AppendFormat(format, verticalPosition, base.Caption, tabIndexAttribute, formID);
			stringBuilder2.Append(value);
			stringBuilder2.Append(stringBuilder.ToString());
			stringBuilder2.AppendFormat(format2, base.Caption);
		}
		return stringBuilder2.ToString();
	}
}
