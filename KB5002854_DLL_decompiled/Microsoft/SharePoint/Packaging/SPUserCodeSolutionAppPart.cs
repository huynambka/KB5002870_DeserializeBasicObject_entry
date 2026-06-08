using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPUserCodeSolutionAppPart : SPAppPart
{
	private static IAppPartValidator[] validators = new IAppPartValidator[0];

	private string solutionName;

	private string solutionHash;

	private SPUserCodeSolutionPackage userCodeSolutionPackage;

	private bool isLoaded;

	private string baseExtractDir;

	internal override string ManifestRelationshipType => "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp";

	protected override IEnumerable<IAppPartValidator> Validators => validators;

	internal SPUserCodeSolutionPackage UserCodeSolutionPackage
	{
		get
		{
			if (!isLoaded)
			{
				throw new InvalidOperationException("Not Loaded");
			}
			return userCodeSolutionPackage;
		}
	}

	internal SPUserCodeSolutionAppPart(PackagePart part)
		: base(part)
	{
	}

	internal override void Extract(string extractDir)
	{
		if (base.IsExtracted)
		{
			return;
		}
		using (HashAlgorithm hashAlgorithm = new SHA256Managed())
		{
			using (CryptoStream partStream = new LengthReportingReadOnlyCryptoStream(GetStream(), hashAlgorithm, CryptoStreamMode.Read))
			{
				extractedBasePartFilePath = SPPackageUtility.ExtractPart(partStream, base.PathUri, extractDir);
			}
			solutionHash = Convert.ToBase64String(hashAlgorithm.Hash);
		}
		solutionName = Path.GetFileName(extractedBasePartFilePath);
		baseExtractDir = extractDir;
		isExtracted = true;
	}

	internal void Load(string extractDir)
	{
		Extract(extractDir);
		Load();
	}

	internal void Load()
	{
		if (!base.IsExtracted)
		{
			throw new InvalidOperationException("Not Extracted");
		}
		using (new SPMonitoredScope("Creating User Code App Solution Package"))
		{
			string tempWspExtractionPath = Path.Combine(baseExtractDir, "wspextract");
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				userCodeSolutionPackage = SPUserCodeAppSolutionPackage.Create(null, solutionName, solutionHash, extractedBasePartFilePath, tempWspExtractionPath);
			});
			isLoaded = true;
		}
	}
}
