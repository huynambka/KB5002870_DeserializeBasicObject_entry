using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPerspectiveReaderAmo : IDataModelingPerspectiveReader
{
	private const string EMPTY_HIERARCHY_NAMES = "PerspectiveEmptyHierarchyNames";

	private const string EMPTY_HIERARCHIES_PROPERTY_NAME = "EmptyHierarchyNames";

	private const char EMPTY_HIERARCHY_NAMES_DELIMITER = ',';

	private const string PERSPECTIVE_NODE_NAME = "Perspective";

	private const string PERSPECTIVE_NODES_ROOT_NAME = "Perspectives";

	private const string TABLE_NAME_PROPERTY_NAME = "Name";

	private const string TABLE_NODE_NAME = "Table";

	private const string TABLE_NODES_ROOT_NAME = "Tables";

	private DataModelingSandbox _sandbox;

	public IEnumerable<DataModelingPerspective> Read(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		_sandbox = sandbox;
		Cube cube = ((DataModelingSandboxAmo)_sandbox.Impl).Cube;
		if (cube == null)
		{
			yield break;
		}
		XmlDocument emptyHierarchiesAnnotationDoc = null;
		try
		{
			Annotation val = ((ModelComponent)cube).Annotations.Find("PerspectiveEmptyHierarchyNames");
			if (val != null)
			{
				emptyHierarchiesAnnotationDoc = new XmlDocument();
				emptyHierarchiesAnnotationDoc.LoadXml(val.Value.Value);
			}
		}
		catch
		{
		}
		foreach (Perspective item in (ModelComponentCollection)cube.Perspectives)
		{
			Perspective p = item;
			yield return LoadPerspective(p, emptyHierarchiesAnnotationDoc);
		}
	}

	private DataModelingPerspective LoadPerspective(Perspective p, XmlDocument emptyHierarchiesAnnotationDoc)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		DataModelingPerspective dataModelingPerspective = new DataModelingPerspective(_sandbox, _sandbox.Perspectives);
		dataModelingPerspective.Name = ((NamedComponent)p).Name;
		dataModelingPerspective.Description = ((NamedComponent)p).Description;
		dataModelingPerspective.Translations.CopyFrom(p.Translations);
		string text = "[^" + Regex.Escape("").Replace("]", "\\]") + "]";
		string empty = string.Empty;
		empty = ((!text.Contains("[^]")) ? ("\\A\\[Measures\\]\\.\\[(?<name>" + text + "+)\\]\\Z") : "\\A\\[Measures\\]\\.\\[(?<name>.+)\\]\\Z");
		Regex regex = new Regex(empty);
		foreach (PerspectiveCalculation item in (ModelComponentCollection)p.Calculations)
		{
			PerspectiveCalculation val = item;
			if ((int)val.Type != 0)
			{
				continue;
			}
			string name = val.Name;
			Match match = regex.Match(name);
			if (!match.Success)
			{
				continue;
			}
			string value = match.Groups["name"].Value;
			if (!value.StartsWith("__", StringComparison.Ordinal))
			{
				DataModelingMeasure dataModelingObject = null;
				if (_sandbox.Measures.TryGetObject(value, out dataModelingObject))
				{
					MeasureRef reference = new MeasureRef(dataModelingObject);
					dataModelingPerspective.Add(reference);
				}
			}
		}
		foreach (PerspectiveDimension item2 in (ModelComponentCollection)p.Dimensions)
		{
			PerspectiveDimension val2 = item2;
			string name2 = ((NamedComponent)val2.Dimension).Name;
			foreach (PerspectiveAttribute item3 in (ModelComponentCollection)val2.Attributes)
			{
				PerspectiveAttribute val3 = item3;
				string name3 = ((NamedComponent)val3.Attribute).Name;
				ColumnRef reference2 = new ColumnRef(name2, name3);
				dataModelingPerspective.Add(reference2);
			}
			foreach (PerspectiveHierarchy item4 in (ModelComponentCollection)val2.Hierarchies)
			{
				PerspectiveHierarchy val4 = item4;
				HierarchyRef reference3 = new HierarchyRef(name2, ((NamedComponent)val4.Hierarchy).Name);
				dataModelingPerspective.Add(reference3);
			}
		}
		if (emptyHierarchiesAnnotationDoc == null)
		{
			return dataModelingPerspective;
		}
		try
		{
			string xpath = string.Format(CultureInfo.InvariantCulture, "//{0}/{1}[@Name='{2}']/{3}/{4}", "Perspectives", "Perspective", ((NamedComponent)p).Name, "Tables", "Table");
			XmlNodeList xmlNodeList = emptyHierarchiesAnnotationDoc.SelectNodes(xpath);
			foreach (XmlNode item5 in xmlNodeList)
			{
				string attributeValue = GetAttributeValue(item5, "Name");
				string attributeValue2 = GetAttributeValue(item5, "EmptyHierarchyNames");
				string[] array = attributeValue2.Split(',');
				foreach (string hierarchyName in array)
				{
					HierarchyRef reference4 = new HierarchyRef(attributeValue, hierarchyName);
					dataModelingPerspective.Add(reference4);
				}
			}
		}
		catch
		{
		}
		return dataModelingPerspective;
	}

	private static string GetAttributeValue(XmlNode node, string attributeName)
	{
		if (node == null || node.Attributes[attributeName] == null || node.Attributes[attributeName].Value == null)
		{
			return string.Empty;
		}
		return node.Attributes[attributeName].Value;
	}
}
