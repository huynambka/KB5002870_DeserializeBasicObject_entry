using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class GroupRestrictionCompiler : BaseCompiler
{
	private const string CompilerNodeName = "GroupRestriction";

	internal GroupRestrictionCompiler()
		: base("GroupRestriction")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		xmlReader.ReadStartElement("GroupRestriction", "http://schemas.microsoft.com/office/accessservices/2010/12/application");
		queryObject.GroupRestriction = QueryUtilities.ParseExpression(xmlReader, queryObject.ReferenceResolver);
		xmlReader.ReadEndElement();
	}
}
