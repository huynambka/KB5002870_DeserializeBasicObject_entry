using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class RestrictionCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Restriction";

	internal RestrictionCompiler()
		: base("Restriction")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		xmlReader.ReadStartElement("Restriction", "http://schemas.microsoft.com/office/accessservices/2010/12/application");
		queryObject.Restriction = QueryUtilities.ParseExpression(xmlReader, queryObject.ReferenceResolver);
		xmlReader.ReadEndElement();
	}
}
