using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB5 RID: 11701
	internal class FieldNameHelper
	{
		// Token: 0x0601C5FC RID: 116220 RVA: 0x009AC752 File Offset: 0x009AA952
		public string FieldNameEncode(string dataToEncode)
		{
			return this.FieldNameEncode(dataToEncode, false);
		}

		// Token: 0x0601C5FD RID: 116221 RVA: 0x009AC75C File Offset: 0x009AA95C
		public string FieldNameEncode(string dataToEncode, bool bEncoded)
		{
			string text = (string)this.fieldNameTable[dataToEncode];
			if (text != null)
			{
				return text;
			}
			if (bEncoded)
			{
				text = dataToEncode;
			}
			else
			{
				text = XmlConvert.EncodeLocalName(dataToEncode);
			}
			this.fieldNameTable[dataToEncode] = text;
			return text;
		}

		// Token: 0x040179B4 RID: 96692
		private Hashtable fieldNameTable = new Hashtable();
	}
}
