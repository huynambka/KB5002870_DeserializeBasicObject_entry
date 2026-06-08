using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ValidatorAggregator : PlaceHolder
{
	[Category("Behavior")]
	[DefaultValue("")]
	[IDReferenceProperty]
	[Themeable(false)]
	[TypeConverter(typeof(ValidatedControlConverter))]
	public string ControlToValidate
	{
		get
		{
			object obj = ViewState["ControlToValidate"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ControlToValidate"] = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(ValidatorDisplay.Static)]
	[Themeable(false)]
	public ValidatorDisplay Display
	{
		get
		{
			object obj = ViewState["Display"];
			if (obj != null)
			{
				return (ValidatorDisplay)obj;
			}
			return ValidatorDisplay.Static;
		}
		set
		{
			if (value < ValidatorDisplay.None || value > ValidatorDisplay.Dynamic)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			ViewState["Display"] = value;
		}
	}

	internal ValidatorAggregator()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		DataBind();
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void DataBind()
	{
		base.DataBind();
	}

	protected void AddChildValidator(BaseValidator validator)
	{
		validator.ControlToValidate = ControlToValidate;
		validator.Display = Display;
		Controls.Add(validator);
	}
}
