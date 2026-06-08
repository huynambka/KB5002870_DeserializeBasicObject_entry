using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public static class StreamStorageInterfaceExtensions
{
	public static StreamInfo GetStreamInfo(this IStreamStorage streamStorage, StreamPath streamPath)
	{
		StreamInfo streamInfo = ((IEnumerable<StreamInfo>)streamStorage.GetStreamInfo(streamPath.AsEnumerable())).FirstOrDefault((StreamInfo x) => x.StreamPath == streamPath);
		return streamInfo ?? new StreamInfo(streamPath);
	}

	public static async Task<StreamInfo> GetStreamInfoAsync(this IStreamStorage streamStorage, StreamPath streamPath, AsyncArgs asyncArgs = null)
	{
		ImmutableList<StreamInfo> streamInfos;
		using (CallContext.PauseForThreadSwitch())
		{
			streamInfos = await streamStorage.GetStreamInfoAsync(streamPath.AsEnumerable());
		}
		return ((IEnumerable<StreamInfo>)streamInfos).FirstOrDefault((StreamInfo x) => x.StreamPath == streamPath) ?? new StreamInfo(streamPath);
	}

	public static GetStreamDataResult GetStreamData(this IStreamStorage streamStorage, StreamPath streamPath, Range streamRange, Atom coherencyToken = null)
	{
		GetStreamDataResult[] array = streamStorage.GetStreamData(streamPath, streamRange.AsEnumerable(), coherencyToken).ToArray();
		if (array.Length != 1)
		{
			throw new ErrorExceptionTag(23660568u, ErrorValue.InternalImplementationFailure1);
		}
		return array[0];
	}

	public static async Task<GetStreamDataResult> GetStreamDataAsync(this IStreamStorage streamStorage, StreamPath streamPath, Range streamRange, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		GetStreamDataResult[] results;
		using (CallContext.PauseForThreadSwitch())
		{
			GetStreamDataResult[] array = (await streamStorage.GetStreamDataAsync(streamPath, streamRange.AsEnumerable(), coherencyToken)).ToArray();
			results = array;
		}
		if (results.Length != 1)
		{
			throw new ErrorExceptionTag(23660569u, ErrorValue.InternalImplementationFailure1);
		}
		return results[0];
	}

	public static Atom GetStreamData(this IStreamStorage streamStorage, StreamPath streamPath)
	{
		return streamStorage.GetStreamData(streamPath, Range.CreateFromFirstAndSize(0, ulong.MaxValue)).Data;
	}

	public static async Task<Atom> GetStreamDataAsync(this IStreamStorage streamStorage, StreamPath streamPath, AsyncArgs asyncArgs = null)
	{
		GetStreamDataResult result;
		using (CallContext.PauseForThreadSwitch())
		{
			result = await streamStorage.GetStreamDataAsync(streamPath, Range.CreateFromFirstAndSize(0, ulong.MaxValue), null, asyncArgs);
		}
		return result.Data;
	}

	public static Atom GetContentStreamData(this IStreamStorage streamStorage)
	{
		return streamStorage.GetStreamData(StreamPath.Content);
	}

	public static Task<Atom> GetContentStreamDataAsync(this IStreamStorage streamStorage, AsyncArgs asyncArgs = null)
	{
		return streamStorage.GetStreamDataAsync(StreamPath.Content, asyncArgs);
	}

	public static void SetContentStreamData(this IStreamStorage streamStorage, ByteData data, bool isDiffGram = false, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null)
	{
		streamStorage.SetStreamData(StreamPath.Content, data, isDiffGram, coherencyToken, expectedFinalDataHash, streamAccessHints);
	}

	public static Task SetContentStreamDataAsync(this IStreamStorage streamStorage, ByteData data, bool isDiffGram = false, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null, AsyncArgs asyncArgs = null)
	{
		return streamStorage.SetStreamDataAsync(StreamPath.Content, data, isDiffGram, coherencyToken, expectedFinalDataHash, streamAccessHints, asyncArgs);
	}

	public static void SetStreamData(this IStreamStorage streamStorage, StreamPath streamPath, ByteData data, bool isDiffGram = false, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null)
	{
		streamStorage.SetStreamData(new SetStreamData(streamPath, data, isDiffGram, coherencyToken, expectedFinalDataHash, streamAccessHints).AsEnumerable());
	}

	public static Task SetStreamDataAsync(this IStreamStorage streamStorage, StreamPath streamPath, ByteData data, bool isDiffGram = false, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null, AsyncArgs asyncArgs = null)
	{
		return streamStorage.SetStreamDataAsync(new SetStreamData(streamPath, data, isDiffGram, coherencyToken, expectedFinalDataHash, streamAccessHints).AsEnumerable(), asyncArgs);
	}

	public static bool DoesStreamExist(this IStreamStorage streamStorage, StreamPath streamPath)
	{
		return streamStorage.GetStreamInfo(streamPath).Exists;
	}

	public static async Task<bool> DoesStreamExistAsync(this IStreamStorage streamStorage, StreamPath streamPath, AsyncArgs asyncArgs = null)
	{
		StreamInfo streamInfo;
		using (CallContext.PauseForThreadSwitch())
		{
			streamInfo = await streamStorage.GetStreamInfoAsync(streamPath, asyncArgs);
		}
		return streamInfo.Exists;
	}

	public static bool DoAnyStreamsExist(this IStreamStorage streamStorage)
	{
		return ((IEnumerable<StreamPath>)streamStorage.EnumerateStreams(ScopePath.Root)).Any();
	}

	public static async Task<bool> DoAnyStreamsExistAsync(this IStreamStorage streamStorage, AsyncArgs asyncArgs = null)
	{
		ImmutableList<StreamPath> streams;
		using (CallContext.PauseForThreadSwitch())
		{
			streams = await streamStorage.EnumerateStreamsAsync(ScopePath.Root, asyncArgs);
		}
		return ((IEnumerable<StreamPath>)streams).Any();
	}
}
