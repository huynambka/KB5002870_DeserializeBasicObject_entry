using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.Design;
using System.Xml;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal sealed class ServerElement : IWebElement, IServerElementDesigner, IExecutableServerElementMethods
{
	private IServerElementMarkup _markup;

	private IWebElementDesigner _designer;

	private ServerDocument _document;

	private ArrayList _childElements;

	private ServerElement _parentElement;

	private int _parentRegion = -1;

	private string _designTimeHtml;

	private string _errorMessage;

	private string _regionsXml;

	private int _countRegions;

	private Hashtable _cachedTemplateData;

	private bool _regionsXmlNeedsRefresh;

	private bool _forceUseDesigner;

	private string _newInnerHtml;

	private string _newOuterHtml;

	internal IServerElementMarkup Markup => _markup;

	internal IWebElementDesigner Designer => _designer;

	internal ControlDesigner ControlDesigner
	{
		get
		{
			if (!(Designer is ElementDesigner))
			{
				return null;
			}
			return ((ElementDesigner)Designer).Designer as ControlDesigner;
		}
	}

	internal bool DesignTimeHtmlRequiresLoadComplete
	{
		get
		{
			if (Designer != null)
			{
				return ControlDesigner.DesignTimeHtmlRequiresLoadComplete;
			}
			if (_parentElement != null)
			{
				return _parentElement.DesignTimeHtmlRequiresLoadComplete;
			}
			return false;
		}
	}

	internal ServerDocument Document => _document;

	internal bool InteractiveMode => ((IServerDocumentDesigner)Document).InteractiveMode;

	private string RegionsXml
	{
		get
		{
			if (_regionsXmlNeedsRefresh)
			{
				RefreshDesignerRegions();
			}
			return _regionsXml;
		}
	}

	Control IServerElementDesigner.Control
	{
		get
		{
			if (Designer != null)
			{
				return Designer.GetControl() as Control;
			}
			return null;
		}
	}

	string IServerElementDesigner.PreviewHtml
	{
		get
		{
			if (_errorMessage != null)
			{
				return _errorMessage;
			}
			return _designTimeHtml;
		}
	}

	IServerElementMarkup IServerElementDesigner.Markup => Markup;

	internal ServerElement(IServerElementMarkup markup, ServerDocument document)
	{
		_markup = markup;
		_document = document;
	}

	internal ServerElement(IServerElementMarkup markup, ServerDocument document, bool forceUseDesigner)
	{
		_markup = markup;
		_document = document;
		_forceUseDesigner = forceUseDesigner;
	}

	internal ServerElement(IServerElementMarkup markup, ServerElement parentElement, int parentRegion, ServerDocument document, bool forceUseDesigner)
	{
		_markup = markup;
		_document = document;
		_parentElement = parentElement;
		_parentRegion = parentRegion;
		_forceUseDesigner = forceUseDesigner;
	}

	internal ServerElement(Control control, ServerDocument document)
	{
		_markup = new InstanceMarkup(control, document);
		_document = document;
	}

	internal ServerElement(Control control, ServerDocument document, bool forceUseDesigner)
	{
		_markup = new InstanceMarkup(control, document);
		_document = document;
		_forceUseDesigner = forceUseDesigner;
	}

	internal ServerElement(Control control, ServerElement parentElement, int parentRegion, ServerDocument document, bool forceUseDesigner)
	{
		_markup = new InstanceMarkup(control, document);
		_document = document;
		_parentElement = parentElement;
		_parentRegion = parentRegion;
		_forceUseDesigner = forceUseDesigner;
	}

	internal void Initialize(bool blockPropertyTraversal = false)
	{
		try
		{
			if (_parentElement == null)
			{
				_parentRegion = -1;
			}
			if (_forceUseDesigner)
			{
				Document.BlockUseDesignTimeHtmlProvider = true;
			}
			string prefix;
			string typeName;
			string userControlPath = _document.GetUserControlPath(_markup.TagName, out prefix, out typeName);
			if (!string.IsNullOrEmpty(userControlPath))
			{
				IFPACWebApplication iFPACWebApplication = (IFPACWebApplication)((IServiceProvider)_document).GetService(typeof(IFPACWebApplication));
				if (iFPACWebApplication is ITypeApplication typeApplication && !typeApplication.IsUserControlAllowRemoteDesigner(userControlPath))
				{
					throw new TypeLoadException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.TRSTypeNotFound, CultureInfo.CurrentUICulture), new object[1] { _markup.TagName }));
				}
			}
			if (_markup is InstanceMarkup)
			{
				DocumentDesigner documentDesigner = _document.Designer as DocumentDesigner;
				Control control = ((InstanceMarkup)_markup).Control;
				_designer = (IWebElementDesigner)documentDesigner.CreateElementDesigner(this, control, intrinsic: false);
				return;
			}
			Document.CheckMarkupForSafeControls(((IWebElement)this).GetOuterHtml(), blockPropertyTraversal);
			_designer = Document.Designer.CreateElementDesigner(this, 0, null, null);
			if (_designer != null && _designer.GetControl() is UserControl)
			{
				_designer.OnUserControlLoadComplete();
			}
		}
		catch (Exception ex)
		{
			_errorMessage = ex.Message;
		}
		finally
		{
			if (_forceUseDesigner)
			{
				Document.BlockUseDesignTimeHtmlProvider = false;
			}
		}
	}

	internal void InitializeChildElement(ServerElement childElement, bool blockPropertyTraversal = false)
	{
		if (_errorMessage != null)
		{
			return;
		}
		if (!DesignTimeHtmlRequiresLoadComplete || _document.IsLoadComplete)
		{
			childElement.Initialize(blockPropertyTraversal);
			return;
		}
		if (_childElements == null)
		{
			_childElements = new ArrayList();
		}
		_childElements.Add(childElement);
	}

	internal void CreateChildControls()
	{
		if (_childElements == null || ControlDesigner == null)
		{
			return;
		}
		foreach (ServerElement childElement in _childElements)
		{
			childElement.Initialize();
		}
		_childElements.Clear();
		_childElements = null;
	}

	internal void AddDesignerAttributes()
	{
		Control control = ((IServerElementDesigner)this).Control;
		if (_errorMessage != null)
		{
			Markup.AddAttribute("__designer:Error", SPHttpUtility.HtmlEncode(_errorMessage));
			return;
		}
		if (_designTimeHtml != null)
		{
			if (_countRegions > 0)
			{
				Markup.AddAttribute("__designer:Preview", SPHttpUtility.HtmlEncode(RegionsXml + _designTimeHtml));
			}
			else
			{
				Markup.AddAttribute("__designer:Preview", SPHttpUtility.HtmlEncode(_designTimeHtml));
			}
		}
		if (control != null)
		{
			string objectPropertyValues = ReflectionSerializer.GetObjectPropertyValues(control);
			Markup.AddAttribute("__designer:Values", SPHttpUtility.HtmlEncode(objectPropertyValues));
			bool needsUpdate;
			string templateData = GetTemplateData(ControlDesigner, out needsUpdate);
			if (templateData.Length > 0)
			{
				Markup.AddAttribute("__designer:Templates", SPHttpUtility.HtmlEncode(templateData));
			}
		}
	}

	internal void OnSave()
	{
		if (Designer != null)
		{
			Designer.OnSave();
		}
		if (_errorMessage != null)
		{
			object[] parameters = new object[1] { _errorMessage };
			Document.WriteResponseMethod(this, "UpdateErrorMessage", parameters);
		}
		else if (_designTimeHtml != null)
		{
			object[] array = new object[1];
			if (_countRegions > 0)
			{
				array[0] = RegionsXml + _designTimeHtml;
			}
			else
			{
				array[0] = _designTimeHtml;
			}
			Document.WriteResponseMethod(this, "UpdateDesignTimeHtml", array);
		}
		if (InteractiveMode && _newInnerHtml != null)
		{
			object[] parameters2 = new object[1] { _newInnerHtml };
			Document.WriteResponseMethod(this, "SetInnerHtml", parameters2);
		}
	}

	internal void ForgetDesignTimeHtml()
	{
		_designTimeHtml = null;
	}

	internal void Destroy()
	{
		if (Designer != null)
		{
			((IWebIntrinsicElementDesigner)Designer).Destroy();
			_designer = null;
		}
		_markup = null;
		_document = null;
		_parentElement = null;
	}

	private void RefreshDesignerRegions()
	{
		if (_countRegions > 0)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlWriter xmlWriter = new XmlTextWriter(stringWriter);
			xmlWriter.WriteStartElement("Regions");
			for (int i = 0; i < _countRegions; i++)
			{
				xmlWriter.WriteStartElement("Region");
				xmlWriter.WriteAttributeString("Name", i.ToString(CultureInfo.InvariantCulture));
				if (Designer.IsRegionEditable(i))
				{
					xmlWriter.WriteAttributeString("Editable", "True");
					string text = Designer.GetEditableRegionContent(i);
					if (text != null && !InteractiveMode)
					{
						text = Document.GetPreviewsForEditableRegion(this, i, text);
					}
					xmlWriter.WriteAttributeString("Content", text);
				}
				if (Designer.RegionIsNamingContainer(i))
				{
					xmlWriter.WriteAttributeString("NamingContainer", "True");
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			_regionsXml = stringWriter.ToString();
		}
		else
		{
			_regionsXml = null;
		}
	}

	string IWebElement.GetAttribute(string attributeName)
	{
		return Markup.GetAttribute(attributeName);
	}

	object IWebElement.GetAttributeEx(string attributeName, bool isStyleAttribute, bool designTimeOnly, bool ignoreCase)
	{
		return null;
	}

	void IWebElement.OnBulkEditBegin()
	{
	}

	void IWebElement.OnBulkEditEnd()
	{
	}

	void IWebElement.OnSetDesignTimeAttribute(string attributeName, object attributeValue)
	{
	}

	void IWebElement.SetEditableRegionContent(int indexRegion, string content)
	{
	}

	IWebDataFormElementCallback IWebElement.GetDataFormElementCallback()
	{
		return null;
	}

	bool IWebElement.GetForceUseDesignerForChildren()
	{
		throw new NotSupportedException();
	}

	object IWebElement.GetHtmlElement()
	{
		return this;
	}

	string IWebElement.GetId()
	{
		return Markup.GetAttribute("ID");
	}

	string IWebElement.GetInnerHtml()
	{
		if (Designer != null)
		{
			if (Designer.IsContentDirty())
			{
				Designer.OnSave();
				_newOuterHtml = null;
			}
			if (_newInnerHtml != null)
			{
				return _newInnerHtml;
			}
			if (_newOuterHtml != null)
			{
				string persistenceContent = ControlDesigner.GetPersistenceContent();
				Document.CheckMarkupForSafeControls(persistenceContent);
				_newInnerHtml = persistenceContent;
				return _newInnerHtml;
			}
		}
		return Markup.InnerHtml;
	}

	string IWebElement.GetOuterHtml()
	{
		string text;
		if (Designer != null)
		{
			if (Designer.IsContentDirty())
			{
				Designer.OnSave();
			}
			if (_newOuterHtml != null)
			{
				text = _newOuterHtml;
			}
			else if (_newInnerHtml != null)
			{
				Control control = _designer.GetControl() as Control;
				_newOuterHtml = Document.SafePersistControl(control, Document.DesignerHost);
				text = _newOuterHtml;
			}
			else
			{
				text = Markup.OuterHtml;
			}
		}
		else
		{
			text = Markup.OuterHtml;
		}
		Document.CheckMarkupForSafeControls(text);
		return text;
	}

	IWebElementDesigner IWebElement.GetParentDesigner(out int indexRegion)
	{
		indexRegion = _parentRegion;
		if (_parentElement == null)
		{
			return null;
		}
		return _parentElement.Designer;
	}

	RECT IWebElement.GetRegionBounds(int indexRegion)
	{
		RECT result = default(RECT);
		result.top = (result.left = (result.bottom = (result.right = 0)));
		return result;
	}

	string IWebElement.GetTagName()
	{
		return Markup.TagName;
	}

	void IWebElement.Invalidate(RECT rc)
	{
	}

	void IWebElement.LaunchAutoFormatDialog(IntPtr parentWindow)
	{
		throw new Exception("Not supported");
	}

	void IWebElement.LaunchFpDataSourceDesigner()
	{
		throw new Exception("Not supported");
	}

	void IWebElement.RecreateElementDesigner(bool keepDesignTimeHtml)
	{
		throw new Exception("Not supported");
	}

	void IWebElement.SaveAllRegions()
	{
	}

	void IWebElement.SelectMe()
	{
	}

	void IWebElement.SetAttribute(string attributeName, string attributeValue)
	{
		if (!InteractiveMode)
		{
			throw new InvalidOperationException();
		}
		if (attributeValue == null)
		{
			object[] parameters = new object[1] { attributeName };
			Document.WriteResponseMethod(this, "RemoveAttribute", parameters);
		}
		else
		{
			object[] parameters2 = new object[2] { attributeName, attributeValue };
			Document.WriteResponseMethod(this, "SetAttribute", parameters2);
		}
		Control control = _designer.GetControl() as Control;
		_newOuterHtml = Document.SafePersistControl(control, Document.DesignerHost);
	}

	void IWebElement.SetAttributeEx(string attributeName, bool isStyleAttribute, bool designTimeOnly, bool ignoreCase, object attributeValue)
	{
	}

	void IWebElement.SetInnerHtml(string innerHtml)
	{
		_newInnerHtml = innerHtml;
	}

	void IWebElement.UpdateDesignTimeHtml(string designTimeHtml, int countRegions)
	{
		_designTimeHtml = designTimeHtml;
		_countRegions = countRegions;
		_regionsXmlNeedsRefresh = true;
	}

	void IWebElement.UpdateErrorHtml(string errorMessage)
	{
		_errorMessage = errorMessage;
	}

	void IWebElement.ZoomOnElement(bool zoomIn)
	{
	}

	bool IWebElement.IsZoomed()
	{
		return false;
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void IExecutableServerElementMethods.GetValues()
	{
		if (Designer != null)
		{
			Document.Response.WriteStartElement("Values");
			Document.Response.WriteAttributeString("UpdateID", Document.GetUpdateId(this));
			string objectPropertyValues = ReflectionSerializer.GetObjectPropertyValues(Designer.GetControl());
			Document.Response.WriteRaw(objectPropertyValues);
			Document.Response.WriteEndElement();
		}
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void IExecutableServerElementMethods.GetTemplates()
	{
		GetTemplates(force: true);
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void IExecutableServerElementMethods.SetRegionContent(string regionName, string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			Document.CheckMarkupForSafeControls(content);
		}
		int num = Convert.ToInt32(regionName, CultureInfo.InvariantCulture);
		if (num >= 0 && num < _countRegions && Designer != null)
		{
			Designer.SetEditableRegionContent(num, content);
		}
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void IExecutableServerElementMethods.SetTemplateContent(string templateName, string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			Document.CheckMarkupForSafeControls(content);
		}
		int num = templateName.IndexOf('+');
		if (num < 0)
		{
			return;
		}
		string text = templateName.Substring(0, num);
		templateName = templateName.Substring(num + 1);
		foreach (TemplateGroup item in (IEnumerable)ControlDesigner.TemplateGroups)
		{
			if (item.GroupName != text)
			{
				continue;
			}
			TemplateDefinition[] templates = item.Templates;
			foreach (TemplateDefinition templateDefinition in templates)
			{
				if (templateDefinition.Name == templateName)
				{
					templateDefinition.Content = content;
					return;
				}
			}
		}
	}

	private void GetTemplates(bool force)
	{
		ControlDesigner controlDesigner = ControlDesigner;
		if (controlDesigner == null)
		{
			return;
		}
		if (force && _cachedTemplateData != null)
		{
			_cachedTemplateData.Clear();
		}
		bool needsUpdate;
		string templateData = GetTemplateData(controlDesigner, out needsUpdate);
		if (needsUpdate || force)
		{
			Document.Response.WriteStartElement("Templates");
			Document.Response.WriteAttributeString("UpdateID", Document.GetUpdateId(this));
			if (templateData.Length > 0)
			{
				Document.Response.WriteRaw(templateData);
			}
			Document.Response.WriteEndElement();
			CacheTemplateData(refresh: true);
		}
	}

	internal void CacheTemplateData(bool refresh)
	{
		if (_cachedTemplateData != null && !refresh)
		{
			return;
		}
		if (_cachedTemplateData == null)
		{
			_cachedTemplateData = new Hashtable();
		}
		else
		{
			_cachedTemplateData.Clear();
		}
		ControlDesigner controlDesigner = ControlDesigner;
		if (controlDesigner == null || controlDesigner.TemplateGroups.Count == 0)
		{
			return;
		}
		foreach (TemplateGroup item in (IEnumerable)controlDesigner.TemplateGroups)
		{
			if (!item.IsEmpty)
			{
				TemplateDefinition[] templates = item.Templates;
				foreach (TemplateDefinition templateDefinition in templates)
				{
					string key = string.Format(CultureInfo.InvariantCulture, "{0}+{1}", new object[2] { item.GroupName, templateDefinition.Name });
					_cachedTemplateData[key] = templateDefinition.Content;
				}
			}
		}
	}

	private string GetTemplateData(ControlDesigner designer, out bool needsUpdate)
	{
		needsUpdate = false;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = new XmlTextWriter(stringWriter);
		foreach (TemplateGroup item in (IEnumerable)designer.TemplateGroups)
		{
			if (item.IsEmpty)
			{
				continue;
			}
			xmlWriter.WriteStartElement("Group");
			xmlWriter.WriteAttributeString("Name", item.GroupName);
			TemplateDefinition[] templates = item.Templates;
			foreach (TemplateDefinition templateDefinition in templates)
			{
				xmlWriter.WriteStartElement("Template");
				xmlWriter.WriteAttributeString("Name", templateDefinition.Name);
				if (templateDefinition.Name != templateDefinition.TemplatePropertyName)
				{
					xmlWriter.WriteAttributeString("Prop", templateDefinition.TemplatePropertyName);
				}
				string text = string.Empty;
				if (templateDefinition.ServerControlsOnly)
				{
					text += "S";
				}
				if (templateDefinition.SupportsDataBinding)
				{
					text += "D";
				}
				if (text.Length > 0)
				{
					xmlWriter.WriteAttributeString("Flags", text);
				}
				string key = string.Format(CultureInfo.InvariantCulture, "{0}+{1}", new object[2] { item.GroupName, templateDefinition.Name });
				if (_cachedTemplateData == null || templateDefinition.Content != (string)_cachedTemplateData[key])
				{
					needsUpdate = true;
					xmlWriter.WriteAttributeString("Content", templateDefinition.Content);
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}
		return stringWriter.ToString();
	}
}
