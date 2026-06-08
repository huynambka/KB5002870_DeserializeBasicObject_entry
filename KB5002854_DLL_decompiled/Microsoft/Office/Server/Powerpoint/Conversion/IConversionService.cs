using System;
using System.ServiceModel;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[ServiceContract]
[ServiceKnownType(typeof(FixedFormatSettings))]
[ServiceKnownType(typeof(PictureSettings))]
[ServiceKnownType(typeof(PresentationSettings))]
internal interface IConversionService
{
	[OperationContract(AsyncPattern = true)]
	IAsyncResult BeginConvert(StreamConversionRequest request, AsyncCallback callback, object state);

	StreamConversionResponse EndConvert(IAsyncResult result);
}
