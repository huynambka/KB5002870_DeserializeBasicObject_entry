using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FileExtensionValidator : BaseValidator
{
	private string fileExtension = string.Empty;

	private bool fireIfSecondary = true;

	public string FileExtension
	{
		get
		{
			return fileExtension;
		}
		set
		{
			fileExtension = value;
		}
	}

	public bool FireIfSecondary
	{
		get
		{
			return fireIfSecondary;
		}
		set
		{
			fireIfSecondary = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		if (!FireIfSecondary && !Page.IsValid)
		{
			return true;
		}
		return GetControlValidationValue(base.ControlToValidate)?.EndsWith(FileExtension, StringComparison.OrdinalIgnoreCase) ?? true;
	}
}
