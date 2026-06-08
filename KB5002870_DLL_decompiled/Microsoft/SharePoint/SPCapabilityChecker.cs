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

namespace Microsoft.SharePoint;

public abstract class SPCapabilityChecker
{
	private class SPServiceCapabilityCheckerInfo
	{
		internal Guid CapabilityID { get; set; }

		internal string CapabilityName { get; set; }

		internal string ServiceProxyType { get; set; }

		internal string UserLicenseID { get; set; }
	}

	private const string AppPrerequisitesCheckingNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking";

	private const string CapabilityCheckerElementFullQualifiedName = "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}CapabilityChecker";

	private const string ServiceCapabilityCheckerElementFullQualifiedName = "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}ServiceCapabilityChecker";

	private const string TypeElementFullQualifiedName = "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}Type";

	private const string CapabilityIDAttributeName = "CapabilityID";

	private const string CapabilityNameAttributeName = "CapabilityName";

	private const string UserLicenseIDAttributeName = "UserLicenseID";

	private const string ServiceProxyTypeAttributeName = "ServiceProxyType";

	private const string ServiceCapabilityCheckerXsdPath = "template\\xml\\CapabilityCheckers.xsd";

	private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("SPCapabilityCheckerCacheLock", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion, -1);

	private static ReadOnlyCollection<SPCapabilityChecker> serviceCapabilityCheckers = null;

	public abstract Guid CapabilityID { get; }

	public virtual IEnumerable<Guid> FeatureDependencies => new List<Guid>();

	internal static ReadOnlyCollection<SPCapabilityChecker> CapabilityCheckers
	{
		get
		{
			if (serviceCapabilityCheckers == null)
			{
				using (cacheLock.AcquireWriterLock())
				{
					if (serviceCapabilityCheckers == null)
					{
						serviceCapabilityCheckers = CreateCheckers();
					}
				}
			}
			return serviceCapabilityCheckers;
		}
	}

	public virtual IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
	{
		return new List<string>();
	}

	public virtual IEnumerable<SPCapability> GetMissingCustomDependencies(SPWeb hostWeb)
	{
		return Enumerable.Empty<SPCapability>();
	}

	public virtual IEnumerable<string> CheckUsageRightForCurrentUser(SPWeb hostWeb)
	{
		return new List<string>();
	}

	public virtual IEnumerable<string> CheckUsageRightForCurrentTenant(SPWeb hostWeb)
	{
		return new List<string>();
	}

	private static ReadOnlyCollection<SPCapabilityChecker> CreateCheckers()
	{
		List<SPCapabilityChecker> list = new List<SPCapabilityChecker>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		IList<string> customCapabilityCheckerTypes = null;
		IList<SPServiceCapabilityCheckerInfo> serviceCapabilityCheckerInfoList = null;
		Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
		{
			GetCapabilityCheckerInfo(out customCapabilityCheckerTypes, out serviceCapabilityCheckerInfoList);
		});
		foreach (SPServiceCapabilityCheckerInfo item2 in serviceCapabilityCheckerInfoList)
		{
			if (Enumerable.Contains(hashSet, item2.CapabilityID))
			{
				ULS.SendTraceTag(2368331u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Capability checker with capability Id {0} has already been registered. Skip.", item2.CapabilityID);
			}
			else
			{
				SPGenericServiceCapabilityChecker item = new SPGenericServiceCapabilityChecker(item2.CapabilityID, item2.CapabilityName, item2.ServiceProxyType, item2.UserLicenseID);
				list.Add(item);
				hashSet.Add(item2.CapabilityID);
			}
		}
		foreach (string item3 in customCapabilityCheckerTypes)
		{
			try
			{
				Type type = Type.GetType(item3);
				if (type != null)
				{
					if (Activator.CreateInstance(type) is SPCapabilityChecker sPCapabilityChecker)
					{
						ULS.SendTraceTag(2368332u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successefully created capability checker {0}", item3);
						if (hashSet.Contains(sPCapabilityChecker.CapabilityID))
						{
							ULS.SendTraceTag(2368333u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Capability checker with capability Id {0} has already been registered. Skip.", sPCapabilityChecker.CapabilityID);
						}
						else
						{
							list.Add(sPCapabilityChecker);
							hashSet.Add(sPCapabilityChecker.CapabilityID);
						}
					}
					else
					{
						ULS.SendTraceTag(2368334u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Capability checker type {0} is not derived from {1}", item3, typeof(SPCapabilityChecker));
					}
				}
				else
				{
					ULS.SendTraceTag(2368335u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Cannot get capability checker type {0}.", item3);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2368336u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cannot create a capability checker of type {0}. {1}", item3, ex);
			}
		}
		return list.AsReadOnly();
	}

	private static void GetCapabilityCheckerInfo(out IList<string> customCapabilityCheckerTypes, out IList<SPServiceCapabilityCheckerInfo> serviceCapabilityCheckerInfoList)
	{
		customCapabilityCheckerTypes = new List<string>();
		serviceCapabilityCheckerInfoList = new List<SPServiceCapabilityCheckerInfo>();
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\CapabilityCheckers.xsd", 15);
		using FileStream input = File.OpenRead(versionedGenericSetupPath);
		using XmlReader schemaDocument = XmlReader.Create(input);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking", schemaDocument);
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
		xmlReaderSettings.XmlResolver = xmlResolver;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
		if (!Directory.Exists(currentGenericSetupPath))
		{
			return;
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(currentGenericSetupPath);
		FileInfo[] files = directoryInfo.GetFiles("CapabilityCheckers.*.xml");
		foreach (FileInfo fileInfo in files)
		{
			ULS.SendTraceTag(2368337u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Reading capability checker information from {0}.", fileInfo.FullName);
			try
			{
				using Stream input2 = File.OpenRead(fileInfo.FullName);
				using XmlReader reader = XmlReader.Create(input2, xmlReaderSettings);
				XDocument xdoc = XDocument.Load(reader);
				GetCapabilityCheckerInfo(xdoc, ref customCapabilityCheckerTypes, ref serviceCapabilityCheckerInfoList);
			}
			catch (XmlSchemaValidationException ex)
			{
				ULS.SendTraceTag(2368338u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Schema validation on file {0} failed: {1}", fileInfo.FullName, ex);
			}
			catch (XmlException ex2)
			{
				ULS.SendTraceTag(2368339u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Caught an exception while parsing file {0}: {1}", fileInfo.FullName, ex2);
			}
		}
	}

	private static void GetCapabilityCheckerInfo(XDocument xdoc, ref IList<string> customCapabilityCheckerTypes, ref IList<SPServiceCapabilityCheckerInfo> serviceCapabilityCheckerInfoList)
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
		XName xName = XName.Get("{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}CapabilityChecker");
		XName xName2 = XName.Get("{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}ServiceCapabilityChecker");
		foreach (XElement item in xdoc.Root.Elements())
		{
			if (item.Name == xName)
			{
				string childElementValue = GetChildElementValue(item, "{http://schemas.microsoft.com/sharepoint/2012/app/prerequisiteschecking}Type");
				if (string.IsNullOrEmpty(childElementValue))
				{
					ULS.SendTraceTag(2368340u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid service capability checker type: '{0}'", childElementValue);
				}
				else
				{
					customCapabilityCheckerTypes.Add(childElementValue);
				}
			}
			else
			{
				if (!(item.Name == xName2))
				{
					continue;
				}
				string attributeValue = GetAttributeValue(item, "CapabilityID");
				if (string.IsNullOrEmpty(attributeValue))
				{
					ULS.SendTraceTag(2368341u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid capability ID : '{0}'", attributeValue);
					continue;
				}
				Guid result = Guid.Empty;
				if (Guid.TryParse(attributeValue, out result))
				{
					SPServiceCapabilityCheckerInfo sPServiceCapabilityCheckerInfo = new SPServiceCapabilityCheckerInfo();
					sPServiceCapabilityCheckerInfo.CapabilityID = result;
					sPServiceCapabilityCheckerInfo.ServiceProxyType = GetAttributeValue(item, "ServiceProxyType");
					sPServiceCapabilityCheckerInfo.CapabilityName = GetAttributeValue(item, "CapabilityName");
					sPServiceCapabilityCheckerInfo.UserLicenseID = GetAttributeValue(item, "UserLicenseID");
					serviceCapabilityCheckerInfoList.Add(sPServiceCapabilityCheckerInfo);
				}
				else
				{
					ULS.SendTraceTag(2368342u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Capability ID {0} cannot be parsed as a GUID", attributeValue);
				}
			}
		}
	}

	private static string GetChildElementValue(XElement element, string childElementName)
	{
		return element.Element(childElementName)?.Value;
	}

	private static string GetAttributeValue(XElement element, string attributeName)
	{
		return element.Attribute(attributeName)?.Value;
	}

	private List<SPCapability> GetMissingFeatureDependencies(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, bool shouldLog)
	{
		IEnumerable<string> enumerable = null;
		IEnumerable<Guid> featureDependencies = FeatureDependencies;
		if (featureDependencies != null)
		{
			enumerable = featureDependencies.Select((Guid featureGuid) => featureGuid.ToString("B"));
		}
		List<SPCapability> list = null;
		if (enumerable == null || enumerable.Count() == 0)
		{
			return new List<SPCapability>();
		}
		SPAppPrerequisiteCollection sPAppPrerequisiteCollection = new SPAppPrerequisiteCollection(enumerable, AppPrerequisiteType.Feature, shouldLog);
		return sPAppPrerequisiteCollection.CheckMissingCapabilities(prerequisitesCheckingContext);
	}

	internal List<SPCapability> GetMissingCapabilities(SPAppPrerequisitesCheckingContext context, bool shouldLog)
	{
		using (new SPMonitoredScope(GetType().Name + ": GetMissingCapabilities"))
		{
			List<SPCapability> missingFeatureDependencies = GetMissingFeatureDependencies(context, shouldLog);
			IEnumerable<string> missingServiceDependencyNames = GetMissingServiceDependencyNames(context.Web);
			if (missingFeatureDependencies != null)
			{
				foreach (string item in missingServiceDependencyNames)
				{
					missingFeatureDependencies.Add(new SPCapability(Guid.Empty, item, null, SPCapabilityStatus.Unavailable, SPCapabilityType.Service));
				}
			}
			IEnumerable<SPCapability> missingCustomDependencies = GetMissingCustomDependencies(context.Web);
			if (missingCustomDependencies != null)
			{
				foreach (SPCapability item2 in missingCustomDependencies)
				{
					if (item2.Status == SPCapabilityStatus.Enabled)
					{
						ULS.SendTraceTag(2433230u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Capability {0} is returned as missing capability, but its status is {1}.", item2.Name, item2.Status);
					}
					else
					{
						missingFeatureDependencies.Add(item2);
					}
				}
			}
			IEnumerable<string> enumerable = CheckUsageRightForCurrentUser(context.Web);
			if (enumerable != null)
			{
				foreach (string item3 in enumerable)
				{
					missingFeatureDependencies.Add(new SPCapability(Guid.Empty, item3, null, SPCapabilityStatus.UnlicensedForUser, SPCapabilityType.Service));
				}
			}
			IEnumerable<string> enumerable2 = CheckUsageRightForCurrentTenant(context.Web);
			if (enumerable2 != null)
			{
				foreach (string item4 in enumerable2)
				{
					missingFeatureDependencies.Add(new SPCapability(Guid.Empty, item4, null, SPCapabilityStatus.UnlicensedForTenant, SPCapabilityType.Service));
				}
			}
			return missingFeatureDependencies;
		}
	}
}
