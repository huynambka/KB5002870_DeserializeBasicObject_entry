using System.Xml.Serialization;

namespace Microsoft.Office.Access.SharedClient;

public class FieldList
{
	[XmlElement("Field")]
	public string[] List { get; set; }

	public FieldList()
	{
	}

	public FieldList(string[] fields)
	{
		List = fields;
	}
}
