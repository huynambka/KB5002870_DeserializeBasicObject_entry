using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class DocumentStream
{
	private static Guid AppendSyncAgentToPreAuthUrl = new Guid("df9de134-d81a-412c-b0f9-b85809e51c32");

	public string Name { get; private set; }

	public string MimeType { get; private set; }

	public string PreAuthURL { get; set; }

	public long Size { get; private set; }

	public Guid FragmentId { get; private set; }

	public byte[] XorHash { get; private set; }

	public byte[] WriteValidationToken { get; private set; }

	public StreamSegment SourceSegment { get; private set; }

	public bool Decrypted { get; private set; }

	public byte[] ExpectedFinalDataHash { get; set; }

	public DocumentStream(string name, string mimeType, string preAuthUrl, long size, byte[] xorHash, byte[] writeValidationToken)
		: this(name, mimeType, preAuthUrl, size, Guid.Empty, xorHash, writeValidationToken, null)
	{
	}

	public DocumentStream(string name, string mimeType, long size, Guid fragmentId, byte[] expectedFinalDataHash = null)
		: this(name, mimeType, null, size, fragmentId, null, null, expectedFinalDataHash)
	{
	}

	private DocumentStream(string name, string mimeType, string preAuthUrl, long size, Guid fragmentId, byte[] xorHash, byte[] writeValidationToken, byte[] expectedFinalDataHash)
	{
		Name = name;
		MimeType = mimeType;
		PreAuthURL = preAuthUrl;
		FragmentId = fragmentId;
		Size = size;
		XorHash = xorHash;
		WriteValidationToken = writeValidationToken;
		ExpectedFinalDataHash = expectedFinalDataHash;
	}

	public DocumentStream(string name, StreamSegment segment)
	{
		Name = name;
		SourceSegment = segment;
	}

	public static DocumentStream FromBITS(string streamName, SPFileBITSStreamInfo bitsStreamInfo)
	{
		string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(bitsStreamInfo.Name));
		string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension(extension);
		DocumentStream documentStream = new DocumentStream(streamName, mimeTypeFromExtension, null, bitsStreamInfo.OriginalLength, bitsStreamInfo.XorHash, bitsStreamInfo.XorHash);
		documentStream.FragmentId = bitsStreamInfo.BITSSessionID;
		documentStream.Decrypted = bitsStreamInfo.Decrypted;
		return documentStream;
	}

	internal static DocumentStream FromListItem(SPListItem item)
	{
		string text = (string)item["File_x0020_Type"];
		string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension("." + text);
		string text2 = (string)item["File_x0020_Size"];
		byte[] xorHash = item.XorHash;
		byte[] writeValidationToken = item.WriteValidationToken;
		string baseUrlPath = SPUtility.DetermineLayoutsUrl(item.ParentList.ParentWeb, null, includeLCID: false, doNotInitWeb: true);
		List<string> list = new List<string>();
		list.Add("UniqueId");
		List<string> list2 = list;
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("UniqueId", item.UniqueId.ToString("B"));
		NameValueCollection nameValueCollection2 = nameValueCollection;
		if (!SPKillSwitch.IsActivated(AppendSyncAgentToPreAuthUrl, "9/8/2016", "ContextStore_SkySyncThrottling"))
		{
			list2.Add("UserAgent");
			nameValueCollection2.Add("UserAgent", "SkySync");
		}
		string preAuthUrl = SPUtilityInternal.AppendQueryParametersToUrl(SPUrlUtility.CombineUrl(baseUrlPath, "download.aspx"), list2, nameValueCollection2);
		long result = 0L;
		if (!long.TryParse(text2, out result))
		{
			ULS.SendTraceTag(3762113u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "DocumentStream.FromListItem: FileSize was not a valid string ('{0}'); item ID: {1}", text2, item.UniqueId);
			throw new SyncUnableToProcessQueryResultsException(3024, "Could not parse document size");
		}
		return new DocumentStream("Binary", mimeTypeFromExtension, preAuthUrl, result, xorHash, writeValidationToken);
	}

	internal bool StreamEqualTo(SPFileBITSStreamInfo lastBITSCommitStreamInfo)
	{
		if (lastBITSCommitStreamInfo.OriginalLength == Size && lastBITSCommitStreamInfo.XorHash != null && XorHash != null && lastBITSCommitStreamInfo.XorHash.SequenceEqual(XorHash))
		{
			return true;
		}
		return false;
	}

	internal static bool StreamEquals(DocumentStream first, DocumentStream second)
	{
		if (first == null && second == null)
		{
			return true;
		}
		if (first != null && second != null && first.Size == second.Size)
		{
			if (first.XorHash == null && second.XorHash == null)
			{
				return true;
			}
			if (first.XorHash != null && second.XorHash != null && first.XorHash.Length == second.XorHash.Length)
			{
				return first.XorHash.SequenceEqual(second.XorHash);
			}
		}
		return false;
	}
}
