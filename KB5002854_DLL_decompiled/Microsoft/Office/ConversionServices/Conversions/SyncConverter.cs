using System;
using System.Collections.Generic;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.ConversionServices.Conversions;

public abstract class SyncConverter
{
	internal ConversionServiceApplicationProxy m_serviceAppProxy;

	internal Guid? m_subscriptionId;

	internal ConversionJobSettings m_settings;

	internal SPUserToken m_userToken;

	internal SyncConverter(ConversionServiceApplicationProxy serviceApplicationProxy, ConversionJobSettings settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		m_serviceAppProxy = serviceApplicationProxy;
		m_settings = settings;
	}

	internal Result? Convert(string inputFileName, string outputFileName)
	{
		if (string.IsNullOrEmpty(inputFileName))
		{
			throw new ArgumentNullException("inputFileName");
		}
		if (string.IsNullOrEmpty(outputFileName))
		{
			throw new ArgumentNullException("outputFileName");
		}
		Ucid ucid;
		AddSyncJobResponse addSyncJobResponse;
		Uri endpointAddress;
		using (UserRequestContext userRequestContext = new UserRequestContext(m_userToken, inputFileName))
		{
			using UserRequestContext userRequestContext2 = new UserRequestContext(m_userToken, outputFileName);
			SPFile file = userRequestContext.Web.GetFile(inputFileName);
			SPFile file2 = userRequestContext2.Web.GetFile(outputFileName);
			SPList inputList = userRequestContext.Web.Lists[file.ParentFolder.ParentListId];
			SPList outputList = userRequestContext2.Web.Lists[file2.ParentFolder.ParentListId];
			FolderIterator folderIterator = new FolderIterator(inputList, file.ParentFolder, outputList, file2.ParentFolder, recurse: false, m_settings);
			folderIterator.CheckSingleItem(file, file2);
			ucid = Ucid.Create();
			addSyncJobResponse = m_serviceAppProxy.AddSyncJob(ucid, m_subscriptionId, m_userToken, m_settings, inputFileName, outputFileName, out endpointAddress);
		}
		Result? result = null;
		int? errorCode = addSyncJobResponse.ErrorCode;
		if (errorCode.GetValueOrDefault() != 0 || !errorCode.HasValue)
		{
			if (addSyncJobResponse.ErrorCode.HasValue)
			{
				result = (Result)addSyncJobResponse.ErrorCode.Value;
			}
			return result;
		}
		return BatchGetStatusPollingThreadDispatcher.GetStatusFromMyPollingThread(endpointAddress, m_serviceAppProxy, ucid);
	}

	internal Result? Convert(List<byte[]> inputStream, out byte[] outputStreamInBytes)
	{
		outputStreamInBytes = null;
		Ucid ucid = Ucid.Create();
		Uri endpointAddress;
		AddSyncStreamJobResponse addSyncStreamJobResponse = m_serviceAppProxy.AddSyncStreamJob(ucid, m_subscriptionId, m_settings, inputStream, out endpointAddress);
		Result? result = null;
		if (!addSyncStreamJobResponse.ErrorCode.HasValue)
		{
			if (addSyncStreamJobResponse.OutputStreamInBytes == null)
			{
				byte[] outputStreamInBytesLocal = null;
				m_serviceAppProxy.ExecuteOnChannel(endpointAddress, delegate(IConversionServiceApplication channel)
				{
					outputStreamInBytesLocal = StreamUtil.GetOutputBytes(ucid, m_serviceAppProxy, channel);
				});
				outputStreamInBytes = outputStreamInBytesLocal;
			}
			else
			{
				outputStreamInBytes = addSyncStreamJobResponse.OutputStreamInBytes;
			}
		}
		else
		{
			if (addSyncStreamJobResponse.ErrorCode.HasValue)
			{
				int? errorCode = addSyncStreamJobResponse.ErrorCode;
				if (errorCode.GetValueOrDefault() != 0 || !errorCode.HasValue)
				{
					result = (Result)addSyncStreamJobResponse.ErrorCode.Value;
					goto IL_014f;
				}
			}
			result = BatchGetStatusPollingThreadDispatcher.GetStatusFromMyPollingThread(endpointAddress, m_serviceAppProxy, ucid, out outputStreamInBytes);
			if (!result.HasValue && outputStreamInBytes == null)
			{
				byte[] outputStreamInBytesLocal2 = null;
				m_serviceAppProxy.ExecuteOnChannel(endpointAddress, delegate(IConversionServiceApplication channel)
				{
					outputStreamInBytesLocal2 = StreamUtil.GetOutputBytes(ucid, m_serviceAppProxy, channel);
				});
				outputStreamInBytes = outputStreamInBytesLocal2;
			}
		}
		goto IL_014f;
		IL_014f:
		return result;
	}
}
