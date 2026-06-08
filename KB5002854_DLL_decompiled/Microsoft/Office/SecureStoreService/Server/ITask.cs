using System;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface ITask
{
	DateTime NextTaskRunTime { get; }

	bool Enabled { get; }

	void Execute();
}
