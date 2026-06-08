using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Errors;

internal interface IErrorRouter
{
	ErrorRouterInfo GetErrorRouterInfo(ULSEvent evtId);
}
