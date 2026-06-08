using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public enum DataSourceType
{
	SqlServer,
	SqlAzure,
	AnalysisServices,
	DataFeed,
	DallasFeed,
	Report,
	Oracle,
	Access,
	Teradata,
	Informix,
	DB2,
	Sybase,
	Text,
	Excel,
	Madison,
	Unspecified,
	DataMarketWebFeed
}
