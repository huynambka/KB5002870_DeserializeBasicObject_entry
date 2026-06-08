using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class VariationsLog : IVariationsLog, IDisposable
{
	private const string VariationsLogListUrlName = "VariationLogs";

	private const string LogListSuccessesInternalName = "Successes";

	private const string LogListErrorsInternalName = "Errors";

	private const string LogListCorrelationInternalName = "CorrelationId";

	private SPSite logSite;

	private SPList logList;

	private SPListItem logItem;

	private List<string> successStrings = new List<string>();

	private List<string> errorStrings = new List<string>();

	private bool autoCommit = true;

	private LongRunningOperationJob.OperationType logType;

	bool IVariationsLog.AutoCommit
	{
		get
		{
			return autoCommit;
		}
		set
		{
			autoCommit = value;
		}
	}

	LongRunningOperationJob.OperationType IVariationsLog.TypeOfOperation
	{
		get
		{
			return logType;
		}
		set
		{
			logType = value;
		}
	}

	private bool IsValid => logItem != null;

	internal VariationsLog(Guid siteId, LongRunningOperationJob.OperationType type, string title)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		logSite = new SPSite(siteId);
		EnsureVariationsLogList();
		if (logList != null)
		{
			logItem = logList.AddItem();
			logItem[SPBuiltInFieldId.Title] = title;
			((SPItem)logItem).Update();
		}
		logType = type;
	}

	private void Close()
	{
		string text = string.Empty;
		if (logSite != null)
		{
			text = logSite.Url;
			logSite.Close();
			logSite = null;
			logList = null;
			logItem = null;
		}
		if (HttpContext.Current == null && !string.IsNullOrEmpty(text))
		{
			LongRunningOperationStatus.PurgeOldEntries(text, "VariationLogs");
		}
	}

	void IDisposable.Dispose()
	{
		Close();
	}

	internal static string VariationsLogListUrl(SPSite site)
	{
		SPList list = null;
		string result = string.Empty;
		if (CommonUtilities.TryGetListByUrl(site.RootWeb, "VariationLogs", out list) && list != null && checkRequiredFields(list))
		{
			result = list.RootFolder.ServerRelativeUrl;
		}
		return result;
	}

	void IVariationsLog.AddSuccess(string successMessage)
	{
		if (IsValid)
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("VariationsLog.AddSuccess", 1000u, 1, 1);
			SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
			try
			{
				successStrings.Add(successMessage);
				if (autoCommit)
				{
					((SPItem)logItem)["Successes"] = GenerateHtmlList(successStrings);
					((SPItem)logItem).Update();
				}
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ULS.SendTraceTag(1159513u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "attempt to log the following success string into the variations log list", successMessage);
	}

	void IVariationsLog.AddError(string errorMessage)
	{
		if (IsValid)
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("VariationsLog.AddError", 1000u, 1, 1);
			SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
			try
			{
				errorStrings.Add(errorMessage);
				setCorrelationId();
				if (autoCommit)
				{
					((SPItem)logItem)["Errors"] = GenerateHtmlList(errorStrings);
					((SPItem)logItem).Update();
				}
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ULS.SendTraceTag(1159514u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "attempt to log the following error string into the variations log list", errorMessage);
	}

	void IVariationsLog.LogErrors(List<VariationCreateUpdateError> errors)
	{
		if (IsValid)
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("VariationsLog.LogErrors", 1000u, 1, 1);
			SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
			try
			{
				foreach (VariationCreateUpdateError error in errors)
				{
					errorStrings.Add(error.ErrorMessage);
				}
				if (errors.Count > 0)
				{
					setCorrelationId();
				}
				((SPItem)logItem)["Errors"] = GenerateHtmlList(errorStrings);
				((SPItem)logItem).Update();
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		foreach (VariationCreateUpdateError error2 in errors)
		{
			ULS.SendTraceTag(1159515u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "attempt to log the following error string into the variations log list", error2.ErrorMessage);
		}
	}

	void IVariationsLog.Update()
	{
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("VariationsLog.Update", 1000u, 1, 1);
		SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
		try
		{
			if (logItem != null)
			{
				((SPItem)logItem)["Successes"] = GenerateHtmlList(successStrings);
				((SPItem)logItem)["Errors"] = GenerateHtmlList(errorStrings);
				((SPItem)logItem).Update();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	void IVariationsLog.CloseSiteAndWeb()
	{
		Close();
	}

	private SPList CreateVariationsLogList()
	{
		SPList val = null;
		string text = Resources.GetString("VariationsLogListTitle");
		try
		{
			SPListCollection lists = logSite.RootWeb.Lists;
			bool newListCreated = false;
			val = ProvisioningHelper.AddList(lists, "VariationLogs", text, "", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			val.ForceCheckout = false;
			val.EnableVersioning = false;
			val.EnableFolderCreation = false;
			val.EnableDeployWithDependentList = false;
			val.Update();
			ProvisioningHelper.DisableCrawlOnList(val);
			if (newListCreated)
			{
				SPFieldMultiLineText val2 = null;
				val.Fields.Add("Successes", (SPFieldType)3, false);
				SPField obj = val.Fields["Successes"];
				val2 = (SPFieldMultiLineText)(object)((obj is SPFieldMultiLineText) ? obj : null);
				((SPField)val2).Title = "$Resources:cmscore,LogListSuccessesDisplayName";
				val2.RichText = true;
				val2.RichTextMode = (SPRichTextMode)0;
				((SPField)val2).Update();
				val.Fields.Add("Errors", (SPFieldType)3, false);
				SPField obj2 = val.Fields["Errors"];
				val2 = (SPFieldMultiLineText)(object)((obj2 is SPFieldMultiLineText) ? obj2 : null);
				((SPField)val2).Title = "$Resources:cmscore,LogListErrorsDisplayName";
				val2.RichText = true;
				val2.RichTextMode = (SPRichTextMode)0;
				((SPField)val2).Update();
				val.Fields.Add("CorrelationId", (SPFieldType)2, false);
				SPField val3 = val.Fields["CorrelationId"];
				val3.Title = "$Resources:cmscore,LogListCorrelationDisplayName";
				val3.Indexed = true;
				val3.Update();
				SPView defaultView = val.DefaultView;
				if (defaultView != null)
				{
					ULS.SendTraceTag(1159516u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding cache fields to page layouts.");
					SPViewFieldCollection viewFields = defaultView.ViewFields;
					SPField obj3 = val.Fields[SPBuiltInFieldId.Created];
					SPFieldDateTime val4 = (SPFieldDateTime)(object)((obj3 is SPFieldDateTime) ? obj3 : null);
					val4.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)1;
					((SPField)val4).Update();
					viewFields.Add((SPField)(object)val4);
					SPField obj4 = val.Fields[SPBuiltInFieldId.Modified];
					val4 = (SPFieldDateTime)(object)((obj4 is SPFieldDateTime) ? obj4 : null);
					val4.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)1;
					((SPField)val4).Update();
					viewFields.Add((SPField)(object)val4);
					viewFields.Add("Successes");
					viewFields.Add("Errors");
					viewFields.Add("CorrelationId");
					defaultView.Query = "<OrderBy><FieldRef Name='ID' Ascending='False'/></OrderBy>";
					defaultView.Update();
				}
			}
			ULS.SendTraceTag(1159517u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", text);
		}
		catch (Exception ex)
		{
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1159518u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Exception {0} when attempting to create list {1} in {2}", ex.ToString(), text, logSite.Url.ToString());
		}
		return val;
	}

	private static bool checkRequiredFields(SPList list)
	{
		bool result = false;
		if (list.Fields.ContainsField("Successes") && list.Fields.ContainsField("Errors"))
		{
			result = true;
		}
		return result;
	}

	private void EnsureVariationsLogList()
	{
		if (!CommonUtilities.TryGetListByUrl(logSite.RootWeb, "VariationLogs", out logList))
		{
			logList = CreateVariationsLogList();
		}
		else if (!checkRequiredFields(logList))
		{
			ULS.SendTraceTag(1159519u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "List {0} in site {1}, ID {2} doesn't have fields for logging success/errors - can't log variations operations", "VariationLogs", logSite.Url.ToString(), logSite.ID.ToString());
			logList = null;
		}
	}

	private static string GenerateHtmlList(List<string> unencodedStrings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<ul>");
		foreach (string unencodedString in unencodedStrings)
		{
			stringBuilder.Append("<li>");
			stringBuilder.Append(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(unencodedString));
			stringBuilder.Append("</li>");
		}
		stringBuilder.Append("</ul>");
		return stringBuilder.ToString();
	}

	private void setCorrelationId()
	{
		if (((SPItem)logItem).Fields.ContainsField("CorrelationId") && string.IsNullOrEmpty(((SPItem)logItem)["CorrelationId"] as string))
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (!guid.Equals(Guid.Empty))
			{
				((SPItem)logItem)["CorrelationId"] = guid.ToString();
			}
		}
	}
}
