using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200203A RID: 8250
	internal class ExecuteCellStorageBinaryRequestParameters
	{
		// Token: 0x06014501 RID: 83201 RVA: 0x007DCCBC File Offset: 0x007DAEBC
		internal void WriteInputParamsToPipe(SandboxCommunicator communicator, SandboxServerBigBridge bigBridge)
		{
			ULS.SendTraceTag(874011U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Writing parameters for csi server sandbox");
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeStart(SandboxMessageType.ExecuteCellStorageRequest);
			communicator.MarshalString(this.spfile.Web.Url);
			communicator.MarshalString(this.spfile.Url);
			communicator.MarshalIStreamBridge(new SPCsiStreamBridge(this.request, false), bigBridge.StreamList);
			communicator.MarshalBool(this.coalesce);
			communicator.MarshalGuidPtr(this.partitionID);
			communicator.MarshalBool(this.fNewUser);
			communicator.MarshalInt32(this.coauthVersioningPeriod);
			communicator.MarshalBool(this.fileExists);
			communicator.MarshalBool(this.coauthVersioning);
			communicator.MarshalString(this.userName);
			communicator.MarshalString(this.etagMatching);
			communicator.MarshalBool(this.fExpectNoFileExists);
			communicator.MarshalString(this.contentChangeUnit);
			communicator.MarshalString(this.clientFileID);
			communicator.MarshalString(this.bypassSchemaID);
			communicator.MarshalInt32((int)this.nLockType);
			communicator.MarshalString(this.lockID);
			communicator.MarshalInt32((int)this.nTimeout);
			communicator.MarshalBool(this.createParentFolder);
			communicator.MarshalBool(this.coldOnly);
			communicator.MarshalGuidPtr(this.fileID);
			communicator.MarshalGuidPtr(this.correlationID);
			communicator.MarshalInt32(this.binaryReqCountQuota);
		}

		// Token: 0x0400D4B6 RID: 54454
		internal SPFile spfile;

		// Token: 0x0400D4B7 RID: 54455
		internal Stream request;

		// Token: 0x0400D4B8 RID: 54456
		internal bool coalesce;

		// Token: 0x0400D4B9 RID: 54457
		internal Guid partitionID;

		// Token: 0x0400D4BA RID: 54458
		internal bool fNewUser;

		// Token: 0x0400D4BB RID: 54459
		internal int coauthVersioningPeriod;

		// Token: 0x0400D4BC RID: 54460
		internal bool fileExists;

		// Token: 0x0400D4BD RID: 54461
		internal bool coauthVersioning;

		// Token: 0x0400D4BE RID: 54462
		internal string userName;

		// Token: 0x0400D4BF RID: 54463
		internal string etagMatching;

		// Token: 0x0400D4C0 RID: 54464
		internal bool fExpectNoFileExists;

		// Token: 0x0400D4C1 RID: 54465
		internal string contentChangeUnit;

		// Token: 0x0400D4C2 RID: 54466
		internal string clientFileID;

		// Token: 0x0400D4C3 RID: 54467
		internal string bypassSchemaID;

		// Token: 0x0400D4C4 RID: 54468
		internal long nLockType;

		// Token: 0x0400D4C5 RID: 54469
		internal string lockID;

		// Token: 0x0400D4C6 RID: 54470
		internal long nTimeout;

		// Token: 0x0400D4C7 RID: 54471
		internal bool createParentFolder;

		// Token: 0x0400D4C8 RID: 54472
		internal bool coldOnly;

		// Token: 0x0400D4C9 RID: 54473
		internal Guid fileID;

		// Token: 0x0400D4CA RID: 54474
		internal string etagReturn;

		// Token: 0x0400D4CB RID: 54475
		internal bool allRequestSucceeded;

		// Token: 0x0400D4CC RID: 54476
		internal int coalesceHRESULT;

		// Token: 0x0400D4CD RID: 54477
		internal string coalesceErrorMessage;

		// Token: 0x0400D4CE RID: 54478
		internal bool fWriteOccured;

		// Token: 0x0400D4CF RID: 54479
		internal bool containHotboxData;

		// Token: 0x0400D4D0 RID: 54480
		internal bool haveOnlyDemotionChanges;

		// Token: 0x0400D4D1 RID: 54481
		internal int binaryReqCountQuota;

		// Token: 0x0400D4D2 RID: 54482
		internal Stream responseStream;

		// Token: 0x0400D4D3 RID: 54483
		internal Guid correlationID;
	}
}
