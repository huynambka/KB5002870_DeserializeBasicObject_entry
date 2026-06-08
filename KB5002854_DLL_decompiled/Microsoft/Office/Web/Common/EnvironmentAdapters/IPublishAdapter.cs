using System;
using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IPublishAdapter
{
	IAsyncResult BeginWritePublishPackage(BaseDocument doc, string manifestMetadata, PublishFormat format, int version, Stream inputStream, AsyncCallback callback, object state);

	void EndWritePublishPackage(IAsyncResult asyncResult);

	void ReportPublishFailed(BaseDocument doc, PublishFormat format, int version);
}
