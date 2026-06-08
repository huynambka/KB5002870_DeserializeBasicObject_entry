using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListPayload
{
	private const string RootXml = "<Payload />";

	private const string DatabaseNameXmlName = "DatabaseName";

	private const string AppInstanceIdXmlName = "AppInstanceId";

	private const string SiteIdXmlName = "SiteId";

	private const string WebIdXmlName = "WebId";

	private const string SubsiteNameXmlName = "SubsiteName";

	private const string StatusXmlName = "Status";

	private const string EmailXmlName = "Email";

	internal string DatabaseName { get; private set; }

	internal Guid AppInstanceId { get; private set; }

	internal Guid SiteId { get; private set; }

	internal Guid WebId { get; private set; }

	internal string SubsiteName { get; private set; }

	internal ExportToSharePointListStatus Status { get; set; }

	internal string Email { get; private set; }

	internal bool PayloadInError { get; private set; }

	internal ExportToSharePointListPayload(string databaseName, Guid appInstanceId, Guid siteId, Guid webId, string subsiteName, string email, ExportToSharePointListStatus status)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-WorkItemPayload-SetPayloadObject", TaggingUtilities.ReserveTag(21549378u), TaggingUtilities.ReserveTag(21549379u), TaggingUtilities.ReserveTag(21549380u), (SPLogType)0);
		DatabaseName = databaseName;
		AppInstanceId = appInstanceId;
		SiteId = siteId;
		WebId = webId;
		SubsiteName = subsiteName;
		Status = status;
		Email = email;
		bool flag = ValidatePayload();
		LogPayload("ctor ExportToSharePointListPayload");
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			["DatabaseName"] = databaseName,
			["AppInstanceId"] = appInstanceId,
			["SiteId"] = siteId,
			["WebId"] = webId,
			["SubsiteName"] = subsiteName,
			["Status"] = status.ToString(),
			["Email"] = email
		};
		if (flag)
		{
			sPReliabilityMonitor.Success(properties);
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure("Invalid information found in Payload", properties);
		}
	}

	internal ExportToSharePointListPayload(string textPayload)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-WorkItemPayload-LoadPayloadObject", TaggingUtilities.ReserveTag(22062105u), TaggingUtilities.ReserveTag(22062106u), TaggingUtilities.ReserveTag(22062107u), (SPLogType)0);
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "LoadWorkItem");
		XmlDocument doc = new XmlDocument();
		if (LoadXml(textPayload, doc))
		{
			Deserialize(doc);
			bool flag = ValidatePayload();
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				["DatabaseName"] = DatabaseName,
				["AppInstanceId"] = AppInstanceId,
				["SiteId"] = SiteId,
				["WebId"] = WebId,
				["SubsiteName"] = SubsiteName,
				["Status"] = Status.ToString(),
				["Email"] = Email
			};
			if (!flag)
			{
				monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
				sPReliabilityMonitor.Success(properties);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure("Invalid information found in Payload", properties);
			}
		}
		else
		{
			PayloadInError = true;
			sPReliabilityMonitor.UnexpectedFailure("Unable to load Payload Xml");
		}
		LogPayload("ctor ExportToSharePointListPayload");
	}

	internal string Serialize()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "SerializePayload");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
		string text = string.Empty;
		try
		{
			ULS.SendTraceTag(20809691u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.Serialize. Start to serialize Payload into XML");
			LogPayload("ExportToSharePointListPayload.Serialize");
			XmlDocument xmlDocument = new XmlDocument();
			LoadXml("<Payload />", xmlDocument);
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlElement xmlElement = xmlDocument.CreateElement("DatabaseName");
			xmlElement.InnerText = DatabaseName;
			documentElement.AppendChild(xmlElement);
			xmlElement = xmlDocument.CreateElement("AppInstanceId");
			xmlElement.InnerText = AppInstanceId.ToString();
			documentElement.AppendChild(xmlElement);
			xmlElement = xmlDocument.CreateElement("SiteId");
			xmlElement.InnerText = SiteId.ToString();
			documentElement.AppendChild(xmlElement);
			xmlElement = xmlDocument.CreateElement("WebId");
			xmlElement.InnerText = WebId.ToString();
			documentElement.AppendChild(xmlElement);
			xmlElement = xmlDocument.CreateElement("SubsiteName");
			xmlElement.InnerText = SubsiteName;
			documentElement.AppendChild(xmlElement);
			xmlElement = xmlDocument.CreateElement("Status");
			xmlElement.InnerText = Status.ToString();
			documentElement.AppendChild(xmlElement);
			if (!string.IsNullOrEmpty(Email))
			{
				xmlElement = xmlDocument.CreateElement("Email");
				xmlElement.InnerText = Email;
				documentElement.AppendChild(xmlElement);
			}
			text = xmlDocument.InnerXml;
			ULS.SendTraceTag(20809692u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.Serialize. Finish serializing Payload into XML: {0}", text);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20809693u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListPayload.Serialize. Failed to serialize the object into XML with exception.");
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		return text;
	}

	internal void Deserialize(XmlDocument doc)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "DeserializePayload");
		try
		{
			ULS.SendTraceTag(20809694u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.Deserialize. Start to parse Payload XML into Payload object");
			DatabaseName = doc.GetElementsByTagName("DatabaseName")[0].InnerText;
			monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
			if (!Guid.TryParse(doc.GetElementsByTagName("AppInstanceId")[0].InnerText, out var result))
			{
				result = Guid.Empty;
			}
			AppInstanceId = result;
			if (!Guid.TryParse(doc.GetElementsByTagName("SiteId")[0].InnerText, out var result2))
			{
				result2 = Guid.Empty;
			}
			SiteId = result2;
			if (!Guid.TryParse(doc.GetElementsByTagName("WebId")[0].InnerText, out var result3))
			{
				result3 = Guid.Empty;
			}
			WebId = result3;
			SubsiteName = doc.GetElementsByTagName("SubsiteName")[0].InnerText;
			if (!Enum.TryParse<ExportToSharePointListStatus>(doc.GetElementsByTagName("Status")[0].InnerText, out var result4))
			{
				result4 = ExportToSharePointListStatus.Unknown;
			}
			Status = result4;
			string email = string.Empty;
			XmlNodeList elementsByTagName = doc.GetElementsByTagName("Email");
			if (elementsByTagName != null && elementsByTagName.Count > 0)
			{
				email = doc.GetElementsByTagName("Email")[0].InnerText;
			}
			Email = email;
			ValidatePayload();
			ULS.SendTraceTag(20809695u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListPayload.Deserialize. Finish parsing Payload XML into Payload object.");
			LogPayload("ExportToSharePointListPayload.Deserialize");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20809696u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListPayload.Deserialize. Failed to parse Payload XML into Payload object with exception.");
			monitoredScopeToLogResponseData.AppendNote("FailedDeserializeXml", doc.InnerXml);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			PayloadInError = true;
		}
	}

	internal bool ValidatePayload()
	{
		if (AppInstanceId == Guid.Empty || string.IsNullOrWhiteSpace(DatabaseName) || SiteId == Guid.Empty || WebId == Guid.Empty || string.IsNullOrWhiteSpace(SubsiteName) || Status == ExportToSharePointListStatus.Unknown)
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "InvalidPayload");
			LogPayload("ExportToSharePointListPayload.ValidatePayload");
			ULS.SendTraceTag(20809697u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListPayload.ValidatePayload. Found Payload in wrong state.");
			monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
			monitoredScopeToLogResponseData.AppendNote("InvalidPayloadAppInstanceId", AppInstanceId.ToString());
			monitoredScopeToLogResponseData.AppendNote("InvalidPayloadSiteId", SiteId.ToString());
			monitoredScopeToLogResponseData.AppendNote("InvalidPayloadWebId", WebId.ToString());
			monitoredScopeToLogResponseData.AppendNote("InvalidPayloadSubsiteName", SubsiteName);
			monitoredScopeToLogResponseData.AppendNote("InvalidPayloadStatus", Status.ToString());
			PayloadInError = true;
		}
		else
		{
			PayloadInError = false;
		}
		return PayloadInError;
	}

	internal void LogPayload(string callerName)
	{
		if (string.IsNullOrEmpty(callerName))
		{
			callerName = "ExportToSharePointListPayload.LogPayload";
		}
		ULS.SendTraceTag(20809698u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0}. AppInstanceId '{1}', DatabaseName '{2}' SiteId '{3}' WebId '{4}' SubsiteName '{5}' Status '{6}' Email '{7}' PayloadInError '{8}'.", callerName, AppInstanceId, DatabaseName, SiteId, WebId, SubsiteName, Status, Email, PayloadInError);
	}

	internal static bool LoadXml(string xml, XmlDocument doc)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.ManageWorkItem, "LoadPayload");
		try
		{
			ULS.SendTraceTag(20809699u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListPayload.LoadXml. Start to load Payload XML to XmlDocument object. XML: {0}", xml);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.CloseInput = true;
			using (XmlReader reader = XmlReader.Create(new StringReader(xml), xmlReaderSettings))
			{
				doc.Load(reader);
			}
			ULS.SendTraceTag(20809728u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListPayload.LoadXml. Succeeded loading Payload XML to XmlDocument object.");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20809729u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListPayload.LoadXml. Failed to load Payload XML into XmlDocument object with exception.");
			monitoredScopeToLogResponseData.AppendNote("FailedLoadXml", xml);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			return false;
		}
	}
}
