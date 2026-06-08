namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataColumn
{
	private string columnNameID;

	private string name;

	private string label;

	private string originalLabel;

	private int languageID;

	private byte calendarID;

	private DataItemType dataType;

	private Unit unit;

	private string unitString;

	private int currency = -100;

	private bool mapped = true;

	private bool hyperlink;

	internal string NameID
	{
		get
		{
			return columnNameID;
		}
		set
		{
			columnNameID = value;
		}
	}

	internal string OriginalLabel
	{
		get
		{
			return originalLabel;
		}
		set
		{
			originalLabel = value;
		}
	}

	internal string RowName
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	internal Unit Unit
	{
		get
		{
			return unit;
		}
		set
		{
			unit = value;
		}
	}

	internal DataItemType DataType
	{
		get
		{
			return dataType;
		}
		set
		{
			dataType = value;
		}
	}

	internal byte Calendar
	{
		get
		{
			return calendarID;
		}
		set
		{
			calendarID = value;
		}
	}

	internal int LanguageID
	{
		get
		{
			return languageID;
		}
		set
		{
			languageID = value;
		}
	}

	internal int Currency
	{
		get
		{
			return currency;
		}
		set
		{
			currency = value;
		}
	}

	internal string Label
	{
		get
		{
			if (string.IsNullOrEmpty(label))
			{
				return originalLabel;
			}
			return label;
		}
		set
		{
			label = value;
		}
	}

	internal bool MappedToDataRow
	{
		get
		{
			return mapped;
		}
		set
		{
			mapped = value;
		}
	}

	internal bool MappedToHyperlink
	{
		get
		{
			return hyperlink;
		}
		set
		{
			hyperlink = value;
		}
	}

	internal string UnitString
	{
		get
		{
			return unitString;
		}
		set
		{
			unitString = value;
		}
	}

	internal DataColumn(string columnIdentfier)
	{
		columnNameID = columnIdentfier;
		unit.UnitCode = UnitCode.Inval;
		unit.Dimension = 1;
	}

	internal void SetUnit(UnitCode unitCode, sbyte dimension)
	{
		unit.UnitCode = unitCode;
		unit.Dimension = dimension;
	}
}
