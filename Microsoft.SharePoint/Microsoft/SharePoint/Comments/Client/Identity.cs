using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Comments.Client
{
	// Token: 0x0200115A RID: 4442
	[ClientCallableType(ValueObject = true, ServerTypeId = "26D30E72-43EA-41C4-A793-3634AE9687B7", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class Identity
	{
		// Token: 0x17003561 RID: 13665
		// (get) Token: 0x0600B1E2 RID: 45538 RVA: 0x0047B8AC File Offset: 0x00479AAC
		// (set) Token: 0x0600B1E3 RID: 45539 RVA: 0x0047B8B4 File Offset: 0x00479AB4
		[ClientCallableProperty(Name = "loginName")]
		internal string LoginName { get; set; }

		// Token: 0x17003562 RID: 13666
		// (get) Token: 0x0600B1E4 RID: 45540 RVA: 0x0047B8BD File Offset: 0x00479ABD
		// (set) Token: 0x0600B1E5 RID: 45541 RVA: 0x0047B8C5 File Offset: 0x00479AC5
		[ClientCallableProperty(Name = "email")]
		internal string Email { get; set; }

		// Token: 0x17003563 RID: 13667
		// (get) Token: 0x0600B1E6 RID: 45542 RVA: 0x0047B8CE File Offset: 0x00479ACE
		// (set) Token: 0x0600B1E7 RID: 45543 RVA: 0x0047B8D6 File Offset: 0x00479AD6
		[ClientCallableProperty(Name = "name")]
		internal string Name { get; set; }
	}
}
