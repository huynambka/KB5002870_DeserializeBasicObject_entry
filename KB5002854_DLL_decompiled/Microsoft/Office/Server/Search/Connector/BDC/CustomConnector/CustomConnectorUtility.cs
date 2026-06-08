using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.Office.Server.Search.Connector.BDC.CustomConnector;

internal class CustomConnectorUtility
{
	private static object syncRoot = 1;

	internal static string GetModelFileForScheme(string scheme)
	{
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication val = (SearchServiceApplication)(object)((item is SearchServiceApplication) ? item : null);
			ULS.SendTraceTag(1684680757u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Checking for model file path in " + ((SPPersistedObject)val).Name + " for scheme " + scheme);
			string connectorModelFilePath = CustomConnectorContentSource.GetConnectorModelFilePath(val, scheme);
			if (!string.IsNullOrEmpty(connectorModelFilePath))
			{
				return connectorModelFilePath;
			}
		}
		return null;
	}

	internal static string GetLobSystemProperty(string modelFilePath, string propertyName)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(1684680758u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Checking for property " + propertyName + " in model file " + modelFilePath);
		IMetadataCatalog catalog = null;
		lock (syncRoot)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					catalog = LoadCatalog(modelFilePath);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		if (catalog != null)
		{
			foreach (KeyValuePair<string, ILobSystem> item in (IEnumerable<KeyValuePair<string, ILobSystem>>)catalog.GetLobSystems("*"))
			{
				INamedPropertyDictionary properties = ((IMetadataObject)item.Value).GetProperties();
				if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propertyName))
				{
					return ((IReadOnlyDictionary<string, object>)(object)properties)[propertyName] as string;
				}
			}
			return null;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_UnableToLoadModelFile, CultureInfo.InvariantCulture), new object[1] { modelFilePath }));
	}

	internal static IMetadataCatalog LoadCatalog(string filePath)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		FileBackedMetadataCatalog val = new FileBackedMetadataCatalog();
		FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		val.ImportPackage((Stream)fileStream, new ParseContext(), (PackageContents)15);
		Util.OverrideThrottleRuleToMax((IMetadataCatalog)(object)val);
		return (IMetadataCatalog)(object)val;
	}
}
