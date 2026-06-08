using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class ExecuteCellStorageBinaryRequestParameters
{
	internal SPFile spfile;

	internal Stream request;

	internal bool coalesce;

	internal Guid partitionID;

	internal bool fNewUser;

	internal int coauthVersioningPeriod;

	internal bool fileExists;

	internal bool coauthVersioning;

	internal string userName;

	internal string etagMatching;

	internal bool fExpectNoFileExists;

	internal string contentChangeUnit;

	internal string clientFileID;

	internal string bypassSchemaID;

	internal long nLockType;

	internal string lockID;

	internal long nTimeout;

	internal bool createParentFolder;

	internal bool coldOnly;

	internal Guid fileID;

	internal string etagReturn;

	internal bool allRequestSucceeded;

	internal int coalesceHRESULT;

	internal string coalesceErrorMessage;

	internal bool fWriteOccured;

	internal bool containHotboxData;

	internal bool haveOnlyDemotionChanges;

	internal int binaryReqCountQuota;

	internal Stream responseStream;

	internal Guid correlationID;

	internal void WriteInputParamsToPipe(SandboxCommunicator communicator, SandboxServerBigBridge bigBridge)
	{
		ULS.SendTraceTag(874011u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "Writing parameters for csi server sandbox");
		communicator.StartSendMessage();
		communicator.MarshalSandboxMessageTypeStart(SandboxMessageType.ExecuteCellStorageRequest);
		communicator.MarshalString(spfile.Web.Url);
		communicator.MarshalString(spfile.Url);
		communicator.MarshalIStreamBridge((IStreamBridge)(object)new SPCsiStreamBridge(request, closeStream: false), bigBridge.StreamList);
		communicator.MarshalBool(coalesce);
		communicator.MarshalGuidPtr(partitionID);
		communicator.MarshalBool(fNewUser);
		communicator.MarshalInt32(coauthVersioningPeriod);
		communicator.MarshalBool(fileExists);
		communicator.MarshalBool(coauthVersioning);
		communicator.MarshalString(userName);
		communicator.MarshalString(etagMatching);
		communicator.MarshalBool(fExpectNoFileExists);
		communicator.MarshalString(contentChangeUnit);
		communicator.MarshalString(clientFileID);
		communicator.MarshalString(bypassSchemaID);
		communicator.MarshalInt32((int)nLockType);
		communicator.MarshalString(lockID);
		communicator.MarshalInt32((int)nTimeout);
		communicator.MarshalBool(createParentFolder);
		communicator.MarshalBool(coldOnly);
		communicator.MarshalGuidPtr(fileID);
		communicator.MarshalGuidPtr(correlationID);
		communicator.MarshalInt32(binaryReqCountQuota);
	}
}
