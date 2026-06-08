using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class DeleteRecursive : SmtLongRunningJob
{
	private string[] objectids;

	private DeleteRecursive()
	{
	}

	internal DeleteRecursive(string[] objectids)
	{
		this.objectids = objectids;
	}

	public override void DoWork()
	{
		//IL_0226: Expected O, but got Unknown
		base.DoWork();
		ObjectSerializer objectSerializer = null;
		NodeOperator op = DeleteOp;
		uint numaffected = 0u;
		base.TotalOperationsToBePerformed = objectids.Length;
		base.StatusDescription = Resources.GetFormattedString("SmtDeleteStart", Convert.ToString(objectids.Length, CultureInfo.InvariantCulture));
		UpdateStatus();
		bool flag = false;
		SPWeb val = null;
		initializeDataForLogs(objectids, string.Empty);
		InitializeSqmData(objectids, SQMLroLogger.OperationType.DeleteObjects);
		checked
		{
			try
			{
				int i;
				for (i = 0; i < objectids.Length; i++)
				{
					objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, objectids[i]);
					val = objectSerializer.Web;
					if (objectSerializer.Web != null)
					{
						if (!((SPSecurableObject)objectSerializer.Web).DoesUserHavePermissions((SPBasePermissions)1082130432))
						{
							base.StatusDescription = Resources.GetFormattedString("SmtInadequateDeletePermissions", objectSerializer.Title);
							base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
							SetError(Resources.GetFormattedString("SmtInadequateDeletePermissions", objectSerializer.Title));
							break;
						}
						ApplyPostOrder(op, objectSerializer, out numaffected);
						base.OperationsPerformed += (int)numaffected;
						base.StatusDescription = Resources.GetFormattedString("SmtDeleteProgress", val.ServerRelativeUrl, base.OperationsPerformed, base.TotalOperationsToBePerformed);
					}
				}
				if (i >= objectids.Length)
				{
					flag = true;
					val = null;
					base.RedirectWhenFinished = true;
					UpdateStatus();
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(947288172u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "DeleteRecursive.DoWork file not found exception (web did not exist) : {0}. ", ex.Message);
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed2", Resources.GetString("SmtDeleteOperation"), val.Title);
				SetError(ex, base.StatusDescription);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(879846712u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "DeleteRecursive.DoWork catches SPException : {0}. ", ((Exception)(object)ex3).Message);
				if (((Exception)(object)ex3).Message.Contains("VariationWebDeleteVariationTopWeb"))
				{
					base.WaitMessage = Resources.GetString("VariationWebDeleteVariationTopWeb");
					base.StatusDescription = Resources.GetString("VariationWebDeleteVariationTopWebAdvice");
					base.RetryNavigateUrl = string.Empty;
				}
				else
				{
					base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed2", Resources.GetString("SmtDeleteOperation"), objectSerializer.Url);
				}
				SetError((Exception)(object)ex3, base.StatusDescription);
			}
			catch (UnauthorizedAccessException ex4)
			{
				ULS.SendTraceTag(896218983u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "DeleteRecursive.DoWork catches UnauthorizedAccessException : {0}. ", ex4.Message);
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed2", Resources.GetString("SmtDeleteOperation"), val.Title) + "<br />" + Resources.GetString("SmtLroOperationAccessDenied");
				SetError(ex4, base.StatusDescription);
			}
			catch (ArgumentException ex5)
			{
				ULS.SendTraceTag(913275238u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "DeleteRecursive.DoWork catches ArgumentException : {0}. ", ex5.Message);
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed2", Resources.GetString("SmtDeleteOperation"), val.Title);
				SetError(ex5, base.StatusDescription);
			}
			finally
			{
				if (!flag)
				{
					if (val != null)
					{
						ULSEvent.eventCmsSmtDeleteSiteFailed_s.Send(val.Title);
					}
					base.RedirectWhenFinished = false;
					UpdateStatus();
					base.RetryNavigateUrl = base.ErrorDetailUrl + base.JobId;
					FillSqmDataResults(SQMLroLogger.OperationResult.Failed);
				}
				else
				{
					FillSqmDataResults(SQMLroLogger.OperationResult.Success);
				}
				if (base.IsStatusUpdateNeeded)
				{
					UpdateStatus();
				}
				ObjectSerializer.LogElapsedTime(((SPPrincipal)base.Site.RootWeb.CurrentUser).LoginName, "DeleteRecursive.DoWork LRO", startTime);
			}
		}
	}

	private void DeleteOp(ObjectSerializer objser)
	{
		string name = objser.Web.Name;
		SPWeb val = null;
		switch (objser.Type)
		{
		case "SPWeb":
			val = objser.Web;
			break;
		case "Area":
			if (objser.Area != null)
			{
				val = objser.Area.Web;
			}
			break;
		}
		if (val != null)
		{
			if (base.Site.WebApplication.RecycleBinEnabled)
			{
				val.Recycle();
			}
			else
			{
				val.Delete();
			}
		}
		base.NavigateWhenDoneUrl = ObjectSerializer.RemoveDeletedWebFromUrl(base.NavigateWhenDoneUrl, name);
		if (base.IsStatusUpdateNeeded)
		{
			UpdateStatus();
		}
	}
}
