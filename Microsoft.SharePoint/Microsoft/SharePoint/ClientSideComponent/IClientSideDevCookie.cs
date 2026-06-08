using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200104A RID: 4170
	public interface IClientSideDevCookie
	{
		// Token: 0x1700334E RID: 13134
		// (get) Token: 0x0600A92D RID: 43309
		bool IsEmpty { get; }

		// Token: 0x1700334F RID: 13135
		// (get) Token: 0x0600A92E RID: 43310
		string BuildId { get; }

		// Token: 0x17003350 RID: 13136
		// (get) Token: 0x0600A92F RID: 43311
		IEnumerable<string> ComponentIds { get; }

		// Token: 0x17003351 RID: 13137
		// (get) Token: 0x0600A930 RID: 43312
		string ModuleLoaderPath { get; }

		// Token: 0x17003352 RID: 13138
		// (get) Token: 0x0600A931 RID: 43313
		string ListItemSerializationOption { get; }

		// Token: 0x17003353 RID: 13139
		// (get) Token: 0x0600A932 RID: 43314
		bool NoRedirectOnJSError { get; }

		// Token: 0x17003354 RID: 13140
		// (get) Token: 0x0600A933 RID: 43315
		bool UseDebugScripts { get; }

		// Token: 0x17003355 RID: 13141
		// (get) Token: 0x0600A934 RID: 43316
		string DebugManifestsFile { get; }

		// Token: 0x17003356 RID: 13142
		// (get) Token: 0x0600A935 RID: 43317
		CultureInfo CurrentCulture { get; }
	}
}
