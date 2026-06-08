using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public interface IStreamStorageObject : IStorageObject
{
	long Length { get; }

	StreamInfo GetStreamInfo();

	Task<StreamInfo> GetStreamInfoAsync();

	Atom GetStreamData(Atom coherencyToken = null);

	IEnumerable<GetStreamDataResult> GetStreamData(IEnumerable<Range> streamRanges, Atom coherencyToken = null);

	Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	GetStreamDataResult GetStreamData(Range streamRange, Stream destStream, Atom coherencyToken = null);

	Task<GetStreamDataResult> GetStreamDataAsync(Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	void SetStreamData(ByteData data, bool isDiffGram = false, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null);

	Task SetStreamDataAsync(ByteData data, bool isDiffGram, Atom coherencyToken, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null, AsyncArgs asyncArgs = null);

	UpdateSessionStatus CreateStreamUpdateSession(ArrayGuid sessionId, Atom coherencyToken = null);

	Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	ulong StreamFragmentUpdate(ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null);

	Task<ulong> StreamFragmentUpdateAsync(ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null);

	void CommitUpdateSession(ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null);

	Task CommitUpdateSessionAsync(ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null);

	void AbortUpdateSession(ArrayGuid sessionId);

	Task AbortUpdateSessionAsync(ArrayGuid sessionId, AsyncArgs asyncArgs = null);

	UpdateSessionStatus GetUpdateSessionStatus(ArrayGuid sessionId);

	Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(ArrayGuid sessionId, AsyncArgs asyncArgs = null);

	Manifest GetStreamManifest(UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken);

	Task<Manifest> GetStreamManifestAsync(UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null);

	DiffGram GetStreamDiffGram(Manifest manifest);

	Task<DiffGram> GetStreamDiffGramAsync(Manifest manifest, AsyncArgs asyncArgs = null);
}
