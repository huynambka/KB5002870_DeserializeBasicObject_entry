using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.CustomConnector;

internal class CustomConnectorNamingContainer : INamingContainer
{
	private INamingContainer customNamingContainer;

	private static object syncRoot = 1;

	private static Dictionary<string, string> outputUriProcessorList = new Dictionary<string, string>();

	public Guid PropertySet => customNamingContainer.PropertySet;

	public Guid PartitionId => customNamingContainer.PartitionId;

	public void LoadINamingContainerClass(Uri path)
	{
		string scheme = path.Scheme;
		string value = null;
		bool flag = false;
		if (outputUriProcessorList.ContainsKey(scheme))
		{
			flag = outputUriProcessorList.TryGetValue(scheme, out value);
			ULS.SendTraceTag(1684634169u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "OutputUriProcessor for scheme " + scheme + " found in cache : " + value);
		}
		if (!flag || string.IsNullOrEmpty(value))
		{
			string modelFileForScheme = CustomConnectorUtility.GetModelFileForScheme(scheme);
			if (string.IsNullOrEmpty(modelFileForScheme))
			{
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ConnectionRegistrationError, CultureInfo.InvariantCulture));
			}
			value = CustomConnectorUtility.GetLobSystemProperty(modelFileForScheme, "OutputUriProcessor");
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InputUriOrOutputUriProcessorError, CultureInfo.InvariantCulture), new object[1] { scheme + "(" + modelFileForScheme + ")" }));
			}
			lock (syncRoot)
			{
				if (!outputUriProcessorList.ContainsKey(scheme))
				{
					outputUriProcessorList.Add(scheme, value);
				}
			}
			ULS.SendTraceTag(1684680752u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "OutputUriProcessor for scheme " + scheme + " loaded from model : " + value);
		}
		try
		{
			Type type = Type.GetType(value);
			object obj = Activator.CreateInstance(type);
			customNamingContainer = (INamingContainer)obj;
		}
		catch (ArgumentNullException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InputUriOrOutputUriProcessorError, CultureInfo.InvariantCulture), new object[1] { scheme }));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684680753u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "Exception loading OutputUriProcessor class " + ex2);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InputUriOrOutputUriProcessorValue, CultureInfo.InvariantCulture), new object[2] { value, scheme }), ex2);
		}
	}

	public void Initialize(Uri uri)
	{
		Util.EnsureNotNull("uri", uri);
		LoadINamingContainerClass(uri);
		customNamingContainer.Initialize(uri);
	}

	public Uri GetAccessUri(ILobSystem lobSystem)
	{
		return customNamingContainer.GetAccessUri(lobSystem);
	}

	public Uri GetDisplayUri(ILobSystem lobSystem)
	{
		return customNamingContainer.GetDisplayUri(lobSystem);
	}

	public Uri GetAccessUri(ILobSystemInstance lobSystemInstance)
	{
		return customNamingContainer.GetAccessUri(lobSystemInstance);
	}

	public Uri GetDisplayUri(ILobSystemInstance lobSystemInstance)
	{
		return customNamingContainer.GetDisplayUri(lobSystemInstance);
	}

	public Uri GetAccessUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		return customNamingContainer.GetAccessUri(entity, lobSystemInstance);
	}

	public Uri GetDisplayUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		return customNamingContainer.GetDisplayUri(entity, lobSystemInstance);
	}

	public Uri GetAccessUri(IEntityInstance entityInstance)
	{
		return customNamingContainer.GetAccessUri(entityInstance);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri)
	{
		return customNamingContainer.GetDisplayUri(entityInstance, computedDisplayUri);
	}

	public Uri GetAccessUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return customNamingContainer.GetAccessUri(entityInstance, parentEntityInstance);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return customNamingContainer.GetDisplayUri(entityInstance, parentEntityInstance);
	}
}
