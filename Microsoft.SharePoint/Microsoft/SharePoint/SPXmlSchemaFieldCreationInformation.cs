using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001413 RID: 5139
	[ClientCallableType(Name = "XmlSchemaFieldCreationInformation", ServerTypeId = "{27b11de3-188c-43b6-a3ac-e7123e134db7}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
	internal class SPXmlSchemaFieldCreationInformation
	{
		// Token: 0x17003E76 RID: 15990
		// (get) Token: 0x0600CE15 RID: 52757 RVA: 0x00523F11 File Offset: 0x00522111
		// (set) Token: 0x0600CE16 RID: 52758 RVA: 0x00523F19 File Offset: 0x00522119
		[ClientCallable]
		public string SchemaXml { get; set; }

		// Token: 0x17003E77 RID: 15991
		// (get) Token: 0x0600CE17 RID: 52759 RVA: 0x00523F22 File Offset: 0x00522122
		// (set) Token: 0x0600CE18 RID: 52760 RVA: 0x00523F2A File Offset: 0x0052212A
		[ClientCallable]
		public SPAddFieldOptions Options { get; set; }
	}
}
