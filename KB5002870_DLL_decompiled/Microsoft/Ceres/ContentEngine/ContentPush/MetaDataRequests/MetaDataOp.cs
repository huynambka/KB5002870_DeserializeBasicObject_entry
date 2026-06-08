using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.SearchCore.Services.IndexController;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MetaDataRequests;

internal sealed class MetaDataOp : IReply, IAzureRequest
{
	private readonly string farmLabel;

	private readonly string indexSystemName;

	private readonly string requestedContinuationToken;

	private readonly int documentChunkSize;

	private readonly string callbackUri;

	private readonly DateTime receivedTime;

	private readonly Guid? tenant;

	private DocumentMetaData result;

	private string failure;

	internal DateTime ReceivedTime => receivedTime;

	internal string IndexSystem => indexSystemName;

	internal string FarmLabel => farmLabel;

	internal string ContinuationToken => requestedContinuationToken;

	internal int DocumentChunkSize => documentChunkSize;

	internal Guid? Tenant => tenant;

	public ResultState State
	{
		get
		{
			if (result == null)
			{
				if (failure != null)
				{
					return (ResultState)2;
				}
				return (ResultState)1;
			}
			return (ResultState)0;
		}
	}

	public string RelativeUri => callbackUri;

	public string RequestMethod => "PATCH";

	public string ContentType
	{
		get
		{
			if (result == null)
			{
				return "application/json";
			}
			return "application/octet-stream";
		}
	}

	public bool HasBinaryContent => result != null;

	public IEnumerable<Tuple<string, string>> ExtraHeaders => Enumerable.Empty<Tuple<string, string>>();

	internal MetaDataOp(Operation op, string farm, DateTime currentTime)
	{
		farmLabel = farm;
		indexSystemName = null;
		requestedContinuationToken = DecodeContinuationToken(op.continuationToken);
		documentChunkSize = op.metaDataChunkSize;
		callbackUri = op.callbackHref;
		receivedTime = currentTime;
		tenant = (Guid.TryParse(op.tenant, out var value) ? new Guid?(value) : ((Guid?)null));
	}

	private static string DecodeContinuationToken(string jsonValue)
	{
		if (!(jsonValue == string.Empty))
		{
			return jsonValue;
		}
		return null;
	}

	internal void SetResult(DocumentMetaData metaData)
	{
		result = metaData;
	}

	public void SetFailure(string message)
	{
		failure = message;
	}

	public bool FinalizeForReply()
	{
		return true;
	}

	public string GetStringContent()
	{
		if (result != null)
		{
			throw new InvalidOperationException("A successful response has binary content");
		}
		if (failure != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("failure", failure);
			Dictionary<string, object> obj = dictionary;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(obj);
		}
		throw new InvalidOperationException("Content property attempted retrieved before any result was set.");
	}

	public byte[] GetBinaryContent()
	{
		if (result == null)
		{
			throw new InvalidOperationException("No binary content in a non-complete or non-successful response.");
		}
		using MemoryStream memoryStream = new MemoryStream(8 * result.Size + 256);
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write((byte)0);
		long[] identifiers = result.GetIdentifiers();
		binaryWriter.Write((long)identifiers.Length);
		long num = 0L;
		for (long num2 = identifiers.Length; num < num2; num++)
		{
			binaryWriter.Write(identifiers[num]);
		}
		binaryWriter.Write(result.ContinuationToken ?? string.Empty);
		memoryStream.Position = 0L;
		return memoryStream.ToArray();
	}

	public override string ToString()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "MetaDataRequest(farm={0}, indexSystem={1}, chunkSize={2}, contToken={3}, replyTo={4}, state={5}, tenant={6}", farmLabel, indexSystemName, documentChunkSize, requestedContinuationToken, callbackUri, State, tenant.HasValue ? tenant.Value.ToString() : "null");
	}
}
