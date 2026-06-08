namespace Microsoft.Office.Common.SqmDataTypes;

internal enum SqmHeaderInternalFlag
{
	sifSqmAllIsWell = 0,
	sifSqmDPInsertFailed = 1,
	sifSqmStreamInsertFailed = 2,
	sifSqmUploadFailed = 4,
	sifSqmBeforeOrapi = 8,
	sifBSQMEnabled = 0x10,
	sifQoSEnabled = 0x20,
	sifNotUsed1 = 0x40,
	sifNoCvrFlush = 0x80,
	sifNoOfficeShellFolder = 0x100,
	sifSqmEnabled = 0x200,
	sifSqmNotEnabled = 0x400,
	sifSqmOpenMutexFailed = 0x800,
	sifSqmWaitMutexFailed = 0x1000,
	sifSqmCacheSession = 0x2000,
	sifDPWhileWrite = 0x4000
}
