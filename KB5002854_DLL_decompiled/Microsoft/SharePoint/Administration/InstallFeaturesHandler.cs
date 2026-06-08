using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class InstallFeaturesHandler : SPUnattendFarmJoinHandler
{
	public override string ExpectKey => "InstallAllFeatures";

	public override string ExpectValue => "true";

	protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
	{
		ULS.SendTraceTag(4587996u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Install all features");
		PSConfigHelper.ScanAndInstallAllFeatures(e.Farm.FeatureDefinitions, scanOnly: false, force: false, out var _);
		ULS.SendTraceTag(4587997u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validating Installed features");
		if (TryGetValidationFeatureList(e.Farm, out var validatingFeatures))
		{
			ULS.SendTraceTag(4587998u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Validating {0} features", validatingFeatures.Length);
			ValidateInstalledFeatures(e.Farm, validatingFeatures);
		}
	}

	public bool ShouldUseExcludedFeatureManifest(SPFarm farm)
	{
		if (TryGetInitializationSettingValue(farm.InitializationSettings, "Deployment_TargetEnvironment", out var value) && value != null && !value.Equals("DevBox", StringComparison.OrdinalIgnoreCase) && !value.Equals("ZeroBox", StringComparison.OrdinalIgnoreCase) && !value.Equals("NBox", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	public bool TryGetValidationFeatureList(SPFarm farm, out string[] validatingFeatures)
	{
		validatingFeatures = null;
		if (TryGetInitializationSettingValue(farm.InitializationSettings, "InstalledFeatureManifest", out var value))
		{
			value = Path.Combine(SPUtility.GetVersionedGenericSetupPath("config", 15), value);
			if (File.Exists(value))
			{
				ULS.SendTraceTag(4587999u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, " Loading feature manifest {0} for installation validation", value);
				validatingFeatures = ReadFeatureManifest(value);
				if (ShouldUseExcludedFeatureManifest(farm))
				{
					ULS.SendTraceTag(4588000u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, " Loading devbox excluded feature manifestfor installation validation");
					validatingFeatures = ExcludeDevboxNotWorkingFeatures(validatingFeatures);
				}
				return true;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "InstalledFeatureManifest {0} is missing", new object[1] { value }));
		}
		ULS.SendTraceTag(4588001u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Installing features manifest is not set, skip feature installation validation");
		return false;
	}

	public string[] ExcludeDevboxNotWorkingFeatures(string[] validatingFeatures)
	{
		ULS.SendTraceTag(4588002u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Excluding features not working on DevBox for feature installation validation");
		List<string> list = new List<string>();
		string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("config", 15), "ExcludedDevboxFeatureManifest.txt");
		if (File.Exists(text))
		{
			ULS.SendTraceTag(4588003u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Excluded manifest for installation validation is {0}", text);
			string[] array = ReadFeatureManifest(text);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				ULS.SendTraceTag(4588032u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Excluding feature {0}", text2);
				hashSet.Add(text2);
			}
			foreach (string item in validatingFeatures)
			{
				if (!hashSet.Contains(item))
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "ExcludedFeatureManifest {0} is missing", new object[1] { text }));
	}

	private string[] ReadFeatureManifest(string featureManifest)
	{
		using StreamReader streamReader = new StreamReader(featureManifest);
		List<string> list = new List<string>();
		string text = null;
		while ((text = streamReader.ReadLine()) != null)
		{
			if (!text.StartsWith("#"))
			{
				string[] array = text.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 0)
				{
					list.Add(array[0].Trim(' '));
				}
			}
		}
		return list.ToArray();
	}

	public void ValidateInstalledFeatures(SPFarm farm, string[] expectedFeatures)
	{
		HashSet<string> hashSet = new HashSet<string>(expectedFeatures, StringComparer.OrdinalIgnoreCase);
		foreach (SPFeatureDefinition featureDefinition in farm.FeatureDefinitions)
		{
			hashSet.Remove(featureDefinition.DisplayName);
		}
		if (hashSet.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Expected features are not found. Missing features include:");
		foreach (string item in hashSet)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(" ");
		}
		throw new InvalidOperationException(stringBuilder.ToString());
	}
}
