using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class AppPropertiesList
{
	[DataMember]
	[XmlElement("AppProperty")]
	public List<AppProperty> Properties { get; set; }

	public void AddProperty(string name, string value)
	{
		AppProperty item = new AppProperty(name, value);
		Properties.Add(item);
	}

	public AppPropertiesList()
	{
		Properties = new List<AppProperty>();
	}

	public AppPropertiesList(List<AppProperty> objects)
	{
		Properties = objects;
	}
}
