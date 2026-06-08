using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200372A RID: 14122
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class TypeDescriptorValueRepository
	{
		// Token: 0x06020AAB RID: 133803 RVA: 0x00B5839E File Offset: 0x00B5659E
		internal TypeDescriptorValueRepository(object value)
		{
			this.Value = value;
		}

		// Token: 0x1700A665 RID: 42597
		// (get) Token: 0x06020AAC RID: 133804 RVA: 0x00B583AD File Offset: 0x00B565AD
		// (set) Token: 0x06020AAD RID: 133805 RVA: 0x00B583B5 File Offset: 0x00B565B5
		internal object Value { get; private set; }

		// Token: 0x06020AAE RID: 133806 RVA: 0x00B583BE File Offset: 0x00B565BE
		internal virtual object GetValueForTypeDescriptor(TypeDescriptorPropertyValuePair tdProp)
		{
			return this.Value;
		}

		// Token: 0x06020AAF RID: 133807 RVA: 0x00B583C6 File Offset: 0x00B565C6
		internal virtual void CollectValueFromTypeDescriptor(TypeDescriptorPropertyValuePair tdProp, object tdValue)
		{
			this.Value = tdValue;
		}
	}
}
