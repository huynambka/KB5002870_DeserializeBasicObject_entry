using System;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectSourceField : QueryObjectFieldElement, IEquatable<QueryObjectSourceField>
{
	private QueryObjectSource m_source;

	private SchemaField m_schemaField;

	internal override string QualifiedName => QueryUtilities.QualifyField(m_source.Alias, m_schemaField.DisplayName);

	internal string DisplayName => m_schemaField.DisplayName;

	internal string SPInternalName => m_schemaField.SPInternalName;

	internal SPFieldType Type => m_schemaField.Type;

	internal QueryObjectSource Source => m_source;

	internal string BracketedName => QueryUtilities.QualifyBracketField(m_source.Alias, m_schemaField.DisplayName);

	internal string SupportingField => m_schemaField.IdColumn;

	internal bool NeedsIDFieldOfList
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			if ((int)m_schemaField.Type == 19 && m_schemaField.IdColumn == null)
			{
				if (m_source.Type != QueryObjectSourceType.Entity)
				{
					ULS.SendTraceTag(1667774515u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "QueryObjectSourceField.SupportingField: Expected any attachment field from a sub-query to have a supporting ID column.");
					throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
				}
				return true;
			}
			return false;
		}
	}

	internal SchemaField SchemaField => m_schemaField;

	internal QueryObjectSourceField(SchemaField schemaField, QueryObjectSource source)
	{
		if (schemaField == null)
		{
			throw new ArgumentNullException("schemaField");
		}
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		m_schemaField = schemaField;
		m_source = source;
	}

	public bool Equals(QueryObjectSourceField other)
	{
		if (Source == other.Source)
		{
			return m_schemaField == other.m_schemaField;
		}
		return false;
	}
}
