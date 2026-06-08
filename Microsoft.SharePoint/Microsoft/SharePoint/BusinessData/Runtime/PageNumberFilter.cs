using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003715 RID: 14101
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class PageNumberFilter : UserInputFilter
	{
		// Token: 0x060209E5 RID: 133605 RVA: 0x00B53FEC File Offset: 0x00B521EC
		public PageNumberFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_BadTDCount"), new object[]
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

		// Token: 0x1700A631 RID: 42545
		// (get) Token: 0x060209E6 RID: 133606 RVA: 0x00B5407E File Offset: 0x00B5227E
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A632 RID: 42546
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

		// Token: 0x060209E9 RID: 133609 RVA: 0x00B54140 File Offset: 0x00B52340
		public override Type GetValueType()
		{
			return typeof(uint);
		}

		// Token: 0x1700A633 RID: 42547
		// (get) Token: 0x060209EA RID: 133610 RVA: 0x00B5414C File Offset: 0x00B5234C
		// (set) Token: 0x060209EB RID: 133611 RVA: 0x00B541C8 File Offset: 0x00B523C8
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
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_CantWorkWithNonNumbers"), ex, base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
					}
					return 0U;
				}
				return 0U;
			}
			set
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				try
				{
					if (dotNetType.Equals(typeof(short)))
					{
						base[typeDescriptor] = Convert.ToInt16(value);
					}
					else if (dotNetType.Equals(typeof(int)))
					{
						base[typeDescriptor] = Convert.ToInt32(value);
					}
					else if (dotNetType.Equals(typeof(long)))
					{
						base[typeDescriptor] = Convert.ToInt64(value);
					}
					else if (dotNetType.Equals(typeof(ushort)))
					{
						base[typeDescriptor] = Convert.ToUInt16(value);
					}
					else if (dotNetType.Equals(typeof(uint)))
					{
						base[typeDescriptor] = Convert.ToUInt32(value);
					}
					else if (dotNetType.Equals(typeof(ulong)))
					{
						base[typeDescriptor] = Convert.ToUInt64(value);
					}
					else if (dotNetType.Equals(typeof(byte)))
					{
						base[typeDescriptor] = Convert.ToByte(value);
					}
					else if (dotNetType.Equals(typeof(char)))
					{
						base[typeDescriptor] = Convert.ToChar(value);
					}
					else if (dotNetType.Equals(typeof(decimal)))
					{
						base[typeDescriptor] = Convert.ToDecimal(value);
					}
					else if (dotNetType.Equals(typeof(double)))
					{
						base[typeDescriptor] = Convert.ToDouble(value);
					}
					else if (dotNetType.Equals(typeof(sbyte)))
					{
						base[typeDescriptor] = Convert.ToSByte(value);
					}
					else
					{
						if (!dotNetType.Equals(typeof(float)))
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_NotANumber"), new object[] { dotNetType.FullName }));
						}
						base[typeDescriptor] = Convert.ToSingle(value);
					}
				}
				catch (InvalidCastException ex)
				{
					throw new InvalidCastException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_CantGetWholeNumber"), new object[] { value.GetType().FullName }), ex);
				}
			}
		}
	}
}
