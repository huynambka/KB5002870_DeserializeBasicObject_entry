using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class FieldNameHelper
{
	private Hashtable fieldNameTable = new Hashtable();

	public string FieldNameEncode(string dataToEncode)
	{
		return FieldNameEncode(dataToEncode, bEncoded: false);
	}

	public string FieldNameEncode(string dataToEncode, bool bEncoded)
	{
		string text = (string)fieldNameTable[dataToEncode];
		if (text != null)
		{
			return text;
		}
		text = ((!bEncoded) ? XmlConvert.EncodeLocalName(dataToEncode) : dataToEncode);
		fieldNameTable[dataToEncode] = text;
		return text;
	}
}
