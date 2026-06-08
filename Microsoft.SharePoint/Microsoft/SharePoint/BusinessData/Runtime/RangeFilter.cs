using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003719 RID: 14105
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class RangeFilter : UserInputFilter
	{
		// Token: 0x060209F5 RID: 133621 RVA: 0x00B546D8 File Offset: 0x00B528D8
		public RangeFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			if (base.FilterValuesTDCount != 2)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
		}

		// Token: 0x1700A635 RID: 42549
		// (get) Token: 0x060209F6 RID: 133622 RVA: 0x00B54750 File Offset: 0x00B52950
		// (set) Token: 0x060209F7 RID: 133623 RVA: 0x00B5476C File Offset: 0x00B5296C
		public object Min
		{
			get
			{
				ITypeDescriptor minTypeDescriptor = this.GetMinTypeDescriptor();
				return base[minTypeDescriptor];
			}
			set
			{
				ITypeDescriptor minTypeDescriptor = this.GetMinTypeDescriptor();
				base[minTypeDescriptor] = value;
			}
		}

		// Token: 0x1700A636 RID: 42550
		// (get) Token: 0x060209F8 RID: 133624 RVA: 0x00B54788 File Offset: 0x00B52988
		// (set) Token: 0x060209F9 RID: 133625 RVA: 0x00B547A4 File Offset: 0x00B529A4
		public object Max
		{
			get
			{
				ITypeDescriptor maxTypeDescriptor = this.GetMaxTypeDescriptor();
				return base[maxTypeDescriptor];
			}
			set
			{
				ITypeDescriptor maxTypeDescriptor = this.GetMaxTypeDescriptor();
				base[maxTypeDescriptor] = value;
			}
		}

		// Token: 0x1700A637 RID: 42551
		// (get) Token: 0x060209FA RID: 133626 RVA: 0x00B547C0 File Offset: 0x00B529C0
		public override int ValueCount
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060209FB RID: 133627 RVA: 0x00B547C3 File Offset: 0x00B529C3
		public override Type GetValueType()
		{
			return typeof(object);
		}

		// Token: 0x1700A638 RID: 42552
		public override object this[int index]
		{
			get
			{
				if (index != 0 && index != 1)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index != 0)
				{
					return this.Max;
				}
				return this.Min;
			}
			set
			{
				if (index != 0 && index != 1)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index == 0)
				{
					this.Min = value;
					return;
				}
				if (index == 1)
				{
					this.Max = value;
					return;
				}
				throw new InvalidProgramException();
			}
		}

		// Token: 0x060209FE RID: 133630 RVA: 0x00B54824 File Offset: 0x00B52A24
		protected virtual ITypeDescriptor GetMinTypeDescriptor()
		{
			ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
			if (typeDescriptors.Count != 2)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs1"), new object[] { base.FilterDescriptor.Id }));
			}
			ITypeDescriptor typeDescriptor;
			if (typeDescriptors[0].GetProperties().ContainsKey(RangeFilter.minPropertyName) && !typeDescriptors[0].GetProperties().ContainsKey(RangeFilter.maxPropertyName))
			{
				typeDescriptor = typeDescriptors[0];
			}
			else
			{
				if (!typeDescriptors[1].GetProperties().ContainsKey(RangeFilter.minPropertyName) || typeDescriptors[1].GetProperties().ContainsKey(RangeFilter.maxPropertyName))
				{
					throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs2"));
				}
				typeDescriptor = typeDescriptors[1];
			}
			return typeDescriptor;
		}

		// Token: 0x060209FF RID: 133631 RVA: 0x00B5490C File Offset: 0x00B52B0C
		protected virtual ITypeDescriptor GetMaxTypeDescriptor()
		{
			ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
			if (typeDescriptors.Count != 2)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs1"), new object[] { base.FilterDescriptor.Id }));
			}
			ITypeDescriptor typeDescriptor;
			if (typeDescriptors[0].GetProperties().ContainsKey(RangeFilter.maxPropertyName) && !typeDescriptors[0].GetProperties().ContainsKey(RangeFilter.minPropertyName))
			{
				typeDescriptor = typeDescriptors[0];
			}
			else
			{
				if (!typeDescriptors[1].GetProperties().ContainsKey(RangeFilter.maxPropertyName) || typeDescriptors[1].GetProperties().ContainsKey(RangeFilter.minPropertyName))
				{
					throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs2"));
				}
				typeDescriptor = typeDescriptors[1];
			}
			return typeDescriptor;
		}

		// Token: 0x0401A9E7 RID: 109031
		private static string minPropertyName = "Min";

		// Token: 0x0401A9E8 RID: 109032
		private static string maxPropertyName = "Max";
	}
}
