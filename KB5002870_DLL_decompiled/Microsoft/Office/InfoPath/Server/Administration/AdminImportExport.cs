using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("dcfd0539-7216-4696-a1bc-7a61938da8da")]
internal sealed class AdminImportExport
{
	private class SolutionFileRecord
	{
		public readonly string LocalCabPath;

		public readonly string PhysicalFilePath;

		internal SolutionFileRecord(string name, string cabPath, string filePath)
		{
			LocalCabPath = cabPath;
			PhysicalFilePath = filePath;
		}
	}

	public const string ManifestRootElement = "manifest";

	public const string ManifestSourceVersionAttribute = "sourceversion";

	public const string FormTemplateNodeName = "adminformtemplate";

	public const string FormTemplateGroupName = "adminformtemplates";

	public const string FormTemplateFormIdAttribute = "formid";

	public const string FormTemplateFeatureIdAttribute = "featureid";

	public const string FormTemplateXsnAttribute = "xsn";

	public const string FormTemplateCategoryAttribute = "category";

	public const string FormTemplateQuiesceStatusAttribute = "quiescestatus";

	public const string DataConnectionNodeName = "dataconnectionfile";

	public const string DataConnectionGroupName = "dataconnectionfiles";

	public const string DataConnectionUdcxAttribute = "udcx";

	public const string DataConnectionWebAccessibleAttribute = "webaccessible";

	public const string DataConnectionCategoryAttribute = "category";

	public const string DataConnectionDisplayNameAttribute = "displayname";

	public const string DataConnectionDescriptionAttribute = "description";

	public const string ManifestFileName = "manifest.xml";

	public const string FormTemplatesFolderName = "forms";

	public const string DataConnectionsFolderName = "dataconnections";

	internal static void ExportAdminObjects(FormsService service, string path, out List<string> warnings, out List<string> errors)
	{
		if (!SPFarm.Local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		warnings = new List<string>();
		errors = new List<string>();
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
		string text = Path.Combine(temporaryFolder.Location, "manifest.xml");
		List<SolutionFileRecord> list = new List<SolutionFileRecord>();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		using (XmlWriter xw = XmlWriter.Create(text, xmlWriterSettings))
		{
			WriteManifest(xw, service, temporaryFolder.Location, list, warnings, errors);
		}
		list.Add(new SolutionFileRecord(Path.GetFileName("manifest.xml"), "manifest.xml", text));
		CabinetInfo cabinetInfo = new CabinetInfo(path);
		int count = list.Count;
		string[] array = new string[count];
		string[] array2 = new string[count];
		ULS.SendTraceTag(1831958895u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "ExportAdminObjects: creating CAB with {0} files", count);
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Verbose);
		for (int i = 0; i < count; i++)
		{
			SolutionFileRecord solutionFileRecord = list[i];
			array[i] = solutionFileRecord.PhysicalFilePath;
			array2[i] = solutionFileRecord.LocalCabPath;
			if (flag)
			{
				FileInfo fileInfo = new FileInfo(array[i]);
				ULS.SendTraceTag(1831958896u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Verbose, "ExportAdminObjects: file={0}, size={1}", array[i], fileInfo.Length);
			}
		}
		cabinetInfo.CompressFiles(temporaryFolder.Location, array, array2, CabinetCompressionLevel.MsZip, null);
	}

	private static void WriteManifest(XmlWriter xw, FormsService service, string tempFolder, List<SolutionFileRecord> fileNames, List<string> warnings, List<string> errors)
	{
		xw.WriteStartDocument();
		xw.WriteStartElement("manifest");
		xw.WriteAttributeString("sourceversion", "16.0.0.0");
		WriteFormTemplates(xw, service, tempFolder, fileNames, warnings, errors);
		WriteDataConnections(xw, service, tempFolder, fileNames);
		xw.WriteEndElement();
		xw.WriteEndDocument();
	}

	private static void WriteFormTemplates(XmlWriter xw, FormsService service, string tempFolder, List<SolutionFileRecord> fileNames, List<string> warnings, List<string> errors)
	{
		xw.WriteStartElement("adminformtemplates");
		string path = Path.Combine(tempFolder, "forms");
		Directory.CreateDirectory(path);
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)service.FormTemplates)
		{
			if (!item.InternallyDeployed || item.SolutionId == Guid.Empty)
			{
				string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminExportFormTemplateNotInternallyDeployed), new object[1] { item.OriginalFileName });
				warnings.Add(text);
				ULS.SendTraceTag(1831958898u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, text);
				continue;
			}
			if (!item.PhysicalFilesAvailable)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminExportFormTemplateNotAvailable), new object[1] { item.OriginalFileName });
				errors.Add(text2);
				ULS.SendTraceTag(1831958899u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, text2);
				continue;
			}
			string text3 = Path.Combine("forms", item.OriginalFileName);
			string physicalFilePath = item.GetLatestVersion().PhysicalFilePath;
			if (!File.Exists(physicalFilePath))
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminExportFileNotFound), new object[1] { item.OriginalFileName });
				errors.Add(text4);
				ULS.SendTraceTag(1831958900u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, text4);
				continue;
			}
			fileNames.Add(new SolutionFileRecord(Path.GetFileName(text3), text3, physicalFilePath));
			xw.WriteStartElement("adminformtemplate");
			xw.WriteAttributeString("formid", item.FormId);
			xw.WriteAttributeString("featureid", item.FeatureId.ToString());
			xw.WriteAttributeString("xsn", item.OriginalFileName);
			xw.WriteAttributeString("category", item.Category);
			xw.WriteAttributeString("quiescestatus", Enum.GetName(typeof(FormTemplate.QuiesceMode), item.QuiesceStatus));
			xw.WriteEndElement();
		}
		xw.WriteEndElement();
	}

	private static void WriteDataConnections(XmlWriter xw, FormsService service, string tempFolder, List<SolutionFileRecord> fileNames)
	{
		xw.WriteStartElement("dataconnectionfiles");
		string path = Path.Combine(tempFolder, "dataconnections");
		Directory.CreateDirectory(path);
		foreach (DataConnectionFile item in (SPPersistedObjectCollection<DataConnectionFile>)(object)service.DataConnectionFiles)
		{
			string text = Path.Combine("dataconnections", ((SPPersistedObject)item).Name);
			string text2 = Path.Combine(tempFolder, text);
			ULS.ShipAssertTag(1831958901u, ULSCat.msoulscat_formservices_maintenance, !File.Exists(text2), "File already exists for the data connection {0} ({1}): {2}", ((SPPersistedObject)item).Name, ((SPPersistedObject)item).Id, text2);
			using (StreamWriter streamWriter = new StreamWriter(text2))
			{
				streamWriter.Write(item.Xml);
			}
			fileNames.Add(new SolutionFileRecord(Path.GetFileName(text), text, text2));
			xw.WriteStartElement("dataconnectionfile");
			xw.WriteAttributeString("udcx", ((SPPersistedObject)item).Name);
			xw.WriteAttributeString("webaccessible", item.WebAccessible.ToString());
			xw.WriteAttributeString("category", item.Category);
			xw.WriteAttributeString("displayname", item.DisplayName);
			xw.WriteAttributeString("description", item.Description);
			xw.WriteEndElement();
		}
		xw.WriteEndElement();
	}

	internal static void ImportAdminObjects(FormsService service, string path, out List<string> warnings, out List<string> errors)
	{
		ImportAdminObjects(service, path, null, null, flagUnquiesce: false, out warnings, out errors);
	}

	internal static void ImportAdminObjects(FormsService service, string path, string paramForm, string paramUdcx, bool flagUnquiesce, out List<string> warnings, out List<string> errors)
	{
		if (!SPFarm.Local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		warnings = new List<string>();
		errors = new List<string>();
		using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
		string url = Path.Combine(temporaryFolder.Location, "manifest.xml");
		CabinetInfo cabinetInfo = new CabinetInfo(path);
		cabinetInfo.ExtractAll(temporaryFolder.Location);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(url))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		ReadManifest(xmlDocument.CreateNavigator(), service, temporaryFolder, warnings, errors, paramForm, paramUdcx, flagUnquiesce);
	}

	private static void ReadManifest(XPathNavigator currentLoc, FormsService service, TemporaryFolder tempFolder, List<string> warnings, List<string> errors, string paramForm, string paramUdcx, bool flagUnquiesce)
	{
		XPathNavigator xPathNavigator = currentLoc.SelectSingleNode("manifest");
		if (xPathNavigator == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportSectionNotFound), new object[1] { "manifest" });
			errors.Add(text);
			ULS.SendTraceTag(1831958902u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, text);
			return;
		}
		string attribute = xPathNavigator.GetAttribute("sourceversion", string.Empty);
		Version version = new Version(attribute);
		Version version2 = new Version("16.0.0.0");
		ULS.SendTraceTag(1831958903u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Medium, "ImportAdminObjects: vExport: {0}  vImport: {1}  compare: {2}", version.ToString(), version2.ToString(), version2.CompareTo(version));
		if (version2.CompareTo(version) < 0)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportManifestVersionFailed), new object[2]
			{
				version.ToString(),
				version2.ToString()
			});
			errors.Add(text2);
			ULS.SendTraceTag(1831958904u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text2);
			return;
		}
		if (!string.IsNullOrEmpty(paramForm) || string.IsNullOrEmpty(paramUdcx))
		{
			ReadFormTemplates(xPathNavigator, service, tempFolder, warnings, errors, paramForm, flagUnquiesce);
		}
		if (!string.IsNullOrEmpty(paramUdcx) || string.IsNullOrEmpty(paramForm))
		{
			ReadDataConnections(xPathNavigator, service, tempFolder, warnings, errors, paramUdcx);
		}
	}

	private static void ReadFormTemplates(XPathNavigator currentLoc, FormsService service, TemporaryFolder tempFolder, List<string> warnings, List<string> errors, string paramForm, bool flagUnquiesce)
	{
		XPathNavigator xPathNavigator = currentLoc.SelectSingleNode("adminformtemplates");
		if (xPathNavigator == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportSectionNotFound), new object[1] { "adminformtemplates" });
			errors.Add(text);
			ULS.SendTraceTag(1831958905u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, text);
			return;
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator.SelectChildren("adminformtemplate", string.Empty);
		string path = Path.Combine(tempFolder.Location, "forms");
		bool flag = false;
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("formid", string.Empty);
			string attribute2 = item.GetAttribute("featureid", string.Empty);
			string attribute3 = item.GetAttribute("xsn", string.Empty);
			string attribute4 = item.GetAttribute("category", string.Empty);
			string attribute5 = item.GetAttribute("quiescestatus", string.Empty);
			string text2 = Path.Combine(path, attribute3);
			if (string.IsNullOrEmpty(attribute) || string.IsNullOrEmpty(attribute2) || string.IsNullOrEmpty(attribute3) || attribute4 == null || string.IsNullOrEmpty(attribute5))
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportSectionNotFound), new object[1] { "adminformtemplate" });
				errors.Add(text3);
				ULS.SendTraceTag(1831958906u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text3);
				continue;
			}
			FormTemplate.QuiesceMode quiesceMode = FormTemplate.QuiesceMode.Normal;
			try
			{
				quiesceMode = (FormTemplate.QuiesceMode)Enum.Parse(typeof(FormTemplate.QuiesceMode), attribute5, ignoreCase: true);
			}
			catch (ArgumentException)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportInvalidValue), new object[2] { attribute, attribute5 });
				warnings.Add(text4);
				ULS.SendTraceTag(1831959088u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text4);
			}
			if (!string.IsNullOrEmpty(paramForm) && !paramForm.Equals(attribute3, StringComparison.CurrentCultureIgnoreCase) && !paramForm.Equals(attribute, StringComparison.CurrentCultureIgnoreCase))
			{
				continue;
			}
			if (!File.Exists(text2))
			{
				string text5 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportFileNotFound), new object[1] { text2 });
				errors.Add(text5);
				ULS.SendTraceTag(1831959089u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, text5);
				continue;
			}
			flag = true;
			FormTemplate formTemplate = ((SPPersistedObjectCollection<FormTemplate>)(object)service.FormTemplates)[FormTemplate.NormalizeTemplateName(attribute)];
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
			{
				string text6 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportObjectExistsNoOverwrite), new object[1] { formTemplate.OriginalFileName });
				warnings.Add(text6);
				ULS.SendTraceTag(1831959090u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text6);
				continue;
			}
			try
			{
				if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
				{
					service.FormTemplates.UploadFormTemplate(text2);
				}
				else
				{
					service.FormTemplates.UpgradeFormTemplate(text2, FormTemplateCollection.UpgradeType.OverwriteNoVersionCheck);
				}
				if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
				{
					((SPPersistedObject)formTemplate).Uncache();
				}
				formTemplate = ((SPPersistedObjectCollection<FormTemplate>)(object)service.FormTemplates)[FormTemplate.NormalizeTemplateName(attribute)];
				formTemplate.Category = attribute4;
				if (quiesceMode != FormTemplate.QuiesceMode.Normal && formTemplate.QuiesceStatus == FormTemplate.QuiesceMode.Normal && !flagUnquiesce)
				{
					formTemplate.Quiesce(TimeSpan.Zero);
				}
				else if (formTemplate.QuiesceStatus != FormTemplate.QuiesceMode.Normal && flagUnquiesce)
				{
					formTemplate.Unquiesce();
				}
			}
			catch (InfoPathException ex2)
			{
				string text7 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportFormTemplateFailedUpload), new object[2] { text2, ex2.Message });
				errors.Add(text7);
				ULS.SendTraceTag(1831959091u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, text7);
				continue;
			}
			ULS.SendTraceTag(1831959092u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Verbose, "ImportAdminObjects: Calling Update on FormTemplate {0} ({1})", ((SPPersistedObject)formTemplate).Name, ((SPPersistedObject)formTemplate).Id);
			((SPPersistedObject)formTemplate).Update();
		}
		if (!flag && !string.IsNullOrEmpty(paramForm))
		{
			string text8 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportFormTemplateNotFound), new object[1] { paramForm });
			errors.Add(text8);
			ULS.SendTraceTag(1831959093u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text8);
		}
	}

	private static void ReadDataConnections(XPathNavigator currentLoc, FormsService service, TemporaryFolder tempFolder, List<string> warnings, List<string> errors, string paramUdcx)
	{
		XPathNavigator xPathNavigator = currentLoc.SelectSingleNode("dataconnectionfiles");
		if (xPathNavigator == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportSectionNotFound), new object[1] { "dataconnectionfiles" });
			errors.Add(text);
			ULS.SendTraceTag(1831959094u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, text);
			return;
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator.SelectChildren("dataconnectionfile", string.Empty);
		string path = Path.Combine(tempFolder.Location, "dataconnections");
		bool flag = false;
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("udcx", string.Empty);
			string attribute2 = item.GetAttribute("category", string.Empty);
			string attribute3 = item.GetAttribute("webaccessible", string.Empty);
			string attribute4 = item.GetAttribute("description", string.Empty);
			string attribute5 = item.GetAttribute("displayname", string.Empty);
			string path2 = Path.Combine(path, attribute);
			if (string.IsNullOrEmpty(attribute) || string.IsNullOrEmpty(attribute3) || attribute2 == null || !bool.TryParse(attribute3, out var result))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportSectionNotFound), new object[1] { "dataconnectionfile" });
				errors.Add(text2);
				ULS.SendTraceTag(1831959095u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Unexpected, text2);
			}
			else
			{
				if (!string.IsNullOrEmpty(paramUdcx) && !paramUdcx.Equals(attribute, StringComparison.CurrentCultureIgnoreCase))
				{
					continue;
				}
				if (!File.Exists(path2))
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportFileNotFound), new object[1] { attribute });
					errors.Add(text3);
					ULS.SendTraceTag(1831959096u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text3);
					continue;
				}
				flag = true;
				DataConnectionFile dataConnectionFile;
				if (service.DataConnectionFiles.ContainsLeafFile(attribute))
				{
					dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)service.DataConnectionFiles)[attribute];
					string text4 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportObjectExistsNoOverwrite), new object[1] { ((SPPersistedObject)dataConnectionFile).Name });
					warnings.Add(text4);
					ULS.SendTraceTag(1831959097u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text4);
					continue;
				}
				dataConnectionFile = new DataConnectionFile(((SPPersistedObject)service).Farm, attribute);
				string xml = string.Empty;
				using (StreamReader streamReader = new StreamReader(path2))
				{
					xml = streamReader.ReadToEnd();
				}
				dataConnectionFile.SetXml(xml);
				dataConnectionFile.Category = attribute2;
				dataConnectionFile.WebAccessible = result;
				dataConnectionFile.Description = attribute4;
				dataConnectionFile.DisplayName = attribute5;
				ULS.SendTraceTag(1831959137u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Verbose, "ImportAdminObjects: Calling Update on UDC {0} ({1})", ((SPPersistedObject)dataConnectionFile).Name, ((SPPersistedObject)dataConnectionFile).Id);
				((SPPersistedObject)dataConnectionFile).Update();
			}
		}
		if (!flag && !string.IsNullOrEmpty(paramUdcx))
		{
			string text5 = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminImportDataConnectionNotFound), new object[1] { paramUdcx });
			errors.Add(text5);
			ULS.SendTraceTag(1831959138u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, text5);
		}
	}
}
