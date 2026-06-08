using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal interface IComposedPropertyEditor<WPType> where WPType : WebPart
{
	void ApplyChanges(WPType webPart);

	void SyncChanges(WPType webPart);

	void CreateChildControls();

	void OnInit();

	void OnLoad();

	void OnPreRender();

	void SetHost(IComposedPropertyEditorHost<WPType> host);
}
