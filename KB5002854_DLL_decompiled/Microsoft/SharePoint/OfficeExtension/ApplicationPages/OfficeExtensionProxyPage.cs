using System;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.OfficeExtension.ApplicationPages;

public class OfficeExtensionProxyPage : LayoutsPageBase
{
	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4096;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		string value = "<script type=\"text/javascript\">";
		string value2 = "</script>";
		string format = "var spOriginAllowList = {0};";
		string value3 = "OSF.CorporateCatalogProvider.initialize();";
		string[] obj = SPWOPIHostUtility.AggregateWopiOrigins().ToArray();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string arg = javaScriptSerializer.Serialize(obj);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		stringBuilder.AppendFormat(format, arg);
		stringBuilder.Append(value3);
		stringBuilder.Append(value2);
		((Control)(object)this).Page.Header.Controls.Add(new LiteralControl(stringBuilder.ToString()));
	}
}
