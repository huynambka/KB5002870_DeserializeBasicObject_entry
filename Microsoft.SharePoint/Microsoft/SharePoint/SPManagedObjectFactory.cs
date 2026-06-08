using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x02001540 RID: 5440
	[ClassInterface(ClassInterfaceType.None)]
	[Guid("BDEADF24-C265-11d0-BCED-00A0C90AB50F")]
	internal class SPManagedObjectFactory : ISPManagedObjectFactory
	{
		// Token: 0x0600DECD RID: 57037 RVA: 0x0057DF78 File Offset: 0x0057C178
		public object GetObject(ManagedObjectType objType)
		{
			switch (objType)
			{
			case ManagedObjectType.FeatureManager:
				return new SPFeatureManager();
			case ManagedObjectType.ManagedCodeInterop:
				return new SPManagedCodeInterop();
			case ManagedObjectType.EventManager:
				return new SPEventManager();
			case ManagedObjectType.WorkflowAssociationIO:
				return new Microsoft.SharePoint.Workflow.SPWorkflowAssociationIO();
			case ManagedObjectType.SPPageParserNativeProvider:
				return new SPPageParserNativeProvider();
			case ManagedObjectType.CoordinatedStreamBufferFactory:
				return new SPCoordinatedStreamBufferFactory();
			case ManagedObjectType.SPSqlClient:
				return new SPSqlClient();
			default:
				throw new ArgumentException();
			}
		}
	}
}
