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

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D8E RID: 7566
	internal class SPAppResources
	{
		// Token: 0x06012AE9 RID: 76521 RVA: 0x00726F46 File Offset: 0x00725146
		internal SPAppResources(PackagePart parentPart)
		{
			this.parentPart = parentPart;
		}

		// Token: 0x06012AEA RID: 76522 RVA: 0x00726F55 File Offset: 0x00725155
		internal void Initialize()
		{
			this.ParseResources();
			this.isInitialized = true;
		}

		// Token: 0x17005A9A RID: 23194
		// (get) Token: 0x06012AEB RID: 76523 RVA: 0x00726F64 File Offset: 0x00725164
		internal PackagePart DefaultResources
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Initialize();
				}
				return this.defaultResourcesPackagePart;
			}
		}

		// Token: 0x17005A9B RID: 23195
		// (get) Token: 0x06012AEC RID: 76524 RVA: 0x00726F7A File Offset: 0x0072517A
		internal bool DefaultResourcesExists
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Initialize();
				}
				return this.defaultResourcesPackagePart != null;
			}
		}

		// Token: 0x17005A9C RID: 23196
		// (get) Token: 0x06012AED RID: 76525 RVA: 0x00726F96 File Offset: 0x00725196
		internal Dictionary<int, PackagePart> ResourcesFiles
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Initialize();
				}
				return this.resourcesFiles;
			}
		}

		// Token: 0x17005A9D RID: 23197
		// (get) Token: 0x06012AEE RID: 76526 RVA: 0x00726FAC File Offset: 0x007251AC
		internal bool ResourcesFilesExist
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Initialize();
				}
				return this.resourcesFiles != null;
			}
		}

		// Token: 0x17005A9E RID: 23198
		// (get) Token: 0x06012AEF RID: 76527 RVA: 0x00726FC8 File Offset: 0x007251C8
		internal IEnumerable<AppResourceEntry> AppResourceEntries
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Initialize();
				}
				if (this.appResourceEntries == null)
				{
					this.LoadAppResourceEntries();
				}
				return this.appResourceEntries;
			}
		}

		// Token: 0x06012AF0 RID: 76528 RVA: 0x00726FEC File Offset: 0x007251EC
		private void LoadAppResourceEntries()
		{
			this.appResourceEntries = new List<AppResourceEntry>();
			if (this.defaultResourcesPackagePart != null)
			{
				this.appResourceEntries.AddRange(SPAppResources.GetResourceEntriesFromPackagePart(0, this.defaultResourcesPackagePart));
			}
			if (this.resourcesFiles != null)
			{
				foreach (KeyValuePair<int, PackagePart> keyValuePair in this.resourcesFiles)
				{
					this.appResourceEntries.AddRange(SPAppResources.GetResourceEntriesFromPackagePart(keyValuePair.Key, keyValuePair.Value));
				}
			}
		}

		// Token: 0x06012AF1 RID: 76529 RVA: 0x00727088 File Offset: 0x00725288
		private static Dictionary<string, string> SafeParseResXFile(Stream packageStream)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			using (XmlReader xmlReader = XmlReader.Create(packageStream, new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit
			}))
			{
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.XmlResolver = null;
					xmlDocument.Load(xmlReader);
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/root/data");
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlAttribute xmlAttribute = xmlNode.Attributes["name"];
						XmlNode xmlNode2 = xmlNode.SelectSingleNode("value");
						if (xmlAttribute != null && xmlNode2 != null)
						{
							dictionary.Add(xmlAttribute.Value, xmlNode2.InnerText);
						}
					}
				}
				catch (XmlException ex)
				{
					ULS.SendExceptionTag(36986909U, ULSCat.msoulscat_WSS_AppDeployment, ex, "SPAppResources: ParseResources: Dtd or other error is found in the ResX file", new object[0]);
				}
			}
			return dictionary;
		}

		// Token: 0x06012AF2 RID: 76530 RVA: 0x007271A0 File Offset: 0x007253A0
		private static IEnumerable<AppResourceEntry> GetResourceEntriesFromPackagePart(int LCID, PackagePart resourceFilePackagePart)
		{
			List<AppResourceEntry> list = new List<AppResourceEntry>();
			if (!SPKillSwitch.IsActivated(new Guid("{929C30BF-2F3A-4D26-9E34-15203713D979}"), "04/18/2018", "ResXReaderSecurityKillSwitch"))
			{
				Dictionary<string, string> dictionary = SPAppResources.SafeParseResXFile(resourceFilePackagePart.GetStream());
				using (Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, string> keyValuePair = enumerator.Current;
						AppResourceEntry appResourceEntry = new AppResourceEntry(LCID, keyValuePair.Key, keyValuePair.Value);
						list.Add(appResourceEntry);
					}
					return list;
				}
			}
			using (ResXResourceReader resXResourceReader = new ResXResourceReader(resourceFilePackagePart.GetStream(), SPAppResources.typeResolutionService))
			{
				foreach (object obj in resXResourceReader)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					AppResourceEntry appResourceEntry2 = new AppResourceEntry(LCID, dictionaryEntry.Key.ToString(), dictionaryEntry.Value.ToString());
					list.Add(appResourceEntry2);
				}
			}
			return list;
		}

		// Token: 0x06012AF3 RID: 76531 RVA: 0x007272D0 File Offset: 0x007254D0
		private void ParseResources()
		{
			this.ParseDefaultResource();
			this.ParseLanguageSpecificResources();
		}

		// Token: 0x06012AF4 RID: 76532 RVA: 0x007272E0 File Offset: 0x007254E0
		private void ParseLanguageSpecificResources()
		{
			using (new SPMonitoredScope("SPAppResources: ParseLanguageSpecificResources"))
			{
				IList<PackagePart> multipleTargetPartsOfRelationship = SPPackageUtility.GetMultipleTargetPartsOfRelationship(this.parentPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/content-resource");
				if (multipleTargetPartsOfRelationship == null)
				{
					ULS.SendTraceTag(1410647U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppResources: ParseResources: no resource file relationships were found.");
				}
				else
				{
					this.resourcesFiles = new Dictionary<int, PackagePart>(multipleTargetPartsOfRelationship.Count);
					foreach (PackagePart packagePart in multipleTargetPartsOfRelationship)
					{
						string originalString = packagePart.Uri.OriginalString;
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
								ULS.SendTraceTag(1410652U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppResources: CultureNotFoundException caught when trying to parse '{0}'. {1}", new object[]
								{
									value,
									ex.ToString()
								});
								throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadLanguageCultureId", new object[] { value }), ex);
							}
							try
							{
								this.resourcesFiles.Add(cultureInfo.LCID, packagePart);
								continue;
							}
							catch (ArgumentException ex2)
							{
								ULS.SendTraceTag(1410654U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppResources: ArgumentException caught when trying to add LCID '{0}' resource file '{1}' to the resouceFiles dictionary. {2}", new object[] { cultureInfo.LCID, originalString, ex2 });
								throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "DuplicateLanguageCultureId", new object[] { value }), ex2);
							}
						}
						ULS.SendTraceTag(1410655U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppResources: Failed to parse the language-culture from resource file name '{0}'.", new object[] { originalString });
						throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "UnableToParseLanguageCultureId", new object[] { originalString }));
					}
				}
			}
		}

		// Token: 0x06012AF5 RID: 76533 RVA: 0x00727550 File Offset: 0x00725750
		private void ParseDefaultResource()
		{
			using (new SPMonitoredScope("SPAppResources: ParseDefaultResource"))
			{
				PackagePart targetPartOfRelationship = SPPackageUtility.GetTargetPartOfRelationship(this.parentPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/content-defaultresource", false);
				if (targetPartOfRelationship != null)
				{
					this.defaultResourcesPackagePart = targetPartOfRelationship;
				}
				else
				{
					ULS.SendTraceTag(1410656U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppResources: ParseResources: No default resource file was found.");
					this.defaultResourcesPackagePart = null;
				}
			}
		}

		// Token: 0x0400C531 RID: 50481
		private static SPAppTypeResolutionService typeResolutionService = new SPAppTypeResolutionService();

		// Token: 0x0400C532 RID: 50482
		private PackagePart parentPart;

		// Token: 0x0400C533 RID: 50483
		private bool isInitialized;

		// Token: 0x0400C534 RID: 50484
		private PackagePart defaultResourcesPackagePart;

		// Token: 0x0400C535 RID: 50485
		private Dictionary<int, PackagePart> resourcesFiles;

		// Token: 0x0400C536 RID: 50486
		private List<AppResourceEntry> appResourceEntries;
	}
}
