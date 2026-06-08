using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000705 RID: 1797
	internal class DeadAbsBlobsProcessor
	{
		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x0022B2C5 File Offset: 0x002294C5
		// (set) Token: 0x060045FA RID: 17914 RVA: 0x0022B2CD File Offset: 0x002294CD
		public long IterationCount { get; private set; }

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x060045FB RID: 17915 RVA: 0x0022B2D6 File Offset: 0x002294D6
		// (set) Token: 0x060045FC RID: 17916 RVA: 0x0022B2DE File Offset: 0x002294DE
		public ulong DeadBlobCount { get; private set; }

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x060045FD RID: 17917 RVA: 0x0022B2E7 File Offset: 0x002294E7
		// (set) Token: 0x060045FE RID: 17918 RVA: 0x0022B2EF File Offset: 0x002294EF
		public ulong DeadBlobSize { get; private set; }

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x060045FF RID: 17919 RVA: 0x0022B2F8 File Offset: 0x002294F8
		// (set) Token: 0x06004600 RID: 17920 RVA: 0x0022B300 File Offset: 0x00229500
		public ulong SkippedBlobCount { get; private set; }

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x06004601 RID: 17921 RVA: 0x0022B309 File Offset: 0x00229509
		// (set) Token: 0x06004602 RID: 17922 RVA: 0x0022B311 File Offset: 0x00229511
		public ulong SkippedBlobSize { get; private set; }

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x06004603 RID: 17923 RVA: 0x0022B31A File Offset: 0x0022951A
		// (set) Token: 0x06004604 RID: 17924 RVA: 0x0022B322 File Offset: 0x00229522
		public ulong ClearedBlobCount { get; private set; }

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x06004605 RID: 17925 RVA: 0x0022B32B File Offset: 0x0022952B
		// (set) Token: 0x06004606 RID: 17926 RVA: 0x0022B333 File Offset: 0x00229533
		public ulong ClearedBlobSize { get; private set; }

		// Token: 0x06004607 RID: 17927 RVA: 0x0022B33C File Offset: 0x0022953C
		public DeadAbsBlobsProcessor(IDeadAbsBlobsDbHelper dbHelper, IDeadAbsBlobsAbsHelper absHelper, Func<bool> shouldStopProcessing, long maxIterations, int maxJobRunTimeMinutes, BlobEvalRequest request)
		{
			this._dbHelper = dbHelper;
			this._absHelper = absHelper;
			this._shouldStopProcessing = shouldStopProcessing;
			this._maxIterations = maxIterations;
			this._maxJobRunTimeMinutes = (long)maxJobRunTimeMinutes;
			this._request = request;
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x0022B374 File Offset: 0x00229574
		public void Process()
		{
			bool flag = true;
			DateTime dateTime = DateTime.UtcNow + TimeSpan.FromMinutes((double)this._maxJobRunTimeMinutes);
			while (flag && !this._shouldStopProcessing() && this.IterationCount < this._maxIterations && DateTime.UtcNow < dateTime)
			{
				BlobEvalResult blobEvalResult = this._dbHelper.EvalDeadBlobs(this._request);
				bool flag2 = this._absHelper.SendAzureJobsMessage(blobEvalResult.DeadBlobs);
				if (flag2)
				{
					this._dbHelper.ClearDeadBlobs(blobEvalResult.DeadBlobs);
				}
				this._dbHelper.ProcessSkippedBlobs(blobEvalResult.SkippedBlobs);
				this._dbHelper.ProcessClearedBlobs(blobEvalResult.ClearedBlobs);
				flag = blobEvalResult.HasMoreBlobs;
				this.DeadBlobCount += (ulong)((long)blobEvalResult.DeadBlobCount);
				this.DeadBlobSize += blobEvalResult.DeadBlobSize;
				this.SkippedBlobCount += (ulong)((long)blobEvalResult.SkippedBlobCount);
				this.SkippedBlobSize += blobEvalResult.SkippedBlobSize;
				this.ClearedBlobCount += (ulong)((long)blobEvalResult.ClearedBlobCount);
				this.ClearedBlobSize += blobEvalResult.ClearedBlobSize;
				this.IterationCount += 1L;
			}
		}

		// Token: 0x04002C63 RID: 11363
		private IDeadAbsBlobsDbHelper _dbHelper;

		// Token: 0x04002C64 RID: 11364
		private IDeadAbsBlobsAbsHelper _absHelper;

		// Token: 0x04002C65 RID: 11365
		private Func<bool> _shouldStopProcessing;

		// Token: 0x04002C66 RID: 11366
		private long _maxIterations;

		// Token: 0x04002C67 RID: 11367
		private long _maxJobRunTimeMinutes;

		// Token: 0x04002C68 RID: 11368
		private BlobEvalRequest _request;
	}
}
