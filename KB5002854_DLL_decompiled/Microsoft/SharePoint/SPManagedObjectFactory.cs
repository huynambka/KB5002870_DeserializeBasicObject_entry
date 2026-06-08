using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADF24-C265-11d0-BCED-00A0C90AB50F")]
internal class SPManagedObjectFactory : ISPManagedObjectFactory
{
	public object GetObject(ManagedObjectType objType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		return (objType - 1) switch
		{
			0 => new SPFeatureManager(), 
			1 => new SPManagedCodeInterop(), 
			2 => new SPEventManager(), 
			3 => new SPWorkflowAssociationIO(), 
			4 => new SPPageParserNativeProvider(), 
			5 => new SPCoordinatedStreamBufferFactory(), 
			6 => new SPSqlClient(), 
			_ => throw new ArgumentException(), 
		};
	}
}
