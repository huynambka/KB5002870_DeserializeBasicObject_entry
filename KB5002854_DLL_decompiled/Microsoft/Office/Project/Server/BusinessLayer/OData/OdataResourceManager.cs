using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal sealed class OdataResourceManager : ResourceManager, IOdataResourceManager
{
	private static object LockHelper = new object();

	private static object LockHelperForResourceMap = new object();

	private static volatile OdataResourceManager SingleInstance;

	private static ConcurrentDictionary<CultureInfo, BijectiveMap<string, string>> ResourceStringToIdMapping = new ConcurrentDictionary<CultureInfo, BijectiveMap<string, string>>(1, 41);

	public static OdataResourceManager Instance
	{
		get
		{
			if (SingleInstance == null)
			{
				lock (LockHelper)
				{
					if (SingleInstance == null)
					{
						SingleInstance = GetInstance();
					}
				}
			}
			return SingleInstance;
		}
	}

	private OdataResourceManager(string baseName, Assembly assembly)
		: base(baseName, assembly)
	{
		ULS.SendTraceTag(856712u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Resource assembly dll {0} is loaded.", assembly.FullName);
	}

	private static OdataResourceManager GetInstance()
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.Office.Project.Shared.Intl";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		return new OdataResourceManager("Microsoft.Office.Project.OdataResources", Assembly.Load(assemblyName));
	}

	public string GetStringValue(string stringId, CultureInfo ci)
	{
		if (TryGetResourceMap(ci, out var resMap) && resMap.TryGetRange(stringId, out var value))
		{
			return value;
		}
		return stringId;
	}

	public string GetResourceIdForString(string stringValue, CultureInfo ci)
	{
		if (TryGetResourceMap(ci, out var resMap) && resMap.TryGetDomain(stringValue, out var value))
		{
			return value;
		}
		return stringValue;
	}

	private void BuildResourceMap(CultureInfo ci)
	{
		ResourceSet resourceSet = GetResourceSet(ci, createIfNotExists: true, tryParents: true);
		if (resourceSet == null || ResourceStringToIdMapping.TryGetValue(ci, out var value))
		{
			return;
		}
		lock (LockHelperForResourceMap)
		{
			if (!ResourceStringToIdMapping.TryGetValue(ci, out value))
			{
				value = BuildResourceMap(resourceSet);
				if (value != null)
				{
					ResourceStringToIdMapping.GetOrAdd(ci, value);
				}
			}
		}
	}

	private static BijectiveMap<string, string> BuildResourceMap(ResourceSet resourceSet)
	{
		BijectiveMap<string, string> bijectiveMap = new BijectiveMap<string, string>();
		IDictionaryEnumerator enumerator = resourceSet.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Key != null)
			{
				bijectiveMap.Add(XmlConvert.EncodeName(enumerator.Value.ToString()), enumerator.Key.ToString());
			}
		}
		return bijectiveMap;
	}

	private bool TryGetResourceMap(CultureInfo ci, out BijectiveMap<string, string> resMap)
	{
		resMap = null;
		if (!ResourceStringToIdMapping.TryGetValue(ci, out resMap))
		{
			BuildResourceMap(ci);
			return ResourceStringToIdMapping.TryGetValue(ci, out resMap);
		}
		return true;
	}
}
