using System;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal interface IConversionServiceProvider
{
	Uri GetEndpointAddress(string key);

	void ReportFailedEndpointAddress(Uri failedEndpointAddress);

	IConversionService GetService(Uri endpointAddress);
}
