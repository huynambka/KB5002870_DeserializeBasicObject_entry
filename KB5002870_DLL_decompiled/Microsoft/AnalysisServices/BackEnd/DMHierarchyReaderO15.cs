using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyReaderO15 : IReader<DataModelingHierarchyCollection, DataModelingHierarchy>
{
	public IEnumerable<DataModelingHierarchy> ReadFromServer(DataModelingHierarchyCollection collection, DataModelingSandbox sandbox)
	{
		foreach (DataModelingHierarchy item in DMHierarchyUtils.ReadNonEmptyHierarchies(collection, (DataModelingTableAmo)collection.Table))
		{
			yield return item;
		}
		foreach (DataModelingHierarchy item2 in ReadEmptyHierarchiesO15(collection, (DataModelingTableAmo)collection.Table))
		{
			yield return item2;
		}
	}

	private static IEnumerable<DataModelingHierarchy> ReadEmptyHierarchiesO15(DataModelingHierarchyCollection collection, DataModelingTableAmo table)
	{
		IEnumerable<string> emptyHierarchyNames = TryLoadAnnotatedHierarchyNamesForO15(((ModelComponent)table.Dimension).Annotations);
		foreach (string emptyHierarchyName in emptyHierarchyNames)
		{
			yield return DMHierarchyUtils.LoadEmptyHierarchy(collection, emptyHierarchyName, table);
		}
	}

	private static IEnumerable<string> TryLoadAnnotatedHierarchyNamesForO15(AnnotationCollection annotations)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		string[] result = new string[0];
		XmlNode xmlNode = null;
		foreach (Annotation item in (IEnumerable)annotations)
		{
			Annotation val = item;
			if (string.CompareOrdinal(val.Name, "UnnamedHierarchies") == 0)
			{
				try
				{
					xmlNode = val.Value;
				}
				catch (ArgumentException)
				{
					xmlNode = null;
				}
				break;
			}
		}
		if (xmlNode != null)
		{
			IList<string> list = ConvertFromXmlNode(xmlNode);
			if (list != null)
			{
				result = list.ToArray();
			}
		}
		return result;
	}

	private static IList<string> ConvertFromXmlNode(XmlNode xmlNodeHierarchyNames)
	{
		List<string> list = null;
		if (xmlNodeHierarchyNames == null)
		{
			return list;
		}
		if (string.CompareOrdinal(xmlNodeHierarchyNames.Name, "HierarchyNames") != 0)
		{
			return list;
		}
		foreach (XmlNode childNode in xmlNodeHierarchyNames.ChildNodes)
		{
			if (string.CompareOrdinal(childNode.Name, "Value") == 0)
			{
				if (list == null)
				{
					list = new List<string>();
				}
				list.Add(childNode.InnerText);
			}
		}
		return list;
	}
}
