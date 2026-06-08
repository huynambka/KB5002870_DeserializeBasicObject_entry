using System;
using System.IO;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class PublishAdapterBase : IPublishAdapter
{
	public virtual IAsyncResult BeginWritePublishPackage(BaseDocument doc, string manifestMetadata, PublishFormat format, int version, Stream inputStream, AsyncCallback callback, object state)
	{
		throw new NotImplementedException();
	}

	public virtual void EndWritePublishPackage(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public virtual void ReportPublishFailed(BaseDocument doc, PublishFormat format, int version)
	{
		throw new NotImplementedException();
	}
}
