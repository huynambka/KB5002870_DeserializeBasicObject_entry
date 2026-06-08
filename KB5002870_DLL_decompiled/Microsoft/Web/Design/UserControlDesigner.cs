using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.HtmlControls;

namespace Microsoft.Web.Design;

[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
public class UserControlDesigner : ControlDesigner
{
	private class UserControlDesignerActionList : DesignerActionList
	{
		private UserControlDesigner _parent;

		public override bool AutoShow
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		public UserControlDesignerActionList(UserControlDesigner parent)
			: base(parent.Component)
		{
			_parent = parent;
		}

		public void EditUserControl()
		{
			_parent.EditUserControl();
		}

		public void Refresh()
		{
			_parent.Refresh();
		}

		public override DesignerActionItemCollection GetSortedActionItems()
		{
			DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
			if (_parent._userControlFound)
			{
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "EditUserControl", GetSystemStringResource("UserControlDesigner_EditUserControl"), string.Empty, string.Empty, includeAsDesignerVerb: true));
			}
			designerActionItemCollection.Add(new DesignerActionMethodItem(this, "Refresh", GetSystemStringResource("UserControlDesigner_Refresh"), string.Empty, string.Empty, includeAsDesignerVerb: true));
			return designerActionItemCollection;
		}
	}

	private sealed class TagNamespaceRegisterEntry
	{
		public string TagPrefix;

		public string TagNamespace;

		public string AssemblyName;

		public TagNamespaceRegisterEntry(string tagPrefix, string tagNamespace, string assemblyName)
		{
			TagPrefix = tagPrefix;
			TagNamespace = tagNamespace;
			AssemblyName = assemblyName;
		}
	}

	private sealed class UserControlDesignerHost : IContainer, IDesignerHost, IServiceContainer, IServiceProvider, IDisposable, IUrlResolutionService
	{
		private const string dummyProtocolAndServer = "file://foo";

		private const char appRelativeCharacter = '~';

		private Hashtable _componentTable;

		private Hashtable _designerTable;

		private IDesignerHost _host;

		private bool _disposed;

		private IComponent _rootComponent;

		private int _nameCounter;

		private string _userControlPath;

		private IServiceProvider _serviceProvider;

		private IDictionary<string, string> _userControlRegisterEntries;

		private IList<TagNamespaceRegisterEntry> _tagNamespaceRegisterEntries;

		private Hashtable ComponentTable => _componentTable;

		private Hashtable DesignerTable => _designerTable;

		ComponentCollection IContainer.Components => new ComponentCollection(GetComponents());

		IContainer IDesignerHost.Container => this;

		bool IDesignerHost.InTransaction => _host.InTransaction;

		bool IDesignerHost.Loading => _host.Loading;

		string IDesignerHost.TransactionDescription => _host.TransactionDescription;

		IComponent IDesignerHost.RootComponent => _rootComponent;

		string IDesignerHost.RootComponentClassName => _rootComponent.GetType().Name;

		event EventHandler IDesignerHost.Activated
		{
			add
			{
			}
			remove
			{
			}
		}

		event EventHandler IDesignerHost.Deactivated
		{
			add
			{
			}
			remove
			{
			}
		}

		event EventHandler IDesignerHost.LoadComplete
		{
			add
			{
				_host.LoadComplete += value;
			}
			remove
			{
				_host.LoadComplete -= value;
			}
		}

		event DesignerTransactionCloseEventHandler IDesignerHost.TransactionClosed
		{
			add
			{
			}
			remove
			{
			}
		}

		event DesignerTransactionCloseEventHandler IDesignerHost.TransactionClosing
		{
			add
			{
			}
			remove
			{
			}
		}

		event EventHandler IDesignerHost.TransactionOpened
		{
			add
			{
			}
			remove
			{
			}
		}

		event EventHandler IDesignerHost.TransactionOpening
		{
			add
			{
			}
			remove
			{
			}
		}

		public UserControlDesignerHost(IDesignerHost host, IComponent rootComponent, string userControlPath)
		{
			_host = host;
			_componentTable = new Hashtable();
			_designerTable = new Hashtable();
			_rootComponent = rootComponent;
			_userControlPath = userControlPath;
			_serviceProvider = rootComponent.Site;
			_rootComponent.Site = new DummySite(_rootComponent, this);
		}

		~UserControlDesignerHost()
		{
			Dispose(disposing: false);
		}

		public void ClearComponents()
		{
			for (int i = 0; i < DesignerTable.Count; i++)
			{
				if (DesignerTable[i] != null)
				{
					IDesigner designer = (IDesigner)DesignerTable[i];
					try
					{
						designer.Dispose();
					}
					catch
					{
					}
				}
			}
			DesignerTable.Clear();
			for (int j = 0; j < ComponentTable.Count; j++)
			{
				if (ComponentTable[j] != null)
				{
					IComponent component = (IComponent)ComponentTable[j];
					_ = component.Site;
					try
					{
						component.Dispose();
					}
					catch
					{
					}
					if (component.Site != null)
					{
						((IContainer)this).Remove(component);
					}
				}
			}
			ComponentTable.Clear();
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		public void Dispose(bool disposing)
		{
			if (!_disposed && disposing)
			{
				ClearComponents();
				_host = null;
				_componentTable = null;
				_designerTable = null;
			}
			_disposed = true;
		}

		private IComponent[] GetComponents()
		{
			int count = ComponentTable.Count;
			IComponent[] array = new IComponent[count];
			if (count != 0)
			{
				int num = 0;
				foreach (IComponent value in ComponentTable.Values)
				{
					array[num++] = value;
				}
			}
			return array;
		}

		public void RegisterTagNamespace(string tagPrefix, string tagNamespace, string assemblyName)
		{
			if (_tagNamespaceRegisterEntries == null)
			{
				_tagNamespaceRegisterEntries = new List<TagNamespaceRegisterEntry>();
			}
			_tagNamespaceRegisterEntries.Add(new TagNamespaceRegisterEntry(tagPrefix, tagNamespace, assemblyName));
		}

		public void RegisterUserControl(string tagPrefix, string tagName, string src)
		{
			if (_userControlRegisterEntries == null)
			{
				_userControlRegisterEntries = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			_userControlRegisterEntries[tagPrefix + ":" + tagName] = src;
		}

		void IContainer.Add(IComponent component)
		{
			((IContainer)this).Add(component, (string)null);
		}

		void IContainer.Add(IComponent component, string name)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (component.Site == null)
			{
				component.Site = new DummySite(component, this);
				if (component is Control)
				{
					component.Site.Name = ((Control)component).ID;
				}
				else
				{
					component.Site.Name = "Temp" + _nameCounter++;
				}
			}
			if (name == null)
			{
				name = component.Site.Name;
			}
			if (ComponentTable[name] != null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, GetSystemStringResource("UserControlDesignerHost_ComponentAlreadyExists"), new object[1] { name }));
			}
			ComponentTable[name] = component;
			IDesigner designer = TypeDescriptor.CreateDesigner(component, typeof(IDesigner));
			designer.Initialize(component);
			DesignerTable[component] = designer;
			if (component is Control)
			{
				((Control)component).Page = (Page)_rootComponent;
			}
		}

		void IContainer.Remove(IComponent component)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (component.Site == null)
			{
				return;
			}
			string name = component.Site.Name;
			if (name == null || ComponentTable[name] != component)
			{
				return;
			}
			if (DesignerTable != null)
			{
				IDesigner designer = (IDesigner)DesignerTable[component];
				if (designer != null)
				{
					DesignerTable.Remove(component);
					designer.Dispose();
				}
			}
			ComponentTable.Remove(name);
			component.Dispose();
			component.Site = null;
		}

		void IDisposable.Dispose()
		{
			Dispose();
		}

		object IServiceProvider.GetService(Type serviceType)
		{
			if (serviceType == typeof(IDesignerHost) || serviceType == typeof(IContainer) || serviceType == typeof(IUrlResolutionService))
			{
				return this;
			}
			return _host.GetService(serviceType);
		}

		void IServiceContainer.AddService(Type serviceType, ServiceCreatorCallback callback, bool promote)
		{
		}

		void IServiceContainer.AddService(Type serviceType, ServiceCreatorCallback callback)
		{
		}

		void IServiceContainer.AddService(Type serviceType, object serviceInstance, bool promote)
		{
		}

		void IServiceContainer.AddService(Type serviceType, object serviceInstance)
		{
		}

		void IServiceContainer.RemoveService(Type serviceType, bool promote)
		{
		}

		void IServiceContainer.RemoveService(Type serviceType)
		{
		}

		void IDesignerHost.Activate()
		{
		}

		IComponent IDesignerHost.CreateComponent(Type componentType)
		{
			return null;
		}

		IComponent IDesignerHost.CreateComponent(Type componentType, string name)
		{
			return null;
		}

		DesignerTransaction IDesignerHost.CreateTransaction()
		{
			return _host.CreateTransaction();
		}

		DesignerTransaction IDesignerHost.CreateTransaction(string description)
		{
			return _host.CreateTransaction(description);
		}

		void IDesignerHost.DestroyComponent(IComponent component)
		{
			((IContainer)this).Remove(component);
		}

		Type IDesignerHost.GetType(string typeName)
		{
			return _host.GetType(typeName);
		}

		IDesigner IDesignerHost.GetDesigner(IComponent component)
		{
			IDesigner designer = null;
			if (component == _host.RootComponent)
			{
				return _host.GetDesigner(component);
			}
			if (component == _rootComponent)
			{
				return new DummyRootDesigner((WebFormsRootDesigner)_host.GetDesigner(_host.RootComponent), _userControlRegisterEntries, _tagNamespaceRegisterEntries, _userControlPath, _serviceProvider);
			}
			return (IDesigner)DesignerTable[component];
		}

		string IUrlResolutionService.ResolveClientUrl(string relativeUrl)
		{
			if (relativeUrl == null)
			{
				throw new ArgumentNullException("relativeUrl");
			}
			if (IsRooted(relativeUrl) || relativeUrl.Contains("mvwres:"))
			{
				return relativeUrl;
			}
			IUrlResolutionService urlResolutionService = (IUrlResolutionService)_host.GetService(typeof(IUrlResolutionService));
			if (urlResolutionService != null)
			{
				if (IsAppRelativePath(relativeUrl))
				{
					relativeUrl = urlResolutionService.ResolveClientUrl(relativeUrl);
				}
				else
				{
					string userControlPath = _userControlPath;
					if (userControlPath != null && userControlPath.Length != 0)
					{
						if (IsAppRelativePath(userControlPath))
						{
							userControlPath = userControlPath.Replace("~", "file://foo");
							Uri uri = new Uri(userControlPath);
							string[] segments = uri.Segments;
							StringBuilder stringBuilder = new StringBuilder("~");
							for (int i = 0; i < segments.Length - 1; i++)
							{
								stringBuilder.Append(segments[i]);
							}
							relativeUrl = urlResolutionService.ResolveClientUrl(stringBuilder.ToString() + relativeUrl);
						}
						else
						{
							string fileName = Path.GetFileName(userControlPath);
							int length = userControlPath.LastIndexOf(fileName, StringComparison.Ordinal);
							relativeUrl = Path.Combine(userControlPath.Substring(0, length), relativeUrl);
						}
					}
				}
			}
			return relativeUrl;
		}

		private static bool IsRooted(string basepath)
		{
			if (basepath != null && basepath.Length != 0 && basepath[0] != '/')
			{
				return basepath[0] == '\\';
			}
			return true;
		}

		private static bool IsAppRelativePath(string path)
		{
			if (path.Length >= 2 && path[0] == '~')
			{
				if (path[1] != '/')
				{
					return path[1] == '\\';
				}
				return true;
			}
			return false;
		}
	}

	private sealed class DummyRootDesigner : WebFormsRootDesigner
	{
		private sealed class DummyWebFormsReferenceManager : WebFormsReferenceManager
		{
			private DummyRootDesigner _owner;

			private WebFormsReferenceManager _baseReferenceManager;

			private Collection<string> _registerDirectives;

			private IDictionary<string, string> _baseUserControlRegisterEntries;

			private IList<TagNamespaceRegisterEntry> _tagNamespaceRegisterEntries;

			public DummyWebFormsReferenceManager(DummyRootDesigner owner, WebFormsReferenceManager baseReferenceManager, IDictionary<string, string> baseUserControlRegisterEntries, IList<TagNamespaceRegisterEntry> tagNamespaceRegisterEntries)
			{
				_owner = owner;
				_baseReferenceManager = baseReferenceManager;
				_baseUserControlRegisterEntries = baseUserControlRegisterEntries;
				_tagNamespaceRegisterEntries = tagNamespaceRegisterEntries;
			}

			private bool GetNamespaceAndAssemblyFromType(Type objectType, out string ns, out string asmName)
			{
				if (objectType != null)
				{
					Assembly assembly = objectType.Module.Assembly;
					if (assembly.GlobalAssemblyCache)
					{
						asmName = assembly.FullName;
					}
					else
					{
						asmName = assembly.GetName().Name;
					}
					ns = objectType.Namespace;
					if (ns == null)
					{
						ns = string.Empty;
					}
					ns = ns.TrimEnd('.');
					if (ns != null && asmName != null && asmName.Length > 0)
					{
						return true;
					}
				}
				ns = null;
				asmName = null;
				return false;
			}

			public override Type GetType(string tagPrefix, string tagName)
			{
				return _baseReferenceManager.GetType(tagPrefix, tagName);
			}

			public override string GetTagPrefix(Type objectType)
			{
				if (GetNamespaceAndAssemblyFromType(objectType, out var ns, out var asmName))
				{
					string text = null;
					string text2 = null;
					if (ns != null && asmName != null)
					{
						foreach (TagNamespaceRegisterEntry tagNamespaceRegisterEntry in _tagNamespaceRegisterEntries)
						{
							if (!string.Equals(ns, tagNamespaceRegisterEntry.TagNamespace, StringComparison.OrdinalIgnoreCase))
							{
								continue;
							}
							string assemblyName = tagNamespaceRegisterEntry.AssemblyName;
							if (!string.IsNullOrEmpty(assemblyName))
							{
								if (string.Equals(asmName, assemblyName, StringComparison.OrdinalIgnoreCase))
								{
									text = tagNamespaceRegisterEntry.TagPrefix;
									break;
								}
							}
							else if (text2 == null)
							{
								text2 = tagNamespaceRegisterEntry.TagPrefix;
							}
						}
						if (text == null)
						{
							text = ((text2 == null) ? string.Empty : text2);
						}
						return text;
					}
				}
				return _baseReferenceManager.GetTagPrefix(objectType);
			}

			public override string RegisterTagPrefix(Type objectType)
			{
				return GetTagPrefix(objectType);
			}

			private static bool IsRooted(string basepath)
			{
				if (basepath != null && basepath.Length != 0 && basepath[0] != '/' && basepath[0] != '\\' && !Path.IsPathRooted(basepath))
				{
					return basepath.IndexOf(Path.VolumeSeparatorChar) >= 0;
				}
				return true;
			}

			private static bool IsAppRelativePath(string path)
			{
				if (path.Length >= 2 && path[0] == '~')
				{
					if (path[1] != '/')
					{
						return path[1] == '\\';
					}
					return true;
				}
				return false;
			}

			private static string ResolveFileUrl(string baseURL, string relativeFileUrl)
			{
				if (!IsRooted(relativeFileUrl) && !IsAppRelativePath(relativeFileUrl))
				{
					string fileName = Path.GetFileName(baseURL);
					int length = baseURL.LastIndexOf(fileName, StringComparison.Ordinal);
					string path = baseURL.Substring(0, length);
					relativeFileUrl = Path.Combine(path, relativeFileUrl);
				}
				return relativeFileUrl;
			}

			public override ICollection GetRegisterDirectives()
			{
				if (_registerDirectives == null)
				{
					try
					{
						_registerDirectives = new Collection<string>();
						IWebApplication webApplication = _owner.WebApplication;
						if (webApplication != null)
						{
							Configuration configuration = webApplication.OpenWebConfiguration(isReadOnly: true);
							if (configuration != null)
							{
								PagesSection pagesSection = (PagesSection)configuration.GetSection("system.web/pages");
								if (pagesSection != null)
								{
									string filePath = configuration.FilePath;
									IProjectItem rootProjectItem = webApplication.RootProjectItem;
									string physicalPath = rootProjectItem.PhysicalPath;
									string baseURL = "~/" + filePath.Substring(physicalPath.Length, filePath.Length - physicalPath.Length);
									foreach (TagPrefixInfo control in pagesSection.Controls)
									{
										Dictionary<string, string> dictionary = new Dictionary<string, string>();
										control.Source = ResolveFileUrl(baseURL, control.Source);
										ElementInformation elementInformation = control.ElementInformation;
										foreach (PropertyInformation property in elementInformation.Properties)
										{
											if (property.Type == typeof(string))
											{
												dictionary[property.Name] = ((property.ValueOrigin != PropertyValueOrigin.Default) ? ((string)property.Value) : null);
											}
										}
										_registerDirectives.Add(GenerateRegisterDirective(dictionary["tagPrefix"], dictionary["tagName"], dictionary["namespace"], dictionary["assembly"], dictionary["src"]));
									}
								}
							}
						}
					}
					catch (Exception)
					{
					}
					if (_baseUserControlRegisterEntries != null)
					{
						foreach (KeyValuePair<string, string> baseUserControlRegisterEntry in _baseUserControlRegisterEntries)
						{
							string item = GenerateRegisterDirective(baseUserControlRegisterEntry.Key, baseUserControlRegisterEntry.Value);
							if (!_registerDirectives.Contains(item))
							{
								_registerDirectives.Add(item);
							}
						}
					}
					if (_tagNamespaceRegisterEntries != null)
					{
						foreach (TagNamespaceRegisterEntry tagNamespaceRegisterEntry in _tagNamespaceRegisterEntries)
						{
							string item2 = GenerateRegisterDirective(tagNamespaceRegisterEntry.TagPrefix, null, tagNamespaceRegisterEntry.TagNamespace, tagNamespaceRegisterEntry.AssemblyName, null);
							if (!_registerDirectives.Contains(item2))
							{
								_registerDirectives.Add(item2);
							}
						}
					}
				}
				return _registerDirectives;
			}

			public override string GetUserControlPath(string tagPrefix, string tagName)
			{
				return _owner._userControlRegisterEntries[tagPrefix + ":" + tagName];
			}

			private string GenerateRegisterDirective(string tagPrefix, string tagName, string ns, string assembly, string src)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<%@ Register");
				if (tagPrefix != null && tagPrefix.Length > 0)
				{
					stringBuilder.Append(" TagPrefix=\"");
					stringBuilder.Append(tagPrefix);
					stringBuilder.Append("\"");
				}
				if (!string.IsNullOrEmpty(tagName))
				{
					stringBuilder.Append(" TagName=\"");
					stringBuilder.Append(tagName);
					stringBuilder.Append("\"");
				}
				if (ns != null)
				{
					stringBuilder.Append(" Namespace=\"");
					stringBuilder.Append(ns);
					stringBuilder.Append("\"");
				}
				if (!string.IsNullOrEmpty(assembly))
				{
					stringBuilder.Append(" Assembly=\"");
					stringBuilder.Append(assembly);
					stringBuilder.Append("\"");
				}
				if (!string.IsNullOrEmpty(src))
				{
					stringBuilder.Append(" Src=\"");
					stringBuilder.Append(src);
					stringBuilder.Append("\"");
				}
				stringBuilder.Append("%>");
				return stringBuilder.ToString();
			}

			private string GenerateRegisterDirective(string tagPrefixAndName, string src)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<%@ Register");
				if (!string.IsNullOrEmpty(tagPrefixAndName))
				{
					string[] array = tagPrefixAndName.Split(':');
					if (array.Length == 2)
					{
						stringBuilder.Append(" TagPrefix=\"");
						stringBuilder.Append(array[0]);
						stringBuilder.Append("\"");
						stringBuilder.Append(" TagName=\"");
						stringBuilder.Append(array[1]);
						stringBuilder.Append("\"");
					}
				}
				if (!string.IsNullOrEmpty(src))
				{
					stringBuilder.Append(" Src=\"");
					stringBuilder.Append(src);
					stringBuilder.Append("\"");
				}
				stringBuilder.Append("%>");
				return stringBuilder.ToString();
			}
		}

		internal WebFormsRootDesigner _rootDesigner;

		private IDictionary<string, string> _userControlRegisterEntries;

		private IList<TagNamespaceRegisterEntry> _tagNamespaceRegisterEntries;

		private string _documentUrl;

		private IServiceProvider _serviceProvider;

		public override string DocumentUrl => _documentUrl;

		public override bool IsLoading => _rootDesigner.IsLoading;

		public override bool IsDesignerViewLocked => true;

		public override WebFormsReferenceManager ReferenceManager => new DummyWebFormsReferenceManager(this, _rootDesigner.ReferenceManager, _userControlRegisterEntries, _tagNamespaceRegisterEntries);

		internal IWebApplication WebApplication
		{
			get
			{
				if (_serviceProvider != null)
				{
					return (IWebApplication)_serviceProvider.GetService(typeof(IWebApplication));
				}
				return null;
			}
		}

		public DummyRootDesigner(WebFormsRootDesigner rootDesigner, IDictionary<string, string> userControlRegisterEntries, IList<TagNamespaceRegisterEntry> tagNamespaceRegisterEntries, string documentUrl, IServiceProvider serviceProvider)
		{
			_rootDesigner = rootDesigner;
			_userControlRegisterEntries = userControlRegisterEntries;
			_tagNamespaceRegisterEntries = tagNamespaceRegisterEntries;
			_documentUrl = documentUrl;
			_serviceProvider = serviceProvider;
		}

		public override void AddClientScriptToDocument(ClientScriptItem scriptItem)
		{
			throw new NotSupportedException();
		}

		public override string AddControlToDocument(Control newControl, Control referenceControl, ControlLocation location)
		{
			throw new NotSupportedException();
		}

		public override ClientScriptItemCollection GetClientScriptsInDocument()
		{
			throw new NotSupportedException();
		}

		protected override void GetControlViewAndTag(Control control, out IControlDesignerView view, out IControlDesignerTag tag)
		{
			view = null;
			tag = null;
		}

		public override void RemoveClientScriptFromDocument(string clientScriptId)
		{
			throw new NotSupportedException();
		}

		public override void RemoveControlFromDocument(Control control)
		{
			throw new NotSupportedException();
		}
	}

	private sealed class DummySite : ISite, IServiceProvider
	{
		private IComponent _component;

		private IDesignerHost _designerHost;

		private IContainer _container;

		private string _name;

		IComponent ISite.Component => _component;

		IContainer ISite.Container => _container;

		bool ISite.DesignMode => true;

		string ISite.Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public DummySite(IComponent component, UserControlDesignerHost designerHost)
		{
			_component = component;
			_container = designerHost;
			_designerHost = designerHost;
		}

		object IServiceProvider.GetService(Type type)
		{
			return _designerHost.GetService(type);
		}
	}

	private const string UserControlCacheKey = "__aspnetUserControlCache";

	private const string NonVisualRegionStart = "<span __designer:NonVisual=\"true\">";

	private const string NonVisualRegionEnd = "</span>";

	private const string _dummyProtocolAndServer = "file://foo";

	private static IDictionary _antiRecursionDictionary = new HybridDictionary();

	private bool _userControlFound;

	private static Type _systemDesignSR = null;

	private static MethodInfo _SRGetStringMethod = null;

	private static MethodInfo _deserializeControlsInternalMethod = null;

	private static ConstructorInfo _designTimeHtmlTextWriterCtor = null;

	public override DesignerActionListCollection ActionLists
	{
		get
		{
			DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
			designerActionListCollection.AddRange(base.ActionLists);
			designerActionListCollection.Add(new UserControlDesignerActionList(this));
			return designerActionListCollection;
		}
	}

	public override bool AllowResize => false;

	private static Assembly SystemDesignAssembly => typeof(ControlDesigner).Assembly;

	private string GenerateUserControlCacheKey(string userControlPath, IThemeResolutionService themeService)
	{
		string text = userControlPath;
		if (themeService != null)
		{
			ThemeProvider stylesheetThemeProvider = themeService.GetStylesheetThemeProvider();
			if (stylesheetThemeProvider != null && !string.IsNullOrEmpty(stylesheetThemeProvider.ThemeName))
			{
				text = text + "|" + stylesheetThemeProvider.ThemeName;
			}
		}
		return text;
	}

	private string GenerateUserControlHashCode(string contents, IThemeResolutionService themeService)
	{
		string text = contents.GetHashCode().ToString(CultureInfo.InvariantCulture);
		if (themeService != null)
		{
			ThemeProvider stylesheetThemeProvider = themeService.GetStylesheetThemeProvider();
			if (stylesheetThemeProvider != null)
			{
				text = text + "|" + stylesheetThemeProvider.ContentHashCode.ToString(CultureInfo.InvariantCulture);
			}
		}
		return text;
	}

	private string MakeAppRelativePath(string path)
	{
		if (string.IsNullOrEmpty(path) || path.StartsWith("~", StringComparison.Ordinal))
		{
			return path;
		}
		if (path.StartsWith("/_controltemplates/", StringComparison.OrdinalIgnoreCase))
		{
			return "~" + path;
		}
		string text = Path.GetDirectoryName(base.RootDesigner.DocumentUrl);
		if (string.IsNullOrEmpty(text))
		{
			text = "~";
		}
		text = text.Replace('\\', '/');
		text = text.Replace("~", "file://foo");
		path = path.Replace('\\', '/');
		Uri uri = new Uri(text + "/" + path);
		return uri.ToString().Replace("file://foo", "~");
	}

	private void FlattenVersionedControl(ArrayList outControls, Control childControl)
	{
		if (childControl.GetType().FullName == "Microsoft.SharePoint.WebControls.UIVersionedContent")
		{
			foreach (Control control in childControl.Controls)
			{
				FlattenVersionedControl(outControls, control);
			}
			return;
		}
		outControls.Add(childControl);
	}

	private ArrayList FlattenVersionedContent(Control[] childControls)
	{
		ArrayList arrayList = new ArrayList();
		foreach (Control childControl in childControls)
		{
			FlattenVersionedControl(arrayList, childControl);
		}
		return arrayList;
	}

	public override string GetDesignTimeHtml()
	{
		if (base.Component.Site != null)
		{
			IWebApplication webApplication = (IWebApplication)base.Component.Site.GetService(typeof(IWebApplication));
			IDesignerHost designerHost = (IDesignerHost)base.Component.Site.GetService(typeof(IDesignerHost));
			if (webApplication != null && designerHost != null && base.RootDesigner.ReferenceManager != null)
			{
				IUserControlDesignerAccessor userControlDesignerAccessor = (IUserControlDesignerAccessor)base.Component;
				if (!string.IsNullOrEmpty(userControlDesignerAccessor.TagName))
				{
					string[] array = userControlDesignerAccessor.TagName.Split(':');
					string userControlPath = base.RootDesigner.ReferenceManager.GetUserControlPath(array[0], array[1]);
					userControlPath = MakeAppRelativePath(userControlPath);
					IThemeResolutionService themeService = (IThemeResolutionService)base.Component.Site.GetService(typeof(IThemeResolutionService));
					string key = GenerateUserControlCacheKey(userControlPath, themeService);
					if (!string.IsNullOrEmpty(userControlPath))
					{
						string b = null;
						string text = string.Empty;
						bool flag = false;
						IDictionary dictionary = _antiRecursionDictionary;
						IDictionaryService dictionaryService = (IDictionaryService)webApplication.GetService(typeof(IDictionaryService));
						if (dictionaryService != null)
						{
							dictionary = (IDictionary)dictionaryService.GetValue("__aspnetUserControlCache");
							if (dictionary == null)
							{
								dictionary = new HybridDictionary();
								dictionaryService.SetValue("__aspnetUserControlCache", dictionary);
							}
							Pair pair = (Pair)dictionary[key];
							if (pair != null)
							{
								b = (string)pair.First;
								text = (string)pair.Second;
								flag = text.Contains("mvwres:");
							}
							else
							{
								flag = true;
							}
						}
						if (webApplication.GetProjectItemFromUrl(userControlPath) is IDocumentProjectItem documentProjectItem)
						{
							_userControlFound = true;
							StreamReader streamReader = new StreamReader(documentProjectItem.GetContents());
							string text2 = streamReader.ReadToEnd();
							string text3 = null;
							if (!flag)
							{
								text3 = GenerateUserControlHashCode(text2, themeService);
								flag = !string.Equals(text3, b, StringComparison.OrdinalIgnoreCase) || text2.Contains(".ascx");
							}
							if (flag)
							{
								if (_antiRecursionDictionary.Contains(key))
								{
									return CreateErrorDesignTimeHtml(GetSystemStringResource("UserControlDesigner_CyclicError"));
								}
								_antiRecursionDictionary[key] = CreateErrorDesignTimeHtml(GetSystemStringResource("UserControlDesigner_CyclicError"));
								text = string.Empty;
								Pair pair2 = new Pair();
								if (text3 == null)
								{
									text3 = GenerateUserControlHashCode(text2, themeService);
								}
								pair2.First = text3;
								pair2.Second = text;
								dictionary[key] = pair2;
								UserControl userControl = (UserControl)base.Component;
								Page page = new Page();
								try
								{
									IDesignerHost designerHost2 = new UserControlDesignerHost(designerHost, page, userControlPath);
									page.Controls.Add(userControl);
									if (!string.IsNullOrEmpty(text2))
									{
										List<Triplet> list = new List<Triplet>();
										Control[] childControls = DeserializeControlsInternal(text2, designerHost2, list);
										ArrayList arrayList = FlattenVersionedContent(childControls);
										foreach (Control item in arrayList)
										{
											if (!(item is LiteralControl) && !(item is DesignerDataBoundLiteralControl) && !(item is DataBoundLiteralControl))
											{
												if (string.IsNullOrEmpty(item.ID))
												{
													throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, GetSystemStringResource("UserControlDesigner_MissingID"), new object[1] { item.GetType().Name }));
												}
												designerHost2.Container.Add(item);
											}
											userControl.Controls.Add(item);
										}
										foreach (Triplet item2 in list)
										{
											string tagPrefix = (string)item2.First;
											Pair pair3 = (Pair)item2.Second;
											Pair pair4 = (Pair)item2.Third;
											if (pair3 != null)
											{
												string tagName = (string)pair3.First;
												string src = (string)pair3.Second;
												((UserControlDesignerHost)designerHost2).RegisterUserControl(tagPrefix, tagName, src);
											}
											else if (pair4 != null)
											{
												string tagNamespace = (string)pair4.First;
												string assemblyName = (string)pair4.Second;
												((UserControlDesignerHost)designerHost2).RegisterTagNamespace(tagPrefix, tagNamespace, assemblyName);
											}
										}
										StringBuilder stringBuilder = new StringBuilder();
										foreach (Control item3 in arrayList)
										{
											_ = string.Empty;
											bool flag2 = IsNonVisualControl(item3);
											if (flag2)
											{
												stringBuilder.Append("<span __designer:NonVisual=\"true\">");
											}
											if (item3 is LiteralControl)
											{
												stringBuilder.Append(((LiteralControl)item3).Text);
											}
											else if (item3 is DesignerDataBoundLiteralControl)
											{
												stringBuilder.Append(((DesignerDataBoundLiteralControl)item3).Text);
											}
											else if (item3 is DataBoundLiteralControl)
											{
												stringBuilder.Append(((DataBoundLiteralControl)item3).Text);
											}
											else if (item3 is HtmlControl)
											{
												StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
												HtmlTextWriter writer = CreateDesignTimeHtmlTextWriter(stringWriter);
												item3.RenderControl(writer);
												stringBuilder.Append(stringWriter.GetStringBuilder().ToString());
											}
											else
											{
												ControlDesigner controlDesigner = (ControlDesigner)designerHost2.GetDesigner(item3);
												ViewRendering viewRendering = controlDesigner.GetViewRendering();
												stringBuilder.Append(viewRendering.Content);
											}
											if (flag2)
											{
												stringBuilder.Append("</span>");
											}
										}
										text = stringBuilder.ToString();
									}
									pair2.Second = text;
								}
								finally
								{
									_antiRecursionDictionary.Remove(key);
									userControl.Controls.Clear();
									page.Controls.Remove(userControl);
								}
							}
						}
						else
						{
							text = CreateErrorDesignTimeHtml(GetSystemStringResource("UserControlDesigner_NotFound", userControlPath));
						}
						if (text.Trim().Length > 0)
						{
							return text;
						}
					}
				}
			}
		}
		return CreatePlaceHolderDesignTimeHtml();
	}

	private void EditUserControl()
	{
		IWebApplication webApplication = (IWebApplication)base.Component.Site.GetService(typeof(IWebApplication));
		if (webApplication == null)
		{
			return;
		}
		IUserControlDesignerAccessor userControlDesignerAccessor = (IUserControlDesignerAccessor)base.Component;
		string[] array = userControlDesignerAccessor.TagName.Split(':');
		string userControlPath = base.RootDesigner.ReferenceManager.GetUserControlPath(array[0], array[1]);
		if (!string.IsNullOrEmpty(userControlPath))
		{
			userControlPath = MakeAppRelativePath(userControlPath);
			if (webApplication.GetProjectItemFromUrl(userControlPath) is IDocumentProjectItem documentProjectItem)
			{
				documentProjectItem.Open();
			}
		}
	}

	private void Refresh()
	{
		UpdateDesignTimeHtml();
	}

	public override string GetPersistenceContent()
	{
		if (base.Component.GetType() == typeof(UserControl))
		{
			return null;
		}
		return base.GetPersistenceContent();
	}

	private static bool IsNonVisualControl(Control control)
	{
		if (control != null)
		{
			return TypeDescriptor.GetAttributes(control).Contains(NonVisualControlAttribute.NonVisual);
		}
		return false;
	}

	private static string GetSystemStringResource(string resourceName)
	{
		if (_systemDesignSR == null)
		{
			_systemDesignSR = SystemDesignAssembly.GetType("System.Design.SR");
			Type[] types = new Type[1] { typeof(string) };
			_SRGetStringMethod = _systemDesignSR.GetMethod("GetString", BindingFlags.Static | BindingFlags.Public, null, types, null);
		}
		FieldInfo field = _systemDesignSR.GetField(resourceName, BindingFlags.Static | BindingFlags.NonPublic);
		if (field != null)
		{
			object[] parameters = new object[1] { field.GetValue(null) };
			object obj = _SRGetStringMethod.Invoke(null, parameters);
			return obj as string;
		}
		return string.Empty;
	}

	private static string GetSystemStringResource(string resourceName, object argument)
	{
		string systemStringResource = GetSystemStringResource(resourceName);
		return string.Format(CultureInfo.InvariantCulture, systemStringResource, new object[1] { argument });
	}

	private static Control[] DeserializeControlsInternal(string text, IDesignerHost host, List<Triplet> userControlRegisterEntries)
	{
		if (_deserializeControlsInternalMethod == null)
		{
			Type type = SystemDesignAssembly.GetType("System.Web.UI.Design.ControlSerializer");
			Type[] types = new Type[3]
			{
				typeof(string),
				typeof(IDesignerHost),
				typeof(List<Triplet>)
			};
			_deserializeControlsInternalMethod = type.GetMethod("DeserializeControlsInternal", BindingFlags.Static | BindingFlags.NonPublic, null, types, null);
		}
		object[] parameters = new object[3] { text, host, userControlRegisterEntries };
		object obj = _deserializeControlsInternalMethod.Invoke(null, parameters);
		return obj as Control[];
	}

	private static HtmlTextWriter CreateDesignTimeHtmlTextWriter(TextWriter writer)
	{
		if (_designTimeHtmlTextWriterCtor == null)
		{
			Type type = SystemDesignAssembly.GetType("System.Web.UI.Design.DesignTimeHtmlTextWriter");
			Type[] types = new Type[1] { typeof(TextWriter) };
			_designTimeHtmlTextWriterCtor = type.GetConstructor(types);
		}
		object[] parameters = new object[1] { writer };
		object obj = _designTimeHtmlTextWriterCtor.Invoke(parameters);
		return obj as HtmlTextWriter;
	}
}
