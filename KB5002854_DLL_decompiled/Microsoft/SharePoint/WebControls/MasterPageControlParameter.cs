using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("ControlID")]
public class MasterPageControlParameter : ControlParameter
{
	public MasterPageControlParameter()
	{
	}

	public MasterPageControlParameter(string name, string controlID)
		: base(name, controlID)
	{
	}

	public MasterPageControlParameter(string name, string controlID, string propertyName)
		: base(name, controlID, propertyName)
	{
	}

	public MasterPageControlParameter(string name, TypeCode type, string controlID, string propertyName)
		: base(name, type, controlID, propertyName)
	{
	}

	protected override object Evaluate(HttpContext context, Control control)
	{
		if (control == null)
		{
			return null;
		}
		string controlID = base.ControlID;
		string text = base.PropertyName;
		if (controlID.Length == 0)
		{
			throw new ArgumentException();
		}
		Control control2 = control.Page.Master.FindControl(controlID);
		if (control2 == null)
		{
			throw new InvalidOperationException();
		}
		ControlValuePropertyAttribute controlValuePropertyAttribute = (ControlValuePropertyAttribute)TypeDescriptor.GetAttributes(control2)[typeof(ControlValuePropertyAttribute)];
		if (text.Length == 0)
		{
			if (controlValuePropertyAttribute == null || string.IsNullOrEmpty(controlValuePropertyAttribute.Name))
			{
				throw new InvalidOperationException();
			}
			text = controlValuePropertyAttribute.Name;
		}
		object obj = DataBinder.Eval(control2, text);
		if (controlValuePropertyAttribute != null && string.Equals(controlValuePropertyAttribute.Name, text, StringComparison.OrdinalIgnoreCase) && controlValuePropertyAttribute.DefaultValue != null && controlValuePropertyAttribute.DefaultValue.Equals(obj))
		{
			return null;
		}
		return obj;
	}
}
