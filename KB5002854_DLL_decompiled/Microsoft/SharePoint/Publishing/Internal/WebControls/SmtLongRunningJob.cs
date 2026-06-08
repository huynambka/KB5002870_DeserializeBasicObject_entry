using System;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtLongRunningJob : LongRunningOperationJob
{
	private enum ObjectType
	{
		Folder,
		Web,
		List,
		File,
		Page,
		Item
	}

	internal delegate void NodeOperator(ObjectSerializer objser);

	internal const string TargetIdTag = "tI";

	internal const string TargetUrlTag = "tU";

	internal const string SourceUrlTag = "sU";

	internal const string RecoveryTag = "Recovery";

	internal const string ImportedObjectTag = "iU";

	internal const string MovedObjectTag = "mU";

	internal const string WrapperTag = "success";

	protected const string HtmlLineBreak = "<br />";

	protected DateTime startTime = DateTime.Now;

	protected uint[] sqmDataCollector = new uint[9];

	private string errorDetailUrl = "/sitemanager.aspx?lro=";

	protected string ErrorDetailUrl => CommonUtilities.ConcatUrls(base.Site.ServerRelativeUrl, "/" + SPUtility.GetLayoutsFolder(base.Site) + errorDetailUrl);

	public override void DoWork()
	{
	}

	internal static string concatServerRelativeUrls(string firstPart, string secondPart)
	{
		if (!firstPart.EndsWith("/", StringComparison.Ordinal))
		{
			return firstPart + "/" + secondPart;
		}
		return firstPart + secondPart;
	}

	protected virtual void deploymentWrapper_PrimeExportProgressUpdated(object sender, SPDeploymentEventArgs e)
	{
		if (base.IsStatusUpdateNeeded)
		{
			UpdateStatus();
		}
	}

	protected virtual void deploymentWrapper_PrimeCallBack(object sender, SPObjectImportedEventArgs e)
	{
		if (base.IsStatusUpdateNeeded)
		{
			UpdateStatus();
		}
	}

	protected void initializeDataForLogs(string[] objectids, string targetId)
	{
		for (int i = 0; i < objectids.Length; i = checked(i + 1))
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, objectids[i]);
			string text = string.Empty;
			if (objectSerializer.DoesObjectExist)
			{
				text = objectSerializer.Url;
			}
			AddSuccess("<sU>" + text + "</sU>");
			if (base.IsStatusUpdateNeeded)
			{
				UpdateStatus();
			}
		}
		ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(base.Site, targetId);
		AddSuccess("<tU>" + objectSerializer2.Url + "</tU>");
		AddSuccess("<tI>" + targetId + "</tI>");
	}

	internal void InitializeSqmData(string[] srcObjectIds, SQMLroLogger.OperationType operationType)
	{
		checked
		{
			uint num = (uint)operationType;
			sqmDataCollector[0] = num;
			uint[] array = new uint[6];
			uint[] array2 = array;
			if (srcObjectIds != null)
			{
				for (int i = 0; i < srcObjectIds.Length; i++)
				{
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, srcObjectIds[i]);
					switch (objectSerializer.Type)
					{
					case "Area":
					case "SPWeb":
						array2[1]++;
						break;
					case "SPList":
						array2[2]++;
						break;
					case "SPFolder":
						array2[0]++;
						break;
					case "SPFile":
						array2[3]++;
						break;
					case "SPListItem":
						if (objectSerializer.ListItem != null)
						{
							if (PublishingPage.IsPublishingPage(objectSerializer.ListItem))
							{
								array2[4]++;
							}
							else
							{
								array2[5]++;
							}
						}
						break;
					}
				}
			}
			for (int j = 0; j < array2.Length; j++)
			{
				sqmDataCollector[j + 2] = array2[j];
			}
		}
	}

	internal void FillSqmDataResults(SQMLroLogger.OperationResult operationResult)
	{
		checked
		{
			TimeSpan timeSpan = new TimeSpan(DateTime.Now.Ticks - startTime.Ticks);
			uint num = (uint)timeSpan.Seconds;
			sqmDataCollector[1] = (uint)operationResult;
			sqmDataCollector[8] = num;
			SQMLroLogger.AddSqmStream(sqmDataCollector);
		}
	}

	internal virtual void ApplyPostOrder(NodeOperator op, ObjectSerializer objser, out uint numaffected)
	{
		numaffected = 0u;
		checked
		{
			foreach (ObjectSerializer item in objser.ChildNodeCollection)
			{
				uint numaffected2 = 0u;
				ApplyPostOrder(op, item, out numaffected2);
				numaffected += numaffected2;
			}
			if (objser.IsAtRoot)
			{
				throw new ArgumentException(Resources.GetString("SmtCannotDeleteRoot"));
			}
			op(objser);
			numaffected++;
			string empty = string.Empty;
			empty = ((!op.Method.Name.Contains("Dele")) ? op.Method.Name : Resources.GetString("SmtDeleteOperation"));
			AddSuccess(Resources.GetFormattedString("SmtRecursiveOperationMessage", empty, objser.Url));
		}
	}
}
