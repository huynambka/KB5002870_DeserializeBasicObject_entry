using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.CoreServices.Utils.Azure;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal class MigrationDocument : IReply, IAzureRequest
{
	private const string IndexingApiVersion = "v1.0";

	private static readonly Guid MigrateOfficeGraphPropertiesKillSwitch = new Guid("2472edf7-a2d3-4feb-a944-cee08ebaecb1");

	internal AzureFeedingItem AzureFeedingItem { get; private set; }

	public ResultState State => (ResultState)0;

	public string RelativeUri => string.Format("{0}/{1}/index/{2}/{3}/{4}/{5}", "v1.0", AzureFeedingItem.TenantId, AzureFeedingItem.Origin, AzureFeedingItem.IndexType, AzureFeedingItem.IndexName, AzureFeedingItem.ClientId);

	public string RequestMethod => AzureFeedingItem.Type switch
	{
		AzureFeedingItem.OperationType.Insert => "PUT", 
		AzureFeedingItem.OperationType.Update => "PATCH", 
		AzureFeedingItem.OperationType.Delete => "DELETE", 
		_ => throw new ArgumentException($"Unknown OperationType {AzureFeedingItem.Type}"), 
	};

	public string ContentType => "application/json";

	public bool HasBinaryContent => false;

	public IEnumerable<Tuple<string, string>> ExtraHeaders
	{
		get
		{
			if (KillSwitch.IsActivated(MigrateOfficeGraphPropertiesKillSwitch, "2017-07-26", "FAST_TenantMove_MigrateOfficeGraphProperties"))
			{
				return Enumerable.Empty<Tuple<string, string>>();
			}
			return new Tuple<string, string>[5]
			{
				new Tuple<string, string>("X-Site-Collection-Id", AzureFeedingItem.SiteCollectionId),
				new Tuple<string, string>("X-Web-Id", AzureFeedingItem.WebId),
				new Tuple<string, string>("X-List-Id", AzureFeedingItem.ListId),
				new Tuple<string, string>("X-Unique-Id", AzureFeedingItem.UniqueId),
				new Tuple<string, string>("X-Group", AzureFeedingItem.GroupId)
			};
		}
	}

	internal MigrationDocument(AzureFeedingItem azureFeedingItem)
	{
		AzureFeedingItem = azureFeedingItem;
	}

	public bool FinalizeForReply()
	{
		return true;
	}

	public string GetStringContent()
	{
		return AzureFeedingItem.Content;
	}

	public byte[] GetBinaryContent()
	{
		return null;
	}
}
