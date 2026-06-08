using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A88 RID: 2696
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("b420f3fe-7db1-45d7-a694-c37c34389e23")]
	internal class SPWssDocConversionsWIJD : SPWorkItemJobDefinition
	{
		// Token: 0x06007319 RID: 29465 RVA: 0x00350545 File Offset: 0x0034E745
		public SPWssDocConversionsWIJD()
		{
		}

		// Token: 0x0600731A RID: 29466 RVA: 0x0035054D File Offset: 0x0034E74D
		public SPWssDocConversionsWIJD(SPWebApplication webApp)
			: base(SPWssDocConversionsWIJD.DefaultName, webApp)
		{
		}

		// Token: 0x1700214A RID: 8522
		// (get) Token: 0x0600731B RID: 29467 RVA: 0x0035055B File Offset: 0x0034E75B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("DocConvWorkItemJobTitle", new object[0]);
			}
		}

		// Token: 0x1700214B RID: 8523
		// (get) Token: 0x0600731C RID: 29468 RVA: 0x0035056D File Offset: 0x0034E76D
		internal static Guid DocConversionsWIType
		{
			get
			{
				return new Guid("c6523312-a310-40ab-b9a6-942bf8968362");
			}
		}

		// Token: 0x1700214C RID: 8524
		// (get) Token: 0x0600731D RID: 29469 RVA: 0x00350579 File Offset: 0x0034E779
		public override int BatchFetchLimit
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x1700214D RID: 8525
		// (get) Token: 0x0600731E RID: 29470 RVA: 0x0035057D File Offset: 0x0034E77D
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600731F RID: 29471 RVA: 0x00350580 File Offset: 0x0034E780
		public override Guid WorkItemType()
		{
			return SPWssDocConversionsWIJD.DocConversionsWIType;
		}

		// Token: 0x1700214E RID: 8526
		// (get) Token: 0x06007320 RID: 29472 RVA: 0x00350587 File Offset: 0x0034E787
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWssDocConversionsTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x06007321 RID: 29473 RVA: 0x0035059C File Offset: 0x0034E79C
		protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			if (workItems.Count > 0)
			{
				using (SPDocumentTransformDriver spdocumentTransformDriver = new SPDocumentTransformDriver())
				{
					SPWebApplication spwebApplication = base.Parent as SPWebApplication;
					foreach (object obj in workItems)
					{
						SPWorkItem spworkItem = (SPWorkItem)obj;
						if (jobState.ShouldStop)
						{
							break;
						}
						ExecutingTransformRequest executingTransformRequest = new ExecutingTransformRequest();
						if (executingTransformRequest.FInit(SPDTUtils.DecodeProperties(spworkItem.BinaryPayload)))
						{
							try
							{
								spdocumentTransformDriver.Transform(spwebApplication, executingTransformRequest);
							}
							finally
							{
								spworkItem.Delete();
								ULS.PerfmonIncrement(PCID.DocConvQueue_Count, -1L);
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x040042B9 RID: 17081
		public static string DefaultName = "job-doc-transforms";
	}
}
