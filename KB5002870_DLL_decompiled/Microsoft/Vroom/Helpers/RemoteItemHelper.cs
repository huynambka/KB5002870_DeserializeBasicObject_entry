using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

internal static class RemoteItemHelper
{
	private const string CorrelationIdHeader = "X-CorrelationId";

	private const string AcceptEncodingHeader = "Accept-Encoding";

	private const string OfficeVersionHeader = "X-Office-Version";

	private const string JsonContentType = "application/json; charset=utf-8";

	private const string OfficePlatformHeader = "X-Office-Platform";

	private const string OfficeApplicationHeader = "X-Office-Application";

	private const string ServerToServerId = "ServerToServerId";

	private const string ServiceEndpoint = ":572/ocss";

	private const string Version = "v2";

	private const string MruResource = "recent/docs?cap=ClassicMru&rs=en-US";

	private const int InitialRetryIntervalInSeconds = 2;

	private static string BuildVersion = (((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null) ? SPFarm.Local.BuildVersion.ToString() : string.Empty);

	private static string ServiceUrl;

	private static readonly string SPOMruServiceCertThumbprintSettingKey = "SPOMruServiceCertThumbprint";

	internal static X509Certificate2 MruCert;

	private static object m_Lock = new object();

	internal static List<Item> GetMruItems(ODataQueryOptions<Drive> queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)queryOptions, "queryOptions");
		JObject val = JObject.Parse(GetDocumentsJson());
		if (val == null || val["documents"] == null || val["documents"][(object)"items"] == null)
		{
			ITracer val2 = Selma.Get<ITracer>();
			val2.Report($"Got no items back for the specified user.").ID(TaggingUtilities.ReserveTag(36320861u));
			return null;
		}
		return ParseJsonItems(((object)val["documents"][(object)"items"]).ToString(), ODataQueryOptionsExtensions.IsPropertySelected((ODataQueryOptions)(object)queryOptions, "sharepointIds", true));
	}

	internal static string GetDocumentsJson()
	{
		InitializeMruCert();
		IdentityHelper identityHelper = new IdentityHelper();
		ServerToServerIdentity serverToServerIdentity = identityHelper.GetServerToServerIdentity();
		HttpWebRequest httpWebRequest = WebRequest.Create(GetMruServiceUrl()) as HttpWebRequest;
		SetRequestHeaders(httpWebRequest, serverToServerIdentity);
		string text = null;
		try
		{
			using HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
			using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			ITracer val = Selma.Get<ITracer>();
			val.Error($"Exception calling MRU++ : {ex.ToString()}").ID(TaggingUtilities.ReserveTag(36282380u));
			throw;
		}
	}

	internal static List<Item> ParseJsonItems(string json, bool isSharePointIdsRequested)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		List<Item> list = new List<Item>();
		MRUItemCollection mRUItemCollection = JsonConvert.DeserializeObject<MRUItemCollection>(json);
		foreach (MruItem item2 in mRUItemCollection)
		{
			RemoteItemFacet val = new RemoteItemFacet();
			((Facet)val).Name = ((!string.IsNullOrEmpty(item2.Extension)) ? (item2.Title + "." + item2.Extension) : item2.Title);
			val.Size = item2.File_size;
			val.WebDavUrl = item2.Url;
			val.LastModifiedDateTime = item2.Time_Stamp;
			val.Id = item2.Mru_id;
			val.File = (string.IsNullOrEmpty(item2.Extension) ? ((FileFacet)null) : new FileFacet());
			object package;
			if (!string.IsNullOrEmpty(item2.Extension) || string.IsNullOrEmpty(item2.App) || !item2.App.Equals("oneNote", StringComparison.OrdinalIgnoreCase))
			{
				package = null;
			}
			else
			{
				PackageFacet val2 = new PackageFacet();
				val2.Type = "oneNote";
				package = val2;
			}
			val.Package = (PackageFacet)package;
			RemoteItemFacet val3 = val;
			Dictionary<string, string> meta_Data = item2.Meta_Data;
			if (meta_Data != null)
			{
				if (meta_Data.TryGetValue("@MRU.ItemId", out var value))
				{
					val3.Id = value;
				}
				DateTimeOffset result = DateTimeOffset.MinValue;
				if (meta_Data.TryGetValue("@MRU.CreatedDate", out value) && DateTimeOffset.TryParse(value, out result))
				{
					val3.CreatedDateTime = result.UtcDateTime;
				}
				IdentitySet val4 = new IdentitySet();
				val4.User = new Identity();
				val3.CreatedBy = val4;
				if (meta_Data.TryGetValue("@MRU.CreatedByUserName", out value))
				{
					val3.CreatedBy.User.DisplayName = value;
				}
				if (meta_Data.TryGetValue("@MRU.CreatedByUserEmail", out value))
				{
					val3.CreatedBy.User.Email = value;
				}
				val3.ParentReference = new ItemReference();
				if (meta_Data.TryGetValue("@MRU.DriveId", out value))
				{
					val3.ParentReference.DriveId = value;
				}
				if (isSharePointIdsRequested)
				{
					SharepointIdFacet sharepointIdFacet = new SharepointIdFacet();
					if (meta_Data.TryGetValue("@MRU.SPListId", out value))
					{
						sharepointIdFacet.ListId = value;
					}
					if (meta_Data.TryGetValue("@MRU.SPListItemUniqueId", out value))
					{
						sharepointIdFacet.ListItemUniqueId = value;
					}
					if (meta_Data.TryGetValue("@MRU.SPSiteId", out value))
					{
						sharepointIdFacet.SiteId = value;
					}
					if (meta_Data.TryGetValue("@MRU.SPSiteUrl", out value))
					{
						sharepointIdFacet.SiteUrl = value;
					}
					if (meta_Data.TryGetValue("@MRU.SPWebId", out value))
					{
						sharepointIdFacet.WebId = value;
					}
					((VroomObject)val3).DynamicProperties["sharepointIds"] = sharepointIdFacet;
				}
			}
			Item val5 = new Item();
			val5.RemoteItem = val3;
			val5.Id = val3.Id;
			Item item = val5;
			list.Add(item);
		}
		return list;
	}

	private static void SetRequestHeaders(HttpWebRequest request, ServerToServerIdentity identity)
	{
		request.ContentType = "application/json; charset=utf-8";
		request.Timeout = 30000;
		request.Credentials = CredentialCache.DefaultNetworkCredentials;
		SPServiceContext val = SPServiceContext.CachedContext ?? SPServiceContext.Current;
		request.Headers.Add("X-CorrelationId", val.CorrelationId.ToString());
		request.UserAgent = BuildVersion;
		request.Headers.Add("Accept-Encoding", "gzip, deflate");
		request.Headers.Add("X-Office-Version", BuildVersion);
		request.Headers.Add("X-Office-Platform", "S2S");
		request.Headers.Add("X-Office-Application", "114");
		request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		request.ClientCertificates.Add(MruCert);
		request.Headers.Add("ServerToServerId", JsonConvert.SerializeObject((object)identity));
	}

	private static string GetMruServiceUrl()
	{
		if (ServiceUrl == null)
		{
			ServiceUrl = SPUrlUtility.CombineUrl(new string[3]
			{
				SPEnvironment.MRUEndpointHost + ":572/ocss",
				"v2",
				"recent/docs?cap=ClassicMru&rs=en-US"
			});
			ITracer val = Selma.Get<ITracer>();
			val.Report($"Got MRU service Url:{ServiceUrl}.").ID(TaggingUtilities.ReserveTag(36282381u));
		}
		return ServiceUrl;
	}

	private static void InitializeMruCert()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (MruCert != null && !(MruCert.NotAfter < DateTime.Now))
		{
			return;
		}
		lock (m_Lock)
		{
			ITracer val = Selma.Get<ITracer>();
			if (MruCert == null || MruCert.NotAfter < DateTime.Now)
			{
				string certificateThumbPrint = CertificateHelper.GetCertificateThumbPrint(SPOMruServiceCertThumbprintSettingKey, val);
				MruCert = CertificateHelper.GetCertificate(certificateThumbPrint, val);
			}
			if (MruCert == null)
			{
				val.Error("MRUCert is null").ID(TaggingUtilities.ReserveTag(36282382u));
				throw new GeneralVroomException((ErrorType)1, (string)null);
			}
		}
	}
}
