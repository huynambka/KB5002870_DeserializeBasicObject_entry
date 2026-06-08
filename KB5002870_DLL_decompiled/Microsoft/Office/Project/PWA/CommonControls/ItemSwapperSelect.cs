using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ItemSwapperSelect : HtmlSelect
{
	private const string DATA_TEXT_FIELD = "Text";

	private const string DATA_VALUE_FIELD = "Value";

	private const string DATA_FIXED_FIELD = "Fixed";

	private string _dataFixedField;

	public string DataFixedField
	{
		get
		{
			return _dataFixedField;
		}
		set
		{
			_dataFixedField = value;
		}
	}

	public ItemSwapperSelect()
		: this("Text", "Value", "Fixed")
	{
	}

	public ItemSwapperSelect(string dataTextField, string dataValueField, string dataFixedField)
	{
		DataTextField = dataTextField;
		DataValueField = dataValueField;
		DataFixedField = dataFixedField;
	}
}
