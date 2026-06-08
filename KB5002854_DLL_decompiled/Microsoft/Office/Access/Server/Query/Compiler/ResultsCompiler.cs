using System;
using System.Xml;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class ResultsCompiler : BaseCompiler
{
	private const string CompilerNodeName = "Property";

	internal ResultsCompiler()
		: base("Property")
	{
	}

	internal override void ExecuteCompilation(CompilerContext context, QueryObject queryObject, XmlReader xmlReader)
	{
		string axlAttribute = QueryUtilities.GetAxlAttribute(xmlReader, "Name");
		string axlAttribute2 = QueryUtilities.GetAxlAttribute(xmlReader, "Alias");
		string axlAttribute3 = QueryUtilities.GetAxlAttribute(xmlReader, "Source");
		string axlAttribute4 = QueryUtilities.GetAxlAttribute(xmlReader, "All");
		string text = null;
		QueryObjectSource queryObjectSource = null;
		bool flag = false;
		IObjectMetaData objectMetaData = null;
		if (!string.IsNullOrEmpty(axlAttribute) && !QueryUtilities.ValidQualifiedFieldName(axlAttribute))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidResultPropertyName, axlAttribute);
		}
		if (!string.IsNullOrEmpty(axlAttribute2) && !QueryUtilities.ValidObjectName(axlAttribute2))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidResultPropertyAlias, axlAttribute2);
		}
		if (!string.IsNullOrEmpty(axlAttribute4) && string.Equals("True", axlAttribute4, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
		}
		if (xmlReader.ReadToDescendant("Expression", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
		{
			text = xmlReader.ReadString();
			if (string.IsNullOrEmpty(text))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidResultExpression, text);
			}
			text = text.Trim();
			object result = null;
			if (!AbstractSyntaxTreeNode.CreateTree(CompilerContext.AstFunctions, 0, text, context.AstIndexer, out result))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidResultExpression, text);
			}
			if (!(result is AbstractSyntaxTreeNode))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidResultExpression, text);
			}
			xmlReader.Skip();
		}
		if (!string.IsNullOrEmpty(axlAttribute3))
		{
			queryObjectSource = queryObject.Sources.Find(axlAttribute3);
			if (queryObjectSource == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidResultPropertySource, axlAttribute3);
			}
			objectMetaData = context.MetaDataCache[queryObjectSource.Name];
			if (objectMetaData == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidResultPropertySource, axlAttribute3);
			}
		}
		if (flag)
		{
			if (!string.IsNullOrEmpty(axlAttribute) || !string.IsNullOrEmpty(axlAttribute2) || !string.IsNullOrEmpty(text))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidPropertyElement);
			}
			if (queryObjectSource == null)
			{
				foreach (QueryObjectSource source in queryObject.Sources)
				{
					objectMetaData = context.MetaDataCache[source.Name];
					if (objectMetaData == null)
					{
						throw new QueryException(AccessServerMessageId.QueryException_InvalidResultPropertySource, source.Alias);
					}
					AddAllProperties(context, queryObject, source, objectMetaData);
				}
				return;
			}
			AddAllProperties(context, queryObject, queryObjectSource, objectMetaData);
		}
		else if (!string.IsNullOrEmpty(text))
		{
			if (string.IsNullOrEmpty(axlAttribute2) || queryObjectSource != null || !string.IsNullOrEmpty(axlAttribute))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidPropertyElement);
			}
			AddCalculatedProperty(context, queryObject, text, axlAttribute2);
		}
		else
		{
			if (queryObjectSource == null || string.IsNullOrEmpty(axlAttribute))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidPropertyElement);
			}
			AddSourceProperty(context, queryObject, queryObjectSource, objectMetaData, axlAttribute2, axlAttribute);
		}
	}

	private static void AddAllProperties(CompilerContext context, QueryObject queryObject, QueryObjectSource source, IObjectMetaData metadata)
	{
		foreach (SchemaField field in metadata.Fields)
		{
			AddSourceProperty(context, queryObject, source, metadata, null, field.DisplayName);
		}
	}

	private static void AddSourceProperty(CompilerContext context, QueryObject queryObject, QueryObjectSource source, IObjectMetaData metadata, string alias, string propertyName)
	{
		QueryObjectSourceField queryObjectSourceField = null;
		QueryObjectOutputDirect queryObjectOutputDirect = null;
		SchemaField schemaField = metadata.Fields.FindByDisplayName(propertyName);
		if (schemaField == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidResultPropertyName, propertyName);
		}
		queryObjectSourceField = new QueryObjectSourceField(schemaField, source);
		if (queryObjectSourceField == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		queryObjectOutputDirect = new QueryObjectOutputDirect(queryObjectSourceField, alias, hidden: false);
		queryObject.Outputs.Add(queryObjectOutputDirect);
		if (alias != null)
		{
			if (context.AliasMap.ContainsKey(alias))
			{
				throw new QueryException(AccessServerMessageId.QueryException_DuplicateResultAliases, alias);
			}
			context.AliasMap.Add(alias, queryObjectOutputDirect);
		}
		else
		{
			context.UnaliasedFieldNameMap.Add(queryObjectOutputDirect.DisplayName, queryObjectOutputDirect);
		}
	}

	private static void AddCalculatedProperty(CompilerContext context, QueryObject queryObject, string expression, string alias)
	{
		QueryObjectOutputBase queryObjectOutputBase = null;
		QueryObjectCalculation queryObjectCalculation = null;
		queryObjectCalculation = new QueryObjectCalculation(alias, expression);
		queryObject.Calculations.Add(queryObjectCalculation);
		queryObjectOutputBase = new QueryObjectOutputCalculated(queryObjectCalculation);
		queryObject.Outputs.Add(queryObjectOutputBase);
		if (context.AliasMap.ContainsKey(queryObjectOutputBase.Alias))
		{
			throw new QueryException(AccessServerMessageId.QueryException_DuplicateResultAliases, queryObjectOutputBase.Alias);
		}
		context.AliasMap.Add(alias, queryObjectOutputBase);
	}
}
