using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007D9 RID: 2009
	internal class SPConfigurationImporter
	{
		// Token: 0x06004F6B RID: 20331 RVA: 0x00269B88 File Offset: 0x00267D88
		public static bool Import(SPConfigurationEvent e, SPConfigurationDatabase configurationDatabase)
		{
			bool flag;
			using (new SPMonitoredScope("SPConfigurationImporter.Import", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
			{
				if (!File.Exists(SPConfigurationImporter.FlightingSentinel))
				{
					ULS.SendTraceTag(4286145U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Configuration import is disabled.  {0} not found.", new object[] { SPConfigurationImporter.FlightingSentinel });
					flag = false;
				}
				else
				{
					if (configurationDatabase == null)
					{
						throw new ArgumentNullException("configurationDatabase");
					}
					DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(SPConfigurationImporter.ConfigurationDirectory, e.ToString()));
					ULS.SendTraceTag(4286146U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Importing SharePoint Configuration from {0}.", new object[] { directoryInfo.FullName });
					if (directoryInfo.Exists)
					{
						Exception ex = null;
						foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in SPConfigurationImporter.LoadAllObjects(directoryInfo.FullName))
						{
							try
							{
								ULS.SendTraceTag(4286147U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Importing SPPersistedObject from file: {0}.", new object[] { sppersistedObjectMetadata.ConfigFile });
								SPPersistedObject sppersistedObject = SPPersistedObject.CreateFromFile(sppersistedObjectMetadata.ConfigFile, configurationDatabase);
								if (sppersistedObject == null)
								{
									throw new ArgumentNullException(sppersistedObjectMetadata.ConfigFile + " failed to deserialize correctly.");
								}
								configurationDatabase.StoreClassMetadata(sppersistedObject.GetType());
								sppersistedObject.Update();
							}
							catch (Exception ex2)
							{
								ex = ex2;
							}
							if (ex != null)
							{
								throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "One or more configuration objects failed to import.  Check the uls logs for details on all failing objects.  The first exception was {0}.", new object[] { ex.ToString() }));
							}
						}
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(4286148U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0} does not exist.  Configuration file import will be skipped for {1}.", new object[]
						{
							directoryInfo.FullName,
							e.ToString()
						});
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x00269DC0 File Offset: 0x00267FC0
		private static IEnumerable<SPPersistedObjectMetadata> LoadAllObjects(string configPath)
		{
			Dictionary<Guid, SPPersistedObjectMetadata> dictionary = SPConfigurationImporter.LoadDirectory(new DirectoryInfo(configPath));
			SPConfigurationImporter.ScanAllForDependencies(dictionary);
			SPConfigurationImporter.CheckForCycles(dictionary);
			return SPConfigurationImporter.SortByDecreasingDependencies(dictionary.Values);
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x00269DF0 File Offset: 0x00267FF0
		private static Dictionary<Guid, SPPersistedObjectMetadata> LoadDirectory(DirectoryInfo src)
		{
			Dictionary<Guid, SPPersistedObjectMetadata> dictionary = new Dictionary<Guid, SPPersistedObjectMetadata>();
			SPPersistedObjectMetadata sppersistedObjectMetadata = null;
			foreach (FileInfo fileInfo in src.GetFiles("*.xml"))
			{
				SPPersistedObjectMetadata sppersistedObjectMetadata2 = SPConfigurationImporter.LoadObject(ref sppersistedObjectMetadata, fileInfo);
				dictionary.Add(sppersistedObjectMetadata2.Id, sppersistedObjectMetadata2);
			}
			return dictionary;
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x00269E44 File Offset: 0x00268044
		private static SPPersistedObjectMetadata LoadObject(ref SPPersistedObjectMetadata farm, FileInfo fi)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader xmlReader = XmlReader.Create(fi.OpenRead(), new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit
			}))
			{
				xmlDocument.Load(xmlReader);
			}
			XmlElement xmlElement = xmlDocument["PersistedObject"];
			SPPersistedObjectMetadata sppersistedObjectMetadata = new SPPersistedObjectMetadata
			{
				Id = new Guid(xmlElement.Attributes["id"].Value),
				Parent = new Guid(xmlElement.Attributes["parentId"].Value),
				Name = xmlElement.Attributes["name"].Value,
				ConfigFile = fi,
				Config = xmlDocument
			};
			if (string.IsNullOrEmpty(sppersistedObjectMetadata.Name))
			{
				sppersistedObjectMetadata.Name = "(default)";
			}
			sppersistedObjectMetadata.Type = xmlElement["object"].Attributes["type"].Value;
			sppersistedObjectMetadata.Type = sppersistedObjectMetadata.Type.Substring(0, sppersistedObjectMetadata.Type.IndexOf(','));
			int num = sppersistedObjectMetadata.Type.LastIndexOf('.') + 1;
			sppersistedObjectMetadata.Type = sppersistedObjectMetadata.Type.Substring(num, sppersistedObjectMetadata.Type.Length - num);
			if (sppersistedObjectMetadata.Type == "SPFarm")
			{
				farm = sppersistedObjectMetadata;
			}
			return sppersistedObjectMetadata;
		}

		// Token: 0x06004F6F RID: 20335 RVA: 0x00269FCC File Offset: 0x002681CC
		private static void ScanAllForDependencies(Dictionary<Guid, SPPersistedObjectMetadata> allObjs)
		{
			using (new SPMonitoredScope("SPConfigurationImporter.ScanAllForDependencies"))
			{
				foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in allObjs.Values)
				{
					SPPersistedObjectMetadata sppersistedObjectMetadata2;
					if (allObjs.TryGetValue(sppersistedObjectMetadata.Parent, out sppersistedObjectMetadata2) && (!(sppersistedObjectMetadata.Type == "SPFarm") || !(sppersistedObjectMetadata2.Type == "SPFarm")))
					{
						sppersistedObjectMetadata2.Dependants.Add(sppersistedObjectMetadata);
						sppersistedObjectMetadata.Dependencies.Add(sppersistedObjectMetadata2);
					}
					SPConfigurationImporter.ScanForDependencies(sppersistedObjectMetadata, allObjs);
				}
			}
		}

		// Token: 0x06004F70 RID: 20336 RVA: 0x0026A090 File Offset: 0x00268290
		private static void ScanForDependencies(SPPersistedObjectMetadata obj, Dictionary<Guid, SPPersistedObjectMetadata> allObjs)
		{
			using (new SPMonitoredScope("SPConfigurationImporter.ScanAllForDependencies"))
			{
				ULS.SendTraceTag(4286149U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Scanning {0} for dependencies.", new object[] { obj.ConfigFile });
				foreach (object obj2 in obj.Config.GetElementsByTagName("fld"))
				{
					XmlElement xmlElement = (XmlElement)obj2;
					string value = xmlElement.Attributes["type"].Value;
					Type type = Type.GetType(value);
					if (type != null && type.IsSubclassOf(typeof(SPPersistedObject)))
					{
						Guid guid;
						if (!Guid.TryParse(xmlElement.InnerText, out guid))
						{
							throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Type {0} looks like a persisted object but it's value ({1}) doesn't seem to be a valid guid referencing another sppersisted object.", new object[] { value, xmlElement.InnerText }));
						}
						SPPersistedObjectMetadata sppersistedObjectMetadata;
						if (allObjs.TryGetValue(guid, out sppersistedObjectMetadata))
						{
							obj.Dependencies.Add(sppersistedObjectMetadata);
							sppersistedObjectMetadata.Dependants.Add(obj);
						}
					}
				}
				ULS.SendTraceTag(4286150U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0} has {1} dependencies and {2} dependants.", new object[]
				{
					obj,
					obj.Dependencies.Count,
					obj.Dependants.Count
				});
			}
		}

		// Token: 0x06004F71 RID: 20337 RVA: 0x0026A24C File Offset: 0x0026844C
		private static List<SPPersistedObjectMetadata> SortByDecreasingDependencies(IEnumerable<SPPersistedObjectMetadata> allObjects)
		{
			List<SPPersistedObjectMetadata> list2;
			using (new SPMonitoredScope("SPConfigurationImporter.SortByDecreasingDependencies", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
			{
				List<SPPersistedObjectMetadata> list = new List<SPPersistedObjectMetadata>();
				HashSet<SPPersistedObjectMetadata> hashSet = new HashSet<SPPersistedObjectMetadata>();
				foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in allObjects)
				{
					SPConfigurationImporter.AddObjectAndDependencies(sppersistedObjectMetadata, ref list, ref hashSet);
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06004F72 RID: 20338 RVA: 0x0026A2DC File Offset: 0x002684DC
		private static void AddObjectAndDependencies(SPPersistedObjectMetadata obj, ref List<SPPersistedObjectMetadata> sortedList, ref HashSet<SPPersistedObjectMetadata> addedItems)
		{
			if (addedItems.Contains(obj))
			{
				return;
			}
			foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in obj.Dependencies)
			{
				SPConfigurationImporter.AddObjectAndDependencies(sppersistedObjectMetadata, ref sortedList, ref addedItems);
			}
			addedItems.Add(obj);
			sortedList.Add(obj);
		}

		// Token: 0x06004F73 RID: 20339 RVA: 0x0026A34C File Offset: 0x0026854C
		private static void CheckForCycles(Dictionary<Guid, SPPersistedObjectMetadata> allObjs)
		{
			using (new SPMonitoredScope("SPConfigurationImporter.CheckForCycles"))
			{
				Dictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> dictionary = new Dictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>>();
				foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in allObjs.Values)
				{
					dictionary[sppersistedObjectMetadata] = sppersistedObjectMetadata.Dependants;
				}
				SPConfigurationImporter.TopologicalSort(dictionary, allObjs);
			}
		}

		// Token: 0x06004F74 RID: 20340 RVA: 0x0026A3D8 File Offset: 0x002685D8
		private static void TopologicalSort(IDictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> graph, IDictionary<Guid, SPPersistedObjectMetadata> allObjects)
		{
			List<SPPersistedObjectMetadata> topoSortedList = SPConfigurationImporter.GetTopoSortedList(graph);
			ULS.SendTraceTag(4286151U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Sorted Count {0} Total node {1}", new object[]
			{
				topoSortedList.Count,
				graph.Keys.Count
			});
			if (topoSortedList.Count < graph.Count)
			{
				foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in topoSortedList)
				{
					graph.Remove(sppersistedObjectMetadata);
				}
				foreach (KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> keyValuePair in graph)
				{
					SPConfigurationImporter.ValidateNoCycles(keyValuePair.Key, new List<SPPersistedObjectMetadata>(), allObjects);
				}
			}
		}

		// Token: 0x06004F75 RID: 20341 RVA: 0x0026A4C4 File Offset: 0x002686C4
		private static void ValidateNoCycles(SPPersistedObjectMetadata Node, List<SPPersistedObjectMetadata> dependents, IDictionary<Guid, SPPersistedObjectMetadata> allObjects)
		{
			if (dependents.Contains(Node))
			{
				throw new ArgumentException("Cyclic loop in Node Prerequisites detected! (" + SPConfigurationImporter.GetLoopDebugString(Node, dependents) + ")");
			}
			dependents.Add(Node);
			foreach (SPPersistedObjectMetadata sppersistedObjectMetadata in allObjects[Node.Id].Dependants)
			{
				SPConfigurationImporter.ValidateNoCycles(sppersistedObjectMetadata, dependents, allObjects);
			}
			dependents.RemoveAt(dependents.Count - 1);
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x0026A560 File Offset: 0x00268760
		private static string GetLoopDebugString(SPPersistedObjectMetadata Node, List<SPPersistedObjectMetadata> dependents)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = dependents.IndexOf(Node); i < dependents.Count; i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} -->", new object[] { dependents[i] });
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} -->", new object[] { Node });
			return stringBuilder.ToString();
		}

		// Token: 0x06004F77 RID: 20343 RVA: 0x0026A5D0 File Offset: 0x002687D0
		private static List<SPPersistedObjectMetadata> GetTopoSortedList(IDictionary<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> graph)
		{
			List<SPPersistedObjectMetadata> list = new List<SPPersistedObjectMetadata>();
			LinkedList<SPPersistedObjectMetadata> linkedList = new LinkedList<SPPersistedObjectMetadata>();
			using (IEnumerator<KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>>> enumerator = graph.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> keyValuePair = enumerator.Current;
					if (keyValuePair.Value.Count == 0)
					{
						linkedList.AddLast(keyValuePair.Key);
					}
				}
				goto IL_00D0;
			}
			IL_0054:
			SPPersistedObjectMetadata value = linkedList.First.Value;
			linkedList.RemoveFirst();
			list.Add(value);
			foreach (KeyValuePair<SPPersistedObjectMetadata, List<SPPersistedObjectMetadata>> keyValuePair2 in graph)
			{
				if (keyValuePair2.Value.Count > 0)
				{
					keyValuePair2.Value.Remove(value);
					if (keyValuePair2.Value.Count == 0)
					{
						linkedList.AddLast(keyValuePair2.Key);
					}
				}
			}
			IL_00D0:
			if (linkedList.Count <= 0)
			{
				return list;
			}
			goto IL_0054;
		}

		// Token: 0x04003031 RID: 12337
		public static string ConfigurationDirectory = SPUtility.GetCurrentGenericSetupPath("CONFIG\\SPPersistedObjects");

		// Token: 0x04003032 RID: 12338
		private static string FlightingSentinel = Path.Combine(SPConfigurationImporter.ConfigurationDirectory, "UseStaticConfig.txt");
	}
}
