using System;
using System.Web;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A9 RID: 4265
	internal class SPClientListWebPartPrefetchDataGenerator : SPClientSidePrefetchDataGenerator
	{
		// Token: 0x17003413 RID: 13331
		// (get) Token: 0x0600AC21 RID: 44065 RVA: 0x004540A5 File Offset: 0x004522A5
		internal static string ManifestAlias
		{
			get
			{
				return "ListWebPart";
			}
		}

		// Token: 0x0600AC22 RID: 44066 RVA: 0x004540AC File Offset: 0x004522AC
		internal override Guid[] GetPreloadedComponentIds()
		{
			return new Guid[] { SPClientListWebPartPrefetchDataGenerator.webPartId };
		}

		// Token: 0x0600AC23 RID: 44067 RVA: 0x004540D2 File Offset: 0x004522D2
		internal override void GetPrefetchedData(HttpResponse response)
		{
		}

		// Token: 0x040062CD RID: 25293
		internal static readonly Guid webPartId = new Guid("f92bf067-bc19-489e-a556-7fe95f508720");
	}
}
