using System;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class PackageInfo
{
	internal const string ElementNameRoot = "Root";

	internal const string ElementNamePackage = "P";

	internal const string ElementNameTimeStamp = "T";

	internal const string AttributePackageId = "PId";

	internal const string AttributePackageType = "PType";

	internal const string AttributePackagePublished = "PP";

	internal const string PackageInfoFileName = "packageinfo.xml";

	internal const int ASCIIForWhiteSpace = 32;

	private Version farmVersion;

	private string packageId;

	private Guid packageType;

	private bool isPublished;

	private string localFilePath;

	private string localFolderPath;

	private ContentTypeInfo contentTypeInfo;

	private Type docIdEnableWorkItemJobDefinitionType;

	private bool isDocIdTypeLoaded;

	private Type docSetTemplateType;

	private bool isDocsetTemplateLoaded;

	internal string PackageId => packageId;

	internal Guid PackageType => packageType;

	internal bool IsPublished => isPublished;

	internal string LocalFilePath
	{
		get
		{
			return localFilePath;
		}
		set
		{
			localFilePath = value;
		}
	}

	internal string LocalFolderPath
	{
		get
		{
			return localFolderPath;
		}
		set
		{
			localFolderPath = value;
		}
	}

	internal ContentTypeInfo ContentTypeInfo
	{
		get
		{
			return contentTypeInfo;
		}
		set
		{
			contentTypeInfo = value;
		}
	}

	internal Type DocSetTemplateType
	{
		get
		{
			if (!isDocsetTemplateLoaded)
			{
				docSetTemplateType = LoadType("Microsoft.Office.DocumentManagement", "Microsoft.Office.DocumentManagement.DocumentSets.DocumentSetTemplate");
				isDocsetTemplateLoaded = true;
			}
			return docSetTemplateType;
		}
	}

	internal Type DocIdEnableWorkItemJobDefinitionType
	{
		get
		{
			if (!isDocIdTypeLoaded)
			{
				docIdEnableWorkItemJobDefinitionType = LoadType("Microsoft.Office.DocumentManagement", "Microsoft.Office.DocumentManagement.Internal.DocIdEnableWorkItemJobDefinition");
				isDocIdTypeLoaded = true;
			}
			return docIdEnableWorkItemJobDefinitionType;
		}
	}

	private int HubSiteCompatibleVersion { get; set; }

	private Version SourceFarmVersion { get; set; }

	private Version FarmVersion
	{
		get
		{
			if (farmVersion == null)
			{
				farmVersion = SPFarm.Local.BuildVersion;
			}
			return farmVersion;
		}
	}

	internal PackageInfo(string packageId, Guid packageType, bool isPublished)
	{
		this.packageId = packageId;
		this.packageType = packageType;
		this.isPublished = isPublished;
	}

	internal void SetLocalFolderPath()
	{
		localFolderPath = CreateTemporaryFolder();
	}

	private static string GetFirstNodeValue(XPathNavigator navigator, XmlNamespaceManager namespaceManager, string path)
	{
		string result = null;
		XPathNodeIterator xPathNodeIterator = navigator.Select(path, namespaceManager);
		if (xPathNodeIterator.MoveNext())
		{
			result = xPathNodeIterator.Current.Value;
		}
		return result;
	}

	internal void EnsurePackageVersion(string folderPath)
	{
		string systemDataFile = ContentTypeInfo.GetSystemDataFile(folderPath);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(systemDataFile))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("dm", "urn:deployment-systemdata-schema");
		string firstNodeValue = GetFirstNodeValue(xPathNavigator, xmlNamespaceManager, "/dm:SystemData/dm:SchemaVersion/@Build");
		if (!string.IsNullOrEmpty(firstNodeValue))
		{
			Version sourceFarmVersion = new Version(firstNodeValue);
			SourceFarmVersion = sourceFarmVersion;
		}
		string firstNodeValue2 = GetFirstNodeValue(xPathNavigator, xmlNamespaceManager, "/dm:SystemData/dm:SchemaVersion/@SiteVersion");
		if (!string.IsNullOrEmpty(firstNodeValue2))
		{
			int result = 0;
			if (int.TryParse(firstNodeValue2, out result))
			{
				HubSiteCompatibleVersion = result;
			}
		}
		if (HubSiteCompatibleVersion == 0)
		{
			if (SourceFarmVersion != null && SourceFarmVersion.Major == 14)
			{
				HubSiteCompatibleVersion = SourceFarmVersion.Major;
			}
			else if (SourceFarmVersion != null)
			{
				_ = SourceFarmVersion.Major;
				_ = 15;
			}
		}
	}

	internal bool IsValidPackageVersion(SPWeb targetWeb)
	{
		if (SourceFarmVersion != null && FarmVersion != null && SourceFarmVersion.Major == FarmVersion.Major)
		{
			return HubSiteCompatibleVersion == targetWeb.Site.CompatibilityLevel;
		}
		return false;
	}

	internal void ValidatePackageVersion(SPWeb targetWeb)
	{
		if (HubSiteCompatibleVersion != targetWeb.Site.CompatibilityLevel)
		{
			throw new ContentTypeSyndicationException(Resources.GetFormattedString("UnsupportedDeploymentSiteVersion", HubSiteCompatibleVersion, targetWeb.Site.CompatibilityLevel));
		}
	}

	private static Type LoadType(string assemblyName, string typeName)
	{
		AssemblyName assemblyName2 = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
		assemblyName2.Name = assemblyName;
		Assembly assembly = Assembly.Load(assemblyName2);
		if (assembly != null)
		{
			return assembly.GetType(typeName, throwOnError: false);
		}
		return null;
	}

	private string CreateTemporaryFolder()
	{
		FileInfo fileInfo = new FileInfo(LocalFilePath);
		string name = fileInfo.Name;
		string path = name.Substring(0, checked(name.Length - fileInfo.Extension.Length));
		string text = Path.Combine(fileInfo.DirectoryName, path);
		Directory.CreateDirectory(text);
		return text;
	}
}
