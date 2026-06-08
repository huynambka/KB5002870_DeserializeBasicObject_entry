using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

public sealed class RegisterDirectiveManager : IRegisterDirectiveService, IWebRegisterDirectiveManager
{
	private IServiceProvider _serviceProvider;

	private IWebDocument _document;

	private TopLevelRegisterDirectiveCollection _allDirectives;

	private RegisterDirectiveCollection _implicitDirectives;

	private RegisterDirectiveCollection _configDirectives;

	private Exception _configException;

	private RegisterDirectiveCollection _pageDirectives;

	private RegisterDirectiveCollection _defaultASPDirectives;

	private RegisterDirectiveCollection _controlSerializerAddedRegisterDirectives;

	private ITypeResolutionService _typeResolutionService;

	internal Action<string> RegisterDirectiveValidator { get; set; }

	public TopLevelRegisterDirectiveCollection AllDirectives
	{
		get
		{
			if (_allDirectives == null)
			{
				_allDirectives = new TopLevelRegisterDirectiveCollection(this);
				_allDirectives.Merge(ImplicitDirectives, mergeUserControlDuplicates: true);
			}
			return _allDirectives;
		}
	}

	private RegisterDirectiveCollection ConfigDirectives
	{
		get
		{
			if (_configDirectives == null)
			{
				_configDirectives = new RegisterDirectiveCollection();
				UpdateConfigDirectives();
			}
			return _configDirectives;
		}
	}

	public RegisterDirectiveCollection PageDirectives
	{
		get
		{
			if (_pageDirectives == null)
			{
				_pageDirectives = new RegisterDirectiveCollection();
			}
			return _pageDirectives;
		}
	}

	RegisterDirectiveCollection IRegisterDirectiveService.DefaultASPDirectives
	{
		get
		{
			if (_defaultASPDirectives == null)
			{
				_defaultASPDirectives = GetDefaultASPDirectives(_serviceProvider);
			}
			return _defaultASPDirectives;
		}
	}

	bool IRegisterDirectiveService.ConfigHasErrors => _configException != null;

	private RegisterDirectiveCollection ImplicitDirectives
	{
		get
		{
			if (_implicitDirectives == null)
			{
				_implicitDirectives = GetDefaultASPDirectives(_serviceProvider);
				RegisterDirective registerDirective = new RegisterDirective(_serviceProvider, "mobile", "System.Web.UI.MobileControls", typeof(MobileControl).Module.Assembly.FullName, null, null, persisted: true, isImplicit: true);
				_implicitDirectives.Add(registerDirective);
			}
			return _implicitDirectives;
		}
	}

	public RegisterDirectiveCollection ControlSerializerAddedRegisterDirectives
	{
		get
		{
			if (_controlSerializerAddedRegisterDirectives == null)
			{
				_controlSerializerAddedRegisterDirectives = new RegisterDirectiveCollection();
			}
			return _controlSerializerAddedRegisterDirectives;
		}
	}

	private ITypeResolutionService TypeResolutionService
	{
		get
		{
			if (_typeResolutionService == null)
			{
				_typeResolutionService = _serviceProvider.GetService(typeof(ITypeResolutionService)) as ITypeResolutionService;
			}
			return _typeResolutionService;
		}
	}

	public RegisterDirectiveCollection Directives => AllDirectives;

	public RegisterDirectiveCollection DefaultASPDirectives
	{
		get
		{
			if (_defaultASPDirectives == null)
			{
				_defaultASPDirectives = GetDefaultASPDirectives(_serviceProvider);
			}
			return _defaultASPDirectives;
		}
	}

	public RegisterDirectiveManager()
	{
	}

	public RegisterDirectiveManager(IServiceProvider serviceProvider, IWebDocument webDocument)
	{
		_document = webDocument;
		_serviceProvider = serviceProvider;
	}

	internal void InitializeInternal(IServiceProvider serviceProvider, IWebDocument webDocument)
	{
		if (_serviceProvider is HostServiceProviderWrapper hostServiceProviderWrapper)
		{
			((IDisposable)hostServiceProviderWrapper).Dispose();
		}
		_document = webDocument;
		_serviceProvider = serviceProvider;
	}

	public void Dispose()
	{
		if (_serviceProvider is HostServiceProviderWrapper hostServiceProviderWrapper)
		{
			((IDisposable)hostServiceProviderWrapper).Dispose();
		}
		_serviceProvider = null;
		_typeResolutionService = null;
		if (_allDirectives != null)
		{
			((IDisposable)_allDirectives).Dispose();
			_allDirectives = null;
		}
		if (_configDirectives != null)
		{
			((IDisposable)_configDirectives).Dispose();
			_configDirectives = null;
		}
		if (_pageDirectives != null)
		{
			((IDisposable)_pageDirectives).Dispose();
			_pageDirectives = null;
		}
		if (_defaultASPDirectives != null)
		{
			((IDisposable)_defaultASPDirectives).Dispose();
			_defaultASPDirectives = null;
		}
		if (_implicitDirectives != null)
		{
			((IDisposable)_implicitDirectives).Dispose();
			_implicitDirectives = null;
		}
		if (_defaultASPDirectives != null)
		{
			((IDisposable)_defaultASPDirectives).Dispose();
			_defaultASPDirectives = null;
		}
		if (_controlSerializerAddedRegisterDirectives != null)
		{
			((IDisposable)_controlSerializerAddedRegisterDirectives).Dispose();
			_controlSerializerAddedRegisterDirectives = null;
		}
	}

	public static RegisterDirectiveCollection GetDefaultASPDirectives(IServiceProvider serviceProvider)
	{
		RegisterDirectiveCollection registerDirectiveCollection = new RegisterDirectiveCollection();
		RegisterDirective registerDirective = new RegisterDirective(serviceProvider, "asp", "System.Web.UI.WebControls", typeof(WebControl).Module.Assembly.FullName, null, null, persisted: true, isImplicit: true);
		registerDirectiveCollection.Add(registerDirective);
		RegisterDirective registerDirective2 = new RegisterDirective(serviceProvider, "asp", "System.Web.UI.WebControls.WebParts", typeof(WebPart).Module.Assembly.FullName, null, null, persisted: true, isImplicit: false);
		registerDirectiveCollection.Add(registerDirective2);
		RegisterDirective registerDirective3 = new RegisterDirective(serviceProvider, "asp", "System.Web.UI", typeof(ScriptManager).Module.Assembly.FullName, null, null, persisted: true, isImplicit: false);
		registerDirectiveCollection.Add(registerDirective3);
		return registerDirectiveCollection;
	}

	private void UpdateConfigDirectives()
	{
		_configDirectives.Clear();
		_configException = null;
		try
		{
			IWebApplication webApplication = (IWebApplication)_serviceProvider.GetService(typeof(IWebApplication));
			if (webApplication == null)
			{
				return;
			}
			Configuration configuration = null;
			try
			{
				configuration = webApplication.OpenWebConfiguration(isReadOnly: true);
			}
			catch (Exception configException)
			{
				_configException = configException;
			}
			if (configuration == null)
			{
				return;
			}
			PagesSection pagesSection = (PagesSection)configuration.GetSection("system.web/pages");
			if (pagesSection == null)
			{
				return;
			}
			foreach (TagPrefixInfo control in pagesSection.Controls)
			{
				new Dictionary<string, string>();
				RegisterDirective registerDirective = new RegisterDirective(_serviceProvider, control.TagPrefix, control.Namespace, control.Assembly, control.TagName, control.Source, persisted: true, isImplicit: false);
				_configDirectives.Add(registerDirective);
			}
		}
		catch (Exception configException2)
		{
			_configException = configException2;
		}
	}

	internal RegisterDirective EnsureCustomControlRegisterDirective(Type controlType)
	{
		string ns = null;
		string asmName = null;
		GetNamespaceAndAssemblyFromType(controlType, out ns, out asmName);
		string text = null;
		RegisterDirective registerDirective = FindCustomControlDirective(ns, asmName);
		if (registerDirective != null)
		{
			text = registerDirective.TagPrefix;
		}
		if (text == null || text.Length <= 0)
		{
			object[] customAttributes = controlType.Module.Assembly.GetCustomAttributes(typeof(TagPrefixAttribute), inherit: true);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				TagPrefixAttribute tagPrefixAttribute = (TagPrefixAttribute)customAttributes[i];
				if (string.Compare(tagPrefixAttribute.NamespaceName, ns, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					text = tagPrefixAttribute.TagPrefix;
					break;
				}
			}
			if (text == null || text.Length <= 0)
			{
				text = GetNextTagPrefix("cc");
			}
			try
			{
				registerDirective = new RegisterDirective(_serviceProvider, text, ns, asmName, null, null, persisted: false, isImplicit: false);
				AllDirectives.Add(registerDirective);
				_document.AddCustomControlRegisterDirective(text, ns, asmName);
			}
			catch (Exception)
			{
			}
		}
		return registerDirective;
	}

	internal RegisterDirective EnsureUserControlRegisterDirective(string tagName, string src)
	{
		RegisterDirective registerDirective = FindUserControlDirective(tagName, src);
		if (registerDirective == null)
		{
			string nextTagPrefix = GetNextTagPrefix("uc");
			registerDirective = new RegisterDirective(_serviceProvider, nextTagPrefix, null, null, tagName, src, persisted: false, isImplicit: false);
			AllDirectives.Add(registerDirective);
			_document.AddUserControlRegisterDirective(nextTagPrefix, tagName, src);
		}
		return registerDirective;
	}

	internal Type GetCustomControlType(string tagPrefix, string typeName)
	{
		Type result = null;
		TagPrefixRegisterDirectiveCollection tagPrefixRegisterDirectiveCollection = null;
		tagPrefixRegisterDirectiveCollection = AllDirectives.TagPrefixDirectives(tagPrefix);
		if (tagPrefixRegisterDirectiveCollection != null)
		{
			result = tagPrefixRegisterDirectiveCollection.GetCustomControlType(typeName);
		}
		return result;
	}

	internal TagPrefixRegisterDirectiveCollection GetRegisterDirectivesForTagPrefix(string tagPrefix)
	{
		return AllDirectives.TagPrefixDirectives(tagPrefix);
	}

	internal string GetRegisterDirectivesHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		AllDirectives.GetHtml(stringWriter, includeCodeAssembly: false, includeImplicit: false);
		string text = stringWriter.ToString();
		if (RegisterDirectiveValidator != null)
		{
			RegisterDirectiveValidator(text);
		}
		return text;
	}

	internal ICollection GetRegisterDirectivesHtmlCollection()
	{
		ICollection htmlCollection = AllDirectives.GetHtmlCollection();
		if (RegisterDirectiveValidator != null)
		{
			foreach (string item in htmlCollection)
			{
				RegisterDirectiveValidator(item);
			}
		}
		return htmlCollection;
	}

	private string GetUserControlPathHelper(RegisterDirectiveCollection registerDirectives, string tagPrefix, string tagName)
	{
		string text = null;
		if (registerDirectives != null)
		{
			foreach (RegisterDirective registerDirective in registerDirectives)
			{
				if (registerDirective.IsUserControl && string.Compare(tagName, registerDirective.TagName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					if (text != null)
					{
						text = null;
						break;
					}
					text = registerDirective.Src;
				}
			}
		}
		return text;
	}

	internal string GetUserControlPath(string tagPrefix, string tagName)
	{
		return GetUserControlPathHelper(AllDirectives.TagPrefixDirectives(tagPrefix), tagPrefix, tagName);
	}

	private string GetTagPrefixHelper(RegisterDirectiveCollection registerDirectives, string typeNamespace, string assembly)
	{
		string result = string.Empty;
		if (typeNamespace == null || assembly == null || registerDirectives == null)
		{
			return result;
		}
		foreach (RegisterDirective registerDirective in registerDirectives)
		{
			if (registerDirective.IsCustomControl && string.Compare(typeNamespace, registerDirective.Namespace, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(assembly, registerDirective.Assembly, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				result = registerDirective.TagPrefix;
				break;
			}
		}
		return result;
	}

	internal string GetTagPrefix(string typeNamespace, string assembly)
	{
		return GetTagPrefixHelper(AllDirectives, typeNamespace, assembly);
	}

	private string GetTagPrefixHelper(RegisterDirectiveCollection registerDirectives, Type objectType)
	{
		string result = null;
		string asmName = null;
		string ns = null;
		if (GetNamespaceAndAssemblyFromType(objectType, out ns, out asmName))
		{
			result = GetTagPrefixHelper(registerDirectives, ns, asmName);
		}
		return result;
	}

	internal string GetTagPrefix(Type objectType)
	{
		return GetTagPrefixHelper(AllDirectives, objectType);
	}

	internal Type GetUserControlType(string tagPrefix, string tagName)
	{
		return typeof(UserControl);
	}

	internal void UpdateRegisterDirectives(int registerDirectiveCount, int[] attributeCounts, int totalAttributeCount, int[] attributeIDs, string[] attributeValues)
	{
		if (_allDirectives == null)
		{
			_allDirectives = new TopLevelRegisterDirectiveCollection(this);
		}
		else
		{
			_allDirectives.Clear();
		}
		_allDirectives.Merge(ImplicitDirectives, mergeUserControlDuplicates: true);
		_allDirectives.Merge(ConfigDirectives, mergeUserControlDuplicates: false);
		if (registerDirectiveCount == 0)
		{
			return;
		}
		int i = 0;
		for (int j = 0; j < registerDirectiveCount; j++)
		{
			int num = attributeCounts[j];
			string tagPrefix = null;
			string typeNamespace = null;
			string assemblyName = null;
			string tagName = null;
			string src = null;
			for (int num2 = i; i < num2 + num; i++)
			{
				int num3 = attributeIDs[i];
				string text = attributeValues[i];
				switch (num3)
				{
				case 4096:
					tagPrefix = text;
					break;
				case 4097:
					typeNamespace = text;
					break;
				case 4098:
					assemblyName = text;
					break;
				case 4099:
					tagName = text;
					break;
				case 4100:
					src = text;
					break;
				}
			}
			RegisterDirective registerDirective = new RegisterDirective(_serviceProvider, tagPrefix, typeNamespace, assemblyName, tagName, src, persisted: true, isImplicit: false);
			PageDirectives.Add(registerDirective);
		}
		_allDirectives.Merge(PageDirectives, mergeUserControlDuplicates: false);
	}

	internal void UpdateControlSerializerAddedRegisterDirectives(string tagPrefix, string typeNamespace, string assembly, string tagName, string src)
	{
		RegisterDirective registerDirective = new RegisterDirective(_serviceProvider, tagPrefix, typeNamespace, assembly, tagName, src, persisted: false, isImplicit: false);
		ControlSerializerAddedRegisterDirectives.Add(registerDirective);
	}

	void IWebRegisterDirectiveManager.Destroy()
	{
		Dispose();
	}

	void IWebRegisterDirectiveManager.Initialize(IWebDocument webDocument, IOleServiceProvider serviceProvider)
	{
		_document = webDocument;
		_serviceProvider = new HostServiceProviderWrapper(serviceProvider, webDocument);
	}

	void IWebRegisterDirectiveManager.GetRegisterDirectiveFromConfig(int index, out int[] attributeIDs, out string[] attributeValues)
	{
		RegisterDirective directive = ConfigDirectives.GetDirective(index);
		List<int> list = new List<int>();
		List<string> list2 = new List<string>();
		if (directive != null)
		{
			if (!string.IsNullOrEmpty(directive.TagPrefix))
			{
				list.Add(4096);
				list2.Add(directive.TagPrefix);
			}
			if (!string.IsNullOrEmpty(directive.TagName))
			{
				list.Add(4099);
				list2.Add(directive.TagName);
			}
			if (!string.IsNullOrEmpty(directive.Src))
			{
				list.Add(4100);
				list2.Add(directive.Src);
			}
			if (!string.IsNullOrEmpty(directive.Assembly))
			{
				list.Add(4098);
				list2.Add(directive.Assembly);
			}
			if (!string.IsNullOrEmpty(directive.Namespace))
			{
				list.Add(4097);
				list2.Add(directive.Namespace);
			}
		}
		attributeIDs = new int[list.Count];
		attributeValues = new string[list2.Count];
		for (int i = 0; i < list.Count; i++)
		{
			attributeIDs[i] = list[i];
			attributeValues[i] = list2[i];
		}
	}

	int IWebRegisterDirectiveManager.GetRegisterDirectiveFromConfigCount()
	{
		return ConfigDirectives.GetDirectiveCount();
	}

	string IWebRegisterDirectiveManager.GetCaseSensitiveTagName(string tagPrefix, string tagName)
	{
		string result = tagName;
		if (!string.IsNullOrEmpty(tagName) && !string.IsNullOrEmpty(tagPrefix))
		{
			Type type = null;
			type = GetCustomControlType(tagPrefix, tagName);
			if (type != null)
			{
				result = type.Name;
			}
		}
		return result;
	}

	void IWebRegisterDirectiveManager.UpdateRegisterDirectives(int registerDirectiveCount, int[] attributeCounts, int totalAttributeCount, int[] attributeIDs, string[] attributeValues)
	{
		UpdateRegisterDirectives(registerDirectiveCount, attributeCounts, totalAttributeCount, attributeIDs, attributeValues);
	}

	private RegisterDirective FindCustomControlDirective(string typeNamespace, string assembly)
	{
		if (typeNamespace != null && assembly != null && typeNamespace.Length > 0 && assembly.Length > 0)
		{
			foreach (RegisterDirective allDirective in AllDirectives)
			{
				if (allDirective.IsCustomControl && !allDirective.IsUserControl && string.Compare(typeNamespace, allDirective.Namespace, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(assembly, allDirective.Assembly, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return allDirective;
				}
			}
		}
		return null;
	}

	private RegisterDirective FindUserControlDirective(string tagName, string src)
	{
		if (tagName != null && src != null && tagName.Length > 0 && src.Length > 0)
		{
			foreach (RegisterDirective allDirective in AllDirectives)
			{
				if (allDirective.IsUserControl && !allDirective.IsCustomControl && string.Compare(tagName, allDirective.TagName, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(src, allDirective.Src, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return allDirective;
				}
			}
		}
		return null;
	}

	private string GetNextTagPrefix(string prefix)
	{
		int num = 0;
		string text = null;
		do
		{
			num++;
			text = prefix + num.ToString(CultureInfo.InvariantCulture);
		}
		while (AllDirectives.TagPrefixDirectives(text) != null);
		return text;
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
			if (ns != null && ns.Length > 0 && asmName != null && asmName.Length > 0)
			{
				return true;
			}
		}
		ns = null;
		asmName = null;
		return false;
	}

	internal Type GetType(string typeName)
	{
		return TypeResolutionService.GetType(typeName, throwOnError: false, ignoreCase: true);
	}
}
