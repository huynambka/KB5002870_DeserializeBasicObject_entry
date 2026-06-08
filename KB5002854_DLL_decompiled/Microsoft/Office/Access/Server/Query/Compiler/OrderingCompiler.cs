using System;
using System.Xml;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class OrderingCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Order";

	internal OrderingCompiler()
		: base("Order")
	{
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Direction");
		bool flag = true;
		if (string.IsNullOrEmpty(axlAttribute))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidOrderPropertyName);
		}
		if (string.IsNullOrEmpty(axlAttribute2))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidOrderSourceName);
		}
		QueryObjectSource queryObjectSource = queryObject.Sources.Find(axlAttribute2);
		if (queryObjectSource == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidOrderSourceName);
		}
		SchemaField schemaField = context.MetaDataCache.FindFieldByDisplayName(queryObjectSource.Name, axlAttribute);
		if (schemaField == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidOrderPropertyName);
		}
		if (!string.IsNullOrEmpty(axlAttribute3) && string.Equals(axlAttribute3, "Descending", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		QueryObjectSourceField field = new QueryObjectSourceField(schemaField, queryObjectSource);
		queryObject.LocalOrdering.Add(new QueryObjectOrder(field, flag));
	}
}
