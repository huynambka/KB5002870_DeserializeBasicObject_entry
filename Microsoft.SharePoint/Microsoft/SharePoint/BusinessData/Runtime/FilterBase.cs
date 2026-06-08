using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E7 RID: 14055
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class FilterBase : MarshalByRefObject, IFilter
	{
		// Token: 0x0602082A RID: 133162 RVA: 0x00B42A18 File Offset: 0x00B40C18
		protected FilterBase(IFilterDescriptor fd)
		{
			this.filterDescriptor = fd;
			this.name = fd.Name;
			this.filterValuesByTypeDescriptor = new Dictionary<ITypeDescriptor, object>(new FilterBase.TypeDescriptorEqualityComparer());
		}

		// Token: 0x1700A5E3 RID: 42467
		// (get) Token: 0x0602082B RID: 133163 RVA: 0x00B42A43 File Offset: 0x00B40C43
		public bool ContainsLocalizedDisplayName
		{
			get
			{
				return this.filterDescriptor.ContainsLocalizedDisplayName();
			}
		}

		// Token: 0x1700A5E4 RID: 42468
		// (get) Token: 0x0602082C RID: 133164 RVA: 0x00B42A50 File Offset: 0x00B40C50
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700A5E5 RID: 42469
		// (get) Token: 0x0602082D RID: 133165 RVA: 0x00B42A58 File Offset: 0x00B40C58
		public string LocalizedDisplayName
		{
			get
			{
				return this.filterDescriptor.GetLocalizedDisplayName();
			}
		}

		// Token: 0x1700A5E6 RID: 42470
		// (get) Token: 0x0602082E RID: 133166 RVA: 0x00B42A65 File Offset: 0x00B40C65
		public IFilterDescriptor FilterDescriptor
		{
			get
			{
				return this.filterDescriptor;
			}
		}

		// Token: 0x1700A5E7 RID: 42471
		internal object this[ITypeDescriptor typeDescriptor]
		{
			get
			{
				if (this.filterValuesByTypeDescriptor.ContainsKey(typeDescriptor))
				{
					return this.filterValuesByTypeDescriptor[typeDescriptor];
				}
				ULS.SendTraceTag(2471686U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The TypeDescriptor Id does not belong to the Filter.");
				throw new ArgumentOutOfRangeException("typeDescriptorId", "typeDescriptorId", Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorIdError"));
			}
			set
			{
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if ((value != null && dotNetType.IsAssignableFrom(value.GetType())) || (value == null && !typeof(ValueType).IsAssignableFrom(dotNetType)) || (value == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
				{
					this.filterValuesByTypeDescriptor[typeDescriptor] = value;
					return;
				}
				if (value == null)
				{
					throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterBase_BadTypeNull"), new object[] { dotNetType.FullName }));
				}
				throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterBase_BadType"), new object[]
				{
					value,
					value.GetType().FullName,
					dotNetType.FullName
				}));
			}
		}

		// Token: 0x1700A5E8 RID: 42472
		// (get) Token: 0x06020831 RID: 133169 RVA: 0x00B42BBF File Offset: 0x00B40DBF
		internal int FilterValuesTDCount
		{
			get
			{
				if (this.filterValuesByTypeDescriptor.Count != 0)
				{
					return this.filterValuesByTypeDescriptor.Count;
				}
				return this.FilterDescriptor.GetTypeDescriptors().Count;
			}
		}

		// Token: 0x0401A94E RID: 108878
		[NonSerialized]
		private IFilterDescriptor filterDescriptor;

		// Token: 0x0401A94F RID: 108879
		private string name;

		// Token: 0x0401A950 RID: 108880
		[NonSerialized]
		private IDictionary<ITypeDescriptor, object> filterValuesByTypeDescriptor;

		// Token: 0x020036E8 RID: 14056
		private class TypeDescriptorEqualityComparer : IEqualityComparer<ITypeDescriptor>
		{
			// Token: 0x06020832 RID: 133170 RVA: 0x00B42BEA File Offset: 0x00B40DEA
			public bool Equals(ITypeDescriptor x, ITypeDescriptor y)
			{
				return (x == null && y == null) || (y != null && x != null && x.Id == y.Id);
			}

			// Token: 0x06020833 RID: 133171 RVA: 0x00B42C0C File Offset: 0x00B40E0C
			public int GetHashCode(ITypeDescriptor obj)
			{
				if (obj == null)
				{
					return 0;
				}
				return obj.Id.GetHashCode();
			}
		}
	}
}
