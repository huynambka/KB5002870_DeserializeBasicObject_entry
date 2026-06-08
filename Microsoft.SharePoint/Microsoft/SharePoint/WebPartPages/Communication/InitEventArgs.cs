using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DFB RID: 11771
	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public class InitEventArgs : EventArgs
	{
		// Token: 0x0601C88D RID: 116877 RVA: 0x009BF063 File Offset: 0x009BD263
		internal virtual void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
		}

		// Token: 0x0601C88E RID: 116878 RVA: 0x009BF065 File Offset: 0x009BD265
		internal virtual bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			return false;
		}
	}
}
