using System.Collections.Generic;
using System.Reflection;

namespace System.Data;

public class ParsedType
{
	private readonly IList<ParsedType> _innerTypes = new List<ParsedType>();

	public string TypeName { get; set; }

	public string BaseName { get; set; }

	public bool HasArray { get; set; }

	public bool HasPointer { get; set; }

	public bool HasReference { get; set; }

	public bool HasGenericArgs { get; set; }

	public AssemblyName AssemblyName { get; set; }

	public IList<ParsedType> InnerTypes => _innerTypes;
}
