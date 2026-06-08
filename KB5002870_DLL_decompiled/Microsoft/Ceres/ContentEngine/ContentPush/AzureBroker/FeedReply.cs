using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal sealed class FeedReply : IReply, IAzureRequest
{
	private const string X_ThrottledBackoff = "X-Throttled-BackOff-Seconds";

	private readonly string farm;

	private readonly AzureFeedingItem item;

	public ResultState State
	{
		get
		{
			switch (item.Status.Status)
			{
			case AzureFeedingStatus.StatusType.OK:
				return (ResultState)0;
			case AzureFeedingStatus.StatusType.Failure:
				switch (item.Status.FailureType)
				{
				case AzureFeedingStatus.FailureTypeEnum.Transient:
					return (ResultState)2;
				case AzureFeedingStatus.FailureTypeEnum.Permanent:
					return (ResultState)3;
				}
				break;
			case AzureFeedingStatus.StatusType.Renew:
				return (ResultState)1;
			case AzureFeedingStatus.StatusType.Throttled:
				return (ResultState)4;
			case AzureFeedingStatus.StatusType.Unsupported:
				return (ResultState)5;
			}
			ULS.SendTraceTag(18985669u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "OfficeGraphApi: AzureFeedingStatus: Type:{0}, Failtype:{1}", new object[2]
			{
				item.Status.Status,
				item.Status.FailureType
			});
			throw new InvalidOperationException("Control should not get here");
		}
	}

	public IEnumerable<Tuple<string, string>> ExtraHeaders
	{
		get
		{
			if (!(item.Status.ThrottleBackoff != default(TimeSpan)))
			{
				return Enumerable.Empty<Tuple<string, string>>();
			}
			List<Tuple<string, string>> list = new List<Tuple<string, string>>();
			list.Add(new Tuple<string, string>("X-Throttled-BackOff-Seconds", item.Status.ThrottleBackoff.TotalSeconds.ToString()));
			return list;
		}
	}

	public string ContentType => "application/json";

	public bool HasBinaryContent => false;

	public string RelativeUri => item.CallbackHref;

	public string RequestMethod => "PATCH";

	internal FeedReply(string farm, AzureFeedingItem item)
	{
		this.farm = farm;
		this.item = item;
	}

	public string GetStringContent()
	{
		return item.Status.ToJson();
	}

	public byte[] GetBinaryContent()
	{
		throw new NotSupportedException();
	}

	public bool FinalizeForReply()
	{
		if (item.Status == null)
		{
			ULS.SendTraceTag(7423173u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker {0}: Trying to send status update about {1}, but is missing the status.", new object[2] { farm, item.DocumentId });
			return false;
		}
		return true;
	}
}
