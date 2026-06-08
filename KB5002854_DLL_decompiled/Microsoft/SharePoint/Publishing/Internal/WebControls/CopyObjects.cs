using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class CopyObjects : SmtLongRunningJob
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

	private string sourceUrlString
	{
		get
		{
			if (sourceSmtObjectIds.Length == 1)
			{
				ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, sourceSmtObjectIds[0]);
				return objectSerializer.Url;
			}
			return Resources.GetString("SmtSelectedItems");
		}
	}

	private CopyObjects()
	{
	}

	internal CopyObjects(string[] sourceSmtObjectIds, string destSmtObjectId)
	{
		this.sourceSmtObjectIds = sourceSmtObjectIds;
		this.destSmtObjectId = destSmtObjectId;
	}

	public override void DoWork()
	{
		ULS.SendTraceTag(3539591u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Site Manager: CopyObjects");
		base.DoWork();
		base.StatusDescription = Resources.GetFormattedString("SmtCopyObjectStart");
		UpdateStatus();
		initializeDataForLogs(sourceSmtObjectIds, destSmtObjectId);
		InitializeSqmData(sourceSmtObjectIds, SQMLroLogger.OperationType.CopyObjects);
		string text = SMPickerValidator.ValidateOperation(base.Site, sourceSmtObjectIds, destSmtObjectId, validateType: true, validateBranch: true, validateMove: false);
		if (string.IsNullOrEmpty(text))
		{
			Copy();
		}
		else
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, destinationid);
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtCopyLro"), sourceUrlString, objectSerializer.Url) + "<br />" + text;
			base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
			base.RedirectWhenFinished = false;
			UpdateStatus();
		}
		FillSqmDataResults(SQMLroLogger.OperationResult.Success);
	}

	internal void Copy()
	{
		//IL_00ae: Expected O, but got Unknown
		ObjectSerializer objectSerializer = null;
		bool flag = false;
		bool flag2 = true;
		try
		{
			DeploymentWrapper deploymentWrapper = new DeploymentWrapper(base.Site);
			deploymentWrapper.PrimeExportProgressUpdated += deploymentWrapper_PrimeExportProgressUpdated;
			deploymentWrapper.PrimeCallBack += deploymentWrapper_PrimeCallBack;
			objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, destinationid);
			deploymentWrapper.Copy(sourceSmtObjectIds, destSmtObjectId);
			base.RedirectWhenFinished = true;
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationSuccess", Resources.GetString("SmtCopyLro"), sourceUrlString, objectSerializer.Url);
			UpdateStatus();
			flag = true;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(913799217u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "CopyObjects.Copy catches SPException : {0}. ", ((Exception)(object)ex2).Message);
			flag2 = false;
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtCopyLro"), sourceUrlString, objectSerializer.Url);
			SetError((Exception)(object)ex2, base.StatusDescription);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(913799218u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "CopyObjects.Copy catches UnauthorizedAccess Exception : {0}. ", ex3.Message);
			flag2 = false;
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtCopyLro"), sourceUrlString, objectSerializer.Url) + "<br />" + Resources.GetString("SmtLroOperationAccessDenied");
			SetError(ex3, base.StatusDescription);
		}
		finally
		{
			if (!flag)
			{
				if (objectSerializer.Type == "Area" || objectSerializer.Type == "SPWeb")
				{
					ULSEvent.eventCmsSmtCopyUnderSiteFailed_s.Send(objectSerializer.Title);
				}
				base.RedirectWhenFinished = false;
				base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
				base.RetryNavigateUrl = base.ErrorDetailUrl + base.JobId;
				if (flag2)
				{
					base.StatusDescription = Resources.GetFormattedString("FailedLroStatusMessage", Resources.GetString("SmtCopyLro"));
				}
				UpdateStatus();
				FillSqmDataResults(SQMLroLogger.OperationResult.Failed);
			}
			if (base.IsStatusUpdateNeeded)
			{
				UpdateStatus();
			}
			ObjectSerializer.LogElapsedTime(((SPPrincipal)base.Site.RootWeb.CurrentUser).LoginName, "CopyObjects.Copy LRO", startTime);
		}
	}

	protected override void deploymentWrapper_PrimeExportProgressUpdated(object sender, SPDeploymentEventArgs e)
	{
		if (base.IsStatusUpdateNeeded)
		{
			base.TotalOperationsToBePerformed = e.ObjectsTotal;
			base.OperationsPerformed = Math.Min(e.ObjectsProcessed, e.ObjectsTotal);
			base.StatusDescription = Resources.GetFormattedString("SmtCopyObjectExportProgress", base.OperationsPerformed, base.TotalOperationsToBePerformed);
			UpdateStatus();
		}
	}

	protected override void deploymentWrapper_PrimeCallBack(object sender, SPObjectImportedEventArgs e)
	{
		checked
		{
			if (!string.IsNullOrEmpty(e.SourceUrl) && !string.IsNullOrEmpty(e.TargetUrl) && string.Compare(e.SourceUrl, e.TargetUrl, StringComparison.OrdinalIgnoreCase) != 0)
			{
				base.OperationsPerformed++;
				if (base.IsStatusUpdateNeeded)
				{
					base.StatusDescription = Resources.GetFormattedString("SmtCopyObjectProgress", e.SourceUrl, e.TargetUrl, base.OperationsPerformed, base.TotalOperationsToBePerformed);
					UpdateStatus();
				}
			}
		}
	}
}
