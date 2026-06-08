using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal interface IComposedPropertyEditorHost<WPType> where WPType : WebPart
{
	WPType AssociatedWebPart { get; }

	string ClientID { get; }

	ControlCollection Controls { get; }

	Page Page { get; }

	StateBag ViewState { get; }

	WebPartManager WebPartManager { get; }

	CustomPropertyEditorControlBase.RequiredFieldValidator CreateRequiredFieldValidator(Control controlToValidate);

	CustomPropertyEditorControlBase.CustomValidator CreateCustomValidator();

	Control CreateRequiredValueMarkerLabel();

	void EnsureChildControls();
}
