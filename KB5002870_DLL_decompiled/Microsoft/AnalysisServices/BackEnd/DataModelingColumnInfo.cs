using System;
using System.Data.OleDb;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public class DataModelingColumnInfo
{
	private bool isPrivate;

	private string name;

	private OleDbType dataType;

	private OleDbType suggestedDataType;

	private string seelFormula;

	private int width;

	private bool dataTypeDetectionNeeded;

	private string formatXml;

	public FormatInformation FormatInformation => FormatInformation.ConvertFromXmlString(formatXml);

	public bool IsPrivate
	{
		get
		{
			return isPrivate;
		}
		set
		{
			isPrivate = value;
		}
	}

	public string Name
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

	public OleDbType DataType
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

	public OleDbType SuggestedDataType
	{
		get
		{
			return suggestedDataType;
		}
		set
		{
			suggestedDataType = value;
		}
	}

	public string SEELFormula
	{
		get
		{
			return seelFormula;
		}
		set
		{
			seelFormula = value;
		}
	}

	public int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	public bool DataTypeDetectionNeeded
	{
		get
		{
			return dataTypeDetectionNeeded;
		}
		set
		{
			dataTypeDetectionNeeded = value;
		}
	}

	public string FormatXml
	{
		get
		{
			return formatXml;
		}
		set
		{
			formatXml = value;
		}
	}

	public DataModelingColumnInfo()
	{
		IsPrivate = false;
		Name = string.Empty;
		DataType = OleDbType.Empty;
		SuggestedDataType = OleDbType.Empty;
		SEELFormula = string.Empty;
		Width = -1;
		formatXml = FormatInformation.ConvertToXmlString(FormatInformation.DefaultFormating);
	}

	public DataModelingColumnInfo(IDataModelingColumn original, int width, FormatInformation formatInformation)
	{
		Name = original.Name;
		DataType = original.DataType;
		SuggestedDataType = OleDbType.Empty;
		SEELFormula = string.Empty;
		IsPrivate = original.IsPrivate;
		Width = width;
		formatXml = FormatInformation.ConvertToXmlString(formatInformation);
	}
}
