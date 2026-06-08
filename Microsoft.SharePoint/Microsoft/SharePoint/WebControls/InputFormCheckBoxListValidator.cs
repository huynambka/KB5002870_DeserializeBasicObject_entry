using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D54 RID: 3412
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormCheckBoxListValidator : BaseValidator
	{
		// Token: 0x06009285 RID: 37509 RVA: 0x003F0968 File Offset: 0x003EEB68
		public InputFormCheckBoxListValidator()
		{
			InitializeWSSValidator.InitializeValidator(this);
		}

		// Token: 0x06009286 RID: 37510 RVA: 0x003F0978 File Offset: 0x003EEB78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool ControlPropertiesValid()
		{
			if (!(this.FindControl(base.ControlToValidate) is InputFormCheckBoxList))
			{
				throw new NotSupportedException();
			}
			return true;
		}

		// Token: 0x06009287 RID: 37511 RVA: 0x003F09A4 File Offset: 0x003EEBA4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool EvaluateIsValid()
		{
			InputFormCheckBoxList inputFormCheckBoxList = this.FindControl(base.ControlToValidate) as InputFormCheckBoxList;
			return inputFormCheckBoxList == null || inputFormCheckBoxList.SelectedItem != null;
		}

		// Token: 0x06009288 RID: 37512 RVA: 0x003F09D4 File Offset: 0x003EEBD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.EnableClientScript)
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(InputFormCheckBoxListValidator), "__CheckBoxListValidator__", SPHttpUtility.NoEncode(InputFormCheckBoxListValidator.s_ValidatorDefinition));
				base.Attributes.Add("evaluationfunction", "CheckBoxListEvaluateIsValid");
			}
		}

		// Token: 0x04005183 RID: 20867
		private static readonly string s_ValidatorDefinition = "\r\n               function CheckBoxListEvaluateIsValid(val) {\r\n                 if(event.type == 'change') return true;\r\n                 var id = val.getAttribute('controltovalidate');\r\n                 if(id == '' || id == null) return true;\r\n                 var list = document.getElementById(id).all;\r\n                 if (list == null)\r\n                 {\r\n                    return true;\r\n                 }\r\n                 var isValid=false;\r\n                 for(var i = 0; i < list.length; i++)\r\n                 {\r\n                   var item = list.item(i);\r\n                   if(item.tagName == 'INPUT' && item.type == 'checkbox' && (item.checked || item.disabled))\r\n                      isValid=true;\r\n                 }\r\n                   return isValid;\r\n               }\r\n";
	}
}
