using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Compiler;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectReferenceResolver : QueryReferenceResolver
{
	private class FieldLookup
	{
		public string ResolvedSourceName;

		public IDictionary<string, string> FieldNames;
	}

	private IDictionary<string, FieldLookup> m_fieldsBySourceName;

	private IDictionary<string, string> m_parameterNames;

	private IDictionary<string, string> m_aliasedFields;

	public QueryObjectReferenceResolver(QueryObject queryObject, CompilerContext context)
	{
		m_fieldsBySourceName = queryObject.Sources.Cast<QueryObjectSource>().ToDictionary((QueryObjectSource source) => source.Alias, (QueryObjectSource source) => CreateFieldLookupFromMetaData(context, source.Name, source.Alias), QueryReferenceComparer.Default);
		m_parameterNames = queryObject.Parameters.Cast<QueryObjectParameter>().ToDictionary((QueryObjectParameter param) => param.Name, (QueryObjectParameter param) => param.Name, QueryReferenceComparer.Default);
		m_aliasedFields = (from QueryObjectOutputBase output in queryObject.Outputs
			where output.Alias != null
			select output).ToDictionary((QueryObjectOutputBase output) => output.Alias, (QueryObjectOutputBase output) => GetSourceNameFromOutput(output), QueryReferenceComparer.Default);
	}

	protected override string ResolveCore(string fieldName)
	{
		string value = null;
		if (m_parameterNames.TryGetValue(fieldName, out value))
		{
			return value;
		}
		if (m_aliasedFields.TryGetValue(fieldName, out value))
		{
			return value;
		}
		if (QueryUtilities.ParseField(fieldName, out var sourceName, out var fieldName2) && m_fieldsBySourceName.TryGetValue(sourceName, out var value2) && value2.FieldNames.TryGetValue(fieldName2, out value))
		{
			return QueryUtilities.QualifyField(value2.ResolvedSourceName, value);
		}
		string text = null;
		foreach (FieldLookup value3 in m_fieldsBySourceName.Values)
		{
			if (value3.FieldNames.TryGetValue(fieldName, out value))
			{
				if (text != null)
				{
					throw new QueryException(AccessServerMessageId.QueryException_AmbiguousReferenceInExpression);
				}
				text = QueryUtilities.QualifyField(value3.ResolvedSourceName, value);
			}
		}
		if (text == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidReferenceInExpression, fieldName);
		}
		return text;
	}

	private static FieldLookup CreateFieldLookupFromMetaData(CompilerContext context, string sourceName, string sourceAlias)
	{
		SchemaFields fields = context.MetaDataCache[sourceName].Fields;
		IDictionary<string, string> dictionary = fields.ToDictionary((SchemaField field) => field.DisplayName, (SchemaField field) => field.DisplayName, QueryReferenceComparer.Default);
		foreach (SchemaField item in fields)
		{
			if (!item.HasBeenAliased)
			{
				string key = item.ListName + "." + item.DisplayName;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, item.DisplayName);
				}
			}
		}
		FieldLookup fieldLookup = new FieldLookup();
		fieldLookup.ResolvedSourceName = sourceAlias;
		fieldLookup.FieldNames = dictionary;
		return fieldLookup;
	}

	private static string GetSourceNameFromOutput(QueryObjectOutputBase output)
	{
		if (output is QueryObjectOutputDirect queryObjectOutputDirect)
		{
			return queryObjectOutputDirect.SourceField.QualifiedName;
		}
		return output.Alias;
	}
}
