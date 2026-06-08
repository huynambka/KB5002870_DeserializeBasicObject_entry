using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Configuration;
using System.Globalization;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Web.Design.Interop;
using Microsoft.Web.Design.Utility;

namespace Microsoft.Web.Design.Server;

internal sealed class ServerDocument : IWebDocument, IServerDocumentDesigner, IServerNestableDocumentDesigner, IServiceProvider, IDesignTimeResourceService, IFPACItemTypeResolutionSite, IWebConfigurationProvider
{
	private bool _isInteractiveMode;

	private XmlWriter _responseWriter;

	private bool _isLoadComplete;

	private int _loadCompleteCountdown = 1;

	private Stack _loadCompleteStack;

	private Stack _editableRegionParentStack;

	private ServerWebApplication _webApplication;

	private bool _includeDesignerAttributes;

	private DocumentDesigner _designer;

	private Uri _documentUrl;

	private Uri _webUrl;

	private Uri _contextUrl;

	private ArrayList _registerAttributeCounts;

	private ArrayList _registerAttributeIDs;

	private ArrayList _registerAttributeValues;

	private bool _registerDirectivesDirty;

	private Hashtable _updateIdMap;

	private ArrayList _serverElements;

	private IFPACItemTypeResolutionService _typeResolutionService;

	private int _blockUseDesignTimeHtmlProvider;

	internal IWebDocumentDesigner Designer => _designer;

	internal IDesignerHost DesignerHost => _designer.DesignerHost;

	internal ArrayList ServerElements
	{
		get
		{
			if (_serverElements == null)
			{
				_serverElements = new ArrayList();
			}
			return _serverElements;
		}
	}

	private Hashtable UpdateIdMap
	{
		get
		{
			if (_updateIdMap == null)
			{
				_updateIdMap = new Hashtable();
			}
			return _updateIdMap;
		}
	}

	internal XmlWriter Response
	{
		get
		{
			return _responseWriter;
		}
		set
		{
			_responseWriter = value;
			_isInteractiveMode = _responseWriter != null;
		}
	}

	internal IFPACItemTypeResolutionService TypeResolutionService
	{
		get
		{
			if (_typeResolutionService == null)
			{
				_typeResolutionService = new TypeResolutionService(_webApplication);
				_typeResolutionService.SetSite(this);
			}
			return _typeResolutionService;
		}
	}

	internal bool IsLoadComplete => _isLoadComplete;

	internal bool BlockUseDesignTimeHtmlProvider
	{
		set
		{
			if (value)
			{
				_blockUseDesignTimeHtmlProvider++;
			}
			else
			{
				_blockUseDesignTimeHtmlProvider--;
			}
			if (_designer != null)
			{
				_designer.AllowUseDesignTimeHtmlProvider = _blockUseDesignTimeHtmlProvider <= 0;
			}
		}
	}

	internal ServerElement CurrentEditableRegionParent
	{
		get
		{
			if (_editableRegionParentStack == null || _editableRegionParentStack.Count == 0)
			{
				return null;
			}
			if (_editableRegionParentStack.Peek() is Pair pair)
			{
				return pair.First as ServerElement;
			}
			return null;
		}
	}

	internal int CurrentEditableRegionIndex
	{
		get
		{
			if (_editableRegionParentStack == null || _editableRegionParentStack.Count == 0)
			{
				return -1;
			}
			if (_editableRegionParentStack.Peek() is Pair pair)
			{
				return (int)pair.Second;
			}
			return -1;
		}
	}

	bool IServerDocumentDesigner.IncludeDesignerAttributes
	{
		get
		{
			return _includeDesignerAttributes;
		}
		set
		{
			_includeDesignerAttributes = value;
		}
	}

	bool IServerDocumentDesigner.InteractiveMode
	{
		get
		{
			return _isInteractiveMode;
		}
		set
		{
			_isInteractiveMode = value;
		}
	}

	public ServerDocument(string documentUrl, string webUrl, string contextUrl, IServerWebApplication webApplication)
	{
		if (string.IsNullOrEmpty(webUrl) && webApplication != null)
		{
			webUrl = webApplication.WebUrl;
		}
		if (!string.IsNullOrEmpty(webUrl) && !webUrl.EndsWith("/"))
		{
			webUrl += "/";
		}
		_webUrl = new Uri(string.IsNullOrEmpty(webUrl) ? "http://web/" : webUrl);
		if (webApplication == null || string.IsNullOrEmpty(documentUrl))
		{
			_documentUrl = new Uri(_webUrl, "document.aspx");
		}
		else
		{
			if (documentUrl.StartsWith("~/"))
			{
				documentUrl = documentUrl.Substring(2);
			}
			_documentUrl = new Uri(_webUrl, documentUrl);
		}
		if (!string.IsNullOrEmpty(contextUrl))
		{
			if (contextUrl.StartsWith("~/"))
			{
				contextUrl = contextUrl.Substring(2);
			}
			_contextUrl = new Uri(_webUrl, contextUrl);
		}
		_webApplication = new ServerWebApplication(webApplication, this);
		if (_contextUrl != null && !_contextUrl.Scheme.Equals("unsaved"))
		{
			_webApplication.SetDesignerContext(HttpUtility.UrlDecode(_contextUrl.AbsolutePath));
		}
		_designer = new DocumentDesigner();
		_designer.SetServiceProvider(this);
		((IWebDocumentDesigner)_designer).Initialize((IWebDocument)this, (IOleServiceProvider)null, (IWebRegisterDirectiveManager)null);
		_designer.AllowUseDesignTimeHtmlProvider = true;
		_designer.DesignerHost.RemoveService(typeof(IDesignTimeResourceService));
	}

	public ServerDocument(XmlReader xmlReader)
	{
	}

	internal void AddLoadCompleteElement(ServerElement element)
	{
		if (_loadCompleteStack == null)
		{
			_loadCompleteStack = new Stack();
		}
		ArrayList arrayList = null;
		if (_loadCompleteStack.Count == 0)
		{
			arrayList = new ArrayList();
			_loadCompleteStack.Push(arrayList);
		}
		else
		{
			arrayList = _loadCompleteStack.Peek() as ArrayList;
		}
		arrayList.Add(element);
	}

	internal void PushLoadCompleteList()
	{
		if (_loadCompleteStack == null)
		{
			_loadCompleteStack = new Stack();
		}
		_loadCompleteStack.Push(new ArrayList());
	}

	internal IEnumerable PopLoadCompleteList()
	{
		if (_loadCompleteStack == null || _loadCompleteStack.Count == 0)
		{
			return null;
		}
		return _loadCompleteStack.Pop() as IEnumerable;
	}

	internal void PushEditableRegionParent(ServerElement parent, int regionIndex)
	{
		if (_editableRegionParentStack == null)
		{
			_editableRegionParentStack = new Stack();
		}
		_editableRegionParentStack.Push(new Pair(parent, regionIndex));
	}

	internal void PopEditableRegionParent()
	{
		if (_editableRegionParentStack != null && _editableRegionParentStack.Count != 0)
		{
			_editableRegionParentStack.Pop();
		}
	}

	private void UpdateRegisterDirectives()
	{
		RegisterDirectiveManager registerDirectiveManager = ((_designer != null) ? _designer.TheRegisterDirectiveManager : null);
		if (registerDirectiveManager != null && registerDirectiveManager.RegisterDirectiveValidator == null && _webApplication != null)
		{
			registerDirectiveManager.RegisterDirectiveValidator = delegate(string markup)
			{
				_webApplication.CheckMarkupForSafeControls(markup, null);
			};
		}
		if (!_registerDirectivesDirty)
		{
			return;
		}
		int num = 0;
		int[] array = new int[_registerAttributeCounts.Count];
		for (num = 0; num < _registerAttributeCounts.Count; num++)
		{
			array[num] = (int)_registerAttributeCounts[num];
		}
		int[] array2 = new int[_registerAttributeIDs.Count];
		for (num = 0; num < _registerAttributeIDs.Count; num++)
		{
			array2[num] = (int)_registerAttributeIDs[num];
		}
		string[] array3 = new string[_registerAttributeValues.Count];
		for (num = 0; num < _registerAttributeValues.Count; num++)
		{
			array3[num] = (string)_registerAttributeValues[num];
		}
		IWebRegisterDirectiveManager registerDirectiveManager2 = Designer.GetRegisterDirectiveManager();
		registerDirectiveManager2.UpdateRegisterDirectives(array.Length, array, array2.Length, array2, array3);
		_registerDirectivesDirty = false;
		if (_serverElements == null || _serverElements.Count <= 0 || _webApplication == null || _designer == null)
		{
			return;
		}
		foreach (ServerElement serverElement in _serverElements)
		{
			((IWebElement)serverElement).GetOuterHtml();
		}
	}

	internal string GetUpdateId(ServerElement element)
	{
		if (_updateIdMap != null)
		{
			return _updateIdMap[element] as string;
		}
		return null;
	}

	internal ServerElement GetServerElementByUpdateId(string updateId)
	{
		if (_updateIdMap == null)
		{
			return null;
		}
		foreach (DictionaryEntry item in _updateIdMap)
		{
			if (item.Value.Equals(updateId))
			{
				return item.Key as ServerElement;
			}
		}
		return null;
	}

	internal ServerElement CreateNestedElementDesignerCore(IServerElementMarkup markup, ServerElement parentElement, int regionIndex, bool forceUseDesigner, bool blockPropertyTraversal = false)
	{
		UpdateRegisterDirectives();
		ServerElement serverElement = new ServerElement(markup, parentElement, regionIndex, this, forceUseDesigner);
		ServerElements.Add(serverElement);
		AddLoadCompleteElement(serverElement);
		if (parentElement != null)
		{
			parentElement.InitializeChildElement(serverElement, blockPropertyTraversal);
		}
		else
		{
			serverElement.Initialize(blockPropertyTraversal);
		}
		string attribute = markup.GetAttribute("##UpdateID");
		if (attribute != null)
		{
			UpdateIdMap[serverElement] = attribute;
		}
		return serverElement;
	}

	internal string GetPreviewsForEditableRegion(ServerElement parent, int regionIndex, string editableRegionText)
	{
		PushEditableRegionParent(parent, regionIndex);
		string text = null;
		try
		{
			PushLoadCompleteList();
			_loadCompleteCountdown++;
			return _webApplication.GetPreviewsForEditableRegion(_contextUrl, editableRegionText, this);
		}
		finally
		{
			PopEditableRegionParent();
		}
	}

	void IServerDocumentDesigner.AddAssemblyReferences(string[] assemblyPaths)
	{
		foreach (string strReference in assemblyPaths)
		{
			TypeResolutionService.ReferenceAdded(strReference);
		}
	}

	void IServerDocumentDesigner.AddCustomControlRegisterDirective(string tagPrefix, string tagNamespace, string tagAssembly)
	{
		if (string.Compare(tagPrefix, "asp", ignoreCase: true, CultureInfo.InvariantCulture) != 0 || string.Compare(tagNamespace, "System.Web.UI.WebControls", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			if (_registerAttributeCounts == null)
			{
				_registerAttributeCounts = new ArrayList();
				_registerAttributeIDs = new ArrayList();
				_registerAttributeValues = new ArrayList();
			}
			_registerAttributeIDs.Add(4096);
			_registerAttributeValues.Add(tagPrefix);
			_registerAttributeIDs.Add(4097);
			_registerAttributeValues.Add(tagNamespace);
			_registerAttributeIDs.Add(4098);
			_registerAttributeValues.Add(tagAssembly);
			_registerAttributeCounts.Add(3);
			_registerDirectivesDirty = true;
		}
	}

	void IServerDocumentDesigner.AddUserControlRegisterDirective(string tagPrefix, string tagName, string src)
	{
		if (_registerAttributeCounts == null)
		{
			_registerAttributeCounts = new ArrayList();
			_registerAttributeIDs = new ArrayList();
			_registerAttributeValues = new ArrayList();
		}
		_registerAttributeIDs.Add(4096);
		_registerAttributeValues.Add(tagPrefix);
		_registerAttributeIDs.Add(4099);
		_registerAttributeValues.Add(tagName);
		_registerAttributeIDs.Add(4100);
		_registerAttributeValues.Add(src);
		_registerAttributeCounts.Add(3);
		_registerDirectivesDirty = true;
	}

	IServerElementDesigner IServerDocumentDesigner.AddControlToZone(Control control, string zoneId)
	{
		return ((IServerDocumentDesigner)this).AddControlToZone(control, zoneId, forceUseDesigner: false);
	}

	IServerElementDesigner IServerDocumentDesigner.AddControlToZone(Control control, string zoneId, bool forceUseDesigner)
	{
		UpdateRegisterDirectives();
		ServerElement serverElement = null;
		foreach (ServerElement serverElement4 in ServerElements)
		{
			string attribute = serverElement4.Markup.GetAttribute("ID");
			if (!string.IsNullOrEmpty(attribute) && zoneId.Equals(attribute, StringComparison.InvariantCultureIgnoreCase))
			{
				if (serverElement4.ControlDesigner != null && serverElement4.ControlDesigner.Component is WebPartZone)
				{
					serverElement = serverElement4;
				}
				break;
			}
		}
		ServerElement serverElement3;
		if (serverElement != null)
		{
			serverElement3 = new ServerElement(control, serverElement, 0, this, forceUseDesigner);
			ServerElements.Add(serverElement3);
			AddLoadCompleteElement(serverElement3);
			serverElement.InitializeChildElement(serverElement3);
		}
		else
		{
			serverElement3 = new ServerElement(control, this, forceUseDesigner);
			ServerElements.Add(serverElement3);
			AddLoadCompleteElement(serverElement3);
			serverElement3.Initialize();
		}
		return serverElement3;
	}

	IServerElementDesigner IServerDocumentDesigner.CreateElementDesigner(IServerElementMarkup markup)
	{
		return ((IServerDocumentDesigner)this).CreateElementDesigner(markup, forceUseDesigner: false);
	}

	IServerElementDesigner IServerDocumentDesigner.CreateElementDesigner(IServerElementMarkup markup, bool forceUseDesigner)
	{
		return CreateNestedElementDesignerCore(markup, CurrentEditableRegionParent, CurrentEditableRegionIndex, forceUseDesigner);
	}

	IServerElementDesigner IServerNestableDocumentDesigner.CreateNestedElementDesigner(IServerElementMarkup markup, IServerElementDesigner parentElement, int regionIndex, bool forceUseDesigner, bool blockPropertyTraversal)
	{
		return CreateNestedElementDesignerCore(markup, parentElement as ServerElement, regionIndex, forceUseDesigner, blockPropertyTraversal);
	}

	IServerElementDesigner IServerDocumentDesigner.CreateNestedElementDesigner(IServerElementMarkup markup, IServerElementDesigner parentElement, int regionIndex, bool forceUseDesigner)
	{
		return ((IServerNestableDocumentDesigner)this).CreateNestedElementDesigner(markup, parentElement, regionIndex, forceUseDesigner, blockPropertyTraversal: false);
	}

	void IServerDocumentDesigner.Destroy()
	{
		foreach (ServerElement serverElement in ServerElements)
		{
			serverElement.Destroy();
		}
		ServerElements.Clear();
		UpdateIdMap.Clear();
		Designer.Destroy();
		_designer = null;
	}

	RegisterDirectiveManager IServerDocumentDesigner.GetRegisterDirectiveManager()
	{
		UpdateRegisterDirectives();
		return _designer.TheRegisterDirectiveManager;
	}

	IDesignerHost IServerDocumentDesigner.GetDesignerHost()
	{
		return _designer.DesignerHost;
	}

	internal string GetUserControlPath(string tagName, out string prefix, out string typeName)
	{
		prefix = (typeName = string.Empty);
		UpdateRegisterDirectives();
		if (!(DesignerHost.GetDesigner(DesignerHost.RootComponent) is WebFormsRootDesigner webFormsRootDesigner))
		{
			return null;
		}
		if (tagName == null || tagName.Length == 0)
		{
			return null;
		}
		int num = tagName.IndexOf(':');
		if (num < 0)
		{
			return null;
		}
		prefix = tagName.Substring(0, num);
		typeName = tagName.Substring(num + 1);
		return webFormsRootDesigner.ReferenceManager.GetUserControlPath(prefix, typeName);
	}

	private Type GetTypeForTagName(string tagName)
	{
		if (!(DesignerHost.GetDesigner(DesignerHost.RootComponent) is WebFormsRootDesigner webFormsRootDesigner))
		{
			return null;
		}
		string prefix;
		string typeName;
		string userControlPath = GetUserControlPath(tagName, out prefix, out typeName);
		if (!string.IsNullOrEmpty(userControlPath))
		{
			return typeof(UserControl);
		}
		return webFormsRootDesigner.ReferenceManager.GetType(prefix, typeName);
	}

	string IServerDocumentDesigner.EvaluateExpression(string expression)
	{
		return Designer.EvaluateExpression(expression);
	}

	bool IServerDocumentDesigner.IsTagRegistered(string tagName)
	{
		Type typeForTagName = GetTypeForTagName(tagName);
		if (typeForTagName != null && typeForTagName != typeof(ContentPlaceHolder))
		{
			return typeForTagName != typeof(Content);
		}
		return false;
	}

	bool IServerDocumentDesigner.IsTagOfType(string tagName, Type type)
	{
		Type typeForTagName = GetTypeForTagName(tagName);
		if (!(typeForTagName != null))
		{
			return false;
		}
		if (!(typeForTagName == type))
		{
			return typeForTagName.IsSubclassOf(type);
		}
		return true;
	}

	void IServerDocumentDesigner.OnLoadComplete(bool bForce)
	{
		_loadCompleteCountdown--;
		if ((!_isLoadComplete || bForce) && _loadCompleteCountdown == 0)
		{
			Designer.OnLoadComplete();
			_isLoadComplete = true;
		}
		IEnumerable enumerable = PopLoadCompleteList();
		if (enumerable == null)
		{
			return;
		}
		foreach (ServerElement item in enumerable)
		{
			item.CreateChildControls();
			if (_isInteractiveMode)
			{
				item.CacheTemplateData(refresh: false);
			}
			else if (((IServerDocumentDesigner)this).IncludeDesignerAttributes)
			{
				item.AddDesignerAttributes();
			}
		}
	}

	internal string SafePersistControl(Control control, IDesignerHost designerHost)
	{
		string text = ControlPersister.PersistControl(control, designerHost);
		CheckMarkupForSafeControls(text);
		return text;
	}

	internal void CheckMarkupForSafeControls(string outerHtml, bool blockPropertyTraversal = false)
	{
		UpdateRegisterDirectives();
		if (!_webApplication.CheckMarkupForSafeControls(outerHtml, _designer.TheRegisterDirectiveManager, blockPropertyTraversal))
		{
			throw new InvalidOperationException();
		}
	}

	Control IServerDocumentDesigner.ParseControl(string outerHtml)
	{
		CheckMarkupForSafeControls(outerHtml);
		Control control;
		using (_webApplication.AddAlwaysBlockUnsafeControlOverride())
		{
			control = ControlParser.ParseControl(DesignerHost, outerHtml);
		}
		if (DesignerHost.GetDesigner(DesignerHost.RootComponent) is WebFormsRootDesigner { Component: Page component })
		{
			component.Controls.Add(control);
		}
		return control;
	}

	void IWebDocument.AddClientScriptToDocument(string scriptHtml)
	{
	}

	void IWebDocument.GetClientScriptsInDocument(out int elements, out string[,] clientScripts)
	{
		elements = 0;
		clientScripts = null;
	}

	string IWebDocument.GetPageAttribute(string attributeName)
	{
		return "";
	}

	void IWebDocument.GetPageAttributes(out string[] attributeNames, out string[] attributeValues)
	{
		attributeNames = new string[0];
		attributeValues = new string[0];
	}

	string IWebDocument.GetResourceUrl(string assemblyName, string resourceName)
	{
		return "";
	}

	string IWebDocument.GetTitleElementContent()
	{
		return "";
	}

	void IWebDocument.OnTransactionBegin(string description)
	{
	}

	void IWebDocument.OnTransactionEnd(bool commit)
	{
	}

	string IWebDocument.AddControlToDocument(string originalId, string controlOuterHTML, IWebElement referenceControl, ControlLocation location)
	{
		CheckMarkupForSafeControls(controlOuterHTML);
		if (_isInteractiveMode)
		{
			throw new InvalidOperationException();
		}
		IServerElementDesigner serverElementDesigner = null;
		foreach (IServerElementDesigner serverElement in ServerElements)
		{
			if (serverElement != null && serverElement.Control == referenceControl)
			{
				serverElementDesigner = serverElement;
				break;
			}
		}
		if (serverElementDesigner == null)
		{
			throw new ArgumentException("referenceControl");
		}
		object[] parameters = new object[3]
		{
			controlOuterHTML,
			serverElementDesigner,
			(int)location
		};
		WriteResponseMethod("AddControlToDocument", parameters);
		return originalId;
	}

	void IWebDocument.RemoveControlFromDocument(IWebElement element)
	{
	}

	void IWebDocument.AddCustomControlRegisterDirective(string tagPrefix, string tagNamespace, string tagAssembly)
	{
		if (_isInteractiveMode)
		{
			throw new InvalidOperationException();
		}
		if (_designer != null)
		{
			_designer.TheRegisterDirectiveManager.UpdateControlSerializerAddedRegisterDirectives(tagPrefix, tagNamespace, tagAssembly, null, null);
		}
		object[] parameters = new object[3] { tagPrefix, tagNamespace, tagAssembly };
		WriteResponseMethod("AddCustomControlRegisterDirective", parameters);
	}

	void IWebDocument.AddUserControlRegisterDirective(string tagPrefix, string tagName, string src)
	{
		if (_isInteractiveMode)
		{
			throw new InvalidOperationException();
		}
		if (_designer != null)
		{
			_designer.TheRegisterDirectiveManager.UpdateControlSerializerAddedRegisterDirectives(tagPrefix, null, null, tagName, src);
		}
		object[] parameters = new object[3] { tagPrefix, tagName, src };
		WriteResponseMethod("AddUserControlRegisterDirective", parameters);
	}

	string IWebDocument.ConvertToAppRelativePath(string filePath)
	{
		throw new Exception("Not implemented");
	}

	bool IWebDocument.GetContentIsDefault(string contentPlaceHolderId)
	{
		throw new NotSupportedException();
	}

	string IWebDocument.GetAbsoluteUrl()
	{
		return _documentUrl.ToString();
	}

	string IWebDocument.GetAppRelativeUrl()
	{
		return _webUrl.MakeRelativeUri(_documentUrl).ToString();
	}

	bool IWebDocument.IsGhostedPage()
	{
		return false;
	}

	int IWebDocument.GetUniqueID()
	{
		return 0;
	}

	string IWebDocument.GetProjectHashKey()
	{
		return _webUrl.ToString();
	}

	string IWebDocument.GetContextRelativeUrl()
	{
		if (_contextUrl != null)
		{
			return _webUrl.MakeRelativeUri(_contextUrl).ToString();
		}
		return string.Empty;
	}

	IntPtr IWebDocument.GetDialogFont()
	{
		return IntPtr.Zero;
	}

	void IWebDocument.SetContentIsDefault(string contentPlaceHolderId, bool isDefault, IntPtr hwndDialogOwner)
	{
		throw new NotSupportedException();
	}

	void IWebDocument.SetPageAttribute(string attributeName, string attributeValue)
	{
	}

	int IWebDocument.ShowMessage(IntPtr parentWindow, string message, string caption, int buttons, int icon, int defaultButton, int options)
	{
		return 0;
	}

	object IServiceProvider.GetService(Type type)
	{
		if (type == typeof(IDesignTimeResourceService))
		{
			return this;
		}
		if (type == typeof(IFPACWebApplication))
		{
			return _webApplication;
		}
		if (type == typeof(IWebConfigurationProvider))
		{
			return this;
		}
		return null;
	}

	void IDesignTimeResourceService.Initialize(IGlobalResourceFileProvider provider)
	{
	}

	void IDesignTimeResourceService.Dispose()
	{
	}

	DateTime IDesignTimeResourceService.GetResourceDateTime(string classKey, CultureInfo info)
	{
		if (classKey == null)
		{
			return DateTime.MinValue;
		}
		if (_webApplication != null)
		{
			return _webApplication.GetResourceDateTime(classKey);
		}
		return DateTime.MinValue;
	}

	IResourceReader IDesignTimeResourceService.GetResourceReader(string classKey, CultureInfo info)
	{
		if (classKey == null)
		{
			return null;
		}
		if (_webApplication != null)
		{
			return _webApplication.GetResourceReader(classKey);
		}
		return null;
	}

	IResourceWriter IDesignTimeResourceService.GetResourceWriter(string classKey, CultureInfo info)
	{
		return null;
	}

	void IFPACItemTypeResolutionSite.AddReference(string bstrReferencePath)
	{
	}

	void IFPACItemTypeResolutionSite.WaitForReferencesReady()
	{
	}

	bool IFPACItemTypeResolutionSite.IsCodeDirectoryAssembly(string assembly)
	{
		return false;
	}

	IOleServiceProvider IFPACItemTypeResolutionSite.GetServiceProvider()
	{
		return null;
	}

	Configuration IWebConfigurationProvider.OpenWebConfiguration(bool readOnly)
	{
		if (!readOnly)
		{
			return null;
		}
		if (_webApplication != null)
		{
			return _webApplication.OpenWebConfiguration();
		}
		return null;
	}

	internal void WriteResponseMethod(ServerElement element, string methodName, object[] parameters)
	{
		if (UpdateIdMap[element] is string id)
		{
			WriteResponseMethod(id, methodName, parameters);
		}
	}

	private void WriteResponseMethod(string methodName, object[] parameters)
	{
		WriteResponseMethod("(Document)", methodName, parameters);
	}

	internal void WriteResponseMethod(string id, string methodName, object[] parameters)
	{
		if (Response == null)
		{
			return;
		}
		Response.WriteStartElement("Method");
		Response.WriteAttributeString("UpdateID", id);
		Response.WriteAttributeString(XmlInterpretterContext.NAME, methodName);
		foreach (object obj in parameters)
		{
			string text = null;
			string text2 = null;
			if (obj is string)
			{
				text = "string";
				text2 = obj as string;
			}
			else if (obj is int)
			{
				text = "int";
				text2 = obj.ToString();
			}
			else if (obj is ServerElement)
			{
				text = "(Control)";
				text2 = UpdateIdMap[obj] as string;
			}
			else if (obj is byte[])
			{
				text = "base64";
				text2 = Convert.ToBase64String(obj as byte[]);
			}
			if (text == null || text2 == null)
			{
				throw new ArgumentException("parameters");
			}
			Response.WriteStartElement("Param");
			Response.WriteAttributeString(XmlInterpretterContext.TYPE, text);
			Response.WriteAttributeString(XmlInterpretterContext.TEXT, text2);
			Response.WriteEndElement();
		}
		Response.WriteEndElement();
	}
}
