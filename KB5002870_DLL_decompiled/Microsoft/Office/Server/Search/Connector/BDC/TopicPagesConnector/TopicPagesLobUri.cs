using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class TopicPagesLobUri : LobUri
{
	private const string MODELPATH = "Config\\SearchConnectors\\TopicPages\\Model.xml";

	internal static string PROTOCOLSCHEME = "topicpages";

	internal static string PROTOCOLSCHEMESECURE = "topicpagess";

	private IEntity entity;

	private Identity identity;

	private ILobSystem lobSystem;

	private ILobSystemInstance lobSystemInstance;

	private static IMetadataCatalog catalog;

	private static object syncRoot = new object();

	private Uri sourceUri;

	public override IEntity Entity => entity;

	public override Identity Identity => identity;

	public override ILobSystem LobSystem => lobSystem;

	public override ILobSystemInstance LobSystemInstance => lobSystemInstance;

	public override IMetadataCatalog Catalog
	{
		get
		{
			EnsureCatalog();
			return catalog;
		}
	}

	public override Guid PartitionId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override Uri SourceUri
	{
		get
		{
			return sourceUri;
		}
		set
		{
			sourceUri = value;
		}
	}

	public TopicPagesLobUri()
		: base("topicpages")
	{
		lobSystem = Catalog.GetLobSystem("TaxonomyCrawler");
	}

	public override void Initialize(IConnectionContext context)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		Uri path = context.Path;
		string text = context.Path.ToString();
		lobSystemInstance = ((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystem.GetLobSystemInstances())[0].Value;
		try
		{
			switch (ConnectorUrlMapper.ParseUrl(path.ToString()))
			{
			case ConnectorUrlMapper.EntityType.TaxonomyRootWeb:
				identity = new Identity((object)text);
				entity = Catalog.GetEntity("TopicPagesConnector", "TaxonomyRootWeb");
				break;
			case ConnectorUrlMapper.EntityType.TaxonomyWeb:
				identity = new Identity((object)text);
				entity = Catalog.GetEntity("TopicPagesConnector", "TaxonomyWeb");
				break;
			default:
				entity = Catalog.GetEntity("TopicPagesConnector", "TaxonomyTerm");
				identity = new Identity((object)text);
				break;
			}
		}
		catch (ArgumentException)
		{
			entity = Catalog.GetEntity("TopicPagesConnector", "TaxonomyRootWeb");
		}
	}

	private static void EnsureCatalog()
	{
		lock (syncRoot)
		{
			if (catalog == null)
			{
				SecurityContext.RunAsProcess(delegate
				{
					catalog = StructuredRepository.LoadCatalog("Config\\SearchConnectors\\TopicPages\\Model.xml");
				});
			}
		}
	}
}
