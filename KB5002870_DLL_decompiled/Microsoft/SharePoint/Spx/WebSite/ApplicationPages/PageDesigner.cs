using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

internal class PageDesigner : WebFormsRootDesigner, IRootDesigner, IDesigner, IDisposable
{
	private ReferenceManager referenceManager;

	public override string DocumentUrl => null;

	public override bool IsLoading => false;

	public override bool IsDesignerViewLocked => false;

	public override WebFormsReferenceManager ReferenceManager => referenceManager;

	ViewTechnology[] IRootDesigner.SupportedTechnologies => new ViewTechnology[1] { ViewTechnology.Default };

	internal PageDesigner()
	{
	}

	public override void RemoveClientScriptFromDocument(string clientScriptId)
	{
	}

	public override string AddControlToDocument(Control newControl, Control referenceControl, ControlLocation location)
	{
		return null;
	}

	public override void RemoveControlFromDocument(Control control)
	{
	}

	public override void AddClientScriptToDocument(ClientScriptItem scriptItem)
	{
	}

	public override ClientScriptItemCollection GetClientScriptsInDocument()
	{
		return null;
	}

	object IRootDesigner.GetView(ViewTechnology technology)
	{
		return null;
	}

	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		((Page)Component).DesignerInitialize();
	}

	internal void InitializeInternal(ITypeResolutionService typeResolutionService)
	{
		referenceManager = new ReferenceManager(typeResolutionService);
	}

	protected override void GetControlViewAndTag(Control control, out IControlDesignerView view, out IControlDesignerTag tag)
	{
		tag = (IControlDesignerTag)(view = ElementDesigner.GetElementDesigner(control));
	}
}
