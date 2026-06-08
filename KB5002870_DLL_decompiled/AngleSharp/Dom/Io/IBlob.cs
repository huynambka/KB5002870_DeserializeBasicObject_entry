using System;
using System.IO;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Io;

[DomName("Blob")]
public interface IBlob : IDisposable
{
	[DomName("size")]
	int Length { get; }

	[DomName("type")]
	string Type { get; }

	[DomName("isClosed")]
	bool IsClosed { get; }

	Stream Body { get; }

	[DomName("slice")]
	IBlob Slice(int start = 0, int end = int.MaxValue, string contentType = null);

	[DomName("close")]
	void Close();
}
