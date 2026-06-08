using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class NotificationData : ISerializable
{
	private Guid m_notificationTypeUid;

	private Guid m_emailTypeUid;

	private Guid m_recipientResourcesUid;

	private int m_resourceEmailLanguageId;

	private bool m_fIsInDumpMode;

	private bool m_fIsSettingQTMode;

	private string m_strSubjectLine;

	private string m_strData;

	private XmlBuilder m_xmlBuilder;

	public Guid NotificationTypeUid => m_notificationTypeUid;

	public Guid EmailTypeUid => m_emailTypeUid;

	public bool IsInDumpMode => m_fIsInDumpMode;

	public bool IsSettingQTMode => m_fIsSettingQTMode;

	public string SubjectLine
	{
		get
		{
			return m_strSubjectLine;
		}
		set
		{
			m_strSubjectLine = value;
		}
	}

	public XmlBuilder XmlBuilder => m_xmlBuilder;

	public NotificationData(NotificationTestData notificationTestData, Guid recipientResourcesUid, IPlatformContext pltformContext, Guid notificationTypeUid, Guid emailTypeUid)
	{
		m_recipientResourcesUid = recipientResourcesUid;
		if (notificationTestData != null)
		{
			m_resourceEmailLanguageId = ((notificationTestData.EmailLanguageId < 0) ? pltformContext.Dal.Operational.Notifications.GetResourceEmailLanguageId(recipientResourcesUid) : notificationTestData.EmailLanguageId);
			m_fIsInDumpMode = notificationTestData.IsInDumpMode;
			m_fIsSettingQTMode = notificationTestData.IsSettingQTMode;
		}
		else
		{
			m_resourceEmailLanguageId = pltformContext.Dal.Operational.Notifications.GetResourceEmailLanguageId(recipientResourcesUid);
		}
		m_notificationTypeUid = notificationTypeUid;
		m_emailTypeUid = emailTypeUid;
		m_strSubjectLine = "";
		m_xmlBuilder = new XmlBuilder(pltformContext, m_resourceEmailLanguageId);
		m_xmlBuilder.AddStringAttribute("notificationTypeUid", m_notificationTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		m_xmlBuilder.AddStringAttribute("emailTypeUid", m_emailTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		m_xmlBuilder.AddStringAttribute("typeName", GetType().Name);
		m_xmlBuilder.AddStringAttribute("recipientUid", recipientResourcesUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		m_xmlBuilder.AddStringAttribute("lcid", m_resourceEmailLanguageId.ToString());
	}

	protected NotificationData(SerializationInfo info, StreamingContext context)
	{
		m_notificationTypeUid = new Guid(info.GetString("NotificationTypeUid"));
		m_emailTypeUid = new Guid(info.GetString("EmailTypeUid"));
		m_fIsInDumpMode = info.GetBoolean("DumpMode");
		m_fIsSettingQTMode = info.GetBoolean("SettingQTMode");
		m_recipientResourcesUid = new Guid(info.GetString("To"));
		m_resourceEmailLanguageId = info.GetInt32("EmailLcid");
		m_strData = info.GetString("Data");
		m_xmlBuilder = new XmlBuilder(null, m_strData, m_resourceEmailLanguageId);
		m_strSubjectLine = info.GetString("Subject");
	}

	public void SetLocaleFromRegionalSettings(IPlatformContext context)
	{
		m_xmlBuilder = new XmlBuilder(context, m_strData, m_resourceEmailLanguageId);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("NotificationTypeUid", m_notificationTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		info.AddValue("EmailTypeUid", m_emailTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		info.AddValue("DumpMode", m_fIsInDumpMode);
		info.AddValue("SettingQTMode", m_fIsSettingQTMode);
		info.AddValue("To", GetRecipient());
		info.AddValue("EmailLcid", GetResourceEmailLcid());
		info.AddValue("Data", m_xmlBuilder.GetXmlDocument().InnerXml);
		info.AddValue("Subject", m_strSubjectLine);
	}

	internal virtual void PrepareSubject(string strSubject)
	{
		m_strSubjectLine = strSubject;
	}

	public Guid GetRecipient()
	{
		return m_recipientResourcesUid;
	}

	public int GetResourceEmailLcid()
	{
		return m_resourceEmailLanguageId;
	}

	public void ResetRecipient()
	{
		m_recipientResourcesUid = Guid.Empty;
	}

	public bool HasRecipient()
	{
		return m_recipientResourcesUid != Guid.Empty;
	}

	public XmlDocument GetXmlDocument()
	{
		return m_xmlBuilder.GetXmlDocument();
	}

	internal static string DBValueToString(object dbValue)
	{
		if (dbValue == DBNull.Value)
		{
			return "N/A";
		}
		return dbValue.ToString();
	}

	internal static DateTime DBValueToDateTime(object dbValue)
	{
		if (dbValue == DBNull.Value)
		{
			return DateTime.MinValue;
		}
		return (DateTime)dbValue;
	}

	internal static decimal DBValueToDecimal(object dbValue)
	{
		if (dbValue == DBNull.Value)
		{
			return decimal.MinValue;
		}
		return (decimal)dbValue;
	}

	internal static double DBValueToDouble(object dbValue)
	{
		if (dbValue == DBNull.Value)
		{
			return double.MinValue;
		}
		return System.Convert.ToDouble(dbValue);
	}
}
