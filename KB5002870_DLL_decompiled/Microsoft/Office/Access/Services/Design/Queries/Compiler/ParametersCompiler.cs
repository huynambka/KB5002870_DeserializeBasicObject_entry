using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class ParametersCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Parameter";

	internal ParametersCompiler()
		: base("Parameter")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		queryObject.Parameters.Add(CompileParameter(queryObject, xmlReader));
	}

	internal static QueryObjectParameter CompileParameter(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Type");
		if (!DesignUtilities.IsValidAxlName(axlAttribute) || !SqlSecurity.IsSafeVariableName(axlAttribute))
		{
			ULS.SendTraceTag(659938u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ParametersCompiler.ExecuteCompilation: empty/invalid parameter name provided.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (string.IsNullOrEmpty(axlAttribute2))
		{
			ULS.SendTraceTag(659939u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ParametersCompiler.ExecuteCompilation: empty parameter type provided.");
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		TypeInformation typeInformationFromAxlTypeAttribute = DesignUtilities.GetTypeInformationFromAxlTypeAttribute(axlAttribute2);
		return new QueryObjectParameter(axlAttribute, typeInformationFromAxlTypeAttribute);
	}
}
