using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal static class FileItemStreamHelper
{
	internal const int MaxStreamNameLength = 11;

	internal const int StreamSegmentStartingIndexInGuid = 12;

	internal const string DefaultDocVizStreamName = "0";

	internal const string ItemStreamNamePrefix = "content_preview_";

	internal const byte StreamGuidPrefix = byte.MaxValue;

	internal const string StreamScope_Preview = "/preview/";

	internal const string StreamScope_Content = "content";

	private const string MultipartRangesSeparatorTemplate = "\\r\\n--{0}\\r\\nContent-Type: {1}\\r\\nContent-Range: bytes {2}-{3}/{4}\\r\\n\\r\\n";

	private const string MultipartRangesEndLineTemplate = "\\r\\n--{0}--\\r\\n";

	private static readonly Guid AuditOverrideKillSwitch = new Guid("7BA3FF1B-C0A4-42D4-84AC-B89B93D5EC0B");

	private static readonly Guid StreamAccessHintsKillSwitch = new Guid("0A29C18D-F470-4028-AAE8-F35881FE6D18");

	internal static readonly Regex ItemStreamIdentifierPattern = new Regex("^((?<streamName>content)|(content)_(?<partition>preview)_(?<streamName>[A-Za-z0-9][A-Za-z0-9\\-]{0,10})\\.(?<segment>\\d{1,6})\\.(?<index>\\d{1,5}))$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	internal static void GetExtendedGuidFromStreamName(string fullName, out Guid streamGuid, out uint streamIndex)
	{
		streamGuid = Guid.Empty;
		streamIndex = 0u;
		Match match = ItemStreamIdentifierPattern.Match(fullName);
		if (match.Success)
		{
			string value = match.Groups["streamName"].Value;
			if (value.Equals("content", StringComparison.OrdinalIgnoreCase))
			{
				streamGuid = Guid.Empty;
				streamIndex = 0u;
				return;
			}
			int segment = int.Parse(match.Groups["segment"].Value);
			streamIndex = uint.Parse(match.Groups["index"].Value);
			if (TransformStringToGuid(value, segment, out streamGuid))
			{
				return;
			}
		}
		ULS.SendTraceTag(19171481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Parsing stream name failed unexpectedly [name={0}]", new object[1] { fullName });
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The stream name is not a valid stream name: {0}", new object[1] { fullName }), "fullName");
	}

	internal static string GetStreamNameFromExtendedGuid(Guid streamGuid, uint streamIndex)
	{
		string name = string.Empty;
		int segment = 0;
		if (TransformGuidToString(streamGuid, out name, out segment))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}.{2}.{3}", "content_preview_", name, segment, streamIndex);
		}
		ULS.SendTraceTag(19171482u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Encoding stream guid and index to name failed unexpectedly [{0}.{1}]", new object[2] { streamGuid, streamIndex });
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The stream guid is not a valid stream guid: {0}", new object[1] { streamGuid }), "StreamGuid");
	}

	internal static bool TransformStringToGuid(string name, int segment, out Guid guid)
	{
		guid = Guid.Empty;
		if (name.Equals("0", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		byte[] array = guid.ToByteArray();
		byte[] bytes = Encoding.ASCII.GetBytes(name);
		if (bytes.Length > 11)
		{
			return false;
		}
		array[0] = byte.MaxValue;
		Buffer.BlockCopy(bytes, 0, array, 1, bytes.Length);
		byte[] bytes2 = BitConverter.GetBytes(segment);
		Buffer.BlockCopy(bytes2, 0, array, 12, bytes2.Length);
		guid = new Guid(array);
		return true;
	}

	internal static bool TransformGuidToString(Guid guid, out string name, out int segment)
	{
		byte[] array = guid.ToByteArray();
		byte[] array2 = new byte[11];
		name = string.Empty;
		segment = 0;
		if (guid == Guid.Empty)
		{
			name = "0";
			return true;
		}
		if (array[0] != byte.MaxValue)
		{
			return false;
		}
		Buffer.BlockCopy(array, 1, array2, 0, 11);
		string text = Encoding.ASCII.GetString(array2);
		char[] trimChars = new char[1];
		name = text.TrimEnd(trimChars);
		segment = BitConverter.ToInt32(array, 12);
		return true;
	}

	internal static Dictionary<string, ItemStream> EnumerateFileItemStreams(SPFile spFile, string streamCollectionUrl, SPFileLevel? fileLevelOverride = null)
	{
		Dictionary<string, ItemStream> dictionary = new Dictionary<string, ItemStream>();
		string url = SPUrlUtility.CombineUrl(new string[3] { streamCollectionUrl, "content", "streamContent" });
		dictionary.Add("content", new ItemStream("content", Guid.Empty, 0u, url, spFile));
		IList<Tuple<Guid, uint>> list;
		try
		{
			list = ((!FeatureHelper.Instance.IsKilled(ItemVersionEntitySet.VersionsKillSwitch, "2017/04/27", "FileServiceV2Versions")) ? spFile.EnumerateStreams(fileLevelOverride, "/preview/") : spFile.EnumerateStreams((SPFileLevel?)null, "/preview/"));
		}
		catch (Exception)
		{
			list = new List<Tuple<Guid, uint>>();
		}
		foreach (Tuple<Guid, uint> item in list)
		{
			string streamNameFromExtendedGuid = GetStreamNameFromExtendedGuid(item.Item1, item.Item2);
			url = SPUrlUtility.CombineUrl(new string[3] { streamCollectionUrl, streamNameFromExtendedGuid, "streamContent" });
			dictionary[streamNameFromExtendedGuid] = new ItemStream(streamNameFromExtendedGuid, item.Item1, item.Item2, url, spFile);
		}
		return dictionary;
	}

	internal static void SetAlternateStream(Stream contentStream, Guid streamGuid, uint streamIndex, SPFile spFile, SPFileLevel level, string inETag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		SPFileSaveBinaryParameters val = new SPFileSaveBinaryParameters();
		val.CreateVersion = false;
		if (!string.IsNullOrEmpty(inETag))
		{
			val.ETagMatch = inETag;
		}
		SPMonitoredScope val2 = new SPMonitoredScope("ItemStream: Set Alternate Stream", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (!contentStream.CanSeek)
			{
				SPChunkedStream val3 = new SPChunkedStream((int)contentStream.Length);
				try
				{
					byte[] array = new byte[65536];
					int num = 0;
					while ((num = contentStream.Read(array, 0, array.Length)) > 0)
					{
						((Stream)(object)val3).Write(array, 0, num);
					}
					((Stream)(object)val3).Position = 0L;
					spFile.SetStream((SPFileLevel?)level, "/preview/", streamGuid, streamIndex, (Stream)(object)val3, val);
					return;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			spFile.SetStream((SPFileLevel?)level, "/preview/", streamGuid, streamIndex, contentStream, val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static ulong GetMaximumFileSizeInBytes()
	{
		return 10737418240uL;
	}

	internal static Stream CreateResponseStream(SPFileVersion fileVersion, Guid streamGuid, uint streamIndex, string cTag, bool isOriginalContent = false, bool isStubFile = false, string streamExtension = null)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		string value = string.Empty;
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(19171483u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CreateResponseStream: The RESTFulOperationContext is NULL");
			return Stream.Null;
		}
		current.ResponseStreamContentType = GetContentTypeByExtension(streamExtension);
		current.ResponseStreamAcceptRanges = "bytes";
		if (current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
		{
			HttpStreamByteRangeSet val = new HttpStreamByteRangeSet();
			restRequestProcessor.Headers.TryGetValue("Range", out value);
			if (!string.IsNullOrEmpty(value) && !val.Parse(value))
			{
				ULS.SendTraceTag(19171484u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CreateResponseStream: [{0}] is not a valid format for HTTP range header", new object[1] { value });
				current.StatusCode = HttpStatusCode.RequestedRangeNotSatisfiable;
				return Stream.Null;
			}
			bool flag = SPKillSwitch.IsActivated(AuditOverrideKillSwitch, "2017/08/07", "AuditOverrideKillSwitch");
			SuppressActivityLoggingScope val2 = (flag ? null : SuppressActivityLoggingScope.CreateTargetedSuppression(fileVersion.File.FullUrl));
			Stream stream;
			try
			{
				if (!isOriginalContent)
				{
					throw new InvalidOperationException("You cannot get alternate streams on past versions.");
				}
				stream = fileVersion.OpenBinaryStream();
				current.ResponseStreamContentType = "application/octet-stream";
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (!flag)
			{
				ULS.SendTraceTag(24241225u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileItemStreamHelper.CreateResponseStream - Audit record written for operation: FileAccessed");
				SPFile.WriteFileActivityLog(fileVersion.File, (SharePointAuditOperation)107, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
			}
			if (stream == Stream.Null || stream.Length <= 0)
			{
				if (isStubFile)
				{
					current.ResponseStreamContentType = "application/ms-stubfile";
				}
				current.StatusCode = HttpStatusCode.OK;
				current.ResponseStreamContentLength = 0L;
				ULS.SendTraceTag(21591701u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "CreateResponseStream: stream content: {0}; isStubFile = {1}", new object[2]
				{
					(stream == Stream.Null) ? "empty" : "Length is 0",
					isStubFile
				});
				return Stream.Null;
			}
			current.StatusCode = HttpStatusCode.PartialContent;
			return ApplyRanges(stream, val, current);
		}
		return Stream.Null;
	}

	internal static Stream CreateResponseStream(SPFile spFile, Guid streamGuid, uint streamIndex, string cTag, bool isOriginalContent = false, bool isStubFile = false, SPFileLevel? fileLevelOverride = null, string streamExtension = null)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		string value = string.Empty;
		bool flag = false;
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(22848904u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CreateResponseStream: The RESTFulOperationContext is NULL");
			return Stream.Null;
		}
		current.ResponseStreamContentType = GetContentTypeByExtension(streamExtension);
		current.ResponseStreamAcceptRanges = "bytes";
		current.ETag = spFile.ETag;
		current.ContentTag = cTag;
		if (current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
		{
			HttpStreamByteRangeSet val = new HttpStreamByteRangeSet();
			restRequestProcessor.Headers.TryGetValue("Range", out value);
			if (!string.IsNullOrEmpty(value) && !val.Parse(value))
			{
				ULS.SendTraceTag(22848905u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CreateResponseStream: [{0}] is not a valid format for HTTP range header", new object[1] { value });
				current.StatusCode = HttpStatusCode.RequestedRangeNotSatisfiable;
				return Stream.Null;
			}
			if (restRequestProcessor.Headers.ContainsKey("X-MeTA-IfNotExist-ReturnOriginal"))
			{
				flag = true;
			}
			ULS.SendTraceTag(19171485u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "CreateResponseStream: Getting alternate streams from SPFile [file={0}, level={1}, guid={2}, index={3}, isOriginalContent={4}, returnOriginalIfNotExist={5}]", new object[6] { spFile.Name, spFile.Level, streamGuid, streamIndex, isOriginalContent, flag });
			bool flag2 = SPKillSwitch.IsActivated(AuditOverrideKillSwitch, "2017/08/07", "AuditOverrideKillSwitch");
			bool flag3 = false;
			SuppressActivityLoggingScope val2 = (flag2 ? null : SuppressActivityLoggingScope.CreateTargetedSuppression(spFile.FullUrl));
			Stream stream;
			SharePointAuditOperation val3;
			try
			{
				if (isOriginalContent)
				{
					stream = spFile.OpenBinaryStream();
					val3 = (SharePointAuditOperation)107;
					flag3 = true;
					current.ResponseStreamContentType = "application/octet-stream";
				}
				else
				{
					if (FeatureHelper.Instance.IsKilled(ItemVersionEntitySet.VersionsKillSwitch, "2017/04/27", "FileServiceV2Versions"))
					{
						stream = spFile.GetStream((SPFileLevel?)null, "/preview/", streamGuid, streamIndex);
						val3 = (SharePointAuditOperation)108;
						flag3 = true;
					}
					else
					{
						stream = spFile.GetStream(fileLevelOverride, "/preview/", streamGuid, streamIndex);
						val3 = (SharePointAuditOperation)108;
						flag3 = true;
					}
					if (stream == null || stream.Length <= 0)
					{
						flag3 = false;
						if (flag)
						{
							current.ResponseReturnOriginalStream = true;
							stream = spFile.OpenBinaryStream();
							val3 = (SharePointAuditOperation)107;
							flag3 = true;
							current.ResponseStreamContentType = "application/octet-stream";
						}
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (!flag2 && flag3)
			{
				ULS.SendTraceTag(24241226u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileItemStreamHelper.CreateResponseStream - Audit record written for operation: {0}", new object[1] { ((object)val3).ToString() });
				SPFile.WriteFileActivityLog(spFile, val3, (SPResourcePath)null, (string)null, (string)null, default(Guid), default(Guid), false, 0L);
			}
			if (stream == Stream.Null || stream.Length <= 0)
			{
				if (isStubFile)
				{
					current.ResponseStreamContentType = "application/ms-stubfile";
				}
				if (isOriginalContent || flag)
				{
					current.StatusCode = HttpStatusCode.OK;
					current.ResponseStreamContentType = "application/octet-stream";
				}
				else
				{
					current.StatusCode = HttpStatusCode.NotFound;
				}
				current.ResponseStreamContentLength = 0L;
				ULS.SendTraceTag(22848906u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "CreateResponseStream: stream content: {0}; isStubFile = {1}", new object[2]
				{
					(stream == Stream.Null) ? "empty" : "Length is 0",
					isStubFile
				});
				return Stream.Null;
			}
			current.StatusCode = HttpStatusCode.PartialContent;
			return ApplyRanges(stream, val, current);
		}
		return Stream.Null;
	}

	private static Stream ApplyRanges(Stream streamContent, HttpStreamByteRangeSet ranges, RESTfulOperationContext restOperationContext)
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		if (!ranges.ApplyStreamLength(streamContent.Length))
		{
			ULS.SendTraceTag(19171486u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "CreateResponseStream: ranges requested in the header are not valid for the item stream length [{0}]", new object[1] { streamContent.Length });
			streamContent.Dispose();
			restOperationContext.StatusCode = HttpStatusCode.RequestedRangeNotSatisfiable;
			return Stream.Null;
		}
		if (ranges.Count == 0)
		{
			restOperationContext.StatusCode = HttpStatusCode.OK;
			restOperationContext.ResponseStreamContentLength = streamContent.Length;
			ULS.SendTraceTag(19171487u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "CreateResponseStream: no range is specified, returning the whole alternate stream content");
			return streamContent;
		}
		if (ranges.Count == 1)
		{
			HttpStreamByteRange first = ranges.GetFirst();
			restOperationContext.ResponseStreamContentRange = string.Format(CultureInfo.InvariantCulture, "{0} {1}-{2}/{3}", "bytes", first.Min, first.Max, streamContent.Length);
			restOperationContext.ResponseStreamContentLength = first.Length();
			ULS.SendTraceTag(19171488u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "CreateResponseStream: One range, returning the stream content range {0}-{1}", new object[2] { first.Min, first.Max });
			return (Stream)new SPSubStream(streamContent, first.Min, first.Length());
		}
		Guid guid = Guid.NewGuid();
		restOperationContext.ResponseStreamContentType = string.Format(CultureInfo.InvariantCulture, "multipart/byteranges; boundary={0}", new object[1] { guid });
		restOperationContext.ResponseStreamContentLength = CalculateContentLength(ranges, guid, "application/octet-stream", streamContent.Length);
		SPChunkedStream val = new SPChunkedStream();
		foreach (HttpStreamByteRange range in ranges)
		{
			if (FeatureHelper.Instance.IsKilled(StreamAccessHintsKillSwitch, "2/12/2018", "StreamAccessHintsKillSwitch"))
			{
				string s = string.Format(CultureInfo.InvariantCulture, "\\r\\n--{0}\\r\\nContent-Type: {1}\\r\\nContent-Range: bytes {2}-{3}/{4}\\r\\n\\r\\n", guid, "application/octet-stream", range.Min, range.Max, range.Length());
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				((Stream)(object)val).Write(bytes, 0, bytes.Length);
				ULS.SendTraceTag(19171489u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "CreateResponseStream: Multipart ranges, returning the stream content Range {0}-{1}", new object[2] { range.Min, range.Max });
				CopyStream(streamContent, (Stream)(object)val, range.Min, range.Length());
				streamContent.Position = 0L;
				continue;
			}
			SPSubStream val2 = new SPSubStream(streamContent, range.Min, range.Length(), false, false);
			try
			{
				string s2 = string.Format(CultureInfo.InvariantCulture, "\\r\\n--{0}\\r\\nContent-Type: {1}\\r\\nContent-Range: bytes {2}-{3}/{4}\\r\\n\\r\\n", guid, "application/octet-stream", range.Min, range.Max, range.Length());
				byte[] bytes2 = Encoding.ASCII.GetBytes(s2);
				((Stream)(object)val).Write(bytes2, 0, bytes2.Length);
				ULS.SendTraceTag(36226915u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "CreateResponseStream: Multipart ranges, returning the stream content Range {0}-{1}", new object[2] { range.Min, range.Max });
				CopyStream((Stream)(object)val2, (Stream)(object)val, 0L, range.Length());
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		string s3 = string.Format(CultureInfo.InvariantCulture, "\\r\\n--{0}--\\r\\n", new object[1] { guid });
		byte[] bytes3 = Encoding.ASCII.GetBytes(s3);
		((Stream)(object)val).Write(bytes3, 0, bytes3.Length);
		streamContent.Dispose();
		((Stream)(object)val).Position = 0L;
		return (Stream)(object)val;
	}

	private static void CopyStream(Stream sourceStream, Stream destStream, long offset, long cbLength)
	{
		byte[] array = new byte[65536];
		try
		{
			sourceStream.Position = offset;
			int num;
			do
			{
				num = sourceStream.Read(array, 0, array.Length);
				if (num > 0)
				{
					if (cbLength < num)
					{
						destStream.Write(array, 0, (int)cbLength);
					}
					else
					{
						destStream.Write(array, 0, num);
					}
					cbLength -= num;
				}
			}
			while (num >= array.Length && cbLength > 0);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19171490u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "CopyStream failed: {0}", new object[1] { ex });
			destStream.Close();
			destStream.Dispose();
			throw;
		}
	}

	private static long CalculateContentLength(HttpStreamByteRangeSet ranges, Guid boundary, string contentType, long streamLength)
	{
		long num = ranges.Length();
		foreach (HttpStreamByteRange range in ranges)
		{
			num += string.Format(CultureInfo.InvariantCulture, "\\r\\n--{0}\\r\\nContent-Type: {1}\\r\\nContent-Range: bytes {2}-{3}/{4}\\r\\n\\r\\n", boundary, contentType, range.Min, range.Max, streamLength).Length;
		}
		return num + string.Format(CultureInfo.InvariantCulture, "\\r\\n--{0}--\\r\\n", new object[1] { boundary }).Length;
	}

	private static string GetContentTypeByExtension(string fileExtension)
	{
		if (string.IsNullOrEmpty(fileExtension))
		{
			return "application/octet-stream";
		}
		switch (fileExtension)
		{
		case "js":
		case "json":
			return "application/json";
		case "xml":
			return "application/xml";
		case "jpg":
			return "image/jpeg";
		case "png":
			return "image/png";
		case "pdf":
			return "application/pdf";
		case "img":
			return "image/png";
		default:
			return "application/octet-stream";
		}
	}
}
