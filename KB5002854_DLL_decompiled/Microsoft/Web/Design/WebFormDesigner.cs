using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[ToolboxItemFilter("System.Web.UI")]
public class WebFormDesigner : WebFormsRootDesigner, IRootDesigner, IDesigner, IDisposable
{
	protected ISite _site;

	protected IDesignerHost _designerHost;

	private IWebDocument _document;

	private DocumentDesigner _documentDesigner;

	public int UniqueID => _document.GetUniqueID();

	public override string DocumentUrl => _document.GetAppRelativeUrl();

	public string DocumentContextUrl => _document.GetContextRelativeUrl();

	public bool IsGhosted => _document.IsGhostedPage();

	public override bool IsLoading => _documentDesigner.IsLoading;

	public override bool IsDesignerViewLocked => false;

	public override WebFormsReferenceManager ReferenceManager => _documentDesigner.TheReferenceManager;

	ViewTechnology[] IRootDesigner.SupportedTechnologies => new ViewTechnology[1] { ViewTechnology.Default };

	internal WebFormDesigner()
	{
	}

	internal void InitializeInternal(DocumentDesigner documentDesigner, IWebDocument document)
	{
		_documentDesigner = documentDesigner;
		_document = document;
	}

	internal void OnLoadComplete()
	{
		base.OnLoadComplete(EventArgs.Empty);
	}

	protected virtual void InitializeRootComponent()
	{
		DummySite dummySite = null;
		Page page;
		if (Component is Page)
		{
			page = (Page)Component;
		}
		else
		{
			page = new Page();
			dummySite = (DummySite)(page.Site = new DummySite(_designerHost, page));
		}
		page.DesignerInitialize();
		if (dummySite != null)
		{
			UserControl userControl = (UserControl)Component;
			page.Controls.Add(userControl);
			userControl.DesignerInitialize();
		}
	}

	internal virtual void OnControlCreated(Control control)
	{
	}

	public override string AddControlToDocument(Control newControl, Control referenceControl, ControlLocation location)
	{
		return _documentDesigner.AddControlToDocument(newControl, referenceControl, location);
	}

	public override void RemoveControlFromDocument(Control control)
	{
		if (IsLoading || _document == null)
		{
			throw new InvalidOperationException();
		}
		if (control == null)
		{
			throw new ArgumentNullException();
		}
		ElementDesigner elementDesigner = ElementDesigner.GetElementDesigner(control);
		if (elementDesigner == null || elementDesigner.Element == null)
		{
			throw new ArgumentException();
		}
		_document.RemoveControlFromDocument(elementDesigner.Element);
	}

	public override void AddClientScriptToDocument(ClientScriptItem scriptItem)
	{
		if (IsLoading || _document == null)
		{
			throw new InvalidOperationException();
		}
		if (scriptItem == null)
		{
			throw new ArgumentNullException();
		}
		string format = "<script{0}{1}{2}>{3}</script>";
		string text = string.Empty;
		if (!string.IsNullOrEmpty(scriptItem.Source))
		{
			text = " src=\"" + scriptItem.Source + "\"";
		}
		string text2 = string.Empty;
		if (!string.IsNullOrEmpty(scriptItem.Language))
		{
			text2 = " language=\"" + scriptItem.Language + "\"";
		}
		string text3 = " type=\"text/javascript\"";
		if (!string.IsNullOrEmpty(scriptItem.Type))
		{
			text3 = " type=\"" + scriptItem.Type + "\"";
		}
		string scriptHtml = string.Format(CultureInfo.InvariantCulture, format, text, text2, text3, scriptItem.Text);
		_document.AddClientScriptToDocument(scriptHtml);
	}

	public override ClientScriptItemCollection GetClientScriptsInDocument()
	{
		int elements = 0;
		string[,] clientScripts = null;
		if (IsLoading || _document == null)
		{
			throw new InvalidOperationException();
		}
		_document.GetClientScriptsInDocument(out elements, out clientScripts);
		ArrayList arrayList = new ArrayList(elements);
		for (int i = 0; i < elements; i++)
		{
			string text = clientScripts[i, 0];
			string source = clientScripts[i, 1];
			string language = clientScripts[i, 2];
			string type = clientScripts[i, 3];
			string empty = string.Empty;
			ClientScriptItem value = new ClientScriptItem(text, source, language, type, empty);
			arrayList.Add(value);
		}
		ClientScriptItem[] clientScriptItems = (ClientScriptItem[])arrayList.ToArray(typeof(ClientScriptItem));
		return new ClientScriptItemCollection(clientScriptItems);
	}

	protected override void Dispose(bool disposing)
	{
		_document = null;
		_documentDesigner = null;
		if (_designerHost != null)
		{
			_designerHost = null;
		}
		if (_site != null)
		{
			_site = null;
		}
		base.Dispose(disposing);
	}

	public override void RemoveClientScriptFromDocument(string clientScriptId)
	{
	}

	protected override void GetControlViewAndTag(Control control, out IControlDesignerView view, out IControlDesignerTag tag)
	{
		tag = (IControlDesignerTag)(view = ElementDesigner.GetElementDesigner(control));
	}

	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		_site = component.Site;
		if (_site != null)
		{
			_designerHost = (IDesignerHost)_site.GetService(typeof(IDesignerHost));
		}
		InitializeRootComponent();
	}

	public override void SetControlID(Control control, string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			base.SetControlID(control, id);
			return;
		}
		_documentDesigner.SetSiteNameForIDLessControl(control);
		control.ID = id;
	}

	object IRootDesigner.GetView(ViewTechnology technology)
	{
		return _document;
	}
}
