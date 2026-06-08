using System;
using Microsoft.Office.Server.Search.WebControls;

namespace Microsoft.Office.Server.Search.Query;

public interface IRefinableRuntime : IDisposable
{
	RefinementManager RefinementManager { get; set; }
}
