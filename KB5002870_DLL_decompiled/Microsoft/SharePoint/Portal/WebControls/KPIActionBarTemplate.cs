using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class KPIActionBarTemplate : ITemplate
{
	private KPIListWebPart kpiWebPart;

	private MenuTemplate toolBarNewKpiTemplate;

	private MenuTemplate toolBarActionsTemplate;

	private bool showOnlyProblems;

	private bool fullToolbar;

	public KPIActionBarTemplate(KPIListWebPart kpiWebPart, MenuTemplate toolBarNewKpiTemplate, MenuTemplate toolBarActionsTemplate, bool showOnlyProblems, bool fullToolbar)
	{
		this.kpiWebPart = kpiWebPart;
		this.toolBarNewKpiTemplate = toolBarNewKpiTemplate;
		this.toolBarActionsTemplate = toolBarActionsTemplate;
		this.fullToolbar = fullToolbar;
		this.showOnlyProblems = showOnlyProblems;
	}

	public void InstantiateIn(Control container)
	{
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		if (fullToolbar)
		{
			string text = SPHttpUtility.UrlPathEncode(kpiWebPart.KpiList.RootFolder.ServerRelativeUrl, false) + "/NewForm.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(KPIHelper.GetSourceUrl(((Control)(object)kpiWebPart).Page)) + "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(kpiWebPart.KpiList.RootFolder.Url) + "&ContentTypeId=";
			string value = text + "0x00A7470EADF4194e2e9ED1031B61DA088401";
			string value2 = text + "0x00A7470EADF4194e2e9ED1031B61DA088402";
			string value3 = text + "0x00A7470EADF4194e2e9ED1031B61DA088403";
			string value4 = text + "0x00A7470EADF4194e2e9ED1031B61DA088404";
			if (toolBarNewKpiTemplate != null)
			{
				Menu val = new Menu(StringResourceManager.GetString((LocStringId)5985));
				val.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "Kpi_New.gif");
				val.MenuFormat = (MenuFormat)2;
				val.Template = toolBarNewKpiTemplate;
				val.TokenNamesAndValues.Add("AddNewSharePointKpiPage", value2);
				val.TokenNamesAndValues.Add("AddNewExcelKpiPage", value3);
				val.TokenNamesAndValues.Add("AddNewAsKpiPage", value4);
				val.TokenNamesAndValues.Add("AddNewSimpleKpiPage", value);
				((Control)(object)val).ID = "AddNewKpiECB";
				((WebControl)(object)val).TabIndex = 0;
				container.Controls.Add((Control)(object)val);
			}
			Menu val2 = new Menu(StringResourceManager.GetString((LocStringId)5987));
			val2.MenuFormat = (MenuFormat)2;
			val2.Template = toolBarActionsTemplate;
			((Control)(object)val2).ID = "KpiListActions";
			((WebControl)(object)val2).TabIndex = 0;
			container.Controls.Add((Control)(object)val2);
		}
		ToolBarButton val3 = (ToolBarButton)((Control)(object)kpiWebPart).Page.LoadControl("/_controltemplates/ToolBarButton.ascx");
		string text2 = ((!showOnlyProblems) ? StringResourceManager.GetString((LocStringId)5990) : StringResourceManager.GetString((LocStringId)5991));
		string text3 = StringResourceManager.GetString((LocStringId)5991);
		string text4 = StringResourceManager.GetString((LocStringId)5990);
		val3.Text = text2;
		((Control)(object)val3).ID = "ShowOnlyProblemsButton";
		val3.NavigateUrl = "javascript:{}";
		val3.OnClientClick = "javascript:ShowOnlyProblems( this, '" + text3 + "','" + text4 + "');";
		val3.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "Kpi_ShowProblems.gif");
		val3.TabIndex = 0;
		container.Controls.Add((Control)(object)val3);
	}
}
