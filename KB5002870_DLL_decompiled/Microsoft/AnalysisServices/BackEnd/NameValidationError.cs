using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum NameValidationError
{
	None,
	EmptyName,
	InvalidCharacter,
	DuplicatedName,
	ReservedPrefix,
	NameTooLong
}
