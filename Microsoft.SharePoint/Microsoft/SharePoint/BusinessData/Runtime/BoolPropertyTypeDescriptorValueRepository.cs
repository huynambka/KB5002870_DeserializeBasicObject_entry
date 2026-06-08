using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200372B RID: 14123
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class BoolPropertyTypeDescriptorValueRepository : TypeDescriptorValueRepository
	{
		// Token: 0x06020AB0 RID: 133808 RVA: 0x00B583CF File Offset: 0x00B565CF
		internal BoolPropertyTypeDescriptorValueRepository(object value)
			: base(value)
		{
		}

		// Token: 0x06020AB1 RID: 133809 RVA: 0x00B583D8 File Offset: 0x00B565D8
		internal override object GetValueForTypeDescriptor(TypeDescriptorPropertyValuePair tdProp)
		{
			if (this.IsPropertyValueTrue(tdProp))
			{
				return base.GetValueForTypeDescriptor(tdProp);
			}
			return null;
		}

		// Token: 0x06020AB2 RID: 133810 RVA: 0x00B583EC File Offset: 0x00B565EC
		internal override void CollectValueFromTypeDescriptor(TypeDescriptorPropertyValuePair tdProp, object tdValue)
		{
			if (this.IsPropertyValueTrue(tdProp))
			{
				base.CollectValueFromTypeDescriptor(tdProp, tdValue);
			}
		}

		// Token: 0x06020AB3 RID: 133811 RVA: 0x00B58400 File Offset: 0x00B56600
		private bool IsPropertyValueTrue(TypeDescriptorPropertyValuePair tdProp)
		{
			bool? flag = null;
			flag = tdProp.PropertyValue as bool?;
			return flag != null && flag.Value;
		}
	}
}
