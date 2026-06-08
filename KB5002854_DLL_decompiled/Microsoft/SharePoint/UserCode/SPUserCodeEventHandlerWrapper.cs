using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUserCodeEventHandlerWrapper : SPUserCodeRemoteExecutionWrapper
{
	internal override object ExecuteInternal(object userCodeObject, SPUserCodeRemoteExecutionContext context)
	{
		EventResults eventResults = new EventResults(SPEventReceiverStatus.CancelNoError);
		SPUserCodeEventHandlerExecutionContext sPUserCodeEventHandlerExecutionContext = (SPUserCodeEventHandlerExecutionContext)context;
		SPUtility.SetCurrentThreadLockerId(sPUserCodeEventHandlerExecutionContext.TranLockId);
		SPEventPropertiesBase sPEventPropertiesBase = null;
		try
		{
			sPEventPropertiesBase = sPUserCodeEventHandlerExecutionContext.GetEventProperties();
			bool flag = true;
			if (sPEventPropertiesBase is SPItemEventProperties)
			{
				SPItemEventReceiver receiver = (SPItemEventReceiver)userCodeObject;
				SPItemEventProperties sPItemEventProperties = (SPItemEventProperties)sPEventPropertiesBase;
				SPEventUtility.RunItemEventReceiverInProc(receiver, sPItemEventProperties);
				if (sPItemEventProperties.AfterProperties.PropertiesChanged)
				{
					eventResults.ChangedProperties = sPItemEventProperties.AfterProperties.ChangedProperties;
				}
			}
			else if (sPEventPropertiesBase is SPListEventProperties)
			{
				SPListEventReceiver receiver2 = (SPListEventReceiver)userCodeObject;
				SPListEventProperties properties = (SPListEventProperties)sPEventPropertiesBase;
				SPEventUtility.RunListEventReceiverInProc(receiver2, properties);
			}
			else if (sPEventPropertiesBase is SPWebEventProperties)
			{
				SPWebEventReceiver receiver3 = (SPWebEventReceiver)userCodeObject;
				SPWebEventProperties properties2 = (SPWebEventProperties)sPEventPropertiesBase;
				SPEventUtility.RunWebEventReceiverInProc(receiver3, properties2);
			}
			else
			{
				flag = false;
			}
			if (flag)
			{
				eventResults.Status = sPEventPropertiesBase.Status;
				eventResults.ErrorMessage = sPEventPropertiesBase.ErrorMessage;
				eventResults.RedirectUrl = sPEventPropertiesBase.RedirectUrl;
			}
		}
		finally
		{
			if (sPEventPropertiesBase is IDisposable disposable)
			{
				disposable.Dispose();
			}
			sPEventPropertiesBase = null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, eventResults);
		return memoryStream.GetBuffer();
	}
}
