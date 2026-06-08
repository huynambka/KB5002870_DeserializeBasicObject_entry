using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public interface IPPTServerProvider
{
	IPPTServer GetPptServer();
}
