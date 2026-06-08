using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x0200368E RID: 13966
	internal interface IDynamicMetadataProvider
	{
		// Token: 0x0602060F RID: 132623
		IAccessControlList GetAccessControlList(AccessControlledMetadataObject accessControlledMetadataObject);

		// Token: 0x06020610 RID: 132624
		NamedPropertyDictionary GetProperties(MetadataObject metadataObject);

		// Token: 0x06020611 RID: 132625
		LocalizedNameDictionary GetLocalizedNames(MetadataObject metadataObject);

		// Token: 0x06020612 RID: 132626
		NamedLobSystemInstanceDictionary GetLobSystemInstances(LobSystem lobSystem);

		// Token: 0x06020613 RID: 132627
		LobSystem GetLobSystem(LobSystemInstance lobSystemInstance);

		// Token: 0x06020614 RID: 132628
		NamespacedEntityDictionaryDictionary GetEntities(LobSystem lobSystem);

		// Token: 0x06020615 RID: 132629
		NamespacedDataClassDictionaryDictionary GetDataClasses(LobSystem lobSystem);

		// Token: 0x06020616 RID: 132630
		LobSystem GetLobSystem(DataClass dataClass);

		// Token: 0x06020617 RID: 132631
		NamedActionDictionary GetActions(DataClass entity);

		// Token: 0x06020618 RID: 132632
		NamedActionParameterDictionary GetActionParameters(Action action);

		// Token: 0x06020619 RID: 132633
		IdentifierCollection GetIdentifiers(Entity entity);

		// Token: 0x0602061A RID: 132634
		NamedMethodDictionary GetMethods(DataClass dataClass);

		// Token: 0x0602061B RID: 132635
		NamedMethodInstanceDictionary GetMethodInstances(Method method);

		// Token: 0x0602061C RID: 132636
		TypeDescriptor GetReturnTypeDescriptor(MethodInstance methodInstance);

		// Token: 0x0602061D RID: 132637
		FilterDescriptorCollection GetFilterDescriptors(Method method);

		// Token: 0x0602061E RID: 132638
		FilterDescriptorCollection GetSystemFilterDescriptors(Method method);

		// Token: 0x0602061F RID: 132639
		FilterDescriptorCollection GetAllFilterDescriptors(Method method);

		// Token: 0x06020620 RID: 132640
		TypeDescriptorCollection GetFilterDescriptorTypeDescriptors(FilterDescriptor filterDescriptor);

		// Token: 0x06020621 RID: 132641
		ParameterCollection GetParameters(Method method);

		// Token: 0x06020622 RID: 132642
		TypeDescriptorCollection GetChildTypeDescriptors(TypeDescriptor typeDescriptor);

		// Token: 0x06020623 RID: 132643
		IDictionary<long, object> GetDefaultValues(TypeDescriptor typeDescriptor);
	}
}
