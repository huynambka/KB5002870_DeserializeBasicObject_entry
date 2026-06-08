using System;
using System.Reflection;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x0200363F RID: 13887
	internal interface ITypeDescriptorInternal
	{
		// Token: 0x06020402 RID: 132098
		ITypeDescriptorCollection GetTypeDescriptorsWithIdentifiers();

		// Token: 0x06020403 RID: 132099
		ITypeDescriptorCollection GetTypeDescriptorsRecursive();

		// Token: 0x06020404 RID: 132100
		ITypeDescriptorCollection GetTypeDescriptorsRecursive(Filter filterDelegate);

		// Token: 0x06020405 RID: 132101
		ITypeDescriptorCollection GetLeaves();

		// Token: 0x1700A50E RID: 42254
		// (get) Token: 0x06020406 RID: 132102
		// (set) Token: 0x06020407 RID: 132103
		MemberInfo ReflectionMemberInfo { get; set; }

		// Token: 0x1700A50F RID: 42255
		// (get) Token: 0x06020408 RID: 132104
		// (set) Token: 0x06020409 RID: 132105
		Type ResolvedType { get; set; }

		// Token: 0x1700A510 RID: 42256
		// (get) Token: 0x0602040A RID: 132106
		// (set) Token: 0x0602040B RID: 132107
		InterpretedRule[] Rules { get; set; }

		// Token: 0x1700A511 RID: 42257
		// (get) Token: 0x0602040C RID: 132108
		bool DoesChildrenContainRules { get; }
	}
}
