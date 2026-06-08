using System.ServiceModel;

namespace Microsoft.Office.TranslationServices.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse")]
internal sealed class GetConfigurationResponse
{
	internal const string Name = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse";

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse")]
	public string[] Languages { get; set; }

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse")]
	public string[] Extensions { get; set; }

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse")]
	public int MaxBinaryFileSize { get; set; }

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse")]
	public int MaxTextFileSize { get; set; }
}
