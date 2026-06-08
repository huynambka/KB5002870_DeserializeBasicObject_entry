using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.FileSync;

internal interface IXmlBuilder<T>
{
	Stream BuildXmlStream(T inputData);

	XmlDocument BuildXmlDocument(T inputData);
}
