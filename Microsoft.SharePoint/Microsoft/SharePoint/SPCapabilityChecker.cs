using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001CFE RID: 7422
	public abstract class SPCapabilityChecker
	{
		// Token: 0x17005930 RID: 22832
		// (get) Token: 0x060125B9 RID: 75193
		public abstract Guid CapabilityID { get; }

		// Token: 0x17005931 RID: 22833
		// (get) Token: 0x060125BA RID: 75194 RVA: 0x0070B92C File Offset: 0x00709B2C
		public virtual IEnumerable<Guid> FeatureDependencies
		{
			get
			{
				return new List<Guid>();
			}
		}

		// Token: 0x060125BB RID: 75195 RVA: 0x0070B933 File Offset: 0x00709B33
		public virtual IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
		{
			return new List<string>();
		}

		// Token: 0x060125BC RID: 75196 RVA: 0x0070B93A File Offset: 0x00709B3A
		public virtual IEnumerable<SPCapability> GetMissingCustomDependencies(SPWeb hostWeb)
		{
			return Enumerable.Empty<SPCapability>();
		}

		// Token: 0x060125BD RID: 75197 RVA: 0x0070B941 File Offset: 0x00709B41
		public virtual IEnumerable<string> CheckUsageRightForCurrentUser(SPWeb hostWeb)
		{
			return new List<string>();
		}

		// Token: 0x060125BE RID: 75198 RVA: 0x0070B948 File Offset: 0x00709B48
		public virtual IEnumerable<string> CheckUsageRightForCurrentTenant(SPWeb hostWeb)
		{
			return new List<string>();
		}

		// Token: 0x17005932 RID: 22834
		// (get) Token: 0x060125BF RID: 75199 RVA: 0x0070B950 File Offset: 0x00709B50
		internal static ReadOnlyCollection<SPCapabilityChecker> CapabilityCheckers
		{
			get
			{
				if (SPCapabilityChecker.serviceCapabilityCheckers == null)
				{
					using (SPCapabilityChecker.cacheLock.AcquireWriterLock())
					{
						if (SPCapabilityChecker.serviceCapabilityCheckers == null)
						{
							SPCapabilityChecker.serviceCapabilityCheckers = SPCapabilityChecker.CreateCheckers();
						}
					}
				}
				return SPCapabilityChecker.serviceCapabilityCheckers;
			}
		}

		// Token: 0x060125C0 RID: 75200 RVA: 0x0070B9C0 File Offset: 0x00709BC0
		private static ReadOnlyCollection<SPCapabilityChecker> CreateCheckers()
		{
			List<SPCapabilityChecker> list = new List<SPCapabilityChecker>();
			HashSet<Guid> hashSet = new HashSet<Guid>();
			IList<string> customCapabilityCheckerTypes = null;
			IList<SPCapabilityChecker.SPServiceCapabilityCheckerInfo> serviceCapabilityCheckerInfoList = null;
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				SPCapabilityChecker.GetCapabilityCheckerInfo(out customCapabilityCheckerTypes, out serviceCapabilityCheckerInfoList);
			});
			foreach (SPCapabilityChecker.SPServiceCapabilityCheckerInfo spserviceCapabilityCheckerInfo in serviceCapabilityCheckerInfoList)
			{
				if (hashSet.Contains(spserviceCapabilityCheckerInfo.CapabilityID))
				{
					ULS.SendTraceTag(2368331U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Capability checker with capability Id {0} has already been registered. Skip.", new object[] { spserviceCapabilityCheckerInfo.CapabilityID });
				}
				else
				{
					SPGenericServiceCapabilityChecker spgenericServiceCapabilityChecker = new SPGenericServiceCapabilityChecker(spserviceCapabilityCheckerInfo.CapabilityID, spserviceCapabilityCheckerInfo.CapabilityName, spserviceCapabilityCheckerInfo.ServiceProxyType, spserviceCapabilityCheckerInfo.UserLicenseID);
					list.Add(spgenericServiceCapabilityChecker);
					hashSet.Add(spserviceCapabilityCheckerInfo.CapabilityID);
				}
			}
			foreach (string text in customCapabilityCheckerTypes)
			{
				try
				{
					Type type = Type.GetType(text);
					if (type != null)
					{
						SPCapabilityChecker spcapabilityChecker = Activator.CreateInstance(type) as SPCapabilityChecker;
						if (spcapabilityChecker != null)
						{
							ULS.SendTraceTag(2368332U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successefully created capability checker {0}", new object[] { text });
							if (hashSet.Contains(spcapabilityChecker.CapabilityID))
							{
								ULS.SendTraceTag(2368333U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Capability checker with capability Id {0} has already been registered. Skip.", new object[] { spcapabilityChecker.CapabilityID });
							}
							else
							{
								list.Add(spcapabilityChecker);
								hashSet.Add(spcapabilityChecker.CapabilityID);
							}
						}
						else
						{
							ULS.SendTraceTag(2368334U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Capability checker type {0} is not derived from {1}", new object[]
							{
								text,
								typeof(SPCapabilityChecker)
							});
						}
					}
					else
					{
						ULS.SendTraceTag(2368335U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Cannot get capability checker type {0}.", new object[] { text });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2368336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cannot create a capability checker of type {0}. {1}", new object[] { text, ex });
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x060125C1 RID: 75201 RVA: 0x0070BC64 File Offset: 0x00709E64
		private static void GetCapabilityCheckerInfo(out IList<string> customCapabilityCheckerTypes, out IList<SPCapabilityChecker.SPServiceCapabilityCheckerInfo> serviceCapabilityCheckerInfoList)
		{
			customCapabilityCheckerTypes = new List<string>();
			serviceCapabilityCheckerInfoList = new List<SPCapabilityChecker.SPServiceCapabilityCheckerInfo>();
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\CapabilityCheckers.xsd", 15);
			using (FileStream fileStream = File.OpenRead(versionedGenericSetupPath))
			{
				using (XmlReader xmlReader = XmlReader.Create(fileStream))
				{
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					xmlReaderSettings.ValidationType = ValidationType.Schema;
					xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking", xmlReader);
					XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
					xmlReaderSettings.XmlResolver = xmlSecureResolver;
					xmlReaderSettings.IgnoreComments = true;
					xmlReaderSettings.IgnoreWhitespace = true;
					string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
					if (Directory.Exists(currentGenericSetupPath))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(currentGenericSetupPath);
						foreach (FileInfo fileInfo in directoryInfo.GetFiles("CapabilityCheckers.*.xml"))
						{
							ULS.SendTraceTag(2368337U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Reading capability checker information from {0}.", new object[] { fileInfo.FullName });
							try
							{
								using (Stream stream = File.OpenRead(fileInfo.FullName))
								{
									using (XmlReader xmlReader2 = XmlReader.Create(stream, xmlReaderSettings))
									{
										XDocument xdocument = XDocument.Load(xmlReader2);
										SPCapabilityChecker.GetCapabilityCheckerInfo(xdocument, ref customCapabilityCheckerTypes, ref serviceCapabilityCheckerInfoList);
									}
								}
							}
							catch (XmlSchemaValidationException ex)
							{
								ULS.SendTraceTag(2368338U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Schema validation on file {0} failed: {1}", new object[] { fileInfo.FullName, ex });
							}
							catch (XmlException ex2)
							{
								ULS.SendTraceTag(2368339U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Caught an exception while parsing file {0}: {1}", new object[] { fileInfo.FullName, ex2 });
							}
						}
					}
				}
			}
		}

		// Token: 0x060125C2 RID: 75202 RVA: 0x0070BEBC File Offset: 0x0070A0BC
		private static void GetCapabilityCheckerInfo(XDocument xdoc, ref IList<string> customCapabilityCheckerTypes, ref IList<SPCapabilityChecker.SPServiceCapabilityCheckerInfo> serviceCapabilityCheckerInfoList)
		{
			if (xdoc == null)
			{
				throw new ArgumentNullException("xdoc");
			}
			if (customCapabilityCheckerTypes == null)
			{
				throw new ArgumentNullException("customCapabilityCheckerTypes");
			}
			if (serviceCapabilityCheckerInfoList == null)
			{
				throw new ArgumentNullException("serviceCapabilityCheckerInfoList");
			}
			XName xname = XName.Get("{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}CapabilityChecker");
			XName xname2 = XName.Get("{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}ServiceCapabilityChecker");
			foreach (XElement xelement in xdoc.Root.Elements())
			{
				if (xelement.Name == xname)
				{
					string childElementValue = SPCapabilityChecker.GetChildElementValue(xelement, "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}Type");
					if (string.IsNullOrEmpty(childElementValue))
					{
						ULS.SendTraceTag(2368340U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid service capability checker type: '{0}'", new object[] { childElementValue });
					}
					else
					{
						customCapabilityCheckerTypes.Add(childElementValue);
					}
				}
				else if (xelement.Name == xname2)
				{
					string attributeValue = SPCapabilityChecker.GetAttributeValue(xelement, "CapabilityID");
					if (string.IsNullOrEmpty(attributeValue))
					{
						ULS.SendTraceTag(2368341U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid capability ID : '{0}'", new object[] { attributeValue });
					}
					else
					{
						Guid empty = Guid.Empty;
						if (Guid.TryParse(attributeValue, out empty))
						{
							SPCapabilityChecker.SPServiceCapabilityCheckerInfo spserviceCapabilityCheckerInfo = new SPCapabilityChecker.SPServiceCapabilityCheckerInfo();
							spserviceCapabilityCheckerInfo.CapabilityID = empty;
							spserviceCapabilityCheckerInfo.ServiceProxyType = SPCapabilityChecker.GetAttributeValue(xelement, "ServiceProxyType");
							spserviceCapabilityCheckerInfo.CapabilityName = SPCapabilityChecker.GetAttributeValue(xelement, "CapabilityName");
							spserviceCapabilityCheckerInfo.UserLicenseID = SPCapabilityChecker.GetAttributeValue(xelement, "UserLicenseID");
							serviceCapabilityCheckerInfoList.Add(spserviceCapabilityCheckerInfo);
						}
						else
						{
							ULS.SendTraceTag(2368342U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Capability ID {0} cannot be parsed as a GUID", new object[] { attributeValue });
						}
					}
				}
			}
		}

		// Token: 0x060125C3 RID: 75203 RVA: 0x0070C094 File Offset: 0x0070A294
		private static string GetChildElementValue(XElement element, string childElementName)
		{
			XElement xelement = element.Element(childElementName);
			if (xelement != null)
			{
				return xelement.Value;
			}
			return null;
		}

		// Token: 0x060125C4 RID: 75204 RVA: 0x0070C0BC File Offset: 0x0070A2BC
		private static string GetAttributeValue(XElement element, string attributeName)
		{
			XAttribute xattribute = element.Attribute(attributeName);
			if (xattribute != null)
			{
				return xattribute.Value;
			}
			return null;
		}

		// Token: 0x060125C5 RID: 75205 RVA: 0x0070C0F0 File Offset: 0x0070A2F0
		private List<SPCapability> GetMissingFeatureDependencies(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, bool shouldLog)
		{
			IEnumerable<string> enumerable = null;
			IEnumerable<Guid> featureDependencies = this.FeatureDependencies;
			if (featureDependencies != null)
			{
				enumerable = featureDependencies.Select<Guid, string>((Guid featureGuid) => featureGuid.ToString("B"));
			}
			List<SPCapability> list;
			if (enumerable == null || enumerable.Count<string>() == 0)
			{
				list = new List<SPCapability>();
			}
			else
			{
				SPAppPrerequisiteCollection spappPrerequisiteCollection = new SPAppPrerequisiteCollection(enumerable, AppPrerequisiteType.Feature, shouldLog);
				list = spappPrerequisiteCollection.CheckMissingCapabilities(prerequisitesCheckingContext);
			}
			return list;
		}

		// Token: 0x060125C6 RID: 75206 RVA: 0x0070C154 File Offset: 0x0070A354
		internal List<SPCapability> GetMissingCapabilities(SPAppPrerequisitesCheckingContext context, bool shouldLog)
		{
			List<SPCapability> list;
			using (new SPMonitoredScope(base.GetType().Name + ": GetMissingCapabilities"))
			{
				List<SPCapability> missingFeatureDependencies = this.GetMissingFeatureDependencies(context, shouldLog);
				IEnumerable<string> missingServiceDependencyNames = this.GetMissingServiceDependencyNames(context.Web);
				if (missingFeatureDependencies != null)
				{
					foreach (string text in missingServiceDependencyNames)
					{
						missingFeatureDependencies.Add(new SPCapability(Guid.Empty, text, null, SPCapabilityStatus.Unavailable, SPCapabilityType.Service));
					}
				}
				IEnumerable<SPCapability> missingCustomDependencies = this.GetMissingCustomDependencies(context.Web);
				if (missingCustomDependencies != null)
				{
					foreach (SPCapability spcapability in missingCustomDependencies)
					{
						if (spcapability.Status == SPCapabilityStatus.Enabled)
						{
							ULS.SendTraceTag(2433230U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Capability {0} is returned as missing capability, but its status is {1}.", new object[] { spcapability.Name, spcapability.Status });
						}
						else
						{
							missingFeatureDependencies.Add(spcapability);
						}
					}
				}
				IEnumerable<string> enumerable = this.CheckUsageRightForCurrentUser(context.Web);
				if (enumerable != null)
				{
					foreach (string text2 in enumerable)
					{
						missingFeatureDependencies.Add(new SPCapability(Guid.Empty, text2, null, SPCapabilityStatus.UnlicensedForUser, SPCapabilityType.Service));
					}
				}
				IEnumerable<string> enumerable2 = this.CheckUsageRightForCurrentTenant(context.Web);
				if (enumerable2 != null)
				{
					foreach (string text3 in enumerable2)
					{
						missingFeatureDependencies.Add(new SPCapability(Guid.Empty, text3, null, SPCapabilityStatus.UnlicensedForTenant, SPCapabilityType.Service));
					}
				}
				list = missingFeatureDependencies;
			}
			return list;
		}

		// Token: 0x0400C19C RID: 49564
		private const string AppPrerequisitesCheckingNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking";

		// Token: 0x0400C19D RID: 49565
		private const string CapabilityCheckerElementFullQualifiedName = "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}CapabilityChecker";

		// Token: 0x0400C19E RID: 49566
		private const string ServiceCapabilityCheckerElementFullQualifiedName = "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}ServiceCapabilityChecker";

		// Token: 0x0400C19F RID: 49567
		private const string TypeElementFullQualifiedName = "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}Type";

		// Token: 0x0400C1A0 RID: 49568
		private const string CapabilityIDAttributeName = "CapabilityID";

		// Token: 0x0400C1A1 RID: 49569
		private const string CapabilityNameAttributeName = "CapabilityName";

		// Token: 0x0400C1A2 RID: 49570
		private const string UserLicenseIDAttributeName = "UserLicenseID";

		// Token: 0x0400C1A3 RID: 49571
		private const string ServiceProxyTypeAttributeName = "ServiceProxyType";

		// Token: 0x0400C1A4 RID: 49572
		private const string ServiceCapabilityCheckerXsdPath = "template\\xml\\CapabilityCheckers.xsd";

		// Token: 0x0400C1A5 RID: 49573
		private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("SPCapabilityCheckerCacheLock", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion, -1);

		// Token: 0x0400C1A6 RID: 49574
		private static ReadOnlyCollection<SPCapabilityChecker> serviceCapabilityCheckers = null;

		// Token: 0x02001CFF RID: 7423
		private class SPServiceCapabilityCheckerInfo
		{
			// Token: 0x17005933 RID: 22835
			// (get) Token: 0x060125CA RID: 75210 RVA: 0x0070C3BB File Offset: 0x0070A5BB
			// (set) Token: 0x060125CB RID: 75211 RVA: 0x0070C3C3 File Offset: 0x0070A5C3
			internal Guid CapabilityID { get; set; }

			// Token: 0x17005934 RID: 22836
			// (get) Token: 0x060125CC RID: 75212 RVA: 0x0070C3CC File Offset: 0x0070A5CC
			// (set) Token: 0x060125CD RID: 75213 RVA: 0x0070C3D4 File Offset: 0x0070A5D4
			internal string CapabilityName { get; set; }

			// Token: 0x17005935 RID: 22837
			// (get) Token: 0x060125CE RID: 75214 RVA: 0x0070C3DD File Offset: 0x0070A5DD
			// (set) Token: 0x060125CF RID: 75215 RVA: 0x0070C3E5 File Offset: 0x0070A5E5
			internal string ServiceProxyType { get; set; }

			// Token: 0x17005936 RID: 22838
			// (get) Token: 0x060125D0 RID: 75216 RVA: 0x0070C3EE File Offset: 0x0070A5EE
			// (set) Token: 0x060125D1 RID: 75217 RVA: 0x0070C3F6 File Offset: 0x0070A5F6
			internal string UserLicenseID { get; set; }
		}
	}
}
