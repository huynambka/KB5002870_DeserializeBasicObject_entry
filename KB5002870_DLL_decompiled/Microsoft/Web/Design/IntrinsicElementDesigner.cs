using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[ComVisible(false)]
public class IntrinsicElementDesigner : IWebIntrinsicElementDesigner, IHtmlControlDesignerBehavior
{
	private DocumentDesigner _documentDesigner;

	private IWebElement _element;

	private Control _control;

	private HtmlControlDesigner _controlDesigner;

	internal Type ControlType => _control.GetType();

	protected HtmlControlDesigner Designer
	{
		get
		{
			return _controlDesigner;
		}
		set
		{
			_controlDesigner = value;
		}
	}

	protected DocumentDesigner DocumentDesigner => _documentDesigner;

	protected IDesignerHost DesignerHost => _documentDesigner.DesignerHost;

	internal DesignSurface TheDesignSurface => _documentDesigner.TheDesignSurface;

	internal Control Control => _control;

	internal IWebElement Element => _element;

	HtmlControlDesigner IHtmlControlDesignerBehavior.Designer
	{
		get
		{
			return Designer;
		}
		set
		{
			Designer = value;
		}
	}

	public object DesignTimeElement => Element.GetHtmlElement();

	internal IntrinsicElementDesigner(DocumentDesigner webDocumentDesigner, IWebElement webElement, Control control)
	{
		_documentDesigner = webDocumentDesigner;
		_element = webElement;
		_control = control;
	}

	public static IWebElement GetElement(HtmlControlDesigner controlDesigner)
	{
		if (controlDesigner != null && controlDesigner.Behavior is IntrinsicElementDesigner intrinsicElementDesigner)
		{
			return intrinsicElementDesigner.Element;
		}
		return null;
	}

	internal virtual void Initialize()
	{
		IDesigner designer = null;
		try
		{
			designer = DesignerHost.GetDesigner(Control);
		}
		catch (Exception innerException)
		{
			ArgumentException ex = new ArgumentException("Designer creation failed for the control", "this", innerException);
			throw ex;
		}
		if (!(designer is HtmlControlDesigner designer2))
		{
			ArgumentException ex2 = new ArgumentException("Designer creation failed for the control", "this");
			throw ex2;
		}
		Designer = designer2;
		try
		{
			Designer.Behavior = this;
		}
		catch
		{
		}
		SetParent();
	}

	private static Control GetRegionParentControl(IDesignerHost designerHost, IWebElementDesigner parentDesigner, int indexRegion)
	{
		Control control = null;
		if (parentDesigner != null && parentDesigner is ElementDesigner)
		{
			ElementDesigner elementDesigner = parentDesigner as ElementDesigner;
			DesignerRegion regionFromIndex = elementDesigner.GetRegionFromIndex(indexRegion);
			control = (Control)regionFromIndex.Properties[typeof(Control)];
			if (control == null && !parentDesigner.RegionIsNamingContainer(indexRegion))
			{
				control = elementDesigner._documentDesigner.DefaultRegionParentControl;
			}
		}
		return control;
	}

	protected void SetParent()
	{
		IContainer container = Control.Site.Container;
		if (container != null)
		{
			Control control = null;
			int indexRegion;
			IWebElementDesigner parentDesigner = Element.GetParentDesigner(out indexRegion);
			control = GetRegionParentControl(DesignerHost, parentDesigner, indexRegion);
			if (control == null && container != DesignerHost.Container && parentDesigner.RegionIsNamingContainer(indexRegion))
			{
				ElementDesigner elementDesigner = parentDesigner as ElementDesigner;
				control = elementDesigner.GetParentForNestedContainer(container);
			}
			if (control == null)
			{
				control = (Control)DesignerHost.RootComponent;
			}
			if (Control.Parent != control)
			{
				control.Controls?.Add(Control);
				Designer.OnSetParent();
			}
		}
	}

	protected void OnMove()
	{
		IContainer container = Control.Site.Container;
		IContainer containerFromElement = _documentDesigner.GetContainerFromElement(Element);
		if (container == null || containerFromElement == null)
		{
			return;
		}
		try
		{
			DetachParent();
			if (container != containerFromElement)
			{
				container.Remove(Control);
				containerFromElement.Add(Control, Control.ID);
				Initialize();
			}
			else
			{
				SetParent();
			}
		}
		catch (ArgumentException ex)
		{
			throw ex;
		}
		catch (Exception)
		{
		}
	}

	private void DetachParent()
	{
		try
		{
			if (Control.Parent != null)
			{
				Control.Parent.Controls?.Remove(Control);
			}
		}
		catch (Exception)
		{
		}
	}

	protected virtual void Destroy()
	{
		if (Control == null)
		{
			InvalidOperationException ex = new InvalidOperationException("Called more than once");
			throw ex;
		}
		DetachParent();
		try
		{
			if (Control.Site != null)
			{
				IContainer container = Control.Site.Container;
				container.Remove(Control);
			}
		}
		catch (Exception)
		{
		}
		_documentDesigner = null;
		_element = null;
		_control = null;
		if (Designer != null)
		{
			Designer.Behavior = null;
			Designer = null;
		}
	}

	void IWebIntrinsicElementDesigner.Destroy()
	{
		Destroy();
	}

	public object GetAttribute(string attribute, bool ignoreCase)
	{
		return Element.GetAttributeEx(attribute, isStyleAttribute: false, designTimeOnly: false, ignoreCase);
	}

	public void RemoveAttribute(string attribute, bool ignoreCase)
	{
		Element.SetAttributeEx(attribute, isStyleAttribute: false, designTimeOnly: false, ignoreCase, null);
	}

	public void SetAttribute(string attribute, object value, bool ignoreCase)
	{
		Element.SetAttributeEx(attribute, isStyleAttribute: false, designTimeOnly: false, ignoreCase, value);
	}

	public object GetStyleAttribute(string attribute, bool designTimeOnly, bool ignoreCase)
	{
		return Element.GetAttributeEx(attribute, isStyleAttribute: true, designTimeOnly, ignoreCase);
	}

	public void RemoveStyleAttribute(string attribute, bool designTimeOnly, bool ignoreCase)
	{
		Element.SetAttributeEx(attribute, isStyleAttribute: true, designTimeOnly, ignoreCase, null);
	}

	public void SetStyleAttribute(string attribute, bool designTimeOnly, object value, bool ignoreCase)
	{
		Element.SetAttributeEx(attribute, isStyleAttribute: true, designTimeOnly, ignoreCase, value);
	}
}
