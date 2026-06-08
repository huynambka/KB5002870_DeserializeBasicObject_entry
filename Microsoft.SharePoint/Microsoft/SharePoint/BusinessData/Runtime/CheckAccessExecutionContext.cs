using System;
using System.ServiceModel;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036FD RID: 14077
	internal class CheckAccessExecutionContext
	{
		// Token: 0x0401A9A1 RID: 108961
		public IEntity thisEntity;

		// Token: 0x0401A9A2 RID: 108962
		public object[] defaultParameterInstances;

		// Token: 0x0401A9A3 RID: 108963
		public ITypeDescriptor returnTypeDescriptor;

		// Token: 0x0401A9A4 RID: 108964
		public ITypeDescriptor returnCollectionTypeDescriptor;

		// Token: 0x0401A9A5 RID: 108965
		public IParameter returnParameter;

		// Token: 0x0401A9A6 RID: 108966
		public IMethodInstance checkAccessMethodInstance;

		// Token: 0x0401A9A7 RID: 108967
		public IMethod checkAccessMethod;

		// Token: 0x0401A9A8 RID: 108968
		public IParameterCollection nonReturnParameters;

		// Token: 0x0401A9A9 RID: 108969
		public ISystemUtility dataSystemUtility;

		// Token: 0x0401A9AA RID: 108970
		public ILobSystemInstance lobSystemInstance;

		// Token: 0x0401A9AB RID: 108971
		public long effectiveRights;

		// Token: 0x0401A9AC RID: 108972
		public int index;

		// Token: 0x0401A9AD RID: 108973
		public AutoResetEvent signal;

		// Token: 0x0401A9AE RID: 108974
		public OperationContext operationContext;
	}
}
