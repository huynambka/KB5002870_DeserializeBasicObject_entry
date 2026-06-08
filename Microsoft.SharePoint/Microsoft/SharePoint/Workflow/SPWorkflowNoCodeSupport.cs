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

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002507 RID: 9479
	internal class SPWorkflowNoCodeSupport
	{
		// Token: 0x0601737F RID: 95103 RVA: 0x008DEEA8 File Offset: 0x008DD0A8
		internal SPWorkflowNoCodeSupport()
		{
		}

		// Token: 0x06017380 RID: 95104 RVA: 0x008DEEB0 File Offset: 0x008DD0B0
		internal static byte[] LoadWorkflowBytes(SPWeb web, Guid docLibID, int fileID, int fileVer)
		{
			int num;
			return SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, docLibID, fileID, fileVer, out num);
		}

		// Token: 0x06017381 RID: 95105 RVA: 0x008DEEC8 File Offset: 0x008DD0C8
		internal static byte[] LoadWorkflowFallbackBytes(SPWeb web, Guid docLibID, int fileID)
		{
			int num;
			return SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, docLibID, fileID, 0, true, out num);
		}

		// Token: 0x06017382 RID: 95106 RVA: 0x008DEEE1 File Offset: 0x008DD0E1
		internal static byte[] LoadWorkflowBytes(SPWeb web, Guid docLibID, int fileID, int fileVer, out int userid)
		{
			return SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, docLibID, fileID, fileVer, false, out userid);
		}

		// Token: 0x06017383 RID: 95107 RVA: 0x008DEF2C File Offset: 0x008DD12C
		internal static byte[] LoadWorkflowBytes(SPWeb web, Guid docLibID, int fileID, int fileVer, bool fallback, out int userid)
		{
			byte[] retVal = null;
			int userid1 = (userid = -1);
			DateTime lastModified;
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				retVal = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(elevatedWeb, docLibID, fileID, fileVer, fallback, out userid1, out lastModified);
			});
			userid = userid1;
			return retVal;
		}

		// Token: 0x06017384 RID: 95108 RVA: 0x008DEF91 File Offset: 0x008DD191
		internal static byte[] LoadWorkflowBytesElevated(SPWeb web, Guid docLibID, int fileID, int fileVer, out int userid, out DateTime lastModified)
		{
			return SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(web, docLibID, fileID, fileVer, false, out userid, out lastModified);
		}

		// Token: 0x06017385 RID: 95109 RVA: 0x008DEFBC File Offset: 0x008DD1BC
		internal static byte[] LoadWorkflowBytesElevated(SPWeb web, Guid docLibID, int fileID, int fileVer, bool fallback, out int userid, out DateTime lastModified)
		{
			userid = -1;
			lastModified = web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			byte[] retVal = null;
			SPList splist = web.Lists[docLibID];
			if (splist == null)
			{
				return null;
			}
			SPListItem itemById = splist.GetItemById(fileID);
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
					retVal = SPWorkflowNoCodeSupport.LoadWorkflowFallbackBytesElevated(file);
				});
			}
			else
			{
				retVal = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(file, fileVer, out userid, out lastModified);
			}
			return retVal;
		}

		// Token: 0x06017386 RID: 95110 RVA: 0x008DF068 File Offset: 0x008DD268
		internal static byte[] LoadWorkflowBytesElevated(SPFile file, int fileVer, out int userid, out DateTime lastModified)
		{
			userid = -1;
			lastModified = file.Web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
			byte[] array = null;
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
					ULS.SendTraceTag(655568U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading ModifiedBy of workflow template file: {0}", new object[] { ex.ToString() });
				}
				if (userid == -1)
				{
					try
					{
						object obj = file.Item["Editor"];
						SPFieldUserValue spfieldUserValue = new SPFieldUserValue(file.Web, (string)obj);
						userid = spfieldUserValue.User.ID;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(19226910U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when getting fallback ModifiedBy of workflow template file: {0}", new object[] { ex2.ToString() });
					}
				}
				try
				{
					array = file.OpenBinary();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(6561863U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading bytes of workflow template file {0}", new object[] { ex3.ToString() });
					if (file.Exists)
					{
						ULS.SendTraceTag(6561864U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Workflow Template file cannot be retrieved, although the file exists.  Turning off auto association deletion until next iisreset.");
						SPWorkflowAssociationCollection.AllowAutodelete = false;
					}
				}
				return array;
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
				ULS.SendTraceTag(655569U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading CreatedBy of workflow template file: {0}", new object[] { ex4.ToString() });
			}
			if (userid == -1)
			{
				try
				{
					SPListItemVersionCollection versions2 = file.Item.Versions;
					SPListItemVersion versionFromID2 = versions2.GetVersionFromID(fileVer);
					object obj2 = versionFromID2["Editor"];
					SPFieldUserValue spfieldUserValue2 = new SPFieldUserValue(file.Web, (string)obj2);
					userid = spfieldUserValue2.User.ID;
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(19226911U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when getting fallback ModifiedBy of workflow template file: {0}", new object[] { ex5.ToString() });
				}
			}
			try
			{
				array = versionFromID.OpenBinary();
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(6561865U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Error when reading bytes of workflow template file version {0}", new object[] { ex6.ToString() });
				if (file.Exists)
				{
					ULS.SendTraceTag(6561866U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Workflow Template file cannot be retrieved, although the file exists.  Turning off auto association deletion until next iisreset.");
					SPWorkflowAssociationCollection.AllowAutodelete = false;
				}
			}
			return array;
		}

		// Token: 0x06017387 RID: 95111 RVA: 0x008DF354 File Offset: 0x008DD554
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

		// Token: 0x06017388 RID: 95112 RVA: 0x008DF394 File Offset: 0x008DD594
		internal static byte[] LoadWorkflowBytes(SPFile file, int fileVer, out int userid)
		{
			byte[] array = null;
			int num = (userid = -1);
			DateTime minValue = DateTime.MinValue;
			try
			{
				array = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(file, fileVer, out num, out minValue);
			}
			catch
			{
				throw;
			}
			userid = num;
			return array;
		}

		// Token: 0x06017389 RID: 95113 RVA: 0x008DF3D8 File Offset: 0x008DD5D8
		internal static byte[] LoadWorkflowBytes(SPFile file, string fileVer)
		{
			int num;
			return SPWorkflowNoCodeSupport.LoadWorkflowBytes(file, fileVer, out num);
		}

		// Token: 0x0601738A RID: 95114 RVA: 0x008DF3EE File Offset: 0x008DD5EE
		internal static byte[] LoadWorkflowBytes(SPFile file, string fileVer, out int userid)
		{
			if (fileVer != null && fileVer.Length > 0)
			{
				return SPWorkflowNoCodeSupport.LoadWorkflowBytes(file, SPWorkflowNoCodeSupport.VersionStringToNumber(fileVer), out userid);
			}
			return SPWorkflowNoCodeSupport.LoadWorkflowBytes(file, file.UIVersion, out userid);
		}

		// Token: 0x0601738B RID: 95115 RVA: 0x008DF418 File Offset: 0x008DD618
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

		// Token: 0x0601738C RID: 95116 RVA: 0x008DF4B8 File Offset: 0x008DD6B8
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

		// Token: 0x0601738D RID: 95117 RVA: 0x008DF630 File Offset: 0x008DD830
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

		// Token: 0x0601738E RID: 95118 RVA: 0x008DF6A8 File Offset: 0x008DD8A8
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

		// Token: 0x0601738F RID: 95119 RVA: 0x008DF7B4 File Offset: 0x008DD9B4
		internal static string WorkflowNameFromConfig(SPWeb web, XmlDocument configInfo)
		{
			string text = "Xoml";
			SPFile spfile = null;
			XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Name");
			if (xmlNode != null)
			{
				return xmlNode.Value;
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibID");
			Guid id;
			if (xmlNode == null)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibURL");
				SPList listByName = web.Lists.GetListByName(xmlNode.Value, false);
				if (listByName == null)
				{
					return "";
				}
				id = listByName.ID;
			}
			else
			{
				id = new Guid(xmlNode.Value);
			}
			if (configInfo.SelectSingleNode("/WorkflowConfig/Template[@Type=\"RulesOnly\"]") != null)
			{
				text = "Rules";
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@" + text + "ID");
			if (xmlNode != null)
			{
				int num = int.Parse(xmlNode.Value, CultureInfo.InvariantCulture);
				spfile = web.Lists[id].GetItemById(num).File;
			}
			else
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@" + text + "Href");
				if (xmlNode != null)
				{
					spfile = new SPFile(web, xmlNode.InnerText);
				}
			}
			if (spfile != null)
			{
				return spfile.ParentFolder.Name;
			}
			return "";
		}

		// Token: 0x06017390 RID: 95120 RVA: 0x008DF8C4 File Offset: 0x008DDAC4
		internal static int VersionStringToNumber(string versionString)
		{
			int num = 0;
			string text = versionString.Substring(1);
			string[] array = text.Split(new char[] { '.' }, 2);
			if (2 == array.Length)
			{
				num = int.Parse(array[0], CultureInfo.InvariantCulture) * SPFile.MAX_MINORVERSION + int.Parse(array[1], CultureInfo.InvariantCulture);
			}
			return num;
		}

		// Token: 0x06017391 RID: 95121 RVA: 0x008DF91C File Offset: 0x008DDB1C
		internal static string ConfigNameEncoding(SPFile configFile, string configVer)
		{
			int num = ((configVer != null && configVer.Length > 0) ? SPWorkflowNoCodeSupport.VersionStringToNumber(configVer) : configFile.UIVersion);
			return SPWorkflowNoCodeSupport.BuildConfigNameFromParts(configFile.Item.ParentList.ID, configFile.Item.ID, num);
		}

		// Token: 0x06017392 RID: 95122 RVA: 0x008DF968 File Offset: 0x008DDB68
		internal static string CreateAssociationName(string baseName, string configNameEncoding)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(baseName);
			stringBuilder.Append('\n');
			stringBuilder.Append('\n');
			stringBuilder.Append(configNameEncoding);
			return stringBuilder.ToString();
		}

		// Token: 0x06017393 RID: 95123 RVA: 0x008DF9A4 File Offset: 0x008DDBA4
		internal static bool DecodeAssociationName(string name, out string baseName, out string configName)
		{
			string[] array = name.Split(new char[] { '\n' }, 3);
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

		// Token: 0x06017394 RID: 95124 RVA: 0x008DF9E0 File Offset: 0x008DDBE0
		internal static bool CreateAndAddWorkflowTemplate(SPWeb web, string configXml, string configUrl, out SPWorkflowTemplate template)
		{
			XmlDocument xmlDocument = null;
			return SPWorkflowNoCodeSupport.CreateAndAddWorkflowTemplate(web, configXml, configUrl, out template, out xmlDocument);
		}

		// Token: 0x06017395 RID: 95125 RVA: 0x008DF9FC File Offset: 0x008DDBFC
		internal static bool CreateAndAddWorkflowTemplate(SPWeb web, string configXml, string configUrl, out SPWorkflowTemplate template, out XmlDocument configInfo)
		{
			SPFile spfile = new SPFile(web, configUrl);
			if (spfile == null)
			{
				throw new ArgumentException();
			}
			if (string.IsNullOrEmpty(configXml))
			{
				configXml = SPUtility.StringFromByteArray(spfile.OpenBinary());
			}
			configInfo = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(configXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				configInfo.Load(xmlTextReader);
			}
			string text = SPWorkflowNoCodeSupport.ConfigNameEncoding(spfile, "V1.0");
			string text2 = SPWorkflowNoCodeSupport.WorkflowNameFromConfig(web, configInfo);
			if (string.IsNullOrEmpty(text2))
			{
				template = null;
				return false;
			}
			template = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(web, text2, configInfo, text, (DateTime)spfile.Item[SPBuiltInFieldId.Modified]);
			if (template == null)
			{
				return false;
			}
			SPWorkflowManager.AddNoCodeTemplate(text, template);
			return true;
		}

		// Token: 0x06017396 RID: 95126 RVA: 0x008DFAC4 File Offset: 0x008DDCC4
		internal static bool DoWorkflowAssociateWithList(SPWeb web, string configXml, string configUrl, out SPWorkflowAssociation association)
		{
			association = null;
			SPWorkflowTemplate spworkflowTemplate = null;
			XmlDocument xmlDocument = null;
			if (!SPWorkflowNoCodeSupport.CreateAndAddWorkflowTemplate(web, configXml, configUrl, out spworkflowTemplate, out xmlDocument))
			{
				return false;
			}
			bool flag = SPWorkflowNoCodeSupport.AssociateDeclarativeWorkflow(web, spworkflowTemplate, xmlDocument, out association);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/WorkflowConfig/Association/@TaskListID");
			string text = ((xmlNode != null) ? xmlNode.Value : "");
			SPList splist = null;
			if (!string.IsNullOrEmpty(text))
			{
				splist = web.Lists[new Guid(text)];
				if (splist == null)
				{
					return flag;
				}
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/WorkflowConfig/ContentTypes/ContentType");
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				XmlElement xmlElement = xmlNode2 as XmlElement;
				if (xmlElement != null && xmlElement.GetAttribute("ContentTypeID").Length > 0)
				{
					WebPartPagesWebService.UpdateContentTypeXmlDocuments(splist, web, xmlElement);
				}
			}
			return flag;
		}

		// Token: 0x06017397 RID: 95127 RVA: 0x008DFBBC File Offset: 0x008DDDBC
		internal static string AssemblyNameFromConfig(SPWeb web, XmlDocument configInfo, out SPListTemplateType doclibType)
		{
			SPList splist = null;
			doclibType = SPListTemplateType.InvalidType;
			XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibID");
			if (xmlNode != null)
			{
				splist = web.Lists.GetListById(new Guid(xmlNode.Value), false);
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@DocLibURL");
			if (splist == null && xmlNode != null)
			{
				splist = web.Lists.GetListByName(xmlNode.Value, false);
			}
			if (splist == null && xmlNode != null)
			{
				string text = Utility.CanonicalizeFullOrRelativeUrl(xmlNode.Value, true);
				SPFolder spfolder;
				if (!SPKillSwitch.IsActivated(SPWorkflowNoCodeSupport.UsePathKillSwitch, "11/08/2016", "Use decoded Url"))
				{
					spfolder = web.GetFolder(SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(text, false)));
				}
				else
				{
					spfolder = web.GetFolder(text);
				}
				if (spfolder.Exists)
				{
					splist = spfolder.ParentListNoThrow;
				}
			}
			if (splist == null)
			{
				return "";
			}
			doclibType = splist.BaseTemplate;
			int num = -1;
			SPFile spfile = null;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@XomlID");
			if (xmlNode != null)
			{
				num = int.Parse(xmlNode.Value, CultureInfo.InvariantCulture);
				spfile = splist.GetItemById(num).File;
			}
			else
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@XomlHref");
				if (xmlNode != null)
				{
					spfile = new SPFile(web, xmlNode.InnerText);
					if (spfile.Item != null)
					{
						num = spfile.Item.ID;
					}
				}
			}
			if ((-1 == num || spfile == null) && configInfo.SelectSingleNode("/WorkflowConfig/Template[@Type=\"RulesOnly\"]") == null)
			{
				return "";
			}
			int num2 = 0;
			if (-1 != num && spfile != null)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@XomlVersion");
				if (xmlNode != null)
				{
					num2 = SPWorkflowNoCodeSupport.VersionStringToNumber(xmlNode.InnerText);
				}
				if (num2 == 0)
				{
					num2 = spfile.UIVersion;
				}
			}
			int num3 = -1;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RulesID");
			if (xmlNode != null)
			{
				num3 = int.Parse(xmlNode.Value, CultureInfo.InvariantCulture);
				spfile = splist.GetItemById(num3).File;
			}
			else
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RulesHref");
				if (xmlNode != null)
				{
					spfile = new SPFile(web, xmlNode.Value);
					if (spfile.Item != null)
					{
						num3 = spfile.Item.ID;
					}
				}
				else
				{
					num3 = -1;
				}
			}
			int num4 = 0;
			if (-1 != num3 && spfile != null)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RulesVersion");
				if (xmlNode != null)
				{
					num4 = SPWorkflowNoCodeSupport.VersionStringToNumber(xmlNode.InnerText);
				}
				if (num4 == 0)
				{
					num4 = spfile.UIVersion;
				}
			}
			return SPWorkflowNoCodeSupport.BuildAssemblyNameFromParts(splist.ID, num, num2, num3, num4);
		}

		// Token: 0x06017398 RID: 95128 RVA: 0x008DFE44 File Offset: 0x008DE044
		internal static SPWorkflowTemplate CreateWorkflowTemplate(SPWeb web, string friendlyName, string configNameEncoding)
		{
			SPWorkflowTemplate curTemplate = null;
			DateTime lastUpdated;
			int userId;
			SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				try
				{
					curTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(elevatedWeb, configNameEncoding, friendlyName, out userId, out lastUpdated);
				}
				catch (Exception)
				{
				}
			});
			return curTemplate;
		}

		// Token: 0x06017399 RID: 95129 RVA: 0x008DFE84 File Offset: 0x008DE084
		private static SPWorkflowTemplate CreateWorkflowTemplate(SPWeb web, string configNameEncoding, string friendlyName, out int userId, out DateTime lastUpdated)
		{
			Guid guid;
			int num;
			int num2;
			if (!SPWorkflowNoCodeSupport.ConvertConfigNameToParts(configNameEncoding, out guid, out num, out num2))
			{
				userId = 0;
				lastUpdated = web.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow);
				return null;
			}
			byte[] array = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(web, guid, num, num2, out userId, out lastUpdated);
			MemoryStream memoryStream = new MemoryStream(array);
			SPWorkflowTemplate spworkflowTemplate;
			using (StreamReader streamReader = new StreamReader(memoryStream))
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlReader xmlReader = XmlReader.Create(streamReader);
				xmlDocument.Load(xmlReader);
				spworkflowTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(web, friendlyName, xmlDocument, configNameEncoding, lastUpdated);
			}
			return spworkflowTemplate;
		}

		// Token: 0x0601739A RID: 95130 RVA: 0x008DFF2C File Offset: 0x008DE12C
		internal static SPWorkflowTemplate CreateWorkflowTemplate(SPWeb web, string friendlyName, XmlDocument configInfo, string configNameEncoding, DateTime lastUpdated)
		{
			string text = "Microsoft.SharePoint.Workflow.SPWinOeWorkflow";
			string text2 = SPAssemblyLoader.SharePointAssemblyName;
			string text3 = "Microsoft.SharePoint.Workflow.ROOT";
			string text4 = "Microsoft.SharePoint.Workflow.SPWinOeHostServices";
			string text5 = SPAssemblyLoader.SharePointAssemblyName;
			string text6 = "Microsoft.SharePoint.Workflow.SPWinOeEngine";
			string text7 = SPAssemblyLoader.SharePointAssemblyName;
			string text8 = null;
			string text9 = null;
			Hashtable hashtable = null;
			string text10 = SPUtility.GetLayoutsFolder(web) + "/WrkStat.aspx";
			bool flag = true;
			string text11 = null;
			XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@BaseID");
			if (xmlNode == null)
			{
				return null;
			}
			Guid guid = new Guid(xmlNode.Value);
			bool flag2 = configInfo.SelectSingleNode("/WorkflowConfig/Template[@Type=\"RulesOnly\"]") != null;
			if (flag2)
			{
				text = null;
				text2 = null;
				text3 = null;
				text4 = null;
				text5 = null;
				text6 = "Microsoft.SharePoint.Workflow.SPWinOeRulesEngine";
				text7 = SPAssemblyLoader.SharePointAssemblyName;
				flag = false;
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Ruleset");
				if (xmlNode != null)
				{
					text3 = xmlNode.Value;
				}
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Visibility");
			if (xmlNode != null)
			{
				text11 = xmlNode.Value;
			}
			bool flag3 = !string.IsNullOrEmpty(text11) && (string.Compare(text11, "public", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text11, "rootpublic", StringComparison.OrdinalIgnoreCase) == 0);
			SPListTemplateType splistTemplateType = SPListTemplateType.InvalidType;
			string text12 = SPWorkflowNoCodeSupport.AssemblyNameFromConfig(web, configInfo, out splistTemplateType);
			if (string.IsNullOrEmpty(text12))
			{
				return null;
			}
			SPWorkflowTemplateIdSet spworkflowTemplateIdSet = new SPWorkflowTemplateIdSet(guid, guid, text, text2, text3, text12, text4, text5, text6, text7);
			if (configInfo.SelectSingleNode("/WorkflowConfig/MetaData") == null)
			{
				hashtable = new Hashtable();
			}
			else
			{
				hashtable = Microsoft.SharePoint.WorkflowUtil.XmlUtil.XmlToHashtable2(configInfo.SelectSingleNode("/WorkflowConfig/MetaData").OuterXml);
			}
			hashtable["DeclarativeConfiguration"] = configNameEncoding;
			hashtable["ScopeID"] = SPWorkflowManager.ScopeIdFromWebAndTemplateType(web, text11, splistTemplateType);
			hashtable["Visibility"] = text11;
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
				text8 = xmlNode.Value;
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@AssociationURL");
			if (xmlNode != null)
			{
				text9 = xmlNode.Value;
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
					flag = false;
				}
				else if (innerText3.Equals("true"))
				{
					flag = true;
				}
			}
			SPContentTypeId system = SPBuiltInContentTypeId.System;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@TaskContentType");
			if (xmlNode != null)
			{
				system = new SPContentTypeId(xmlNode.Value);
			}
			XmlNodeList xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/MetaData/TaskForms/TaskForm");
			if (xmlNodeList.Count > 0)
			{
				string text13 = "Task{0}_FormURN";
				IEnumerator enumerator = xmlNodeList.GetEnumerator();
				bool flag4 = enumerator.MoveNext();
				while (flag4)
				{
					XmlElement xmlElement = enumerator.Current as XmlElement;
					if (xmlElement != null)
					{
						string text14 = string.Format(CultureInfo.InvariantCulture, text13, new object[] { xmlElement.GetAttribute("TaskType") });
						string attribute = xmlElement.GetAttribute("FormUrn");
						hashtable[text14] = attribute;
					}
					flag4 = enumerator.MoveNext();
				}
			}
			xmlNodeList = configInfo.SelectNodes("/WorkflowConfig/MetaData/Modifications/Modification");
			string text15 = "Modification_{0}_FormURN";
			string text16 = "Modification_{0}_NameFormat";
			if (xmlNodeList.Count > 0)
			{
				IEnumerator enumerator2 = xmlNodeList.GetEnumerator();
				bool flag5 = enumerator2.MoveNext();
				while (flag5)
				{
					XmlElement xmlElement2 = enumerator2.Current as XmlElement;
					if (xmlElement2 != null)
					{
						string text17 = string.Format(CultureInfo.InvariantCulture, text15, new object[] { xmlElement2.GetAttribute("TypeId") });
						string attribute2 = xmlElement2.GetAttribute("FormURN");
						hashtable[text17] = attribute2;
						string text18 = string.Format(CultureInfo.InvariantCulture, text16, new object[] { xmlElement2.GetAttribute("TypeId") });
						string attribute3 = xmlElement2.GetAttribute("NameFormat");
						hashtable[text18] = attribute3;
					}
					flag5 = enumerator2.MoveNext();
				}
			}
			XmlNode xmlNode2 = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/Modifications/@ModificationUrl");
			string text19 = null;
			if (xmlNode2 != null)
			{
				text19 = xmlNode2.Value;
				hashtable["Modification_Format"] = "<my:myFields xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:my=\"http://schemas.microsoft.com/office/infopath/2003/myXSD\" xmlns:pc=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\">{0}</my:myFields>";
			}
			if (hashtable["ExtendedStatusColumnValues"] == null)
			{
				hashtable["ExtendedStatusColumnValues"] = "<StatusColumnValue>" + SPResource.GetString("WorkflowStatusNoCodeWorkflowStopped", new object[0]) + "</StatusColumnValue>";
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
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode3 = (XmlNode)obj;
					string value2 = xmlNode3.Attributes["Name"].Value;
					string value3 = xmlNode3.Attributes["ID"].Value;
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
			hashtable["RulesOnly"] = flag2;
			SPWorkflowTemplate spworkflowTemplate = new SPWorkflowTemplate(friendlyName, text9, text8, text19, text10, system, spworkflowTemplateIdSet, hashtable);
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@Description");
			if (xmlNode != null)
			{
				spworkflowTemplate.Description = xmlNode.Value;
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Initiation/DefaultData");
			if (xmlNode != null && !string.IsNullOrEmpty(xmlNode.InnerXml))
			{
				spworkflowTemplate.AssociationData = xmlNode.InnerXml;
			}
			else
			{
				Hashtable hashtable3 = SPWorkflowNoCodeSupport.HashtableFromInitParams(configInfo);
				if (hashtable3 != null && hashtable3.Count > 0)
				{
					spworkflowTemplate.AssociationData = Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable3);
				}
			}
			spworkflowTemplate.StatusColumn = flag;
			if (flag3)
			{
				List<SPContentTypeId> list = new List<SPContentTypeId>();
				XmlNodeList xmlNodeList2 = configInfo.SelectNodes("/WorkflowConfig/ContentTypes/ContentType");
				foreach (object obj2 in xmlNodeList2)
				{
					XmlNode xmlNode4 = (XmlNode)obj2;
					XmlElement xmlElement3 = xmlNode4 as XmlElement;
					if (xmlElement3 != null)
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
					spworkflowTemplate.TaskListContentTypeIds = list.ToArray();
					xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/ContentTypes");
					hashtable["ContentTypes"] = xmlNode.InnerXml;
				}
			}
			spworkflowTemplate.AllowManual = false;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@StartManually");
			if (xmlNode == null)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartManually");
			}
			if (xmlNode != null && !flag2)
			{
				string value4 = xmlNode.Value;
				if (string.Compare(value4, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AllowManual = true;
				}
			}
			spworkflowTemplate.PermissionsManual = SPBasePermissions.EditListItems;
			if (spworkflowTemplate.AllowManual && !flag2)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@RequireManagePermission");
				if (xmlNode != null)
				{
					string value5 = xmlNode.Value;
					if (string.Compare(value5, "true", StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (configInfo.SelectSingleNode("/WorkflowConfig/Association/@ListID") != null)
						{
							spworkflowTemplate.PermissionsManual = SPBasePermissions.ManageLists;
						}
						else if (!flag3)
						{
							spworkflowTemplate.PermissionsManual = SPBasePermissions.ManageWeb;
						}
					}
				}
			}
			spworkflowTemplate.AutoStartCreate = flag3;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@StartOnCreate");
			if (xmlNode == null)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartOnCreate");
			}
			if (xmlNode != null && !flag2)
			{
				string value6 = xmlNode.Value;
				if (string.Compare(value6, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AutoStartCreate = true;
				}
				else if (string.Compare(value6, "false", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AutoStartCreate = false;
				}
			}
			spworkflowTemplate.AutoStartChange = flag3;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@StartOnChange");
			if (xmlNode == null)
			{
				xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartOnChange");
			}
			if (xmlNode != null && !flag2)
			{
				string value7 = xmlNode.Value;
				if (string.Compare(value7, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AutoStartChange = true;
				}
				else if (string.Compare(value7, "false", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AutoStartChange = false;
				}
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Template/@AllowStartOnMajorCheckin");
			if (xmlNode != null && !flag2)
			{
				string value8 = xmlNode.Value;
				if (string.Compare(value8, "true", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AllowDefaultContentApproval = true;
				}
				else if (string.Compare(value8, "false", StringComparison.OrdinalIgnoreCase) == 0)
				{
					spworkflowTemplate.AllowDefaultContentApproval = false;
				}
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/HasTaskList");
			if (xmlNode != null)
			{
				if (xmlNode.InnerText.Equals("false"))
				{
					spworkflowTemplate.NoTaskList = true;
				}
				else if (xmlNode.InnerText.Equals("true"))
				{
					spworkflowTemplate.NoTaskList = false;
				}
			}
			else
			{
				spworkflowTemplate.NoTaskList = flag2;
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/MetaData/HasHistoryList");
			if (xmlNode != null)
			{
				if (xmlNode.InnerText.Equals("false"))
				{
					spworkflowTemplate.NoHistoryList = true;
				}
				else if (xmlNode.InnerText.Equals("true"))
				{
					spworkflowTemplate.NoHistoryList = false;
				}
			}
			else
			{
				spworkflowTemplate.NoHistoryList = flag2;
			}
			spworkflowTemplate.IsPrivateTemplate = !flag3;
			return spworkflowTemplate;
		}

		// Token: 0x0601739B RID: 95131 RVA: 0x008E09BC File Offset: 0x008DEBBC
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
					object obj = enumerator.Current;
					XmlElement xmlElement = obj as XmlElement;
					if (xmlElement != null)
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

		// Token: 0x0601739C RID: 95132 RVA: 0x008E0A54 File Offset: 0x008DEC54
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

		// Token: 0x0601739D RID: 95133 RVA: 0x008E0A7C File Offset: 0x008DEC7C
		internal static bool DoWorkflowValidateWorkflowMarkup(byte[] workflowMarkupBytes, byte[] rulesBytes, SPWeb web)
		{
			CompilationPacket compilationPacket = SPNoCodeXomlCompiler.CompileBytes(workflowMarkupBytes, rulesBytes, true, null, web, false);
			Assembly compiledAssembly = compilationPacket.CompiledAssembly;
			if (compiledAssembly != null && !compilationPacket.Errors.HasErrors)
			{
				return true;
			}
			throw new SPException(SPNoCodeXomlCompiler.BuildErrorString(compilationPacket.Errors));
		}

		// Token: 0x0601739E RID: 95134 RVA: 0x008E0AC4 File Offset: 0x008DECC4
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
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string value = xmlNode.Attributes["ID"].Value;
				SPField fieldById = web.AvailableFields.GetFieldById(new Guid(value), false);
				if (fieldById == null)
				{
					throw new SPWorkflowExtendedFieldException(SPResource.GetString("WorkflowSiteColumnDoesNotExistError", new object[0]));
				}
				if (list.Fields.GetFieldById(new Guid(value), false) == null)
				{
					list.Fields.AddFieldAsXml(fieldById.SchemaXml);
				}
			}
		}

		// Token: 0x0601739F RID: 95135 RVA: 0x008E0BC8 File Offset: 0x008DEDC8
		internal static bool AssociateDeclarativeWorkflow(SPWeb web, SPWorkflowTemplate template, XmlDocument configInfo)
		{
			SPWorkflowAssociation spworkflowAssociation = null;
			return SPWorkflowNoCodeSupport.AssociateDeclarativeWorkflow(web, template, configInfo, out spworkflowAssociation);
		}

		// Token: 0x060173A0 RID: 95136 RVA: 0x008E0BE4 File Offset: 0x008DEDE4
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
			SPWorkflowAssociationCollection spworkflowAssociationCollection = null;
			SPWorkflowAssociation spworkflowAssociation = null;
			string text = null;
			string text2 = null;
			SPList splist = null;
			SPList splist2 = null;
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			bool isPrivateTemplate = template.IsPrivateTemplate;
			SPList splist3 = null;
			XmlNode xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@ListID");
			if (xmlNode != null)
			{
				spbasePermissions = SPBasePermissions.ManageLists;
				splist3 = web.Lists[new Guid(xmlNode.Value)];
				spworkflowAssociationCollection = splist3.WorkflowAssociations;
			}
			else
			{
				spbasePermissions = SPBasePermissions.ManageWeb;
				spworkflowAssociationCollection = web.WorkflowAssociations;
			}
			if (spworkflowAssociationCollection.Count > 0)
			{
				spworkflowAssociation = spworkflowAssociationCollection.GetAssociationByBaseID(template.BaseId, true);
			}
			text = SPWorkflowNoCodeSupport.GenerateUniqueAssociationName(web, configInfo, spworkflowAssociationCollection, spworkflowAssociation);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (spworkflowAssociation != null)
			{
				text2 = SPWorkflowNoCodeSupport.GenerateUniqueOldAssociationName(web, spworkflowAssociationCollection, spworkflowAssociation, text);
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@TaskListID");
			try
			{
				Guid empty = Guid.Empty;
				if (xmlNode != null)
				{
					empty = new Guid(xmlNode.Value);
					splist = SPWorkflowAssociation.EnsureTaskList(web, null, null, empty, false);
				}
				if (splist == null)
				{
					string @string = CoreResource.GetString(ResourceGroup.WebPartPage, "TaskDefaultListName", new object[0]);
					splist = SPWorkflowAssociation.EnsureTaskList(web, text, @string, empty, true);
				}
			}
			catch (FormatException)
			{
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@HistoryListID");
			try
			{
				Guid empty2 = Guid.Empty;
				if (xmlNode != null)
				{
					empty2 = new Guid(xmlNode.Value);
					splist2 = SPWorkflowAssociation.EnsureHistoryList(web, null, null, empty2, false);
				}
				if (splist2 == null)
				{
					string string2 = CoreResource.GetString(ResourceGroup.WebPartPage, "WorkflowHistoryDefaultListName", new object[0]);
					splist2 = SPWorkflowAssociation.EnsureHistoryList(web, text, string2, empty2, true);
				}
			}
			catch (FormatException)
			{
			}
			template.IsPrivateTemplate = false;
			newAssociation = new SPWorkflowAssociation(template, text, splist, splist2);
			template.IsPrivateTemplate = isPrivateTemplate;
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@StartManually");
			if (template.AllowManual && xmlNode != null)
			{
				newAssociation.AllowManual = string.Compare(xmlNode.Value, "true", StringComparison.OrdinalIgnoreCase) == 0;
			}
			xmlNode = configInfo.SelectSingleNode("/WorkflowConfig/Association/@RequireManagePermission");
			if (xmlNode != null && string.Compare(xmlNode.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				newAssociation.PermissionsManual = spbasePermissions;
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
			if (spworkflowAssociation != null)
			{
				newAssociation.InternalNameStatusField = spworkflowAssociation.InternalNameStatusField;
				newAssociation.StatusColumnShown = spworkflowAssociation.StatusColumnShown;
				spworkflowAssociation.Name = text2;
				spworkflowAssociation.Enabled = false;
				spworkflowAssociation.Update();
			}
			if (spworkflowAssociation != null && splist3 != null && !string.IsNullOrEmpty(newAssociation.InternalNameStatusField) && spworkflowAssociation.BaseId == newAssociation.BaseId && spworkflowAssociation.InternalName != newAssociation.InternalName)
			{
				StringCollection statusChoices = spworkflowAssociation.BaseTemplate.GetStatusChoices(web);
				StringCollection statusChoices2 = newAssociation.BaseTemplate.GetStatusChoices(web);
				if (statusChoices.Count < statusChoices2.Count)
				{
					SPFieldWorkflowStatus spfieldWorkflowStatus = splist3.Fields.GetFieldByInternalName(spworkflowAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
					if (spworkflowAssociation.BaseTemplate.StatusUrl != newAssociation.BaseTemplate.StatusUrl)
					{
						spfieldWorkflowStatus.Init(newAssociation.BaseTemplate.StatusUrl, null);
					}
					spfieldWorkflowStatus.UpdateChoiceCollection(statusChoices2);
					spfieldWorkflowStatus.Update();
				}
			}
			spworkflowAssociationCollection.Add(newAssociation);
			newAssociation.Update();
			return true;
		}

		// Token: 0x060173A1 RID: 95137 RVA: 0x008E0F84 File Offset: 0x008DF184
		private static string GenerateUniqueAssociationName(SPWeb web, XmlDocument configInfo, SPWorkflowAssociationCollection associations, SPWorkflowAssociation oldAssociation)
		{
			string text = SPWorkflowNoCodeSupport.WorkflowNameFromConfig(web, configInfo);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			string text2 = text;
			SPWorkflowAssociation associationByName = associations.GetAssociationByName(text2, CultureInfo.InvariantCulture);
			if (associationByName != null && (oldAssociation == null || associationByName.Id != oldAssociation.Id))
			{
				string text3 = "{0} ({1})";
				for (int i = 1; i < 100; i++)
				{
					text2 = string.Format(CultureInfo.InvariantCulture, text3, new object[] { text, i });
					if (associations.GetAssociationByName(text2, CultureInfo.InvariantCulture) == null)
					{
						break;
					}
				}
			}
			return text2;
		}

		// Token: 0x060173A2 RID: 95138 RVA: 0x008E101C File Offset: 0x008DF21C
		private static string GenerateUniqueOldAssociationName(SPWeb web, SPWorkflowAssociationCollection associations, SPWorkflowAssociation oldAssociation, string newAssociationName)
		{
			string @string = CoreResource.GetString(ResourceGroup.WebPartPage, "DeclarativeWorkflowAssociationNameFormat", new object[0]);
			string string2 = CoreResource.GetString(ResourceGroup.WebPartPage, "DeclarativeWorkflowAssociationNameFormatTiebreak", new object[0]);
			int i = 1;
			string text = web.RegionalSettings.TimeZone.UTCToLocalTime(oldAssociation.Created).ToString("G", web.Locale);
			string text2 = string.Format(CultureInfo.InvariantCulture, @string, new object[] { newAssociationName, text });
			if (associations.GetAssociationByName(text2, CultureInfo.InvariantCulture) == null)
			{
				return text2;
			}
			while (i < 100)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, string2, new object[] { newAssociationName, text, i });
				if (associations.GetAssociationByName(text2, CultureInfo.InvariantCulture) == null)
				{
					break;
				}
				i++;
			}
			return text2;
		}

		// Token: 0x060173A3 RID: 95139 RVA: 0x008E10F8 File Offset: 0x008DF2F8
		internal static SPWorkflowAssociation ReassociateDeclarativeWorkflow(SPWeb web, SPWorkflowTemplate template, SPWorkflowAssociation oldAssociation)
		{
			if (template == null || web == null || oldAssociation == null)
			{
				return null;
			}
			SPWorkflowAssociationCollection parentCollection = oldAssociation.ParentCollection;
			SPWorkflowAssociation spworkflowAssociation = null;
			string name = oldAssociation.Name;
			string text = null;
			bool isPrivateTemplate = template.IsPrivateTemplate;
			SPFieldWorkflowStatus spfieldWorkflowStatus = null;
			if (oldAssociation != null)
			{
				text = SPWorkflowNoCodeSupport.GenerateUniqueOldAssociationName(web, parentCollection, oldAssociation, name);
			}
			template.IsPrivateTemplate = false;
			if (oldAssociation.ParentCollection.CollectionType != SPWorkflowAssociationCollectionType.ContentType)
			{
				spworkflowAssociation = new SPWorkflowAssociation(template, name, web.Lists[oldAssociation.TaskListId], web.Lists[oldAssociation.HistoryListId]);
			}
			else
			{
				spworkflowAssociation = new SPWorkflowAssociation(template, name, oldAssociation.TaskListTitle, oldAssociation.HistoryListTitle);
			}
			template.IsPrivateTemplate = isPrivateTemplate;
			spworkflowAssociation.ParentCollection = parentCollection;
			spworkflowAssociation.Configuration = oldAssociation.Configuration;
			spworkflowAssociation.Description = oldAssociation.Description;
			spworkflowAssociation.AutoCleanupDays = oldAssociation.AutoCleanupDays;
			spworkflowAssociation.InitAuthor(oldAssociation.Author);
			spworkflowAssociation.AllowManual = template.AllowManual && oldAssociation.AllowManual;
			spworkflowAssociation.PermissionsManual = oldAssociation.PermissionsManual;
			spworkflowAssociation.AutoStartCreate = template.AutoStartCreate && oldAssociation.AutoStartCreate;
			spworkflowAssociation.AutoStartChange = template.AutoStartChange && oldAssociation.AutoStartChange;
			spworkflowAssociation.InternalNameStatusField = oldAssociation.InternalNameStatusField;
			spworkflowAssociation.StatusColumnShown = oldAssociation.StatusColumnShown;
			if (spworkflowAssociation.AssociationData != oldAssociation.AssociationData)
			{
				spworkflowAssociation.AssociationData = SPWorkflowNoCodeSupport.CopyDefaultValuesFromOldAssocData(spworkflowAssociation.MetaData["Initiation_Parameters"] as string, spworkflowAssociation.AssociationData, oldAssociation.AssociationData);
			}
			if (oldAssociation != null && oldAssociation.ParentList != null && !string.IsNullOrEmpty(spworkflowAssociation.InternalNameStatusField))
			{
				StringCollection statusChoices = oldAssociation.BaseTemplate.GetStatusChoices(web);
				StringCollection statusChoices2 = template.GetStatusChoices(web);
				if (statusChoices.Count < statusChoices2.Count)
				{
					spfieldWorkflowStatus = oldAssociation.ParentList.Fields.GetFieldByInternalName(oldAssociation.InternalNameStatusField) as SPFieldWorkflowStatus;
					if (oldAssociation.BaseTemplate.StatusUrl != spworkflowAssociation.BaseTemplate.StatusUrl)
					{
						spfieldWorkflowStatus.Init(spworkflowAssociation.BaseTemplate.StatusUrl, null);
					}
					spfieldWorkflowStatus.UpdateChoiceCollection(statusChoices2);
					spfieldWorkflowStatus.Update();
				}
			}
			oldAssociation.Name = text;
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
				parentCollection.Add(spworkflowAssociation);
				spworkflowAssociation.Update();
				if (spfieldWorkflowStatus != null)
				{
					spfieldWorkflowStatus.Update();
				}
				if (spworkflowAssociation.ParentList != null && spworkflowAssociation.ParentList.DefaultContentApprovalWorkflowId == oldAssociation.Id)
				{
					spworkflowAssociation.ParentList.DefaultContentApprovalWorkflowId = spworkflowAssociation.Id;
					spworkflowAssociation.ParentList.Update();
				}
			}
			finally
			{
				web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return spworkflowAssociation;
		}

		// Token: 0x060173A4 RID: 95140 RVA: 0x008E13CC File Offset: 0x008DF5CC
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
				using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(oldAssociationData)))
				{
					xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument3.Load(xmlTextReader3);
				}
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
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlAttribute xmlAttribute = xmlNode.Attributes["Name"];
				if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
				{
					XmlNode xmlNode2 = SPWorkflowNoCodeSupport.SelectSingleNodeFromAssocData(xmlDocument3, xmlAttribute.Value, xmlNamespaceManager);
					XmlNode xmlNode3 = SPWorkflowNoCodeSupport.SelectSingleNodeFromAssocData(xmlDocument2, xmlAttribute.Value, xmlNamespaceManager);
					if (xmlNode2 != null && xmlNode3 != null)
					{
						XmlNodeList xmlNodeList2 = ((xmlNamespaceManager != null) ? xmlNode2.SelectNodes("d:Assignment", xmlNamespaceManager) : null);
						if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
						{
							XmlNode xmlNode4 = xmlNode3.SelectSingleNode("d:Assignment", xmlNamespaceManager);
							if (xmlNode4 == null)
							{
								continue;
							}
							xmlNode3.RemoveAll();
							using (IEnumerator enumerator2 = xmlNodeList2.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									XmlNode xmlNode5 = (XmlNode)obj2;
									XmlNode xmlNode6 = xmlNode3.AppendChild(xmlNode4.Clone());
									foreach (object obj3 in xmlNode5.ChildNodes)
									{
										XmlNode xmlNode7 = (XmlNode)obj3;
										XmlNode xmlNode8 = xmlNode6.SelectSingleNode("d:" + xmlNode7.LocalName, xmlNamespaceManager);
										if (xmlNode8 != null && !string.IsNullOrEmpty(xmlNode7.InnerXml))
										{
											SPWorkflowNoCodeSupport.CopyAssocField(xmlNode8, xmlNode7);
										}
									}
								}
								continue;
							}
						}
						if (!string.IsNullOrEmpty(xmlNode2.InnerXml))
						{
							SPWorkflowNoCodeSupport.CopyAssocField(xmlNode3, xmlNode2);
						}
					}
				}
			}
			return xmlDocument2.InnerXml;
		}

		// Token: 0x060173A5 RID: 95141 RVA: 0x008E178C File Offset: 0x008DF98C
		private static XmlNode SelectSingleNodeFromAssocData(XmlDocument xdAssociation, string fieldName, XmlNamespaceManager nsMgr)
		{
			XmlNode xmlNode;
			if (xdAssociation.FirstChild.LocalName == "myFields" && nsMgr != null)
			{
				string text = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW/d:" + fieldName;
				xmlNode = xdAssociation.SelectSingleNode(text, nsMgr);
			}
			else
			{
				string text = "//*[local-name()='" + fieldName + "']";
				xmlNode = xdAssociation.SelectSingleNode(text);
			}
			return xmlNode;
		}

		// Token: 0x060173A6 RID: 95142 RVA: 0x008E17E8 File Offset: 0x008DF9E8
		private static void CopyAssocField(XmlNode xnNewField, XmlNode xnOldField)
		{
			xnNewField.InnerXml = xnOldField.InnerXml;
			XmlAttribute xmlAttribute = xnNewField.Attributes["xsi:nil"];
			if (xmlAttribute != null && string.Compare(xmlAttribute.Value, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				xnNewField.Attributes.Remove(xmlAttribute);
			}
			foreach (object obj in xnOldField.Attributes)
			{
				XmlAttribute xmlAttribute2 = (XmlAttribute)obj;
				XmlAttribute xmlAttribute3 = xnNewField.Attributes[xmlAttribute2.Name];
				if (xmlAttribute3 != null && !string.IsNullOrEmpty(xmlAttribute2.Value))
				{
					xmlAttribute3.Value = xmlAttribute2.Value;
				}
			}
		}

		// Token: 0x060173A7 RID: 95143 RVA: 0x008E18AC File Offset: 0x008DFAAC
		internal static bool IsSignaturesRequiredAssociation(SPWorkflowAssociation wa)
		{
			if (wa == null)
			{
				throw new ArgumentNullException("wa");
			}
			string text = wa["AssociationCategories"] as string;
			return !string.IsNullOrEmpty(text) && text.Contains("SigClientRequired");
		}

		// Token: 0x060173A8 RID: 95144 RVA: 0x008E18F0 File Offset: 0x008DFAF0
		internal static bool IsSupportedFileTypeForSignaturesRequiredAssociation(SPFile file)
		{
			if (file == null)
			{
				return false;
			}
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
			string text2;
			switch (text2 = text.ToUpperInvariant())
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
			}
			return false;
		}

		// Token: 0x0400F06C RID: 61548
		private static readonly Guid UsePathKillSwitch = new Guid("5E18C12A-967D-4690-9060-A41F7151598E");
	}
}
