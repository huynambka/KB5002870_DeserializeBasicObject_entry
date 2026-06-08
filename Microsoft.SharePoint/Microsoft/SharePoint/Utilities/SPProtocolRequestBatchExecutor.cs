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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001107 RID: 4359
	internal sealed class SPProtocolRequestBatchExecutor : ProtocolRequestBatchExecutor
	{
		// Token: 0x170034FA RID: 13562
		// (get) Token: 0x0600AF94 RID: 44948 RVA: 0x0046AD54 File Offset: 0x00468F54
		public override CobaltUser CobaltUser
		{
			get
			{
				return SPCobaltUser.CreateFromWeb(this._fileOverride.Web);
			}
		}

		// Token: 0x170034FB RID: 13563
		// (get) Token: 0x0600AF95 RID: 44949 RVA: 0x0046AD66 File Offset: 0x00468F66
		public override ArrayGuid CorrelationId
		{
			get
			{
				return SPRequestBatchExecutorShared.GetCorrelationId();
			}
		}

		// Token: 0x0600AF96 RID: 44950 RVA: 0x0046AD74 File Offset: 0x00468F74
		internal static void Execute(SPWeb spWeb, Stream inputStream, Stream outputStream, SPFile fileOverride, SPFileSaveBinaryParameters saveBinaryParameters, QuotaLimits quotaLimits = null)
		{
			using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>())
			{
				using (DisposalEscrow disposalEscrow = new DisposalEscrow())
				{
					SPProtocolRequestBatchExecutor spprotocolRequestBatchExecutor = new SPProtocolRequestBatchExecutor(disposalEscrow, spWeb, inputStream, outputStream, fileOverride, saveBinaryParameters, quotaLimits);
					spprotocolRequestBatchExecutor.Execute();
				}
			}
		}

		// Token: 0x0600AF97 RID: 44951 RVA: 0x0046ADD8 File Offset: 0x00468FD8
		internal static Stream Execute(SPWeb spWeb, Stream inputStream, SPFile fileOverride, SPFileSaveBinaryParameters saveBinaryParameters, QuotaLimits quotaLimits = null)
		{
			DisposalEscrow disposalEscrow = new DisposalEscrow("ExecuteCobaltRequest");
			Stream stream;
			try
			{
				using (PushInstrumentationScope.CreateIfNotPushed<SPInstrumentationScope>())
				{
					AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
					SPProtocolRequestBatchExecutor spprotocolRequestBatchExecutor = new SPProtocolRequestBatchExecutor(disposalEscrow, spWeb, inputStream, atomBuilder, fileOverride, saveBinaryParameters, quotaLimits);
					spprotocolRequestBatchExecutor.Execute();
					stream = new StreamDisposalWrapper(new StreamFromBytes(atomBuilder.FinishBuild(null), default(PositiveInt), false), disposalEscrow);
				}
			}
			catch
			{
				disposalEscrow.Dispose();
				throw;
			}
			return stream;
		}

		// Token: 0x0600AF98 RID: 44952 RVA: 0x0046AE70 File Offset: 0x00469070
		private SPProtocolRequestBatchExecutor(DisposalEscrow disposal, SPWeb spWeb, Stream inputStream, Stream outputStream, SPFile fileOverride, SPFileSaveBinaryParameters saveBinaryParameters, QuotaLimits inputQuotaLimits = null)
			: base(disposal)
		{
			this._spWeb = spWeb;
			this._fileOverride = fileOverride;
			this._saveBinaryParameters = saveBinaryParameters;
			this._outputStream = outputStream;
			Atom atom = Atom.CreateFromStreamCopy(inputStream);
			this._protocolReader = ProtocolReader.Create(CobaltStream.Get(atom, default(PositiveInt)), inputQuotaLimits, false);
			if (SPFarm.CheckFlag(ServerDebugFlags.LogCobaltRequestBatchInput))
			{
				Atom atom2 = atom.MakeAtom(Range.CreateFromFirstAndSize(0, Math.Min(1024L, atom.Length)));
				Log.Write(ComponentId.SharePoint, Log.Level.Info, "RequestBatchInput:{0}", new object[] { atom2.ToBase64() });
			}
		}

		// Token: 0x0600AF99 RID: 44953 RVA: 0x0046AF1C File Offset: 0x0046911C
		protected override void OnExecuteRequestBatch(RequestBatch requestBatch)
		{
			SPRequestBatchExecutorShared.ExecuteRequestBatch(requestBatch, this._spWeb, this._fileOverride, this._saveBinaryParameters, null, base.OperationResult, base.Disposal);
		}

		// Token: 0x0600AF9A RID: 44954 RVA: 0x0046AF56 File Offset: 0x00469156
		protected override ProtocolReader OnGetProtocolReader()
		{
			return this._protocolReader;
		}

		// Token: 0x0600AF9B RID: 44955 RVA: 0x0046AF5E File Offset: 0x0046915E
		protected override XmlProtocolWriterBase OnGetProtocolWriter(RequestBatch requestBatch, Error highLevelError)
		{
			this._protocolWriter = ProtocolWriter.Create(this._protocolReader, requestBatch, this._outputStream);
			return (XmlProtocolWriterBase)this._protocolWriter;
		}

		// Token: 0x0600AF9C RID: 44956 RVA: 0x0046AF83 File Offset: 0x00469183
		protected override ProtocolWriterNew OnGetProtocolWriterNew(RequestBatch requestBatch)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CobaltProtocolWriterNew))
			{
				return null;
			}
			return new XmlProtocolWriterNew(this._outputStream, true, null, true);
		}

		// Token: 0x0600AF9D RID: 44957 RVA: 0x0046AFA6 File Offset: 0x004691A6
		protected override void OnFinishedProtocolWriter()
		{
			if (this._outputStream != null)
			{
				base.OperationResult.ResponseBytes = ProtocolRequestBatchExecutor.GetResponseStreamLength(this._outputStream);
			}
		}

		// Token: 0x04006491 RID: 25745
		private readonly SPWeb _spWeb;

		// Token: 0x04006492 RID: 25746
		private readonly ProtocolReader _protocolReader;

		// Token: 0x04006493 RID: 25747
		private readonly Stream _outputStream;

		// Token: 0x04006494 RID: 25748
		private readonly SPFile _fileOverride;

		// Token: 0x04006495 RID: 25749
		private SPFileSaveBinaryParameters _saveBinaryParameters;

		// Token: 0x04006496 RID: 25750
		private ProtocolWriter _protocolWriter;
	}
}
