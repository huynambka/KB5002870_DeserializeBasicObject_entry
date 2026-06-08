using System;
using System.ServiceModel;
using Microsoft.Office.Web.Conversion.ViewerInterface.TranslationFaults;

namespace Microsoft.Office.Web.Common.RequestPipe;

[ServiceContract]
public interface ITranslationService
{
	int MaxSegmentLength { get; }

	[FaultContract(typeof(LanguageNotSupportedFault))]
	[FaultContract(typeof(SegmentTooLongFault))]
	[FaultContract(typeof(ServiceUnavailableFault))]
	[FaultContract(typeof(UntranslatableTextFault))]
	[OperationContract(AsyncPattern = true)]
	IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object state);

	string EndTranslate(IAsyncResult asyncResult);
}
