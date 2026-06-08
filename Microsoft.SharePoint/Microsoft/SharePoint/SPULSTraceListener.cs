using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B7C RID: 2940
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPULSTraceListener : TraceListener
	{
		// Token: 0x06007D01 RID: 32001 RVA: 0x0039454B File Offset: 0x0039274B
		public SPULSTraceListener()
			: base("SPUlsTraceListener")
		{
		}

		// Token: 0x06007D02 RID: 32002 RVA: 0x00394558 File Offset: 0x00392758
		public override void WriteLine(string message)
		{
			this.Write(message);
		}

		// Token: 0x06007D03 RID: 32003 RVA: 0x00394564 File Offset: 0x00392764
		public override void Write(string message)
		{
			if (string.IsNullOrEmpty(message))
			{
				return;
			}
			if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1702244984U, ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.Verbose, message);
				return;
			}
			if (message.StartsWith("<TraceRecord", StringComparison.OrdinalIgnoreCase))
			{
				using (StringReader stringReader = new StringReader(message))
				{
					XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader.ReadToDescendant("Description"))
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "WCF: {0} ", new object[] { xmlTextReader.ReadInnerXml() });
						if (xmlTextReader.ReadToNextSibling("ExtendedData") && xmlTextReader.ReadToDescendant("ActivityName"))
						{
							stringBuilder.Append(xmlTextReader.ReadInnerXml());
						}
						ULS.SendTraceTag(1702244985U, ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.VerboseEx, stringBuilder.ToString());
					}
				}
			}
		}

		// Token: 0x06007D04 RID: 32004 RVA: 0x00394658 File Offset: 0x00392858
		public override void Fail(string message, string detailMessage)
		{
			ULS.SendTraceTag(1702244986U, ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.High, "System.ServiceModel: {0} Error Details: {1}", new object[] { message, detailMessage });
		}
	}
}
