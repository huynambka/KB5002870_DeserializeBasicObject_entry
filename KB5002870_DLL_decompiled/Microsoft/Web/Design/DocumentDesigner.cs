using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Configuration;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.Design.MobileControls;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[Guid("7EC11C1E-F11A-4B99-A694-663BE8C6EA5A")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
public sealed class DocumentDesigner : IWebDocumentDesigner, IWebFormsDocumentService, IComponentDesignerStateService, IResourceUrlGenerator, IUserControlTypeResolutionService, IContentResolutionService, INameCreationService, IServiceProvider
{
	private class NestedComponentCollection : ComponentCollection
	{
		public override IComponent this[string name]
		{
			get
			{
				if (name != null)
				{
					IList innerList = base.InnerList;
					foreach (IComponent item in innerList)
					{
						if (item != null)
						{
							ISite site = item.Site;
							INestedSite nestedSite = site as INestedSite;
							string text = null;
							if (nestedSite != null)
							{
								text = nestedSite.FullName;
							}
							if (text == null && site != null)
							{
								text = site.Name;
							}
							if (text != null && string.Equals(text, name, StringComparison.OrdinalIgnoreCase))
							{
								return item;
							}
						}
					}
				}
				return null;
			}
		}

		public NestedComponentCollection(IComponent[] components)
			: base(components)
		{
		}
	}

	private const string _baseNameForIDLessControl = "Unnamed";

	private IWebDocument _document;

	private bool _fLoadComplete;

	private System.Web.UI.Control _defaultRegionParentControl;

	private DesignSurface _designSurface;

	private IDesignerHost _designerHost;

	private IComponent _rootComponent;

	private WebFormDesigner _rootDesigner;

	private IServiceProvider _serviceProvider;

	private IToolboxService _toolboxService;

	private ReferenceManager _referenceManager;

	private TemplateEditingService _templateEditingService;

	private ITypeResolutionService _typeResolutionService;

	private WebApplication _webApplication;

	private DesignTimeResourceProviderFactoryService _pageResourceService;

	private FilterResolutionService _filterResolutionService;

	private DesignTimeThemeService _themeService;

	private UIService _uiService;

	private RegisterDirectiveManager _registerDirectiveManager;

	private Thread _primaryThread;

	private System.Web.UI.Control _controlBeingAdded;

	private IDictionary _contentCache;

	private IRemoteAuthoringService _remoteAuthoringService;

	private AspDesignerLoader _loader;

	private bool _allowUseDesignTimeHtmlProvider;

	private static Regex expressionRegex;

	internal System.Web.UI.Control DefaultRegionParentControl
	{
		get
		{
			if (_defaultRegionParentControl == null && _designerHost != null && _designerHost.RootComponent is System.Web.UI.Control control)
			{
				_defaultRegionParentControl = new System.Web.UI.Control();
				control.Controls.Add(_defaultRegionParentControl);
			}
			return _defaultRegionParentControl;
		}
	}

	public IDesignerHost DesignerHost => _designerHost;

	internal DesignSurface TheDesignSurface => _designSurface;

	private bool IsMobileWebForm => _rootDesigner is MobileWebFormDesigner;

	internal bool IsLoading => !_fLoadComplete;

	internal Thread PrimaryThread => _primaryThread;

	internal ReferenceManager TheReferenceManager
	{
		get
		{
			if (_referenceManager == null)
			{
				InvalidOperationException ex = new InvalidOperationException("Attempting to access TheReferenceManager before calling IWebDocumentDesigner.Initialize");
				throw ex;
			}
			return _referenceManager;
		}
	}

	internal RegisterDirectiveManager TheRegisterDirectiveManager
	{
		get
		{
			if (_registerDirectiveManager == null)
			{
				InvalidOperationException ex = new InvalidOperationException("Attempting to access TheRegisterDirectiveManager before calling IWebDocumentDesigner.Initialize");
				throw ex;
			}
			return _registerDirectiveManager;
		}
	}

	internal IRemoteAuthoringService TheRemoteAuthoringService
	{
		get
		{
			if (_remoteAuthoringService == null)
			{
				InvalidOperationException ex = new InvalidOperationException("Attempting to access TheRemoteAuthoringService before calling IWebDocumentDesigner.Initialize, or Remote Authoring not supported");
				throw ex;
			}
			return _remoteAuthoringService;
		}
	}

	internal bool IsRemoteAuthoringEnabled => _remoteAuthoringService != null;

	private IToolboxService TheToolboxService
	{
		get
		{
			if (_toolboxService == null)
			{
				_toolboxService = (IToolboxService)GetHostService(typeof(IToolboxService));
			}
			return _toolboxService;
		}
	}

	private DesignTimeThemeService ThemeService
	{
		get
		{
			if (_themeService == null)
			{
				_themeService = new DesignTimeThemeService(_designerHost, _document);
			}
			return _themeService;
		}
	}

	internal bool AllowUseDesignTimeHtmlProvider
	{
		get
		{
			return _allowUseDesignTimeHtmlProvider;
		}
		set
		{
			_allowUseDesignTimeHtmlProvider = value;
		}
	}

	internal ComponentCollection AllComponents
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			arrayList.AddRange(_designerHost.Container.Components);
			foreach (System.Web.UI.Control component in _designerHost.Container.Components)
			{
				ElementDesigner.GetElementDesigner(component)?.GetAllNestedComponents(arrayList);
			}
			arrayList.Remove(_designerHost.RootComponent);
			return new NestedComponentCollection((IComponent[])arrayList.ToArray(typeof(IComponent)));
		}
	}

	private Regex ExpressionRegex
	{
		get
		{
			if (expressionRegex == null)
			{
				expressionRegex = new Regex("<%\\s*\\$\\s*(?<prefix>\\w+):(?<expression>.*)\\s*%>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
			}
			return expressionRegex;
		}
	}

	private PagesSection PagesSection
	{
		get
		{
			if (_designerHost.GetService(typeof(IWebApplication)) is IWebApplication webApplication)
			{
				Configuration configuration = webApplication.OpenWebConfiguration(isReadOnly: true);
				if (configuration != null)
				{
					return configuration.GetSection("system.web/pages") as PagesSection;
				}
			}
			return null;
		}
	}

	private IFPACDataObjectService FPACDataObjectService
	{
		get
		{
			IFPACDataObjectService result = null;
			if (_designerHost != null)
			{
				result = _designerHost.GetService(typeof(IFPACDataObjectService)) as IFPACDataObjectService;
			}
			return result;
		}
	}

	internal IWebDocument Document => _document;

	string IWebFormsDocumentService.DocumentUrl => _document.GetAbsoluteUrl();

	bool IWebFormsDocumentService.IsLoading => IsLoading;

	IDictionary IContentResolutionService.ContentDefinitions => _contentCache;

	event EventHandler IWebFormsDocumentService.LoadComplete
	{
		add
		{
			_rootDesigner.LoadComplete += value;
		}
		remove
		{
			_rootDesigner.LoadComplete -= value;
		}
	}

	internal static bool IsWSSWebPartType(Type type)
	{
		while (type != null)
		{
			if (type.FullName == "Microsoft.SharePoint.WebPartPages.WebPart")
			{
				return true;
			}
			type = type.BaseType;
		}
		return false;
	}

	internal string AddControlToDocument(System.Web.UI.Control newControl, System.Web.UI.Control referenceControl, ControlLocation location)
	{
		if (IsLoading)
		{
			throw new InvalidOperationException();
		}
		if (newControl == null || newControl == _rootComponent)
		{
			throw new ArgumentNullException(SR.GetString(SR.Ids.AddInvalidControl, CultureInfo.CurrentUICulture));
		}
		if (referenceControl == _rootComponent)
		{
			throw new ArgumentNullException(SR.GetString(SR.Ids.InvalidReferenceControl, CultureInfo.CurrentUICulture));
		}
		IWebElement webElement = null;
		if (referenceControl != null)
		{
			webElement = ElementDesigner.GetElement(referenceControl);
			if (webElement == null)
			{
				throw new ArgumentNullException(SR.GetString(SR.Ids.InvalidReferenceControl, CultureInfo.CurrentUICulture));
			}
		}
		if ((location == ControlLocation.FirstChild || location == ControlLocation.LastChild) && (referenceControl == null || !(_designerHost.GetDesigner(referenceControl) is ContainerControlDesigner)))
		{
			throw new ArgumentNullException(SR.GetString(SR.Ids.AddedChildControlAtInvalidLocation, CultureInfo.CurrentUICulture));
		}
		if (newControl.Controls.Count > 0 && (newControl.Controls.Count > 1 || !(newControl.Controls[0] is LiteralControl)))
		{
			throw new ArgumentException(SR.GetString(SR.Ids.AddedControlContainingChild, CultureInfo.CurrentUICulture));
		}
		if (_designerHost.GetDesigner(newControl) != null)
		{
			throw new ArgumentException("Trying to insert a control that is already in the document", "newControl");
		}
		string iD = newControl.ID;
		string text = null;
		string controlOuterHtml = ControlPersister.PersistControl(newControl, _designerHost);
		if (!(newControl is HtmlControl))
		{
			TheRegisterDirectiveManager.EnsureCustomControlRegisterDirective(newControl.GetType());
		}
		_controlBeingAdded = newControl;
		try
		{
			return _document.AddControlToDocument(iD, controlOuterHtml, webElement, location);
		}
		finally
		{
			_controlBeingAdded = null;
		}
	}

	private void ConstructRootComponent()
	{
		try
		{
			Type designerType = null;
			string pageAttribute = _document.GetPageAttribute("Inherits");
			if (!string.IsNullOrEmpty(pageAttribute))
			{
				if (string.Compare("System.Web.UI.MobileControls.MobilePage", pageAttribute, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					_rootComponent = new MobilePage();
					designerType = typeof(MobileWebFormDesigner);
				}
				else if (string.Compare("System.Web.UI.MobileControls.MobileUserControl", pageAttribute, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					_rootComponent = new MobileUserControl();
					designerType = typeof(MobileWebFormDesigner);
				}
				else
				{
					try
					{
						Type type = Type.GetType(pageAttribute);
						if (TheRemoteAuthoringService.ShouldUseLocalControl(type))
						{
							_rootComponent = Activator.CreateInstance(type) as IComponent;
							designerType = typeof(WebFormDesigner);
						}
					}
					catch
					{
						_rootComponent = null;
					}
				}
			}
			if (_rootComponent == null)
			{
				string appRelativeUrl = _document.GetAppRelativeUrl();
				string text = "";
				int num = appRelativeUrl.LastIndexOf('.');
				if (num >= 0)
				{
					text = appRelativeUrl.Substring(num).ToLowerInvariant();
				}
				switch (text)
				{
				case ".ascx":
					_rootComponent = new System.Web.UI.UserControl();
					break;
				case ".master":
					_rootComponent = new MasterPage();
					break;
				default:
					_rootComponent = new Page();
					break;
				}
				designerType = typeof(WebFormDesigner);
			}
			TypeDescriptor.AddAttributes(_rootComponent, new DesignerAttribute(designerType, typeof(IRootDesigner)));
			_designerHost.Container.Add(_rootComponent);
			_rootDesigner = _designerHost.GetDesigner(_rootComponent) as WebFormDesigner;
			_rootDesigner.InitializeInternal(this, _document);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	private string GetHtmlFromWebControlTool(WebControlToolboxItem wcTool)
	{
		Type toolType = wcTool.GetToolType(DesignerHost);
		_ = toolType.Namespace;
		Assembly assembly = toolType.Module.Assembly;
		if (!assembly.GlobalAssemblyCache)
		{
			_ = assembly.GetName().Name;
		}
		else
		{
			_ = assembly.FullName;
		}
		RegisterDirective registerDirective = TheRegisterDirectiveManager.EnsureCustomControlRegisterDirective(toolType);
		string toolHtml = wcTool.GetToolHtml(DesignerHost);
		return string.Format(CultureInfo.InvariantCulture, toolHtml, new object[1] { registerDirective.TagPrefix });
	}

	private WebControlToolboxItem GetWebControlTool(object dataObject)
	{
		WebControlToolboxItem webControlToolboxItem = null;
		if (TheToolboxService != null && TheToolboxService.IsSupported(dataObject, DesignerHost))
		{
			ToolboxItem toolboxItem = TheToolboxService.DeserializeToolboxItem(dataObject);
			if (toolboxItem != null)
			{
				webControlToolboxItem = toolboxItem as WebControlToolboxItem;
				if (webControlToolboxItem == null && toolboxItem != null)
				{
					Type type = toolboxItem.GetType(DesignerHost);
					if (type != null)
					{
						webControlToolboxItem = ToolboxService.GetToolboxItem(type) as WebControlToolboxItem;
						if (webControlToolboxItem != null)
						{
							webControlToolboxItem.AssemblyName = toolboxItem.AssemblyName;
						}
					}
				}
			}
		}
		return webControlToolboxItem;
	}

	private void OnTransactionClosed(object sender, DesignerTransactionCloseEventArgs e)
	{
		if (e != null)
		{
			_document.OnTransactionEnd(e.TransactionCommitted);
		}
	}

	private void OnTransactionOpening(object sender, EventArgs e)
	{
		_document.OnTransactionBegin(_designerHost.TransactionDescription);
	}

	private void NotifyElementOnComponentChange(System.Web.UI.Control control, PropertyDescriptor pd, bool beforeChange, object newValue)
	{
		if (control == null)
		{
			return;
		}
		ElementDesigner elementDesigner = ElementDesigner.GetElementDesigner(control);
		IWebElement webElement = elementDesigner?.Element;
		bool flag = false;
		if (pd == null || pd.IsReadOnly)
		{
			flag = true;
		}
		else if (pd.PropertyType.Equals(typeof(ITemplate)) && !elementDesigner.InSetEditableRegionContent)
		{
			flag = true;
		}
		if (flag)
		{
			if (webElement != null)
			{
				if (beforeChange)
				{
					webElement.OnBulkEditBegin();
				}
				else
				{
					webElement.OnBulkEditEnd();
				}
			}
		}
		else if (!beforeChange && pd.DesignTimeOnly)
		{
			webElement.OnSetDesignTimeAttribute(pd.Name, newValue);
		}
	}

	private void OnComponentChanging(object sender, ComponentChangingEventArgs ce)
	{
		NotifyElementOnComponentChange(ce.Component as System.Web.UI.Control, ce.Member as PropertyDescriptor, beforeChange: true, null);
	}

	private void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
	{
		if (ce.Component is System.Web.UI.Control)
		{
			IComponent component = (IComponent)ce.Component;
			IDesigner designer = _designerHost.GetDesigner(component);
			if (designer is System.Web.UI.Design.ControlDesigner)
			{
				((System.Web.UI.Design.ControlDesigner)designer).OnComponentChanged(sender, ce);
			}
		}
		NotifyElementOnComponentChange(ce.Component as System.Web.UI.Control, ce.Member as PropertyDescriptor, beforeChange: false, ce.NewValue);
	}

	private object OnCreateService(IServiceContainer container, Type serviceType)
	{
		if (serviceType == typeof(ITemplateEditingService))
		{
			if (_templateEditingService == null)
			{
				_templateEditingService = new TemplateEditingService(_designerHost);
			}
			return _templateEditingService;
		}
		if (serviceType == typeof(IThemeResolutionService))
		{
			return ThemeService;
		}
		return null;
	}

	IWebElementDesigner IWebDocumentDesigner.CreateProxyElementDesigner(IWebElement webElement)
	{
		if (!IsRemoteAuthoringEnabled)
		{
			InvalidOperationException ex = new InvalidOperationException("Cannot use CreateProxyElementDesigner when remote authoring is not in use");
			throw ex;
		}
		if (_controlBeingAdded is IDataSource)
		{
			return (IWebElementDesigner)CreateElementDesigner(webElement, _controlBeingAdded, intrinsic: false);
		}
		if (_controlBeingAdded != null)
		{
			_controlBeingAdded = null;
		}
		string tagPrefix = null;
		string text = webElement.GetTagName();
		if (!string.IsNullOrEmpty(text))
		{
			int num = text.IndexOf(':');
			if (num >= 0)
			{
				tagPrefix = text.Substring(0, num);
				text = text.Substring(num + 1);
			}
		}
		Type customControlType = TheRegisterDirectiveManager.GetCustomControlType(tagPrefix, text);
		if (customControlType != null && TheRemoteAuthoringService.ShouldUseLocalControl(customControlType))
		{
			return ((IWebDocumentDesigner)this).CreateElementDesigner(webElement, 0, (string[])null, (object[])null);
		}
		TagPrefixRegisterDirectiveCollection registerDirectivesForTagPrefix = TheRegisterDirectiveManager.GetRegisterDirectivesForTagPrefix(tagPrefix);
		string attribute = webElement.GetAttribute("__designer:Error");
		if (string.IsNullOrEmpty(attribute))
		{
			attribute = webElement.GetAttribute("__Error");
		}
		if (!string.IsNullOrEmpty(attribute))
		{
			throw new Exception(attribute);
		}
		System.Web.UI.Control control = null;
		ArrayList arrayList = new ArrayList();
		foreach (RegisterDirective item in registerDirectivesForTagPrefix)
		{
			string text2 = null;
			string text3 = null;
			if (item.IsUserControl)
			{
				if (string.Compare(item.TagName, text, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					continue;
				}
				text2 = typeof(System.Web.UI.UserControl).FullName;
				text3 = typeof(System.Web.UI.UserControl).Assembly.FullName;
			}
			else
			{
				if (item.Assembly == null)
				{
					continue;
				}
				text2 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { item.Namespace, text });
				text3 = item.Assembly;
			}
			IRemoteProxyAssembly proxyForAssembly = TheRemoteAuthoringService.GetProxyForAssembly(text3);
			if (proxyForAssembly != null)
			{
				control = proxyForAssembly.CreateProxyControlInstance(text2, ignoreCase: true) as System.Web.UI.Control;
				if (control != null)
				{
					break;
				}
			}
			else
			{
				arrayList.Add(item);
			}
		}
		if (control == null && arrayList.Count > 0)
		{
			ElementProxyAssemblySink elementProxyAssemblySink = new ElementProxyAssemblySink(webElement, TheRemoteAuthoringService);
			foreach (RegisterDirective item2 in arrayList)
			{
				string text4 = null;
				string text5 = null;
				if (item2.IsUserControl)
				{
					if (string.Compare(item2.TagName, text, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
					{
						continue;
					}
					text4 = typeof(System.Web.UI.UserControl).FullName;
					text5 = typeof(System.Web.UI.UserControl).Assembly.FullName;
				}
				else
				{
					if (item2.Assembly == null)
					{
						continue;
					}
					text4 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { item2.Namespace, text });
					text5 = item2.Assembly;
				}
				elementProxyAssemblySink.AddRequestedAssembly(text5, text4);
				if (control == null)
				{
					control = TheRemoteAuthoringService.CreateGenericProxyControl(text5, text4) as System.Web.UI.Control;
				}
			}
		}
		if (control == null)
		{
			control = TheRemoteAuthoringService.CreateGenericProxyControl(null, "Unknown." + text) as System.Web.UI.Control;
		}
		return (IWebElementDesigner)CreateElementDesigner(webElement, control, intrinsic: false);
	}

	private IWebIntrinsicElementDesigner CreateElementDesigner(IWebElement webElement, bool intrinsic)
	{
		if (_designSurface == null)
		{
			InvalidOperationException ex = new InvalidOperationException("Attempting to call IWebDocumentDesigner.CreateElementDesigner before calling IWebDocumentDesigner.Initialize");
			throw ex;
		}
		if (webElement == null)
		{
			ArgumentNullException ex2 = new ArgumentNullException("webElement");
			throw ex2;
		}
		string outerHtml = webElement.GetOuterHtml();
		System.Web.UI.Control control = null;
		if (_controlBeingAdded != null)
		{
			control = _controlBeingAdded;
			_controlBeingAdded = null;
		}
		else
		{
			control = ControlParser.ParseControl(_designerHost, outerHtml);
		}
		CheckTypeForSafeControls(control);
		return CreateElementDesigner(webElement, control, intrinsic);
	}

	private void CheckTypeForSafeControls(System.Web.UI.Control control)
	{
		if (control == null || _webApplication == null)
		{
			return;
		}
		Type type = control.GetType();
		_webApplication.CheckTypeForSafeControls(type);
		foreach (System.Web.UI.Control control2 in control.Controls)
		{
			CheckTypeForSafeControls(control2);
		}
	}

	internal IWebIntrinsicElementDesigner CreateElementDesigner(IWebElement webElement, System.Web.UI.Control control, bool intrinsic)
	{
		if (control == null)
		{
			Exception ex = new Exception("ParseControl failed on the outerHTML");
			throw ex;
		}
		string text = webElement.GetId();
		if (text != null)
		{
			text = text.Trim();
		}
		IntrinsicElementDesigner intrinsicElementDesigner = (intrinsic ? new IntrinsicElementDesigner(this, webElement, control) : new ElementDesigner(this, webElement, control));
		IContainer containerFromElement = GetContainerFromElement(webElement);
		if (string.IsNullOrEmpty(text))
		{
			text = CreateName(containerFromElement, "Unnamed");
		}
		containerFromElement.Add(control, text);
		try
		{
			intrinsicElementDesigner.Initialize();
		}
		catch (Exception ex2)
		{
			containerFromElement.Remove(control);
			throw ex2;
		}
		_rootDesigner.OnControlCreated(control);
		return intrinsicElementDesigner;
	}

	internal IContainer GetContainerFromElement(IWebElement element)
	{
		while (element != null)
		{
			int indexRegion;
			IWebElementDesigner parentDesigner = element.GetParentDesigner(out indexRegion);
			if (parentDesigner == null)
			{
				break;
			}
			ElementDesigner elementDesigner = parentDesigner as ElementDesigner;
			IContainer nestedContainerForRegion = elementDesigner.GetNestedContainerForRegion(indexRegion);
			if (nestedContainerForRegion != null)
			{
				return nestedContainerForRegion;
			}
			element = elementDesigner.Element;
		}
		return _designerHost.Container;
	}

	private object GetHostService(Type serviceType)
	{
		if (_serviceProvider != null)
		{
			return _serviceProvider.GetService(serviceType);
		}
		return null;
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if (serviceType == typeof(IDesignerHost))
		{
			return _designerHost;
		}
		if (serviceType == typeof(DesignSurface))
		{
			return _designSurface;
		}
		if (serviceType == typeof(ITypeResolutionService) && _typeResolutionService != null)
		{
			return _typeResolutionService;
		}
		if (serviceType == typeof(IRegisterDirectiveService) && _registerDirectiveManager != null)
		{
			return _registerDirectiveManager;
		}
		if (serviceType == typeof(IWebApplication) && _webApplication != null)
		{
			return _webApplication;
		}
		if (serviceType == typeof(IDesignTimeResourceService) || serviceType == typeof(IRemoteAuthoringService))
		{
			return GetHostService(serviceType);
		}
		return null;
	}

	void IWebDocumentDesigner.AddContentDefinition(string contentPlaceholderId, string defaultContent)
	{
		if (_contentCache == null)
		{
			_contentCache = new HybridDictionary();
		}
		_contentCache.Add(contentPlaceholderId, new ContentDefinition(contentPlaceholderId, defaultContent, string.Empty));
	}

	IWebElementDesigner IWebDocumentDesigner.CreateElementDesigner(IWebElement element, int designTimeAttributeCount, string[] designTimeAttributeNames, object[] designTimeAttributeValues)
	{
		ElementDesigner elementDesigner = (ElementDesigner)CreateElementDesigner(element, intrinsic: false);
		elementDesigner?.InitializeState(designTimeAttributeCount, designTimeAttributeNames, designTimeAttributeValues);
		return elementDesigner;
	}

	IWebIntrinsicElementDesigner IWebDocumentDesigner.CreateIntrinsicElementDesigner(IWebElement webElement)
	{
		return CreateElementDesigner(webElement, intrinsic: true);
	}

	void IWebDocumentDesigner.Destroy()
	{
		if (_defaultRegionParentControl != null)
		{
			if (_defaultRegionParentControl.Controls != null)
			{
				_defaultRegionParentControl.Controls.Clear();
			}
			_defaultRegionParentControl = null;
		}
		if (_designerHost != null)
		{
			if (_typeResolutionService != null)
			{
				_designerHost.RemoveService(typeof(ITypeResolutionService));
				_designerHost.RemoveService(typeof(ITypeDiscoveryService));
			}
			_designerHost.RemoveService(typeof(IUserControlTypeResolutionService));
			_designerHost.RemoveService(typeof(IResourceUrlGenerator));
			_designerHost.RemoveService(typeof(IWebFormReferenceManager));
			_designerHost.RemoveService(typeof(IWebFormsDocumentService));
			_designerHost.RemoveService(typeof(ITemplateEditingService));
			_designerHost.RemoveService(typeof(IThemeResolutionService));
			if (IsMobileWebForm)
			{
				_designerHost.RemoveService(typeof(IMobileWebFormServices));
			}
			_designerHost.RemoveService(typeof(IUIService));
			_designerHost.RemoveService(typeof(IWebApplication));
			_designerHost.RemoveService(typeof(IDesignTimeResourceProviderFactoryService));
			_designerHost.RemoveService(typeof(IFilterResolutionService));
			_designerHost.RemoveService(typeof(IComponentDesignerStateService));
			_designerHost.RemoveService(typeof(INameCreationService));
			_designerHost.TransactionOpening -= OnTransactionOpening;
			_designerHost.TransactionClosed -= OnTransactionClosed;
			IComponentChangeService componentChangeService = (IComponentChangeService)_designerHost.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentChanging -= OnComponentChanging;
				componentChangeService.ComponentChanged -= OnComponentChanged;
			}
			_designerHost = null;
		}
		_document = null;
		_rootComponent = null;
		_rootDesigner = null;
		_serviceProvider = null;
		if (_designSurface != null)
		{
			_designSurface.Dispose();
			_designSurface = null;
		}
		if (_referenceManager != null)
		{
			_referenceManager.Dispose();
			_referenceManager = null;
		}
		if (_registerDirectiveManager != null)
		{
			_registerDirectiveManager.Dispose();
			_registerDirectiveManager = null;
		}
		if (_templateEditingService != null)
		{
			_templateEditingService.Dispose();
			_templateEditingService = null;
		}
		_typeResolutionService = null;
		if (_webApplication != null)
		{
			Utils.TreatAs((IDisposable)_webApplication).Dispose();
			_webApplication = null;
		}
		if (_pageResourceService != null)
		{
			_pageResourceService.Dispose();
			_pageResourceService = null;
		}
		if (_filterResolutionService != null)
		{
			_filterResolutionService.Dispose();
			_filterResolutionService = null;
		}
		if (_themeService != null)
		{
			_themeService.Dispose();
			_themeService = null;
		}
		if (_uiService != null)
		{
			_uiService = null;
		}
		if (_remoteAuthoringService != null)
		{
			_remoteAuthoringService = null;
		}
		_primaryThread = null;
	}

	string IWebDocumentDesigner.EvaluateExpression(string expression)
	{
		Match match = ExpressionRegex.Match(expression);
		if (match != Match.Empty)
		{
			string value = match.Groups["prefix"].Value;
			string value2 = match.Groups["expression"].Value;
			ExpressionEditor expressionEditor = ExpressionEditor.GetExpressionEditor(value, this);
			if (expressionEditor != null)
			{
				return expressionEditor.EvaluateExpression(value2, null, typeof(string), DesignerHost) as string;
			}
		}
		return null;
	}

	void IWebDocumentDesigner.GenerateLocalResources()
	{
		if (IsMobileWebForm)
		{
			throw new InvalidOperationException(SR.GetString(SR.Ids.CannotLocalizeMobileForm, CultureInfo.CurrentUICulture));
		}
		_pageResourceService.GeneratePageResource();
	}

	string IWebDocumentDesigner.GetHtmlFromDataObject(object dataObject)
	{
		if (dataObject == null)
		{
			throw new ArgumentNullException("dataObject");
		}
		WebControlToolboxItem webControlTool = GetWebControlTool(dataObject);
		if (webControlTool != null)
		{
			return GetHtmlFromWebControlTool(webControlTool);
		}
		return FPACDataObjectService?.GetHtmlFromDataObject(dataObject);
	}

	string IWebDocumentDesigner.GetMasterPageFileFromConfig()
	{
		PagesSection pagesSection = PagesSection;
		if (pagesSection != null && !string.IsNullOrEmpty(pagesSection.MasterPageFile))
		{
			return pagesSection.MasterPageFile;
		}
		return string.Empty;
	}

	string IWebDocumentDesigner.GetStyleSheetThemeFromConfig()
	{
		PagesSection pagesSection = PagesSection;
		if (pagesSection != null && !string.IsNullOrEmpty(pagesSection.StyleSheetTheme))
		{
			return pagesSection.StyleSheetTheme;
		}
		return string.Empty;
	}

	IWebRegisterDirectiveManager IWebDocumentDesigner.GetRegisterDirectiveManager()
	{
		return _registerDirectiveManager;
	}

	byte[] IWebDocumentDesigner.GetResourceData(string assemblyName, string resourceName)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		if (resourceName == null)
		{
			throw new ArgumentNullException("resourceName");
		}
		if (_typeResolutionService == null)
		{
			throw new InvalidOperationException("no type resolution service");
		}
		if (assemblyName.Contains("%"))
		{
			assemblyName = HttpUtility.UrlDecode(assemblyName);
		}
		Assembly assembly = _typeResolutionService.GetAssembly(new AssemblyName(assemblyName));
		if (assembly == null)
		{
			throw new ArgumentException("Could not load assembly " + assemblyName, "assemblyName");
		}
		if (assembly == Assembly.GetExecutingAssembly())
		{
			return GetInternalResourceData(resourceName);
		}
		return GetResourceData(assembly, resourceName);
	}

	private byte[] GetResourceData(Assembly assembly, string resourceName)
	{
		byte[] result = null;
		bool flag = false;
		object[] customAttributes = assembly.GetCustomAttributes(inherit: false);
		for (int i = 0; i < customAttributes.Length; i++)
		{
			if (customAttributes[i] is WebResourceAttribute webResourceAttribute && string.Compare(webResourceAttribute.WebResource, resourceName, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new ArgumentException("Did not find the resource " + resourceName, "resourceName");
		}
		Stream stream = null;
		try
		{
			stream = assembly.GetManifestResourceStream(resourceName);
			if (stream != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				byte[] buffer = new byte[1024];
				int num = 1;
				while (num > 0)
				{
					num = stream.Read(buffer, 0, 1024);
					memoryStream.Write(buffer, 0, num);
				}
				memoryStream.Capacity = (int)memoryStream.Length;
				result = memoryStream.GetBuffer();
			}
		}
		finally
		{
			stream?.Close();
		}
		return result;
	}

	private byte[] GetInternalResourceData(string resourceName)
	{
		resourceName = Path.GetFileNameWithoutExtension(resourceName);
		return SR.ResourceManager.GetObject(resourceName) as byte[];
	}

	void IWebDocumentDesigner.Initialize(IWebDocument document, IOleServiceProvider nativeServiceProvider, IWebRegisterDirectiveManager registerDirectiveManager)
	{
		_primaryThread = Thread.CurrentThread;
		if (document == null)
		{
			ArgumentNullException ex = new ArgumentNullException("document");
			throw ex;
		}
		_document = document;
		_contentCache = new HybridDictionary();
		if (_serviceProvider == null)
		{
			_serviceProvider = new ServiceProvider(nativeServiceProvider);
		}
		if (_designSurface != null)
		{
			InvalidOperationException ex2 = new InvalidOperationException("Attempting to call IWebDocumentDesigner.Initialize more than once");
			throw ex2;
		}
		if (((IServiceProvider)this).GetService(typeof(DesignSurfaceManager)) is DesignSurfaceManager designSurfaceManager)
		{
			_designSurface = designSurfaceManager.CreateDesignSurface(this);
		}
		else
		{
			_designSurface = new DesignSurface(this);
		}
		_designerHost = _designSurface.GetService(typeof(IDesignerHost)) as IDesignerHost;
		if (registerDirectiveManager != null)
		{
			_registerDirectiveManager = registerDirectiveManager as RegisterDirectiveManager;
			_registerDirectiveManager.InitializeInternal(this, _document);
		}
		else
		{
			_registerDirectiveManager = new RegisterDirectiveManager(this, _document);
		}
		_referenceManager = new ReferenceManager(TheRegisterDirectiveManager);
		_designerHost.AddService(typeof(IWebFormReferenceManager), _referenceManager);
		ServiceCreatorCallback callback = OnCreateService;
		_designerHost.AddService(typeof(ITemplateEditingService), callback);
		_designerHost.AddService(typeof(IThemeResolutionService), callback);
		_ = HttpRuntime.Cache;
		IFPACWebApplication iFPACWebApplication = null;
		iFPACWebApplication = GetHostService(typeof(IFPACWebApplication)) as IFPACWebApplication;
		_webApplication = new WebApplication(iFPACWebApplication);
		_designerHost.AddService(typeof(IWebApplication), _webApplication);
		if (GetHostService(typeof(IWebConfigurationProvider)) is IWebConfigurationProvider configurationProvider)
		{
			_webApplication.SetConfigurationProvider(configurationProvider);
		}
		if (iFPACWebApplication != null)
		{
			IFPACWebProjectItem projectItemFromUrl = iFPACWebApplication.GetProjectItemFromUrl(_document.GetAppRelativeUrl());
			if (projectItemFromUrl != null)
			{
				IFPACItemTypeResolutionService typeResolutionService = projectItemFromUrl.GetTypeResolutionService();
				_typeResolutionService = typeResolutionService as ITypeResolutionService;
			}
			else
			{
				_typeResolutionService = new TypeResolutionService();
			}
			_designerHost.AddService(typeof(ITypeResolutionService), _typeResolutionService);
			_designerHost.AddService(typeof(ITypeDiscoveryService), _typeResolutionService);
		}
		_pageResourceService = new DesignTimeResourceProviderFactoryService(this);
		_designerHost.AddService(typeof(IDesignTimeResourceProviderFactoryService), _pageResourceService);
		_filterResolutionService = new FilterResolutionService(this);
		_designerHost.AddService(typeof(IFilterResolutionService), _filterResolutionService);
		_uiService = new UIService(document);
		_designerHost.AddService(typeof(IUIService), _uiService);
		_webApplication.UIService = _uiService;
		_remoteAuthoringService = GetHostService(typeof(IRemoteAuthoringService)) as IRemoteAuthoringService;
		_designerHost.AddService(typeof(IComponentDesignerStateService), this);
		_designerHost.AddService(typeof(IUserControlTypeResolutionService), this);
		_designerHost.AddService(typeof(IResourceUrlGenerator), this);
		_designerHost.AddService(typeof(IContentResolutionService), this);
		_designerHost.AddService(typeof(INameCreationService), this);
		_designerHost.TransactionOpening += OnTransactionOpening;
		_designerHost.TransactionClosed += OnTransactionClosed;
		IComponentChangeService componentChangeService = (IComponentChangeService)_designerHost.GetService(typeof(IComponentChangeService));
		if (componentChangeService != null)
		{
			componentChangeService.ComponentChanging += OnComponentChanging;
			componentChangeService.ComponentChanged += OnComponentChanged;
		}
		_loader = new AspDesignerLoader();
		_designSurface.BeginLoad(_loader);
		ConstructRootComponent();
		_designerHost.AddService(typeof(IWebFormsDocumentService), this);
		if (IsMobileWebForm)
		{
			_designerHost.AddService(typeof(IMobileWebFormServices), _rootDesigner);
		}
	}

	public void SetServiceProvider(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	bool IWebDocumentDesigner.IsValidName(string name)
	{
		return ((INameCreationService)this).IsValidName(name);
	}

	bool IWebDocumentDesigner.IsDataObjectSupported(object dataObject)
	{
		if (dataObject == null)
		{
			throw new ArgumentNullException("dataObject");
		}
		if (GetWebControlTool(dataObject) != null)
		{
			return true;
		}
		return FPACDataObjectService?.IsDataObjectSupported(dataObject) ?? false;
	}

	void IWebDocumentDesigner.OnLoadComplete()
	{
		_fLoadComplete = true;
		_loader.OnLoadComplete();
		_rootDesigner.OnLoadComplete();
		ComponentCollection allComponents = AllComponents;
		foreach (IComponent item in allComponents)
		{
			if (!(item is System.Web.UI.Control control))
			{
				continue;
			}
			try
			{
				ElementDesigner elementDesigner = ElementDesigner.GetElementDesigner(control);
				if (elementDesigner != null && elementDesigner.DesignTimeHtmlRequiresLoadComplete)
				{
					elementDesigner.UpdateView();
				}
			}
			catch
			{
			}
		}
	}

	void IWebDocumentDesigner.OnSetPageAttribute(string attributeName, string attributeValue)
	{
	}

	void IWebDocumentDesigner.CreateDataFormDesigner(IWebDataFormCallback callback, out IWebDataFormDesigner designer)
	{
		designer = new DataFormDesigner(DesignerHost, callback);
	}

	void IWebDocumentDesigner.CreateDataFormXslValueOfDesigner(IWebDataFormElementCallback callback, out IWebSmartTasksProvider designer)
	{
		designer = new DataFormXslValueOfDesigner(DesignerHost, callback);
	}

	object IWebFormsDocumentService.CreateDiscardableUndoUnit()
	{
		return null;
	}

	void IWebFormsDocumentService.DiscardUndoUnit(object discardableUndoUnit)
	{
	}

	void IWebFormsDocumentService.EnableUndo(bool enable)
	{
	}

	void IWebFormsDocumentService.UpdateSelection()
	{
	}

	object IComponentDesignerStateService.GetState(IComponent component, string key)
	{
		return GetDesignerState(component)?[key];
	}

	void IComponentDesignerStateService.SetState(IComponent component, string key, object value)
	{
		IDictionary designerState = GetDesignerState(component);
		if (designerState != null)
		{
			designerState[key] = value;
		}
	}

	private IDictionary GetDesignerState(IComponent component)
	{
		if (component is System.Web.UI.Control)
		{
			ElementDesigner elementDesigner = ElementDesigner.GetElementDesigner((System.Web.UI.Control)component);
			if (elementDesigner != null)
			{
				return elementDesigner.StateDictionary;
			}
		}
		return null;
	}

	Type IUserControlTypeResolutionService.GetType(string tagPrefix, string tagName)
	{
		return TheRegisterDirectiveManager.GetUserControlType(tagPrefix, tagName);
	}

	string IResourceUrlGenerator.GetResourceUrl(Type type, string resourceName)
	{
		return _document.GetResourceUrl(type.Assembly.FullName, resourceName);
	}

	internal void SetSiteNameForIDLessControl(System.Web.UI.Control control)
	{
		ISite site = control.Site;
		site.Name = CreateName(site.Container, "Unnamed");
	}

	private string CreateName(IContainer container, string baseName)
	{
		string text;
		if (container != null)
		{
			int num = 1;
			text = baseName + num.ToString(CultureInfo.InvariantCulture);
			while (container.Components[text] != null)
			{
				num++;
				text = baseName + num.ToString(CultureInfo.InvariantCulture);
			}
		}
		else
		{
			text = baseName;
		}
		return text;
	}

	string INameCreationService.CreateName(IContainer container, Type dataType)
	{
		return CreateName(container, dataType.Name);
	}

	bool INameCreationService.IsValidName(string name)
	{
		return CodeGenerator.IsValidLanguageIndependentIdentifier(name);
	}

	void INameCreationService.ValidateName(string name)
	{
		if (!((INameCreationService)this).IsValidName(name))
		{
			throw new ArgumentException(name + " is not a valid name for the control", "name");
		}
	}

	ContentDesignerState IContentResolutionService.GetContentDesignerState(string contentPlaceholderId)
	{
		if (_document.GetContentIsDefault(contentPlaceholderId))
		{
			return ContentDesignerState.ShowDefaultContent;
		}
		return ContentDesignerState.ShowUserContent;
	}

	void IContentResolutionService.SetContentDesignerState(string contentPlaceholderId, ContentDesignerState state)
	{
		bool isDefault = state == ContentDesignerState.ShowDefaultContent;
		IntPtr hwndDialogOwner = IntPtr.Zero;
		IUIService iUIService = (IUIService)_designerHost.GetService(typeof(IUIService));
		if (iUIService != null)
		{
			IWin32Window dialogOwnerWindow = iUIService.GetDialogOwnerWindow();
			if (dialogOwnerWindow != null)
			{
				hwndDialogOwner = dialogOwnerWindow.Handle;
			}
		}
		_document.SetContentIsDefault(contentPlaceholderId, isDefault, hwndDialogOwner);
	}
}
