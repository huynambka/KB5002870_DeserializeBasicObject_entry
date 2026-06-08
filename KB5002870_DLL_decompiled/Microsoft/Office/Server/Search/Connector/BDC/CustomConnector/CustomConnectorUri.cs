using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.CustomConnector;

internal class CustomConnectorUri : ILobUri
{
	private ILobUri customUri;

	private static object syncRoot = 1;

	private static Dictionary<string, string> inputUriProcessorList = new Dictionary<string, string>();

	public Guid PartitionId => customUri.PartitionId;

	public IMetadataCatalog Catalog => customUri.Catalog;

	public ILobSystem LobSystem => customUri.LobSystem;

	public ILobSystemInstance LobSystemInstance => customUri.LobSystemInstance;

	public IEntity Entity => customUri.Entity;

	public Identity Identity => customUri.Identity;

	public Uri SourceUri => customUri.SourceUri;

	public void LoadILobUriClass(string path)
	{
		Uri uri = new Uri(path);
		string scheme = uri.Scheme;
		string value = null;
		bool flag = false;
		if (inputUriProcessorList.ContainsKey(scheme))
		{
			flag = inputUriProcessorList.TryGetValue(scheme, out value);
			ULS.SendTraceTag(1684680754u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "InputUriProcessor for scheme " + scheme + " found in cache : " + value);
		}
		if (!flag || string.IsNullOrEmpty(value))
		{
			string modelFileForScheme = CustomConnectorUtility.GetModelFileForScheme(scheme);
			if (string.IsNullOrEmpty(modelFileForScheme))
			{
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ConnectionRegistrationError, CultureInfo.InvariantCulture));
			}
			value = CustomConnectorUtility.GetLobSystemProperty(modelFileForScheme, "InputUriProcessor");
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InputUriOrOutputUriProcessorError, CultureInfo.InvariantCulture), new object[1] { scheme + "(" + modelFileForScheme + ")" }));
			}
			lock (syncRoot)
			{
				if (!inputUriProcessorList.ContainsKey(scheme))
				{
					inputUriProcessorList.Add(scheme, value);
				}
			}
			ULS.SendTraceTag(1684680755u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "InputUriProcessor for scheme " + scheme + " loaded from model : " + value);
		}
		try
		{
			Type type = Type.GetType(value);
			object obj = Activator.CreateInstance(type);
			customUri = (ILobUri)obj;
		}
		catch (ArgumentNullException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InputUriOrOutputUriProcessorError, CultureInfo.InvariantCulture), new object[1] { scheme }));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684680756u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "Exception loading InputUriProcessor class " + ex2);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InputUriOrOutputUriProcessorValue, CultureInfo.InvariantCulture), new object[2] { value, scheme }), ex2);
		}
	}

	public void Initialize(IConnectionContext connectionContext)
	{
		Util.EnsureNotNull("connectionContext", connectionContext);
		LoadILobUriClass(connectionContext.Path.OriginalString);
		customUri.Initialize(connectionContext);
	}
}
