using System.Xml;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class ParametersCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Parameter";

	internal ParametersCompiler()
		: base("Parameter")
	{
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Type");
		if (string.IsNullOrEmpty(axlAttribute))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterName);
		}
		if (string.IsNullOrEmpty(axlAttribute2))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterType);
		}
		if (string.IsNullOrEmpty(axlAttribute2))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterType);
		}
		QueryObjectParameterType type = axlAttribute2 switch
		{
			"Number" => QueryObjectParameterType.Number, 
			"Text" => QueryObjectParameterType.Text, 
			"Date/Time" => QueryObjectParameterType.DateTime, 
			"Yes/No" => QueryObjectParameterType.YesNo, 
			"Currency" => QueryObjectParameterType.Currency, 
			_ => throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterType), 
		};
		queryObject.Parameters.Add(new QueryObjectParameter(axlAttribute, type));
	}
}
