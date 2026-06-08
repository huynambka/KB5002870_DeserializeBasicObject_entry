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
	// Token: 0x020036F4 RID: 14068
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class ComparisonFilter : UserInputFilter
	{
		// Token: 0x06020874 RID: 133236 RVA: 0x00B440CC File Offset: 0x00B422CC
		public ComparisonFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			if (fd == null)
			{
				throw new ArgumentNullException("fd");
			}
			INamedPropertyDictionary properties = fd.GetProperties();
			if (!properties.ContainsKey("Comparator") || properties["Comparator"] == null)
			{
				return;
			}
			string text = properties["Comparator"] as string;
			if (text != null)
			{
				if (text.Equals("=") || text.Equals("==") || text.StartsWith("equal", StringComparison.OrdinalIgnoreCase))
				{
					this.comparator = ComparisonFilter.Comparator.Equals;
					return;
				}
				if (text.Equals("!=") || text.Equals("<>") || text.StartsWith("notequal", StringComparison.OrdinalIgnoreCase))
				{
					this.comparator = ComparisonFilter.Comparator.NotEquals;
					return;
				}
				if (text.Equals(">=") || text.StartsWith("greaterthanequal", StringComparison.OrdinalIgnoreCase))
				{
					this.comparator = ComparisonFilter.Comparator.GreaterThanEquals;
					return;
				}
				if (text.Equals(">") || text.StartsWith("greaterthan", StringComparison.OrdinalIgnoreCase))
				{
					this.comparator = ComparisonFilter.Comparator.GreaterThan;
					return;
				}
				if (text.Equals("<=") || text.StartsWith("lessthanequal", StringComparison.OrdinalIgnoreCase) || text.StartsWith("lesserthanequal", StringComparison.OrdinalIgnoreCase))
				{
					this.comparator = ComparisonFilter.Comparator.LessThanEquals;
					return;
				}
				if (text.Equals("<") || text.StartsWith("lessthan", StringComparison.OrdinalIgnoreCase) || text.StartsWith("lesserthan", StringComparison.OrdinalIgnoreCase))
				{
					this.comparator = ComparisonFilter.Comparator.LessThan;
					return;
				}
				throw new InvalidMetadataPropertyException("Comparator", fd.Name, fd.GetType(), ExceptionHelper.Instance);
			}
			else
			{
				ComparisonFilter.Comparator? comparator = properties["Comparator"] as ComparisonFilter.Comparator?;
				if (comparator != null)
				{
					this.comparator = comparator.Value;
					return;
				}
				throw new InvalidMetadataPropertyException("Comparator", fd.Name, fd.GetType(), ExceptionHelper.Instance);
			}
		}

		// Token: 0x1700A5F8 RID: 42488
		// (get) Token: 0x06020875 RID: 133237 RVA: 0x00B4429A File Offset: 0x00B4249A
		public virtual ComparisonFilter.Comparator Operator
		{
			get
			{
				return this.comparator;
			}
		}

		// Token: 0x1700A5F9 RID: 42489
		// (get) Token: 0x06020876 RID: 133238 RVA: 0x00B442A2 File Offset: 0x00B424A2
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A5FA RID: 42490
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

		// Token: 0x1700A5FB RID: 42491
		// (get) Token: 0x06020879 RID: 133241 RVA: 0x00B442D4 File Offset: 0x00B424D4
		// (set) Token: 0x0602087A RID: 133242 RVA: 0x00B442FC File Offset: 0x00B424FC
		public virtual object Value
		{
			get
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				return base[typeDescriptor];
			}
			set
			{
				Type filterValueTypeDescriptorsType = this.GetFilterValueTypeDescriptorsType();
				foreach (ITypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
				{
					if ((value != null && filterValueTypeDescriptorsType.IsAssignableFrom(value.GetType())) || (value == null && (!filterValueTypeDescriptorsType.IsValueType || (filterValueTypeDescriptorsType.IsGenericType && filterValueTypeDescriptorsType.GetGenericTypeDefinition().Equals(typeof(Nullable<>))))))
					{
						base[typeDescriptor] = value;
					}
					else
					{
						bool flag = FieldValueHelpers.IsTypeCsomConversionValid(value, filterValueTypeDescriptorsType);
						if (flag)
						{
							base[typeDescriptor] = FieldValueHelpers.ChangeCsomDataType(value, filterValueTypeDescriptorsType);
						}
						if (!flag)
						{
							throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EqualsFilter_cs0"), new object[]
							{
								filterValueTypeDescriptorsType.FullName,
								value.GetType().FullName
							}));
						}
					}
				}
			}
		}

		// Token: 0x0401A979 RID: 108921
		public const string ComparatorPropertyName = "Comparator";

		// Token: 0x0401A97A RID: 108922
		private ComparisonFilter.Comparator comparator;

		// Token: 0x020036F5 RID: 14069
		public enum Comparator
		{
			// Token: 0x0401A97C RID: 108924
			Equals,
			// Token: 0x0401A97D RID: 108925
			NotEquals,
			// Token: 0x0401A97E RID: 108926
			GreaterThan,
			// Token: 0x0401A97F RID: 108927
			LessThan,
			// Token: 0x0401A980 RID: 108928
			GreaterThanEquals,
			// Token: 0x0401A981 RID: 108929
			LessThanEquals
		}
	}
}
