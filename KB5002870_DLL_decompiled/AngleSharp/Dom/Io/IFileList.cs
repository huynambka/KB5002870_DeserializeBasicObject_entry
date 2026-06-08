using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Io;

[DomName("FileList")]
public interface IFileList : IEnumerable<IFile>, IEnumerable
{
	[DomAccessor(Accessors.Getter)]
	[DomName("item")]
	IFile this[int index] { get; }

	[DomName("length")]
	int Length { get; }

	void Add(IFile file);

	bool Remove(IFile file);

	void Clear();
}
