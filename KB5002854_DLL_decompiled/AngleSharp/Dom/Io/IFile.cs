using System;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Io;

[DomName("File")]
public interface IFile : IBlob, IDisposable
{
	[DomName("name")]
	string Name { get; }

	[DomName("lastModified")]
	DateTime LastModified { get; }
}
