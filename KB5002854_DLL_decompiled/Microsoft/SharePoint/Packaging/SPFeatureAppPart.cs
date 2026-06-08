using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging.Validators;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPFeatureAppPart : SPAppPart
{
	private static IAppPartValidator[] s_validators = new IAppPartValidator[1]
	{
		new SPFeatureAppPartValidator()
	};

	private List<PackagePart> m_elementManifestParts;

	private List<PackagePart> m_elementFileParts;

	private List<PackagePart> m_elementUpgradeActions;

	private SPAppResources m_featureResources;

	internal IList<PackagePart> ElementManifests => m_elementManifestParts.AsReadOnly();

	internal PackagePart FeatureFile => basePart;

	internal virtual PackagePart DefaultResources => m_featureResources.DefaultResources;

	internal virtual Dictionary<int, PackagePart> ResourcesFiles => m_featureResources.ResourcesFiles;

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature";

	protected override IEnumerable<IAppPartValidator> Validators => s_validators;

	internal SPFeatureAppPart(PackagePart part)
		: base(part)
	{
		IList<PackagePart> multipleTargetPartsOfRelationship = SPPackageUtility.GetMultipleTargetPartsOfRelationship(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-elementmanifest");
		if (multipleTargetPartsOfRelationship == null)
		{
			m_elementManifestParts = new List<PackagePart>();
		}
		else
		{
			m_elementManifestParts = new List<PackagePart>(multipleTargetPartsOfRelationship);
		}
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
		{
			IList<PackagePart> multipleTargetPartsOfRelationship2 = SPPackageUtility.GetMultipleTargetPartsOfRelationship(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-elementfile");
			if (multipleTargetPartsOfRelationship2 == null)
			{
				m_elementFileParts = new List<PackagePart>();
			}
			else
			{
				m_elementFileParts = new List<PackagePart>(multipleTargetPartsOfRelationship2);
			}
			IList<PackagePart> multipleTargetPartsOfRelationship3 = SPPackageUtility.GetMultipleTargetPartsOfRelationship(part, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-upgradeactions");
			if (multipleTargetPartsOfRelationship3 == null)
			{
				m_elementUpgradeActions = new List<PackagePart>();
			}
			else
			{
				m_elementUpgradeActions = new List<PackagePart>(multipleTargetPartsOfRelationship3);
			}
		}
		using (new SPMonitoredScope("Parsing the Feature resources"))
		{
			m_featureResources = new SPAppResources(part);
			m_featureResources.Initialize();
		}
	}

	internal override void Extract(string baseExtractDir)
	{
		base.Extract(baseExtractDir);
		if (HasElementManifests())
		{
			foreach (PackagePart elementManifestPart in m_elementManifestParts)
			{
				SPPackageUtility.ExtractPart(elementManifestPart, baseExtractDir);
			}
		}
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
		{
			if (HasElementFiles())
			{
				foreach (PackagePart elementFilePart in m_elementFileParts)
				{
					SPPackageUtility.ExtractPart(elementFilePart, baseExtractDir);
				}
			}
			if (HasElementUpgradeActions())
			{
				foreach (PackagePart elementUpgradeAction in m_elementUpgradeActions)
				{
					SPPackageUtility.ExtractPart(elementUpgradeAction, baseExtractDir);
				}
			}
		}
		if (m_featureResources.DefaultResourcesExists)
		{
			SPPackageUtility.ExtractPart(m_featureResources.DefaultResources, baseExtractDir);
		}
		if (!m_featureResources.ResourcesFilesExist)
		{
			return;
		}
		foreach (KeyValuePair<int, PackagePart> resourcesFile in m_featureResources.ResourcesFiles)
		{
			SPPackageUtility.ExtractPart(resourcesFile.Value, baseExtractDir);
		}
	}

	private static int ComparePackagePartsByUri(PackagePart p1, PackagePart p2)
	{
		return string.CompareOrdinal(p1.Uri.ToString(), p2.Uri.ToString());
	}

	protected override byte[] CalculatePartFingerprint()
	{
		using (new SPMonitoredScope("SPFeatureAppPart: CalculateFingerprint"))
		{
			ULS.SendTraceTag(2426453u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: Calculating fingerprint for SPFeatureAppPart.");
			using HashAlgorithm hashAlgorithm = new SHA512Managed();
			ULS.SendTraceTag(2426455u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: Hashing the basePart.");
			SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, basePart.GetStream());
			m_elementManifestParts.Sort(ComparePackagePartsByUri);
			foreach (PackagePart elementManifestPart in m_elementManifestParts)
			{
				ULS.SendTraceTag(2426457u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: hashing elements part '{0}'.", elementManifestPart.Uri.ToString());
				SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, elementManifestPart.GetStream());
			}
			if (m_featureResources.ResourcesFilesExist)
			{
				List<PackagePart> list = m_featureResources.ResourcesFiles.Values.ToList();
				list.Sort(ComparePackagePartsByUri);
				foreach (PackagePart item in list)
				{
					ULS.SendTraceTag(2426459u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: hashing resource part '{0}'.", item.Uri.ToString());
					SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, item.GetStream());
				}
			}
			else
			{
				ULS.SendTraceTag(2426460u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: No resource files exist.");
			}
			hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
			byte[] hash = hashAlgorithm.Hash;
			ULS.SendTraceTag(2426461u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: CalculatePartFingerprint: returning hash of length='{0}' value='{1}'.", hash.Length, Convert.ToBase64String(hash));
			return hash;
		}
	}

	internal Dictionary<string, PackagePart> GetElementManifests()
	{
		Dictionary<string, PackagePart> dictionary = new Dictionary<string, PackagePart>(m_elementManifestParts.Count);
		ULS.SendTraceTag(1714012u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: GetElementManifests: Creating a dictionary of elements files with length '{0}'.", m_elementManifestParts.Count);
		foreach (PackagePart elementManifestPart in m_elementManifestParts)
		{
			ULS.SendTraceTag(1714013u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: GetElementManifests: Adding '{0}' to the dictionary.", elementManifestPart.Uri.OriginalString);
			dictionary.Add(elementManifestPart.Uri.OriginalString, elementManifestPart);
		}
		return dictionary;
	}

	internal bool HasElementManifests()
	{
		if (m_elementManifestParts != null)
		{
			return m_elementManifestParts.Count > 0;
		}
		return false;
	}

	internal Dictionary<string, PackagePart> GetPackageParts(IList<PackagePart> parts, string partsName, string methodName)
	{
		Dictionary<string, PackagePart> dictionary = new Dictionary<string, PackagePart>(parts.Count);
		ULS.SendTraceTag(17925596u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: {1}: Creating a dictionary with length '{0}'.", parts.Count, methodName);
		foreach (PackagePart part in parts)
		{
			ULS.SendTraceTag(17925597u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPFeatureAppPart: {1}: Adding '{0}' to the dictionary.", part.Uri.OriginalString, methodName);
			dictionary.Add(part.Uri.OriginalString, part);
		}
		return dictionary;
	}

	internal Dictionary<string, PackagePart> GetFileManifests()
	{
		return GetPackageParts(m_elementFileParts, "m_elementFileParts", "GetFileManifests");
	}

	internal bool HasElementFiles()
	{
		if (m_elementFileParts != null)
		{
			return m_elementFileParts.Count > 0;
		}
		return false;
	}

	internal Dictionary<string, PackagePart> GetUpgradeActionManifests()
	{
		return GetPackageParts(m_elementUpgradeActions, "m_elementUpgradeActions", "GetUpgradeActionManifests");
	}

	internal bool HasElementUpgradeActions()
	{
		if (m_elementUpgradeActions != null)
		{
			return m_elementUpgradeActions.Count > 0;
		}
		return false;
	}
}
