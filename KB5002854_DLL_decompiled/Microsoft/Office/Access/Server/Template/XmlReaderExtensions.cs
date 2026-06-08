using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Template;

internal static class XmlReaderExtensions
{
	internal static void ReadToFollowingOrFail(this XmlReader reader, string element)
	{
		if (!reader.ReadToFollowing(element))
		{
			ULS.SendTraceTag(930314347u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "XmlReaderExtensions.ReadToFollowingOrFail: Did not find expected element: {0}", element);
			throw new XmlException();
		}
	}

	internal static void ReadToFollowingOrFail(this XmlReader reader, string localName, string namespaceUri)
	{
		if (!reader.ReadToFollowing(localName, namespaceUri))
		{
			ULS.SendTraceTag(1647654763u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "XmlReaderExtensions.ReadToFollowingOrFail: Did not find expected element {0} with namespace {1}", localName, namespaceUri);
			throw new XmlException();
		}
	}

	internal static void ReadToDescendantOrFail(this XmlReader reader, string element)
	{
		if (!reader.ReadToDescendant(element))
		{
			ULS.SendTraceTag(930314351u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "XmlReaderExtensions.ReadToDescendantOrFail: Did not find expected element: {0}", element);
			throw new XmlException();
		}
	}
}
