using System;
using System.CodeDom.Compiler;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
internal class LanguageServiceClient : ClientBase<LanguageService>, LanguageService
{
	public LanguageServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public LanguageServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public virtual string[] GetLanguagesForTranslate(string appId)
	{
		return base.Channel.GetLanguagesForTranslate(appId);
	}

	public virtual IAsyncResult BeginTranslate(string appId, string text, string from, string to, string category, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginTranslate(appId, text, from, to, category, callback, asyncState);
	}

	public virtual string EndTranslate(IAsyncResult result)
	{
		return base.Channel.EndTranslate(result);
	}
}
