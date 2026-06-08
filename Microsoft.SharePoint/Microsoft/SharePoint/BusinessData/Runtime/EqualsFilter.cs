using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003701 RID: 14081
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class EqualsFilter : UserInputFilter
	{
		// Token: 0x0602090A RID: 133386 RVA: 0x00B4DAF8 File Offset: 0x00B4BCF8
		public EqualsFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
		}

		// Token: 0x1700A604 RID: 42500
		// (get) Token: 0x0602090B RID: 133387 RVA: 0x00B4DB02 File Offset: 0x00B4BD02
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A605 RID: 42501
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

		// Token: 0x1700A606 RID: 42502
		// (get) Token: 0x0602090E RID: 133390 RVA: 0x00B4DB34 File Offset: 0x00B4BD34
		// (set) Token: 0x0602090F RID: 133391 RVA: 0x00B4DB5C File Offset: 0x00B4BD5C
		public object Value
		{
			get
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				return base[typeDescriptor];
			}
			set
			{
				if (value != null)
				{
					Type filterValueTypeDescriptorsType = this.GetFilterValueTypeDescriptorsType();
					foreach (ITypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
					{
						if (!filterValueTypeDescriptorsType.Equals(value.GetType()) && (!filterValueTypeDescriptorsType.IsGenericType || !filterValueTypeDescriptorsType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1") || !filterValueTypeDescriptorsType.GetGenericArguments()[0].Equals(value.GetType())))
						{
							throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EqualsFilter_cs0"), new object[]
							{
								filterValueTypeDescriptorsType.FullName,
								value.GetType().FullName
							}));
						}
						base[typeDescriptor] = value;
					}
				}
			}
		}
	}
}
