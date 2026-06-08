using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl;

[DebuggerDisplay("{Message}")]
[SuppressMessage("Microsoft.Design", "CA1032", Justification = "We do not intend to support serialization of this exception yet, nor does it need the full suite of constructors.")]
[SuppressMessage("Microsoft.Usage", "CA2237", Justification = "We do not intend to support serialization of this exception yet.")]
public class EdmParseException : Exception
{
	public ReadOnlyCollection<EdmError> Errors { get; private set; }

	public EdmParseException(IEnumerable<EdmError> parseErrors)
		: this(parseErrors.ToList())
	{
	}

	private EdmParseException(List<EdmError> parseErrors)
		: base(ConstructMessage(parseErrors))
	{
		Errors = new ReadOnlyCollection<EdmError>(parseErrors);
	}

	private static string ConstructMessage(IEnumerable<EdmError> parseErrors)
	{
		return Strings.EdmParseException_ErrorsEncounteredInEdmx(string.Join(Environment.NewLine, parseErrors.Select((EdmError p) => p.ToString()).ToArray()));
	}
}
