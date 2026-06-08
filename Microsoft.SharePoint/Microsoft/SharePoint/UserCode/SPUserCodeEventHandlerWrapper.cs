using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F5B RID: 8027
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPUserCodeEventHandlerWrapper : SPUserCodeRemoteExecutionWrapper
	{
		// Token: 0x06013DA0 RID: 81312 RVA: 0x007B1170 File Offset: 0x007AF370
		internal override object ExecuteInternal(object userCodeObject, SPUserCodeRemoteExecutionContext context)
		{
			EventResults eventResults = new EventResults(SPEventReceiverStatus.CancelNoError);
			SPUserCodeEventHandlerExecutionContext spuserCodeEventHandlerExecutionContext = (SPUserCodeEventHandlerExecutionContext)context;
			SPUtility.SetCurrentThreadLockerId(spuserCodeEventHandlerExecutionContext.TranLockId);
			SPEventPropertiesBase speventPropertiesBase = null;
			try
			{
				speventPropertiesBase = spuserCodeEventHandlerExecutionContext.GetEventProperties();
				bool flag = true;
				if (speventPropertiesBase is SPItemEventProperties)
				{
					SPItemEventReceiver spitemEventReceiver = (SPItemEventReceiver)userCodeObject;
					SPItemEventProperties spitemEventProperties = (SPItemEventProperties)speventPropertiesBase;
					SPEventUtility.RunItemEventReceiverInProc(spitemEventReceiver, spitemEventProperties);
					if (spitemEventProperties.AfterProperties.PropertiesChanged)
					{
						eventResults.ChangedProperties = spitemEventProperties.AfterProperties.ChangedProperties;
					}
				}
				else if (speventPropertiesBase is SPListEventProperties)
				{
					SPListEventReceiver splistEventReceiver = (SPListEventReceiver)userCodeObject;
					SPListEventProperties splistEventProperties = (SPListEventProperties)speventPropertiesBase;
					SPEventUtility.RunListEventReceiverInProc(splistEventReceiver, splistEventProperties);
				}
				else if (speventPropertiesBase is SPWebEventProperties)
				{
					SPWebEventReceiver spwebEventReceiver = (SPWebEventReceiver)userCodeObject;
					SPWebEventProperties spwebEventProperties = (SPWebEventProperties)speventPropertiesBase;
					SPEventUtility.RunWebEventReceiverInProc(spwebEventReceiver, spwebEventProperties);
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					eventResults.Status = speventPropertiesBase.Status;
					eventResults.ErrorMessage = speventPropertiesBase.ErrorMessage;
					eventResults.RedirectUrl = speventPropertiesBase.RedirectUrl;
				}
			}
			finally
			{
				IDisposable disposable = speventPropertiesBase as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				speventPropertiesBase = null;
			}
			object buffer;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, eventResults);
				buffer = memoryStream.GetBuffer();
			}
			return buffer;
		}
	}
}
