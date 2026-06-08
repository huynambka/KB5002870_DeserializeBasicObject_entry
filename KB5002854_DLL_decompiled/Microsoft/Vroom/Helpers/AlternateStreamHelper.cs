using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;
using WinLive.SkyShared.Infrastructure.Streams;

namespace Microsoft.Vroom.Helpers;

internal class AlternateStreamHelper : IAlternateStreamHelper
{
	public static class StreamScope
	{
		public const string Preview = "/preview/";

		public const string Content = "content";
	}

	internal const string DefaultDocVizStreamName = "0";

	internal const ulong MaximumFileSizeInBytesDefault = 10737418240uL;

	internal const int MaxStreamNameLength = 11;

	internal const int StreamSegmentStartingIndexInGuid = 12;

	internal const byte StreamGuidPrefix = byte.MaxValue;

	internal const string StreamNamePrefix = "content_preview_";

	private static long CacheAllowedAppIdsAgeTicks = DateTime.MinValue.Ticks;

	private static long CacheRefreshAgeTicks = 3000000000L;

	private static HashSet<string> CachedConfiguredAllowedAppIds = new HashSet<string>();

	private static readonly HashSet<string> ManuallySpecifiedAllowedAppIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "944f0bd1-117b-4b1c-af26-804ed95e767e", "0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e", "b97b6bd4-a49f-4a0c-af18-af507d1da76c", "2655b0b2-e3d1-4f6b-b092-8e98f999ec11", "aa37c646-e2ba-42c8-adc1-65cd6925def8" };

	internal static readonly Regex StreamIdentifierRegex = new Regex(string.Format("^((?<streamName>content)|{0}(?<streamName>[A-Za-z0-9][A-Za-z0-9\\-]{{0,10}})\\.(?<segment>\\d{{1,6}})\\.(?<index>\\d{{1,5}}))$", "content_preview_"), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private readonly ITracer tracer;

	public AlternateStreamHelper(ITracer tracer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		this.tracer = tracer;
	}

	public void GetExtendedGuidFromStreamName(string fullName, out Guid streamGuid, out uint streamIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		fullName = StreamHelper.ConvertOfficeBundleFragmentNameToStreamName(fullName);
		Match match = StreamIdentifierRegex.Match(fullName);
		if (!match.Success)
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, $"The stream name {fullName} is not a valid stream name.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23077853u));
		}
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
		throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, $"The stream name {fullName} is not a valid stream name.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36000599u));
	}

	public string GetStreamNameFromExtendedGuid(Guid streamGuid, uint streamIndex)
	{
		if (streamGuid == Guid.Empty && streamIndex == 0)
		{
			return "content";
		}
		if (TransformGuidToString(streamGuid, out var name, out var segment))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}.{2}.{3}", "content_preview_", name, segment, streamIndex);
		}
		throw new ArgumentException($"The stream guid {streamGuid} is not a valid stream guid.", "streamGuid");
	}

	public Stream GetAlternateStream(ISPFile file, string streamName, out bool requestedStreamDoesNotExist, SPFileLevel? streamLevel = null, string ifNotExistReturn = null)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		requestedStreamDoesNotExist = false;
		GetExtendedGuidFromStreamName(streamName, out var streamGuid, out var streamIndex);
		SuppressActivityLoggingScope val = SuppressActivityLoggingScope.CreateTargetedSuppression(file.FullUrl);
		Stream stream;
		SharePointAuditOperation val2;
		try
		{
			tracer.Report("AlternateStreamHelper:: Getting stream from file").ID(TaggingUtilities.ReserveTag(36282529u));
			if (streamGuid == Guid.Empty && streamIndex == 0)
			{
				stream = file.OpenBinaryStream();
				val2 = (SharePointAuditOperation)107;
			}
			else
			{
				stream = file.GetStream(streamLevel, "/preview/", streamGuid, streamIndex);
				val2 = (SharePointAuditOperation)108;
			}
			if (stream == null || stream.Length <= 0)
			{
				if (string.IsNullOrEmpty(ifNotExistReturn))
				{
					throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The stream could not be found.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(26007489u));
				}
				tracer.Report("AlternateStreamHelper:: Getting stream specified in header").ID(TaggingUtilities.ReserveTag(36282530u));
				stream = GetAlternateStream(file, ifNotExistReturn, out requestedStreamDoesNotExist, streamLevel);
				if (stream != null && stream.Length > 0)
				{
					requestedStreamDoesNotExist = true;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		tracer.Report($"Audit record written. Operation: {val2}").ID(TaggingUtilities.ReserveTag(26007490u));
		file.WriteFileActivityLog(val2);
		return stream;
	}

	public void SetAlternateStreams(IEnumerable<Tuple<Guid, uint, Stream>> streamTuples, ISPFile file, SPFileLevel? level = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)streamTuples, "streamTuples");
		ObjectExtensions.ThrowIfArgumentNull((object)file, "file");
		if (!CanWriteStreams(SPAppRequestContext.Current))
		{
			throw ExceptionExtensions.ID<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36000600u));
		}
		tracer.Report("AlternateStreamHelper:: App allowed to write streams").ID(TaggingUtilities.ReserveTag(36282531u));
		List<Tuple<Guid, uint, Stream>> list = new List<Tuple<Guid, uint, Stream>>();
		foreach (Tuple<Guid, uint, Stream> streamTuple in streamTuples)
		{
			if (streamTuple.Item1 == Guid.Empty && streamTuple.Item2 == 0)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot set the content stream.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36000601u));
			}
			Stream item = streamTuple.Item3;
			if (item.Length == 0)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The stream cannot have a length of 0.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36000602u));
			}
			if (item.Length > 10737418240L)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, $"The stream cannot be larger than {10737418240uL} bytes.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36000603u));
			}
			Tuple<Guid, uint, Stream> item2 = streamTuple;
			if (!item.CanSeek)
			{
				ChunkedMemoryStream item3 = new ChunkedMemoryStream(streamTuple.Item3);
				item2 = new Tuple<Guid, uint, Stream>(streamTuple.Item1, streamTuple.Item2, (Stream)(object)item3);
			}
			list.Add(item2);
		}
		SPFileSaveBinaryParameters val = new SPFileSaveBinaryParameters();
		val.CreateVersion = false;
		SPFileSaveBinaryParameters saveParams = val;
		file.SetStreams(list, "/preview/", saveParams, level);
		tracer.Report("AlternateStreamHelper:: Write streams succeeded").ID(TaggingUtilities.ReserveTag(36282560u));
	}

	public void SetAlternateStreams(SPAppRequestContext appContext, IEnumerable<Tuple<Guid, uint, Stream>> streamTuples, SPFile spFile, SPFileLevel? level = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		if (!CanWriteStreams(appContext))
		{
			throw new AccessDeniedVroomException((ErrorType)0, (string)null);
		}
		SPFileSaveBinaryParameters val = new SPFileSaveBinaryParameters();
		val.CreateVersion = false;
		if (streamTuples.Any((Tuple<Guid, uint, Stream> t) => t.Item1 == Guid.Empty && t.Item2 == 0))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot set the content stream.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23077855u));
		}
		List<Tuple<Guid, uint, Stream>> list = new List<Tuple<Guid, uint, Stream>>();
		foreach (Tuple<Guid, uint, Stream> streamTuple in streamTuples)
		{
			if (streamTuple.Item3.Length == 0)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The stream cannot have a length of 0.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23077856u));
			}
			if (streamTuple.Item3.Length > 10737418240L)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, $"The stream cannot be larger than {10737418240uL} bytes.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23077857u));
			}
			if (streamTuple.Item3.CanSeek)
			{
				list.Add(streamTuple);
				continue;
			}
			ChunkedMemoryStream item = new ChunkedMemoryStream(streamTuple.Item3);
			list.Add(new Tuple<Guid, uint, Stream>(streamTuple.Item1, streamTuple.Item2, (Stream)(object)item));
		}
		spFile.SetStreams(level, "/preview/", (IEnumerable<Tuple<Guid, uint, Stream>>)list, val);
	}

	private static bool CanWriteStreams(SPAppRequestContext appContext)
	{
		string clientId = appContext.ClientId;
		if (ManuallySpecifiedAllowedAppIds.Contains(clientId) || CachedConfiguredAllowedAppIds.Contains(clientId))
		{
			return true;
		}
		if (CacheAllowedAppIdsAgeTicks + CacheRefreshAgeTicks >= DateTime.UtcNow.Ticks)
		{
			return false;
		}
		try
		{
			Interlocked.Exchange(ref CacheAllowedAppIdsAgeTicks, DateTime.UtcNow.Ticks);
			Interlocked.Exchange(ref CachedConfiguredAllowedAppIds, new HashSet<string>(SPWebService.ContentService.FileStreamsKnownAppIds.Select((SPFileServiceKnownAppId app) => app.AppId), StringComparer.OrdinalIgnoreCase));
			return CachedConfiguredAllowedAppIds.Contains(clientId);
		}
		catch
		{
		}
		return false;
	}

	private static bool TransformStringToGuid(string name, int segment, out Guid guid)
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

	private static bool TransformGuidToString(Guid guid, out string name, out int segment)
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
}
