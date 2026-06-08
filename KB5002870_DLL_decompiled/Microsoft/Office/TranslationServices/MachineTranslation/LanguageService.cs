using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://api.microsofttranslator.com/V2", ConfigurationName = "LanguageService")]
internal interface LanguageService
{
	[OperationContract(Action = "http://api.microsofttranslator.com/V2/LanguageService/GetLanguagesForTranslate", ReplyAction = "http://api.microsofttranslator.com/V2/LanguageService/GetLanguagesForTranslateResponse")]
	string[] GetLanguagesForTranslate(string appId);

	[OperationContract(AsyncPattern = true, Action = "http://api.microsofttranslator.com/V2/LanguageService/Translate", ReplyAction = "http://api.microsofttranslator.com/V2/LanguageService/TranslateResponse")]
	IAsyncResult BeginTranslate(string appId, string text, string from, string to, string category, AsyncCallback callback, object asyncState);

	string EndTranslate(IAsyncResult result);
}
