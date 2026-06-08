using System.Collections.Generic;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyWriterO15 : IWriter<ICollection<DataModelingHierarchy>, DataModelingHierarchy>
{
	private DataModelingTableAmo dmTable;

	public DMHierarchyWriterO15(DataModelingTableAmo table)
	{
		dmTable = table;
	}

	public void WriteToServer(ICollection<DataModelingHierarchy> objectCollection, DataModelingSandbox sandbox)
	{
		DMHierarchyUtils.WriteNonEmptyHierarchies(dmTable, objectCollection);
		WriteEmptyHierarchiesO15(objectCollection, (DataModelingSandboxAmo)sandbox.Impl);
	}

	private void WriteEmptyHierarchiesO15(ICollection<DataModelingHierarchy> hierarchies, DataModelingSandboxAmo sandbox)
	{
		((ModelComponent)dmTable.Dimension).Annotations.Remove("UnnamedHierarchies");
		List<string> list = new List<string>();
		foreach (string emptyHierarchy in DMHierarchyUtils.GetEmptyHierarchies(hierarchies))
		{
			list.Add(emptyHierarchy);
		}
		WriteHierarchyNamesIntoAnnotationForO15(((ModelComponent)dmTable.Dimension).Annotations, list);
		sandbox.UpdateServerObject((MajorObject)(object)dmTable.Dimension, (UpdateOptions)0);
	}

	private static void WriteHierarchyNamesIntoAnnotationForO15(AnnotationCollection annotations, IList<string> hierarchyNames)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (hierarchyNames != null && hierarchyNames.Count > 0)
		{
			XmlNode xmlNode = ConvertToXmlNode(hierarchyNames);
			annotations.Add(new Annotation("UnnamedHierarchies", xmlNode));
		}
	}

	private static XmlNode ConvertToXmlNode(IList<string> hierarchyNames)
	{
		if (hierarchyNames == null || hierarchyNames.Count == 0)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "HierarchyNames", string.Empty);
		foreach (string hierarchyName in hierarchyNames)
		{
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Value", string.Empty);
			xmlNode2.InnerText = hierarchyName;
			xmlNode.AppendChild(xmlNode2);
		}
		return xmlNode;
	}
}
