using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Resources;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPAppResources
{
	private static SPAppTypeResolutionService typeResolutionService = new SPAppTypeResolutionService();

	private PackagePart parentPart;

	private bool isInitialized;

	private PackagePart defaultResourcesPackagePart;

	private Dictionary<int, PackagePart> resourcesFiles;

	private List<AppResourceEntry> appResourceEntries;

	internal PackagePart DefaultResources
	{
		get
		{
			if (!isInitialized)
			{
				Initialize();
			}
			return defaultResourcesPackagePart;
		}
	}

	internal bool DefaultResourcesExists
	{
		get
		{
			if (!isInitialized)
			{
				Initialize();
			}
			return defaultResourcesPackagePart != null;
		}
	}

	internal Dictionary<int, PackagePart> ResourcesFiles
	{
		get
		{
			if (!isInitialized)
			{
				Initialize();
			}
			return resourcesFiles;
		}
	}

	internal bool ResourcesFilesExist
	{
		get
		{
			if (!isInitialized)
			{
				Initialize();
			}
			return resourcesFiles != null;
		}
	}

	internal IEnumerable<AppResourceEntry> AppResourceEntries
	{
		get
		{
			if (!isInitialized)
			{
				Initialize();
			}
			if (appResourceEntries == null)
			{
				LoadAppResourceEntries();
			}
			return appResourceEntries;
		}
	}

	internal SPAppResources(PackagePart parentPart)
	{
		this.parentPart = parentPart;
	}

	internal void Initialize()
	{
		ParseResources();
		isInitialized = true;
	}

	private void LoadAppResourceEntries()
	{
		appResourceEntries = new List<AppResourceEntry>();
		if (defaultResourcesPackagePart != null)
		{
			appResourceEntries.AddRange(GetResourceEntriesFromPackagePart(0, defaultResourcesPackagePart));
		}
		if (resourcesFiles == null)
		{
			return;
		}
		foreach (KeyValuePair<int, PackagePart> resourcesFile in resourcesFiles)
		{
			appResourceEntries.AddRange(GetResourceEntriesFromPackagePart(resourcesFile.Key, resourcesFile.Value));
		}
	}

	private static Dictionary<string, string> SafeParseResXFile(Stream packageStream)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		using (XmlReader reader = XmlReader.Create(packageStream, xmlReaderSettings))
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.XmlResolver = null;
				xmlDocument.Load(reader);
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/root/data");
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttribute xmlAttribute = item.Attributes["name"];
					XmlNode xmlNode2 = item.SelectSingleNode("value");
					if (xmlAttribute != null && xmlNode2 != null)
					{
						dictionary.Add(xmlAttribute.Value, xmlNode2.InnerText);
					}
				}
			}
			catch (XmlException ex)
			{
				ULS.SendExceptionTag(36986909u, ULSCat.msoulscat_WSS_AppDeployment, ex, "SPAppResources: ParseResources: Dtd or other error is found in the ResX file");
			}
		}
		return dictionary;
	}

	private static IEnumerable<AppResourceEntry> GetResourceEntriesFromPackagePart(int LCID, PackagePart resourceFilePackagePart)
	{
		List<AppResourceEntry> list = new List<AppResourceEntry>();
		if (!SPKillSwitch.IsActivated(new Guid("{929C30BF-2F3A-4D26-9E34-15203713D979}"), "04/18/2018", "ResXReaderSecurityKillSwitch"))
		{
			Dictionary<string, string> dictionary = SafeParseResXFile(resourceFilePackagePart.GetStream());
			foreach (KeyValuePair<string, string> item3 in dictionary)
			{
				AppResourceEntry item = new AppResourceEntry(LCID, item3.Key, item3.Value);
				list.Add(item);
			}
		}
		else
		{
			using ResXResourceReader resXResourceReader = new ResXResourceReader(resourceFilePackagePart.GetStream(), typeResolutionService);
			foreach (DictionaryEntry item4 in resXResourceReader)
			{
				AppResourceEntry item2 = new AppResourceEntry(LCID, item4.Key.ToString(), item4.Value.ToString());
				list.Add(item2);
			}
		}
		return list;
	}

	private void ParseResources()
	{
		ParseDefaultResource();
		ParseLanguageSpecificResources();
	}

	private void ParseLanguageSpecificResources()
	{
		using (new SPMonitoredScope("SPAppResources: ParseLanguageSpecificResources"))
		{
			IList<PackagePart> multipleTargetPartsOfRelationship = SPPackageUtility.GetMultipleTargetPartsOfRelationship(parentPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/content-resource");
			if (multipleTargetPartsOfRelationship == null)
			{
				ULS.SendTraceTag(1410647u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppResources: ParseResources: no resource file relationships were found.");
				return;
			}
			resourcesFiles = new Dictionary<int, PackagePart>(multipleTargetPartsOfRelationship.Count);
			foreach (PackagePart item in multipleTargetPartsOfRelationship)
			{
				string originalString = item.Uri.OriginalString;
				string fileName = Path.GetFileName(originalString);
				Regex regex = new Regex("^[R|r]esources\\.([a-zA-Z0-9\\-]{2,32})\\.resx$", RegexOptions.None);
				Match match = regex.Match(fileName);
				if (match.Success)
				{
					string value = match.Groups[1].Value;
					CultureInfo cultureInfo;
					try
					{
						cultureInfo = new CultureInfo(value);
					}
					catch (CultureNotFoundException ex)
					{
						ULS.SendTraceTag(1410652u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppResources: CultureNotFoundException caught when trying to parse '{0}'. {1}", value, ex.ToString());
						throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadLanguageCultureId", value), ex);
					}
					try
					{
						resourcesFiles.Add(cultureInfo.LCID, item);
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(1410654u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppResources: ArgumentException caught when trying to add LCID '{0}' resource file '{1}' to the resouceFiles dictionary. {2}", cultureInfo.LCID, originalString, ex2);
						throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "DuplicateLanguageCultureId", value), ex2);
					}
					continue;
				}
				ULS.SendTraceTag(1410655u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppResources: Failed to parse the language-culture from resource file name '{0}'.", originalString);
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "UnableToParseLanguageCultureId", originalString));
			}
		}
	}

	private void ParseDefaultResource()
	{
		using (new SPMonitoredScope("SPAppResources: ParseDefaultResource"))
		{
			PackagePart targetPartOfRelationship = SPPackageUtility.GetTargetPartOfRelationship(parentPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/content-defaultresource", throwIfNotExists: false);
			if (targetPartOfRelationship != null)
			{
				defaultResourcesPackagePart = targetPartOfRelationship;
				return;
			}
			ULS.SendTraceTag(1410656u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppResources: ParseResources: No default resource file was found.");
			defaultResourcesPackagePart = null;
		}
	}
}
