using System;
using System.IO;
using System.Xml;

namespace System.Data
{
	// Token: 0x02000025 RID: 37
	internal static class XmlUtil
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00004330 File Offset: 0x00002530
		internal static XmlReader CreateSafeXmlReader(XmlReader innerReader)
		{
			XmlReaderSettings xmlReaderSettings = ((innerReader.Settings != null) ? innerReader.Settings.Clone() : new XmlReaderSettings());
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.IgnoreWhitespace = true;
			return XmlReader.Create(innerReader, xmlReaderSettings);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004374 File Offset: 0x00002574
		internal static XmlReader CreateSafeXmlReader(string xmlBlob)
		{
			return new XmlTextReader(new StringReader(xmlBlob))
			{
				XmlResolver = null,
				DtdProcessing = DtdProcessing.Prohibit
			};
		}
	}
}
