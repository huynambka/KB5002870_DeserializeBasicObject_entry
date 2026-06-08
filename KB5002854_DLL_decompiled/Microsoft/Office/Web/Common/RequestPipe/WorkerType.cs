using System;

namespace Microsoft.Office.Web.Common.RequestPipe;

[Flags]
public enum WorkerType
{
	InvalidWorker = 0,
	WorkerType1 = 1,
	WorkerType2 = 2,
	WorkerType3 = 4,
	WorkerType4 = 8,
	WorkerType5 = 0x10,
	WorkerType6 = 0x20,
	WorkerType7 = 0x40,
	WorkerType8 = 0x80,
	WorkerType9 = 0x100
}
