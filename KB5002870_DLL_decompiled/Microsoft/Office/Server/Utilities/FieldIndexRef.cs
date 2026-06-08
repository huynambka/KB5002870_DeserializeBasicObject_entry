using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal sealed class FieldIndexRef
{
	private const string NoIndexSpecialName = "NoIndex";

	public const string CompoundIndexKeySeparator = "+";

	private static readonly Guid NoIndexSpecialId = new Guid("{82A37200-F0C0-4675-9A54-5C73AE555603}");

	internal static readonly FieldIndexRef NoIndex = new FieldIndexRef(NoIndexSpecialId, "NoIndex", NoIndexSpecialId, (SPFieldType)0, indexedMVLField: false);

	private Guid indexID = Guid.Empty;

	private string fieldName = string.Empty;

	private Guid fieldID = Guid.Empty;

	private SPFieldType fieldType;

	private string fieldNameSecondary = string.Empty;

	private Guid fieldIDSecondary = Guid.Empty;

	private SPFieldType fieldTypeSecondary;

	private bool multiValueLookup;

	public Guid IndexID
	{
		get
		{
			return indexID;
		}
		set
		{
			indexID = value;
		}
	}

	public string FieldName
	{
		get
		{
			return fieldName;
		}
		set
		{
			fieldName = value;
		}
	}

	public Guid FieldID
	{
		get
		{
			return fieldID;
		}
		set
		{
			fieldID = value;
		}
	}

	public SPFieldType FieldType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return fieldType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			fieldType = value;
		}
	}

	public string FieldNameSecondary
	{
		get
		{
			return fieldNameSecondary;
		}
		set
		{
			fieldNameSecondary = value;
		}
	}

	public Guid FieldIDSecondary
	{
		get
		{
			return fieldIDSecondary;
		}
		set
		{
			fieldIDSecondary = value;
		}
	}

	public SPFieldType FieldTypeSecondary
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return fieldTypeSecondary;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			fieldTypeSecondary = value;
		}
	}

	public bool IsCompoundIndex
	{
		get
		{
			if (!string.IsNullOrEmpty(FieldName))
			{
				return !string.IsNullOrEmpty(FieldNameSecondary);
			}
			return false;
		}
	}

	public bool IsNoIndex => NoIndexSpecialId == indexID;

	public bool IsMultiValueLookup => multiValueLookup;

	public string FieldIndexKey
	{
		get
		{
			if (IsCompoundIndex)
			{
				return FieldName + "+" + FieldNameSecondary;
			}
			return FieldName;
		}
	}

	public FieldIndexRef(Guid indexId, string indexFieldName, Guid indexFieldId, SPFieldType indexFieldType, bool indexedMVLField)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		indexID = indexId;
		fieldName = indexFieldName;
		fieldID = indexFieldId;
		fieldType = indexFieldType;
		multiValueLookup = indexedMVLField;
	}

	public FieldIndexRef(Guid indexId, string indexFieldName, Guid indexFieldId, SPFieldType indexFieldType, string compoundIndexSecondaryFieldName, Guid compoundIndexSecondaryFieldId, SPFieldType compoundIndexSecondaryFieldType)
		: this(indexId, indexFieldName, indexFieldId, indexFieldType, indexedMVLField: false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		fieldNameSecondary = compoundIndexSecondaryFieldName;
		fieldIDSecondary = compoundIndexSecondaryFieldId;
		fieldTypeSecondary = compoundIndexSecondaryFieldType;
	}

	public override string ToString()
	{
		if (!IsNoIndex)
		{
			return FieldIndexKey + IndexID.ToString("B");
		}
		return FieldName;
	}

	internal bool SupportsSingleIndexedClause(QueryClause indexedClause, bool forFallback)
	{
		if (IsNoIndex)
		{
			return false;
		}
		if (forFallback)
		{
			if (!IsMultiValueLookup)
			{
				return indexedClause.IsEqualityForIndexing;
			}
			return false;
		}
		if (!indexedClause.IsEquality && !indexedClause.IsIn)
		{
			return indexedClause.IsRange;
		}
		return true;
	}

	internal bool SupportsCompoundIndexedClause(QueryClause indexedClause, bool isSecondaryField, bool forFallback)
	{
		if (IsNoIndex || !IsCompoundIndex || IsMultiValueLookup)
		{
			return false;
		}
		if (forFallback)
		{
			return indexedClause.IsEqualityForIndexing;
		}
		if (isSecondaryField && !forFallback)
		{
			if (!indexedClause.IsEquality && !indexedClause.IsRange)
			{
				return indexedClause.IsEqualityForIndexing;
			}
			return true;
		}
		if (!indexedClause.IsEquality)
		{
			return indexedClause.IsIn;
		}
		return true;
	}

	internal bool SupportsCompoundIndexedClauses(QueryClause primaryClause, QueryClause secondaryClause, bool forFallback)
	{
		if (IsNoIndex || !IsCompoundIndex || primaryClause == null || secondaryClause == null)
		{
			return false;
		}
		bool flag = primaryClause.IsIn && !primaryClause.IsEqualityForIndexing && !secondaryClause.IsEqualityForIndexing;
		if (SupportsCompoundIndexedClause(primaryClause, isSecondaryField: false, forFallback) && SupportsCompoundIndexedClause(secondaryClause, isSecondaryField: true, forFallback))
		{
			return !flag;
		}
		return false;
	}

	internal bool SupportsIndexedClauses(QueryClauseCollection usingIndexedClauses, bool forFallback)
	{
		if (IsNoIndex)
		{
			return false;
		}
		if (IsCompoundIndex && usingIndexedClauses.Count == 2)
		{
			return SupportsCompoundIndexedClauses(usingIndexedClauses[0], usingIndexedClauses[1], forFallback);
		}
		if (usingIndexedClauses.Count == 1)
		{
			return SupportsSingleIndexedClause(usingIndexedClauses[0], forFallback);
		}
		return false;
	}
}
