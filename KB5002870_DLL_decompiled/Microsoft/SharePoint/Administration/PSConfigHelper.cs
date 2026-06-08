using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class PSConfigHelper
{
	private static List<Guid> componentsToRegisterList;

	public static List<Guid> ComponentsToRegisterList
	{
		get
		{
			if (componentsToRegisterList == null)
			{
				componentsToRegisterList = RetrieveComponentsToRegisterList();
			}
			return componentsToRegisterList;
		}
	}

	public static ArrayList ScanAndInstallAllFeatures(SPFeatureDefinitionCollection featureDefinitionCollection, bool scanOnly, bool force, out ArrayList allfailedFeatures)
	{
		ArrayList arrayList = new ArrayList(1024);
		allfailedFeatures = new ArrayList();
		arrayList = ScanAndInstallFeatures(featureDefinitionCollection, Guid.Empty, scanOnly, force, out var failedFeatures);
		allfailedFeatures.AddRange(failedFeatures);
		foreach (Guid componentsToRegister in ComponentsToRegisterList)
		{
			arrayList.AddRange(ScanAndInstallFeatures(featureDefinitionCollection, componentsToRegister, scanOnly, force, out failedFeatures));
			allfailedFeatures.AddRange(failedFeatures);
		}
		return arrayList;
	}

	public static ArrayList ScanAndInstallFeatures(SPFeatureDefinitionCollection featureDefinitionCollection, Guid solutionId, bool scanOnly, bool force, out ArrayList failedFeatures)
	{
		ArrayList arrayList = null;
		if (Guid.Empty.Equals(solutionId))
		{
			ULS.SendTraceTag(4535947u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning for all default features. Those features found will be installed");
			return featureDefinitionCollection.ScanForFeaturesCore(solutionId, scanOnly, force, out failedFeatures);
		}
		ULS.SendTraceTag(4535948u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning for features with solution id {0}. Those features found will be installed", solutionId);
		return featureDefinitionCollection.ScanForFeaturesCore(solutionId, scanOnly, force, out failedFeatures);
	}

	public static List<Guid> RetrieveComponentsToRegisterList()
	{
		ULS.SendTraceTag(4487104u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Enter PSConfigHelper.RetrieveComponentsToRegisterList");
		List<Guid> componentsList = new List<Guid>();
		string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ComponentsToRegister";
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
		{
			if (registryKey == null)
			{
				throw new ArgumentNullException(text);
			}
			ULS.SendTraceTag(4487105u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Looking up solutionIds listed under registry key {0}", text);
			AddComponentSubKeysToSolutionIdsList(registryKey, ref componentsList);
			string[] subKeyNames = registryKey.GetSubKeyNames();
			string[] array = subKeyNames;
			foreach (string text2 in array)
			{
				string text3 = text + "\\" + text2;
				RegistryKey componentsToRegisterRegistry = Registry.LocalMachine.OpenSubKey(text3);
				ULS.SendTraceTag(4487106u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Looking up solutionIds listed under registry key {0}", text3);
				AddComponentSubKeysToSolutionIdsList(componentsToRegisterRegistry, ref componentsList);
			}
		}
		ULS.SendTraceTag(4487107u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Leave PSConfigHelper.RetrieveComponentsToRegisterList");
		return componentsList;
	}

	private static void AddComponentSubKeysToSolutionIdsList(RegistryKey componentsToRegisterRegistry, ref List<Guid> componentsList)
	{
		ULS.SendTraceTag(4487108u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Enter PSConfigHelper.AddComponentSubKeysToSolutionIdsList");
		string[] array = new string[0];
		array = componentsToRegisterRegistry.GetValueNames();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4487109u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Solution id is null or empty. Ignoring it.");
				continue;
			}
			Guid empty = Guid.Empty;
			try
			{
				empty = new Guid(text);
			}
			catch (FormatException ex)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "The value for the registry name {0} in {1} has an invalid format", new object[2] { text, componentsToRegisterRegistry.Name });
				ULS.SendExceptionTag(4487110u, ULSCat.msoulscat_WSS_General, ex, text2);
				throw new InvalidDataException(text2);
			}
			if (!componentsList.Contains(empty))
			{
				ULS.SendTraceTag(4487111u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding solutionId {0} to list of components to register", text);
				componentsList.Add(empty);
			}
			else
			{
				ULS.SendTraceTag(4487112u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SolutionId {0} already exists in the list of components to register", text);
			}
		}
		ULS.SendTraceTag(4487113u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave PSConfigHelper.AddComponentSubKeysToSolutionIdsList");
	}
}
