using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B8B RID: 2955
	internal sealed class InstallFeaturesHandler : SPUnattendFarmJoinHandler
	{
		// Token: 0x1700247C RID: 9340
		// (get) Token: 0x06007D62 RID: 32098 RVA: 0x00395988 File Offset: 0x00393B88
		public override string ExpectKey
		{
			get
			{
				return "InstallAllFeatures";
			}
		}

		// Token: 0x1700247D RID: 9341
		// (get) Token: 0x06007D63 RID: 32099 RVA: 0x0039598F File Offset: 0x00393B8F
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06007D64 RID: 32100 RVA: 0x00395998 File Offset: 0x00393B98
		protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
		{
			ULS.SendTraceTag(4587996U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Install all features");
			ArrayList arrayList;
			PSConfigHelper.ScanAndInstallAllFeatures(e.Farm.FeatureDefinitions, false, false, out arrayList);
			ULS.SendTraceTag(4587997U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Validating Installed features");
			string[] array;
			if (this.TryGetValidationFeatureList(e.Farm, out array))
			{
				ULS.SendTraceTag(4587998U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Validating {0} features", new object[] { array.Length });
				this.ValidateInstalledFeatures(e.Farm, array);
			}
		}

		// Token: 0x06007D65 RID: 32101 RVA: 0x00395A2C File Offset: 0x00393C2C
		public bool ShouldUseExcludedFeatureManifest(SPFarm farm)
		{
			string text;
			return !base.TryGetInitializationSettingValue(farm.InitializationSettings, "Deployment_TargetEnvironment", out text) || text == null || text.Equals("DevBox", StringComparison.OrdinalIgnoreCase) || text.Equals("ZeroBox", StringComparison.OrdinalIgnoreCase) || text.Equals("NBox", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06007D66 RID: 32102 RVA: 0x00395A80 File Offset: 0x00393C80
		public bool TryGetValidationFeatureList(SPFarm farm, out string[] validatingFeatures)
		{
			validatingFeatures = null;
			string text;
			if (!base.TryGetInitializationSettingValue(farm.InitializationSettings, "InstalledFeatureManifest", out text))
			{
				ULS.SendTraceTag(4588001U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Installing features manifest is not set, skip feature installation validation");
				return false;
			}
			text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("config", 15), text);
			if (File.Exists(text))
			{
				ULS.SendTraceTag(4587999U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, " Loading feature manifest {0} for installation validation", new object[] { text });
				validatingFeatures = this.ReadFeatureManifest(text);
				if (this.ShouldUseExcludedFeatureManifest(farm))
				{
					ULS.SendTraceTag(4588000U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, " Loading devbox excluded feature manifestfor installation validation");
					validatingFeatures = this.ExcludeDevboxNotWorkingFeatures(validatingFeatures);
				}
				return true;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "InstalledFeatureManifest {0} is missing", new object[] { text }));
		}

		// Token: 0x06007D67 RID: 32103 RVA: 0x00395B54 File Offset: 0x00393D54
		public string[] ExcludeDevboxNotWorkingFeatures(string[] validatingFeatures)
		{
			ULS.SendTraceTag(4588002U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Excluding features not working on DevBox for feature installation validation");
			List<string> list = new List<string>();
			string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("config", 15), "ExcludedDevboxFeatureManifest.txt");
			if (File.Exists(text))
			{
				ULS.SendTraceTag(4588003U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Excluded manifest for installation validation is {0}", new object[] { text });
				string[] array = this.ReadFeatureManifest(text);
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (string text2 in array)
				{
					ULS.SendTraceTag(4588032U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Excluding feature {0}", new object[] { text2 });
					hashSet.Add(text2);
				}
				foreach (string text3 in validatingFeatures)
				{
					if (!hashSet.Contains(text3))
					{
						list.Add(text3);
					}
				}
				return list.ToArray();
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "ExcludedFeatureManifest {0} is missing", new object[] { text }));
		}

		// Token: 0x06007D68 RID: 32104 RVA: 0x00395C80 File Offset: 0x00393E80
		private string[] ReadFeatureManifest(string featureManifest)
		{
			string[] array2;
			using (StreamReader streamReader = new StreamReader(featureManifest))
			{
				List<string> list = new List<string>();
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					if (!text.StartsWith("#"))
					{
						string[] array = text.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length > 0)
						{
							list.Add(array[0].Trim(new char[] { ' ' }));
						}
					}
				}
				array2 = list.ToArray();
			}
			return array2;
		}

		// Token: 0x06007D69 RID: 32105 RVA: 0x00395D1C File Offset: 0x00393F1C
		public void ValidateInstalledFeatures(SPFarm farm, string[] expectedFeatures)
		{
			HashSet<string> hashSet = new HashSet<string>(expectedFeatures, StringComparer.OrdinalIgnoreCase);
			foreach (SPFeatureDefinition spfeatureDefinition in farm.FeatureDefinitions)
			{
				hashSet.Remove(spfeatureDefinition.DisplayName);
			}
			if (hashSet.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Expected features are not found. Missing features include:");
				foreach (string text in hashSet)
				{
					stringBuilder.Append(text);
					stringBuilder.Append(" ");
				}
				throw new InvalidOperationException(stringBuilder.ToString());
			}
		}
	}
}
