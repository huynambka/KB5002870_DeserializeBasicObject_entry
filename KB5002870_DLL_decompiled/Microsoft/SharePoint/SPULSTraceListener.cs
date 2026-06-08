using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPULSTraceListener : TraceListener
{
	public SPULSTraceListener()
		: base("SPUlsTraceListener")
	{
	}

	public override void WriteLine(string message)
	{
		Write(message);
	}

	public override void Write(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return;
		}
		if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1702244984u, ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.Verbose, message);
		}
		else
		{
			if (!message.StartsWith("<TraceRecord", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			using StringReader input = new StringReader(message);
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.ReadToDescendant("Description"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "WCF: {0} ", new object[1] { xmlTextReader.ReadInnerXml() });
				if (xmlTextReader.ReadToNextSibling("ExtendedData") && xmlTextReader.ReadToDescendant("ActivityName"))
				{
					stringBuilder.Append(xmlTextReader.ReadInnerXml());
				}
				ULS.SendTraceTag(1702244985u, ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.VerboseEx, stringBuilder.ToString());
			}
		}
	}

	public override void Fail(string message, string detailMessage)
	{
		ULS.SendTraceTag(1702244986u, ULSCat.msoulscat_WSS_ServiceConnections, ULSTraceLevel.High, "System.ServiceModel: {0} Error Details: {1}", message, detailMessage);
	}
}
