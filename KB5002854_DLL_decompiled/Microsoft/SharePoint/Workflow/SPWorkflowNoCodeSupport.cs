using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowNoCodeSupport
{
	private static readonly Guid UsePathKillSwitch = new Guid("5E18C12A-967D-4690-9060-A41F7151598E");

	internal SPWorkflowNoCodeSupport()
	{
	}

	internal static byte[] LoadWorkflowBytes(SPWeb web, Guid docLibID, int fileID, int fileVer)
	{
		int userid;
		return LoadWorkflowBytes(web, docLibID, fileID, fileVer, out userid);
	}

	internal static byte[] LoadWorkflowFallbackBytes(SPWeb web, Guid docLibID, int fileID)
	{
		int userid;
		return LoadWorkflowBytes(web, docLibID, fileID, 0, fallback: true, out userid);
	}

	internal static byte[] LoadWorkflowBytes(SPWeb web, Guid docLibID, int fileID, int fileVer, out int userid)
	{
		return LoadWorkflowBytes(web, docLibID, fileID, fileVer, fallback: false, out userid);
	}

	internal static byte[] LoadWorkflowBytes(SPWeb web, Guid docLibID, int fileID, int fileVer, bool fallback, out int userid)
	{
		byte[] retVal = null;
		int userid2 = (userid = -1);
		DateTime lastModified;
		SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			retVal = LoadWorkflowBytesElevated(elevatedWeb, docLibID, fileID, fileVer, fallback, out userid2, out lastModified);
		});
		userid = userid2;
		return retVal;
	}

	internal static byte[] LoadWorkflowBytesElevated(SPWeb web, Guid docLibID, int fileID, int fileVer, out int userid, out DateTime lastModified)
	{
		return LoadWorkflowBytesElevated(web, docLibID, fileID, fileVer, fallback: false, out userid, out lastModified);
	}

	internal static byte[] LoadWorkflowBytesElevated(SPWeb web, Guid docLibID, int fileID, int fileVer, bool fallback, out int userid, out DateTime lastModified)
	{
		userid = -1;
		lastModified = web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		byte[] retVal = null;
		SPList sPList = web.Lists[docLibID];
		if (sPList == null)
		{
			return null;
		}
		SPListItem itemById = sPList.GetItemById(fileID);
		if (itemById == null)
		{
			return null;
		}
		SPFile file = itemById.File;
		if (file == null)
		{
			return null;
		}
		if (fallback)
		{
			SecurityContext.RunAsProcess(delegate
			{
				retVal = LoadWorkflowFallbackBytesElevated(file);
			});
		}
		else
		{
			retVal = LoadWorkflowBytesElevated(file, fileVer, out userid, out lastModified);
		}
		return retVal;
	}

	internal static byte[] LoadWorkflowBytesElevated(SPFile file, int fileVer, out int userid, out DateTime lastModified)
	{
		userid = -1;
		lastModified = file.Web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		byte[] result = null;
		if (file.UIVersion == fileVer)
		{
			lastModified = file.TimeLastModified;
			try
			{
				if (file.ModifiedBy != null)
				{
					userid = file.ModifiedBy.ID;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(655568u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading ModifiedBy of workflow template file: {0}", ex.ToString());
			}
			if (userid == -1)
			{
				try
				{
					object obj = file.Item["Editor"];
					SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(file.Web, (string)obj);
					userid = sPFieldUserValue.User.ID;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(19226910u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when getting fallback ModifiedBy of workflow template file: {0}", ex2.ToString());
				}
			}
			try
			{
				result = file.OpenBinary();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6561863u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading bytes of workflow template file {0}", ex3.ToString());
				if (file.Exists)
				{
					ULS.SendTraceTag(6561864u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Workflow Template file cannot be retrieved, although the file exists.  Turning off auto association deletion until next iisreset.");
					SPWorkflowAssociationCollection.AllowAutodelete = false;
				}
			}
			return result;
		}
		SPFileVersionCollection versions = file.Versions;
		if (versions == null)
		{
			return null;
		}
		SPFileVersion versionFromID = versions.GetVersionFromID(fileVer);
		if (versionFromID == null)
		{
			return null;
		}
		lastModified = versionFromID.Created;
		try
		{
			if (versionFromID.CreatedBy != null)
			{
				userid = versionFromID.CreatedBy.ID;
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(655569u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading CreatedBy of workflow template file: {0}", ex4.ToString());
		}
		if (userid == -1)
		{
			try
			{
				SPListItemVersionCollection versions2 = file.Item.Versions;
				SPListItemVersion versionFromID2 = versions2.GetVersionFromID(fileVer);
				object obj2 = versionFromID2["Editor"];
				SPFieldUserValue sPFieldUserValue2 = new SPFieldUserValue(file.Web, (string)obj2);
				userid = sPFieldUserValue2.User.ID;
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(19226911u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when getting fallback ModifiedBy of workflow template file: {0}", ex5.ToString());
			}
		}
		try
		{
			result = versionFromID.OpenBinary();
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(6561865u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading bytes of workflow template file version {0}", ex6.ToString());
			if (file.Exists)
			{
				ULS.SendTraceTag(6561866u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Workflow Template file cannot be retrieved, although the file exists.  Turning off auto association deletion until next iisreset.");
				SPWorkflowAssociationCollection.AllowAutodelete = false;
			}
		}
		return result;
	}

	internal static byte[] LoadWorkflowFallbackBytesElevated(SPFile file)
	{
		if (file == null)
		{
			return null;
		}
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\" + file.SetupPath + ".fallback", 15);
		if (!File.Exists(versionedGenericSetupPath))
		{
			return null;
		}
		return File.ReadAllBytes(versionedGenericSetupPath);
	}

	internal static byte[] LoadWorkflowBytes(SPFile file, int fileVer, out int userid)
	{
		byte[] array = null;
		int userid2 = (userid = -1);
		DateTime lastModified = DateTime.MinValue;
		try
		{
			array = LoadWorkflowBytesElevated(file, fileVer, out userid2, out lastModified);
		}
		catch
		{
			throw;
		}
		userid = userid2;
		return array;
	}

	internal static byte[] LoadWorkflowBytes(SPFile file, string fileVer)
	{
		int userid;
		return LoadWorkflowBytes(file, fileVer, out userid);
	}

	internal static byte[] LoadWorkflowBytes(SPFile file, string fileVer, out int userid)
	{
		if (fileVer != null && fileVer.Length > 0)
		{
			return LoadWorkflowBytes(file, VersionStringToNumber(fileVer), out userid);
		}
		return LoadWorkflowBytes(file, file.UIVersion, out userid);
	}

	public static string BuildAssemblyNameFromParts(Guid docLibID, int xomlID, int xomlVer, int rulesID, int rulesVer)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Xoml.");
		stringBuilder.Append(docLibID.ToString().Replace('-', '_'));
		stringBuilder.Append(".");
		stringBuilder.Append(xomlID);
		stringBuilder.Append(".");
		stringBuilder.Append(xomlVer);
		stringBuilder.Append(".");
		stringBuilder.Append(rulesID);
		stringBuilder.Append(".");
		stringBuilder.Append(rulesVer);
		stringBuilder.Append(".dll>");
		return stringBuilder.ToString();
	}

	internal static bool ConvertAssmNameToXomlAndRulesInfo(string assmNameIn, out Guid docLibID, out int xomlID, out int xomlVer, out int rulesID, out int rulesVer)
	{
		docLibID = Guid.Empty;
		xomlID = -1;
		xomlVer = -1;
		rulesID = -1;
		rulesVer = -1;
		if (!assmNameIn.StartsWith("<Xoml."))
		{
			return false;
		}
		if (!assmNameIn.EndsWith(".dll>"))
		{
			return false;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(36);
			stringBuilder.Append(assmNameIn.Substring(6, 36));
			stringBuilder.Replace('_', '-');
			docLibID = new Guid(stringBuilder.ToString());
			int num = 43;
			int num2 = assmNameIn.IndexOf(".", num);
			if (num2 == -1)
			{
				return false;
			}
			xomlID = int.Parse(assmNameIn.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			num = num2 + 1;
			num2 = assmNameIn.IndexOf(".", num);
			if (num2 == -1)
			{
				return false;
			}
			xomlVer = int.Parse(assmNameIn.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			num = num2 + 1;
			num2 = assmNameIn.IndexOf(".", num);
			if (num2 == -1)
			{
				return false;
			}
			rulesID = int.Parse(assmNameIn.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			num = num2 + 1;
			num2 = assmNameIn.IndexOf(".", num);
			if (num2 == -1)
			{
				return false;
			}
			rulesVer = int.Parse(assmNameIn.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}

	internal static string BuildConfigNameFromParts(Guid docLibID, int configID, int configVer)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Cfg.");
		stringBuilder.Append(docLibID.ToString().Replace('-', '_'));
		stringBuilder.Append(".");
		stringBuilder.Append(configID);
		stringBuilder.Append(".");
		stringBuilder.Append(configVer);
		stringBuilder.Append(".>");
		return stringBuilder.ToString();
	}

	internal static bool ConvertConfigNameToParts(string configNameIn, out Guid docLibID, out int configID, out int configVer)
	{
		docLibID = Guid.Empty;
		configID = -1;
		configVer = -1;
		if (!configNameIn.StartsWith("<Cfg."))
		{
			return false;
		}
		if (!configNameIn.EndsWith(">"))
		{
			return false;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(36);
			stringBuilder.Append(configNameIn.Substring(5, 36));
			stringBuilder.Replace('_', '-');
			docLibID = new Guid(stringBuilder.ToString());
			int num = 42;
			int num2 = configNameIn.IndexOf(".", num);
			if (num2 == -1)
			{
				return false;
			}
			configID = int.Parse(configNameIn.Substring(num, num2 - num), CultureInfo.InvariantCulture);
			num = num2 + 1;
			num2 = configNameIn.IndexOf(".", num);
			if (num2 == -1)
			{
				return false;
			}
			configVer = int.Parse(configNameIn.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}

	internal static string WorkflowNameFromConfig(SPWeb web, XmlDocument configInfo)
	{
		string text = "Xoml";
		SPFile sPFile = null;
		XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Name");
		if (xmlNode != null)
		{
			return xmlNode.Value;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibID");
		Guid uniqueID;
		if (xmlNode == null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibURL");
			SPList listByName = web.Lists.GetListByName(xmlNode.Value, bThrowException: false);
			if (listByName == null)
			{
				return "";
			}
			uniqueID = listByName.ID;
		}
		else
		{
			uniqueID = new Guid(xmlNode.Value);
		}
		if (configInfo.SelectSingleNode("/WorkflowConfig/Template[@Type=\"RulesOnly\"]") != null)
		{
			text = "Rules";
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@" + text + "ID");
		if (xmlNode != null)
		{
			int id = int.Parse(xmlNode.Value, CultureInfo.InvariantCulture);
			sPFile = web.Lists[uniqueID].GetItemById(id).File;
		}
		else
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@" + text + "Href");
			if (xmlNode != null)
			{
				sPFile = new SPFile(web, xmlNode.InnerText);
			}
		}
		if (sPFile != null)
		{
			return sPFile.ParentFolder.Name;
		}
		return "";
	}

	internal static int VersionStringToNumber(string versionString)
	{
		int result = 0;
		string text = versionString.Substring(1);
		string[] array = text.Split(new char[1] { '.' }, 2);
		if (2 == array.Length)
		{
			result = int.Parse(array[0], CultureInfo.InvariantCulture) * SPFile.MAX_MINORVERSION + int.Parse(array[1], CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static string ConfigNameEncoding(SPFile configFile, string configVer)
	{
		int configVer2 = ((configVer != null && configVer.Length > 0) ? VersionStringToNumber(configVer) : configFile.UIVersion);
		return BuildConfigNameFromParts(configFile.Item.ParentList.ID, configFile.Item.ID, configVer2);
	}

	internal static string CreateAssociationName(string baseName, string configNameEncoding)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(baseName);
		stringBuilder.Append('\n');
		stringBuilder.Append('\n');
		stringBuilder.Append(configNameEncoding);
		return stringBuilder.ToString();
	}

	internal static bool DecodeAssociationName(string name, out string baseName, out string configName)
	{
		string[] array = name.Split(new char[1] { '\n' }, 3);
		if (3 != array.Length)
		{
			baseName = null;
			configName = null;
			return false;
		}
		baseName = array[0];
		configName = array[2];
		return true;
	}

	internal static bool CreateAndAddWorkflowTemplate(SPWeb web, string configXml, string configUrl, out SPWorkflowTemplate template)
	{
		XmlDocument configInfo = null;
		return CreateAndAddWorkflowTemplate(web, configXml, configUrl, out template, out configInfo);
	}

	internal static bool CreateAndAddWorkflowTemplate(SPWeb web, string configXml, string configUrl, out SPWorkflowTemplate template, out XmlDocument configInfo)
	{
		SPFile sPFile = new SPFile(web, configUrl);
		if (sPFile == null)
		{
			throw new ArgumentException();
		}
		if (string.IsNullOrEmpty(configXml))
		{
			configXml = SPUtility.StringFromByteArray(sPFile.OpenBinary());
		}
		configInfo = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(configXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			configInfo.Load(xmlTextReader);
		}
		string text = ConfigNameEncoding(sPFile, "V1.0");
		string text2 = WorkflowNameFromConfig(web, configInfo);
		if (string.IsNullOrEmpty(text2))
		{
			template = null;
			return false;
		}
		template = CreateWorkflowTemplate(web, text2, configInfo, text, (DateTime)sPFile.Item[SPBuiltInFieldId.Modified]);
		if (template == null)
		{
			return false;
		}
		SPWorkflowManager.AddNoCodeTemplate(text, template);
		return true;
	}

	internal static bool DoWorkflowAssociateWithList(SPWeb web, string configXml, string configUrl, out SPWorkflowAssociation association)
	{
		association = null;
		SPWorkflowTemplate template = null;
		XmlDocument configInfo = null;
		if (!CreateAndAddWorkflowTemplate(web, configXml, configUrl, out template, out configInfo))
		{
			return false;
		}
		bool result = AssociateDeclarativeWorkflow(web, template, configInfo, out association);
		XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@TaskListID");
		string text = ((xmlNode != null) ? xmlNode.Value : "");
		SPList sPList = null;
		if (!string.IsNullOrEmpty(text))
		{
			sPList = web.Lists[new Guid(text)];
			if (sPList == null)
			{
				return result;
			}
		}
		XmlNodeList xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/ContentTypes/ContentType");
		foreach (XmlNode item in xmlNodeList)
		{
			if (item is XmlElement xmlElement && xmlElement.GetAttribute("ContentTypeID").Length > 0)
			{
				WebPartPagesWebService.UpdateContentTypeXmlDocuments(sPList, web, xmlElement);
			}
		}
		return result;
	}

	internal static string AssemblyNameFromConfig(SPWeb web, XmlDocument configInfo, out SPListTemplateType doclibType)
	{
		SPList sPList = null;
		doclibType = SPListTemplateType.InvalidType;
		XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibID");
		if (xmlNode != null)
		{
			sPList = web.Lists.GetListById(new Guid(xmlNode.Value), bThrowException: false);
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibURL");
		if (sPList == null && xmlNode != null)
		{
			sPList = web.Lists.GetListByName(xmlNode.Value, bThrowException: false);
		}
		if (sPList == null && xmlNode != null)
		{
			string text = Utility.CanonicalizeFullOrRelativeUrl(xmlNode.Value, includeQueryString: true);
			SPFolder sPFolder = (SPKillSwitch.IsActivated(UsePathKillSwitch, "11/08/2016", "Use decoded Url") ? web.GetFolder(text) : web.GetFolder(SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(text, allowHashParameter: false))));
			if (sPFolder.Exists)
			{
				sPList = sPFolder.ParentListNoThrow;
			}
		}
		if (sPList == null)
		{
			return "";
		}
		doclibType = sPList.BaseTemplate;
		int num = -1;
		SPFile sPFile = null;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@XomlID");
		if (xmlNode != null)
		{
			num = int.Parse(xmlNode.Value, CultureInfo.InvariantCulture);
			sPFile = sPList.GetItemById(num).File;
		}
		else
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@XomlHref");
			if (xmlNode != null)
			{
				sPFile = new SPFile(web, xmlNode.InnerText);
				if (sPFile.Item != null)
				{
					num = sPFile.Item.ID;
				}
			}
		}
		if ((-1 == num || sPFile == null) && configInfo.SelectSingleNode("/WorkflowConfig/Template[@Type=\"RulesOnly\"]") == null)
		{
			return "";
		}
		int num2 = 0;
		if (-1 != num && sPFile != null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@XomlVersion");
			if (xmlNode != null)
			{
				num2 = VersionStringToNumber(xmlNode.InnerText);
			}
			if (num2 == 0)
			{
				num2 = sPFile.UIVersion;
			}
		}
		int num3 = -1;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RulesID");
		if (xmlNode != null)
		{
			num3 = int.Parse(xmlNode.Value, CultureInfo.InvariantCulture);
			sPFile = sPList.GetItemById(num3).File;
		}
		else
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RulesHref");
			if (xmlNode != null)
			{
				sPFile = new SPFile(web, xmlNode.Value);
				if (sPFile.Item != null)
				{
					num3 = sPFile.Item.ID;
				}
			}
			else
			{
				num3 = -1;
			}
		}
		int num4 = 0;
		if (-1 != num3 && sPFile != null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RulesVersion");
			if (xmlNode != null)
			{
				num4 = VersionStringToNumber(xmlNode.InnerText);
			}
			if (num4 == 0)
			{
				num4 = sPFile.UIVersion;
			}
		}
		return BuildAssemblyNameFromParts(sPList.ID, num, num2, num3, num4);
	}

	internal static SPWorkflowTemplate CreateWorkflowTemplate(SPWeb web, string friendlyName, string configNameEncoding)
	{
		SPWorkflowTemplate curTemplate = null;
		int userId;
		DateTime lastUpdated;
		SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			try
			{
				curTemplate = CreateWorkflowTemplate(elevatedWeb, configNameEncoding, friendlyName, out userId, out lastUpdated);
			}
			catch (Exception)
			{
			}
		});
		return curTemplate;
	}

	private static SPWorkflowTemplate CreateWorkflowTemplate(SPWeb web, string configNameEncoding, string friendlyName, out int userId, out DateTime lastUpdated)
	{
		if (!ConvertConfigNameToParts(configNameEncoding, out var docLibID, out var configID, out var configVer))
		{
			userId = 0;
			lastUpdated = web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			return null;
		}
		byte[] buffer = LoadWorkflowBytesElevated(web, docLibID, configID, configVer, out userId, out lastUpdated);
		MemoryStream stream = new MemoryStream(buffer);
		using StreamReader input = new StreamReader(stream);
		XmlDocument xmlDocument = new XmlDocument();
		XmlReader reader = XmlReader.Create(input);
		xmlDocument.Load(reader);
		return CreateWorkflowTemplate(web, friendlyName, xmlDocument, configNameEncoding, lastUpdated);
	}

	internal static SPWorkflowTemplate CreateWorkflowTemplate(SPWeb web, string friendlyName, XmlDocument configInfo, string configNameEncoding, DateTime lastUpdated)
	{
		string text = null;
		string workflowClass = "Microsoft.SharePoint.Workflow.SPWinOeWorkflow";
		string workflowAssm = SPAssemblyLoader.SharePointAssemblyName;
		string codeBesideClass = "Microsoft.SharePoint.Workflow.ROOT";
		string hostClass = "Microsoft.SharePoint.Workflow.SPWinOeHostServices";
		string hostAssm = SPAssemblyLoader.SharePointAssemblyName;
		string engineClass = "Microsoft.SharePoint.Workflow.SPWinOeEngine";
		string sharePointAssemblyName = SPAssemblyLoader.SharePointAssemblyName;
		string instantiationUrl = null;
		string associationUrl = null;
		Hashtable hashtable = null;
		string statusUrl = SPUtility.GetLayoutsFolder(web) + "/WrkStat.aspx";
		bool statusColumn = true;
		string text2 = null;
		XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@BaseID");
		if (xmlNode == null)
		{
			return null;
		}
		Guid guid = new Guid(xmlNode.Value);
		bool flag = configInfo.SelectSingleNode("/WorkflowConfig/Template[@Type=\"RulesOnly\"]") != null;
		if (flag)
		{
			workflowClass = null;
			workflowAssm = null;
			codeBesideClass = null;
			text = null;
			hostClass = null;
			hostAssm = null;
			engineClass = "Microsoft.SharePoint.Workflow.SPWinOeRulesEngine";
			sharePointAssemblyName = SPAssemblyLoader.SharePointAssemblyName;
			statusColumn = false;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Ruleset");
			if (xmlNode != null)
			{
				codeBesideClass = xmlNode.Value;
			}
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Visibility");
		if (xmlNode != null)
		{
			text2 = xmlNode.Value;
		}
		bool flag2 = !string.IsNullOrEmpty(text2) && (string.Compare(text2, "public", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text2, "rootpublic", StringComparison.OrdinalIgnoreCase) == 0);
		SPListTemplateType doclibType = SPListTemplateType.InvalidType;
		text = AssemblyNameFromConfig(web, configInfo, out doclibType);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		SPWorkflowTemplateIdSet templateIdSet = new SPWorkflowTemplateIdSet(guid, guid, workflowClass, workflowAssm, codeBesideClass, text, hostClass, hostAssm, engineClass, sharePointAssemblyName);
		hashtable = ((configInfo.SelectSingleNode("/WorkflowConfig/MetaData") != null) ? Microsoft.SharePoint.WorkflowUtil.XmlUtil.XmlToHashtable2(configInfo.SelectSingleNode("/WorkflowConfig/MetaData").OuterXml) : new Hashtable());
		hashtable["DeclarativeConfiguration"] = configNameEncoding;
		hashtable["ScopeID"] = SPWorkflowManager.ScopeIdFromWebAndTemplateType(web, text2, doclibType);
		hashtable["Visibility"] = text2;
		hashtable["LastUpdated"] = lastUpdated;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Initiation/Fields");
		if (xmlNode != null)
		{
			string outerXml = xmlNode.OuterXml;
			hashtable["Instantiation_FieldML"] = outerXml;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Initiation/Parameters");
		if (xmlNode != null)
		{
			string outerXml2 = xmlNode.OuterXml;
			hashtable["Initiation_Parameters"] = outerXml2;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Initiation/@URL");
		if (xmlNode != null)
		{
			instantiationUrl = xmlNode.Value;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@AssociationURL");
		if (xmlNode != null)
		{
			associationUrl = xmlNode.Value;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/Instantiation_FormURI");
		if (xmlNode == null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/Instantiation_FormURN");
		}
		if (xmlNode != null)
		{
			string innerText = xmlNode.InnerText;
			hashtable["Instantiation_FormURI"] = innerText;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/Association_FormURN");
		if (xmlNode != null)
		{
			string innerText2 = xmlNode.InnerText;
			hashtable["Association_FormURN"] = innerText2;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/HasStatusColumn");
		if (xmlNode != null)
		{
			string innerText3 = xmlNode.InnerText;
			if (innerText3.Equals("false"))
			{
				statusColumn = false;
			}
			else if (innerText3.Equals("true"))
			{
				statusColumn = true;
			}
		}
		SPContentTypeId taskListContentTypeId = SPBuiltInContentTypeId.System;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@TaskContentType");
		if (xmlNode != null)
		{
			taskListContentTypeId = new SPContentTypeId(xmlNode.Value);
		}
		XmlNodeList xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/MetaData/TaskForms/TaskForm");
		if (xmlNodeList.Count > 0)
		{
			string format = "Task{0}_FormURN";
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			bool flag3 = enumerator.MoveNext();
			while (flag3)
			{
				if (enumerator.Current is XmlElement xmlElement)
				{
					string key = string.Format(CultureInfo.InvariantCulture, format, new object[1] { xmlElement.GetAttribute("TaskType") });
					string attribute = xmlElement.GetAttribute("FormUrn");
					hashtable[key] = attribute;
				}
				flag3 = enumerator.MoveNext();
			}
		}
		xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/MetaData/Modifications/Modification");
		string format2 = "Modification_{0}_FormURN";
		string format3 = "Modification_{0}_NameFormat";
		if (xmlNodeList.Count > 0)
		{
			IEnumerator enumerator2 = xmlNodeList.GetEnumerator();
			bool flag4 = enumerator2.MoveNext();
			while (flag4)
			{
				if (enumerator2.Current is XmlElement xmlElement2)
				{
					string key2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { xmlElement2.GetAttribute("TypeId") });
					string attribute2 = xmlElement2.GetAttribute("FormURN");
					hashtable[key2] = attribute2;
					string key3 = string.Format(CultureInfo.InvariantCulture, format3, new object[1] { xmlElement2.GetAttribute("TypeId") });
					string attribute3 = xmlElement2.GetAttribute("NameFormat");
					hashtable[key3] = attribute3;
				}
				flag4 = enumerator2.MoveNext();
			}
		}
		XmlNode xmlNode2 = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/Modifications/@ModificationUrl");
		string modificationUrl = null;
		if (xmlNode2 != null)
		{
			modificationUrl = xmlNode2.Value;
			hashtable["Modification_Format"] = "<my:myFields xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:my=\"http://schemas.microsoft.com/office/infopath/2003/myXSD\" xmlns:pc=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\">{0}</my:myFields>";
		}
		if (hashtable["ExtendedStatusColumnValues"] == null)
		{
			hashtable["ExtendedStatusColumnValues"] = "<StatusColumnValue>" + SPResource.GetString("WorkflowStatusNoCodeWorkflowStopped") + "</StatusColumnValue>";
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Category");
		if (xmlNode != null && xmlNode.Value != null)
		{
			string value = xmlNode.Value;
			if (hashtable["AssociationCategories"] == null)
			{
				hashtable["AssociationCategories"] = value;
			}
			if (hashtable["InitiationCategories"] == null)
			{
				hashtable["InitiationCategories"] = value;
			}
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/@Version");
		if (xmlNode != null)
		{
			hashtable["CompileVersion"] = xmlNode.Value;
		}
		xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/Extended/Fields/Field");
		if (xmlNodeList != null)
		{
			hashtable["ExtendedFieldsNodes"] = xmlNodeList;
			Hashtable hashtable2 = new Hashtable();
			foreach (XmlNode item in xmlNodeList)
			{
				string value2 = item.Attributes["Name"].Value;
				string value3 = item.Attributes["ID"].Value;
				hashtable2[value2] = value3;
			}
			hashtable["ExtraAssociationData"] = Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable2);
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Initiation/Fields/Field[@Type='HybridUser']/@Name");
		if (xmlNode != null)
		{
			hashtable["AssignmentStagesName"] = xmlNode.Value;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@ShowPreview");
		if (xmlNode != null)
		{
			hashtable["ShowPreview"] = xmlNode.Value;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@PreviewHref");
		if (xmlNode != null)
		{
			hashtable["PreviewHref"] = xmlNode.Value;
		}
		hashtable["RulesOnly"] = flag;
		SPWorkflowTemplate sPWorkflowTemplate = new SPWorkflowTemplate(friendlyName, associationUrl, instantiationUrl, modificationUrl, statusUrl, taskListContentTypeId, templateIdSet, hashtable);
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Description");
		if (xmlNode != null)
		{
			sPWorkflowTemplate.Description = xmlNode.Value;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Initiation/DefaultData");
		if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerXml))
		{
			sPWorkflowTemplate.AssociationData = xmlNode.InnerXml;
		}
		else
		{
			Hashtable hashtable3 = HashtableFromInitParams(configInfo);
			if (hashtable3 != null && hashtable3.Count > 0)
			{
				sPWorkflowTemplate.AssociationData = Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable3);
			}
		}
		sPWorkflowTemplate.StatusColumn = statusColumn;
		if (flag2)
		{
			List<SPContentTypeId> list = new List<SPContentTypeId>();
			XmlNodeList xmlNodeList2 = configInfo.SelectNodes("/WorkflowConfig/ContentTypes/ContentType");
			foreach (XmlNode item2 in xmlNodeList2)
			{
				if (item2 is XmlElement xmlElement3)
				{
					string attribute4 = xmlElement3.GetAttribute("ContentTypeID");
					if (!string.IsNullOrEmpty(attribute4))
					{
						list.Add(new SPContentTypeId(attribute4));
					}
				}
			}
			if (list.Count > 0)
			{
				sPWorkflowTemplate.TaskListContentTypeIds = list.ToArray();
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/ContentTypes");
				hashtable["ContentTypes"] = xmlNode.InnerXml;
			}
		}
		sPWorkflowTemplate.AllowManual = false;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@StartManually");
		if (xmlNode == null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartManually");
		}
		if (xmlNode != null && !flag)
		{
			string value4 = xmlNode.Value;
			if (string.Compare(value4, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AllowManual = true;
			}
		}
		sPWorkflowTemplate.PermissionsManual = SPBasePermissions.EditListItems;
		if (sPWorkflowTemplate.AllowManual && !flag)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RequireManagePermission");
			if (xmlNode != null)
			{
				string value5 = xmlNode.Value;
				if (string.Compare(value5, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					if (configInfo.SelectSingleNode("/WorkflowConfig/Association/@ListID") != null)
					{
						sPWorkflowTemplate.PermissionsManual = SPBasePermissions.ManageLists;
					}
					else if (!flag2)
					{
						sPWorkflowTemplate.PermissionsManual = SPBasePermissions.ManageWeb;
					}
				}
			}
		}
		sPWorkflowTemplate.AutoStartCreate = flag2;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@StartOnCreate");
		if (xmlNode == null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartOnCreate");
		}
		if (xmlNode != null && !flag)
		{
			string value6 = xmlNode.Value;
			if (string.Compare(value6, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AutoStartCreate = true;
			}
			else if (string.Compare(value6, "false", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AutoStartCreate = false;
			}
		}
		sPWorkflowTemplate.AutoStartChange = flag2;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@StartOnChange");
		if (xmlNode == null)
		{
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartOnChange");
		}
		if (xmlNode != null && !flag)
		{
			string value7 = xmlNode.Value;
			if (string.Compare(value7, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AutoStartChange = true;
			}
			else if (string.Compare(value7, "false", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AutoStartChange = false;
			}
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@AllowStartOnMajorCheckin");
		if (xmlNode != null && !flag)
		{
			string value8 = xmlNode.Value;
			if (string.Compare(value8, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AllowDefaultContentApproval = true;
			}
			else if (string.Compare(value8, "false", StringComparison.OrdinalIgnoreCase) == 0)
			{
				sPWorkflowTemplate.AllowDefaultContentApproval = false;
			}
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/HasTaskList");
		if (xmlNode != null)
		{
			if (xmlNode.InnerText.Equals("false"))
			{
				sPWorkflowTemplate.NoTaskList = true;
			}
			else if (xmlNode.InnerText.Equals("true"))
			{
				sPWorkflowTemplate.NoTaskList = false;
			}
		}
		else
		{
			sPWorkflowTemplate.NoTaskList = flag;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/HasHistoryList");
		if (xmlNode != null)
		{
			if (xmlNode.InnerText.Equals("false"))
			{
				sPWorkflowTemplate.NoHistoryList = true;
			}
			else if (xmlNode.InnerText.Equals("true"))
			{
				sPWorkflowTemplate.NoHistoryList = false;
			}
		}
		else
		{
			sPWorkflowTemplate.NoHistoryList = flag;
		}
		sPWorkflowTemplate.IsPrivateTemplate = !flag2;
		return sPWorkflowTemplate;
	}

	internal static Hashtable HashtableFromInitParams(XmlDocument configInfo)
	{
		Hashtable hashtable = new Hashtable();
		if (configInfo == null)
		{
			throw new ArgumentNullException("configInfo");
		}
		XmlNodeList xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/Initiation/Fields/Field");
		if (xmlNodeList == null)
		{
			return hashtable;
		}
		IEnumerator enumerator = xmlNodeList.GetEnumerator();
		if (enumerator != null)
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is XmlElement xmlElement)
				{
					string attribute = xmlElement.GetAttribute("Name");
					string text = null;
					XmlNode xmlNode = xmlElement.SelectSingleNode("Default");
					if (xmlNode != null)
					{
						text = xmlNode.InnerText;
					}
					if (text != null && !hashtable.ContainsKey(attribute))
					{
						hashtable.Add(attribute, text);
					}
				}
			}
		}
		return hashtable;
	}

	internal static void EnsureDeclarativeWorkflowEnabled(SPWeb web)
	{
		if (!web.Site.UserDefinedWorkflowsEnabled)
		{
			throw new SPWorkflowDisabledException();
		}
		if (SPWorkflowManager.IsLegacyWorkflowDisabled(web.Site))
		{
			throw new SPWorkflowDisabledException();
		}
	}

	internal static bool DoWorkflowValidateWorkflowMarkup(byte[] workflowMarkupBytes, byte[] rulesBytes, SPWeb web)
	{
		CompilationPacket compilationPacket = SPNoCodeXomlCompiler.CompileBytes(workflowMarkupBytes, rulesBytes, doTestCompilation: true, null, web, forceNewAppDomain: false);
		Assembly compiledAssembly = compilationPacket.CompiledAssembly;
		if (compiledAssembly != null && !compilationPacket.Errors.HasErrors)
		{
			return true;
		}
		throw new SPException(SPNoCodeXomlCompiler.BuildErrorString(compilationPacket.Errors));
	}

	internal static void CreateListColumnsFromTemplate(SPWeb web, SPList list, SPWorkflowTemplate template)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (template == null || !template.IsDeclarative)
		{
			return;
		}
		XmlNodeList xmlNodeList = (XmlNodeList)template["ExtendedFieldsNodes"];
		if (xmlNodeList == null)
		{
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			string value = item.Attributes["ID"].Value;
			SPField sPField = null;
			sPField = web.AvailableFields.GetFieldById(new Guid(value), bThrowException: false);
			if (sPField == null)
			{
				throw new SPWorkflowExtendedFieldException(SPResource.GetString("WorkflowSiteColumnDoesNotExistError"));
			}
			SPField fieldById = list.Fields.GetFieldById(new Guid(value), bThrowException: false);
			if (fieldById == null)
			{
				list.Fields.AddFieldAsXml(sPField.SchemaXml);
			}
		}
	}

	internal static bool AssociateDeclarativeWorkflow(SPWeb web, SPWorkflowTemplate template, XmlDocument configInfo)
	{
		SPWorkflowAssociation newAssociation = null;
		return AssociateDeclarativeWorkflow(web, template, configInfo, out newAssociation);
	}

	internal static bool AssociateDeclarativeWorkflow(SPWeb web, SPWorkflowTemplate template, XmlDocument configInfo, out SPWorkflowAssociation newAssociation)
	{
		newAssociation = null;
		if (template == null || web == null || configInfo == null)
		{
			return false;
		}
		if (configInfo.SelectSingleNode("/WorkflowConfig/Association") == null)
		{
			return true;
		}
		SPWorkflowAssociationCollection sPWorkflowAssociationCollection = null;
		SPWorkflowAssociation sPWorkflowAssociation = null;
		string text = null;
		string name = null;
		SPList sPList = null;
		SPList sPList2 = null;
		SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
		bool isPrivateTemplate = template.IsPrivateTemplate;
		SPList sPList3 = null;
		XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@ListID");
		if (xmlNode != null)
		{
			sPBasePermissions = SPBasePermissions.ManageLists;
			sPList3 = web.Lists[new Guid(xmlNode.Value)];
			sPWorkflowAssociationCollection = sPList3.WorkflowAssociations;
		}
		else
		{
			sPBasePermissions = SPBasePermissions.ManageWeb;
			sPWorkflowAssociationCollection = web.WorkflowAssociations;
		}
		if (sPWorkflowAssociationCollection.Count > 0)
		{
			sPWorkflowAssociation = sPWorkflowAssociationCollection.GetAssociationByBaseID(template.BaseId, ignoreStartSettings: true);
		}
		text = GenerateUniqueAssociationName(web, configInfo, sPWorkflowAssociationCollection, sPWorkflowAssociation);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (sPWorkflowAssociation != null)
		{
			name = GenerateUniqueOldAssociationName(web, sPWorkflowAssociationCollection, sPWorkflowAssociation, text);
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@TaskListID");
		try
		{
			Guid createTaskListGuid = Guid.Empty;
			if (xmlNode != null)
			{
				createTaskListGuid = new Guid(xmlNode.Value);
				sPList = SPWorkflowAssociation.EnsureTaskList(web, null, null, createTaskListGuid, forceListCreation: false);
			}
			if (sPList == null)
			{
				string createTaskListTitle = CoreResource.GetString(ResourceGroup.WebPartPage, "TaskDefaultListName");
				sPList = SPWorkflowAssociation.EnsureTaskList(web, text, createTaskListTitle, createTaskListGuid, forceListCreation: true);
			}
		}
		catch (FormatException)
		{
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@HistoryListID");
		try
		{
			Guid createHistoryListGuid = Guid.Empty;
			if (xmlNode != null)
			{
				createHistoryListGuid = new Guid(xmlNode.Value);
				sPList2 = SPWorkflowAssociation.EnsureHistoryList(web, null, null, createHistoryListGuid, forceListCreation: false);
			}
			if (sPList2 == null)
			{
				string createHistoryListTitle = CoreResource.GetString(ResourceGroup.WebPartPage, "WorkflowHistoryDefaultListName");
				sPList2 = SPWorkflowAssociation.EnsureHistoryList(web, text, createHistoryListTitle, createHistoryListGuid, forceListCreation: true);
			}
		}
		catch (FormatException)
		{
		}
		template.IsPrivateTemplate = false;
		newAssociation = new SPWorkflowAssociation(template, text, sPList, sPList2);
		template.IsPrivateTemplate = isPrivateTemplate;
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartManually");
		if (template.AllowManual && xmlNode != null)
		{
			newAssociation.AllowManual = string.Compare(xmlNode.Value, "true", StringComparison.OrdinalIgnoreCase) == 0;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@RequireManagePermission");
		if (xmlNode != null && string.Compare(xmlNode.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			newAssociation.PermissionsManual = sPBasePermissions;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartOnCreate");
		if (template.AutoStartCreate && xmlNode != null)
		{
			newAssociation.AutoStartCreate = string.Compare(xmlNode.Value, "true", StringComparison.OrdinalIgnoreCase) == 0;
		}
		xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartOnChange");
		if (template.AutoStartChange && xmlNode != null)
		{
			newAssociation.AutoStartChange = string.Compare(xmlNode.Value, "true", StringComparison.OrdinalIgnoreCase) == 0;
		}
		if (sPWorkflowAssociation != null)
		{
			newAssociation.InternalNameStatusField = sPWorkflowAssociation.InternalNameStatusField;
			newAssociation.StatusColumnShown = sPWorkflowAssociation.StatusColumnShown;
			sPWorkflowAssociation.Name = name;
			sPWorkflowAssociation.Enabled = false;
			sPWorkflowAssociation.Update();
		}
		if (sPWorkflowAssociation != null && sPList3 != null && !string.IsNullOrEmpty(newAssociation.InternalNameStatusField) && sPWorkflowAssociation.BaseId == newAssociation.BaseId && sPWorkflowAssociation.InternalName != newAssociation.InternalName)
		{
			StringCollection statusChoices = sPWorkflowAssociation.BaseTemplate.GetStatusChoices(web);
			StringCollection statusChoices2 = newAssociation.BaseTemplate.GetStatusChoices(web);
			if (statusChoices.Count < statusChoices2.Count)
			{
				SPFieldWorkflowStatus sPFieldWorkflowStatus = sPList3.Fields.GetFieldByInternalName(sPWorkflowAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
				if (sPWorkflowAssociation.BaseTemplate.StatusUrl != newAssociation.BaseTemplate.StatusUrl)
				{
					sPFieldWorkflowStatus.Init(newAssociation.BaseTemplate.StatusUrl, null);
				}
				sPFieldWorkflowStatus.UpdateChoiceCollection(statusChoices2);
				sPFieldWorkflowStatus.Update();
			}
		}
		sPWorkflowAssociationCollection.Add(newAssociation);
		newAssociation.Update();
		return true;
	}

	private static string GenerateUniqueAssociationName(SPWeb web, XmlDocument configInfo, SPWorkflowAssociationCollection associations, SPWorkflowAssociation oldAssociation)
	{
		string text = null;
		string text2 = WorkflowNameFromConfig(web, configInfo);
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		text = text2;
		SPWorkflowAssociation associationByName = associations.GetAssociationByName(text, CultureInfo.InvariantCulture);
		if (associationByName != null && (oldAssociation == null || associationByName.Id != oldAssociation.Id))
		{
			string format = "{0} ({1})";
			for (int i = 1; i < 100; i++)
			{
				text = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text2, i });
				if (associations.GetAssociationByName(text, CultureInfo.InvariantCulture) == null)
				{
					break;
				}
			}
		}
		return text;
	}

	private static string GenerateUniqueOldAssociationName(SPWeb web, SPWorkflowAssociationCollection associations, SPWorkflowAssociation oldAssociation, string newAssociationName)
	{
		string format = CoreResource.GetString(ResourceGroup.WebPartPage, "DeclarativeWorkflowAssociationNameFormat");
		string format2 = CoreResource.GetString(ResourceGroup.WebPartPage, "DeclarativeWorkflowAssociationNameFormatTiebreak");
		int i = 1;
		string text = web.RegionalSettings.TimeZone.UTCToLocalTime(oldAssociation.Created).ToString("G", web.Locale);
		string text2 = newAssociationName;
		text2 = string.Format(CultureInfo.InvariantCulture, format, new object[2] { newAssociationName, text });
		if (associations.GetAssociationByName(text2, CultureInfo.InvariantCulture) == null)
		{
			return text2;
		}
		for (; i < 100; i++)
		{
			text2 = string.Format(CultureInfo.InvariantCulture, format2, new object[3] { newAssociationName, text, i });
			if (associations.GetAssociationByName(text2, CultureInfo.InvariantCulture) == null)
			{
				break;
			}
		}
		return text2;
	}

	internal static SPWorkflowAssociation ReassociateDeclarativeWorkflow(SPWeb web, SPWorkflowTemplate template, SPWorkflowAssociation oldAssociation)
	{
		if (template == null || web == null || oldAssociation == null)
		{
			return null;
		}
		SPWorkflowAssociationCollection parentCollection = oldAssociation.ParentCollection;
		SPWorkflowAssociation sPWorkflowAssociation = null;
		string name = oldAssociation.Name;
		string name2 = null;
		bool isPrivateTemplate = template.IsPrivateTemplate;
		SPFieldWorkflowStatus sPFieldWorkflowStatus = null;
		if (oldAssociation != null)
		{
			name2 = GenerateUniqueOldAssociationName(web, parentCollection, oldAssociation, name);
		}
		template.IsPrivateTemplate = false;
		sPWorkflowAssociation = ((oldAssociation.ParentCollection.CollectionType == SPWorkflowAssociationCollectionType.ContentType) ? new SPWorkflowAssociation(template, name, oldAssociation.TaskListTitle, oldAssociation.HistoryListTitle) : new SPWorkflowAssociation(template, name, web.Lists[oldAssociation.TaskListId], web.Lists[oldAssociation.HistoryListId]));
		template.IsPrivateTemplate = isPrivateTemplate;
		sPWorkflowAssociation.ParentCollection = parentCollection;
		sPWorkflowAssociation.Configuration = oldAssociation.Configuration;
		sPWorkflowAssociation.Description = oldAssociation.Description;
		sPWorkflowAssociation.AutoCleanupDays = oldAssociation.AutoCleanupDays;
		sPWorkflowAssociation.InitAuthor(oldAssociation.Author);
		sPWorkflowAssociation.AllowManual = template.AllowManual && oldAssociation.AllowManual;
		sPWorkflowAssociation.PermissionsManual = oldAssociation.PermissionsManual;
		sPWorkflowAssociation.AutoStartCreate = template.AutoStartCreate && oldAssociation.AutoStartCreate;
		sPWorkflowAssociation.AutoStartChange = template.AutoStartChange && oldAssociation.AutoStartChange;
		sPWorkflowAssociation.InternalNameStatusField = oldAssociation.InternalNameStatusField;
		sPWorkflowAssociation.StatusColumnShown = oldAssociation.StatusColumnShown;
		if (sPWorkflowAssociation.AssociationData != oldAssociation.AssociationData)
		{
			sPWorkflowAssociation.AssociationData = CopyDefaultValuesFromOldAssocData(sPWorkflowAssociation.MetaData["Initiation_Parameters"] as string, sPWorkflowAssociation.AssociationData, oldAssociation.AssociationData);
		}
		if (oldAssociation != null && oldAssociation.ParentList != null && !string.IsNullOrEmpty(sPWorkflowAssociation.InternalNameStatusField))
		{
			StringCollection statusChoices = oldAssociation.BaseTemplate.GetStatusChoices(web);
			StringCollection statusChoices2 = template.GetStatusChoices(web);
			if (statusChoices.Count < statusChoices2.Count)
			{
				sPFieldWorkflowStatus = oldAssociation.ParentList.Fields.GetFieldByInternalName(oldAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
				if (oldAssociation.BaseTemplate.StatusUrl != sPWorkflowAssociation.BaseTemplate.StatusUrl)
				{
					sPFieldWorkflowStatus.Init(sPWorkflowAssociation.BaseTemplate.StatusUrl, null);
				}
				sPFieldWorkflowStatus.UpdateChoiceCollection(statusChoices2);
				sPFieldWorkflowStatus.Update();
			}
		}
		oldAssociation.Name = name2;
		oldAssociation.AutoStartCreate = false;
		oldAssociation.AutoStartChange = false;
		oldAssociation.AllowManual = false;
		oldAssociation.Enabled = false;
		oldAssociation.PermissionsManual = SPBasePermissions.EmptyMask;
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllowUnsafeUpdates = true;
			oldAssociation.Update();
			parentCollection.Add(sPWorkflowAssociation);
			sPWorkflowAssociation.Update();
			sPFieldWorkflowStatus?.Update();
			if (sPWorkflowAssociation.ParentList != null && sPWorkflowAssociation.ParentList.DefaultContentApprovalWorkflowId == oldAssociation.Id)
			{
				sPWorkflowAssociation.ParentList.DefaultContentApprovalWorkflowId = sPWorkflowAssociation.Id;
				sPWorkflowAssociation.ParentList.Update();
			}
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return sPWorkflowAssociation;
	}

	private static string CopyDefaultValuesFromOldAssocData(string newInitParams, string newAssociationData, string oldAssociationData)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlDocument xmlDocument2 = new XmlDocument();
		XmlDocument xmlDocument3 = new XmlDocument();
		try
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newInitParams)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(newAssociationData)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument2.Load(xmlTextReader2);
			}
			using XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(oldAssociationData));
			xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument3.Load(xmlTextReader3);
		}
		catch (XmlException)
		{
			return newAssociationData;
		}
		catch (ArgumentNullException)
		{
			return newAssociationData;
		}
		if (xmlDocument2.FirstChild.LocalName == "Data" && xmlDocument3.FirstChild.LocalName == "Data")
		{
			return newAssociationData;
		}
		XmlNamespaceManager xmlNamespaceManager = null;
		if (xmlDocument2.FirstChild.LocalName == "myFields")
		{
			xmlNamespaceManager = new XmlNamespaceManager(xmlDocument2.NameTable);
			xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			xmlNamespaceManager.AddNamespace("d", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/Parameters/Parameter");
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["Name"];
			if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value))
			{
				continue;
			}
			XmlNode xmlNode2 = SelectSingleNodeFromAssocData(xmlDocument3, xmlAttribute.Value, xmlNamespaceManager);
			XmlNode xmlNode3 = SelectSingleNodeFromAssocData(xmlDocument2, xmlAttribute.Value, xmlNamespaceManager);
			if (xmlNode2 == null || xmlNode3 == null)
			{
				continue;
			}
			XmlNodeList xmlNodeList2 = ((xmlNamespaceManager != null) ? xmlNode2.SelectNodes("d:Assignment", xmlNamespaceManager) : null);
			if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
			{
				XmlNode xmlNode4 = xmlNode3.SelectSingleNode("d:Assignment", xmlNamespaceManager);
				if (xmlNode4 == null)
				{
					continue;
				}
				xmlNode3.RemoveAll();
				foreach (XmlNode item2 in xmlNodeList2)
				{
					XmlNode xmlNode6 = xmlNode3.AppendChild(xmlNode4.Clone());
					foreach (XmlNode childNode in item2.ChildNodes)
					{
						XmlNode xmlNode8 = xmlNode6.SelectSingleNode("d:" + childNode.LocalName, xmlNamespaceManager);
						if (xmlNode8 != null && !string.IsNullOrEmpty(childNode.InnerXml))
						{
							CopyAssocField(xmlNode8, childNode);
						}
					}
				}
			}
			else if (!string.IsNullOrEmpty(xmlNode2.InnerXml))
			{
				CopyAssocField(xmlNode3, xmlNode2);
			}
		}
		return xmlDocument2.InnerXml;
	}

	private static XmlNode SelectSingleNodeFromAssocData(XmlDocument xdAssociation, string fieldName, XmlNamespaceManager nsMgr)
	{
		string text = null;
		XmlNode xmlNode = null;
		if (xdAssociation.FirstChild.LocalName == "myFields" && nsMgr != null)
		{
			text = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW/d:" + fieldName;
			return xdAssociation.SelectSingleNode(text, nsMgr);
		}
		text = "//*[local-name()='" + fieldName + "']";
		return xdAssociation.SelectSingleNode(text);
	}

	private static void CopyAssocField(XmlNode xnNewField, XmlNode xnOldField)
	{
		xnNewField.InnerXml = xnOldField.InnerXml;
		XmlAttribute xmlAttribute = xnNewField.Attributes["xsi:nil"];
		if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			xnNewField.Attributes.Remove(xmlAttribute);
		}
		foreach (XmlAttribute attribute in xnOldField.Attributes)
		{
			XmlAttribute xmlAttribute3 = xnNewField.Attributes[attribute.Name];
			if (xmlAttribute3 != null && !string.IsNullOrEmpty(attribute.Value))
			{
				xmlAttribute3.Value = attribute.Value;
			}
		}
	}

	internal static bool IsSignaturesRequiredAssociation(SPWorkflowAssociation wa)
	{
		if (wa == null)
		{
			throw new ArgumentNullException("wa");
		}
		string text = wa["AssociationCategories"] as string;
		if (!string.IsNullOrEmpty(text) && text.Contains("SigClientRequired"))
		{
			return true;
		}
		return false;
	}

	internal static bool IsSupportedFileTypeForSignaturesRequiredAssociation(SPFile file)
	{
		if (file == null)
		{
			return false;
		}
		bool flag = false;
		int num = file.Name.LastIndexOf(".", StringComparison.Ordinal);
		if (num == -1)
		{
			return false;
		}
		string text = file.Name.Substring(num + 1);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		switch (text.ToUpperInvariant())
		{
		case "DOC":
		case "DOCM":
		case "DOCX":
		case "DOT":
		case "DOTM":
		case "DOTX":
			return true;
		case "XLS":
		case "XLSB":
		case "XLSM":
		case "XLSX":
		case "XLT":
		case "XLTB":
		case "XLTM":
		case "XLTX":
			return true;
		case "XSN":
		case "XML":
			return true;
		default:
			return false;
		}
	}
}
