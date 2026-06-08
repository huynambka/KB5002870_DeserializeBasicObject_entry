using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListSPProgressLogManager
{
	internal enum LogCategory
	{
		Information,
		Attention,
		Warning,
		Error,
		NotSupported
	}

	private const string FormatListNameExportProgress = "{0} {1}";

	private const string FormatSPViewQueryOrderByDescending = "<OrderBy><FieldRef Name=\"{0}\" Ascending=\"False\" /></OrderBy>";

	private const SPListTemplateType ProgressLogListTemplateType = (SPListTemplateType)100;

	private static Dictionary<LogCategory, StringManager.StringId> LogCategoryToResourceStringId = new Dictionary<LogCategory, StringManager.StringId>
	{
		{
			LogCategory.Information,
			StringManager.StringId.ExportToSharePointList_ProgressLog_CategoryInformation
		},
		{
			LogCategory.Attention,
			StringManager.StringId.ExportToSharePointList_ProgressLog_CategoryAttention
		},
		{
			LogCategory.Warning,
			StringManager.StringId.ExportToSharePointList_ProgressLog_CategoryWarning
		},
		{
			LogCategory.Error,
			StringManager.StringId.ExportToSharePointList_ProgressLog_CategoryError
		},
		{
			LogCategory.NotSupported,
			StringManager.StringId.ExportToSharePointList_ProgressLog_CategoryNotSupported
		}
	};

	private static List<LogCategory> LogCategoryExcludedQueueMessage = new List<LogCategory>
	{
		LogCategory.Information,
		LogCategory.Attention
	};

	private SPList m_spListForProgress;

	private string m_appTitle;

	private CultureInfo m_uiCulture = CultureInfo.CurrentUICulture;

	private ExportToSharePointListNotificationHandler NotificationHandler;

	internal ExportToSharePointListSPProgressLogManager(SPWeb spWebForExportApp, string appTitle, string email)
	{
		if (spWebForExportApp != null)
		{
			m_spListForProgress = EnsureSPListProgressLog(spWebForExportApp, appTitle);
			m_uiCulture = spWebForExportApp.UICulture;
			m_appTitle = appTitle;
			NotificationHandler = new ExportToSharePointListNotificationHandler(spWebForExportApp, m_spListForProgress, appTitle, email);
			ULS.SendTraceTag(21337225u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager ctor: SharePoint List for Progress Log '{0}' has been created on SharePoint Web '{1}'.", m_spListForProgress.Title, m_spListForProgress.ParentWeb.Title);
		}
		else
		{
			ULS.SendTraceTag(21337226u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPProgressLogManager ctor: No parent web provided to create Progress Log Manager.");
		}
	}

	private static StringManager.StringId GetStringIdForLogCategory(LogCategory category)
	{
		return LogCategoryToResourceStringId[category];
	}

	internal static SPList EnsureSPListProgressLog(SPWeb spWebForExportApp, string appTitle)
	{
		string nameListProgressLog = GetNameListProgressLog(spWebForExportApp, appTitle);
		SPList val = ExportToSharePointListSPObjectManager.EnsureSPList(spWebForExportApp, nameListProgressLog, nameListProgressLog, (SPListTemplateType)100, hideAllFields: false, showQuickLaunch: true);
		if (val == null)
		{
			ULS.SendTraceTag(21337228u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPProgressLogManager.EnsureSPListProgressLog: Failed to create and load List '{0}' to log Export Progress", nameListProgressLog);
		}
		else
		{
			ULS.SendTraceTag(21337229u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.EnsureSPListProgressLog: Loaded the List '{0}'; ListId='{1}'.", val.Title, val.ID);
			EnsureSPFieldsForProgressLog(val);
			ReorderProgressLog(val);
			ULS.SendTraceTag(21337230u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.EnsureSPListProgressLog: Finish setting the List '{0}'; ListId='{1}'.", val.Title, val.ID);
		}
		return val;
	}

	internal static string GetNameListProgressLog(SPWeb spWebForExportApp, string applicationTitle)
	{
		string stringWithUICulture = StringManager.GetStringWithUICulture(spWebForExportApp.UICulture, StringManager.StringId.ExportToSharePointList_ProgressLog_ListIdentifier);
		return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { applicationTitle, stringWithUICulture });
	}

	internal static void EnsureSPFieldsForProgressLog(SPList spListForProgress)
	{
		Guid[] array = new Guid[3]
		{
			SPBuiltInFieldId.Category,
			SPBuiltInFieldId.Description,
			SPBuiltInFieldId.Created
		};
		foreach (Guid guid in array)
		{
			try
			{
				SPField val = ExportToSharePointListSPObjectManager.EnsureBuiltinSPField(spListForProgress, guid);
				if (val == null)
				{
					ULS.SendTraceTag(21337231u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPProgressLogManager.EnsureSPFieldsForProgressLog: Failed to ensure builtin SharePoint field '{0}' to Progress Log List '{1}'; ListId='{2}'.", guid, spListForProgress.Title, spListForProgress.ID);
				}
				else
				{
					ExportToSharePointListSPObjectManager.AddSPFieldToDefaultView(val);
					ExportToSharePointListSPObjectManager.SetSPFieldHidden(val, hidden: false);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21337232u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPProgressLogManager.EnsureSPFieldsForProgressLog: Failed to show field '{0}' with exception.", guid);
			}
		}
	}

	internal static void ReorderProgressLog(SPList spListForProgress)
	{
		try
		{
			if (!spListForProgress.Fields.Contains(SPBuiltInFieldId.ID))
			{
				ULS.SendTraceTag(21337233u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPProgressLogManager.ReorderProgressLog: Failed to find builtin field '{0}' from the SharePoint List '{1}'; ListId='{2}'.", SPBuiltInFieldId.ID, spListForProgress.Title, spListForProgress.ID);
				return;
			}
			SPField val = spListForProgress.Fields[SPBuiltInFieldId.ID];
			string text = string.Format(CultureInfo.InvariantCulture, "<OrderBy><FieldRef Name=\"{0}\" Ascending=\"False\" /></OrderBy>", new object[1] { val.InternalName });
			ULS.SendTraceTag(21337234u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.ReorderProgressLog: Query to update to SPView is '{0}' for the SharePoint List '{1}'; ListId='{2}'.", text, spListForProgress.Title, spListForProgress.ID);
			SPView defaultView = spListForProgress.DefaultView;
			if (string.Compare(defaultView.Query, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(21337235u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.ReorderProgressLog: Start updating SPView '{0}' of the SharePoint List '{1}'; ListId='{2}'.", defaultView.Title, spListForProgress.Title, spListForProgress.ID);
				defaultView.Query = text;
				defaultView.Update();
				ULS.SendTraceTag(21337236u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.ReorderProgressLog: Finish updating SPView '{0}' of the SharePoint List '{1}'; ListId='{2}'.", defaultView.Title, spListForProgress.Title, spListForProgress.ID);
			}
			ULS.SendTraceTag(21337237u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.ReorderProgressLog: SPView '{0}' is set on the List '{1}'; ListId='{2}'.", val.Title, defaultView.Title, val.ParentList.Title, val.ParentList.ID);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21337238u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPProgressLogManager.ReorderProgressLog: Failed to update views with exception.");
		}
	}

	internal string GetNameListProgressLog()
	{
		if (!IsProgressLogListLoaded())
		{
			return string.Empty;
		}
		return GetNameListProgressLog(m_spListForProgress.ParentWeb, m_appTitle);
	}

	internal bool IsProgressLogListLoaded()
	{
		if (m_spListForProgress != null)
		{
			return true;
		}
		ULS.SendTraceTag(21337239u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPProgressLogManager.IsProgressLogListLoaded: No SharePoint List to log progress has been loaded");
		return false;
	}

	internal string GetResourceString(StringManager.StringId stringId, params object[] args)
	{
		try
		{
			return StringManager.GetStringWithUICulture(m_uiCulture, stringId, args);
		}
		catch
		{
			ULS.SendTraceTag(21337240u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPProgressLogManager.GetResourceString: Unable to load string resource for StringId '{0}'", stringId);
			return string.Empty;
		}
	}

	private static void SetMessageToSPItemField(SPListItem spItem, Guid builtInFieldId, string message)
	{
		if (((SPItem)spItem).Fields.Contains(builtInFieldId))
		{
			spItem[builtInFieldId] = message;
		}
	}

	private void LogMessage(string category, string title, string description, bool queueMessageForNotification)
	{
		ULS.SendTraceTag(21337241u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.LogMessage: Progress Log: Category:'{0}' Title:'{1}' Description:'{2}'", category, title, description);
		if (IsProgressLogListLoaded())
		{
			try
			{
				SPListItem val = m_spListForProgress.AddItem();
				SetMessageToSPItemField(val, SPBuiltInFieldId.Title, title);
				SetMessageToSPItemField(val, SPBuiltInFieldId.Description, description);
				SetMessageToSPItemField(val, SPBuiltInFieldId.Category, category);
				((SPItem)val).Update();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21337242u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPProgressLogManager.LogMessage: Failed to create Progress Log item to Progress Log List with exception.");
			}
			if (queueMessageForNotification)
			{
				ULS.SendTraceTag(22062153u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPProgressLogManager.LogMessage: Queue Progress Log for Notification: Category:'{0}' Title:'{1}' Description:'{2}'", category, title, description);
				NotificationHandler.QueueMessages(category, title, description);
			}
		}
	}

	internal void LogMessage(LogCategory logCategory, string title, string description)
	{
		StringManager.StringId stringIdForLogCategory = GetStringIdForLogCategory(logCategory);
		string resourceString = GetResourceString(stringIdForLogCategory);
		bool queueMessageForNotification = !LogCategoryExcludedQueueMessage.Contains(logCategory);
		LogMessage(resourceString, title, description, queueMessageForNotification);
	}

	internal void LogMessageStepStart(string title)
	{
		LogMessageStep(title, startStep: true);
	}

	internal void LogMessageStepEnd(string title)
	{
		LogMessageStep(title, startStep: false);
	}

	internal void LogMessageStep(string title, bool startStep)
	{
		StringManager.StringId stringId = StringManager.StringId.ExportToSharePointList_ProgressLog_Done;
		if (startStep)
		{
			stringId = StringManager.StringId.ExportToSharePointList_ProgressLog_Started;
		}
		StringManager.StringId stringIdForLogCategory = GetStringIdForLogCategory(LogCategory.Information);
		string resourceString = GetResourceString(stringIdForLogCategory);
		string resourceString2 = GetResourceString(stringId);
		LogMessage(resourceString, title, resourceString2, queueMessageForNotification: false);
	}

	internal void SendNotification(ExportToSharePointListNotificationHandler.NotificationCategory notificationCategory)
	{
		NotificationHandler.SendNotification(notificationCategory);
	}
}
