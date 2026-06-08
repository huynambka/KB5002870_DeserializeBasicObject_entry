using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class MoveWebs : SmtLongRunningJob
{
	private string[] sourceids;

	private string destinationid;

	internal string[] sourceSmtObjectIds
	{
		get
		{
			return sourceids;
		}
		set
		{
			sourceids = value;
		}
	}

	internal string destSmtObjectId
	{
		get
		{
			return destinationid;
		}
		set
		{
			destinationid = value;
		}
	}

	private MoveWebs()
	{
	}

	internal MoveWebs(string[] sourceSmtObjectIds, string destSmtObjectId)
	{
		this.sourceSmtObjectIds = sourceSmtObjectIds;
		this.destSmtObjectId = destSmtObjectId;
	}

	public override void DoWork()
	{
		base.DoWork();
		base.OperationsPerformed = 0;
		base.TotalOperationsToBePerformed = sourceSmtObjectIds.Length;
		Move();
	}

	private void Move()
	{
		//IL_02dd: Expected O, but got Unknown
		ObjectSerializer objectSerializer = null;
		ObjectSerializer objectSerializer2 = null;
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag = false;
		base.StatusDescription = Resources.GetFormattedString("SmtMoveSiteStart", Convert.ToString(sourceSmtObjectIds.Length, CultureInfo.InvariantCulture));
		UpdateStatus();
		objectSerializer2 = ObjectSerializer.GetObjectSerializer(base.Site, destSmtObjectId);
		initializeDataForLogs(sourceSmtObjectIds, destSmtObjectId);
		InitializeSqmData(sourceSmtObjectIds, SQMLroLogger.OperationType.MoveWeb);
		checked
		{
			try
			{
				string value = SMPickerValidator.ValidateOperation(base.Site, sourceSmtObjectIds, destSmtObjectId, validateType: true, validateBranch: true, validateMove: false);
				if (!string.IsNullOrEmpty(value))
				{
					base.StatusDescription = value;
					base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
					base.RedirectWhenFinished = false;
					UpdateStatus();
					FillSqmDataResults(SQMLroLogger.OperationResult.Success);
					return;
				}
				string[] array = sourceSmtObjectIds;
				foreach (string context in array)
				{
					objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, context);
					if ((objectSerializer.Type == "SPWeb" || objectSerializer.Type == "Area") && (objectSerializer2.Type == "SPWeb" || objectSerializer2.Type == "Area"))
					{
						text = objectSerializer.Web.ServerRelativeUrl;
						text2 = SmtLongRunningJob.concatServerRelativeUrls(objectSerializer2.Web.ServerRelativeUrl, objectSerializer.Web.Name);
						base.NavigateWhenDoneUrl = ObjectSerializer.RemoveDeletedWebFromUrl(base.NavigateWhenDoneUrl, objectSerializer.Web.Name);
						objectSerializer.Web.ServerRelativeUrl = text2;
						objectSerializer.Web.Update();
						objectSerializer2.Web.Update();
						SPWeb val = base.Site.OpenWeb(text2);
						try
						{
							if (PublishingWeb.IsPublishingWeb(val))
							{
								PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val);
								publishingWeb.IsMarkedAsInVariationSourceHierarchy = publishingWeb.IsInVariationSourceHierarchy;
								publishingWeb.Update();
								PublishingWeb.CleanupInternalIDs(publishingWeb);
							}
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
						base.OperationsPerformed++;
						base.StatusDescription = Resources.GetFormattedString("SmtMoveSiteProgress", text, text2, base.OperationsPerformed, base.TotalOperationsToBePerformed);
						UpdateStatus();
					}
					else
					{
						base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), text, text2);
						UpdateStatus();
					}
				}
				base.RedirectWhenFinished = true;
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationSuccess", Resources.GetString("SmtMoveLro"), text, text2);
				UpdateStatus();
				flag = true;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(876114790u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "MoveWebs.Move catches SPException : {0}. ", ((Exception)(object)ex2).Message);
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), text, text2);
				SetError((Exception)(object)ex2, base.StatusDescription);
			}
			catch (UnauthorizedAccessException ex3)
			{
				ULS.SendTraceTag(930036023u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "MoveWebs.Move catches UnauthorizedAccess Exception : {0}. ", ex3.Message);
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), text, text2) + "<br />" + Resources.GetString("SmtLroOperationAccessDenied");
				SetError(ex3, base.StatusDescription);
			}
			finally
			{
				if (flag)
				{
					FillSqmDataResults(SQMLroLogger.OperationResult.Success);
				}
				else
				{
					ULSEvent.eventCmsSmtMoveUnderSiteFailed_s.Send(objectSerializer2.Title);
					base.RedirectWhenFinished = false;
					base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
					base.RetryNavigateUrl = base.ErrorDetailUrl + base.JobId;
					UpdateStatus();
					FillSqmDataResults(SQMLroLogger.OperationResult.Failed);
				}
				if (base.IsStatusUpdateNeeded)
				{
					UpdateStatus();
				}
				ObjectSerializer.LogElapsedTime(((SPPrincipal)base.Site.RootWeb.CurrentUser).LoginName, "MoveWebs.Move LRO", startTime);
			}
		}
	}
}
