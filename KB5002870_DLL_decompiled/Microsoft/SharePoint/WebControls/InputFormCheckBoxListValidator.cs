using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InputFormCheckBoxListValidator : BaseValidator
{
	private static readonly string s_ValidatorDefinition = "\r\n               function CheckBoxListEvaluateIsValid(val) {\r\n                 if(event.type == 'change') return true;\r\n                 var id = val.getAttribute('controltovalidate');\r\n                 if(id == '' || id == null) return true;\r\n                 var list = document.getElementById(id).all;\r\n                 if (list == null)\r\n                 {\r\n                    return true;\r\n                 }\r\n                 var isValid=false;\r\n                 for(var i = 0; i < list.length; i++)\r\n                 {\r\n                   var item = list.item(i);\r\n                   if(item.tagName == 'INPUT' && item.type == 'checkbox' && (item.checked || item.disabled))\r\n                      isValid=true;\r\n                 }\r\n                   return isValid;\r\n               }\r\n";

	public InputFormCheckBoxListValidator()
	{
		InitializeWSSValidator.InitializeValidator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool ControlPropertiesValid()
	{
		if (!(FindControl(base.ControlToValidate) is InputFormCheckBoxList))
		{
			throw new NotSupportedException();
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		if (FindControl(base.ControlToValidate) is InputFormCheckBoxList inputFormCheckBoxList)
		{
			return inputFormCheckBoxList.SelectedItem != null;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.EnableClientScript)
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(InputFormCheckBoxListValidator), "__CheckBoxListValidator__", SPHttpUtility.NoEncode(s_ValidatorDefinition));
			base.Attributes.Add("evaluationfunction", "CheckBoxListEvaluateIsValid");
		}
	}
}
