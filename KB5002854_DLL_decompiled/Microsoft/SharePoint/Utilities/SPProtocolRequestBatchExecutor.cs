using System;
using System.IO;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPProtocolRequestBatchExecutor : ProtocolRequestBatchExecutor
{
	private readonly SPWeb _spWeb;

	private readonly ProtocolReader _protocolReader;

	private readonly Stream _outputStream;

	private readonly SPFile _fileOverride;

	private SPFileSaveBinaryParameters _saveBinaryParameters;

	private ProtocolWriter _protocolWriter;

	public override CobaltUser CobaltUser => SPCobaltUser.CreateFromWeb(_fileOverride.Web);

	public override ArrayGuid CorrelationId => SPRequestBatchExecutorShared.GetCorrelationId();

	internal static void Execute(SPWeb spWeb, Stream inputStream, Stream outputStream, SPFile fileOverride, SPFileSaveBinaryParameters saveBinaryParameters, QuotaLimits quotaLimits = null)
	{
		using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>())
		{
			using DisposalEscrow disposal = new DisposalEscrow();
			SPProtocolRequestBatchExecutor sPProtocolRequestBatchExecutor = new SPProtocolRequestBatchExecutor(disposal, spWeb, inputStream, outputStream, fileOverride, saveBinaryParameters, quotaLimits);
			sPProtocolRequestBatchExecutor.Execute();
		}
	}

	internal static Stream Execute(SPWeb spWeb, Stream inputStream, SPFile fileOverride, SPFileSaveBinaryParameters saveBinaryParameters, QuotaLimits quotaLimits = null)
	{
		DisposalEscrow disposalEscrow = new DisposalEscrow("ExecuteCobaltRequest");
		try
		{
			using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>())
			{
				AtomBuilder atomBuilder = new AtomBuilder();
				SPProtocolRequestBatchExecutor sPProtocolRequestBatchExecutor = new SPProtocolRequestBatchExecutor(disposalEscrow, spWeb, inputStream, atomBuilder, fileOverride, saveBinaryParameters, quotaLimits);
				sPProtocolRequestBatchExecutor.Execute();
				return new StreamDisposalWrapper(new StreamFromBytes(atomBuilder.FinishBuild()), disposalEscrow);
			}
		}
		catch
		{
			disposalEscrow.Dispose();
			throw;
		}
	}

	private SPProtocolRequestBatchExecutor(DisposalEscrow disposal, SPWeb spWeb, Stream inputStream, Stream outputStream, SPFile fileOverride, SPFileSaveBinaryParameters saveBinaryParameters, QuotaLimits inputQuotaLimits = null)
		: base(disposal)
	{
		_spWeb = spWeb;
		_fileOverride = fileOverride;
		_saveBinaryParameters = saveBinaryParameters;
		_outputStream = outputStream;
		Atom atom = Atom.CreateFromStreamCopy(inputStream);
		_protocolReader = ProtocolReader.Create(Cobalt.Base.IO.CobaltStream.Get(atom), inputQuotaLimits);
		if (SPFarm.CheckFlag((ServerDebugFlags)35022))
		{
			Atom atom2 = atom.MakeAtom(Range.CreateFromFirstAndSize(0, Math.Min(1024L, atom.Length)));
			Log.Write(ComponentId.SharePoint, Log.Level.Info, "RequestBatchInput:{0}", atom2.ToBase64());
		}
	}

	protected override void OnExecuteRequestBatch(RequestBatch requestBatch)
	{
		SPRequestBatchExecutorShared.ExecuteRequestBatch(requestBatch, _spWeb, _fileOverride, _saveBinaryParameters, null, base.OperationResult, base.Disposal);
	}

	protected override ProtocolReader OnGetProtocolReader()
	{
		return _protocolReader;
	}

	protected override XmlProtocolWriterBase OnGetProtocolWriter(RequestBatch requestBatch, Error highLevelError)
	{
		_protocolWriter = ProtocolWriter.Create(_protocolReader, requestBatch, _outputStream);
		return (XmlProtocolWriterBase)_protocolWriter;
	}

	protected override ProtocolWriterNew OnGetProtocolWriterNew(RequestBatch requestBatch)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CobaltProtocolWriterNew))
		{
			return null;
		}
		return new XmlProtocolWriterNew(_outputStream, includeSoapEnvelope: true, null, writeProtocolPreamble: true);
	}

	protected override void OnFinishedProtocolWriter()
	{
		if (_outputStream != null)
		{
			base.OperationResult.ResponseBytes = ProtocolRequestBatchExecutor.GetResponseStreamLength(_outputStream);
		}
	}
}
