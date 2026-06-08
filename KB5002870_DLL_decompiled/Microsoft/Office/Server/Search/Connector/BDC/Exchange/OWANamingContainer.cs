using System;
using System.Globalization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class OWANamingContainer : INamingContainer
{
	private const string EXCH14 = "exchange";

	private INamingContainer exchangeNamingContainer;

	public Guid PropertySet => exchangeNamingContainer.PropertySet;

	public Guid PartitionId => exchangeNamingContainer.PartitionId;

	public void Initialize(Uri uri)
	{
		ExchangeNamingContainer exchangeNamingContainer = new ExchangeNamingContainer();
		if ("exchange".Equals(uri.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			UriParser uriParser = new UriParser(uri);
			string text = uriParser.QueryStringParameters["s_p"];
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1701589297u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "The exchange url " + uri.OriginalString + " does not have a scheme query string parameter");
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IncorrectStartAddress, CultureInfo.InvariantCulture));
			}
			uriParser.Scheme = text;
			uriParser.QueryStringParameters.Remove("s_p");
			exchangeNamingContainer.SourceUri = uriParser.ToUri(encodeCase: true, encodeQueryStringParameters: true);
		}
		else
		{
			exchangeNamingContainer.SourceUri = uri;
		}
		this.exchangeNamingContainer = exchangeNamingContainer;
	}

	public Uri GetAccessUri(ILobSystem lobSystem)
	{
		return exchangeNamingContainer.GetAccessUri(lobSystem);
	}

	public Uri GetDisplayUri(ILobSystem lobSystem)
	{
		return exchangeNamingContainer.GetDisplayUri(lobSystem);
	}

	public Uri GetAccessUri(ILobSystemInstance lobSystemInstance)
	{
		return exchangeNamingContainer.GetAccessUri(lobSystemInstance);
	}

	public Uri GetDisplayUri(ILobSystemInstance lobSystemInstance)
	{
		return exchangeNamingContainer.GetDisplayUri(lobSystemInstance);
	}

	public Uri GetAccessUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		return exchangeNamingContainer.GetAccessUri(entity, lobSystemInstance);
	}

	public Uri GetDisplayUri(IEntity entity, ILobSystemInstance lobSystemInstance)
	{
		return exchangeNamingContainer.GetDisplayUri(entity, lobSystemInstance);
	}

	public Uri GetAccessUri(IEntityInstance entityInstance)
	{
		return exchangeNamingContainer.GetAccessUri(entityInstance);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, string computedDisplayUri)
	{
		return exchangeNamingContainer.GetDisplayUri(entityInstance, computedDisplayUri);
	}

	public Uri GetAccessUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return exchangeNamingContainer.GetAccessUri(entityInstance, parentEntityInstance);
	}

	public Uri GetDisplayUri(IEntityInstance entityInstance, IEntityInstance parentEntityInstance)
	{
		return exchangeNamingContainer.GetDisplayUri(entityInstance, parentEntityInstance);
	}
}
