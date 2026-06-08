using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200370F RID: 14095
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class LimitFilter : UserInputFilter
	{
		// Token: 0x060209BA RID: 133562 RVA: 0x00B53128 File Offset: 0x00B51328
		public LimitFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LimitFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			if (fd == null)
			{
				throw new ArgumentNullException("fd");
			}
			if (mi == null)
			{
				throw new ArgumentNullException("mi");
			}
		}

		// Token: 0x1700A627 RID: 42535
		// (get) Token: 0x060209BB RID: 133563 RVA: 0x00B531BA File Offset: 0x00B513BA
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A628 RID: 42536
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
				try
				{
					this.Value = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				}
				catch (OverflowException)
				{
					IMethod method = base.FilterDescriptor.GetMethod();
					IDataClass dataClass = method.GetDataClass();
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Filter_UInt32Exceeded"), new object[]
					{
						base.FilterDescriptor.Name,
						method.Name,
						dataClass.Name,
						dataClass.Namespace
					}));
				}
			}
		}

		// Token: 0x060209BE RID: 133566 RVA: 0x00B5327C File Offset: 0x00B5147C
		public override Type GetValueType()
		{
			return typeof(uint);
		}

		// Token: 0x1700A629 RID: 42537
		// (get) Token: 0x060209BF RID: 133567 RVA: 0x00B53288 File Offset: 0x00B51488
		// (set) Token: 0x060209C0 RID: 133568 RVA: 0x00B53304 File Offset: 0x00B51504
		public uint Value
		{
			get
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				object obj = base[typeDescriptor];
				if (obj != null)
				{
					try
					{
						return uint.Parse(obj.ToString(), NumberFormatInfo.InvariantInfo);
					}
					catch (FormatException ex)
					{
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LimitFilter_cs1"), ex, base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
					}
					return 0U;
				}
				return 0U;
			}
			set
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				Type type = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					type = type.GetGenericArguments()[0];
				}
				try
				{
					if (type.Equals(typeof(short)))
					{
						base[typeDescriptor] = Convert.ToInt16(value);
					}
					else if (type.Equals(typeof(int)))
					{
						base[typeDescriptor] = Convert.ToInt32(value);
					}
					else if (type.Equals(typeof(long)))
					{
						base[typeDescriptor] = Convert.ToInt64(value);
					}
					else if (type.Equals(typeof(ushort)))
					{
						base[typeDescriptor] = Convert.ToUInt16(value);
					}
					else if (type.Equals(typeof(uint)))
					{
						base[typeDescriptor] = Convert.ToUInt32(value);
					}
					else if (type.Equals(typeof(ulong)))
					{
						base[typeDescriptor] = Convert.ToUInt64(value);
					}
					else if (type.Equals(typeof(byte)))
					{
						base[typeDescriptor] = Convert.ToByte(value);
					}
					else if (type.Equals(typeof(char)))
					{
						base[typeDescriptor] = Convert.ToChar(value);
					}
					else if (type.Equals(typeof(decimal)))
					{
						base[typeDescriptor] = Convert.ToDecimal(value);
					}
					else if (type.Equals(typeof(double)))
					{
						base[typeDescriptor] = Convert.ToDouble(value);
					}
					else if (type.Equals(typeof(sbyte)))
					{
						base[typeDescriptor] = Convert.ToSByte(value);
					}
					else
					{
						if (!type.Equals(typeof(float)))
						{
							throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LimitFilter_cs2"), new object[] { type.FullName }));
						}
						base[typeDescriptor] = Convert.ToSingle(value);
					}
				}
				catch (InvalidCastException ex)
				{
					throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LimitFilter_cs3"), new object[] { value.GetType().FullName }), ex);
				}
			}
		}
	}
}
