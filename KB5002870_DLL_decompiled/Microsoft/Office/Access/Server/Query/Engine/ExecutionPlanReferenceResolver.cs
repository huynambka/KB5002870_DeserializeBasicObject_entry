using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class ExecutionPlanReferenceResolver : QueryReferenceResolver
{
	private string m_queryName;

	private IDictionary<string, string> m_fieldNames;

	private IDictionary<string, string> m_parameterNames;

	public ExecutionPlanReferenceResolver(ExecutionPlan plan)
	{
		m_queryName = plan.Name;
		m_fieldNames = plan.SchemaFields.ToDictionary((SchemaField field) => field.DisplayName, (SchemaField field) => field.DisplayName, QueryReferenceComparer.Default);
		foreach (SchemaField schemaField in plan.SchemaFields)
		{
			if (!schemaField.HasBeenAliased)
			{
				string key = schemaField.ListName + "." + schemaField.DisplayName;
				if (!m_fieldNames.ContainsKey(key))
				{
					m_fieldNames.Add(key, schemaField.DisplayName);
				}
			}
		}
		m_parameterNames = plan.ExpectedParameters.ToDictionary((QueryObjectParameter param) => param.Name, (QueryObjectParameter param) => param.Name, QueryReferenceComparer.Default);
	}

	public string ResolveSimpleFieldReference(string fieldName)
	{
		string key = QueryReferenceResolver.CanonicalizeName(fieldName);
		if (m_fieldNames.TryGetValue(key, out var value))
		{
			return value;
		}
		throw new QueryException(AccessServerMessageId.QueryException_RequiredFieldNotSupplied);
	}

	protected override string ResolveCore(string fieldName)
	{
		if (m_parameterNames.TryGetValue(fieldName, out var value))
		{
			return value;
		}
		if (m_fieldNames.TryGetValue(fieldName, out value))
		{
			return value;
		}
		if (m_queryName != null && QueryUtilities.ParseField(fieldName, out var sourceName, out var fieldName2) && QueryReferenceComparer.Default.Equals(m_queryName, sourceName) && m_fieldNames.TryGetValue(fieldName2, out value))
		{
			return value;
		}
		throw new QueryException(AccessServerMessageId.QueryException_InvalidReferenceInExpression_OutsideOfQuery, fieldName);
	}
}
