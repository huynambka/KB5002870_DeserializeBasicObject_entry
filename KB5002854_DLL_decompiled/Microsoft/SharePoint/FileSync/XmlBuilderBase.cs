using System;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal abstract class XmlBuilderBase<T> : IXmlBuilder<T>
{
	private static Guid s_DisableOfficeMain3410015Fix = new Guid("C00B4924-B5AB-4772-9D14-7AFDAA5BAC0B");

	private static bool DisableOfficeMain3410015Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3410015Fix, "02/09/2018", "DisableOfficeMain3410015Fix");

	public Stream BuildXmlStream(T inputData)
	{
		XmlDocument xmlDocument = BuildXml(inputData);
		Stream stream = null;
		stream = ((!DisableOfficeMain3410015Fix) ? ((Stream)new SPChunkedStream()) : ((Stream)new MemoryStream()));
		xmlDocument.Save(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		return stream;
	}

	public XmlDocument BuildXmlDocument(T inputData)
	{
		return BuildXml(inputData);
	}

	protected abstract XmlDocument BuildXml(T inputData);
}
