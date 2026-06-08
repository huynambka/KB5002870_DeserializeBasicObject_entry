using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Schema;

internal class LookupParser
{
	private HashSet<FieldInfo> m_lookupSets;

	internal HashSet<FieldInfo> LookupSets => m_lookupSets;

	internal AccessObjectSchemaStore Store { get; private set; }

	public LookupParser(IEnumerable<FieldInfo> fields, AccessObjectSchemaStore objectSchemaStore)
	{
		if (fields == null)
		{
			return;
		}
		Store = objectSchemaStore;
		m_lookupSets = new HashSet<FieldInfo>();
		int depth = 1;
		IEnumerable<FieldInfo> enumerable = fields.Where((FieldInfo field) => field.IsLookupDisplayField);
		foreach (FieldInfo item in enumerable)
		{
			m_lookupSets.Add(item);
		}
		foreach (FieldInfo item2 in enumerable)
		{
			WalkLookups(item2, item2, depth);
		}
	}

	private void WalkLookups(FieldInfo lookup, FieldInfo rootnode, int depth)
	{
		try
		{
			FieldInfo informationForField = FieldInfo.GetInformationForField(lookup.RowSourceDisplayField, Store.GetObjectSchema(lookup.RowSource), Store, null);
			if (informationForField.IsTableQueryLookup && depth < 2)
			{
				string fieldname = informationForField.FieldName + ":" + informationForField.RowSource + ":" + informationForField.RowSourceBoundField + ":" + informationForField.RowSourceDisplayField;
				FieldInfo fieldInfo = LookupSets.FirstOrDefault((FieldInfo field) => field.FieldName == fieldname && field.CurrentTableName == lookup.RowSource);
				if (fieldInfo == null)
				{
					fieldInfo = FieldInfo.GetInformationForField(fieldname, Store.GetObjectSchema(lookup.RowSource), Store, lookup.JoinedTableIdentifier);
					LookupSets.Add(fieldInfo);
				}
				if (fieldInfo.IsLookupDisplayField)
				{
					WalkLookups(fieldInfo, rootnode, depth + 1);
				}
			}
			else
			{
				rootnode.TerminalNodeObject = lookup;
				rootnode.Format = informationForField.Format;
				rootnode.CurrencySymbol = informationForField.CurrencySymbol;
				rootnode.DecimalPlaces = informationForField.DecimalPlaces;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(3006878u, ULSCat.msoulscat_ACCSRV_Design, ex);
			throw;
		}
	}
}
