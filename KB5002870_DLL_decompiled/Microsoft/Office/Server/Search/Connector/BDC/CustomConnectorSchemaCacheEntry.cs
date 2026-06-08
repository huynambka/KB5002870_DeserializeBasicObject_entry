using System;
using System.Globalization;
using System.IO;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Search.Connector.BDC.CustomConnector;
using Microsoft.SharePoint;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class CustomConnectorSchemaCacheEntry
{
	private object syncRoot = 1;

	private DateTime lastAccessedTime;

	private IMetadataCatalog catalog;

	internal DateTime LastAccessedTime
	{
		get
		{
			lock (syncRoot)
			{
				return lastAccessedTime;
			}
		}
	}

	internal IMetadataCatalog Catalog
	{
		get
		{
			lock (syncRoot)
			{
				lastAccessedTime = DateTime.Now;
				return catalog;
			}
		}
	}

	internal CustomConnectorSchemaCacheEntry(string scheme)
	{
		lastAccessedTime = DateTime.Now;
		LoadCatalog(scheme);
	}

	private void LoadCatalog(string scheme)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		lock (syncRoot)
		{
			string modelPath = CustomConnectorUtility.GetModelFileForScheme(scheme);
			if (string.IsNullOrEmpty(modelPath))
			{
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ConnectionRegistrationError, CultureInfo.InvariantCulture));
			}
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Expected O, but got Unknown
				FileBackedMetadataCatalog val = new FileBackedMetadataCatalog();
				FileStream fileStream = File.Open(modelPath, FileMode.Open, FileAccess.Read, FileShare.Read);
				val.ImportPackage((Stream)fileStream, new ParseContext(), (PackageContents)15);
				Util.OverrideThrottleRuleToMax((IMetadataCatalog)(object)val);
				catalog = (IMetadataCatalog)(object)val;
			});
		}
	}
}
