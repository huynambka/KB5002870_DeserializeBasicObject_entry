using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.MobileControls;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[ClassInterface(ClassInterfaceType.None)]
[Guid("AF621CB2-6853-449F-A740-370ABF65EEB3")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
public sealed class TypeResolutionService : ITypeResolutionService, IFPACItemTypeResolutionService, ITypeDiscoveryService, IReflect
{
	private class AssemblyInfo
	{
		private TypeResolutionService _typeResolutionService;

		private IFPACItemTypeResolutionSite _site;

		private AssemblyName _assemblyName;

		private Assembly _assembly;

		private string _path;

		private bool _loadFailed;

		private object _isCodeAssembly;

		public Assembly Assembly => _assembly;

		public string Path => _path;

		public bool IsCodeAssembly
		{
			get
			{
				if (_isCodeAssembly == null && _site != null)
				{
					try
					{
						string name = _assemblyName.Name;
						_isCodeAssembly = _site.IsCodeDirectoryAssembly(name);
					}
					catch (Exception)
					{
					}
				}
				return (bool)_isCodeAssembly;
			}
		}

		public AssemblyInfo(TypeResolutionService typeResolutionService, IFPACItemTypeResolutionSite site, AssemblyName assemblyName, Assembly assembly, string path)
		{
			_typeResolutionService = typeResolutionService;
			_site = site;
			_assemblyName = assemblyName;
			_assembly = assembly;
			_path = path;
			_loadFailed = false;
			_isCodeAssembly = null;
		}

		public Assembly EnsureAssemblyLoaded()
		{
			if (_assembly == null && !_loadFailed)
			{
				_typeResolutionService.BlockingGetAssemblyRecursion = true;
				try
				{
					if (_assemblyName != null)
					{
						if (_assemblyName.Name != null && _assemblyName.Version != null && _assemblyName.GetPublicKeyToken() != null && _assemblyName.CultureInfo != null)
						{
							AssemblyName assemblyName = (AssemblyName)_assemblyName.Clone();
							assemblyName.CodeBase = null;
							Assembly assembly = null;
							try
							{
								assembly = Assembly.Load(assemblyName.FullName);
							}
							catch
							{
							}
							if (assembly != null && assembly.GlobalAssemblyCache)
							{
								_assembly = assembly;
							}
						}
						if (_assembly == null)
						{
							if (IsLocalAssemblyPath(_path))
							{
								_assembly = Assembly.LoadFile(_path);
							}
							else
							{
								_assembly = Assembly.LoadFrom(_path);
							}
						}
					}
				}
				catch
				{
				}
				finally
				{
					_typeResolutionService.BlockingGetAssemblyRecursion = false;
				}
				if (_assembly == null)
				{
					_loadFailed = true;
				}
			}
			return _assembly;
		}
	}

	private class TypeCache
	{
		private Hashtable _cachedTypes;

		private Hashtable _cachedTypesInsensitive;

		public void Add(string name, Type type)
		{
			EnsureCachesCreated();
			try
			{
				_cachedTypes[name] = type;
				_cachedTypesInsensitive[name] = type;
			}
			catch
			{
			}
		}

		private void EnsureCachesCreated()
		{
			if (_cachedTypes == null && _cachedTypesInsensitive == null)
			{
				_cachedTypes = new Hashtable();
				_cachedTypesInsensitive = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
				PreFillCache();
			}
		}

		public Type Get(string name, bool ignoreCase)
		{
			EnsureCachesCreated();
			Type type = null;
			if (ignoreCase)
			{
				return (Type)_cachedTypesInsensitive[name];
			}
			return (Type)_cachedTypes[name];
		}

		public void Clear()
		{
			if (_cachedTypes != null && _cachedTypesInsensitive != null)
			{
				_cachedTypes.Clear();
				_cachedTypesInsensitive.Clear();
				PreFillCache();
			}
		}

		private void PreFillCache()
		{
			Add(typeof(Page).FullName, typeof(Page));
			Add(typeof(Page).AssemblyQualifiedName, typeof(Page));
			Add(typeof(WebFormDesigner).FullName, typeof(WebFormDesigner));
			Add(typeof(WebFormDesigner).AssemblyQualifiedName, typeof(WebFormDesigner));
			Add(typeof(IDesigner).FullName, typeof(IDesigner));
			Add(typeof(IDesigner).AssemblyQualifiedName, typeof(IDesigner));
		}
	}

	private TypeCache _cachedTypes;

	private Hashtable _cachedAssemblyPaths;

	private Hashtable _cachedAssemblyNames;

	private IFPACItemTypeResolutionSite _site;

	private int _blockingGetAssemblyRecursion;

	private bool _blockingGetTypeRecursion;

	private bool _addingStandardAssemblies;

	private IFPACAssemblyEnumerationService _assemblyEnumerationService;

	private ITypeApplication _typeApplication;

	private IRemoteAuthoringService _remoteAuthoringService;

	private static string[] systemDesignNamespaces = new string[5] { "System.Web.UI.Design.", "System.Windows.Forms.Design.", "System.ComponentModel.Design.", "System.Data.Design.", "System.Drawing.Design." };

	private static bool Trace => false;

	internal bool BlockingGetAssemblyRecursion
	{
		get
		{
			return _blockingGetAssemblyRecursion > 0;
		}
		set
		{
			if (value)
			{
				_blockingGetAssemblyRecursion++;
				return;
			}
			_blockingGetAssemblyRecursion--;
			if (_blockingGetAssemblyRecursion < 0)
			{
				_blockingGetAssemblyRecursion = 0;
			}
		}
	}

	internal IRemoteAuthoringService RemoteAuthoringService => _remoteAuthoringService;

	private TypeCache CachedTypes
	{
		get
		{
			if (_cachedTypes == null)
			{
				_cachedTypes = new TypeCache();
			}
			return _cachedTypes;
		}
	}

	private Hashtable CachedAssemblyNames
	{
		get
		{
			if (_cachedAssemblyNames == null)
			{
				_cachedAssemblyNames = new Hashtable();
			}
			if (_cachedAssemblyNames.Count == 0)
			{
				AddStandardAssemblies();
			}
			return _cachedAssemblyNames;
		}
	}

	private Hashtable CachedAssemblyPaths
	{
		get
		{
			if (_cachedAssemblyPaths == null)
			{
				_cachedAssemblyPaths = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
			}
			if (_cachedAssemblyPaths.Count == 0)
			{
				AddStandardAssemblies();
			}
			return _cachedAssemblyPaths;
		}
	}

	Type IReflect.UnderlyingSystemType => typeof(TypeResolutionService).UnderlyingSystemType;

	public TypeResolutionService()
	{
	}

	internal TypeResolutionService(ITypeApplication typeApplication)
	{
		_typeApplication = typeApplication;
	}

	internal static string GetAbsoluteEscapedCodeBase(AssemblyName name)
	{
		string text = name.EscapedCodeBase;
		if (text != null && text.Length > 0)
		{
			Uri uri = new Uri(text);
			text = uri.LocalPath + uri.Fragment;
		}
		return text;
	}

	private void AddAssembly(string path, Assembly assembly)
	{
		try
		{
			AssemblyName assemblyName = null;
			try
			{
				assemblyName = AssemblyName.GetAssemblyName(path);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			if (assemblyName == null)
			{
				return;
			}
			AssemblyNameContainer assemblyNameContainer = new AssemblyNameContainer(assemblyName);
			if (CachedAssemblyNames[assemblyNameContainer] is AssemblyInfo assemblyInfo)
			{
				if (string.Compare(assemblyInfo.Path, path, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return;
				}
				CachedAssemblyPaths.Remove(assemblyInfo.Path);
				CachedAssemblyNames.Remove(assemblyNameContainer);
				CachedTypes.Clear();
			}
			CachedAssemblyPaths[path] = assemblyNameContainer;
			CachedAssemblyNames.Add(assemblyNameContainer, new AssemblyInfo(this, _site, assemblyName, assembly, path));
		}
		catch
		{
		}
	}

	private void AddStandardAssemblies()
	{
		if (!_addingStandardAssemblies)
		{
			try
			{
				_addingStandardAssemblies = true;
				AddAssembly(typeof(Component).Module.FullyQualifiedName);
				AddAssembly(typeof(Page).Module.FullyQualifiedName);
				AddAssembly(typeof(ControlDesigner).Module.FullyQualifiedName);
				AddAssembly(typeof(MobilePage).Module.FullyQualifiedName);
				AddAssembly(GetType().Module.FullyQualifiedName, GetType().Module.Assembly);
			}
			finally
			{
				_addingStandardAssemblies = false;
			}
		}
	}

	private void AddAssembly(string path)
	{
		AddAssembly(path, null);
	}

	private void ClearAssemblies()
	{
		CachedAssemblyPaths.Clear();
		CachedAssemblyNames.Clear();
		CachedTypes.Clear();
	}

	private AssemblyNameContainer FindBestMatchingKey(string keyToFind, Hashtable tableToSearch)
	{
		int num = 0;
		int num2 = 0;
		AssemblyNameContainer result = null;
		string text = keyToFind.ToLower(CultureInfo.InvariantCulture);
		IDictionaryEnumerator enumerator = tableToSearch.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			AssemblyNameContainer assemblyNameContainer = (AssemblyNameContainer)enumerator.Key;
			string text2 = assemblyNameContainer.Name.Name.ToLower(CultureInfo.InvariantCulture);
			if (string.Compare(text2, "system.design", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				string[] array = systemDesignNamespaces;
				foreach (string text3 in array)
				{
					if (text.StartsWith(text3.ToLower(CultureInfo.InvariantCulture)))
					{
						return assemblyNameContainer;
					}
				}
			}
			int num3 = 0;
			int num4 = 0;
			bool flag = true;
			string text4 = null;
			string text5 = null;
			string[] array2 = text2.Split('.');
			string[] array3 = array2;
			foreach (string text6 in array3)
			{
				text5 = text6 + ".";
				num3 = text.IndexOf(text5, num4);
				if (num3 >= 0)
				{
					if (num3 == num4)
					{
						text4 += text5;
					}
					num4 = num3 + text5.Length;
				}
				if (num4 >= text.Length || num3 < 0)
				{
					flag = false;
					break;
				}
			}
			if (flag && text4 != null && text4.Length >= num2)
			{
				if (text4.Length > num2)
				{
					num2 = text4.Length;
					result = assemblyNameContainer;
				}
				else if (text2.Length > num)
				{
					num = text2.Length;
					result = assemblyNameContainer;
				}
			}
		}
		return result;
	}

	Assembly ITypeResolutionService.GetAssembly(AssemblyName name)
	{
		return GetAssemblyErrorImpl(name, throwOnError: false);
	}

	Assembly ITypeResolutionService.GetAssembly(AssemblyName name, bool throwOnError)
	{
		return GetAssemblyErrorImpl(name, throwOnError);
	}

	private Assembly GetAssemblyErrorImpl(AssemblyName name, bool throwOnError)
	{
		Assembly assembly = null;
		if (!BlockingGetAssemblyRecursion)
		{
			BlockingGetAssemblyRecursion = true;
			try
			{
				assembly = GetAssemblyImpl(name);
				if (assembly == null && _site != null)
				{
					try
					{
						_site.WaitForReferencesReady();
					}
					catch
					{
						throw;
					}
				}
				if (assembly == null)
				{
					assembly = GetAssemblyImpl(name);
				}
			}
			catch (Exception ex)
			{
				if (throwOnError)
				{
					if (ex is TypeLoadException)
					{
						throw ex;
					}
					throw new TypeLoadException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.TRSAssemblyNotFound, CultureInfo.CurrentUICulture), new object[1] { name.Name }), ex);
				}
			}
			finally
			{
				BlockingGetAssemblyRecursion = false;
			}
		}
		if (assembly == null && throwOnError)
		{
			throw new TypeLoadException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.TRSAssemblyNotFound, CultureInfo.CurrentUICulture), new object[1] { name.Name }));
		}
		return assembly;
	}

	private Assembly GetAssemblyImpl(AssemblyName name)
	{
		Assembly assembly = null;
		AssemblyNameContainer assemblyNameContainer = new AssemblyNameContainer(name);
		if (CachedAssemblyNames[assemblyNameContainer] is AssemblyInfo assemblyInfo)
		{
			assembly = assemblyInfo.EnsureAssemblyLoaded();
			if (assembly != null)
			{
				return assembly;
			}
		}
		if (RemoteAuthoringService != null)
		{
			IRemoteProxyAssembly proxyForAssembly = RemoteAuthoringService.GetProxyForAssembly(name.FullName);
			if (proxyForAssembly != null)
			{
				assembly = proxyForAssembly.GetAssembly();
				if (assembly != null)
				{
					AddAssembly(assembly.Location, assembly);
					return assembly;
				}
			}
		}
		if (name.Name != null && name.Version != null && name.GetPublicKeyToken() != null && name.CultureInfo != null)
		{
			AssemblyName assemblyName = (AssemblyName)name.Clone();
			assemblyName.CodeBase = null;
			Assembly assembly2 = null;
			try
			{
				assembly2 = Assembly.Load(assemblyName.FullName);
			}
			catch
			{
			}
			if (assembly2 != null && assembly2.GlobalAssemblyCache)
			{
				assembly = assembly2;
				AddAssembly(assembly.Location, assembly);
				return assembly;
			}
		}
		IEnumerable enumerable = null;
		if (_assemblyEnumerationService == null)
		{
			IOleServiceProvider oleServiceProvider = null;
			if (_site != null)
			{
				try
				{
					oleServiceProvider = _site.GetServiceProvider();
				}
				catch
				{
				}
			}
			if (oleServiceProvider != null)
			{
				IServiceProvider serviceProvider = new ServiceProvider(oleServiceProvider);
				_assemblyEnumerationService = serviceProvider.GetService(typeof(IFPACAssemblyEnumerationService)) as IFPACAssemblyEnumerationService;
			}
		}
		if (_assemblyEnumerationService != null)
		{
			try
			{
				enumerable = _assemblyEnumerationService.GetAssemblyNames(name.Name);
			}
			catch (ArgumentException)
			{
			}
		}
		if (enumerable != null)
		{
			foreach (AssemblyName item in enumerable)
			{
				AssemblyNameContainer assemblyNameContainer2 = new AssemblyNameContainer(item);
				if (!assemblyNameContainer2.Equals(assemblyNameContainer))
				{
					continue;
				}
				string absoluteEscapedCodeBase = GetAbsoluteEscapedCodeBase(item);
				if (absoluteEscapedCodeBase != null && absoluteEscapedCodeBase.Length > 0 && File.Exists(absoluteEscapedCodeBase))
				{
					AssemblyInfo assemblyInfo2 = new AssemblyInfo(this, _site, item, null, absoluteEscapedCodeBase);
					assembly = assemblyInfo2.EnsureAssemblyLoaded();
					if (assembly != null)
					{
						AddAssembly(assembly.Location, assembly);
						break;
					}
				}
			}
		}
		return assembly;
	}

	private Type GetCachedType(string name, bool ignoreCase)
	{
		return CachedTypes.Get(name, ignoreCase);
	}

	string ITypeResolutionService.GetPathOfAssembly(AssemblyName name)
	{
		string result = null;
		if (name != null)
		{
			AssemblyNameContainer key = new AssemblyNameContainer(name);
			if (CachedAssemblyNames[key] is AssemblyInfo assemblyInfo)
			{
				result = assemblyInfo.Path;
			}
		}
		return result;
	}

	Type ITypeResolutionService.GetType(string typeName)
	{
		return GetTypeErrorImpl(typeName, throwOnError: false, ignoreCase: false);
	}

	Type ITypeResolutionService.GetType(string typeName, bool throwOnError)
	{
		return GetTypeErrorImpl(typeName, throwOnError, ignoreCase: false);
	}

	Type ITypeResolutionService.GetType(string typeName, bool throwOnError, bool ignoreCase)
	{
		return GetTypeErrorImpl(typeName, throwOnError, ignoreCase);
	}

	private bool IsDesignerSupportedType(Type type)
	{
		Type typeFromHandle = typeof(Control);
		while (type != null)
		{
			if (type.Equals(typeFromHandle))
			{
				return false;
			}
			type = type.BaseType;
		}
		return true;
	}

	private Type GetTypeErrorImpl(string typeName, bool throwOnError, bool ignoreCase)
	{
		Type type = null;
		if (!_blockingGetTypeRecursion)
		{
			_blockingGetTypeRecursion = true;
			try
			{
				type = GetTypeImpl(typeName, ignoreCase);
				if (type == null && _site != null)
				{
					try
					{
						_site.WaitForReferencesReady();
					}
					catch
					{
					}
				}
				if (type == null)
				{
					type = GetTypeImpl(typeName, ignoreCase);
				}
				if (type == null)
				{
					type = Type.GetType(typeName, throwOnError, ignoreCase);
					_ = type != null;
				}
				if (type != null && _typeApplication != null && !IsDesignerSupportedType(type) && !_typeApplication.IsTypeAllowRemoteDesigner(type))
				{
					type = null;
					throw new TypeLoadException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.TRSTypeNotFound, CultureInfo.CurrentUICulture), new object[1] { typeName }));
				}
			}
			catch (Exception ex)
			{
				if (throwOnError)
				{
					if (ex is TypeLoadException)
					{
						throw ex;
					}
					throw new TypeLoadException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.TRSTypeNotFound, CultureInfo.CurrentUICulture), new object[1] { typeName }), ex);
				}
			}
			finally
			{
				_blockingGetTypeRecursion = false;
			}
		}
		if (type == null && throwOnError)
		{
			throw new TypeLoadException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.TRSTypeNotFound, CultureInfo.CurrentUICulture), new object[1] { typeName }));
		}
		return type;
	}

	private Type GetTypeImpl(string typeName, bool ignoreCase)
	{
		Type type = null;
		string name = null;
		string text = null;
		if (typeName != null)
		{
			int num = typeName.IndexOf(',');
			if (num >= 0)
			{
				name = typeName.Substring(0, num).Trim();
				text = typeName.Substring(num + 1).Trim();
			}
			else
			{
				name = typeName.Trim();
			}
		}
		if (text != null)
		{
			type = GetCachedType(typeName, ignoreCase);
			if (type != null)
			{
				return type;
			}
		}
		if (text == "__code")
		{
			type = GetTypeFromCodeAssemblies(name, typeName, ignoreCase);
			_ = type != null;
			return type;
		}
		if (text != null)
		{
			type = GetTypeFromSpecifiedAssembly(name, text, typeName, ignoreCase);
			_ = type != null;
			return type;
		}
		type = GetCachedType(name, ignoreCase);
		if (type != null)
		{
			return type;
		}
		AssemblyNameContainer assemblyNameContainer = FindBestMatchingKey(typeName, CachedAssemblyNames);
		type = GetTypeFromLoadedOptimalAssembly(name, ignoreCase, assemblyNameContainer);
		if (type != null)
		{
			return type;
		}
		type = GetTypeFromLoadedLocalAssemblies(name, ignoreCase, assemblyNameContainer);
		if (type != null)
		{
			return type;
		}
		type = GetTypeFromLoadedGACAssemblies(name, ignoreCase, assemblyNameContainer);
		if (type != null)
		{
			return type;
		}
		type = GetTypeFromUnloadedOptimalAssembly(name, ignoreCase, assemblyNameContainer);
		if (type != null)
		{
			return type;
		}
		type = GetTypeFromUnloadedLocalAssemblies(name, ignoreCase);
		if (type != null)
		{
			return type;
		}
		type = GetTypeFromUnloadedGACAssemblies(name, ignoreCase);
		if (type != null)
		{
			return type;
		}
		return type;
	}

	private Type GetTypeFromCodeAssemblies(string name, string typeName, bool ignoreCase)
	{
		Type type = null;
		Assembly assembly = null;
		AssemblyNameContainer assemblyNameContainer = null;
		IDictionaryEnumerator enumerator = CachedAssemblyPaths.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			assemblyNameContainer = (AssemblyNameContainer)enumerator.Value;
			AssemblyInfo assemblyInfo = (AssemblyInfo)CachedAssemblyNames[assemblyNameContainer];
			if (!assemblyInfo.IsCodeAssembly)
			{
				continue;
			}
			assembly = assemblyInfo.Assembly;
			if (assembly == null)
			{
				assembly = assemblyInfo.EnsureAssemblyLoaded();
			}
			if (assembly != null)
			{
				type = assembly.GetType(name, throwOnError: false, ignoreCase);
				if (type != null)
				{
					CachedTypes.Add(typeName, type);
					break;
				}
			}
		}
		return type;
	}

	private Type GetTypeFromSpecifiedAssembly(string name, string assemblyName, string typeName, bool ignoreCase)
	{
		Type type = null;
		AssemblyNameContainer assemblyNameContainer = new AssemblyNameContainer(assemblyName);
		Assembly assemblyErrorImpl = GetAssemblyErrorImpl(assemblyNameContainer.Name, throwOnError: false);
		if (assemblyErrorImpl != null)
		{
			type = assemblyErrorImpl.GetType(name, throwOnError: false, ignoreCase);
			if (type != null)
			{
				CachedTypes.Add(typeName, type);
			}
		}
		return type;
	}

	private Type GetTypeFromLoadedAssemblies(string name, bool ignoreCase, AssemblyNameContainer ancNotToTry, bool useLocalAssemblies)
	{
		Type type = null;
		Assembly assembly = null;
		AssemblyNameContainer assemblyNameContainer = null;
		string text = null;
		IDictionaryEnumerator enumerator = CachedAssemblyPaths.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			text = (string)enumerator.Key;
			assemblyNameContainer = (AssemblyNameContainer)enumerator.Value;
			if (useLocalAssemblies != IsLocalAssemblyPath(text) || assemblyNameContainer == ancNotToTry)
			{
				continue;
			}
			assembly = ((AssemblyInfo)CachedAssemblyNames[assemblyNameContainer]).Assembly;
			if (assembly != null)
			{
				type = assembly.GetType(name, throwOnError: false, ignoreCase);
				if (type != null)
				{
					CachedTypes.Add(name, type);
					break;
				}
			}
		}
		return type;
	}

	private Type GetTypeFromLoadedGACAssemblies(string name, bool ignoreCase, AssemblyNameContainer ancNotToTry)
	{
		return GetTypeFromLoadedAssemblies(name, ignoreCase, ancNotToTry, useLocalAssemblies: false);
	}

	private Type GetTypeFromLoadedLocalAssemblies(string name, bool ignoreCase, AssemblyNameContainer ancNotToTry)
	{
		return GetTypeFromLoadedAssemblies(name, ignoreCase, ancNotToTry, useLocalAssemblies: true);
	}

	private Type GetTypeFromLoadedOptimalAssembly(string name, bool ignoreCase, AssemblyNameContainer optimalANC)
	{
		Type type = null;
		Assembly assembly = null;
		if (optimalANC != null)
		{
			assembly = ((AssemblyInfo)CachedAssemblyNames[optimalANC]).Assembly;
			if (assembly != null)
			{
				type = assembly.GetType(name, throwOnError: false, ignoreCase);
				if (type != null)
				{
					CachedTypes.Add(name, type);
				}
			}
		}
		return type;
	}

	private Type GetTypeFromUnloadedAssemblies(string name, bool ignoreCase, bool useLocalAssemblies)
	{
		Type type = null;
		Assembly assembly = null;
		AssemblyNameContainer assemblyNameContainer = null;
		string text = null;
		IDictionaryEnumerator enumerator = CachedAssemblyPaths.GetEnumerator();
		enumerator.Reset();
		while (enumerator.MoveNext())
		{
			text = (string)enumerator.Key;
			assemblyNameContainer = (AssemblyNameContainer)enumerator.Value;
			if (useLocalAssemblies != IsLocalAssemblyPath(text))
			{
				continue;
			}
			AssemblyInfo assemblyInfo = (AssemblyInfo)CachedAssemblyNames[assemblyNameContainer];
			assembly = assemblyInfo.Assembly;
			if (!(assembly == null))
			{
				continue;
			}
			assembly = assemblyInfo.EnsureAssemblyLoaded();
			if (assembly != null)
			{
				type = assembly.GetType(name, throwOnError: false, ignoreCase);
				if (type != null)
				{
					CachedTypes.Add(name, type);
					break;
				}
			}
		}
		return type;
	}

	private Type GetTypeFromUnloadedGACAssemblies(string name, bool ignoreCase)
	{
		return GetTypeFromUnloadedAssemblies(name, ignoreCase, useLocalAssemblies: false);
	}

	private Type GetTypeFromUnloadedLocalAssemblies(string name, bool ignoreCase)
	{
		return GetTypeFromUnloadedAssemblies(name, ignoreCase, useLocalAssemblies: true);
	}

	private Type GetTypeFromUnloadedOptimalAssembly(string name, bool ignoreCase, AssemblyNameContainer optimalANC)
	{
		Type type = null;
		Assembly assembly = null;
		if (optimalANC != null)
		{
			AssemblyInfo assemblyInfo = (AssemblyInfo)CachedAssemblyNames[optimalANC];
			assembly = assemblyInfo.Assembly;
			if (assembly == null)
			{
				assembly = assemblyInfo.EnsureAssemblyLoaded();
				if (assembly != null)
				{
					type = assembly.GetType(name, throwOnError: false, ignoreCase);
					if (type != null)
					{
						CachedTypes.Add(name, type);
					}
				}
			}
		}
		return type;
	}

	private static bool IsLocalAssemblyPath(string path)
	{
		return -1 != path.ToLower(CultureInfo.InvariantCulture).IndexOf("temporary asp.net files");
	}

	private bool IsGacAssemblyPath(string path)
	{
		if (-1 == path.ToLower(CultureInfo.InvariantCulture).IndexOf("\\gac\\"))
		{
			return -1 != path.ToLower(CultureInfo.InvariantCulture).IndexOf("/gac/");
		}
		return true;
	}

	void ITypeResolutionService.ReferenceAssembly(AssemblyName name)
	{
		if (_site != null)
		{
			_site.WaitForReferencesReady();
		}
		Assembly assembly = null;
		AssemblyNameContainer key = new AssemblyNameContainer(name);
		if (CachedAssemblyNames[key] is AssemblyInfo assemblyInfo)
		{
			assembly = assemblyInfo.EnsureAssemblyLoaded();
		}
		DateTime dateTime = DateTime.MinValue;
		long num = 0L;
		if (assembly != null)
		{
			try
			{
				dateTime = File.GetLastWriteTime(assembly.Location);
				num = new FileInfo(assembly.Location).Length;
			}
			catch
			{
			}
		}
		string text = null;
		DateTime dateTime2 = DateTime.MinValue;
		long num2 = 0L;
		if (name != null)
		{
			text = GetAbsoluteEscapedCodeBase(name);
			if (text != null && text.Length > 0)
			{
				try
				{
					dateTime2 = File.GetLastWriteTime(text);
					num2 = new FileInfo(text).Length;
				}
				catch
				{
				}
			}
		}
		bool flag = assembly != null && assembly.CodeBase != null && name.CodeBase != null && string.Compare(assembly.CodeBase, name.CodeBase, ignoreCase: true, CultureInfo.InvariantCulture) != 0;
		bool flag2 = num2 != 0 && num != 0 && num != num2;
		bool flag3 = dateTime2 != DateTime.MinValue && dateTime != DateTime.MinValue && dateTime2 != dateTime;
		if (!(assembly == null) && (!flag || (!flag2 && !flag3)))
		{
			return;
		}
		string text2 = null;
		if (!string.IsNullOrEmpty(text))
		{
			text2 = text;
		}
		else
		{
			Assembly assembly2 = null;
			try
			{
				assembly2 = Assembly.Load(name.FullName);
			}
			catch (FileNotFoundException)
			{
				throw;
			}
			if (null != assembly2)
			{
				text2 = assembly2.Location;
			}
		}
		if (text2 != null && _site != null)
		{
			_site.AddReference(text2);
		}
	}

	private void RemoveAssembly(string path)
	{
		if (CachedAssemblyPaths.Contains(path))
		{
			AssemblyNameContainer key = (AssemblyNameContainer)CachedAssemblyPaths[path];
			CachedAssemblyPaths.Remove(path);
			CachedAssemblyNames.Remove(key);
			CachedTypes.Clear();
		}
	}

	private void SetAssemblies(string[] paths)
	{
		ClearAssemblies();
		if (paths != null)
		{
			foreach (string path in paths)
			{
				AddAssembly(path);
			}
			AddAssembly(GetType().Module.FullyQualifiedName, GetType().Module.Assembly);
			AddAssembly(typeof(ControlDesigner).Module.FullyQualifiedName);
		}
		else
		{
			AddStandardAssemblies();
		}
	}

	void IFPACItemTypeResolutionService.SetSite(object punkFPACItemTypeResolutionSite)
	{
		if (punkFPACItemTypeResolutionSite != null)
		{
			_site = (IFPACItemTypeResolutionSite)punkFPACItemTypeResolutionSite;
		}
		else
		{
			_site = null;
		}
	}

	void IFPACItemTypeResolutionService.SetRemoteAuthoringService(object service)
	{
		_remoteAuthoringService = service as IRemoteAuthoringService;
	}

	void IFPACItemTypeResolutionService.InitializeReferences(object objCP)
	{
		string[] array = null;
		if (objCP != null)
		{
			try
			{
				CompilerParameters compilerParameters = (CompilerParameters)objCP;
				StringCollection referencedAssemblies = compilerParameters.ReferencedAssemblies;
				if (referencedAssemblies != null)
				{
					array = new string[referencedAssemblies.Count];
					referencedAssemblies.CopyTo(array, 0);
				}
			}
			catch
			{
			}
		}
		SetAssemblies(array);
	}

	void IFPACItemTypeResolutionService.ReferenceAdded(string strReference)
	{
		AddAssembly(strReference);
	}

	void IFPACItemTypeResolutionService.ReferenceRemoved(string strReference)
	{
		RemoveAssembly(strReference);
	}

	void IFPACItemTypeResolutionService.ReferenceChanged(string strReference)
	{
		try
		{
			RemoveAssembly(strReference);
		}
		catch
		{
		}
		AddAssembly(strReference);
	}

	void IFPACItemTypeResolutionService.Reset()
	{
		try
		{
			ClearAssemblies();
		}
		catch
		{
		}
	}

	ICollection ITypeDiscoveryService.GetTypes(Type baseType, bool excludeGlobalTypes)
	{
		ArrayList arrayList = new ArrayList();
		try
		{
			if (_site != null)
			{
				_site.WaitForReferencesReady();
			}
			AssemblyName name = Assembly.GetAssembly(baseType).GetName();
			IDictionaryEnumerator enumerator = CachedAssemblyPaths.GetEnumerator();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				AssemblyNameContainer key = (AssemblyNameContainer)enumerator.Value;
				_ = (string)enumerator.Key;
				if (!(CachedAssemblyNames[key] is AssemblyInfo assemblyInfo))
				{
					continue;
				}
				Assembly assembly = assemblyInfo.EnsureAssemblyLoaded();
				if (string.Equals(assembly.Location, GetType().Module.FullyQualifiedName, StringComparison.OrdinalIgnoreCase) || (excludeGlobalTypes && assembly.GlobalAssemblyCache))
				{
					continue;
				}
				bool flag = false;
				if (baseType.Equals(typeof(object)))
				{
					flag = true;
				}
				else
				{
					AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();
					AssemblyName[] array = referencedAssemblies;
					foreach (AssemblyName assemblyName in array)
					{
						if (string.Equals(assemblyName.FullName, name.FullName, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
				Type[] types = assembly.GetTypes();
				Type[] array2 = types;
				foreach (Type type in array2)
				{
					if ((type.IsPublic || type.IsNestedPublic) && baseType.IsAssignableFrom(type))
					{
						arrayList.Add(type);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return arrayList;
	}

	MethodInfo IReflect.GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
	{
		return typeof(TypeResolutionService).GetMethod(name, bindingAttr, binder, types, modifiers);
	}

	MethodInfo IReflect.GetMethod(string name, BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetMethod(name, bindingAttr);
	}

	MethodInfo[] IReflect.GetMethods(BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetMethods(bindingAttr);
	}

	FieldInfo IReflect.GetField(string name, BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetField(name, bindingAttr);
	}

	FieldInfo[] IReflect.GetFields(BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetFields(bindingAttr);
	}

	PropertyInfo IReflect.GetProperty(string name, BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetProperty(name, bindingAttr);
	}

	PropertyInfo IReflect.GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
	{
		return typeof(TypeResolutionService).GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
	}

	PropertyInfo[] IReflect.GetProperties(BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetProperties(bindingAttr);
	}

	MemberInfo[] IReflect.GetMember(string name, BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetMember(name, bindingAttr);
	}

	MemberInfo[] IReflect.GetMembers(BindingFlags bindingAttr)
	{
		return typeof(TypeResolutionService).GetMembers(bindingAttr);
	}

	object IReflect.InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
	{
		return typeof(TypeResolutionService).InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
	}
}
