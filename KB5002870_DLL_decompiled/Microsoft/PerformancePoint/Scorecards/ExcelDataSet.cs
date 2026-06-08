using System;
using System.Data;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ExcelDataSet
{
	private bool useFirstRowHeaders = true;

	private DataTable dataTable;

	private string compressedDataTable;

	private string excelFileBlob;

	private DataTableMapping tableMapping;

	private static readonly Type[] ExpectedSerializationTypes = new Type[2]
	{
		typeof(DataTable),
		typeof(Version)
	};

	[XmlAttribute]
	public bool UseFirstRowHeaders
	{
		get
		{
			return useFirstRowHeaders;
		}
		set
		{
			useFirstRowHeaders = value;
		}
	}

	[XmlIgnore]
	public DataTable DataTable
	{
		get
		{
			if (dataTable == null && compressedDataTable != null)
			{
				dataTable = Helper.GetObjectFromCompressedBase64String(compressedDataTable, ExpectedSerializationTypes) as DataTable;
				if (dataTable == null)
				{
					compressedDataTable = null;
				}
			}
			return dataTable;
		}
		set
		{
			dataTable = value;
			compressedDataTable = null;
		}
	}

	[XmlElement]
	public string CompressedDataTable
	{
		get
		{
			if (compressedDataTable == null && dataTable != null)
			{
				compressedDataTable = Helper.GetCompressedBase64StringFromObject(dataTable);
			}
			return compressedDataTable;
		}
		set
		{
			compressedDataTable = value;
			dataTable = null;
		}
	}

	[XmlElement]
	public string ExcelFileBlob
	{
		get
		{
			return excelFileBlob;
		}
		set
		{
			excelFileBlob = value;
		}
	}

	[XmlElement]
	public DataTableMapping TableMapping
	{
		get
		{
			return tableMapping;
		}
		set
		{
			tableMapping = value;
		}
	}
}
