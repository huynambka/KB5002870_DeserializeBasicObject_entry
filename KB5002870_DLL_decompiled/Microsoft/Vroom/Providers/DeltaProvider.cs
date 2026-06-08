using System;
using System.Linq;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Wrappers;
using Newtonsoft.Json;

namespace Microsoft.Vroom.Providers;

[ServiceImplementation(typeof(IDeltaProvider))]
internal class DeltaProvider : IDeltaProvider
{
	private class FakeEarliestSyncToken
	{
		[JsonProperty(PropertyName = "n")]
		public string NormalToken { get; set; }

		[JsonProperty(PropertyName = "t")]
		public string TombstoneToken { get; set; }

		public static FakeEarliestSyncToken Deserialize(string token)
		{
			return JsonConvert.DeserializeObject<FakeEarliestSyncToken>(token);
		}

		public static string Serialize(FakeEarliestSyncToken token)
		{
			return JsonConvert.SerializeObject((object)token);
		}
	}

	private const string FakeEarliestModePrefix = "E";

	private readonly IFeatureHelper featureHelper;

	private readonly IDeltaHelper deltaHelper;

	private readonly ISelma selma;

	private readonly ITracer tracer;

	private readonly IOwinRequest request;

	public DeltaProvider(ISelma selma, IFeatureHelper featureHelper, IDeltaHelper deltaHelper, ITracer tracer, IOwinRequest request)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)deltaHelper, "deltaHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		ObjectExtensions.ThrowIfArgumentNull((object)request, "request");
		this.featureHelper = featureHelper;
		this.selma = selma;
		this.deltaHelper = deltaHelper;
		this.tracer = tracer;
		this.request = request;
	}

	public SkySyncResult ExecuteSync(ISPList list, string token, int maxItemCount)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		bool flag = request.WasPreferenceSpecified("deltatraversepermissiongaps");
		if (flag && !request.WasPreferenceSpecified("deltashowremovedasdeleted"))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Must also prefer deltashowremovedasdeleted when preferring deltatraversepermissiongaps")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36771860u));
		}
		FakeEarliestSyncToken fakeEarliestSyncToken = null;
		if (!string.IsNullOrEmpty(token))
		{
			if (token.Equals("latest", StringComparison.OrdinalIgnoreCase))
			{
				SkySyncResult skySyncResult = new SkySyncResult();
				skySyncResult.HasMoreResults = false;
				skySyncResult.Records = Enumerable.Empty<SyncRecordBase>();
				skySyncResult.Status = SkySyncStatus.Success;
				skySyncResult.Token = GetCurrentSyncToken(list, flag);
				return skySyncResult;
			}
			if (token.Equals("earliest", StringComparison.OrdinalIgnoreCase))
			{
				fakeEarliestSyncToken = new FakeEarliestSyncToken();
				token = null;
			}
			else
			{
				if (!token.Contains(";"))
				{
					token = SPHttpUtility.Base64UrlDecode(token);
				}
				else
				{
					tracer.Report("Received a token that was not base64 encoded").ID(TaggingUtilities.ReserveTag(36771861u));
				}
				if (token.StartsWith("E{"))
				{
					fakeEarliestSyncToken = FakeEarliestSyncToken.Deserialize(token.Substring("E".Length));
					token = fakeEarliestSyncToken.TombstoneToken ?? fakeEarliestSyncToken.NormalToken;
				}
			}
		}
		SkySyncResult skySyncResult2 = deltaHelper.ExecuteSync(list, token, maxItemCount, flag);
		if (skySyncResult2.Status == SkySyncStatus.Success)
		{
			if (fakeEarliestSyncToken != null)
			{
				FakeEarliestSyncToken fakeEarliestSyncToken2 = null;
				if (fakeEarliestSyncToken.TombstoneToken != null)
				{
					if (skySyncResult2.HasMoreResults)
					{
						FakeEarliestSyncToken fakeEarliestSyncToken3 = new FakeEarliestSyncToken();
						fakeEarliestSyncToken3.NormalToken = fakeEarliestSyncToken.NormalToken;
						fakeEarliestSyncToken3.TombstoneToken = skySyncResult2.Token;
						fakeEarliestSyncToken2 = fakeEarliestSyncToken3;
					}
					else
					{
						skySyncResult2.Token = fakeEarliestSyncToken.NormalToken;
					}
				}
				else
				{
					FakeEarliestSyncToken fakeEarliestSyncToken4 = new FakeEarliestSyncToken();
					fakeEarliestSyncToken4.NormalToken = skySyncResult2.Token;
					fakeEarliestSyncToken2 = fakeEarliestSyncToken4;
					if (!skySyncResult2.HasMoreResults)
					{
						fakeEarliestSyncToken2.TombstoneToken = deltaHelper.GetTombstoneToken(list, maxItemCount, flag);
					}
				}
				if (fakeEarliestSyncToken2 != null)
				{
					skySyncResult2.HasMoreResults = true;
					skySyncResult2.Token = "E" + FakeEarliestSyncToken.Serialize(fakeEarliestSyncToken2);
				}
			}
			skySyncResult2.Token = SPHttpUtility.Base64UrlEncode(skySyncResult2.Token);
		}
		return skySyncResult2;
	}

	private string GetCurrentSyncToken(ISPList list, bool permissionMode = false)
	{
		string currentToken = deltaHelper.GetCurrentToken(list, permissionMode);
		return SPHttpUtility.Base64UrlEncode(currentToken);
	}
}
