using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class JobReportBase : DisposableListItemWrapper
{
	internal static class FieldNames
	{
		internal const string ReportType = "ReportType";

		internal const string JobIdGuid = "JobId_Guid";

		internal const string JobTitle = "Title";

		internal const string StartTime = "StartTime";

		internal const string EndTime = "EndTime";

		internal const string Status = "Status";

		internal const string StatusMessage = "StatusMessage";

		internal const string ErrorsAndWarnings = "ErrorsAndWarnings";

		internal const string ExportedObjectCount = "ExportedObjectCount";

		internal const string ImportedObjectCount = "ImportedObjectCount";

		internal const string UseCompression = "UseCompression";

		internal const string ContentSize = "ContentSize";

		internal const string MessageCount = "MessageCount";

		internal const string WarningCount = "WarningCount";

		internal const string ErrorCount = "ErrorCount";
	}

	internal static class DeprecatedFieldNames
	{
		internal const string JobId = "JobId";
	}

	internal const int MaxNumberOfVisibleMessages = 100;

	internal const string AttachedFileName = "Report.xml";

	private const string ContentSizeSetProperty = "ContentSizeSet";

	private SPListItem jobReportItem;

	private Collection<ReportMessage> reportMessages;

	private bool isNewlyCreated;

	private bool messagesUpdated;

	private JobReportHelper helper;

	internal override SPListItem ListItem => jobReportItem;

	public JobReportType ReportType
	{
		get
		{
			return (JobReportType)Enum.Parse(typeof(JobReportType), ((SPItem)jobReportItem)["ReportType"].ToString(), ignoreCase: true);
		}
		internal set
		{
			((SPItem)jobReportItem)["ReportType"] = (int)value;
		}
	}

	public Guid JobId
	{
		get
		{
			return new Guid(((SPItem)jobReportItem)["JobId_Guid"].ToString());
		}
		private set
		{
			((SPItem)jobReportItem)["JobId_Guid"] = value;
			((SPItem)jobReportItem)["Title"] = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			object obj = ((SPItem)jobReportItem)["StartTime"];
			if (obj != null)
			{
				return (DateTime)obj;
			}
			return DateTime.MinValue;
		}
		internal set
		{
			if (value.Equals(DateTime.MinValue))
			{
				((SPItem)jobReportItem)["StartTime"] = null;
			}
			else
			{
				((SPItem)jobReportItem)["StartTime"] = value;
			}
		}
	}

	public DateTime EndTime
	{
		get
		{
			object obj = ((SPItem)jobReportItem)["EndTime"];
			if (obj != null)
			{
				return (DateTime)obj;
			}
			return DateTime.MinValue;
		}
		internal set
		{
			if (value.Equals(DateTime.MinValue))
			{
				((SPItem)jobReportItem)["EndTime"] = null;
			}
			else
			{
				((SPItem)jobReportItem)["EndTime"] = value;
			}
		}
	}

	internal int GenericStatus
	{
		get
		{
			return int.Parse(((SPItem)jobReportItem)["Status"].ToString(), NumberStyles.Number, CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)jobReportItem)["Status"] = value;
		}
	}

	public string StatusMessage
	{
		get
		{
			object obj = ((SPItem)jobReportItem)["StatusMessage"];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}
		internal set
		{
			((SPItem)jobReportItem)["StatusMessage"] = value;
		}
	}

	public int ExportedObjectCount
	{
		get
		{
			return int.Parse(((SPItem)jobReportItem)["ExportedObjectCount"].ToString(), NumberStyles.Number, CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)jobReportItem)["ExportedObjectCount"] = value;
		}
	}

	public int ImportedObjectCount
	{
		get
		{
			return int.Parse(((SPItem)jobReportItem)["ImportedObjectCount"].ToString(), NumberStyles.Number, CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)jobReportItem)["ImportedObjectCount"] = value;
		}
	}

	public int MessageCount
	{
		get
		{
			object obj = ((SPItem)jobReportItem)["MessageCount"];
			string text = null;
			if (obj != null)
			{
				text = obj.ToString();
			}
			if (obj == null || string.IsNullOrEmpty(text))
			{
				return ReportMessages.Count;
			}
			return int.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)jobReportItem)["MessageCount"] = value;
		}
	}

	public int WarningCount
	{
		get
		{
			object obj = ((SPItem)jobReportItem)["WarningCount"];
			string text = null;
			if (obj != null)
			{
				text = obj.ToString();
			}
			if (obj == null || string.IsNullOrEmpty(text))
			{
				int num = 0;
				{
					foreach (ReportMessage reportMessage in ReportMessages)
					{
						if (reportMessage.Severity == MessageSeverity.Warning)
						{
							num = checked(num + 1);
						}
					}
					return num;
				}
			}
			return int.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)jobReportItem)["WarningCount"] = value;
		}
	}

	public int ErrorCount
	{
		get
		{
			object obj = ((SPItem)jobReportItem)["ErrorCount"];
			string text = null;
			if (obj != null)
			{
				text = obj.ToString();
			}
			if (obj == null || string.IsNullOrEmpty(text))
			{
				int num = 0;
				{
					foreach (ReportMessage reportMessage in ReportMessages)
					{
						if (reportMessage.Severity == MessageSeverity.Error)
						{
							num = checked(num + 1);
						}
					}
					return num;
				}
			}
			return int.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
		}
		set
		{
			((SPItem)jobReportItem)["ErrorCount"] = value;
		}
	}

	public Collection<ReportMessage> ReportMessages
	{
		get
		{
			if (reportMessages == null)
			{
				SPFile attachmentMessageFile = AttachmentMessageFile;
				if (attachmentMessageFile != null)
				{
					MemoryStream memoryStream = null;
					try
					{
						memoryStream = new MemoryStream(attachmentMessageFile.OpenBinary());
						if (memoryStream != null)
						{
							reportMessages = CommonUtilities.DeserializeObjectFromXmlStream<Collection<ReportMessage>>(memoryStream);
						}
					}
					finally
					{
						if (memoryStream != null)
						{
							memoryStream.Close();
							memoryStream.Dispose();
						}
					}
				}
				if (reportMessages == null)
				{
					reportMessages = new Collection<ReportMessage>();
				}
			}
			return reportMessages;
		}
	}

	internal SPFile AttachmentMessageFile
	{
		get
		{
			if (jobReportItem.Attachments != null && jobReportItem.Attachments.Count > 0)
			{
				string attachmentFileUrl = AttachmentFileUrl;
				SPFile file = ListItem.Web.GetFile(attachmentFileUrl);
				if (file.Exists)
				{
					return file;
				}
			}
			return null;
		}
	}

	internal JobReportHelper ReportHelper
	{
		set
		{
			helper = value;
		}
	}

	internal string AttachmentFileUrl => ListItem.Attachments.UrlPrefix + "Report.xml";

	internal Collection<ReportMessage> VisibleReportMessages
	{
		get
		{
			Collection<ReportMessage> collection = new Collection<ReportMessage>();
			if (ReportMessages != null)
			{
				int num = ((ReportMessages.Count > 100) ? 100 : ReportMessages.Count);
				for (int i = 0; i < num; i = checked(i + 1))
				{
					collection.Add(ReportMessages[i]);
				}
			}
			return collection;
		}
	}

	public bool UseCompression
	{
		get
		{
			object fieldValue = ((SPItem)jobReportItem)["UseCompression"];
			return Store.GetBooleanFromWssBooleanFieldValue(fieldValue);
		}
		set
		{
			((SPItem)jobReportItem)["UseCompression"] = Store.GetWssBooleanFieldValueFromBoolean(value);
		}
	}

	public long ContentSize
	{
		get
		{
			long result = 0L;
			if (((SPItem)jobReportItem)["ContentSize"] != null)
			{
				result = long.Parse(((SPItem)jobReportItem)["ContentSize"].ToString(), NumberStyles.Number, CultureInfo.InvariantCulture);
			}
			return result;
		}
		set
		{
			((SPItem)jobReportItem)["ContentSize"] = value.ToString(CultureInfo.InvariantCulture);
			CommonUtilities.SetIntProperty(jobReportItem.Properties, "ContentSizeSet", 1);
		}
	}

	internal bool IsContentSizeSet
	{
		get
		{
			if (1 != CommonUtilities.GetIntProperty(jobReportItem.Properties, "ContentSizeSet", 0))
			{
				return !jobReportItem.Properties.ContainsKey("ContentSizeSet");
			}
			return true;
		}
	}

	internal override void Initialize(SPListItem jobReportItem)
	{
		Initialize(jobReportItem, isNewlyCreated: false);
	}

	internal override void Initialize(SPListItem jobReportItem, bool isNewlyCreated)
	{
		CommonUtilities.ConfirmNotNull(jobReportItem, "jobReportItem");
		this.jobReportItem = jobReportItem;
		this.isNewlyCreated = isNewlyCreated;
		if (this.isNewlyCreated)
		{
			CommonUtilities.SetIntProperty(this.jobReportItem.Properties, "ContentSizeSet", 0);
		}
	}

	internal virtual void Initialize(JobReportType reportType, Guid jobId, SPListItem jobReportItem, bool isNewlyCreated)
	{
		ULS.SendTraceTag(913322097u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "JobtReport.Initialize(): Begin.");
		Initialize(jobReportItem, isNewlyCreated);
		if (this.isNewlyCreated)
		{
			ReportType = reportType;
			StartTime = DateTime.UtcNow;
			JobId = jobId;
			GenericStatus = 0;
			ExportedObjectCount = 0;
			ImportedObjectCount = 0;
			StatusMessage = string.Empty;
		}
		ULS.SendTraceTag(913322098u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "JobtReport.Initialize(): End.");
	}

	internal JobReportBase()
	{
	}

	internal abstract void Validate();

	internal void Update()
	{
		ULS.SendTraceTag(846684471u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "JobReportBase.Update(): Begin. JobId: '{0}'", JobId.ToString());
		Validate();
		((SPItem)jobReportItem).Update();
		if (messagesUpdated)
		{
			MemoryStream memoryStream = null;
			XmlTextWriter xmlTextWriter = null;
			try
			{
				memoryStream = new MemoryStream();
				xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
				CommonUtilities.SerializeObjectToXmlStream(ReportMessages, xmlTextWriter);
				if (AttachmentMessageFile != null)
				{
					AttachmentMessageFile.SaveBinary((Stream)memoryStream);
				}
				else
				{
					jobReportItem.Attachments.AddNow("Report.xml", memoryStream.ToArray());
				}
			}
			finally
			{
				if (xmlTextWriter != null)
				{
					xmlTextWriter.Close();
					xmlTextWriter = null;
				}
				memoryStream = null;
			}
		}
		ULS.SendTraceTag(846684472u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "JobReportBase.Update(): End. JobId: '{0}'", JobId.ToString());
	}

	internal void UpdateAll()
	{
		ULS.SendTraceTag(930046259u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "JobReportBase.UpdateAll(): Begin. JobId: '{0}'", JobId.ToString());
		Update();
		if (helper != null && helper.Initialized)
		{
			helper.CloseFile();
			SPFile attachmentMessageFile = AttachmentMessageFile;
			helper.MergeFile(attachmentMessageFile);
			ULS.SendTraceTag(930046261u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "JobReportBase.UpdateAll(): End. JobId: '{0}'", JobId.ToString());
		}
	}

	internal void AddReportMessage(MessageSeverity severity, DateTime time, string phase, string title, string description, string objectName, string recommendation)
	{
		ReportMessage reportMessage = new ReportMessage();
		reportMessage.Title = title;
		reportMessage.Description = description;
		reportMessage.ObjectName = objectName;
		reportMessage.Phase = phase;
		reportMessage.Recommendation = recommendation;
		reportMessage.Severity = severity;
		reportMessage.Time = time;
		AddReportMessage(reportMessage);
	}

	internal void AddReportMessage(ReportMessage reportMessage)
	{
		CommonUtilities.ConfirmNotNull(reportMessage, "reportMessage");
		checked
		{
			MessageCount++;
			if (reportMessage.Severity == MessageSeverity.Warning)
			{
				WarningCount++;
			}
			else if (reportMessage.Severity == MessageSeverity.Error)
			{
				ErrorCount++;
			}
			if (helper == null)
			{
				ReportMessages.Add(reportMessage);
				messagesUpdated = true;
			}
			else if (ReportMessages.Count < 100)
			{
				ReportMessages.Add(reportMessage);
				messagesUpdated = true;
			}
			else if (!helper.Initialized)
			{
				helper.Initialize();
				helper.Serialize(reportMessage);
			}
			else
			{
				helper.Serialize(reportMessage);
			}
		}
	}
}
