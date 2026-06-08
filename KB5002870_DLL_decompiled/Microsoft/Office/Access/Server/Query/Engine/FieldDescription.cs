using System;
using System.Diagnostics;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal struct FieldDescription
{
	public string Name;

	public Type Type;

	public bool IsKey;

	public bool IsUpdatable;

	public bool IsMultiValuedString;

	public bool IsRequired;

	public bool IsHidden;

	public string OriginatingEntityName;

	public bool HasBeenAliased;

	private SchemaField m_originalSchemaField;

	public bool IsUrl => (int)m_originalSchemaField.Type == 11;

	public SchemaField SchemaField
	{
		set
		{
			m_originalSchemaField = value;
		}
	}

	public SchemaField CreateUpdatedSchemaField()
	{
		SchemaField schemaField = CloneOrignalSchemaField();
		schemaField.DisplayName = Name;
		schemaField.IsKey = IsKey;
		schemaField.Updatable = IsUpdatable;
		schemaField.Hidden = IsHidden;
		schemaField.ListName = OriginatingEntityName;
		schemaField.Required = IsRequired;
		schemaField.HasBeenAliased = HasBeenAliased;
		return schemaField;
	}

	public SchemaField CloneOrignalSchemaField()
	{
		return m_originalSchemaField.Copy();
	}

	public SchemaField PeekOriginalSchemaField()
	{
		return m_originalSchemaField;
	}

	[Conditional("DEBUG")]
	public void AssertEqual(FieldDescription cachedField, int fieldIndex)
	{
		Name.Equals(cachedField.Name, StringComparison.Ordinal);
	}
}
