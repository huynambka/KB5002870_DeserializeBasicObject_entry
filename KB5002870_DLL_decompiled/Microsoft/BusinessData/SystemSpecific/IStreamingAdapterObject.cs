using System;
using System.IO;

namespace Microsoft.BusinessData.SystemSpecific;

public interface IStreamingAdapterObject : IDisposable
{
	Stream GetStream();
}
