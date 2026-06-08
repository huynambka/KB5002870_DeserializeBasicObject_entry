using System;
using System.Globalization;
using System.ServiceModel;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class DataProviderConnectionSettings
{
	private const string ConnectionElement = "DataConnection";

	private const string ConnectionIdAttribute = "ID";

	private const string ConnectionFileNameAttribute = "Filename";

	private const string ConnectionStringAttribute = "ConnectionString";

	private int connectionId;

	private Uri externalConnectionFileUri;

	private DataConnectionSettings externalConnectionSetting;

	private DataConnectionSettings embeddedConnectionSettings;

	private bool fallbackConnection;

	private string visioFilePath;

	internal int ID => connectionId;

	internal DataConnectionSettings ActiveConnectionSettings
	{
		get
		{
			if (ExternalConnectionSettings != null && !fallbackConnection)
			{
				return ExternalConnectionSettings;
			}
			return embeddedConnectionSettings;
		}
	}

	internal bool FallbackConnection
	{
		get
		{
			return fallbackConnection;
		}
		set
		{
			fallbackConnection = value;
		}
	}

	internal DataConnectionSettings ExternalConnectionSettings => externalConnectionSetting;

	internal DataConnectionSettings EmbeddedConnectionSettings => embeddedConnectionSettings;

	internal Uri ConnectionFileUri => externalConnectionFileUri;

	internal DataProviderConnectionSettings(string visioFileUrl)
	{
		visioFilePath = visioFileUrl;
	}

	internal void Load(XPathNavigator navigator, bool allowServiceAccount)
	{
		if (!navigator.Name.Equals("DataConnection", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(909207861u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Incorrect context mode for connection settings: {0}", navigator.Name);
			throw new InvalidOperationException();
		}
		XmlDataRetriever xmlDataRetriever = new XmlDataRetriever(navigator);
		int id = Convert.ToInt32(xmlDataRetriever.GetAttribute("ID"), CultureInfo.InvariantCulture);
		if (!xmlDataRetriever.TryGetAttribute("Filename", out var attributeValue))
		{
			attributeValue = string.Empty;
		}
		if (!xmlDataRetriever.TryGetAttribute("ConnectionString", out var attributeValue2))
		{
			attributeValue2 = string.Empty;
		}
		Load(id, attributeValue, attributeValue2, allowServiceAccount);
	}

	internal void Load(Document doc, long id, bool allowServiceAccount)
	{
		checked
		{
			if (doc.DataConnections.IdTable.TryGetItem((int)id, out var item))
			{
				string fileUri = string.Empty;
				if (!string.IsNullOrEmpty(item.FilePath) && item.FilePath.EndsWith(".odc", StringComparison.OrdinalIgnoreCase))
				{
					fileUri = item.FilePath;
				}
				Load((int)id, fileUri, item.ConnectionString, allowServiceAccount);
			}
			else
			{
				ULS.SendTraceTag(263570u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataProviderConnectionSettings: Failed to load data connection: {0}", id);
			}
		}
	}

	private void Load(int id, string fileUri, string connection, bool allowServiceAccount)
	{
		ULS.SendTraceTag(1647601761u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProviderConnectionSettings.Load");
		connectionId = id;
		externalConnectionFileUri = null;
		if (fileUri.Length != 0 && !Uri.TryCreate(fileUri, UriKind.Absolute, out externalConnectionFileUri))
		{
			externalConnectionFileUri = null;
			ULS.SendTraceTag(1681207927u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Data connection file URI is invalid.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)6));
		}
		if (externalConnectionFileUri != null)
		{
			externalConnectionSetting = DataConnectionService.GetDataConnectionFile(externalConnectionFileUri, visioFilePath);
			if (externalConnectionSetting != null)
			{
				externalConnectionSetting.AllowServiceAccount = allowServiceAccount;
				return;
			}
			ULS.SendTraceTag(1651927097u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "External connection settings could not be retrieved from the Data connection file URI.");
		}
		embeddedConnectionSettings = new DataConnectionSettings(connection);
		embeddedConnectionSettings.AllowServiceAccount = allowServiceAccount;
	}
}
