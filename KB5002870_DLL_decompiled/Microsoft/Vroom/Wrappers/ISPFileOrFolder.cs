using System;
using System.Collections;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPFileOrFolder : IHaveETag, IHaveTag, IHaveModifiedDateTime, IAmPreconditioned
{
	bool Exists { get; }

	string Name { get; }

	ISPFolder ParentFolder { get; }

	Hashtable Properties { get; }

	ISPResourcePath ServerRelativePath { get; }

	Guid UniqueId { get; }

	void Delete();
}
