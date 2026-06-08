using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Administration;

internal interface IJobSchedulerApplication
{
	SqlSession SqlSession { get; }

	string UserName { get; }

	string Password { get; }

	int PerfmonInstanceHandle { get; }
}
