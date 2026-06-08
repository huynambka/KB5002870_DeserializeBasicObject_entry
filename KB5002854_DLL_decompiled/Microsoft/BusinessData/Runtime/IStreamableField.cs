using System;
using System.IO;

namespace Microsoft.BusinessData.Runtime;

public interface IStreamableField : IDisposable
{
	IInstance ParentInstance { get; }

	string StreamAccessorName { get; }

	Stream GetData();
}
