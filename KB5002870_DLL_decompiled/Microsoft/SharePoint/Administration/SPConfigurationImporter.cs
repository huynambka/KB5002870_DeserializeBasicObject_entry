using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPConfigurationImporter
{
	public static string ConfigurationDirectory = SPUtility.GetCurrentGenericSetupPath("CONFIG\\SPPersistedObjects");

	private static string FlightingSentinel = Path.Combine(ConfigurationDirectory, "UseStaticConfig.txt");

	public static bool Import(SPConfigurationEvent e, SPConfigurationDatabase configurationDatabase)
	{
		using (new SPMonitoredScope("SPConfigurationImporter.Import", TraceSeverity.High))
		{
			if (!File.Exists(FlightingSentinel))
			{
				ULS.SendTraceTag(4286145u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Configuration import is disabled.  {0} not found.", FlightingSentinel);
				return false;
			}
			if (configurationDatabase == null)
			{
				throw new ArgumentNullException("configurationDatabase");
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(ConfigurationDirectory, e.ToString()));
			ULS.SendTraceTag(4286146u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Importing SharePoint Configuration from {0}.", directoryInfo.FullName);
			if (directoryInfo.Exists)
			{
				Exception ex = null;
				foreach (SPPersistedObjectMetadata item in LoadAllObjects(directoryInfo.FullName))
				{
					try
					{
						ULS.SendTraceTag(4286147u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Importing SPPersistedObject from file: {0}.", item.ConfigFile);
						SPPersistedObject sPPersistedObject = SPPersistedObject.CreateFromFile(item.ConfigFile, configurationDatabase);
						if (sPPersistedObject == null)
						{
							throw new ArgumentNullException(string.Concat(item.ConfigFile, " failed to deserialize correctly."));
						}
						configurationDatabase.StoreClassMetadata(sPPersistedObject.GetType());
						sPPersistedObject.Update();
					}
					catch (Exception ex2)
					{
						ex = ex2;
					}
					if (ex != null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "One or more configuration objects failed to import.  Check the uls logs for details on all failing objects.  The first exception was {0}.", new object[1] { ex.ToString() }));
					}
				}
				return true;
			}
			ULS.SendTraceTag(4286148u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0} does not exist.  Configuration file import will be skipped for {1}.", directoryInfo.FullName, e.ToString());
			return false;
		}
	}

	private static IEnumerable<SPPersistedObjectMetadata> LoadAllObjects(string configPath)
	{
		Dictionary<Guid, SPPersistedObjectMetadata> dictionary = LoadDirectory(new DirectoryInfo(configPath));
		ScanAllForDependencies(dictionary);
		CheckForCycles(dictionary);
		return SortByDecreasingDependencies(dictionary.Values);
	}

	private static Dictionary<Guid, SPPersistedObjectMetadata> LoadDirectory(DirectoryInfo src)
	{
		Dictionary<Guid, SPPersistedObjectMetadata> dictionary = new Dictionary<Guid, SPPersistedObjectMetadata>();
		SPPersistedObjectMetadata farm = null;
		FileInfo[] files = src.GetFiles("*.xml");
		foreach (FileInfo fi in files)
		{
			SPPersistedObjectMetadata sPPersistedObjectMetadata = LoadObject(ref farm, fi);
			dictionary.Add(sPPersistedObjectMetadata.Id, sPPersistedObjectMetadata);
		}
		return dictionary;
	}

	private static SPPersistedObjectMetadata LoadObject(ref SPPersistedObjectMetadata farm, FileInfo fi)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(fi.OpenRead(), new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit
		}))
		{
			xmlDocument.Load(reader);
		}
		XmlElement xmlElement = xmlDocument["PersistedObject"];
		SPPersistedObjectMetadata sPPersistedObjectMetadata = new SPPersistedObjectMetadata();
		sPPersistedObjectMetadata.Id = new Guid(xmlElement.Attributes["id"].Value);
		sPPersistedObjectMetadata.Parent = new Guid(xmlElement.Attributes["parentId"].Value);
		sPPersistedObjectMetadata.Name = xmlElement.Attributes["name"].Value;
		sPPersistedObjectMetadata.ConfigFile = fi;
		sPPersistedObjectMetadata.Config = xmlDocument;
		SPPersistedObjectMetadata sPPersistedObjectMetadata2 = sPPersistedObjectMetadata;
		if (string.IsNullOrEmpty(sPPersistedObjectMetadata2.Name))
		{
			sPPersistedObjectMetadata2.Name = "(default)";
		}
		sPPersistedObjectMetadata2.Type = xmlElement["object"].Attributes["type"].Value;
		sPPersistedObjectMetadata2.Type = sPPersistedObjectMetadata2.Type.Substring(0, sPPersistedObjectMetadata2.Type.IndexOf(','));
		int num = sPPersistedObjectMetadata2.Type.LastIndexOf('.') + 1;
		sPPersistedObjectMetadata2.Type = sPPersistedObjectMetadata2.Type.Substring(num, sPPersistedObjectMetadata2.Type.Length - num);
		if (sPPersistedObjectMetadata2.Type == "SPFarm")
		{
			farm = sPPersistedObjectMetadata2;
		}
		return sPPersistedObjectMetadata2;
	}

	private static void ScanAllForDependencies(Dictionary<Guid, SPPersistedObjectMetadata> allObjs)
	{
		using (new SPMonitoredScope("SPConfigurationImporter.ScanAllForDependencies"))
		{
			foreach (SPPersistedObjectMetadata value2 in allObjs.Values)
			{
				if (allObjs.TryGetValue(value2.Parent, out var value) && (!(value2.Type == "SPFarm") || !(value.Type == "SPFarm")))
				{
					value.Dependants.Add(value2);
					value2.Dependencies.Add(value);
				}
				ScanForDependencies(value2, allObjs);
			}
		}
	}

	private static void ScanForDependencies(SPPersistedObjectMetadata obj, Dictionary<Guid, SPPersistedObjectMetadata> allObjs)
	{
		using (new SPMonitoredScope("SPConfigurationImporter.ScanAllForDependencies"))
		{
			ULS.SendTraceTag(4286149u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Scanning {0} for dependencies.", obj.ConfigFile);
			foreach (XmlElement item in obj.Config.GetElementsByTagName("fld"))
			{
				string value = item.Attributes["type"].Value;
				Type type = Type.GetType(value);
				if (type != null && type.IsSubclassOf(typeof(SPPersistedObject)))
				{
					if (!Guid.TryParse(item.InnerText, out var result))
					{
						throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Type {0} looks like a persisted object but it's value ({1}) doesn't seem to be a valid guid referencing another sppersisted object.", new object[2] { value, item.InnerText }));
					}
					if (allObjs.TryGetValue(result, out var value2))
					{
						obj.Dependencies.Add(value2);
						value2.Dependants.Add(obj);
					}
				}
			}
			ULS.SendTraceTag(4286150u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0} has {1} dependencies and {2} dependants.", obj, obj.Dependencies.Count, obj.Dependants.Count);
		}
	}

	private static List<SPPersistedObjectMetadata> SortByDecreasingDependencies(IEnumerable<SPPersistedObjectMetadata> allObjects)
	{
		using (new SPMonitoredScope("SPConfigurationImporter.SortByDecreasingDependencies", TraceSeverity.High))
		{
			List<SPPersistedObjectMetadata> sortedList = new List<SPPersistedObjectMetadata>();
			HashSet<SPPersistedObjectMetadata> addedItems = new HashSet<SPPersistedObjectMetadata>();
			foreach (SPPersistedObjectMetadata allObject in allObjects)
			{
				AddObjectAndDependencies(allObject, ref sortedList, ref addedItems);
			}
			return sortedList;
		}
	}

	private static void AddObjectAndDependencies(SPPersistedObjectMetadata obj, ref List<SPPersistedObjectMetadata> sortedList, ref HashSet<SPPersistedObjectMetadata> addedItems)
	{
		if (addedItems.Contains(obj))
		{
			return;
		}
		foreach (SPPersistedObjectMetadata dependency in obj.Dependencies)
		{
			AddObjectAndDependencies(dependency, ref sortedList, ref addedItems);
		}
		addedItems.Add(obj);
		sortedList.Add(obj);
	}

	private static void CheckForCycles(Dictionary<Guid, SPPersistedObjectMetadata> allObjs)
	{
		using (new SPMonitoredScope("SPConfigurationImporter.CheckForCycles"))
		{
			Dictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> dictionary = new Dictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>>();
			foreach (SPPersistedObjectMetadata value in allObjs.Values)
			{
				dictionary[value] = value.Dependants;
			}
			TopologicalSort(dictionary, allObjs);
		}
	}

	private static void TopologicalSort(IDictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> graph, IDictionary<Guid, SPPersistedObjectMetadata> allObjects)
	{
		List<SPPersistedObjectMetadata> topoSortedList = GetTopoSortedList(graph);
		ULS.SendTraceTag(4286151u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Sorted Count {0} Total node {1}", topoSortedList.Count, graph.Keys.Count);
		if (topoSortedList.Count >= graph.Count)
		{
			return;
		}
		foreach (SPPersistedObjectMetadata item in topoSortedList)
		{
			graph.Remove(item);
		}
		foreach (KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> item2 in graph)
		{
			ValidateNoCycles(item2.Key, new List<SPPersistedObjectMetadata>(), allObjects);
		}
	}

	private static void ValidateNoCycles(SPPersistedObjectMetadata Node, List<SPPersistedObjectMetadata> dependents, IDictionary<Guid, SPPersistedObjectMetadata> allObjects)
	{
		if (dependents.Contains(Node))
		{
			throw new ArgumentException("Cyclic loop in Node Prerequisites detected! (" + GetLoopDebugString(Node, dependents) + ")");
		}
		dependents.Add(Node);
		foreach (SPPersistedObjectMetadata dependant in allObjects[Node.Id].Dependants)
		{
			ValidateNoCycles(dependant, dependents, allObjects);
		}
		dependents.RemoveAt(dependents.Count - 1);
	}

	private static string GetLoopDebugString(SPPersistedObjectMetadata Node, List<SPPersistedObjectMetadata> dependents)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = dependents.IndexOf(Node); i < dependents.Count; i++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} -->", new object[1] { dependents[i] });
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} -->", new object[1] { Node });
		return stringBuilder.ToString();
	}

	private static List<SPPersistedObjectMetadata> GetTopoSortedList(IDictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> graph)
	{
		List<SPPersistedObjectMetadata> list = new List<SPPersistedObjectMetadata>();
		LinkedList<SPPersistedObjectMetadata> linkedList = new LinkedList<SPPersistedObjectMetadata>();
		foreach (KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> item in graph)
		{
			if (item.Value.Count == 0)
			{
				linkedList.AddLast(item.Key);
			}
		}
		while (linkedList.Count > 0)
		{
			SPPersistedObjectMetadata value = linkedList.First.Value;
			linkedList.RemoveFirst();
			list.Add(value);
			foreach (KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> item2 in graph)
			{
				if (item2.Value.Count > 0)
				{
					item2.Value.Remove(value);
					if (item2.Value.Count == 0)
					{
						linkedList.AddLast(item2.Key);
					}
				}
			}
		}
		return list;
	}
}
