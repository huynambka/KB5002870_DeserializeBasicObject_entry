using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "Template")]
public class TemplateInfo
{
	[XmlAttribute]
	public int ID;

	[XmlAttribute]
	public string Title;

	[XmlAttribute]
	public string Name;

	[XmlAttribute]
	public bool IsUnique;

	[XmlAttribute]
	public bool IsHidden;

	[XmlAttribute]
	public string Description;

	[XmlAttribute]
	public string ImageUrl;

	[XmlAttribute]
	public bool IsCustom;

	[XmlAttribute]
	public bool IsSubWebOnly;

	[XmlAttribute]
	public bool IsRootWebOnly;

	[XmlAttribute]
	public string DisplayCategory;

	[XmlAttribute]
	public string FilterCategories;

	[XmlAttribute]
	public bool HasProvisionClass;
}
