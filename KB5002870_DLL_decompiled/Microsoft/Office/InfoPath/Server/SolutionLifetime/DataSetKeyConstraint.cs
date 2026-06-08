using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataSetKeyConstraint : DataSetUniqueConstraint
{
	internal DataSetKeyConstraint(XmlSchemaIdentityConstraint constraint, Solution solution, XmlNamespaceManager namespaceManager, SchemaNavigator dataSetSchemaNavigator)
		: base(constraint, solution, namespaceManager, dataSetSchemaNavigator)
	{
	}

	internal DataSetKeyConstraint(EnhancedBinaryReader reader, Solution solution)
		: base(reader, solution)
	{
	}

	internal override void OnChange(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation == 4)
		{
			ValidateOne(XPathNavigatorHost.UnWrap(xmlEventArgs.Site));
		}
	}
}
