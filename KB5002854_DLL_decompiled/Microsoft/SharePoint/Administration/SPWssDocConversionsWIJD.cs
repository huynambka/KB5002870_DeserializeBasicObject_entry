using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("b420f3fe-7db1-45d7-a694-c37c34389e23")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWssDocConversionsWIJD : SPWorkItemJobDefinition
{
	public static string DefaultName = "job-doc-transforms";

	public override string DisplayName => SPResource.GetString("DocConvWorkItemJobTitle");

	internal static Guid DocConversionsWIType => new Guid("c6523312-a310-40ab-b9a6-942bf8968362");

	public override int BatchFetchLimit => 100;

	public override bool AutoDeleteWorkItemWhenException => false;

	public override string Description => SPResource.GetString("SPWssDocConversionsTimerJobDescription");

	public SPWssDocConversionsWIJD()
	{
	}

	public SPWssDocConversionsWIJD(SPWebApplication webApp)
		: base(DefaultName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return DocConversionsWIType;
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		if (workItems.Count > 0)
		{
			using SPDocumentTransformDriver sPDocumentTransformDriver = new SPDocumentTransformDriver();
			SPWebApplication wa = base.Parent as SPWebApplication;
			foreach (SPWorkItem workItem in workItems)
			{
				if (jobState.ShouldStop)
				{
					break;
				}
				ExecutingTransformRequest executingTransformRequest = new ExecutingTransformRequest();
				if (executingTransformRequest.FInit(SPDTUtils.DecodeProperties(workItem.BinaryPayload)))
				{
					try
					{
						sPDocumentTransformDriver.Transform(wa, executingTransformRequest);
					}
					finally
					{
						workItem.Delete();
						ULS.PerfmonIncrement(PCID.DocConvQueue_Count, -1L);
					}
				}
			}
		}
		return true;
	}
}
