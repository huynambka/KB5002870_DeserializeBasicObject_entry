using Cobalt.Base.IO;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class CopyStreamStorageToStream : CopyStorageBase<CobaltEndpoint, AtomBuilder>
{
	public StreamPath SourceStreamPath { get; private set; }

	public ulong BlockSize { get; set; }

	public static Atom Copy(CobaltEndpoint source, Progress progress = null)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CopyStreamStorageToStream copyStreamStorageToStream = new CopyStreamStorageToStream(source, atomBuilder);
		copyStreamStorageToStream.Copy(progress);
		return atomBuilder.FinishBuild();
	}

	public CopyStreamStorageToStream(CobaltEndpoint source, AtomBuilder dest, StreamPath streamPath = null)
		: base(source, dest)
	{
		SourceStreamPath = streamPath;
		BlockSize = 4194304uL;
	}

	public bool Copy(Progress progress = null, bool throwAnyErrors = true)
	{
		Atom coherencyToken = null;
		ulong? num = null;
		ulong num2 = 0uL;
		while (!num.HasValue || num2 < num)
		{
			RequestBatch requestBatch = new RequestBatch();
			GetStreamDataRequest getStreamDataRequest = requestBatch.CreateRequest<GetStreamDataRequest>();
			getStreamDataRequest.Input = new GetStreamDataRequest.InputType
			{
				StreamPath = SourceStreamPath,
				CoherencyToken = coherencyToken,
				StreamRange = Range.CreateFromFirstAndSize(num2, BlockSize)
			};
			if (!ExecuteRequestBatch(base.Source, requestBatch, Progress.Nil, throwAnyErrors))
			{
				return false;
			}
			if (num.HasValue && getStreamDataRequest.Output.StreamLength != num.Value)
			{
				throw new ErrorExceptionTag(23660571u, ErrorValue.UnspecifiedHostImplementationError);
			}
			num = getStreamDataRequest.Output.StreamLength;
			base.Dest.AppendAtom(getStreamDataRequest.Output.Data);
			num2 = checked(num2 + (ulong)getStreamDataRequest.Output.Data.Length);
			coherencyToken = getStreamDataRequest.Output.CoherencyToken;
		}
		if (num2 != num.Value)
		{
			throw new ErrorExceptionTag(23660572u, ErrorValue.UnspecifiedHostImplementationError);
		}
		return true;
	}
}
