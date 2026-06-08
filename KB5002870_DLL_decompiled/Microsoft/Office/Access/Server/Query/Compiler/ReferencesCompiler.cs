using System.Xml;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class ReferencesCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Reference";

	internal ReferencesCompiler()
		: base("Reference")
	{
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Alias");
		if (string.IsNullOrEmpty(axlAttribute))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidReferenceSourceName, string.Empty);
		}
		IObjectMetaData objectMetaData = context.MetaDataCache[axlAttribute];
		if (objectMetaData == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidReferenceSourceName, axlAttribute);
		}
		if (objectMetaData.ObjectType != AccessServerObjectType.Entity && objectMetaData.ObjectType != AccessServerObjectType.Query)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidReferenceSourceType, objectMetaData.ObjectType);
		}
		QueryObjectSource source = new QueryObjectSource(objectMetaData, axlAttribute2);
		queryObject.Sources.Add(source);
	}
}
