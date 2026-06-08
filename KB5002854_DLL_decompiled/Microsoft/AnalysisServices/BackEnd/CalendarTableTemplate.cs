using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.AnalysisServices.BackEnd;

[DataContract]
public sealed class CalendarTableTemplate
{
	[DataContract]
	public class Column
	{
		[DataMember]
		public string Name { get; set; }

		[DataMember]
		public string DAXFormula { get; set; }

		[DataMember]
		public string SortByColumn { get; set; }

		[DataMember]
		public BasicDataType DataType { get; set; }

		[DataMember]
		public Format Format { get; set; }

		[DataMember]
		public bool Hidden { get; set; }
	}

	[DataContract]
	public class Measure
	{
		[DataMember]
		public string Name { get; set; }

		[DataMember]
		public string DAXFormula { get; set; }

		[DataMember]
		public string Description { get; set; }
	}

	[DataContract]
	public class Hierarchy
	{
		[DataMember]
		public string Name { get; private set; }

		[DataMember]
		public IList<HierarchyLevel> Levels { get; private set; }

		public Hierarchy(string name)
		{
			Name = name;
			Levels = new List<HierarchyLevel>();
		}
	}

	[DataContract]
	public class HierarchyLevel
	{
		[DataMember]
		public string Name { get; private set; }

		[DataMember]
		public string ColumnName { get; private set; }

		internal HierarchyLevel(Column column)
		{
			Name = column.Name;
			ColumnName = column.Name;
		}

		internal HierarchyLevel(string name, string columnName)
		{
			Name = name;
			ColumnName = columnName;
		}
	}

	public static readonly CalendarTableTemplate DefaultTemplate;

	public static string DateColumnNameToken;

	[DataMember]
	private List<Measure> measures;

	[DataMember]
	private List<Column> columns;

	[DataMember]
	private List<Hierarchy> hierarchies;

	[DataMember]
	public string TableName { get; set; }

	public IList<Measure> Measures => measures;

	public IList<Column> Columns => columns;

	public IList<Hierarchy> Hierarchies => hierarchies;

	static CalendarTableTemplate()
	{
		DateColumnNameToken = "DateColumn";
		DefaultTemplate = new CalendarTableTemplate();
		FillDefaultTemplate();
	}

	public CalendarTableTemplate()
	{
		measures = new List<Measure>();
		columns = new List<Column>();
		hierarchies = new List<Hierarchy>();
	}

	private static CalendarTableTemplate FillDefaultTemplate()
	{
		DefaultTemplate.TableName = StorageSR.DefaultCalendarTableName;
		Column column = new Column();
		column.Name = DateColumnNameToken;
		column.DAXFormula = string.Empty;
		column.SortByColumn = string.Empty;
		column.DataType = BasicDataType.DateTime;
		column.Format = Format.DateTimeShortDatePattern;
		column.Hidden = false;
		Column column2 = column;
		Column column3 = new Column();
		column3.Name = StorageSR.YearColName;
		column3.DAXFormula = string.Format(CultureInfo.InvariantCulture, "YEAR([{0}])", DateColumnNameToken);
		column3.SortByColumn = string.Empty;
		column3.DataType = BasicDataType.Auto;
		column3.Format = Format.General;
		column3.Hidden = false;
		Column column4 = column3;
		Column column5 = new Column();
		column5.Name = StorageSR.MonthNumberColumnName;
		column5.DAXFormula = string.Format(CultureInfo.InvariantCulture, "MONTH([{0}])", DateColumnNameToken);
		column5.SortByColumn = string.Empty;
		column5.DataType = BasicDataType.Auto;
		column5.Format = Format.General;
		column5.Hidden = false;
		Column column6 = column5;
		Column column7 = new Column();
		column7.Name = StorageSR.MonthColumnName;
		column7.DAXFormula = string.Format(CultureInfo.InvariantCulture, "FORMAT([{0}],\"MMMM\")", DateColumnNameToken);
		column7.SortByColumn = column6.Name;
		column7.DataType = BasicDataType.Auto;
		column7.Format = Format.Text;
		column7.Hidden = false;
		Column column8 = column7;
		Column column9 = new Column();
		column9.Name = StorageSR.MMM_YYYYColName;
		column9.DAXFormula = $"FORMAT([{DateColumnNameToken}],\"MMM-YYYY\")";
		column9.SortByColumn = string.Empty;
		column9.DataType = BasicDataType.Auto;
		column9.Format = Format.Text;
		column9.Hidden = false;
		Column item = column9;
		Column column10 = new Column();
		column10.Name = StorageSR.DayOfWeekNumberColumnName;
		column10.DAXFormula = string.Format(CultureInfo.InvariantCulture, "WEEKDAY([{0}])", DateColumnNameToken);
		column10.SortByColumn = string.Empty;
		column10.DataType = BasicDataType.Auto;
		column10.Format = Format.Text;
		column10.Hidden = false;
		Column column11 = column10;
		Column column12 = new Column();
		column12.Name = StorageSR.DayOfWeekColumnName;
		column12.DAXFormula = string.Format(CultureInfo.InvariantCulture, "FORMAT([{0}],\"DDDD\")", DateColumnNameToken);
		column12.SortByColumn = column11.Name;
		column12.DataType = BasicDataType.Auto;
		column12.Format = Format.Text;
		column12.Hidden = false;
		Column item2 = column12;
		DefaultTemplate.columns.Add(column4);
		DefaultTemplate.columns.Add(column6);
		DefaultTemplate.columns.Add(column8);
		DefaultTemplate.columns.Add(item);
		DefaultTemplate.columns.Add(column11);
		DefaultTemplate.columns.Add(item2);
		DefaultTemplate.hierarchies.Add(CreateDefaultHierarchy(StorageSR.DateHierarchyName, new Column[3] { column4, column8, column2 }));
		return DefaultTemplate;
	}

	private static Hierarchy CreateDefaultHierarchy(string name, IEnumerable<Column> levels)
	{
		Hierarchy hierarchy = new Hierarchy(name);
		foreach (Column level in levels)
		{
			hierarchy.Levels.Add(new HierarchyLevel(level));
		}
		return hierarchy;
	}

	public string Serialize()
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(CalendarTableTemplate));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, this);
		memoryStream.Position = 0L;
		StreamReader streamReader = new StreamReader(memoryStream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	public static CalendarTableTemplate DeSerialize(string templateStr)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(CalendarTableTemplate));
		try
		{
			using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(templateStr));
			XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(stream, XmlDictionaryReaderQuotas.Max);
			return dataContractSerializer.ReadObject(reader, verifyObjectName: true) as CalendarTableTemplate;
		}
		catch (XmlException)
		{
			return null;
		}
	}
}
