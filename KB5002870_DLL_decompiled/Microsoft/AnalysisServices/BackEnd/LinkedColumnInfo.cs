using System;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class LinkedColumnInfo
{
	public string ExcelColumnName { get; set; }

	public string GeminiColumnId { get; set; }
}
