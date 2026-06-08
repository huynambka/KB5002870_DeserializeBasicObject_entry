using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200370A RID: 14090
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class InputFilter : UserInputFilter
	{
		// Token: 0x060209A0 RID: 133536 RVA: 0x00B52674 File Offset: 0x00B50874
		public InputFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
		}

		// Token: 0x1700A61E RID: 42526
		// (get) Token: 0x060209A1 RID: 133537 RVA: 0x00B5267E File Offset: 0x00B5087E
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A61F RID: 42527
		public override object this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.Value;
			}
			set
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.Value = value;
			}
		}

		// Token: 0x1700A620 RID: 42528
		// (get) Token: 0x060209A4 RID: 133540 RVA: 0x00B526B0 File Offset: 0x00B508B0
		// (set) Token: 0x060209A5 RID: 133541 RVA: 0x00B526D8 File Offset: 0x00B508D8
		public object Value
		{
			get
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				return base[typeDescriptor];
			}
			set
			{
				foreach (ITypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
				{
					base[typeDescriptor] = value;
				}
			}
		}
	}
}
