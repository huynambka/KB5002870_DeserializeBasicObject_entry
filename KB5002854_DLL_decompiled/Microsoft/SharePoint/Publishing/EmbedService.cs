using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "EmbedService", ServerTypeId = "{761DF48C-5556-4E5A-BACA-85DF30A007C8}", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class EmbedService
{
	private const int VERSION1 = 1;

	private static readonly Guid improveICEKillSwitch = new Guid("22F78968-4C5B-4010-A3EE-2885F5F8CA59");

	[ClientCallableMethod(IsBeta = true)]
	public EmbedService()
	{
	}

	[ClientCallableMethod(Name = "EmbedData", IsBeta = true, OperationType = OperationType.Read)]
	public EmbedDataV1 EmbedData(string url, int version)
	{
		SPUserEngagement.WriteLog("EmbedService", (Dictionary<string, object>)null);
		if (version == 1)
		{
			SPEmbedService sPEmbedService = new SPEmbedService();
			SPEmbedData embedableCodeInternal = sPEmbedService.GetEmbedableCodeInternal(url);
			EmbedDataV1 embedDataV = new EmbedDataV1();
			embedDataV.Url = url;
			embedDataV.Type = embedableCodeInternal.Type;
			embedDataV.Html = embedableCodeInternal.Html;
			embedDataV.AllowHttpsEmbed = embedableCodeInternal.AllowHttpsEmbed;
			embedDataV.ResponseCode = (int)embedableCodeInternal.ResponseCode;
			embedDataV.EmbedServiceResponseCode = (int)embedableCodeInternal.EmbedServiceResponseCode;
			embedDataV.ErrorMessage = embedableCodeInternal.ErrorMessage;
			embedDataV.Title = embedableCodeInternal.EmbedMetadata.Title;
			embedDataV.Description = embedableCodeInternal.EmbedMetadata.Description;
			embedDataV.ThumbnailUrl = embedableCodeInternal.EmbedMetadata.Thumbnail;
			embedDataV.PublisherName = embedableCodeInternal.EmbedMetadata.PublisherName;
			embedDataV.CreatorName = embedableCodeInternal.EmbedMetadata.CreatorName;
			embedDataV.DatePublishedAt = embedableCodeInternal.EmbedMetadata.DatePublishedAt;
			embedDataV.VideoId = embedableCodeInternal.EmbedMetadata.VideoId;
			if (!SPKillSwitch.IsActivated(improveICEKillSwitch, "08/30/2017", "SOX_EmbedService_ImproveICEKillSwitch"))
			{
				embedDataV.SiteId = embedableCodeInternal.EmbedMetadata.SiteId;
				embedDataV.WebId = embedableCodeInternal.EmbedMetadata.WebId;
				embedDataV.ListId = embedableCodeInternal.EmbedMetadata.ListId;
				embedDataV.UniqueId = embedableCodeInternal.EmbedMetadata.UniqueId;
			}
			return embedDataV;
		}
		throw new NotImplementedException();
	}
}
