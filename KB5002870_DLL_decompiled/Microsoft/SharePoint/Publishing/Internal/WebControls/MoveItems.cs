using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class MoveItems : SmtLongRunningJob
{
	private bool isMoveItemsOutOfSomeVariationHierarchy;

	private string[] sourceids;

	private string destinationid;

	private Dictionary<string, string> duplicatedUrls = new Dictionary<string, string>();

	private string moveincompleteUrls = string.Empty;

	private string brokenlinks = string.Empty;

	private string recoveryInstructions = string.Empty;

	private int importedItemCount;

	private Hashtable sourceInfo = new Hashtable();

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

	private string failedItemTitle
	{
		get
		{
			ObjectSerializer objectSerializer = null;
			if (importedItemCount < sourceSmtObjectIds.Length)
			{
				objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, sourceSmtObjectIds[importedItemCount]);
			}
			return (objectSerializer != null) ? objectSerializer.Title : Resources.GetString("SmtSelectedItems");
		}
	}

	private MoveItems()
	{
	}

	internal MoveItems(string[] sourceSmtObjectIds, string destSmtObjectId)
	{
		this.sourceSmtObjectIds = sourceSmtObjectIds;
		this.destSmtObjectId = destSmtObjectId;
	}

	public override void DoWork()
	{
		ULS.SendTraceTag(3539590u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Site Manager: MoveItems");
		base.DoWork();
		base.OperationsPerformed = 0;
		base.TotalOperationsToBePerformed = sourceSmtObjectIds.Length;
		base.StatusDescription = Resources.GetFormattedString("SmtMoveObjectStart", base.TotalOperationsToBePerformed);
		UpdateStatus();
		if (IsValidMove())
		{
			InitializeMove();
			if (!Copy())
			{
				CleanUpImportedObjects();
				base.RedirectWhenFinished = false;
				base.WaitMessage = Resources.GetString("LroDoWorkExceptionMessage");
				base.StatusDescription = base.StatusDescription + "<br />" + Resources.GetFormattedString("SmtMoveRolledBackMessage", failedItemTitle);
				recoveryInstructions += Resources.GetString("LroDoWorkExceptionStatusDescription");
				UpdateStatus();
				base.RetryNavigateUrl = base.ErrorDetailUrl + base.JobId;
				FillSqmDataResults(SQMLroLogger.OperationResult.Failed);
				return;
			}
			base.StatusDescription = Resources.GetFormattedString("SmtMovePhase2Message", sourceSmtObjectIds.Length.ToString(CultureInfo.InstalledUICulture));
			UpdateStatus();
			ReplaceLinksAndDelete();
			if (!string.IsNullOrEmpty(moveincompleteUrls))
			{
				base.RedirectWhenFinished = false;
				base.WaitMessage = Resources.GetString("LroDoWorkExceptionMessage");
				base.StatusDescription = Resources.GetFormattedString("SmtIncompleteMoveDetected", moveincompleteUrls);
				UpdateStatus();
				base.RetryNavigateUrl = base.ErrorDetailUrl + base.JobId;
				FillSqmDataResults(SQMLroLogger.OperationResult.Failed);
			}
			else if (!string.IsNullOrEmpty(brokenlinks))
			{
				base.RedirectWhenFinished = false;
				base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
				base.StatusDescription = Resources.GetFormattedString("SmtBrokenLinksDetected", brokenlinks);
				recoveryInstructions += Resources.GetFormattedString("SmtMoveFailedInstruction1", brokenlinks);
				UpdateStatus();
				FillSqmDataResults(SQMLroLogger.OperationResult.Failed);
			}
			else
			{
				if (duplicatedUrls.ContainsKey(base.NavigateWhenDoneUrl))
				{
					base.NavigateWhenDoneUrl = duplicatedUrls[base.NavigateWhenDoneUrl];
				}
				base.RedirectWhenFinished = true;
				FillSqmDataResults(SQMLroLogger.OperationResult.Success);
			}
		}
		AddSuccess("<Recovery>" + Resources.GetFormattedString("SmtMoveFailedInstruction1", brokenlinks) + "</Recovery>");
	}

	private bool IsValidMove()
	{
		string text = SMPickerValidator.ValidateOperation(base.Site, sourceSmtObjectIds, destSmtObjectId, validateType: true, validateBranch: true, validateMove: true);
		bool flag = string.IsNullOrEmpty(text);
		if (!flag)
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, destinationid);
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), failedItemTitle, objectSerializer.Url) + "<br />" + text;
			base.WaitMessage = Resources.GetString("FailedLroWaitMessage");
			base.RedirectWhenFinished = false;
			UpdateStatus();
		}
		return flag;
	}

	private void InitializeMove()
	{
		InitializeSqmData(sourceSmtObjectIds, SQMLroLogger.OperationType.MoveItem);
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, destSmtObjectId);
		for (int i = 0; i < sourceSmtObjectIds.Length; i = checked(i + 1))
		{
			ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(base.Site, sourceSmtObjectIds[i]);
			string text = string.Empty;
			string text2 = string.Empty;
			if (objectSerializer2.Type == "SPListItem")
			{
				text2 = objectSerializer2.ListItem.Url;
				text = CommonUtilities.ConcatUrls(objectSerializer2.Web.Url, text2);
			}
			else if (objectSerializer2.Type == "SPFile")
			{
				text2 = objectSerializer2.File.Url;
				text = CommonUtilities.ConcatUrls(objectSerializer2.Web.Url, text2);
			}
			if (!string.IsNullOrEmpty(base.NavigateWhenDoneUrl) && (base.NavigateWhenDoneUrl.Contains(text) || base.NavigateWhenDoneUrl.Contains(text2)))
			{
				base.NavigateWhenDoneUrl = text;
			}
			sourceInfo.Add(text, objectSerializer2);
			AddSuccess("<sU>" + text + "</sU>");
		}
		AddSuccess("<tU>" + objectSerializer.Url + "</tU>");
		AddSuccess("<tI>" + destSmtObjectId + "</tI>");
	}

	private bool Copy()
	{
		//IL_015e: Expected O, but got Unknown
		ObjectSerializer objectSerializer = null;
		bool flag = false;
		importedItemCount = 0;
		bool flag2 = true;
		try
		{
			DeploymentWrapper deploymentWrapper = new DeploymentWrapper(base.Site);
			deploymentWrapper.PrimeExportProgressUpdated += deploymentWrapper_PrimeExportProgressUpdated;
			deploymentWrapper.PrimeCallBack += deploymentWrapper_PrimeCallBack;
			deploymentWrapper.PrimeImportError += deploymentWrapper_PrimeImportError;
			objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, destinationid);
			base.StatusDescription = Resources.GetFormattedString("SmtMoveWrapperStart", base.TotalOperationsToBePerformed);
			UpdateStatus();
			deploymentWrapper.MoveItems(sourceSmtObjectIds, destSmtObjectId);
			isMoveItemsOutOfSomeVariationHierarchy = deploymentWrapper.IsMoveItemsOutOfSomeVariationHierarchy;
			if (sourceSmtObjectIds.Length == 1)
			{
				ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(base.Site, sourceSmtObjectIds[0]);
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationSuccess", Resources.GetString("SmtCopyLro"), objectSerializer2.Url, objectSerializer.Url);
			}
			else
			{
				base.StatusDescription = Resources.GetFormattedString("SmtLroOperationSuccess", Resources.GetString("SmtCopyLro"), Resources.GetString("SmtSelectedItems"), objectSerializer.Url);
			}
			UpdateStatus();
			flag = true;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(930036024u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "MoveItems.Copy catches SPException : {0}. ", ((Exception)(object)ex2).Message);
			flag2 = false;
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), failedItemTitle, objectSerializer.Url);
			SetError((Exception)(object)ex2, base.StatusDescription);
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(930036025u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "MoveItems.Copy catches Argument Exception : {0}. ", ex3.Message);
			flag2 = false;
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), failedItemTitle, objectSerializer.Url);
			SetError(ex3, base.StatusDescription);
		}
		catch (UnauthorizedAccessException ex4)
		{
			ULS.SendTraceTag(930036065u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "MoveItems.Copy catches UnauthorizedAccess Exception : {0}. ", ex4.Message);
			flag2 = false;
			base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), failedItemTitle, objectSerializer.Url) + "<br />" + Resources.GetString("SmtLroOperationAccessDenied");
			SetError(ex4, base.StatusDescription);
		}
		finally
		{
			if (!flag)
			{
				if (flag2)
				{
					base.StatusDescription = Resources.GetFormattedString("SmtLroOperationFailed", Resources.GetString("SmtMoveLro"), failedItemTitle, objectSerializer.Url);
				}
				base.RedirectWhenFinished = false;
				UpdateStatus();
			}
		}
		return flag;
	}

	protected override void deploymentWrapper_PrimeExportProgressUpdated(object sender, SPDeploymentEventArgs e)
	{
		if (base.IsStatusUpdateNeeded)
		{
			base.TotalOperationsToBePerformed = e.ObjectsTotal;
			base.OperationsPerformed = e.ObjectsProcessed;
			base.StatusDescription = Resources.GetFormattedString("SmtMoveObjectExportProgress", base.OperationsPerformed, base.TotalOperationsToBePerformed);
			UpdateStatus();
		}
	}

	protected override void deploymentWrapper_PrimeCallBack(object sender, SPObjectImportedEventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		if (!string.IsNullOrEmpty(e.SourceUrl) && !string.IsNullOrEmpty(e.TargetUrl) && string.Compare(e.SourceUrl, e.TargetUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			string text = base.Site.MakeFullUrl(e.TargetUrl);
			string key = base.Site.MakeFullUrl(e.SourceUrl);
			if (duplicatedUrls.ContainsKey(key))
			{
				duplicatedUrls.Remove(key);
			}
			if (sourceInfo.ContainsKey(key) && (int)e.Type == 4)
			{
				checked
				{
					importedItemCount++;
					base.OperationsPerformed++;
				}
			}
			duplicatedUrls.Add(key, text);
			AddSuccess("<iU>" + text + "</iU>");
			if (base.IsStatusUpdateNeeded)
			{
				base.StatusDescription = Resources.GetFormattedString("SmtMoveObjectProgress", e.SourceUrl, e.TargetUrl, base.OperationsPerformed, base.TotalOperationsToBePerformed);
				UpdateStatus();
			}
		}
	}

	private void deploymentWrapper_PrimeImportError(object sender, SPDeploymentErrorEventArgs e)
	{
		string text = string.Empty;
		if (e != null && e.DeploymentObject != null)
		{
			foreach (string key in sourceInfo.Keys)
			{
				ObjectSerializer objectSerializer = (ObjectSerializer)sourceInfo[key];
				if (objectSerializer.UniqueId.Equals(e.DeploymentObject.Id))
				{
					text = key;
					break;
				}
			}
			if (!string.IsNullOrEmpty(text) && duplicatedUrls.ContainsKey(text))
			{
				duplicatedUrls.Remove(text);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = e.DeploymentObject.Id.ToString();
			}
		}
		if (e != null)
		{
			SetError(text + ": " + e.ErrorMessage);
			recoveryInstructions += e.Recommendation;
		}
	}

	private void ReplaceLinksAndDelete()
	{
		base.OperationsPerformed = 0;
		base.TotalOperationsToBePerformed = sourceInfo.Keys.Count;
		checked
		{
			foreach (string key in sourceInfo.Keys)
			{
				ObjectSerializer objectSerializer = (ObjectSerializer)sourceInfo[key];
				if (duplicatedUrls.ContainsKey(key))
				{
					if (objectSerializer.Type == "SPFile")
					{
						ReplaceBackLinks(objectSerializer.File, key, duplicatedUrls[key]);
					}
					else
					{
						if (!(objectSerializer.Type == "SPListItem"))
						{
							continue;
						}
						ReplaceBackLinks(objectSerializer.ListItem, key, duplicatedUrls[key]);
					}
					AddSuccess("<mU>" + key + "</mU>");
					base.StatusDescription = Resources.GetFormattedString("SmtMoveObjectFixingLinks", base.OperationsPerformed, base.TotalOperationsToBePerformed);
					UpdateStatus();
					objectSerializer.Delete();
				}
				else
				{
					ULS.SendTraceTag(930036066u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "MoveItems.ReplaceLinksAndDelete could not find imported url for {0}. ", key);
					moveincompleteUrls = moveincompleteUrls + key + ";";
				}
				base.OperationsPerformed++;
			}
		}
	}

	private void ReplaceBackLinks(SPFile file, string sourceUrl, string destUrl)
	{
		if (file == null || file.BackwardLinks == null || 0 >= ((SPBaseCollection)file.BackwardLinks).Count)
		{
			return;
		}
		int count = ((SPBaseCollection)file.BackwardLinks).Count;
		checked
		{
			for (int num = count - 1; num >= 0; num--)
			{
				SPLink link = file.BackwardLinks[num];
				if (!sourceUrl.Equals(destUrl))
				{
					ReplaceBackLinks(link, sourceUrl, destUrl);
				}
			}
		}
	}

	private void ReplaceBackLinks(SPListItem item, string sourceUrl, string destUrl)
	{
		if (item == null || item.BackwardLinks == null || 0 >= ((SPBaseCollection)item.BackwardLinks).Count)
		{
			return;
		}
		int count = ((SPBaseCollection)item.BackwardLinks).Count;
		checked
		{
			for (int num = count - 1; num >= 0; num--)
			{
				SPLink link = item.BackwardLinks[num];
				if (!sourceUrl.Equals(destUrl))
				{
					ReplaceBackLinks(link, sourceUrl, destUrl);
				}
			}
		}
	}

	private void ReplaceBackLinks(SPLink link, string oldUrl, string newUrl)
	{
		//IL_00b9: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (link == null)
		{
			return;
		}
		if (isMoveItemsOutOfSomeVariationHierarchy)
		{
			string value = CommonUtilities.ConcatUrls(base.Site.ServerRelativeUrl, "Relationships List");
			if (link.ServerRelativeUrl.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
		}
		bool flag = false;
		try
		{
			SPSite val = new SPSite(link.Url);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					ObjectSerializer objectSerializerFromUrlSwallowExceptions = CommonUtilities.GetObjectSerializerFromUrlSwallowExceptions(link.Url, val2);
					if (objectSerializerFromUrlSwallowExceptions.Type == "SPFile")
					{
						objectSerializerFromUrlSwallowExceptions.File.ReplaceLink(oldUrl, newUrl);
						flag = true;
					}
					else if (objectSerializerFromUrlSwallowExceptions.Type == "SPListItem")
					{
						objectSerializerFromUrlSwallowExceptions.ListItem.ReplaceLink(oldUrl, newUrl);
						flag = true;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(946305125u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "MoveItems.ReplaceBackLinks(SPLink...) catches SPException : {0}. Link {1} was not replaced", ((Exception)(object)ex2).Message, link.Url);
		}
		finally
		{
			if (!flag && !string.IsNullOrEmpty(link.Url))
			{
				brokenlinks = brokenlinks + link.Url + ";";
			}
		}
	}

	private void CleanUpImportedObjects()
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(base.Site, destSmtObjectId);
		foreach (string value in duplicatedUrls.Values)
		{
			CommonUtilities.GetObjectSerializerFromUrlSwallowExceptions(value, objectSerializer.Web)?.Delete();
		}
	}
}
