using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public interface IWacDefaultFlightsReader : IDisposable
{
	IEnumerable<string> GetDefaultFlights();
}
