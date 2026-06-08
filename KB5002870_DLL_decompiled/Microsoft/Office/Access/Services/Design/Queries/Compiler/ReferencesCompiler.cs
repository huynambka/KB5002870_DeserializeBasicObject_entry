using System;
using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class ReferencesCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Reference";

	internal ReferencesCompiler()
		: base("Reference")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Alias");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Type");
		bool isQuery = false;
		QueryObjectParameters queryObjectParameters = new QueryObjectParameters();
		if (string.IsNullOrEmpty(axlAttribute))
		{
			ULS.SendTraceTag(139994u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ReferencesCompiler.ExecuteCompilation: Source name is empty.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!DesignUtilities.IsValidAxlName(axlAttribute))
		{
			ULS.SendTraceTag(139995u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ReferencesCompiler.ExecuteCompilation: invalid source name provided. Name:{0}", axlAttribute);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!string.IsNullOrEmpty(axlAttribute2) && !DesignUtilities.IsValidAxlName(axlAttribute2))
		{
			ULS.SendTraceTag(139996u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ReferencesCompiler.ExecuteCompilation: invalid alias provided. Alias:{0}", axlAttribute2);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (xmlReader.ReadToDescendant("ReferenceParameters", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
		{
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement() && xmlReader.LocalName.Equals("Parameter"))
				{
					QueryObjectParameter parameter = ParametersCompiler.CompileParameter(queryObject, xmlReader);
					queryObjectParameters.Add(parameter);
					queryObject.Parameters.Add(parameter);
				}
				else if (xmlReader.NodeType == XmlNodeType.EndElement && xmlReader.LocalName.Equals("ReferenceParameters"))
				{
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(axlAttribute3) && !string.IsNullOrEmpty(axlAttribute3) && string.Equals(axlAttribute3, "Query", StringComparison.OrdinalIgnoreCase))
		{
			isQuery = true;
		}
		QueryObjectSource queryObjectSource = new QueryObjectSource(axlAttribute, axlAttribute2, isQuery, queryObjectParameters, null);
		queryObject.Sources.Add(queryObjectSource);
		queryObject.Joins.Add(queryObjectSource);
	}
}
