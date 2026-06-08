using System.Collections;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "FieldInformationCollection")]
public class FieldInformationCollection : ArrayList
{
	public new FieldInformation this[int i]
	{
		get
		{
			return (FieldInformation)((ArrayList)this)[i];
		}
		set
		{
			((ArrayList)this)[i] = value;
		}
	}
}
