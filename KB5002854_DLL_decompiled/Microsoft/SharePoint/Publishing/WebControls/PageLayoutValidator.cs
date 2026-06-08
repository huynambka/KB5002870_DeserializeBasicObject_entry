using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageLayoutValidator : BaseValidator
{
	private PageLayoutCollection pageLayoutCollection;

	private SPFolder folder;

	private bool validIfExist = true;

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("true")]
	public bool ValidIfExists
	{
		get
		{
			return validIfExist;
		}
		set
		{
			validIfExist = value;
		}
	}

	internal PageLayoutCollection PageLayoutCollection
	{
		get
		{
			return pageLayoutCollection;
		}
		set
		{
			pageLayoutCollection = value;
		}
	}

	internal SPFolder Folder
	{
		get
		{
			return folder;
		}
		set
		{
			folder = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		string controlValidationValue = GetControlValidationValue(base.ControlToValidate);
		if (controlValidationValue == null)
		{
			return true;
		}
		bool flag = PageLayoutCollection.Contains(controlValidationValue, Folder);
		if (validIfExist)
		{
			return flag;
		}
		return !flag;
	}
}
