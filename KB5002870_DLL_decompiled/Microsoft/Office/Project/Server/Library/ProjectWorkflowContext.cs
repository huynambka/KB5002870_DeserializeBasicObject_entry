using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(false)]
[Serializable]
public class ProjectWorkflowContext : SPAutoSerializingObject, ISerializable, ITextConvCultureProvider
{
	[Persisted]
	private Guid projectUid;

	[Persisted]
	private Guid proxyUserUid;

	[Persisted]
	private string proxyUserAccount;

	[Persisted]
	private bool proxyUserWindows;

	[Persisted]
	private string languageCultureName;

	[Persisted]
	private string localeCultureName;

	[Persisted]
	private bool skipToStage;

	[Persisted]
	private Guid stageUid;

	[Persisted]
	private Guid enterpriseProjectTypeUid;

	[Persisted]
	private string enterpriseProjectTypeName;

	public Guid ProjectUid => projectUid;

	public Guid ProxyUserUid => proxyUserUid;

	public string ProxyUserAccount => proxyUserAccount;

	public bool ProxyUserWindows => proxyUserWindows;

	public bool SkipToStage
	{
		get
		{
			return skipToStage;
		}
		set
		{
			skipToStage = value;
		}
	}

	public Guid StageUid
	{
		get
		{
			return stageUid;
		}
		set
		{
			stageUid = value;
		}
	}

	public Guid EnterpriseProjectTypeUid => enterpriseProjectTypeUid;

	public string EnterpriseProjectTypeName => enterpriseProjectTypeName;

	public CultureInfo LanguageCulture => CultureInfo.GetCultureInfo(languageCultureName);

	public CultureInfo LocaleCulture => CultureInfo.GetCultureInfo(localeCultureName);

	public ProjectWorkflowContext()
	{
	}

	protected ProjectWorkflowContext(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((SPAutoSerializingObject)this).GetObjectData(info, context);
	}

	public ProjectWorkflowContext(Guid projUid, Guid proxyUid, string proxyAcct, bool isWindows, string languageCultureNm, string localeCultureNm, bool skip, Guid stageuid, Guid eptUid, string eptName)
	{
		projectUid = projUid;
		proxyUserUid = proxyUid;
		proxyUserAccount = proxyAcct;
		proxyUserWindows = isWindows;
		languageCultureName = languageCultureNm;
		localeCultureName = localeCultureNm;
		skipToStage = skip;
		stageUid = stageuid;
		enterpriseProjectTypeUid = eptUid;
		enterpriseProjectTypeName = eptName;
	}

	public string SerializeToXml()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("ProjectWorkflowContext");
		xmlDocument.AppendChild(xmlElement);
		XmlNode xmlNode = xmlDocument.CreateElement("ProjectUid");
		xmlNode.InnerText = projectUid.ToString("D");
		xmlElement.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateElement("ProxyUserUid");
		xmlNode2.InnerText = ProxyUserUid.ToString("D");
		xmlElement.AppendChild(xmlNode2);
		XmlNode xmlNode3 = xmlDocument.CreateElement("ProxyUserAccount");
		xmlNode3.InnerText = ProxyUserAccount;
		xmlElement.AppendChild(xmlNode3);
		XmlNode xmlNode4 = xmlDocument.CreateElement("ProxyUserWindows");
		xmlNode4.InnerText = (proxyUserWindows ? "1" : "0");
		xmlElement.AppendChild(xmlNode4);
		XmlNode xmlNode5 = xmlDocument.CreateElement("LanguageCultureName");
		xmlNode5.InnerText = languageCultureName;
		xmlElement.AppendChild(xmlNode5);
		XmlNode xmlNode6 = xmlDocument.CreateElement("LocaleCultureName");
		xmlNode6.InnerText = localeCultureName;
		xmlElement.AppendChild(xmlNode6);
		XmlNode xmlNode7 = xmlDocument.CreateElement("SkipToStage");
		xmlNode7.InnerText = (skipToStage ? "1" : "0");
		xmlElement.AppendChild(xmlNode7);
		XmlNode xmlNode8 = xmlDocument.CreateElement("StageUid");
		xmlNode8.InnerText = stageUid.ToString("D");
		xmlElement.AppendChild(xmlNode8);
		XmlNode xmlNode9 = xmlDocument.CreateElement("EnterpriseProjectTypeUid");
		xmlNode9.InnerText = enterpriseProjectTypeUid.ToString("D");
		xmlElement.AppendChild(xmlNode9);
		XmlNode xmlNode10 = xmlDocument.CreateElement("EnterpriseProjectTypeName");
		xmlNode10.InnerText = EnterpriseProjectTypeName;
		xmlElement.AppendChild(xmlNode10);
		return xmlDocument.InnerXml;
	}

	public static ProjectWorkflowContext ParseXml(string xmlInput)
	{
		try
		{
			XmlDocument doc = GeneralUtility.StringToXMLDoc(xmlInput);
			string xmlNode = GetXmlNode(doc, "ProjectWorkflowContext/ProjectUid");
			Guid projUid = new Guid(xmlNode);
			xmlNode = GetXmlNode(doc, "ProjectWorkflowContext/ProxyUserUid");
			Guid proxyUid = new Guid(xmlNode);
			string xmlNode2 = GetXmlNode(doc, "ProjectWorkflowContext/ProxyUserAccount");
			xmlNode = GetXmlNode(doc, "ProjectWorkflowContext/ProxyUserWindows");
			bool isWindows = string.Compare(xmlNode, "1", StringComparison.OrdinalIgnoreCase) == 0;
			string xmlNode3 = GetXmlNode(doc, "ProjectWorkflowContext/LanguageCultureName");
			string xmlNode4 = GetXmlNode(doc, "ProjectWorkflowContext/LocaleCultureName");
			xmlNode = GetXmlNode(doc, "ProjectWorkflowContext/SkipToStage");
			bool skip = string.Compare(xmlNode, "1", StringComparison.OrdinalIgnoreCase) == 0;
			xmlNode = GetXmlNode(doc, "ProjectWorkflowContext/StageUid");
			Guid stageuid = new Guid(xmlNode);
			xmlNode = GetXmlNode(doc, "ProjectWorkflowContext/EnterpriseProjectTypeUid");
			Guid eptUid = new Guid(xmlNode);
			string xmlNode5 = GetXmlNode(doc, "ProjectWorkflowContext/EnterpriseProjectTypeName");
			return new ProjectWorkflowContext(projUid, proxyUid, xmlNode2, isWindows, xmlNode3, xmlNode4, skip, stageuid, eptUid, xmlNode5);
		}
		catch (XmlException innerException)
		{
			throw new InvalidOperationException("Invalid Project Workflow Context", innerException);
		}
	}

	private static string GetXmlNode(XmlDocument doc, string path)
	{
		XmlNode xmlNode = doc.SelectSingleNode(path);
		if (path == null)
		{
			throw new ArgumentNullException(path);
		}
		return xmlNode.InnerText;
	}
}
