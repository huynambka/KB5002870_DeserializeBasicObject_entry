using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class PageNumberFilter : UserInputFilter
{
	public override int ValueCount => 1;

	public override object this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return Value;
		}
		set
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			try
			{
				Value = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			}
			catch (OverflowException)
			{
				IMethod method = base.FilterDescriptor.GetMethod();
				IDataClass dataClass = method.GetDataClass();
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Filter_UInt32Exceeded"), ((IMetadataStruct)base.FilterDescriptor).Name, ((IMetadataStruct)method).Name, ((IMetadataStruct)dataClass).Name, dataClass.Namespace));
			}
		}
	}

	public uint Value
	{
		get
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			ITypeDescriptor typeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			object obj = base[typeDescriptor];
			if (obj != null)
			{
				try
				{
					return uint.Parse(obj.ToString(), NumberFormatInfo.InvariantInfo);
				}
				catch (FormatException ex)
				{
					throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_CantWorkWithNonNumbers"), (Exception)ex, (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
				}
			}
			return 0u;
		}
		set
		{
			ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			Type dotNetType = val.GetParameter().TypeReflector.GetDotNetType(val);
			try
			{
				if (dotNetType.Equals(typeof(short)))
				{
					base[val] = Convert.ToInt16(value);
					return;
				}
				if (dotNetType.Equals(typeof(int)))
				{
					base[val] = Convert.ToInt32(value);
					return;
				}
				if (dotNetType.Equals(typeof(long)))
				{
					base[val] = Convert.ToInt64(value);
					return;
				}
				if (dotNetType.Equals(typeof(ushort)))
				{
					base[val] = Convert.ToUInt16(value);
					return;
				}
				if (dotNetType.Equals(typeof(uint)))
				{
					base[val] = Convert.ToUInt32(value);
					return;
				}
				if (dotNetType.Equals(typeof(ulong)))
				{
					base[val] = Convert.ToUInt64(value);
					return;
				}
				if (dotNetType.Equals(typeof(byte)))
				{
					base[val] = Convert.ToByte(value);
					return;
				}
				if (dotNetType.Equals(typeof(char)))
				{
					base[val] = Convert.ToChar(value);
					return;
				}
				if (dotNetType.Equals(typeof(decimal)))
				{
					base[val] = Convert.ToDecimal(value);
					return;
				}
				if (dotNetType.Equals(typeof(double)))
				{
					base[val] = Convert.ToDouble(value);
					return;
				}
				if (dotNetType.Equals(typeof(sbyte)))
				{
					base[val] = Convert.ToSByte(value);
					return;
				}
				if (dotNetType.Equals(typeof(float)))
				{
					base[val] = Convert.ToSingle(value);
					return;
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_NotANumber"), new object[1] { dotNetType.FullName }));
			}
			catch (InvalidCastException innerException)
			{
				throw new InvalidCastException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_CantGetWholeNumber"), new object[1] { value.GetType().FullName }), innerException);
			}
		}
	}

	public PageNumberFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PageNumberFilter_BadTDCount"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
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

	public override Type GetValueType()
	{
		return typeof(uint);
	}
}
