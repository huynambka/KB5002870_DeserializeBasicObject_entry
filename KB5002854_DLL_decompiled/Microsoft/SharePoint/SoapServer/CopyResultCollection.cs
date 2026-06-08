using System.Collections;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "CopyResultCollection")]
public class CopyResultCollection : ArrayList
{
	public new CopyResult this[int i] => (CopyResult)((ArrayList)this)[i];
}
