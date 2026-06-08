using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal interface IEventListener
{
	void FireEvent(Document mainDocument, EventArgs args);
}
