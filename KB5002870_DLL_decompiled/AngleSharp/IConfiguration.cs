using System.Collections.Generic;

namespace AngleSharp;

public interface IConfiguration
{
	IEnumerable<object> Services { get; }
}
