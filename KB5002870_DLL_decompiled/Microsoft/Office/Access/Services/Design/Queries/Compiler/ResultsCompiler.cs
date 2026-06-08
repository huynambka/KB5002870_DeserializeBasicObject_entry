using System.Xml;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class ResultsCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Property";

	internal ResultsCompiler()
		: base("Property")
	{
	}

	internal override void ExecuteCompilation(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Alias");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		string axlAttribute4 = QueryUtilities.GetAxlAttribute(xmlReader, "All");
		Expression expression = null;
		QueryObjectSource queryObjectSource = null;
		bool flag = false;
		if (!string.IsNullOrEmpty(axlAttribute) && !DesignUtilities.ValidQualifiedFieldName(axlAttribute))
		{
			ULS.SendTraceTag(139997u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ResultsCompiler.ExecuteCompilation: invalid output name provided. Name:{0}", axlAttribute);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!string.IsNullOrEmpty(axlAttribute2) && !DesignUtilities.IsValidAxlName(axlAttribute2))
		{
			ULS.SendTraceTag(139998u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ResultsCompiler.ExecuteCompilation: invalid output alias provided. Alias:{0}", axlAttribute2);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		if (!string.IsNullOrEmpty(axlAttribute4))
		{
			flag = XmlConvert.ToBoolean(axlAttribute4);
		}
		if (xmlReader.ReadToDescendant("Expression", "http://schemas.microsoft.com/office/accessservices/2010/12/application"))
		{
			expression = QueryUtilities.ParseExpression(xmlReader, queryObject.ReferenceResolver);
		}
		if (!string.IsNullOrEmpty(axlAttribute3))
		{
			queryObjectSource = queryObject.Sources.Find(axlAttribute3);
			if (queryObjectSource == null)
			{
				ULS.SendTraceTag(140000u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ResultsCompiler.ExecuteCompilation: invalid sourcename provided for output. Source:{0}", axlAttribute3);
				throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
			}
		}
		if (flag)
		{
			if (!string.IsNullOrEmpty(axlAttribute) || !string.IsNullOrEmpty(axlAttribute2) || expression != null)
			{
				ULS.SendTraceTag(140001u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ResultsCompiler.ExecuteCompilation: All Output property contains prohibeted attributes.");
				throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
			}
			AddAllProperties(queryObject, queryObjectSource);
		}
		else if (expression != null)
		{
			if (string.IsNullOrEmpty(axlAttribute2) || queryObjectSource != null || !string.IsNullOrEmpty(axlAttribute) || flag)
			{
				ULS.SendTraceTag(140002u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ResultsCompiler.ExecuteCompilation: Calculated Output property is not in the right format.");
				throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
			}
			AddCalculatedProperty(queryObject, expression, axlAttribute2);
		}
		else
		{
			if (queryObjectSource == null || string.IsNullOrEmpty(axlAttribute) || flag || expression != null)
			{
				ULS.SendTraceTag(140003u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "ResultsCompiler.ExecuteCompilation: Direct Output property is not int the right format.");
				throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
			}
			AddSourceProperty(queryObject, queryObjectSource, axlAttribute2, axlAttribute);
		}
	}

	private static void AddAllProperties(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, QueryObjectSource source)
	{
		if (source != null)
		{
			AddSourceFieldsAsDirectOutput(queryObject, source);
			return;
		}
		foreach (QueryObjectSource source2 in queryObject.Sources)
		{
			AddSourceFieldsAsDirectOutput(queryObject, source2);
		}
	}

	private static void AddSourceFieldsAsDirectOutput(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, QueryObjectSource source)
	{
		AccessObjectSchema sourceSchemaFromCache = queryObject.Sources.GetSourceSchemaFromCache(source.Name);
		foreach (Column value in sourceSchemaFromCache.Columns.Values)
		{
			AddSourceProperty(queryObject, source, null, value.Name);
		}
	}

	private static void AddSourceProperty(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, QueryObjectSource source, string alias, string name)
	{
		QueryObjectOutputDirect queryObjectOutputDirect = null;
		queryObjectOutputDirect = new QueryObjectOutputDirect(source, name, alias);
		queryObject.Outputs.Add(queryObjectOutputDirect);
		if (alias != null)
		{
			if (queryObject.Outputs.AliasMap.ContainsKey(alias))
			{
				ULS.SendTraceTag(844376u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryObjectOutputs.AddSourceProperty: duplicate alias provided. Alias:{0}", alias);
				throw new QueryException(AccessServerMessageId.QueryException_AmbiguousAliasProvided, alias);
			}
			queryObject.Outputs.AliasMap.Add(alias, queryObjectOutputDirect);
		}
		else
		{
			queryObject.Outputs.UnaliasedFieldNameMap.Add(queryObjectOutputDirect.DisplayName, queryObjectOutputDirect);
		}
	}

	private static void AddCalculatedProperty(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, Expression expression, string alias)
	{
		QueryObjectOutputCalculated queryObjectOutputCalculated = null;
		queryObjectOutputCalculated = new QueryObjectOutputCalculated(expression, alias);
		queryObject.Outputs.Add(queryObjectOutputCalculated);
		if (queryObject.Outputs.AliasMap.ContainsKey(queryObjectOutputCalculated.Alias))
		{
			ULS.SendTraceTag(844377u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryObjectOutputs.AddCalculatedProperty: duplicate alias provided. Alias:{0}", alias);
			throw new QueryException(AccessServerMessageId.QueryException_AmbiguousAliasProvided, queryObjectOutputCalculated.Alias);
		}
		queryObject.Outputs.AliasMap.Add(alias, queryObjectOutputCalculated);
	}
}
