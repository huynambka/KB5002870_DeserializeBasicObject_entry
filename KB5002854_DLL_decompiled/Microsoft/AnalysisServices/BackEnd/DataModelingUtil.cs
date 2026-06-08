using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class DataModelingUtil
{
	internal static void SetOneToOneWithKey(DataModelingColumn column, DataModelingTable table)
	{
		if (!table.Sandbox.IsTabularMetadata)
		{
			SetOneToOneWithKey((DataModelingColumnAmo)column, (DataModelingTableAmo)table);
		}
	}

	private static void SetOneToOneWithKey(DataModelingColumnAmo column, DataModelingTableAmo table)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		DimensionAttribute attribute = ((DataModelingColumnAmo)table.RowNumberColumn).Attribute;
		if (column.Id == ((NamedComponent)attribute).ID)
		{
			return;
		}
		DimensionAttribute attribute2 = column.Attribute;
		if (attribute2 != null && attribute2.AttributeRelationships.Contains(table.RowNumberColumn.Id))
		{
			return;
		}
		if (attribute.AttributeRelationships.Contains(column.Id))
		{
			AttributeRelationship val = attribute.AttributeRelationships[column.Id];
			if ((int)val.Cardinality == 1)
			{
				return;
			}
			val.Cardinality = (Cardinality)1;
		}
		else
		{
			AttributeRelationship val2 = attribute.AttributeRelationships.Add(column.Id);
			val2.Cardinality = (Cardinality)1;
		}
		column.Attribute.KeyColumns[0].NullProcessing = (NullProcessing)1;
		table.SandboxImpl.UpdateServerObject((MajorObject)(object)table.Dimension, (UpdateOptions)1);
		table.SandboxImpl.UpdateServerObject((MajorObject)(object)table.SandboxImpl.Cube, (UpdateOptions)1);
	}

	internal static void CreateRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn, bool isActive)
	{
		Relationship relationship = new Relationship(fromColumn, toColumn);
		relationship.Active = isActive;
		fromColumn.Table.Sandbox.Relationships.Writer.CreateRelationship(relationship);
	}

	internal static string QuoteName(string name)
	{
		return "[" + name.Replace("]", "]]") + "]";
	}

	private static string QuoteNameWithSingleQuote(string name)
	{
		return "'" + name.Replace("'", "''") + "'";
	}

	internal static string GetLevelUniqueName(string tableName, string columnName)
	{
		return string.Format("[{0}].[{1}].[{1}]", tableName, columnName.Replace("]", "]]"));
	}

	internal static bool IsIntegerType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsStringType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.BSTR:
		case OleDbType.Char:
		case OleDbType.WChar:
		case OleDbType.VarChar:
		case OleDbType.LongVarChar:
		case OleDbType.VarWChar:
		case OleDbType.LongVarWChar:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsDateType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.Date:
		case OleDbType.Filetime:
		case OleDbType.DBDate:
		case OleDbType.DBTimeStamp:
			return true;
		default:
			return false;
		}
	}

	internal static DataTypeClass ClassifyDataType(OleDbType oleDbType)
	{
		if (oleDbType == OleDbType.Boolean)
		{
			return DataTypeClass.Boolean;
		}
		if (IsIntegerType(oleDbType))
		{
			return DataTypeClass.Integer;
		}
		if (IsStringType(oleDbType))
		{
			return DataTypeClass.String;
		}
		if (IsDateType(oleDbType))
		{
			return DataTypeClass.DateTime;
		}
		return DataTypeClass.Other;
	}

	internal static Relationship[] GetDeclaredRelationships(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (sandbox.IsTabularMetadata)
		{
			return sandbox.Relationships.RelationshipCollection.ToArray();
		}
		return GetDeclaredRelationshipsAmo(sandbox);
	}

	internal static Relationship[] GetDeclaredRelationshipsAmo(DataModelingSandbox sandbox)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I4
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		TabularNotImplementedException.ThrowIfTabular(sandbox, "Not implemented: GetDeclaredRelationships");
		List<Relationship> list = new List<Relationship>();
		foreach (DataModelingTableAmo table in sandbox.Tables)
		{
			if (table == null || table.Columns == null || table.MeasureGroup == null || table.MeasureGroup.Dimensions == null)
			{
				continue;
			}
			MeasureGroup measureGroup = table.MeasureGroup;
			for (int i = 0; i < ((ModelComponentCollection)measureGroup.Dimensions).Count; i++)
			{
				MeasureGroupDimension obj = measureGroup.Dimensions[i];
				ReferenceMeasureGroupDimension val = (ReferenceMeasureGroupDimension)(object)((obj is ReferenceMeasureGroupDimension) ? obj : null);
				if (val == null || val.IntermediateGranularityAttribute == null || ((RegularMeasureGroupDimension)val).Attributes == null || ((MeasureGroupDimension)val).CubeDimension == null)
				{
					continue;
				}
				CubeAttribute intermediateGranularityAttribute = val.IntermediateGranularityAttribute;
				if (intermediateGranularityAttribute == null || intermediateGranularityAttribute.Attribute == null)
				{
					continue;
				}
				string name = ((NamedComponent)intermediateGranularityAttribute.Attribute).Name;
				if (string.IsNullOrEmpty(name))
				{
					continue;
				}
				CubeDimension cubeDimension = ((MeasureGroupDimension)val).CubeDimension;
				if (cubeDimension == null)
				{
					continue;
				}
				string name2 = ((NamedComponent)cubeDimension).Name;
				if (string.IsNullOrEmpty(name2))
				{
					continue;
				}
				DataModelingTable dataModelingTable = sandbox.Tables[name2];
				if (dataModelingTable == null)
				{
					continue;
				}
				DataModelingColumn dataModelingColumn = table.Columns[name];
				if (dataModelingColumn == null)
				{
					continue;
				}
				DataModelingColumn dataModelingColumn2 = null;
				foreach (MeasureGroupAttribute item in (ModelComponentCollection)((RegularMeasureGroupDimension)val).Attributes)
				{
					MeasureGroupAttribute val2 = item;
					if (val2 != null && (int)val2.Type == 1)
					{
						DimensionAttribute attribute = val2.Attribute;
						if (attribute != null && !string.IsNullOrEmpty(((NamedComponent)attribute).Name))
						{
							dataModelingColumn2 = dataModelingTable.Columns[((NamedComponent)attribute).Name];
						}
						break;
					}
				}
				if (dataModelingColumn2 != null)
				{
					list.Add(new Relationship(dataModelingColumn, dataModelingColumn2));
				}
			}
		}
		return list.ToArray();
	}

	internal static object GetMinValue(DataModelingColumn column)
	{
		if (column == null)
		{
			return null;
		}
		DataModelingTable table = column.Table;
		if (table == null)
		{
			return null;
		}
		DataModelingSandbox sandbox = table.Sandbox;
		if (sandbox == null)
		{
			return null;
		}
		string name = column.Name;
		string name2 = table.Name;
		string modelName = sandbox.ModelName;
		if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(name2) || string.IsNullOrEmpty(modelName))
		{
			return null;
		}
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\n                                    with measure {0}[{1}] = min ({2})\r\n                                    select [{1}] on 0\r\n                                    from {3}", QuoteNameWithSingleQuote(name2), GetTempColumnName(table), QuoteName(name), QuoteName(modelName));
		using (new GeminiAdomdCommand())
		{
			object result = null;
			try
			{
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
				try
				{
					if (val.Read() && val.FieldCount > 0 && !val.IsDBNull(0))
					{
						result = val[0];
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (AdomdConnectionException)
			{
				return null;
			}
			return result;
		}
	}

	internal static AdomdDataReader GetTableDataReader(DataModelingTable table)
	{
		DataModelingSandbox sandbox = table.Sandbox;
		string commandText = string.Format(CultureInfo.InvariantCulture, "Evaluate {0}", QuoteNameWithSingleQuote(table.Name));
		using (new GeminiAdomdCommand())
		{
			return sandbox.AdomdConnectionManager.ExecuteReader(commandText);
		}
	}

	private static string GetTempColumnName(DataModelingTable table)
	{
		int count = table.Columns.Count;
		string text = "X";
		if (!table.Columns.ContainsName(text))
		{
			return text;
		}
		for (int i = 0; i <= count; i++)
		{
			string text2 = text + i.ToString(CultureInfo.InvariantCulture);
			if (!table.Columns.ContainsName(text2))
			{
				return text2;
			}
		}
		return text + Guid.NewGuid().ToString("N");
	}
}
