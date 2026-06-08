using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class ComposedPropertyEditor<WPType> : IComposedPropertyEditor<WPType> where WPType : WebPart
{
	private IComposedPropertyEditorHost<WPType> host;

	protected IComposedPropertyEditorHost<WPType> Host => host;

	protected abstract void ApplyChanges(WPType webPart);

	protected abstract void SyncChanges(WPType webPart);

	protected virtual void CreateChildControls()
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnLoad()
	{
	}

	protected virtual void OnPreRender()
	{
	}

	protected virtual void SetHost(IComposedPropertyEditorHost<WPType> host)
	{
		this.host = host;
	}

	void IComposedPropertyEditor<WPType>.ApplyChanges(WPType webPart)
	{
		ApplyChanges(webPart);
	}

	void IComposedPropertyEditor<WPType>.SyncChanges(WPType webPart)
	{
		SyncChanges(webPart);
	}

	void IComposedPropertyEditor<WPType>.CreateChildControls()
	{
		CreateChildControls();
	}

	void IComposedPropertyEditor<WPType>.OnInit()
	{
		OnInit();
	}

	void IComposedPropertyEditor<WPType>.OnLoad()
	{
		OnLoad();
	}

	void IComposedPropertyEditor<WPType>.OnPreRender()
	{
		OnPreRender();
	}

	void IComposedPropertyEditor<WPType>.SetHost(IComposedPropertyEditorHost<WPType> host)
	{
		SetHost(host);
	}
}
