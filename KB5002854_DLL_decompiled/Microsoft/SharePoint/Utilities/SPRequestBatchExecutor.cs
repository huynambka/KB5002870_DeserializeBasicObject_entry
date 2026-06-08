using System;
using Cobalt;
using Cobalt.Base;
using Cobalt.Server;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPRequestBatchExecutor : RequestBatchExecutor
{
	private readonly RequestBatch _requestBatch;

	private readonly SPFile _spFile;

	private readonly SPFileSaveBinaryParameters _saveBinaryParams;

	private readonly SPFileLevel? _levelOverride;

	public override CobaltUser CobaltUser => SPCobaltUser.CreateFromWeb(_spFile.Web);

	public override ArrayGuid CorrelationId => SPRequestBatchExecutorShared.GetCorrelationId();

	public static void Execute(DisposalEscrow disposal, RequestBatch requestBatch, SPFile spFile, SPFileSaveBinaryParameters saveBinaryParams, SPFileLevel? levelOverride)
	{
		Func<SPInstrumentationScope> createNewFunc = () => new SPInstrumentationScope(spFile);
		using (PushInstrumentationScope.CreateIfNotPushed(createNewFunc))
		{
			SPRequestBatchExecutor sPRequestBatchExecutor = new SPRequestBatchExecutor(disposal, requestBatch, spFile, saveBinaryParams, levelOverride);
			sPRequestBatchExecutor.Execute();
		}
	}

	private SPRequestBatchExecutor(DisposalEscrow disposal, RequestBatch requestBatch, SPFile spFile, SPFileSaveBinaryParameters saveBinaryParams, SPFileLevel? levelOverride)
		: base(disposal)
	{
		_requestBatch = requestBatch;
		_spFile = spFile;
		_saveBinaryParams = saveBinaryParams;
		_levelOverride = levelOverride;
	}

	protected override RequestBatch OnGetRequestBatchInput()
	{
		return _requestBatch;
	}

	protected override void OnExecuteRequestBatch(RequestBatch requestBatch)
	{
		SPRequestBatchExecutorShared.ExecuteRequestBatch(requestBatch, null, _spFile, _saveBinaryParams, _levelOverride, base.OperationResult, base.Disposal);
	}

	protected override void OnFinishedExecute(RequestBatch requestBatch, Error highLevelError)
	{
	}
}
