using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class FeatureGenerator : IDisposable
{
	private class SolutionFileRecord
	{
		private string _name;

		private string _path;

		private string _fullFilePath;

		internal string Name => _name;

		internal string Path => _path;

		internal string FullFilePath => _fullFilePath;

		internal SolutionFileRecord(string name, string cabPath, string filePath)
		{
			_name = name;
			_path = cabPath;
			_fullFilePath = filePath;
		}
	}

	private const string FeatureFileName = "Feature.xml";

	private const string ElementsFileName = "Elements.xml";

	private const string ManifestFileName = "Manifest.xml";

	internal const string PropertyNameFeatureName = "FeatureName";

	internal const string PropertyNameGloballyAvailable = "GloballyAvailable";

	internal const string PropertyNameOriginalFileName = "OriginalFileName";

	internal const string PropertyNameFeatureVersion = "FeatureVersion";

	internal const string FeatureNamePrefix = "FT-01-";

	internal const string DefaultSolutionName = "solution.xsn";

	private string _featureName;

	private string _solutionName;

	private Guid _featureId;

	private string _filePathXsn;

	private string _rootFolderForFeature;

	private string _featureFolderPath;

	private string _featureCurSolnVerFolderPath;

	private TemporaryFolder _temporaryFolder;

	private SolutionInformation _solutionInformation;

	private List<string> _featureFiles;

	private string _featureVersion;

	private string FeatureVersion
	{
		get
		{
			return _featureVersion;
		}
		set
		{
			_featureVersion = value;
		}
	}

	internal string FeatureName
	{
		get
		{
			return _featureName;
		}
		set
		{
			if (FeatureNameIsValid(value))
			{
				_featureName = value;
				return;
			}
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FeatureNameIsInvalid, value);
		}
	}

	internal string SolutionName
	{
		get
		{
			return _solutionName;
		}
		set
		{
			if (SolutionNameIsValid(value))
			{
				_solutionName = value;
				return;
			}
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FileNameContainsInvalidCharsError, value);
		}
	}

	internal static string SolutionPhysicalName => "solution.xsn";

	internal Guid FeatureId => _featureId;

	internal FeatureGenerator()
	{
		_featureId = Guid.Empty;
	}

	internal void GenerateFeature(string filePathXsn, string folderPathToFeature)
	{
		GenerateFeatureInternal(filePathXsn, folderPathToFeature, null, FormTemplateCollection.UpgradeType.Overwrite);
	}

	internal void GenerateUpgradeFeature(string filePathXsn, string folderPathToFeature, FormTemplate exisitngTemplate, FormTemplateCollection.UpgradeType upgradeType)
	{
		GenerateFeatureInternal(filePathXsn, folderPathToFeature, exisitngTemplate, upgradeType);
	}

	private void GenerateFeatureInternal(string filePathXsn, string folderPathToFeature, FormTemplate existingTemplate, FormTemplateCollection.UpgradeType upgradeType)
	{
		if (!Path.IsPathRooted(filePathXsn))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		if (!Path.IsPathRooted(folderPathToFeature))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		FilePathUtils.VerifySolutionFileName(filePathXsn);
		_filePathXsn = filePathXsn;
		_rootFolderForFeature = folderPathToFeature;
		using (_temporaryFolder = TemporaryFolder.Create())
		{
			SolutionCabinet solutionCabinet = new SolutionCabinet(_filePathXsn);
			_solutionInformation = FormTemplate.AnalyzeXsnForInformation(solutionCabinet, SolutionName);
			solutionCabinet.ExtractAssembliesTo(_temporaryFolder);
			if ((SPPersistedObject)(object)existingTemplate == (SPPersistedObject)null)
			{
				if (_featureId == Guid.Empty)
				{
					_featureId = FormTemplate.FormIdToGuid(_solutionInformation.Name.ToString(), Path.GetFileName(_filePathXsn));
					_featureName = GetFeatureNameFromId(_featureId);
				}
			}
			else
			{
				FeatureVersion = "." + _solutionInformation.Version;
			}
			EnsureNames(existingTemplate);
			CreateFolders();
			_featureFiles = new List<string>();
			string path = SolutionPhysicalName + FeatureVersion + "." + _solutionInformation.Version;
			FileInfo[] files = new DirectoryInfo(_temporaryFolder.Location).GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				File.Copy(fileInfo.FullName, Path.Combine(_featureCurSolnVerFolderPath, fileInfo.Name));
				_featureFiles.Add(Path.Combine(path, fileInfo.Name));
			}
			string text = Path.Combine(_featureFolderPath, SolutionPhysicalName);
			File.Copy(_filePathXsn, text);
			_featureFiles.Add(SolutionPhysicalName);
			File.SetAttributes(text, File.GetAttributes(text) & ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
			string text2 = Path.Combine(_featureCurSolnVerFolderPath, SolutionPhysicalName);
			File.Copy(_filePathXsn, text2);
			_featureFiles.Add(Path.Combine(path, SolutionPhysicalName));
			File.SetAttributes(text2, File.GetAttributes(text2) & ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
			if ((SPPersistedObject)(object)existingTemplate != (SPPersistedObject)null && upgradeType != FormTemplateCollection.UpgradeType.OverwriteNoVersionCheck)
			{
				GenerateUpgradeGradualFeatureInformation(existingTemplate, upgradeType == FormTemplateCollection.UpgradeType.Gradual);
			}
			using (FileStream output = new FileStream(Path.Combine(_featureFolderPath, "Feature.xml"), FileMode.Create))
			{
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				xmlWriterSettings.Encoding = Encoding.UTF8;
				using XmlWriter featureXml = XmlWriter.Create(output, xmlWriterSettings);
				WriteFeatureXml(featureXml);
			}
			using FileStream output2 = new FileStream(Path.Combine(_featureFolderPath, "Elements.xml"), FileMode.Create);
			XmlWriterSettings xmlWriterSettings2 = new XmlWriterSettings();
			xmlWriterSettings2.Indent = true;
			xmlWriterSettings2.Encoding = Encoding.UTF8;
			using XmlWriter elementsXml = XmlWriter.Create(output2, xmlWriterSettings2);
			WriteElementsXml(elementsXml);
		}
	}

	internal static string GetFeatureNameFromId(Guid featureId)
	{
		return "FT-01-" + featureId.ToString();
	}

	private void GenerateUpgradeGradualFeatureInformation(FormTemplate existingTemplate, bool upgradeGradual)
	{
		int num = 1;
		int num2 = ((!upgradeGradual) ? 1 : 3);
		Dictionary<string, FormTemplate.TemplateInformation> solutionVersions = existingTemplate.SolutionVersions;
		ArrayList arrayList = new ArrayList();
		foreach (FormTemplate.TemplateInformation value in solutionVersions.Values)
		{
			arrayList.Add(value.Version);
		}
		arrayList.Sort(SolutionInformation.VersionStringComparer.Comparer);
		bool flag = false;
		for (int num3 = solutionVersions.Count - 1; num3 >= 0; num3--)
		{
			FormTemplate.TemplateInformation templateInformation = solutionVersions[arrayList[num3] as string];
			if (flag)
			{
				if (templateInformation.IsStaleVersion)
				{
					continue;
				}
				if (num >= num2)
				{
					break;
				}
			}
			string text = SolutionPhysicalName + FeatureVersion + "." + templateInformation.Version;
			string text2 = Path.Combine(_featureFolderPath, text);
			Directory.CreateDirectory(text2);
			string baseFilePath = templateInformation.GetBaseFilePath();
			FileInfo[] files = new DirectoryInfo(baseFilePath).GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				string text3 = Path.Combine(text2, fileInfo.Name);
				File.Copy(fileInfo.FullName, text3);
				_featureFiles.Add(Path.Combine(text, fileInfo.Name));
				File.SetAttributes(text3, File.GetAttributes(text3) & ~(FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System));
			}
		}
	}

	private static bool FeatureNameIsValid(string value)
	{
		Regex regex = new Regex("^[a-zA-Z0-9][a-zA-Z0-9_\\-\\.]*$");
		return regex.IsMatch(value);
	}

	private static bool SolutionNameIsValid(string solutionName)
	{
		return SPUrlUtility.IndexOfIllegalCharInUrlLeafName(solutionName) == -1;
	}

	private void EnsureNames(FormTemplate existingTemplate)
	{
		if ((SPPersistedObject)(object)existingTemplate == (SPPersistedObject)null)
		{
			if (string.IsNullOrEmpty(_featureName))
			{
				_featureName = Guid.NewGuid().ToString();
			}
			if (string.IsNullOrEmpty(SolutionName))
			{
				_solutionName = Path.GetFileName(_filePathXsn);
			}
		}
		else
		{
			_featureId = existingTemplate.FeatureId;
			_featureName = FeatureNameByFeatureId(((SPPersistedObject)existingTemplate).Farm, existingTemplate.FeatureId);
			SolutionName = existingTemplate.OriginalFileName;
		}
	}

	internal static string FeatureNameByFeatureId(SPFarm farm, Guid existingFeatureId)
	{
		string result = string.Empty;
		SPPersistedObject obj = farm.GetObject(existingFeatureId);
		SPFeatureDefinition val = (SPFeatureDefinition)(object)((obj is SPFeatureDefinition) ? obj : null);
		if (val.Properties != null)
		{
			for (int i = 0; i < val.Properties.Count; i++)
			{
				object obj2 = val.Properties[i];
				SPFeatureProperty val2 = (SPFeatureProperty)((obj2 is SPFeatureProperty) ? obj2 : null);
				if (val2.Name == "FeatureName")
				{
					result = val2.Value;
					break;
				}
			}
		}
		return result;
	}

	private void CreateFolders()
	{
		_featureFolderPath = Path.Combine(_rootFolderForFeature, FeatureName);
		Directory.CreateDirectory(_featureFolderPath);
		string path = SolutionPhysicalName + FeatureVersion + "." + _solutionInformation.Version;
		_featureCurSolnVerFolderPath = Path.Combine(_featureFolderPath, path);
		Directory.CreateDirectory(_featureCurSolnVerFolderPath);
	}

	private void WriteFeatureXml(XmlWriter featureXml)
	{
		featureXml.WriteStartDocument(standalone: true);
		featureXml.WriteStartElement("Feature", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteAttributeString("Id", _featureId.ToString());
		featureXml.WriteAttributeString("Title", _solutionInformation.Caption);
		featureXml.WriteAttributeString("Description", "$Resources:ipfscore,XsnFeatureDescription;");
		featureXml.WriteAttributeString("Version", "1.0.0.0");
		featureXml.WriteAttributeString("Scope", "Site");
		featureXml.WriteAttributeString("DefaultResourceFile", "ipfscore");
		featureXml.WriteAttributeString("ReceiverClass", typeof(XsnFeatureReceiver).FullName);
		featureXml.WriteAttributeString("ReceiverAssembly", typeof(XsnFeatureReceiver).Assembly.FullName);
		featureXml.WriteStartElement("ElementManifests", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteStartElement("ElementManifest", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteAttributeString("Location", "Elements.xml");
		featureXml.WriteEndElement();
		foreach (string featureFile in _featureFiles)
		{
			featureXml.WriteStartElement("ElementFile", "http://schemas.microsoft.com/sharepoint/");
			featureXml.WriteAttributeString("Location", featureFile);
			featureXml.WriteEndElement();
		}
		featureXml.WriteEndElement();
		featureXml.WriteStartElement("Properties", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteStartElement("Property", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteAttributeString("Key", "FeatureName");
		featureXml.WriteAttributeString("Value", FeatureName);
		featureXml.WriteEndElement();
		featureXml.WriteStartElement("Property", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteAttributeString("Key", "OriginalFileName");
		featureXml.WriteAttributeString("Value", SolutionName);
		featureXml.WriteEndElement();
		if (!string.IsNullOrEmpty(FeatureVersion))
		{
			featureXml.WriteStartElement("Property", "http://schemas.microsoft.com/sharepoint/");
			featureXml.WriteAttributeString("Key", "FeatureVersion");
			featureXml.WriteAttributeString("Value", FeatureVersion);
			featureXml.WriteEndElement();
		}
		featureXml.WriteEndElement();
		featureXml.WriteStartElement("ActivationDependencies", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteStartElement("ActivationDependency", "http://schemas.microsoft.com/sharepoint/");
		featureXml.WriteAttributeString("FeatureId", "C88C4FF1-DBF5-4649-AD9F-C6C426EBCBF5");
		featureXml.WriteEndElement();
		featureXml.WriteEndElement();
		featureXml.WriteEndElement();
		featureXml.WriteEndDocument();
	}

	private void WriteElementsXml(XmlWriter elementsXml)
	{
		elementsXml.WriteStartDocument(standalone: true);
		elementsXml.WriteStartElement("Elements", "http://schemas.microsoft.com/sharepoint/");
		elementsXml.WriteStartElement("Module", "http://schemas.microsoft.com/sharepoint/");
		elementsXml.WriteAttributeString("Name", "XSN");
		elementsXml.WriteAttributeString("Url", "FormServerTemplates");
		elementsXml.WriteAttributeString("RootWebOnly", "TRUE");
		elementsXml.WriteStartElement("File", "http://schemas.microsoft.com/sharepoint/");
		elementsXml.WriteAttributeString("Url", SolutionPhysicalName);
		elementsXml.WriteAttributeString("Name", SolutionName);
		elementsXml.WriteAttributeString("Type", "GhostableInLibrary");
		elementsXml.WriteEndElement();
		elementsXml.WriteEndElement();
		elementsXml.WriteEndElement();
		elementsXml.WriteEndDocument();
	}

	void IDisposable.Dispose()
	{
		if (_temporaryFolder != null)
		{
			((IDisposable)_temporaryFolder).Dispose();
		}
	}

	internal static void GenerateWssSolutionPackage(string featureRoot, IEnumerable<string> featureFolders, string destinationFile, Guid packageID)
	{
		List<SolutionFileRecord> list = new List<SolutionFileRecord>();
		using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
		CreateManifestFile(temporaryFolder.Location, featureFolders, packageID);
		list.Add(new SolutionFileRecord("", "Manifest.xml", Path.Combine(temporaryFolder.Location, "Manifest.xml")));
		foreach (string featureFolder in featureFolders)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(featureRoot, featureFolder));
			ULS.SendTraceTag(1831958832u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering listing files in the solution package.");
			try
			{
				ListFiles(directoryInfo, featureFolder, list);
			}
			finally
			{
				ULS.SendTraceTag(1831958833u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving listing files in the solution package.");
			}
		}
		CabinetInfo cabinetInfo = new CabinetInfo(destinationFile);
		string[] array = new string[list.Count];
		string[] array2 = new string[array.Length];
		ULS.SendTraceTag(1831958834u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "GenerateWssSolutionPackage: creating CAB with ={0} files", list.Count);
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose);
		long num = 0L;
		for (int i = 0; i < list.Count; i++)
		{
			SolutionFileRecord solutionFileRecord = list[i];
			array[i] = solutionFileRecord.FullFilePath;
			array2[i] = Path.Combine(solutionFileRecord.Path, solutionFileRecord.Name);
			FileInfo fileInfo = new FileInfo(array[i]);
			if (flag)
			{
				ULS.SendTraceTag(1831958835u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "GenerateWssSolutionPackage: file ={0}, size ={1}", array[i], fileInfo.Length);
			}
			num += fileInfo.Length;
		}
		cabinetInfo.CompressFiles(temporaryFolder.Location, array, array2, CabinetCompressionLevel.MsZip, null);
	}

	internal static string CreateWspForPtcTemplate(string filePathToXsn, SPFile originalFile, string solutionVersion, out string wspSolutionName)
	{
		SolutionCabinet solutionCabinet = new SolutionCabinet(filePathToXsn);
		string fingerprint = solutionCabinet.ComputeTemplateFingerprint();
		wspSolutionName = CreateWspName(originalFile, fingerprint, solutionVersion);
		Guid uniqueId = originalFile.UniqueId;
		List<string> list = new List<string>();
		using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
		solutionCabinet.ExtractAssembliesTo(temporaryFolder);
		DirectoryInfo directoryInfo = new DirectoryInfo(temporaryFolder.Location);
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (!fileInfo.Extension.Equals(".pdb", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(Path.GetFileName(fileInfo.Name));
			}
		}
		CreateManifestFileForPtcSolution(temporaryFolder.Location, uniqueId, list);
		list.Add("manifest.xml");
		string text = Path.Combine(Path.GetDirectoryName(filePathToXsn), "UserSolution.wsp");
		CabinetInfo cabinetInfo = new CabinetInfo(text);
		cabinetInfo.CompressFiles(temporaryFolder.Location, list, list, CabinetCompressionLevel.MsZip, null);
		return text;
	}

	private static string CreateWspName(SPFile originalFile, string fingerprint, string solutionVersion)
	{
		string text = NonAdminSolution.CreateFileNameSafeHash(fingerprint, 8);
		string text2 = originalFile.Name;
		if (string.Equals(text2, "template.xsn", StringComparison.OrdinalIgnoreCase) && originalFile.ParentFolder != null && originalFile.ParentFolder.ContainingDocumentLibrary != Guid.Empty)
		{
			text2 = originalFile.Web.Lists[originalFile.ParentFolder.ContainingDocumentLibrary].Title;
		}
		return "InfoPath Form_" + text2 + "_" + text + "_" + solutionVersion + ".wsp";
	}

	private static void CreateManifestFile(string manifestFolder, IEnumerable<string> featureFolders, Guid packageId)
	{
		if (packageId == Guid.Empty)
		{
			throw new ArgumentException("WSP id should not be empty", "packageId");
		}
		if (!Path.IsPathRooted(manifestFolder))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		using FileStream stream = new FileStream(Path.Combine(manifestFolder, "Manifest.xml"), FileMode.Create);
		StreamWriter output = new StreamWriter(stream, Encoding.UTF8);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		XmlWriter xmlWriter;
		using (xmlWriter = XmlWriter.Create(output, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument(standalone: true);
			xmlWriter.WriteStartElement("Solution", "http://schemas.microsoft.com/sharepoint/");
			xmlWriter.WriteAttributeString("SolutionId", packageId.ToString());
			xmlWriter.WriteAttributeString("ResetWebServer", "FALSE");
			xmlWriter.WriteAttributeString("ResetWebServerModeOnUpgrade", "Recycle");
			xmlWriter.WriteStartElement("FeatureManifests", "http://schemas.microsoft.com/sharepoint/");
			foreach (string featureFolder in featureFolders)
			{
				xmlWriter.WriteStartElement("FeatureManifest", "http://schemas.microsoft.com/sharepoint/");
				xmlWriter.WriteAttributeString("Location", Path.Combine(featureFolder, "Feature.xml"));
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
	}

	private static void CreateManifestFileForPtcSolution(string manifestFolderPath, Guid packageId, List<string> assemblyFiles)
	{
		if (packageId == Guid.Empty)
		{
			throw new ArgumentException("WSP id should not be empty", "packageId");
		}
		if (!Path.IsPathRooted(manifestFolderPath))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		using FileStream stream = new FileStream(Path.Combine(manifestFolderPath, "Manifest.xml"), FileMode.Create);
		StreamWriter output = new StreamWriter(stream, Encoding.UTF8);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		XmlWriter xmlWriter;
		using (xmlWriter = XmlWriter.Create(output, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument(standalone: true);
			xmlWriter.WriteStartElement("Solution", "http://schemas.microsoft.com/sharepoint/");
			xmlWriter.WriteAttributeString("SolutionId", packageId.ToString());
			xmlWriter.WriteStartElement("Assemblies", "http://schemas.microsoft.com/sharepoint/");
			foreach (string assemblyFile in assemblyFiles)
			{
				xmlWriter.WriteStartElement("Assembly", "http://schemas.microsoft.com/sharepoint/");
				xmlWriter.WriteAttributeString("Location", assemblyFile);
				xmlWriter.WriteAttributeString("DeploymentTarget", "GlobalAssemblyCache");
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
	}

	private static void ListFiles(DirectoryInfo directoryInfo, string pathToFolder, List<SolutionFileRecord> fileNames)
	{
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			ListFiles(directoryInfo2, Path.Combine(pathToFolder, directoryInfo2.Name), fileNames);
		}
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			SolutionFileRecord item = new SolutionFileRecord(fileInfo.Name, pathToFolder, fileInfo.FullName);
			fileNames.Add(item);
		}
	}
}
