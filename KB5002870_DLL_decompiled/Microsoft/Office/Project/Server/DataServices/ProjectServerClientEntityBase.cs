using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Project.Server.DataServices;

public class ProjectServerClientEntityBase
{
	public IDictionary<string, FieldTypeValue> Fields { get; internal set; }

	public static void GenerateFields(XElement elem, ProjectServerClientEntityBase fieldInfo)
	{
		if (elem == null)
		{
			throw new ArgumentNullException("elem", "elem cannot be null");
		}
		foreach (XElement item in elem.Element(ODataUtil.xnContent).Elements(ODataUtil.xnProperties))
		{
			foreach (XNode item2 in item.Nodes())
			{
				XElement xElement = item2 as XElement;
				string localName = xElement.Name.LocalName;
				string basicPropertyTypeName = ODataUtil.GetBasicPropertyTypeName(xElement);
				fieldInfo.Fields.Add(new KeyValuePair<string, FieldTypeValue>(localName, new FieldTypeValue
				{
					TypeName = basicPropertyTypeName,
					TypeValue = ODataUtil.ConvertFromString(xElement.Value, basicPropertyTypeName)
				}));
			}
		}
	}
}
