using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200065B RID: 1627
	internal static class PSConfigHelper
	{
		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06004008 RID: 16392 RVA: 0x00201FE2 File Offset: 0x002001E2
		public static List<Guid> ComponentsToRegisterList
		{
			get
			{
				if (PSConfigHelper.componentsToRegisterList == null)
				{
					PSConfigHelper.componentsToRegisterList = PSConfigHelper.RetrieveComponentsToRegisterList();
				}
				return PSConfigHelper.componentsToRegisterList;
			}
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x00201FFC File Offset: 0x002001FC
		public static ArrayList ScanAndInstallAllFeatures(SPFeatureDefinitionCollection featureDefinitionCollection, bool scanOnly, bool force, out ArrayList allfailedFeatures)
		{
			ArrayList arrayList = new ArrayList(1024);
			allfailedFeatures = new ArrayList();
			ArrayList arrayList2;
			arrayList = PSConfigHelper.ScanAndInstallFeatures(featureDefinitionCollection, Guid.Empty, scanOnly, force, out arrayList2);
			allfailedFeatures.AddRange(arrayList2);
			foreach (Guid guid in PSConfigHelper.ComponentsToRegisterList)
			{
				arrayList.AddRange(PSConfigHelper.ScanAndInstallFeatures(featureDefinitionCollection, guid, scanOnly, force, out arrayList2));
				allfailedFeatures.AddRange(arrayList2);
			}
			return arrayList;
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x0020208C File Offset: 0x0020028C
		public static ArrayList ScanAndInstallFeatures(SPFeatureDefinitionCollection featureDefinitionCollection, Guid solutionId, bool scanOnly, bool force, out ArrayList failedFeatures)
		{
			ArrayList arrayList;
			if (Guid.Empty.Equals(solutionId))
			{
				ULS.SendTraceTag(4535947U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning for all default features. Those features found will be installed");
				arrayList = featureDefinitionCollection.ScanForFeaturesCore(solutionId, scanOnly, force, out failedFeatures);
			}
			else
			{
				ULS.SendTraceTag(4535948U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning for features with solution id {0}. Those features found will be installed", new object[] { solutionId });
				arrayList = featureDefinitionCollection.ScanForFeaturesCore(solutionId, scanOnly, force, out failedFeatures);
			}
			return arrayList;
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x00202104 File Offset: 0x00200304
		public static List<Guid> RetrieveComponentsToRegisterList()
		{
			ULS.SendTraceTag(4487104U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Enter PSConfigHelper.RetrieveComponentsToRegisterList");
			List<Guid> list = new List<Guid>();
			string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ComponentsToRegister";
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
			{
				if (registryKey == null)
				{
					throw new ArgumentNullException(text);
				}
				ULS.SendTraceTag(4487105U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Looking up solutionIds listed under registry key {0}", new object[] { text });
				PSConfigHelper.AddComponentSubKeysToSolutionIdsList(registryKey, ref list);
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string text2 in subKeyNames)
				{
					string text3 = text + "\\" + text2;
					RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(text3);
					ULS.SendTraceTag(4487106U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Looking up solutionIds listed under registry key {0}", new object[] { text3 });
					PSConfigHelper.AddComponentSubKeysToSolutionIdsList(registryKey2, ref list);
				}
			}
			ULS.SendTraceTag(4487107U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Leave PSConfigHelper.RetrieveComponentsToRegisterList");
			return list;
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x00202228 File Offset: 0x00200428
		private static void AddComponentSubKeysToSolutionIdsList(RegistryKey componentsToRegisterRegistry, ref List<Guid> componentsList)
		{
			ULS.SendTraceTag(4487108U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Enter PSConfigHelper.AddComponentSubKeysToSolutionIdsList");
			string[] array = new string[0];
			array = componentsToRegisterRegistry.GetValueNames();
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(4487109U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution id is null or empty. Ignoring it.");
				}
				else
				{
					Guid guid = Guid.Empty;
					try
					{
						guid = new Guid(text);
					}
					catch (FormatException ex)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "The value for the registry name {0} in {1} has an invalid format", new object[] { text, componentsToRegisterRegistry.Name });
						ULS.SendExceptionTag(4487110U, ULSCat.msoulscat_WSS_General, ex, text2, new object[0]);
						throw new InvalidDataException(text2);
					}
					if (!componentsList.Contains(guid))
					{
						ULS.SendTraceTag(4487111U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding solutionId {0} to list of components to register", new object[] { text });
						componentsList.Add(guid);
					}
					else
					{
						ULS.SendTraceTag(4487112U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SolutionId {0} already exists in the list of components to register", new object[] { text });
					}
				}
			}
			ULS.SendTraceTag(4487113U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave PSConfigHelper.AddComponentSubKeysToSolutionIdsList");
		}

		// Token: 0x040027B1 RID: 10161
		private static List<Guid> componentsToRegisterList;
	}
}
