using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.Compilation;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartImporter
{
	protected delegate void ProcessNode(XmlNode xnode);

	protected enum ParentNode
	{
		WebParts,
		MetaData,
		Data
	}

	protected const string Prefix = "wp";

	protected const string PrefixV3 = "wpv3";

	protected const string PrefixSharePoint = "sp";

	protected Uri _webPartPageUri;

	protected Type _type;

	protected string _typeName;

	protected Assembly _assembly;

	protected string _assemblyName;

	protected string _isIncludedFilterValue;

	protected System.Web.UI.WebControls.WebParts.WebPart _webPart;

	protected string _listViewGuid;

	protected string _webPartXml;

	protected XmlDocument _xmlDocument;

	protected XmlNamespaceManager _xmlNamespace;

	private SPWeb _spWeb;

	private SPWebPartManager _manager;

	private ImportExtension _extension;

	private string _zoneID;

	private string _importErrorMessage;

	private string _missingAssembly;

	private string _errorMessage;

	private string _namespaceURI;

	private string _solutionId;

	private string _solutionHash;

	private string _solutionValidatorsHash;

	private string _solutionValidationErrorUrl;

	private string _solutionValidationErrorMessage;

	internal string ZoneID => _zoneID;

	internal ImportExtension Extension => _extension;

	public string TypeName => _typeName;

	public string AssemblyName => _assemblyName;

	public System.Web.UI.WebControls.WebParts.WebPart ImportedWebPart => _webPart;

	public string ErrorMessage => _errorMessage;

	private string ListViewGuid => _listViewGuid;

	internal bool IsIncludedFilterChanged
	{
		get
		{
			if (_webPart == null || !(_webPart is WebPart) || _isIncludedFilterValue == null)
			{
				return false;
			}
			return string.Compare(((WebPart)_webPart).AuthorizationFilter, _isIncludedFilterValue, ignoreCase: true, CultureInfo.InvariantCulture) != 0;
		}
	}

	private bool SafeControlCheckEnabled
	{
		get
		{
			if (_manager != null)
			{
				return !_manager.DisableSafeControlsCheck;
			}
			return true;
		}
	}

	protected WebPartImporter(SPWebPartManager manager, XmlReader reader, Uri webPartPageUri, SPWeb spWeb)
	{
		if (manager != null && spWeb != null && manager != spWeb.WebPartManager)
		{
			throw new ArgumentException();
		}
		_manager = manager;
		_webPartPageUri = webPartPageUri;
		_xmlDocument = CreateXdoc(reader);
		_webPartXml = _xmlDocument.DocumentElement.OuterXml;
		_xmlNamespace = CreateNamespaceManager(_xmlDocument.DocumentElement.NamespaceURI);
		_spWeb = spWeb;
		_extension = ImportExtension.Dwp;
		if (_xmlDocument == null)
		{
			return;
		}
		XmlElement documentElement = _xmlDocument.DocumentElement;
		if ("http://schemas.microsoft.com/WebPart/v2" == documentElement.NamespaceURI)
		{
			_extension = ImportExtension.Dwp;
			return;
		}
		ProcessNodes(ReadXmlNamespace, CreateXPathExp(ParentNode.WebParts, "webPart"), deleteProcessedNodes: false);
		if (string.Compare(_namespaceURI, "http://schemas.microsoft.com/WebPart/v3") != 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownNamespace"));
		}
		_extension = ImportExtension.WebPart;
	}

	protected WebPartImporter(SPWebPartManager manager, XmlReader reader, Assembly assembly, string typeName, SPWeb spWeb)
		: this(manager, reader, null, spWeb)
	{
		_assembly = assembly;
		_typeName = typeName;
	}

	private XmlNamespaceManager CreateNamespaceManager(string ns)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(_xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("wp", ns);
		xmlNamespaceManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
		xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
		return xmlNamespaceManager;
	}

	protected void RemoveNode(XmlNode xnode)
	{
		xnode.ParentNode.RemoveChild(xnode);
	}

	private string CreateXPathExpHelper(string prefix, string elem)
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}:{1}", new object[2] { prefix, elem });
	}

	protected string CreateXPathExp(string nodeName)
	{
		return CreateXPathExp(nodeName, null);
	}

	protected string CreateXPathExp(string nodeName, string attributeName)
	{
		string text = CreateXPathExpHelper("wp", "WebPart");
		if (nodeName != null)
		{
			text += CreateXPathExpHelper("wp", nodeName);
		}
		if (attributeName != null)
		{
			text = text + "/@" + attributeName;
		}
		return text;
	}

	protected string CreateXPathExp(ParentNode parentNode, string nodeName)
	{
		return CreateXPathExp(parentNode, nodeName, null);
	}

	protected string CreateXPathExp(ParentNode parentNode, string nodeName, string attributeName)
	{
		return CreateXPathExp(parentNode, "wpv3", nodeName, attributeName);
	}

	protected string CreateXPathExp(ParentNode parentNode, string nodePrefix, string nodeName, string attributeName)
	{
		string text = CreateXPathExpHelper("wpv3", "webPart");
		text = text.Substring(1);
		switch (parentNode)
		{
		case ParentNode.WebParts:
			nodeName = null;
			break;
		case ParentNode.MetaData:
			text += CreateXPathExpHelper("wpv3", "metaData");
			break;
		case ParentNode.Data:
			text += CreateXPathExpHelper("wpv3", "data");
			text += CreateXPathExpHelper("wpv3", "properties");
			break;
		}
		if (nodeName != null)
		{
			text += CreateXPathExpHelper(nodePrefix, nodeName);
		}
		if (attributeName != null)
		{
			text = text + "/@" + attributeName;
		}
		return text;
	}

	protected void ProcessNodes(ProcessNode fixupNode, string xpath, bool deleteProcessedNodes)
	{
		int num = 0;
		foreach (XmlNode item in _xmlDocument.DocumentElement.SelectNodes(xpath, _xmlNamespace))
		{
			if (num > 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			fixupNode?.Invoke(item);
			if (deleteProcessedNodes && item.NodeType != XmlNodeType.Attribute)
			{
				RemoveNode(item);
			}
			num++;
		}
	}

	protected void AddElement(string name, string value)
	{
		XmlElement xmlElement = _xmlDocument.CreateElement(name, "http://schemas.microsoft.com/WebPart/v2");
		xmlElement.InnerText = value;
		_xmlDocument.DocumentElement.AppendChild(xmlElement);
	}

	private void ProcessWebPartID(XmlNode xnode)
	{
		XmlAttribute xmlAttribute = (XmlAttribute)xnode;
		_listViewGuid = xmlAttribute.Value;
	}

	private void ReadAssembly(XmlNode xnode)
	{
		_assemblyName = xnode.InnerText;
	}

	private void ReadIsIncludedFilter(XmlNode xnode)
	{
		_isIncludedFilterValue = xnode.InnerText;
	}

	private void ReadTypeName(XmlNode xnode)
	{
		_typeName = xnode.InnerText;
	}

	private void ParseTypeName(XmlNode xnode)
	{
		_typeName = xnode.InnerText;
		int num = _typeName.IndexOf(',') + 1;
		if (num >= 1)
		{
			_assemblyName = _typeName.Substring(num);
		}
	}

	private void ReadImportErrorMessage(XmlNode xnode)
	{
		_importErrorMessage = xnode.InnerText;
	}

	private void ReadXmlNamespace(XmlNode xnode)
	{
		_namespaceURI = xnode.NamespaceURI;
	}

	private void ReadSolutiondId(XmlNode xSolutionElement)
	{
		if (xSolutionElement == null)
		{
			return;
		}
		XmlNodeList xmlNodeList = xSolutionElement.SelectNodes("@SolutionId | @sp:SolutionId", _xmlNamespace);
		bool flag = false;
		if (xmlNodeList != null)
		{
			foreach (XmlNode item in xmlNodeList)
			{
				string namespaceOfPrefix = item.GetNamespaceOfPrefix(item.Prefix);
				if (!string.IsNullOrEmpty(namespaceOfPrefix) && namespaceOfPrefix.Equals("http://schemas.microsoft.com/sharepoint/"))
				{
					if (flag)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
					}
					_solutionId = item.Value;
					flag = true;
				}
			}
		}
		if (flag)
		{
			Guid solutionId = new Guid(_solutionId);
			double resourceValue = 0.0;
			bool resourceQuotaExceeded = true;
			SPUserCodeSolutionPackage.GetSolutionInfo(_spWeb.Site, null, solutionId, SPSolutionLevel.Active, out _solutionHash, out _solutionValidatorsHash, out _solutionValidationErrorUrl, out _solutionValidationErrorMessage, out resourceValue, out resourceQuotaExceeded);
		}
	}

	private void QualifyTypeName(XmlNode xnode)
	{
		xnode.Value = _type.AssemblyQualifiedName;
	}

	protected virtual void ProcessDwpFile()
	{
		ProcessNodes(ProcessWebPartID, CreateXPathExp(null, "__WebPartId"), deleteProcessedNodes: true);
		ProcessNodes(ReadAssembly, CreateXPathExp("Assembly"), deleteProcessedNodes: true);
		ProcessNodes(ReadTypeName, CreateXPathExp("TypeName"), deleteProcessedNodes: true);
		ProcessNodes(ReadIsIncludedFilter, CreateXPathExp("IsIncludedFilter"), deleteProcessedNodes: true);
	}

	private void ProcessWebPartFile()
	{
		ProcessNodes(ParseTypeName, CreateXPathExp(ParentNode.MetaData, "type", "name"), deleteProcessedNodes: false);
		ProcessNodes(ReadImportErrorMessage, CreateXPathExp(ParentNode.MetaData, "importErrorMessage"), deleteProcessedNodes: false);
		ProcessNodes(ReadSolutiondId, CreateXPathExp(ParentNode.MetaData, "sp", "Solution", null), deleteProcessedNodes: false);
	}

	private void ReadMissingAssembly(XmlNode xnode)
	{
		if (xnode.InnerText != null && xnode.InnerText.Length != 0)
		{
			_missingAssembly = xnode.InnerText;
			if (_missingAssembly.Length > 1024)
			{
				_missingAssembly = _missingAssembly.Substring(0, 1024);
			}
		}
		else
		{
			_missingAssembly = WebPartPageResource.GetString("DefaultMissingAssemblyError", _assemblyName);
		}
	}

	private void CreateWebPart(bool clearConnections)
	{
		try
		{
			bool flag = ImportExtension.WebPart == _extension;
			if (flag)
			{
				ProcessWebPartFile();
			}
			else
			{
				ProcessDwpFile();
				if (_assembly == null)
				{
					if (_assemblyName == null)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("NullAssemblyName"));
					}
					if (_assemblyName.Length == 0)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("EmptyAssemblyName"));
					}
				}
			}
			if (_typeName == null)
			{
				string s = ((!flag) ? WebPartPageResource.GetString("NullTypeName", "TypeName", "dwp") : WebPartPageResource.GetString("NullTypeName", "type", "webpart"));
				throw new WebPartPageUserException(s);
			}
			if (_typeName.Length == 0)
			{
				string name = ((!flag) ? WebPartPageResource.GetString("EmptyTypeName", "TypeName", "dwp") : WebPartPageResource.GetString("EmptyTypeName", "type", "webpart"));
				throw new WebPartPageUserException(WebPartPageResource.GetString(name));
			}
			if (null == _assembly)
			{
				if (!string.IsNullOrEmpty(_solutionId))
				{
					_webPart = SPUserCodeWebPartRemoteExecutionHelper.ImportUserCodeWebPart(solutionId: new Guid(_solutionId), web: _spWeb, manager: _manager, solutionHash: _solutionHash, solutionValidatorsHash: _solutionValidatorsHash, solutionValidationErrorUrl: _solutionValidationErrorUrl, solutionValidationErrorMessage: _solutionValidationErrorMessage, webPartXml: _webPartXml);
					if (_webPart == null)
					{
						if (string.IsNullOrEmpty(_errorMessage))
						{
							_errorMessage = WebPartPageResource.GetString("DefaultImportErrorMessage");
						}
						throw new WebPartPageUserException(_errorMessage);
					}
					return;
				}
				try
				{
					if (SafeControlCheckEnabled)
					{
						_assembly = SPAssemblyLoader.LoadForObjectModel(_spWeb.Site, _assemblyName);
					}
					else
					{
						_assembly = SPAssemblyLoader.Load(_assemblyName);
					}
				}
				catch
				{
				}
			}
			int num = _typeName.IndexOf(',');
			bool flag2 = num > -1;
			if (flag2 && null != _assembly)
			{
				_typeName = _typeName.Substring(0, num);
			}
			_type = GetTypeForObjectModel(_assembly, _typeName);
			if (null == _assembly && null != _type)
			{
				_assembly = _type.Assembly;
			}
			if (null == _assembly)
			{
				ProcessNodes(ReadMissingAssembly, CreateXPathExp("MissingAssembly"), deleteProcessedNodes: false);
				if (!string.IsNullOrEmpty(_missingAssembly))
				{
					throw new WebPartPageUserException(_missingAssembly);
				}
				if (!string.IsNullOrEmpty(_importErrorMessage))
				{
					throw new WebPartPageUserException(_importErrorMessage);
				}
				throw new WebPartPageUserException(WebPartPageResource.GetString("DefaultImportErrorMessage"));
			}
			if (null == _type)
			{
				throw new SafeControls.UnsafeControlException();
			}
			if (SafeControlCheckEnabled)
			{
				string unsafeErrorMessage = null;
				if (!_spWeb.SafeControls.IsSafeControl(_spWeb.IsAppWeb, _type, out unsafeErrorMessage))
				{
					throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage));
				}
				if (!_spWeb.AllowContributorsToEditScriptableParts && !_spWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) && !_spWeb.SafeControls.SafeAgainstScript(_type, out unsafeErrorMessage))
				{
					throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage));
				}
			}
			if (flag)
			{
				if (_type != null && SPWebPartManager.GetEffectiveWebPartType(_type, SerializationTarget.Export) != EffectiveWebPartType.AspNet)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartFormatInvalidForType"));
				}
				if (!flag2)
				{
					ProcessNodes(QualifyTypeName, CreateXPathExp(ParentNode.MetaData, "type", "name"), deleteProcessedNodes: false);
				}
				foreach (XmlNode item in _xmlDocument.DocumentElement.SelectNodes(CreateXPathExp(ParentNode.Data, "property"), _xmlNamespace))
				{
					XmlAttribute xmlAttribute = item.Attributes["name"];
					if (item.NodeType != XmlNodeType.Element || xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value) || string.IsNullOrEmpty(item.InnerText) || string.Compare(xmlAttribute.Value, "Title", StringComparison.Ordinal) == 0 || string.Compare(xmlAttribute.Value, "Description", StringComparison.Ordinal) == 0 || string.Compare(xmlAttribute.Value, "ImportErrorMessage", StringComparison.Ordinal) == 0 || !item.InnerText.Contains("$Resources"))
					{
						continue;
					}
					MemberInfo[] member = _type.GetMember(xmlAttribute.Value);
					if (member.Length != 0)
					{
						PropertyInfo element = (PropertyInfo)member[0];
						MultilingualAttribute multilingualAttribute = Attribute.GetCustomAttribute(element, typeof(MultilingualAttribute), inherit: true) as MultilingualAttribute;
						if (multilingualAttribute == null)
						{
							item.InnerText = SPUtility.GetLocalizedString(item.InnerText, null, _spWeb.Language);
						}
					}
				}
				_webPartXml = _xmlDocument.DocumentElement.OuterXml;
				using StringReader input = new StringReader(_webPartXml);
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				_zoneID = "TopZone";
				try
				{
					SPAssemblyLoader.SetSiteForAssemblyResolveEvent(_spWeb.Site);
					_webPart = _manager.ImportWebPartBase(xmlTextReader, _importErrorMessage);
					return;
				}
				finally
				{
					SPAssemblyLoader.SetSiteForAssemblyResolveEvent(null);
				}
			}
			if (_type == typeof(ListViewWebPart))
			{
				_xmlNamespace.AddNamespace("lvwp", "http://schemas.microsoft.com/WebPart/v2/ListView");
				foreach (XmlNode item2 in _xmlDocument.DocumentElement.SelectNodes(CreateXPathExpHelper("wp", "WebPart") + "/lvwp:ViewFlag", _xmlNamespace))
				{
					RemoveNode(item2);
				}
				XmlNode xmlNode2 = _xmlDocument.DocumentElement.SelectSingleNode(CreateXPathExpHelper("wp", "WebPart") + "/lvwp:ListViewXml", _xmlNamespace);
				if (xmlNode2 == null && ListViewGuid != null)
				{
					XmlElement xmlElement = _xmlDocument.CreateElement("ListViewXml", "http://schemas.microsoft.com/WebPart/v2/ListView");
					_spWeb.Request.GetUncustomizedDefaultView(_spWeb.Url, ListViewGuid, out var pbstrXml);
					xmlElement.InnerText = pbstrXml;
					_xmlDocument.DocumentElement.AppendChild(xmlElement);
				}
				_xmlNamespace.RemoveNamespace("lvwp", "http://schemas.microsoft.com/WebPart/v2/ListView");
			}
			if (SafeControlCheckEnabled)
			{
				TypeCacheEntry typeCacheEntry = _spWeb.TypeCache[_type, _spWeb.IsAppWeb, !SafeControlCheckEnabled];
				_xmlNamespace.AddNamespace("wpunknownprop", "http://schemas.microsoft.com/WebPart/Unknown");
				foreach (XmlNode item3 in _xmlDocument.DocumentElement.SelectNodes(CreateXPathExpHelper("wp", "WebPart") + "/wpunknownprop:*", _xmlNamespace))
				{
					if (item3.NodeType == XmlNodeType.Element && typeCacheEntry.Namespaces[item3.LocalName.ToLower(CultureInfo.InvariantCulture)] is TypeCacheEntry.PropertyMapping propertyMapping)
					{
						XmlElement xmlElement2 = _xmlDocument.CreateElement(propertyMapping.PropertyName, propertyMapping.Namespace);
						xmlElement2.InnerText = item3.InnerText;
						item3.ParentNode.ReplaceChild(xmlElement2, item3);
					}
				}
				_xmlNamespace.RemoveNamespace("wpunknownprop", "http://schemas.microsoft.com/WebPart/Unknown");
			}
			foreach (XmlNode item4 in _xmlDocument.DocumentElement.SelectNodes(CreateXPathExpHelper("wp", "WebPart") + "/*", _xmlNamespace))
			{
				if (item4.NodeType != XmlNodeType.Element || string.IsNullOrEmpty(item4.InnerText) || string.Compare(item4.LocalName, "Title", StringComparison.Ordinal) == 0 || string.Compare(item4.LocalName, "Description", StringComparison.Ordinal) == 0 || string.Compare(item4.LocalName, "ImportErrorMessage", StringComparison.Ordinal) == 0 || !item4.InnerText.Contains("$Resources"))
				{
					continue;
				}
				MemberInfo[] member2 = _type.GetMember(item4.LocalName);
				if (member2.Length != 0)
				{
					PropertyInfo element2 = (PropertyInfo)member2[0];
					MultilingualAttribute multilingualAttribute2 = Attribute.GetCustomAttribute(element2, typeof(MultilingualAttribute), inherit: true) as MultilingualAttribute;
					if (multilingualAttribute2 == null)
					{
						item4.InnerText = SPUtility.GetLocalizedString(item4.InnerText, null, _spWeb.Language);
					}
				}
			}
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			_xmlDocument.WriteTo(w);
			string s2 = stringWriter.ToString();
			if (!SafeControlCheckEnabled)
			{
				XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(s2));
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				XmlSerializer xmlSerializer = _spWeb.TypeCache[_type, _spWeb.IsAppWeb, !SafeControlCheckEnabled].XmlSerializer;
				_webPart = (WebPart)xmlSerializer.Deserialize(xmlTextReader2);
				WebPart.DoPostDeserializationTasks((WebPart)_webPart, _manager, null, null);
			}
			else
			{
				_webPart = WebPart.Parse(s2, _type, null, _spWeb);
			}
			ImportPostProcess(clearConnections);
		}
		catch (Exception ex)
		{
			if (_assemblyName == null)
			{
				ULS.SendTraceTag(946615396u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error importing WebPart. {0}", ex.Message);
			}
			else if (_typeName == null)
			{
				ULS.SendTraceTag(946615397u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error importing WebPart. Assembly {0}. {1}", (_assemblyName != null) ? _assemblyName : string.Empty, ex.Message);
			}
			else
			{
				ULS.SendTraceTag(946615398u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error importing WebPart. Assembly {0}, TypeName. {1}. {2}", (_assemblyName != null) ? _assemblyName : string.Empty, (_typeName != null) ? _typeName : string.Empty, ex.Message);
			}
			throw;
		}
	}

	private Type GetTypeForObjectModel(Assembly assembly, string typeName)
	{
		return GetTypeForObjectModel(assembly, typeName, _spWeb, SafeControlCheckEnabled);
	}

	internal static Type GetTypeForObjectModel(Assembly assembly, string typeName, SPWeb spWeb, bool safeControlEnabled)
	{
		Type type;
		if (null == assembly)
		{
			type = Type.GetType(typeName);
			if (null == type)
			{
				type = BuildManager.GetType(typeName, throwOnError: false);
			}
			if (null == type)
			{
				type = ((!safeControlEnabled) ? SPAssemblyLoader.GetTypeForBinAssembly(spWeb.Site, typeName) : spWeb.SafeControls.GetTypeFromSafeAssembly(typeName));
			}
		}
		else
		{
			type = assembly.GetType(typeName, throwOnError: false, ignoreCase: true);
		}
		return type;
	}

	private void ImportPostProcess(bool clearConnections)
	{
		if (_webPart is WebPart webPart)
		{
			if (_isIncludedFilterValue != null)
			{
				webPart.AuthorizationFilter = _isIncludedFilterValue;
			}
			if (clearConnections)
			{
				webPart.Connections = string.Empty;
				webPart.ConnectionID = Guid.Empty;
			}
		}
		if (_webPart is ListViewWebPart listViewWebPart)
		{
			listViewWebPart.ViewGuid = ListViewGuid;
		}
	}

	internal static WebPartImporter Import(SPWebPartManager manager, XmlReader reader, bool clearConnections, SPWeb spWeb)
	{
		return Import(manager, reader, clearConnections, (spWeb == null) ? null : new Uri(spWeb.DefaultUrl), spWeb);
	}

	internal static WebPartImporter Import(SPWebPartManager manager, XmlReader reader, bool clearConnections, Uri webPartPageUri, SPWeb spWeb)
	{
		if (manager != null && spWeb != null && manager != spWeb.WebPartManager)
		{
			throw new ArgumentException();
		}
		WebPartImporter webPartImporter = new WebPartImporter(manager, reader, webPartPageUri, spWeb);
		webPartImporter.CreateWebPart(clearConnections);
		return webPartImporter;
	}

	internal static WebPartImporter ImportFromNamespace(SPWebPartManager manager, string webPartXml, bool clearConnections, Type type, SPWeb spWeb)
	{
		if (manager != null && spWeb != null && manager != spWeb.WebPartManager)
		{
			throw new ArgumentException();
		}
		StringReader input = new StringReader(webPartXml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		WebPartImporter webPartImporter = new WebPartImporter(manager, xmlTextReader, type.Assembly, type.FullName, spWeb);
		webPartImporter.CreateWebPart(clearConnections);
		return webPartImporter;
	}

	private static XmlDocument CreateXdoc(XmlReader reader)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.Load(reader);
		}
		catch
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (documentElement.NamespaceURI == "urn:schemas-microsoft-com:webpart:")
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("OldNamespaceError"));
		}
		if (!string.IsNullOrEmpty(documentElement.NamespaceURI) && documentElement.NamespaceURI != "http://schemas.microsoft.com/WebPart/v2")
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownNamespace"));
		}
		return xmlDocument;
	}

	public string CreateDwp()
	{
		if (ImportedWebPart is WebPart)
		{
			WebPart webPart = ImportedWebPart as WebPart;
			string text = webPart.WriteXml();
			string value = string.Format("<{0}>{1}</{2}><{3}>{4}</{5}>", "Assembly", AssemblyName, "Assembly", "TypeName", TypeName, "TypeName");
			return text.Insert(text.IndexOf("</WebPart>"), value);
		}
		return null;
	}
}
