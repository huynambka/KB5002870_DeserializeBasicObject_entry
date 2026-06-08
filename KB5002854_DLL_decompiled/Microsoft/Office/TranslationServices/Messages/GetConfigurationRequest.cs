using System.ServiceModel;

namespace Microsoft.Office.TranslationServices.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfiguration")]
internal sealed class GetConfigurationRequest
{
	internal const string Name = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfiguration";
}
