using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.TranslationServices.Messages;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/service")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ITranslationServiceApplication : IConversionServiceApplication
{
	[OperationContract(Action = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfiguration", ReplyAction = "http://schemas.microsoft.com/office/server/translation/2010/11/GetConfigurationResponse")]
	GetConfigurationResponse GetConfiguration(GetConfigurationRequest request);
}
