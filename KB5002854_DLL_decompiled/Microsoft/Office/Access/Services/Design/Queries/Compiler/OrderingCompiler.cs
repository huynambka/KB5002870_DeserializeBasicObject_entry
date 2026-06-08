using System;
using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class OrderingCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Order";

	internal OrderingCompiler()
		: base("Order")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Direction");
		bool flag = true;
		if (!DesignUtilities.ValidQualifiedFieldName(axlAttribute))
		{
			ULS.SendTraceTag(139978u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "OrderingCompiler.ExecuteCompilation: invalid field name provided for order. Name:{0}", axlAttribute);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!DesignUtilities.IsValidAxlName(axlAttribute2))
		{
			ULS.SendTraceTag(139979u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "OrderingCompiler.ExecuteCompilation: invalid sourcename provided for order. Source:{0}", axlAttribute2);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!string.IsNullOrEmpty(axlAttribute3) && string.Equals(axlAttribute3, "Descending", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		AddDirectOrder(queryObject, axlAttribute2, axlAttribute, flag);
	}

	private static void AddDirectOrder(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, string sourceName, string name, bool ascending)
	{
		QueryObjectOutputDirect queryObjectOutputDirect = queryObject.Outputs.FindDirectOutput(sourceName, name);
		if (queryObjectOutputDirect == null)
		{
			ULS.SendTraceTag(319692u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "OrderingCompiler.AddDirectOrder: direct order is not in outputs. Source: {0}, Name: {1} ", sourceName, name);
			throw new QueryException(AccessServerMessageId.QueryException_OrderNotInOutputs);
		}
		queryObject.Ordering.Add(new QueryObjectOrder(queryObjectOutputDirect, ascending));
	}
}
