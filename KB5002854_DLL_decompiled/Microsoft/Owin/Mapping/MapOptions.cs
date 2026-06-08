using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping;

public class MapOptions
{
	public PathString PathMatch { get; set; }

	public Func<IDictionary<string, object>, Task> Branch { get; set; }
}
