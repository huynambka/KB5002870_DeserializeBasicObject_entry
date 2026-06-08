using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Results.ProviderResults;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class StreamProvider : StreamProviderBase<ResourceHandle>
{
	private const string ContentEndpoint = "/content";

	private const string StreamContentEndpoint = "/streamContent";

	private readonly IAlternateStreamHelper alternateStreamHelper;

	private readonly IStringSerializer<DriveKey> driveKeySerializer;

	private readonly IFeatureHelper featureHelper;

	private readonly IStringSerializer<ItemKey, DriveKey> itemKeySerializer;

	private readonly ITracer tracer;

	public StreamProvider(IAlternateStreamHelper alternateStreamHelper, IStringSerializer<DriveKey> driveKeySerializer, IStringSerializer<ItemKey, DriveKey> itemKeySerializer, ITracer tracer, IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)alternateStreamHelper, "alternateStreamHelper");
		ObjectExtensions.ThrowIfArgumentNull((object)driveKeySerializer, "driveKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)itemKeySerializer, "itemKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.alternateStreamHelper = alternateStreamHelper;
		this.driveKeySerializer = driveKeySerializer;
		this.featureHelper = featureHelper;
		this.itemKeySerializer = itemKeySerializer;
		this.tracer = tracer;
	}

	protected override Task DeleteStreamAsync(string streamName, ResourceHandle resourceHandle, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions precnditions)
	{
		throw new NotImplementedException();
	}

	protected override async Task<StreamFacet> GetStreamAsync(string streamName, ResourceHandle resourceHandle, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions preconditions)
	{
		StreamFacet streamFacet = (await ((StreamProviderBase<ResourceHandle>)this).GetStreamsAsync(resourceHandle, oDataQueryOptions, preconditions)).FirstOrDefault((StreamFacet facet) => streamName.Equals(facet.StreamName, StringComparison.OrdinalIgnoreCase));
		if (streamFacet == null)
		{
			throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36000604u));
		}
		return streamFacet;
	}

	protected override Task<ContentResult> GetStreamContentAsync(string streamName, ResourceHandle resourceHandle, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions preconditions, string ifNotExistReturn)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		ISPFile file = resourceHandle.GetFile();
		preconditions.Validate((IAmPreconditioned)file);
		bool requestedStreamDoesNotExist;
		Stream alternateStream = alternateStreamHelper.GetAlternateStream(file, streamName, out requestedStreamDoesNotExist, null, ifNotExistReturn);
		string leftPart = ((ODataQueryOptions)oDataQueryOptions).Request.RequestUri.GetLeftPart(UriPartial.Path);
		ContentResult val;
		if (leftPart.EndsWith("/streamContent"))
		{
			val = new ContentResult(alternateStream, (StreamRange)null);
		}
		else
		{
			if (!leftPart.EndsWith("/content"))
			{
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, string.Format("URI did not end in either {0} or {1}", "/content", "/streamContent")), TaggingUtilities.ReserveTag(36000605u));
			}
			string streamUrl = GetStreamUrl(resourceHandle, new ItemKey(file.UniqueId), streamName, "/streamContent");
			val = new ContentResult(new Uri(streamUrl));
		}
		val.CTag = ((IHaveCTag)file).CTag;
		val.ETag = ((IHaveETag)file).ETag;
		if (requestedStreamDoesNotExist)
		{
			((OperationResult<ContentResult>)(object)val).ApplyPreferences(new string[1] { "IfNotExistReturn" });
		}
		return Task.FromResult<ContentResult>(val);
	}

	protected override Task<IEnumerable<StreamFacet>> GetStreamsAsync(ResourceHandle resourceHandle, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions preconditions)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		ISPFile file = resourceHandle.GetFile();
		preconditions.Validate((IAmPreconditioned)file);
		List<Tuple<Guid, uint>> list = new List<Tuple<Guid, uint>>();
		list.Add(new Tuple<Guid, uint>(Guid.Empty, 0u));
		List<Tuple<Guid, uint>> list2 = list;
		try
		{
			list2.AddRange(file.EnumerateStreams());
		}
		catch (Exception arg)
		{
			tracer.Error($"StreamProvider:: Error enumerating streams: {arg}").ID(TaggingUtilities.ReserveTag(36282563u));
		}
		List<StreamFacet> list3 = new List<StreamFacet>();
		foreach (Tuple<Guid, uint> item in list2)
		{
			string streamNameFromExtendedGuid = alternateStreamHelper.GetStreamNameFromExtendedGuid(item.Item1, item.Item2);
			string streamUrl = GetStreamUrl(resourceHandle, new ItemKey(file.UniqueId), streamNameFromExtendedGuid, "/content");
			StreamFacet val = new StreamFacet();
			val.StreamName = streamNameFromExtendedGuid;
			val.Url = streamUrl;
			list3.Add(val);
		}
		return Task.FromResult(list3.AsEnumerable());
	}

	protected override async Task<StreamFacet> PutStreamAsync(ResourceHandle resourceHandle, StreamFacet stream, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions preconditions)
	{
		return (await ((StreamProviderBase<ResourceHandle>)this).PutStreamsAsync(resourceHandle, (IEnumerable<StreamFacet>)(object)new StreamFacet[1] { stream }, oDataQueryOptions, preconditions)).FirstOrDefault();
	}

	protected override async Task<StreamFacet> PutStreamContentAsync(string streamName, ResourceHandle resourceHandle, AnnotatableStream stream, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions preconditions)
	{
		StreamFacet val = new StreamFacet();
		val.StreamName = streamName;
		val.Content = (Stream)(object)stream;
		StreamFacet streamFacet = val;
		return (await ((StreamProviderBase<ResourceHandle>)this).PutStreamsAsync(resourceHandle, (IEnumerable<StreamFacet>)(object)new StreamFacet[1] { streamFacet }, oDataQueryOptions, preconditions)).FirstOrDefault();
	}

	protected override Task<IEnumerable<StreamFacet>> PutStreamsAsync(ResourceHandle resourceHandle, IEnumerable<StreamFacet> streamFacets, ODataQueryOptions<StreamFacet> oDataQueryOptions, IPreconditions preconditions)
	{
		List<StreamFacet> list = streamFacets.ToList();
		List<Tuple<Guid, uint, Stream>> list2 = new List<Tuple<Guid, uint, Stream>>();
		foreach (StreamFacet item in list)
		{
			alternateStreamHelper.GetExtendedGuidFromStreamName(item.StreamName, out var streamGuid, out var streamIndex);
			list2.Add(new Tuple<Guid, uint, Stream>(streamGuid, streamIndex, item.Content));
		}
		ISPFile file = resourceHandle.GetFile();
		preconditions.Validate((IAmPreconditioned)file);
		alternateStreamHelper.SetAlternateStreams(list2, file);
		IEnumerable<StreamFacet> result = list.Select(delegate(StreamFacet s)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			StreamFacet val = new StreamFacet();
			val.StreamName = s.StreamName;
			val.Size = s.Content.Length;
			return val;
		});
		return Task.FromResult(result);
	}

	private string GetStreamUrl(ResourceHandle resourceHandle, ItemKey itemKey, string streamName, string endpoint)
	{
		if (featureHelper.IsKilled(VroomSPConstants.KillSwitches.UseSPResourcePathForUrls, "20180321", "UseSPResourcePathForUrls"))
		{
			return SPUrlUtility.CombineUrl(new string[9]
			{
				resourceHandle.GetWeb().Url,
				"/_api/v2.1/",
				"drives",
				driveKeySerializer.Serialize(resourceHandle.DriveKey),
				"items",
				itemKeySerializer.Serialize(itemKey, resourceHandle.DriveKey),
				"streams",
				streamName,
				endpoint
			});
		}
		return SPUrlUtility.CombineUrl(new string[9]
		{
			resourceHandle.GetWeb().Path.ToUri().AbsoluteUri,
			"/_api/v2.1/",
			"drives",
			driveKeySerializer.Serialize(resourceHandle.DriveKey),
			"items",
			itemKeySerializer.Serialize(itemKey, resourceHandle.DriveKey),
			"streams",
			streamName,
			endpoint
		});
	}
}
