using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Xml.Serialization;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

internal class TypeCacheEntry
{
	internal class PropertyMapping
	{
		public string Namespace;

		public string PropertyName;

		public PropertyMapping(string ns, string propName)
		{
			Namespace = ns;
			PropertyName = propName;
		}
	}

	public Hashtable WebPartDefaults;

	private Type _type;

	private bool? _isSafe = null;

	private bool? _isSafeForAppWeb = null;

	private Hashtable _persistedNames;

	public static TypeCacheEntry FailedEntry;

	private static XmlSerializer _failedXmlSerializer;

	private static object _internalSyncObject;

	private Hashtable _namespaces;

	private Hashtable _dwpNamespaces;

	private string _assemblyName;

	private string _typeName;

	public CultureInfo AssemblyCulture;

	private XmlSerializer _xmlSerializer;

	private XmlSerializer _xmlNoSpecialSerializer;

	private XmlSerializer _xmlSerializerPersonal;

	private XmlSerializer _xmlSerializerGlobal;

	private string _webRelativeClassResourcePath;

	public string AssemblyName
	{
		get
		{
			if (_assemblyName == null)
			{
				_assemblyName = _type.Assembly.FullName;
			}
			return _assemblyName;
		}
	}

	public string TypeName
	{
		get
		{
			if (_typeName == null)
			{
				_typeName = _type.FullName;
			}
			return _typeName;
		}
	}

	internal Type Type => _type;

	public XmlSerializer XmlSerializer
	{
		get
		{
			CheckFailedEntry(ref _xmlSerializer);
			if (_xmlSerializer != null)
			{
				return _xmlSerializer;
			}
			return ThreadSafeCreateXmlSerializer(ref _xmlSerializer, Storage.None, buildPersistedNames: true, shouldExcludeSpecialProperties: false);
		}
	}

	public XmlSerializer XmlNoSpecialSerializer
	{
		get
		{
			CheckFailedEntry(ref _xmlNoSpecialSerializer);
			if (_xmlNoSpecialSerializer != null)
			{
				return _xmlNoSpecialSerializer;
			}
			return ThreadSafeCreateXmlSerializer(ref _xmlNoSpecialSerializer, Storage.None, buildPersistedNames: false, shouldExcludeSpecialProperties: true);
		}
	}

	public XmlSerializer XmlSerializerPersonal
	{
		get
		{
			CheckFailedEntry(ref _xmlSerializerPersonal);
			if (_xmlSerializerPersonal != null)
			{
				return _xmlSerializerPersonal;
			}
			return ThreadSafeCreateXmlSerializer(ref _xmlSerializerPersonal, Storage.Personal, buildPersistedNames: false, shouldExcludeSpecialProperties: false);
		}
	}

	public XmlSerializer XmlSerializerGlobal
	{
		get
		{
			CheckFailedEntry(ref _xmlSerializerGlobal);
			if (_xmlSerializerGlobal != null)
			{
				return _xmlSerializerGlobal;
			}
			return ThreadSafeCreateXmlSerializer(ref _xmlSerializerGlobal, Storage.Shared, buildPersistedNames: false, shouldExcludeSpecialProperties: false);
		}
	}

	public Hashtable PersistedNames
	{
		get
		{
			if (_persistedNames == null)
			{
				_ = XmlSerializer;
			}
			return _persistedNames;
		}
	}

	public Hashtable Namespaces
	{
		get
		{
			if (_namespaces == null)
			{
				_ = XmlSerializer;
			}
			return _namespaces;
		}
	}

	public Hashtable DwpNamespaces
	{
		get
		{
			if (_dwpNamespaces == null)
			{
				_ = XmlSerializer;
			}
			return _dwpNamespaces;
		}
	}

	private static object InternalSyncObject
	{
		get
		{
			if (_internalSyncObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref _internalSyncObject, value, null);
			}
			return _internalSyncObject;
		}
	}

	public static XmlSerializer FailedXmlSerializer
	{
		get
		{
			if (_failedXmlSerializer != null)
			{
				return _failedXmlSerializer;
			}
			lock (InternalSyncObject)
			{
				if (_failedXmlSerializer == null)
				{
					try
					{
						_failedXmlSerializer = new XmlSerializer(typeof(object));
					}
					catch (Exception)
					{
						throw new Exception(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
					}
				}
			}
			return _failedXmlSerializer;
		}
	}

	public string WebRelativeClassResourcePath
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			if (_webRelativeClassResourcePath == null)
			{
				SharePointPermission val = new SharePointPermission(PermissionState.None);
				val.ObjectModel = true;
				((CodeAccessPermission)(object)val).Demand();
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
				fileIOPermission.AllFiles = FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery;
				fileIOPermission.Assert();
				try
				{
					string classResourceSubDir = WebPart.GetClassResourceSubDir(_type.Assembly.GetName(), _type.Assembly.GlobalAssemblyCache, localPath: false);
					if (_type.Assembly.GlobalAssemblyCache)
					{
						_webRelativeClassResourcePath = "_wpresources/" + classResourceSubDir;
					}
					else
					{
						_webRelativeClassResourcePath = "wpresources/" + classResourceSubDir;
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			return _webRelativeClassResourcePath;
		}
	}

	internal bool IsSafeControl(SafeControls safeControls, bool isAppWeb, out string unsafeErrorMessage)
	{
		unsafeErrorMessage = null;
		bool flag = false;
		bool flag2 = false;
		if (null != _type)
		{
			if (isAppWeb)
			{
				if (!_isSafeForAppWeb.HasValue)
				{
					_isSafeForAppWeb = safeControls.IsSafeControl(isAppWeb, Type, out unsafeErrorMessage);
					flag2 = true;
				}
				flag = _isSafeForAppWeb.Value;
			}
			else
			{
				if (!_isSafe.HasValue)
				{
					_isSafe = safeControls.IsSafeControl(isAppWeb, Type, out unsafeErrorMessage);
					flag2 = true;
				}
				flag = _isSafe.Value;
			}
			if (!flag && !flag2)
			{
				safeControls.IsSafeControl(isAppWeb, Type, out unsafeErrorMessage);
			}
		}
		return flag;
	}

	static TypeCacheEntry()
	{
		FailedEntry = new TypeCacheEntry(null, null);
	}

	public TypeCacheEntry(Type type, bool? isSafe)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		WebPartDefaults = Hashtable.Synchronized(new Hashtable());
		_isSafe = isSafe;
		if (type != null)
		{
			SharePointPermission val = new SharePointPermission(PermissionState.None);
			val.ObjectModel = true;
			((CodeAccessPermission)(object)val).Demand();
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
			fileIOPermission.AllFiles = FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery;
			fileIOPermission.Assert();
			try
			{
				_type = type;
				AssemblyCulture = type.Assembly.GetName().CultureInfo;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
	}

	private void CheckFailedEntry(ref XmlSerializer xmlSerializer)
	{
		if (xmlSerializer == FailedXmlSerializer)
		{
			throw new Exception(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
		}
	}

	private XmlSerializer ThreadSafeCreateXmlSerializer(ref XmlSerializer serializer, Storage storage, bool buildPersistedNames, bool shouldExcludeSpecialProperties)
	{
		lock (this)
		{
			if (serializer == null)
			{
				TypeCacheBuilder typeCacheBuilder = new TypeCacheBuilder(_type, AssemblyCulture);
				try
				{
					serializer = typeCacheBuilder.CreateXmlSerializer(storage, buildPersistedNames, shouldExcludeSpecialProperties, ref _persistedNames, ref _namespaces, ref _dwpNamespaces);
				}
				catch (Exception ex)
				{
					_persistedNames = null;
					_namespaces = null;
					_dwpNamespaces = null;
					if ((Thread.CurrentThread.ThreadState & ThreadState.AbortRequested) == 0 && !(ex is FileNotFoundException) && !(ex is BadImageFormatException))
					{
						serializer = FailedXmlSerializer;
						ULSEvent.eventULS6635.Send(ex.Message);
					}
					throw;
				}
			}
		}
		if (serializer == FailedXmlSerializer)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
		}
		return serializer;
	}
}
