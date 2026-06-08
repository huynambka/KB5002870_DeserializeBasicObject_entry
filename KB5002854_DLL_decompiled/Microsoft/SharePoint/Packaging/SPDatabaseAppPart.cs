using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPDatabaseAppPart : SPAppPart
{
	private const string collationSettingName = "Collation";

	private static IAppPartValidator[] validators = new IAppPartValidator[0];

	private string dataScriptExtractedPath;

	private string appPropertiesExtractedPath;

	private PackagePart dataPopulationScriptPart;

	private PackagePart appPropertiesPart;

	private string coallationSetting;

	internal string CollationSetting
	{
		get
		{
			if (string.IsNullOrEmpty(coallationSetting))
			{
				return "SQL_Latin1_General_CP1_CI_AS";
			}
			return coallationSetting;
		}
	}

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac";

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	internal string DacFilePath
	{
		get
		{
			if (!isExtracted)
			{
				throw new InvalidOperationException();
			}
			return extractedBasePartFilePath;
		}
	}

	internal string DataPopulationScriptPath
	{
		get
		{
			if (!isExtracted)
			{
				throw new InvalidOperationException();
			}
			return dataScriptExtractedPath;
		}
	}

	internal string AppPropertiesExtractedPath
	{
		get
		{
			if (!isExtracted)
			{
				throw new InvalidOperationException();
			}
			return appPropertiesExtractedPath;
		}
	}

	internal Stream DacFileStream => basePart.GetStream();

	internal Stream DataPopulationScriptStream
	{
		get
		{
			if (dataPopulationScriptPart != null)
			{
				return dataPopulationScriptPart.GetStream();
			}
			return null;
		}
	}

	internal bool HasDataPopulationScript => dataPopulationScriptPart != null;

	internal Dictionary<string, string> AppProperties
	{
		get
		{
			if (appPropertiesPart != null)
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Dictionary<string, string>));
				return (Dictionary<string, string>)dataContractJsonSerializer.ReadObject(appPropertiesPart.GetStream());
			}
			return null;
		}
	}

	internal SPDatabaseAppPart(PackagePart dacPart)
		: base(dacPart)
	{
		bool oneSubPart = GetOneSubPart(dacPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/dacpac-postprovisioningscript", out dataPopulationScriptPart);
		oneSubPart = GetOneSubPart(dacPart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties", out appPropertiesPart);
		if (base.ConfigSettings == null)
		{
			ULS.SendTraceTag(2156636u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: Constructor: ConfigSettings is null.");
		}
		else
		{
			coallationSetting = ParseCollationSetting(base.ConfigSettings);
		}
	}

	internal override void Extract(string baseExtractDir)
	{
		base.Extract(baseExtractDir);
		ExtractOneSubPart(basePart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/dacpac-postprovisioningscript", baseExtractDir, out dataScriptExtractedPath);
		ExtractOneSubPart(basePart, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/appproperties", baseExtractDir, out appPropertiesExtractedPath);
	}

	private bool ExtractOneSubPart(PackagePart part, string relationshipType, string extractDir, out string extractedFilePath)
	{
		if (GetOneSubPart(part, relationshipType, out var subPart))
		{
			extractedFilePath = SPPackageUtility.ExtractPart(subPart, extractDir);
			return true;
		}
		extractedFilePath = null;
		return false;
	}

	private bool GetOneSubPart(PackagePart part, string relationshipType, out PackagePart subPart)
	{
		PackageRelationshipCollection relationshipsByType = part.GetRelationshipsByType(relationshipType);
		int num = relationshipsByType.Count();
		if (num == 0)
		{
			subPart = null;
			return false;
		}
		if (num > 1)
		{
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipType", relationshipType, 1, num));
		}
		PackageRelationship packageRelationship = relationshipsByType.First();
		if (packageRelationship.TargetMode != TargetMode.Internal)
		{
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongAppRelationshipTargetMode", TargetMode.External.ToString(), packageRelationship.RelationshipType);
			throw new AppPackageValidationException(message);
		}
		subPart = part.Package.GetPart(packageRelationship.TargetUri);
		return true;
	}

	internal static string ParseCollationSetting(XElement settingsElement)
	{
		if (settingsElement == null)
		{
			ULS.SendTraceTag(2156637u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: ParseCollationSetting: settingsElement is null, returning null.");
			return null;
		}
		IEnumerable<string> source = from e in settingsElement.Elements()
			where string.Equals(e.Attribute("Name").Value, "Collation", StringComparison.OrdinalIgnoreCase)
			select e.Attribute("Value").Value;
		if (source.Count() == 0)
		{
			ULS.SendTraceTag(2156639u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: ParseCollationSetting: No settings with Name '{0}'. Returning null.", "Value");
			return null;
		}
		return source.First();
	}

	protected override byte[] CalculatePartFingerprint()
	{
		using (new SPMonitoredScope("SPDatabaseAppPart: CalculateFingerprint"))
		{
			ULS.SendTraceTag(2372059u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: CalculatePartFingerprint: Calculating fingerprint for SPDatabaseAppPart. HasDataPopulationScript='{0}'", HasDataPopulationScript);
			using HashAlgorithm hashAlgorithm = new SHA512Managed();
			SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, basePart.GetStream());
			if (HasDataPopulationScript)
			{
				ULS.SendTraceTag(2372061u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: CalculateFingerprint: including data population script in fingerprint calculation.");
				SPPackageUtility.HashStreamUsingTransformBlock(hashAlgorithm, dataPopulationScriptPart.GetStream());
			}
			hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
			byte[] hash = hashAlgorithm.Hash;
			ULS.SendTraceTag(2372062u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPDatabaseAppPart: CalculatePartFingerprint: returning hash of length='{0}' hash='{1}'.", hash.Length, Convert.ToBase64String(hash));
			return hash;
		}
	}
}
