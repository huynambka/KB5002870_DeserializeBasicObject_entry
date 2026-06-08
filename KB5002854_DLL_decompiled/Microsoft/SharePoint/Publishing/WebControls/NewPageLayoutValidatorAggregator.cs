using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class NewPageLayoutValidatorAggregator : ValidatorAggregator
{
	private SPFolder folder;

	private PageLayoutCollection pageLayoutCollection;

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public PageLayoutCollection PageLayoutCollection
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

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public SPFolder Folder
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
	protected override void CreateChildControls()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Controls.Clear();
		InputFormRequiredFieldValidator val = new InputFormRequiredFieldValidator();
		((Control)(object)val).ID = "InputFormRequiredFieldValidator";
		AddChildValidator((BaseValidator)(object)val);
		UrlNameValidator val2 = new UrlNameValidator();
		((Control)(object)val2).ID = "UrlNameValidator";
		AddChildValidator((BaseValidator)(object)val2);
		PageLayoutValidator pageLayoutValidator = new PageLayoutValidator();
		pageLayoutValidator.ID = "LayoutValidator";
		pageLayoutValidator.PageLayoutCollection = PageLayoutCollection;
		pageLayoutValidator.Folder = Folder;
		pageLayoutValidator.ValidIfExists = false;
		pageLayoutValidator.ErrorMessage = Resources.GetString("ErrorLayoutFileAlreadyExists");
		AddChildValidator(pageLayoutValidator);
	}
}
