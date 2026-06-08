using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class DataItemInfo : IItemInfo
{
	public string Label { get; set; }

	public string Value { get; set; }

	public string Format { get; set; }

	public string FormattedValue { get; set; }

	public int Index { get; set; }

	public string SortKey { get; set; }

	public static DataItemInfo FromDataItem(DataItem dataItem, int index, Shape shape)
	{
		if (dataItem.Invisible)
		{
			return null;
		}
		DataItemInfo dataItemInfo = new DataItemInfo();
		string label = dataItem.Label;
		dataItemInfo.Label = (string.IsNullOrEmpty(label) ? dataItem.Name : label);
		dataItemInfo.FormattedValue = FormatDataItemValue(dataItem, index, shape);
		object value = dataItem.Value;
		dataItemInfo.Value = ((value == null) ? null : dataItem.Value.ToString());
		dataItemInfo.Format = dataItem.Format;
		dataItemInfo.Index = index;
		dataItemInfo.SortKey = dataItem.SortKey;
		return dataItemInfo;
	}

	private static string FormatDataItemValue(DataItem dataItem, int index, Shape shape)
	{
		if (dataItem.Value != null)
		{
			FormulaBase formulaBase = shape.RetrieveFormula(new PositionTreePath(Shape.DataProperty.Position, DataItemList.DataItemProperty.CreatePosition(index), DataItem.ValueProperty.Position));
			if (formulaBase != null)
			{
				DataFormatter dataFormatter = new DataFormatter(new EntryContext(shape));
				return dataFormatter.FormatShapeData(dataItem);
			}
		}
		return null;
	}
}
