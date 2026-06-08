using System.Data;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Library;

public static class ViewsUtility
{
	internal static string GetXmlForRibbon(DataSet viewReportsDataSet, ViewConstants.ViewType viewType)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("\r\n         <Menu Id=\"Ribbon.Tabs.{0}Tab.View.drpViews.mnuViews\">\r\n            <MenuSection Id=\"Ribbon.Tabs.{0}Tab.View.drpViews.mnuViews.mnuView\" MaxHeight=\"400px\" Scrollable=\"true\">\r\n               <Controls Id=\"Ribbon.Tabs.{0}Tab.View.drpViews.mnuViews.mnuView.Controls\">", viewType.ToString());
		if (viewReportsDataSet != null && viewReportsDataSet.Tables != null && viewReportsDataSet.Tables.Count > 0)
		{
			foreach (DataRow row in viewReportsDataSet.Tables[0].Rows)
			{
				stringBuilder.AppendFormat("\r\n                  <Button Id=\"Ribbon.Tabs.{0}Tab.View.drpViews.{1}\" Alt=\"{2}\" MenuItemId=\"MenuItem.{1}\" Command=\"ViewChange\" LabelText=\"{2}\" TemplateAlias=\"c1Option\" CommandType=\"OptionSelection\"/>", viewType.ToString(), row["WVIEW_UID"], SPHttpUtility.HtmlEncode(row["WVIEW_NAME"].ToString()));
			}
		}
		stringBuilder.Append("\r\n               </Controls>\r\n            </MenuSection>\r\n         </Menu>");
		return stringBuilder.ToString();
	}
}
