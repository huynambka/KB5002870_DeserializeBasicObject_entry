using System.Collections.Generic;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd.DataModel;

internal class XlTableUtilityAmo : XlTableUtility
{
	protected override void OnBeginChangingColumns(DataModelingTable table, bool needColumnTypeChange)
	{
		if (needColumnTypeChange)
		{
			DoAttributeIdHack((DataModelingTableAmo)table);
		}
	}

	protected override void ReorderColumns(DataModelingTable table, string[] columnNames, Dictionary<string, DataModelingColumn> colMap, out bool reorderedColumns)
	{
		reorderedColumns = false;
		int num = 0;
		int i = 0;
		Dimension dimension = ((DataModelingTableAmo)table).Dimension;
		while (num < columnNames.Length)
		{
			DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)colMap[columnNames[num]];
			for (; i < ((ModelComponentCollection)dimension.Attributes).Count && PushedDataTableImplAmo.IsSpecialColumn(dimension.Attributes[i]); i++)
			{
			}
			if (dataModelingColumnAmo.Attribute != dimension.Attributes[i])
			{
				dimension.Attributes.Move(dataModelingColumnAmo.Attribute, i);
				reorderedColumns = true;
			}
			num++;
			i++;
		}
	}

	protected override DataModelingColumn CreateColumn(DataModelingTable baseTable, int columnIndex, string name, OleDbType type)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)baseTable;
		Dimension dimension = dataModelingTableAmo.Dimension;
		DimensionAttribute val = PushedDataTableImplAmo.CreateDimensionAttribute(name, type, ref columnIndex, dimension, dataModelingTableAmo.Sandbox);
		dimension.Attributes.Insert(columnIndex, val);
		AttributeRelationshipCollection attributeRelationships = dimension.KeyAttribute.AttributeRelationships;
		AttributeRelationship val2 = new AttributeRelationship(((NamedComponent)val).ID);
		val2.Name = attributeRelationships.GetNewName(((NamedComponent)val).Name);
		val2.OverrideBehavior = (OverrideBehavior)0;
		attributeRelationships.Add(val2);
		DataModelingColumn dataModelingColumn = DataModelingColumnCollectionAmo.CreateColumn(val, dataModelingTableAmo);
		dataModelingTableAmo.Columns.Add(dataModelingColumn);
		return dataModelingColumn;
	}

	private static void DoAttributeIdHack(DataModelingTableAmo table)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		Dimension dimension = table.Dimension;
		DataModelingSandboxAmo sandboxImpl = table.SandboxImpl;
		CubeDimension cubeDimension = table.CubeDimension;
		MeasureGroup val = sandboxImpl.Cube.MeasureGroups[((NamedComponent)cubeDimension).ID];
		MeasureGroupDimension val2 = val.Dimensions[((NamedComponent)dimension).ID];
		DegenerateMeasureGroupDimension val3 = (DegenerateMeasureGroupDimension)val2;
		DimensionAttribute attribute = ((DataModelingColumnAmo)table.RowNumberColumn).Attribute;
		DimensionAttribute val4 = PushedDataTableImplAmo.AddRowNumberAttribute(dimension);
		AttributeRelationshipCollection attributeRelationships = val4.AttributeRelationships;
		foreach (DimensionAttribute item in (ModelComponentCollection)dimension.Attributes)
		{
			DimensionAttribute val5 = item;
			if (((NamedComponent)val5).ID != ((NamedComponent)val4).ID && ((NamedComponent)val5).ID != ((NamedComponent)attribute).ID && attribute.AttributeRelationships.Contains(((NamedComponent)val5).ID))
			{
				attributeRelationships.Add(attribute.AttributeRelationships[((NamedComponent)val5).ID].Clone());
			}
		}
		MeasureGroupAttribute val6 = ((RegularMeasureGroupDimension)val3).Attributes[((NamedComponent)attribute).ID];
		table.Columns.RemoveColumnUnsafe(table.Columns[((NamedComponent)attribute).Name]);
		dimension.Attributes.Remove(attribute);
		table.CubeDimension.Attributes.Remove(((NamedComponent)attribute).ID);
		((NamedComponent)val4).Name = ((NamedComponent)attribute).Name;
		MeasureGroupAttribute val7 = val6.Clone();
		val7.AttributeID = ((NamedComponent)val4).ID;
		((RegularMeasureGroupDimension)val3).Attributes.Add(val7);
		table.Columns.Add(DataModelingColumnCollectionAmo.CreateColumn(val4, table));
	}
}
