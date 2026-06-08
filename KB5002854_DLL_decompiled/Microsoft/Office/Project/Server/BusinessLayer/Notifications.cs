using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Notifications : BusinessObject
{
	internal enum NotificationCategory
	{
		Unknown,
		TaskAlert,
		TaskReminder,
		StatusReportAlert,
		StatusReportReminder,
		QueueJobFailureAlert,
		TimesheetAlert,
		TimesheetReminder,
		EngagementReminder,
		DBQuota
	}

	private static Dictionary<Guid, NotificationCategory> emailTypeUidToCategoryLookup = new Dictionary<Guid, NotificationCategory>
	{
		{
			Notification.AlertEmailUidAssignmentsChanged,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidEnterpriseResourceToLocalResource,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidManagerRejectsNewAssignment,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidManagerRejectsNewTask,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidManagerRejectsUpdateToAssignment,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidManagerRequestsTaskUpdate,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidQueueJobFailed,
			NotificationCategory.QueueJobFailureAlert
		},
		{
			Notification.AlertEmailUidResourceSubmitsAdminTime,
			NotificationCategory.TimesheetAlert
		},
		{
			Notification.AlertEmailUidResourceSubmitsNewTask,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidResourceSubmitsStatusReport,
			NotificationCategory.StatusReportAlert
		},
		{
			Notification.AlertEmailUidResourceUpdatesAssignment,
			NotificationCategory.TaskAlert
		},
		{
			Notification.AlertEmailUidStatusReportRequestChanged,
			NotificationCategory.StatusReportAlert
		},
		{
			Notification.AlertEmailUidTaskDelegationRequest,
			NotificationCategory.TaskAlert
		},
		{
			Notification.ReminderEmailUidEngagementRequest,
			NotificationCategory.EngagementReminder
		},
		{
			Notification.ReminderEmailUidStatusReport,
			NotificationCategory.StatusReportReminder
		},
		{
			Notification.ReminderEmailUidTask,
			NotificationCategory.TaskReminder
		},
		{
			Notification.ReminderEmailUidTimesheet,
			NotificationCategory.TimesheetReminder
		}
	};

	private static Dictionary<Guid, string> emailTypeUidToSubjectLookup = new Dictionary<Guid, string>
	{
		{
			Notification.AlertEmailUidAssignmentsChanged,
			"PSLS_NOTIF_SubjectAlert_AssignmentsChanged"
		},
		{
			Notification.AlertEmailUidEnterpriseResourceToLocalResource,
			"PSLS_NOTIF_SubjectAlert_EnterpriseResourceToLocalResource"
		},
		{
			Notification.AlertEmailUidManagerRejectsNewAssignment,
			"PSLS_NOTIF_SubjectAlert_ManagerRejectsNewAssignment"
		},
		{
			Notification.AlertEmailUidManagerRejectsNewTask,
			"PSLS_NOTIF_SubjectAlert_ManagerRejectsNewTask"
		},
		{
			Notification.AlertEmailUidManagerRejectsUpdateToAssignment,
			"PSLS_NOTIF_SubjectAlert_ManagerRejectsUpdateToAssignment"
		},
		{
			Notification.AlertEmailUidManagerRequestsTaskUpdate,
			"PSLS_NOTIF_SubjectAlert_ManagerRequestsTaskUpdate"
		},
		{
			Notification.AlertEmailUidQueueJobFailed,
			"PSLS_NOTIF_SubjectAlert_QueueJobFailed"
		},
		{
			Notification.AlertEmailUidResourceSubmitsAdminTime,
			"PSLS_NOTIF_SubjectAlert_ResourceSubmitsAdminTime"
		},
		{
			Notification.AlertEmailUidResourceSubmitsNewTask,
			"PSLS_NOTIF_SubjectAlert_ResourceSubmitsNewTask"
		},
		{
			Notification.AlertEmailUidResourceSubmitsStatusReport,
			"PSLS_NOTIF_SubjectAlert_ResourceSubmitsStatusReport"
		},
		{
			Notification.AlertEmailUidResourceUpdatesAssignment,
			"PSLS_NOTIF_SubjectAlert_ResourceUpdatesAssignment"
		},
		{
			Notification.AlertEmailUidStatusReportRequestChanged,
			string.Empty
		},
		{
			Notification.AlertEmailUidTaskDelegationRequest,
			"PSLS_NOTIF_SubjectAlert_TaskDelegationRequest"
		},
		{
			Notification.ReminderEmailUidEngagementRequest,
			"PSLS_NOTIF_SubjectReminder_EngagementRequest"
		},
		{
			Notification.ReminderEmailUidStatusReport,
			"PSLS_NOTIF_SubjectReminder_StatusReport"
		},
		{
			Notification.ReminderEmailUidTask,
			"PSLS_NOTIF_SubjectReminder_Task"
		},
		{
			Notification.ReminderEmailUidTimesheet,
			"PSLS_NOTIF_SubjectReminder_Timesheet"
		}
	};

	private static Type[] Expectedtypes = new Type[32]
	{
		typeof(object),
		typeof(int),
		typeof(bool),
		typeof(string),
		typeof(Guid),
		typeof(IEnumerable),
		typeof(CompositeNotification),
		typeof(XmlNode),
		typeof(XmlElement),
		typeof(IXmlSchemaInfo),
		typeof(XmlNameTable),
		typeof(XmlNodeType),
		typeof(XmlNodeList),
		typeof(XmlAttribute),
		typeof(XmlAttributeCollection),
		typeof(XmlDocument),
		typeof(XPathNavigator),
		typeof(XmlResolver),
		typeof(XmlSchemaAttribute),
		typeof(XmlSchemaElement),
		typeof(XmlSchemaSet),
		typeof(XmlSchemaSimpleType),
		typeof(XmlSchemaType),
		typeof(XmlSchemaValidity),
		typeof(XmlNodeChangedEventHandler),
		typeof(XmlCDataSection),
		typeof(XmlDocumentFragment),
		typeof(XmlEntityReference),
		typeof(XmlProcessingInstruction),
		typeof(XmlSignificantWhitespace),
		typeof(XmlWhitespace),
		typeof(XmlDeclaration)
	};

	private static NotificationTestMode m_fTestMode;

	public static NotificationTestMode TestMode
	{
		get
		{
			return m_fTestMode;
		}
		set
		{
			m_fTestMode = value;
		}
	}

	internal static NotificationCategory GetNotificationCategoryFromEmailTypeUid(IPlatformContext _context, Guid emailTypeUid)
	{
		if (emailTypeUidToCategoryLookup.TryGetValue(emailTypeUid, out var value))
		{
			return value;
		}
		_context.SendTraceTag(7413774u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Notifications.GetNotificationCategoryFromEmailTypeUid encountered unknown guid {0}.", emailTypeUid);
		return NotificationCategory.Unknown;
	}

	public string GetEmailSubject(Guid emailTypeUid, int lcid)
	{
		string text = null;
		if (Notification.NotificationEmailUidTestMode == emailTypeUid)
		{
			text = "";
		}
		else
		{
			text = GetEmailSubjectLine(emailTypeUid, lcid);
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
				_context.Error.SendTraceTag(947091314u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Cannot determine the subject line for email type UID: {0} and resource email language id {1}.", emailTypeUid, lcid);
			}
		}
		return text;
	}

	private string GetEmailSubjectLine(Guid emailTypeUid, int lcid)
	{
		string value = string.Empty;
		if (emailTypeUidToSubjectLookup.TryGetValue(emailTypeUid, out value))
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(lcid);
			return PrjAdminResourceManager.GetString(value, cultureInfo);
		}
		return value;
	}

	public Notifications(IPlatformContext context)
		: base(context)
	{
	}

	public void SendNotification(NotificationData notificationData, bool applySubscriptionMatching)
	{
		InternalSendAlert(notificationData, applySubscriptionMatching);
	}

	public void SendNotifications(List<NotificationData> notificationDataList, bool applySubscriptionMatching)
	{
		foreach (NotificationData notificationData in notificationDataList)
		{
			InternalSendAlert(notificationData, applySubscriptionMatching);
		}
	}

	internal CompositeNotification NotificationSetToCompositeNotification(NotificationSet notificationSet, bool applySubscriptionMatching)
	{
		Guid resourceUid = notificationSet.ResourceUid;
		CompositeNotification compositeNotification = new CompositeNotification(_context, notificationSet.NotificationTestData, notificationSet.EmailTypeUid, resourceUid);
		bool flag = false;
		Guid guid = Guid.Empty;
		compositeNotification.SetEmailHeader(notificationSet.EmailHeaderName, notificationSet.EmailHeaderNode);
		foreach (NotificationGroup value in notificationSet.GetNotificationGroupList().Values)
		{
			compositeNotification.SetGroupData(value.HeaderNodeName, value.HeaderNode, value.ItemNodeName);
			foreach (NotificationComponent notificationComponent in value.GetNotificationComponentList())
			{
				if (applySubscriptionMatching && !notificationComponent.IsInDumpMode)
				{
					if (notificationComponent.NotificationTypeUid != guid)
					{
						guid = notificationComponent.NotificationTypeUid;
						flag = IsRecipientSubscribedToAlert(notificationComponent.NotificationTypeUid, resourceUid) && IsRecipientHasEmail(resourceUid);
					}
					if (!flag)
					{
						continue;
					}
				}
				compositeNotification.AddComponentItem(notificationComponent);
			}
		}
		return compositeNotification;
	}

	public void SendNotifications(CompositeNotificationBuilder compositeNotificationBuilder, bool applySubscriptionMatching)
	{
		foreach (NotificationSet value in compositeNotificationBuilder.GetNotificationSetList().Values)
		{
			CompositeNotification compositeNotification = NotificationSetToCompositeNotification(value, applySubscriptionMatching);
			if (compositeNotification.ItemCount > 0)
			{
				InternalSendAlert(compositeNotification, applySubscriptionMatching: false);
			}
		}
	}

	private void InternalSendAlert(NotificationData notificationData, bool applySubscriptionMatching)
	{
		if (!new Admin(_context).IsEmailNotificationEnabled())
		{
			_context.SendTraceTag(17127323u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Email Notification is not enabled not sending Alerts.");
			return;
		}
		if (!notificationData.IsInDumpMode && !notificationData.IsSettingQTMode)
		{
			if (TestMode != NotificationTestMode.TestQT && !SmtpServerSet() && !SendingEventHandlerExists())
			{
				return;
			}
			if (applySubscriptionMatching)
			{
				if (notificationData.NotificationTypeUid == Guid.Empty)
				{
					throw new NotificationException($"InternalSendAlert cannot execute subscription matching for a notification data that stores multiple alerts. Email UID: {notificationData.EmailTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture)}.");
				}
				if (!IsRecipientSubscribedToAlert(notificationData.NotificationTypeUid, notificationData.GetRecipient()) && !IsRecipientHasEmail(notificationData.GetRecipient()))
				{
					return;
				}
			}
		}
		try
		{
			QueueSystem.SendNotificationMessage(_context, notificationData);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947091315u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Notification job couldn't be queued. Error: {0}.", ex.Message);
		}
	}

	public void UpdateAlertSubscriptions(AlertSubscriptionInfoDataSet subscriptionDataset)
	{
		Guid resId = _context.ResId;
		RemoveUnauthorizedAlertSubscriptions(ref subscriptionDataset);
		foreach (AlertSubscriptionInfoDataSet.AlertSubscriptionInfoRow row in subscriptionDataset.AlertSubscriptionInfo.Rows)
		{
			_context.Dal.Operational.Notifications.SubscribeToAlert(row.AlertUID, resId, row.IsSubscribed);
		}
	}

	public AlertSubscriptionInfoDataSet ReadAlertSubscriptions()
	{
		Guid resId = _context.ResId;
		AlertSubscriptionInfoDataSet dsAlertSub = _context.Dal.Operational.Notifications.ReadAlertSubscriptionInfo(resId);
		RemoveUnauthorizedAlertSubscriptions(ref dsAlertSub);
		return dsAlertSub;
	}

	private ResourceNotificationSettings GetResourceNotificationSettings(NotificationData notificationData)
	{
		Guid recipient = notificationData.GetRecipient();
		string resourceName;
		string text;
		bool resourceIsActive;
		if (notificationData.IsInDumpMode)
		{
			resourceName = "ResourceName";
			text = "email@company.com";
			resourceIsActive = true;
		}
		else
		{
			DataRow resourceDataRow = GetResourceDataRow(recipient);
			resourceName = (string)resourceDataRow["RES_NAME"];
			text = (string)resourceDataRow["WRES_EMAIL"];
			string wresName = (string)resourceDataRow["WRES_ACCOUNT"];
			resourceIsActive = (((int)resourceDataRow["RES_IS_ACTIVE"] != 0) ? true : false);
			if (string.IsNullOrEmpty(text))
			{
				text = GetWorkEmail(recipient, wresName);
			}
		}
		return new ResourceNotificationSettings(recipient, resourceName, text, resourceIsActive);
	}

	private DataRow GetResourceDataRow(Guid recipientResourceUid)
	{
		DataSet resourceNotificationSettings = _context.Dal.Operational.Notifications.GetResourceNotificationSettings(recipientResourceUid);
		if (resourceNotificationSettings.Tables[0].Rows.Count != 1)
		{
			throw new NotificationException($"Unable to determine the notification settings for resource UID: {recipientResourceUid}.");
		}
		return resourceNotificationSettings.Tables[0].Rows[0];
	}

	private string GetResourceEmail(Guid recipientResourceUid)
	{
		string text = "";
		string text2 = "";
		DataRow resourceDataRow = GetResourceDataRow(recipientResourceUid);
		text = (string)resourceDataRow["WRES_EMAIL"];
		if (string.IsNullOrEmpty(text))
		{
			text2 = (string)resourceDataRow["WRES_ACCOUNT"];
			text = GetWorkEmail(recipientResourceUid, text2);
		}
		return text;
	}

	private string GetWorkEmail(Guid recipientResourceUid, string wresName)
	{
		string result = "";
		try
		{
			UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.GetContext(_context.Site));
			ULS.SendTraceTag(19726532u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Verbose, "User with resource uid {0} and account name {1} load UserProfileManager.", recipientResourceUid.ToString(), PIIUtility.FormatForPIIScrub(wresName));
			if (userProfileManager != null)
			{
				UserProfile userProfile = userProfileManager.GetUserProfile(wresName);
				ULS.SendTraceTag(19726533u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Verbose, "User with resource uid {0} and account name {1} load UserProfile.", recipientResourceUid.ToString(), PIIUtility.FormatForPIIScrub(wresName));
				if (userProfile != null)
				{
					result = userProfile["WorkEmail"].Value as string;
					ULS.SendTraceTag(19726534u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Verbose, "User with resource uid {0} and account name {1} get WorkEmail address.", recipientResourceUid.ToString(), PIIUtility.FormatForPIIScrub(wresName));
				}
			}
			ULS.SendTraceTag(19726535u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Verbose, "User with resource uid {0} and account name {1} get email notification.", recipientResourceUid.ToString(), PIIUtility.FormatForPIIScrub(wresName));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19726536u, ULSCat.msoulscat_PS_ProjectNotifications, ex);
		}
		return result;
	}

	private bool IsRecipientHasEmail(Guid recipientResourceUid)
	{
		string resourceEmail = GetResourceEmail(recipientResourceUid);
		if (string.IsNullOrEmpty(resourceEmail))
		{
			return false;
		}
		return true;
	}

	private string GetEmailBody(NotificationData notificationData)
	{
		_context.SendTraceTag(17068096u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Preparing Email body for resource:{0}.", notificationData.GetRecipient());
		XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
		string localizedBody = NotificationsXSLT.GetLocalizedBody(notificationData.EmailTypeUid, notificationData.GetResourceEmailLcid(), _context);
		if (string.IsNullOrEmpty(localizedBody))
		{
			return string.Empty;
		}
		using (StringReader input = new StringReader(localizedBody))
		{
			using XmlReader stylesheet = XmlReader.Create(input);
			try
			{
				XsltSettings xsltSettings = new XsltSettings();
				xsltSettings.EnableDocumentFunction = false;
				xsltSettings.EnableScript = false;
				XsltSettings settings = xsltSettings;
				xslCompiledTransform.Load(stylesheet, settings, null);
			}
			catch (XsltException inner)
			{
				throw new NotificationException(string.Format(CultureInfo.InvariantCulture, "Fail to load the XSL transformation associated with email type UID: {0}, LCID {1}.", new object[2]
				{
					notificationData.EmailTypeUid,
					notificationData.GetResourceEmailLcid()
				}), inner);
			}
			catch (ArgumentNullException inner2)
			{
				throw new NotificationException(string.Format(CultureInfo.InvariantCulture, "Fail to load the XSL transformation associated with email type UID {0}, LCID {1}.", new object[2]
				{
					notificationData.EmailTypeUid,
					notificationData.GetResourceEmailLcid()
				}), inner2);
			}
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		Uri baseUri = new Uri(_context.Site.Url);
		Uri uri = new Uri(baseUri, SPSiteUtility.GetPwaWebServerRelativeUrl(_context.Site));
		string text = uri.ToString();
		bool value = ServerSettings.GetReadOnlySettings(_context).GetValue<bool>("WADMIN_TS_TIED_MODE");
		XsltArgumentList xsltArgumentList = new XsltArgumentList();
		xsltArgumentList.AddParam("AdminSettingsUrl", string.Empty, text + "/_layouts/15/pwa/Admin/Admin.aspx");
		xsltArgumentList.AddParam("SelfNotificationsUrl", string.Empty, text + "/_layouts/15/pwa/Notification/Self_Notification.aspx");
		xsltArgumentList.AddParam("ManagerNotificationsUrl", string.Empty, text + "/_layouts/15/pwa/Notification/Mgr_Notification.aspx");
		xsltArgumentList.AddParam("ResourceCenterUrl", string.Empty, text + "/Resources.aspx");
		if (value)
		{
			xsltArgumentList.AddParam("TasksUrl", string.Empty, text + "/Timesheet.aspx");
		}
		else
		{
			xsltArgumentList.AddParam("TasksUrl", string.Empty, text + "/Tasks.aspx");
		}
		xsltArgumentList.AddParam("TimesheetsUrl", string.Empty, text + "/Timesheet.aspx");
		xsltArgumentList.AddParam("MyQueueJobsUrl", string.Empty, text + "/MyJobs.aspx");
		xsltArgumentList.AddParam("ProjectCenterUrl", string.Empty, text + "/Projects.aspx");
		xsltArgumentList.AddParam("ApprovalsUrl", string.Empty, text + "/Approvals.aspx");
		xsltArgumentList.AddParam("StatusReportsUrl", string.Empty, text + "/_layouts/15/pwa/StatusReports/SRHome.aspx");
		try
		{
			xslCompiledTransform.Transform(notificationData.GetXmlDocument(), xsltArgumentList, stringWriter);
		}
		catch (Exception inner3)
		{
			throw new NotificationException(string.Format(CultureInfo.InvariantCulture, "Fail to create the email body while aplying the XSL transformation associated with email type UID: {0}, LCID {1}.", new object[2]
			{
				notificationData.EmailTypeUid,
				notificationData.GetResourceEmailLcid()
			}), PSErrorID.NotificationXSLTTransformationError, inner3);
		}
		return stringWriter.ToString();
	}

	public void DeliverNotification(NotificationData notificationData)
	{
		if (notificationData.GetRecipient() == Guid.Empty)
		{
			throw new InvalidOperationException("ProcessAlertMessage.HandleMessage was called for a notification with no recipient");
		}
		_context.SendTraceTag(17068097u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Resource guid: {0} is set as Recipient.", notificationData.GetRecipient());
		string emailSubject = GetEmailSubject(notificationData.EmailTypeUid, notificationData.GetResourceEmailLcid());
		notificationData.PrepareSubject(emailSubject);
		_context.SendTraceTag(17068098u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "For email type:{0}, the email subject is set. Subject:{1}.", notificationData.EmailTypeUid, notificationData.SubjectLine);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		NotificationsPreSendEventArgs e = new NotificationsPreSendEventArgs(notificationData.GetXmlDocument().OuterXml, notificationData.SubjectLine);
		e = serverEventManager.Notifications.FireSending(_context, e);
		if (e.Cancel)
		{
			return;
		}
		ResourceNotificationSettings resourceNotificationSettings = GetResourceNotificationSettings(notificationData);
		Guid traceUid = PSUtility.NewSequentialUid();
		TraceEmailData.SaveXmlFormat(_context, traceUid, notificationData.EmailTypeUid, notificationData.GetXmlDocument());
		string emailAddress = resourceNotificationSettings.EmailAddress;
		string text = emailAddress;
		string emailBody = GetEmailBody(notificationData);
		if (string.IsNullOrEmpty(emailBody))
		{
			_context.Error.SendTraceTag(7894285u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Email body is empty for resource lcid:{0}.", notificationData.GetResourceEmailLcid());
			return;
		}
		TraceEmailData.SaveFinalFormat(_context, traceUid, notificationData.EmailTypeUid, notificationData.SubjectLine, text, emailBody);
		if (TestMode == NotificationTestMode.NoTestMode)
		{
			if (resourceNotificationSettings.ResourceIsActive)
			{
				_context.SendTraceTag(7413775u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "DeliverNotification to userUid '{0}', using template '{1}', with subjectLine '{2}'.", resourceNotificationSettings.RecipientResourceUid, notificationData.EmailTypeUid, notificationData.SubjectLine);
				NotificationCategory notificationCategoryFromEmailTypeUid = GetNotificationCategoryFromEmailTypeUid(_context, notificationData.EmailTypeUid);
				EmailDeliverySystem.SendEmail(_context, new string[1] { text }, notificationData.SubjectLine, emailBody, notificationCategoryFromEmailTypeUid);
			}
			else
			{
				_context.Error.SendTraceTag(947091316u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Notification was not sent to inactive resource. Resource name: {0}, ResourceUID: {1}.", PIIUtility.FormatForPIIScrub(resourceNotificationSettings.ResourceName), resourceNotificationSettings.RecipientResourceUid);
			}
		}
		serverEventManager.Notifications.FireSent(_context, new NotificationsPostSendEventArgs(notificationData.GetXmlDocument().OuterXml, notificationData.SubjectLine));
	}

	public bool IsRecipientSubscribedToAlert(Guid notificationTypeUid, Guid resourceUid)
	{
		if (notificationTypeUid == Guid.Empty)
		{
			throw new NotificationException("IsRecipientSubscribedToAlert cannot execute subscription matching for a notification data that stores multiple alerts.");
		}
		return _context.Dal.Operational.Notifications.IsRecipientSubscribedToAlert(notificationTypeUid, resourceUid);
	}

	public bool SmtpServerSet()
	{
		return SPUtility.IsEmailServerSet(_context.Site.RootWeb);
	}

	public bool SendingEventHandlerExists()
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		return serverEventManager.HasEventHandlerFor(PSEventID.NotificationsSending);
	}

	public void UpdateReminderSubscriptions(ReminderSubscriptionInfoDataSet subscriptionDataset)
	{
		SetReminderSubscriptionInfo(subscriptionDataset, PlatformContextUtility.GetCurrentDateTime(_context));
	}

	public void SubscribeToResources(Guid[] resources)
	{
		if (resources == null || resources.Length == 0)
		{
			_context.Error.SendTraceTag(8201309u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Resource count cannot be 0. Please select at least one resource.");
			return;
		}
		List<EngagementManagersDataSet.EngagementManagersRow> list = new List<EngagementManagersDataSet.EngagementManagersRow>();
		EngagementManagersDataSet.EngagementManagersDataTable engagementManagersDataTable = new EngagementManagersDataSet.EngagementManagersDataTable();
		foreach (Guid tEAM_MEMBER_UID in resources)
		{
			EngagementManagersDataSet.EngagementManagersRow engagementManagersRow = engagementManagersDataTable.NewEngagementManagersRow();
			engagementManagersRow.RES_MANAGER_UID = _context.ResId;
			engagementManagersRow.TEAM_MEMBER_UID = tEAM_MEMBER_UID;
			list.Add(engagementManagersRow);
		}
		_context.Dal.Engagement.AddSelectedEngagementSubscription(list);
	}

	public void UnsubscribeFromSelectedResources(Guid[] resources)
	{
		if (resources == null || resources.Length == 0)
		{
			_context.Error.SendTraceTag(8201310u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Resource count cannot be 0. Please select at least one resource.");
		}
		else
		{
			_context.Dal.Engagement.DeleteSelectedEngagementSubscription(_context.ResId, resources.ToSet());
		}
	}

	public void UnsubscribeFromAllResources()
	{
		_context.Dal.Engagement.DeleteAllEngagementSubscription(_context.ResId);
	}

	internal static bool ValidReminderSubscriptionRow(ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow drReminderSub, ReminderListDataset.ReminderListRow drReminderDefinition)
	{
		bool result = true;
		if (drReminderSub.FrequencyPeriod < 1 || drReminderSub.FrequencyPeriod > 3)
		{
			result = false;
		}
		if (drReminderSub.FrequencyValue < 0 || drReminderSub.FrequencyValue > 999)
		{
			result = false;
		}
		if (drReminderDefinition != null && (drReminderSub.RecipientType < 0 || drReminderSub.RecipientType > 2))
		{
			result = false;
		}
		return result;
	}

	public void SetReminderSubscriptionInfo(ReminderSubscriptionInfoDataSet subscriptionDataset, DateTime dtNow)
	{
		Guid resId = _context.ResId;
		RemoveUnauthorizedSubscriptions(ref subscriptionDataset);
		ReminderListDataset reminderList = _context.Dal.Operational.Notifications.GetReminderList();
		ReminderSubscriptionInfoDataSet reminderSubscriptionInfoDataSet = _context.Dal.Operational.Notifications.ReadReminderSubscriptionInfo(resId);
		foreach (ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow row in subscriptionDataset.ReminderSubscriptionInfo.Rows)
		{
			bool flag = false;
			Guid reminderUID = row.ReminderUID;
			ReminderListDataset.ReminderListRow reminderListRow = reminderList.ReminderList.FindByReminderUID(reminderUID);
			if (reminderListRow == null)
			{
				_context.Error.AddGeneralErrorTag(913733430u, ULSCat.msoulscat_PS_ProjectNotifications, string.Concat("Cannot subscribe to the repetitive reminder ", row.ReminderUID, ". Unknown reminder."), PSErrorID.NotificationReminderUnknown, reminderUID);
				flag = true;
			}
			if (row.IsSubscribed)
			{
				if (!ValidReminderSubscriptionRow(row, reminderListRow))
				{
					flag = true;
				}
				if (!reminderListRow.IsParentReminderUIDNull())
				{
					Guid parentReminderUID = reminderListRow.ParentReminderUID;
					ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow reminderSubscriptionInfoRow2 = subscriptionDataset.ReminderSubscriptionInfo.FindByReminderUID(parentReminderUID);
					if (reminderSubscriptionInfoRow2 == null)
					{
						reminderSubscriptionInfoRow2 = reminderSubscriptionInfoDataSet.ReminderSubscriptionInfo.FindByReminderUID(parentReminderUID);
					}
					if (reminderSubscriptionInfoRow2 != null)
					{
						if (!reminderSubscriptionInfoRow2.IsSubscribed)
						{
							_context.Error.AddGeneralErrorTag(913733431u, ULSCat.msoulscat_PS_ProjectNotifications, string.Concat("Cannot subscribe to the repetitive reminder ", row.ReminderUID, " without also being subscribed to the parent reminder ", reminderSubscriptionInfoRow2.ReminderUID), PSErrorID.NotificationReminderParentNotSubscribed, row.ReminderUID, reminderSubscriptionInfoRow2.ReminderUID);
							flag = true;
						}
					}
					else
					{
						_context.Error.AddGeneralErrorTag(913733432u, ULSCat.msoulscat_PS_ProjectNotifications, string.Concat("Cannot subscribe to the repetitive reminder ", row.ReminderUID, ". Internal error. Unable to retrieve the state of the parent reminder"), PSErrorID.NotificationReminderParentNotFound, row.ReminderUID);
						flag = true;
					}
				}
				if (!flag)
				{
					_context.Dal.Operational.Notifications.SubscribeToReminder(dtNow, row.ReminderUID, resId, row.RecipientType, row.FrequencyPeriod, row.FrequencyValue);
				}
				continue;
			}
			if (!reminderListRow.IsChildReminderUIDNull())
			{
				Guid childReminderUID = reminderListRow.ChildReminderUID;
				ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow reminderSubscriptionInfoRow3 = subscriptionDataset.ReminderSubscriptionInfo.FindByReminderUID(childReminderUID);
				if (reminderSubscriptionInfoRow3 == null)
				{
					reminderSubscriptionInfoRow3 = reminderSubscriptionInfoDataSet.ReminderSubscriptionInfo.FindByReminderUID(childReminderUID);
				}
				if (reminderSubscriptionInfoRow3 != null)
				{
					if (reminderSubscriptionInfoRow3.IsSubscribed)
					{
						_context.Error.AddGeneralErrorTag(913733433u, ULSCat.msoulscat_PS_ProjectNotifications, string.Concat("Cannot unsubscribe from the reminder ", row.ReminderUID, " without also being unsubscribed from the child reminder ", reminderSubscriptionInfoRow3.ReminderUID), PSErrorID.NotificationReminderChildStillSubscribed, row.ReminderUID, reminderSubscriptionInfoRow3.ReminderUID);
						flag = true;
					}
				}
				else
				{
					_context.Error.AddGeneralErrorTag(913733473u, ULSCat.msoulscat_PS_ProjectNotifications, string.Concat("Cannot unsubscribe from the reminder ", row.ReminderUID, ". Internal error. Unable to retrieve the state of the child reminder"), PSErrorID.NotificationReminderChildNotFound, row.ReminderUID);
					flag = true;
				}
			}
			if (!flag)
			{
				_context.Dal.Operational.Notifications.UnsubscribeFromReminder(row.ReminderUID, resId);
			}
		}
	}

	internal void RemoveUnauthorizedSubscriptions(ref ReminderSubscriptionInfoDataSet dsReminderSub)
	{
		Security security = new Security(_context);
		bool flag = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManagePersonalNotifications);
		bool flag2 = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageResourceNotifications);
		if (flag && flag2)
		{
			return;
		}
		ReminderListDataset reminderList = _context.Dal.Operational.Notifications.GetReminderList();
		foreach (ReminderSubscriptionInfoDataSet.ReminderSubscriptionInfoRow row in dsReminderSub.ReminderSubscriptionInfo.Rows)
		{
			Guid reminderUID = row.ReminderUID;
			ReminderListDataset.ReminderListRow reminderListRow = reminderList.ReminderList.FindByReminderUID(reminderUID);
			if (reminderListRow != null && ((reminderListRow.ReminderManagerSubscribed && !flag2) || (!reminderListRow.ReminderManagerSubscribed && !flag)))
			{
				row.Delete();
			}
		}
		dsReminderSub.AcceptChanges();
	}

	internal void RemoveUnauthorizedAlertSubscriptions(ref AlertSubscriptionInfoDataSet dsAlertSub)
	{
		Security security = new Security(_context);
		bool flag = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManagePersonalNotifications);
		bool flag2 = security.CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageResourceNotifications);
		if (flag && flag2)
		{
			return;
		}
		AlertDefinitionDataset alertDefinitionDataset = _context.Dal.Operational.Notifications.ReadAlertDefinition();
		foreach (AlertSubscriptionInfoDataSet.AlertSubscriptionInfoRow row in dsAlertSub.AlertSubscriptionInfo.Rows)
		{
			Guid alertUID = row.AlertUID;
			AlertDefinitionDataset.AlertDefinitionDataRow alertDefinitionDataRow = alertDefinitionDataset.AlertDefinitionData.FindByAlertUID(alertUID);
			if (alertDefinitionDataRow != null && ((alertDefinitionDataRow.AlertManagerSubscribed && !flag2) || (!alertDefinitionDataRow.AlertManagerSubscribed && !flag)))
			{
				row.Delete();
			}
		}
		dsAlertSub.AcceptChanges();
	}

	internal static string GetReminderHeaderName(IPlatformContext platformContext, Guid notificationTypeUid, Notification.ReminderOriginType originType)
	{
		string notificationTypeName = platformContext.Dal.Operational.Notifications.GetNotificationTypeName(notificationTypeUid);
		return originType.ToString() + "_" + notificationTypeName;
	}

	public ReminderSubscriptionInfoDataSet ReadReminderSubscriptions()
	{
		Guid resId = _context.ResId;
		ReminderSubscriptionInfoDataSet dsReminderSub = _context.Dal.Operational.Notifications.ReadReminderSubscriptionInfo(resId);
		RemoveUnauthorizedSubscriptions(ref dsReminderSub);
		return dsReminderSub;
	}

	public void CheckAllReminders()
	{
		try
		{
			_context.SendTraceTag(17068099u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Checking all reminders for the pwa site:{0}.", _context.Site.Url);
			CheckAllReminders(PlatformContextUtility.GetCurrentDateTime(_context));
			_context.Error.SendEventTag(926317157u, ULSCat.msoulscat_PS_ProjectNotifications, PSUlsEventID.NotificationCheckReminderExecuted, ULSTraceLevel.Medium);
		}
		catch (Exception ex)
		{
			_context.Error.SendEventWithExceptionTag(926317158u, ULSCat.msoulscat_PS_ProjectNotifications, PSUlsEventID.NotificationCheckReminderFailed, ULSTraceLevel.High, ex);
			throw;
		}
	}

	public void CheckAllReminders(DateTime checkTime)
	{
		Guid reminderSessionUid = PSUtility.NewSequentialUid();
		_context.SendTraceTag(17127324u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: CheckTime Timestamp:{0}.", checkTime);
		_context.SendTraceTag(17068100u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Cleaning temp storage from previous failed run for the pwa site:{0}.", _context.Site.Url);
		CleanDirtyReminders();
		_context.SendTraceTag(17068101u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Constructing data from previous failed run for each email type for the pwa site:{0}.", _context.Site.Url);
		SendAllReminders();
		try
		{
			CompositeNotificationBuilder compositeNotificationBuilder = new CompositeNotificationBuilder();
			ReminderListDataset reminderList = _context.Dal.Operational.Notifications.GetReminderList();
			_context.SendTraceTag(17068102u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Retrieved reminder list of count:{0}", reminderList.ReminderList.Rows.Count);
			for (int i = 0; i < reminderList.ReminderList.Rows.Count; i++)
			{
				RunReminder(checkTime, reminderList.ReminderList[i].ReminderUID, reminderList.ReminderList[i].ReminderStoredProcedure, (Notification.ReminderCategory)reminderList.ReminderList[i].ReminderCategory, reminderList.ReminderList[i].ReminderManagerSubscribed, compositeNotificationBuilder);
			}
			StoreReminderData(reminderSessionUid, compositeNotificationBuilder);
			FinalizeReminderRun(checkTime, reminderSessionUid);
		}
		catch (Exception)
		{
			CleanDirtyReminders();
			throw;
		}
		SendAllReminders();
	}

	private void CleanDirtyReminders()
	{
		_context.Dal.Operational.Notifications.CleanDirtyReminderTempData();
	}

	private void SendAllReminders()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		DataSet tempReminderDataReady = _context.Dal.Operational.Notifications.GetTempReminderDataReady();
		_context.SendTraceTag(17068103u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Number of stored subscription records retrived: {0}", tempReminderDataReady.Tables[0].Rows.Count);
		foreach (DataRow row in tempReminderDataReady.Tables[0].Rows)
		{
			Guid reminderSessionUid = (Guid)row[0];
			Guid guid = (Guid)row[1];
			Guid guid2 = (Guid)row[2];
			byte[] buffer = (byte[])row[3];
			_context.SendTraceTag(17068104u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Preparing email for resource:{0} for email type {1}.", guid2, guid);
			CompositeNotification notificationData;
			using (MemoryStream serializationStream = new MemoryStream(buffer))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				string text = "Class: Notifications Method: SendAllReminders";
				SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)Expectedtypes, true, true, text);
				binaryFormatter.Binder = (SerializationBinder)(object)binder;
				notificationData = (CompositeNotification)binaryFormatter.Deserialize(serializationStream);
			}
			SendNotification(notificationData, applySubscriptionMatching: false);
			_context.Dal.Operational.Notifications.DeleteReminderTempData(reminderSessionUid, guid, guid2);
		}
	}

	private void StoreReminderData(Guid reminderSessionUid, CompositeNotificationBuilder compositeNotificationBuilder)
	{
		Dictionary<EmailTypeResourcePair, NotificationSet> notificationSetList = compositeNotificationBuilder.GetNotificationSetList();
		foreach (NotificationSet value in notificationSetList.Values)
		{
			StoreReminderData(reminderSessionUid, value);
		}
	}

	private void StoreReminderData(Guid reminderSessionUid, NotificationSet notificationSet)
	{
		CompositeNotification graph = NotificationSetToCompositeNotification(notificationSet, applySubscriptionMatching: false);
		byte[] notificationData;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, graph);
			notificationData = memoryStream.ToArray();
		}
		_context.Dal.Operational.Notifications.StoreReminderTempData(reminderSessionUid, notificationSet.EmailTypeUid, notificationSet.ResourceUid, notificationData);
	}

	private void FinalizeReminderRun(DateTime checkTime, Guid reminderSessionUid)
	{
		NotificationsDal notifications = _context.Dal.Operational.Notifications;
		try
		{
			_context.SendTraceTag(17068105u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, $"Scheduled Email Notification: Setting up the timestamp for next run:{checkTime}.");
			_context.Dal.BeginTransaction();
			notifications.UpdateNextRunForAllReminders(checkTime);
			notifications.MarkReminderTempDataReady(reminderSessionUid);
			_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947091317u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, "Scheduled Email Notification: Fail to mark reminder data as ready. Reminders will be checked again next time the reminder timer job will run. Error: {0}.", ex);
			_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void RunReminder(DateTime checkTime, Guid reminderTypeUid, string strReminderSProc, Notification.ReminderCategory reminderCategory, bool fIsManagerReminder, CompositeNotificationBuilder compositeNotificationBuilder)
	{
		DataSet dataSet;
		if (reminderCategory == Notification.ReminderCategory.StatusReportReminder)
		{
			dataSet = ProcessSRReminder(checkTime, reminderTypeUid, strReminderSProc, fIsManagerReminder);
			_context.SendTraceTag(17068106u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Retrieved status reports related reminders count:{0}, for reminderTypeUid:{1}.", dataSet.Tables[0].Rows.Count, reminderTypeUid);
		}
		else
		{
			dataSet = _context.Dal.Operational.Notifications.RunReminderSProc(checkTime, strReminderSProc);
			_context.SendTraceTag(17068107u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Retrieved reminders row count:{0}, for reminderTypeUid:{1}.", dataSet.Tables[0].Rows.Count, reminderTypeUid);
		}
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			Guid recipientResourceUid = (Guid)row[0];
			if (fIsManagerReminder)
			{
				Guid recipientResourceUid2 = (Guid)row[1];
				Notification.RecipientType recipientType = (Notification.RecipientType)(int)row[2];
				if (recipientType == Notification.RecipientType.OnlyToTeamMember || recipientType == Notification.RecipientType.ToBoth)
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, ReminderComponentBuilder.GetNotificationComponent(recipientResourceUid2, _context, null, reminderTypeUid, reminderCategory, Notification.ReminderOriginType.ManagerDerivedReminder, row));
				}
				if (recipientType == Notification.RecipientType.OnlyToManager || recipientType == Notification.RecipientType.ToBoth)
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, ReminderComponentBuilder.GetNotificationComponent(recipientResourceUid, _context, null, reminderTypeUid, reminderCategory, Notification.ReminderOriginType.ManagerReminder, row));
				}
			}
			else
			{
				compositeNotificationBuilder.AddNotificationComponent(_context, ReminderComponentBuilder.GetNotificationComponent(recipientResourceUid, _context, null, reminderTypeUid, reminderCategory, Notification.ReminderOriginType.SelfReminder, row));
			}
		}
	}

	private bool CheckDate(DateTime checkTime, DataRow drSubscriptionInfo, SrPeriod SrPeriod)
	{
		bool flag = false;
		DateTime dateTime = (DateTime)drSubscriptionInfo["REMINDER_ADDDATE"];
		DateTime dateTime2 = (DateTime)drSubscriptionInfo["REMINDER_SUBDATE"];
		Guid guid = (Guid)drSubscriptionInfo["REMINDER_UID"];
		_context.SendTraceTag(17127325u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: CheckTime:{0}, Reminder Added date:{1}, Reminder subtracted date:{2}.", checkTime, dateTime, dateTime2);
		_context.SendTraceTag(17127326u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: Status Report Id:{0}, Start date:{1}, End date:{2}.", guid, SrPeriod.Start, SrPeriod.End);
		if (guid == Notification.ReminderUidUntilMyStatusReportsAreSubmitted)
		{
			if (SrPeriod.Start.Date <= checkTime && checkTime <= SrPeriod.End.Date)
			{
				flag = true;
			}
		}
		else if (guid == Notification.ReminderUidBeforeMyStatusReportsAreDue || guid == Notification.ReminderUidBeforeTheirStatusReportsAreDue)
		{
			if (SrPeriod.End.Date == dateTime.Date)
			{
				flag = true;
			}
		}
		else if (guid == Notification.ReminderUidAfterMyStatusReportsAreOverdue || guid == Notification.ReminderUidAfterTheirStatusReportsAreOverdue)
		{
			if (SrPeriod.End.Date == dateTime2.Date)
			{
				flag = true;
			}
		}
		else if ((guid == Notification.ReminderUidAfterMyStatusReportsAreOverdueUntilSubmitted || guid == Notification.ReminderUidAfterTheirStatusReportsAreOverdueUntilComplete) && SrPeriod.End.Date < dateTime2.Date)
		{
			flag = true;
		}
		_context.SendTraceTag(17127327u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Scheduled Email Notification: CheckDate function returned:{0}.", flag);
		return flag;
	}

	internal static DataTable SetupSelfSRDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ResourceUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("REMINDER_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("SR_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("SR_NAME", typeof(string)));
		dataTable.Columns.Add(new DataColumn("SR_RESP_PERIOD_START_DATE", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("SR_RESP_PERIOD_FINISH_DATE", typeof(DateTime)));
		return dataTable;
	}

	internal static DataTable SetupMgrSRDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ManagerUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("TeamMemberUID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("RECIPIENT_TYPE", typeof(int)));
		dataTable.Columns.Add(new DataColumn("RES_NAME", typeof(string)));
		dataTable.Columns.Add(new DataColumn("TeamMemberName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("REMINDER_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("SR_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("SR_NAME", typeof(string)));
		dataTable.Columns.Add(new DataColumn("SR_RESP_PERIOD_START_DATE", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("SR_RESP_PERIOD_FINISH_DATE", typeof(DateTime)));
		return dataTable;
	}

	private static ArrayList GetFrequencyPeriods(StatusReportsDataSet srDS, Guid SR_UID)
	{
		string filterExpression = string.Concat("SR_UID = '", SR_UID, "'");
		DataRow[] array = srDS.Frequencies.Select(filterExpression);
		StatusReportsDataSet.FrequenciesDataTable frequenciesDataTable = new StatusReportsDataSet.FrequenciesDataTable();
		DataRow[] array2 = array;
		foreach (DataRow row in array2)
		{
			frequenciesDataTable.ImportRow(row);
		}
		StatusFreq statusFreq = new StatusFreq(frequenciesDataTable);
		return statusFreq.GetAllPeriods();
	}

	private DataSet ProcessSRReminder(DateTime checkTime, Guid reminderUID, string strReminderSProc, bool fIsManagerReminder)
	{
		if (fIsManagerReminder)
		{
			return ProcessMgrSRReminder(checkTime, reminderUID, strReminderSProc);
		}
		return ProcessSelfSRReminder(checkTime, reminderUID, strReminderSProc);
	}

	private DataSet ProcessSelfSRReminder(DateTime checkTime, Guid reminderUID, string strReminderSProc)
	{
		DataSet dataSet = new DataSet();
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.Notifications.RunSRReminderSProc(checkTime, strReminderSProc);
		DataSet allSubscribers = _context.Dal.Operational.Notifications.GetAllSubscribers(reminderUID, checkTime);
		DataTable dataTable = SetupSelfSRDataTable();
		dataSet.Tables.Add(dataTable);
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		foreach (StatusReportsDataSet.RequestsRow request in statusReportsDataSet.Requests)
		{
			Guid sR_UID = request.SR_UID;
			Guid sR_REQ_RECEIVER_RES_UID = request.SR_REQ_RECEIVER_RES_UID;
			DataRow dataRow;
			if (hashtable2[sR_REQ_RECEIVER_RES_UID] == null)
			{
				string filterExpression = "RES_UID ='" + sR_REQ_RECEIVER_RES_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'";
				DataRow[] array = allSubscribers.Tables[0].Select(filterExpression);
				dataRow = array[0];
			}
			else
			{
				dataRow = (DataRow)hashtable2[sR_REQ_RECEIVER_RES_UID];
			}
			if (dataRow == null)
			{
				return dataSet;
			}
			ArrayList arrayList = null;
			if (hashtable[sR_UID] != null)
			{
				ArrayList c = (ArrayList)hashtable[sR_UID];
				arrayList = new ArrayList(c);
			}
			else
			{
				arrayList = GetFrequencyPeriods(statusReportsDataSet, sR_UID);
				hashtable[sR_UID] = arrayList;
			}
			if (hashtable3[sR_UID] == null)
			{
				string filterExpression2 = string.Concat("SR_UID = '", sR_UID, "'");
				DataRow[] array2 = statusReportsDataSet.Reports.Select(filterExpression2);
				if (array2.Length == 1)
				{
					hashtable3[sR_UID] = (string)array2[0]["SR_NAME"];
				}
			}
			string filterExpression3 = string.Concat("SR_UID = '", sR_UID, "' AND RES_UID = '", sR_REQ_RECEIVER_RES_UID, "'");
			DataRow[] array3 = statusReportsDataSet.Responses.Select(filterExpression3);
			DataRow[] array4 = array3;
			foreach (DataRow dataRow2 in array4)
			{
				DateTime dateTime = (DateTime)dataRow2["SR_RESP_PERIOD_START_DATE"];
				DateTime dateTime2 = (DateTime)dataRow2["SR_RESP_PERIOD_FINISH_DATE"];
				SrPeriod srPeriod = new SrPeriod(dateTime.Ticks, dateTime2.Ticks);
				int num = arrayList.BinarySearch(srPeriod);
				if (num >= 0)
				{
					arrayList.RemoveAt(num);
				}
			}
			foreach (SrPeriod item in arrayList)
			{
				if (CheckDate(checkTime, dataRow, item))
				{
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3["ResourceUID"] = sR_REQ_RECEIVER_RES_UID;
					dataRow3["REMINDER_UID"] = dataRow["REMINDER_UID"];
					dataRow3["SR_UID"] = sR_UID;
					dataRow3["SR_NAME"] = hashtable3[sR_UID];
					dataRow3["SR_RESP_PERIOD_START_DATE"] = item.Start;
					dataRow3["SR_RESP_PERIOD_FINISH_DATE"] = item.End;
					dataTable.Rows.Add(dataRow3);
				}
			}
		}
		return dataSet;
	}

	private DataSet ProcessMgrSRReminder(DateTime checkTime, Guid reminderUID, string strReminderSProc)
	{
		DataSet dataSet = new DataSet();
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.Notifications.RunSRReminderSProc(checkTime, strReminderSProc);
		DataSet allSubscribers = _context.Dal.Operational.Notifications.GetAllSubscribers(reminderUID, checkTime);
		DataTable dataTable = SetupMgrSRDataTable();
		dataSet.Tables.Add(dataTable);
		Hashtable hashtable = new Hashtable();
		foreach (StatusReportsDataSet.ReportsRow report in statusReportsDataSet.Reports)
		{
			Guid sR_UID = report.SR_UID;
			Guid sR_MGR_RES_UID = report.SR_MGR_RES_UID;
			DataRow dataRow;
			if (hashtable[sR_MGR_RES_UID] == null)
			{
				string filterExpression = "RES_UID ='" + sR_MGR_RES_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'";
				DataRow[] array = allSubscribers.Tables[0].Select(filterExpression);
				dataRow = array[0];
			}
			else
			{
				dataRow = (DataRow)hashtable[sR_MGR_RES_UID];
			}
			if (dataRow == null)
			{
				return dataSet;
			}
			ArrayList frequencyPeriods = GetFrequencyPeriods(statusReportsDataSet, sR_UID);
			string filterExpression2 = string.Concat("SR_UID = '", sR_UID, "'");
			DataRow[] array2 = statusReportsDataSet.Requests.Select(filterExpression2);
			DataRow[] array3 = array2;
			foreach (DataRow dataRow2 in array3)
			{
				Guid guid = (Guid)dataRow2["SR_REQ_RECEIVER_RES_UID"];
				ArrayList arrayList = new ArrayList(frequencyPeriods);
				string filterExpression3 = string.Concat("SR_UID = '", sR_UID, "' AND RES_UID = '", guid, "'");
				DataRow[] array4 = statusReportsDataSet.Responses.Select(filterExpression3);
				DataRow[] array5 = array4;
				foreach (DataRow dataRow3 in array5)
				{
					SrPeriod srPeriod = new SrPeriod(((DateTime)dataRow3["SR_RESP_PERIOD_START_DATE"]).Ticks, ((DateTime)dataRow3["SR_RESP_PERIOD_FINISH_DATE"]).Ticks);
					int num = arrayList.BinarySearch(srPeriod);
					if (num >= 0)
					{
						arrayList.RemoveAt(num);
					}
				}
				foreach (SrPeriod item in arrayList)
				{
					if (CheckDate(checkTime, dataRow, item))
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4["ManagerUID"] = sR_MGR_RES_UID;
						dataRow4["TeamMemberUID"] = guid;
						dataRow4["RES_NAME"] = report.RES_NAME;
						dataRow4["TeamMemberName"] = (string)dataRow2["RES_NAME"];
						dataRow4["RECIPIENT_TYPE"] = dataRow["RECIPIENT_TYPE"];
						dataRow4["SR_UID"] = sR_UID;
						dataRow4["SR_NAME"] = report.SR_NAME;
						dataRow4["REMINDER_UID"] = dataRow["REMINDER_UID"];
						dataRow4["SR_RESP_PERIOD_START_DATE"] = item.Start;
						dataRow4["SR_RESP_PERIOD_FINISH_DATE"] = item.End;
						dataTable.Rows.Add(dataRow4);
					}
				}
			}
		}
		return dataSet;
	}
}
