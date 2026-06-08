using System.Collections;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "DestinationUrlCollection")]
public class DestinationUrlCollection : ArrayList
{
	public new string this[int i]
	{
		get
		{
			return (string)((ArrayList)this)[i];
		}
		set
		{
			((ArrayList)this)[i] = value;
		}
	}
}
