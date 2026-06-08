using System;
using System.Collections.Generic;

namespace Microsoft.Vroom.Helpers;

public sealed class TokenData
{
	public string ProviderToken { get; set; }

	public DateTime ValidFrom { get; set; }

	public DateTime ValidTo { get; set; }

	public KeyValuePair<string, string> NonceHeader { get; set; }

	public TokenType TokenType { get; set; }
}
