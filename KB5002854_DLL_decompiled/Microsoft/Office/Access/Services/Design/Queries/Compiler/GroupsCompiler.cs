using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class GroupsCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Group";

	internal GroupsCompiler()
		: base("Group")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		QueryObjectSource queryObjectSource = null;
		if (!DesignUtilities.ValidQualifiedFieldName(axlAttribute))
		{
			ULS.SendTraceTag(262815u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "GroupsCompiler.ExecuteCompilation: invalid group name provided. Name:{0}", axlAttribute);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		queryObjectSource = queryObject.Sources.Find(axlAttribute2);
		if (queryObjectSource == null)
		{
			ULS.SendTraceTag(262817u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "GroupsCompiler.ExecuteCompilation: invalid sourcename provided for group by element. Source:{0}", axlAttribute2);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		AddDirectGroup(queryObject, queryObjectSource, axlAttribute);
	}

	private static void AddDirectGroup(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, QueryObjectSource source, string name)
	{
		QueryObjectGroupDirect queryObjectGroupDirect = null;
		queryObjectGroupDirect = new QueryObjectGroupDirect(source, name);
		queryObject.Groups.Add(queryObjectGroupDirect);
	}
}
