using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class DelegatedPropertyEditor<WPType> : ComposedPropertyEditor<WPType> where WPType : WebPart
{
	private IComposedPropertyEditor<WPType> innerEditor;

	protected IComposedPropertyEditor<WPType> InnerEditor => innerEditor;

	public DelegatedPropertyEditor(IComposedPropertyEditor<WPType> innerEditor)
	{
		if (innerEditor == null)
		{
			throw new ArgumentException("innerEditor");
		}
		this.innerEditor = innerEditor;
	}

	protected override void ApplyChanges(WPType webPart)
	{
		innerEditor.ApplyChanges(webPart);
	}

	protected override void SyncChanges(WPType webPart)
	{
		innerEditor.SyncChanges(webPart);
	}

	protected override void CreateChildControls()
	{
		innerEditor.CreateChildControls();
	}

	protected override void OnInit()
	{
		innerEditor.OnInit();
	}

	protected override void OnLoad()
	{
		innerEditor.OnLoad();
	}

	protected override void OnPreRender()
	{
		innerEditor.OnPreRender();
	}

	protected override void SetHost(IComposedPropertyEditorHost<WPType> host)
	{
		base.SetHost(host);
		innerEditor.SetHost(host);
	}
}
