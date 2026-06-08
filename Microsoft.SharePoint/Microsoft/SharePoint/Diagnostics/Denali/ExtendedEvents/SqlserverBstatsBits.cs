using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002748 RID: 10056
	internal enum SqlserverBstatsBits
	{
		// Token: 0x0400F6F6 RID: 63222
		AUDITED = 16,
		// Token: 0x0400F6F7 RID: 63223
		CHECKWRITE = 1048576,
		// Token: 0x0400F6F8 RID: 63224
		CHKGEN = 256,
		// Token: 0x0400F6F9 RID: 63225
		COPYONWRITE = 131072,
		// Token: 0x0400F6FA RID: 63226
		COPYWRITTEN = 262144,
		// Token: 0x0400F6FB RID: 63227
		DBREMOVED = 8192,
		// Token: 0x0400F6FC RID: 63228
		DIRTY = 2,
		// Token: 0x0400F6FD RID: 63229
		DONTIGNORE = 64,
		// Token: 0x0400F6FE RID: 63230
		EMERG = 128,
		// Token: 0x0400F6FF RID: 63231
		FLUSHING = 65536,
		// Token: 0x0400F700 RID: 63232
		FORCEFLUSHORLOG = 32768,
		// Token: 0x0400F701 RID: 63233
		HASHED = 8,
		// Token: 0x0400F702 RID: 63234
		IO = 4,
		// Token: 0x0400F703 RID: 63235
		IOERR = 2048,
		// Token: 0x0400F704 RID: 63236
		LAZYIO = 16384,
		// Token: 0x0400F705 RID: 63237
		LOGFORMATFULL = 2097152,
		// Token: 0x0400F706 RID: 63238
		MINLOGGED = 524288,
		// Token: 0x0400F707 RID: 63239
		ONFREELIST = 32,
		// Token: 0x0400F708 RID: 63240
		ONLRU = 1,
		// Token: 0x0400F709 RID: 63241
		PTD = 4096,
		// Token: 0x0400F70A RID: 63242
		READ = 1024,
		// Token: 0x0400F70B RID: 63243
		SIMULATED = 512
	}
}
