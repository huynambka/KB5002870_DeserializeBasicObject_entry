using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

[ServiceContract(Namespace = "http://schemas.microsoft.com/ceres/Parsing/2011/08/agents")]
public interface IParsingManagementAgent
{
	[OperationContract]
	IList<FileFormatInfo> ListSupportedFormats();

	[OperationContract]
	IList<FileFormatInfo> ListFormats();

	[OperationContract]
	FileFormatInfo GetFormat(string formatId);

	[OperationContract]
	void AddFilterBasedFormat(string id, string name, string mime, string extension);

	[OperationContract]
	void RemoveFormat(string formatId);

	[OperationContract]
	void EnableParsing(string formatId, bool enable);

	[OperationContract]
	void SwitchParsing(string formatId, bool enable, bool parseWithIfilter);
}
