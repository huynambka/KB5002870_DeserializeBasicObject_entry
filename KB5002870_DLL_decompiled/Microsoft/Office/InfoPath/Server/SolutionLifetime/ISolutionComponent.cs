using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal interface ISolutionComponent : IBinarySerializable
{
	void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context);

	void Deserialize(EnhancedBinaryReader reader);

	bool ViewIsImmutableForFirstRequest();
}
