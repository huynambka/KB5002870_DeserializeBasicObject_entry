using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RangeFilter : UserInputFilter
{
	private static string minPropertyName = "Min";

	private static string maxPropertyName = "Max";

	public object Min
	{
		get
		{
			ITypeDescriptor minTypeDescriptor = GetMinTypeDescriptor();
			return base[minTypeDescriptor];
		}
		set
		{
			ITypeDescriptor minTypeDescriptor = GetMinTypeDescriptor();
			base[minTypeDescriptor] = value;
		}
	}

	public object Max
	{
		get
		{
			ITypeDescriptor maxTypeDescriptor = GetMaxTypeDescriptor();
			return base[maxTypeDescriptor];
		}
		set
		{
			ITypeDescriptor maxTypeDescriptor = GetMaxTypeDescriptor();
			base[maxTypeDescriptor] = value;
		}
	}

	public override int ValueCount => 2;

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
				return Max;
			}
			return Min;
		}
		set
		{
			if (index != 0 && index != 1)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			switch (index)
			{
			case 0:
				Min = value;
				break;
			case 1:
				Max = value;
				break;
			default:
				throw new InvalidProgramException();
			}
		}
	}

	public RangeFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs0"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
	}

	public override Type GetValueType()
	{
		return typeof(object);
	}

	protected virtual ITypeDescriptor GetMinTypeDescriptor()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
		if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors).Count != 2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs1"), new object[1] { ((IMetadataStruct)base.FilterDescriptor).Id }));
		}
		ITypeDescriptor val = null;
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0]).GetProperties()).ContainsKey(minPropertyName) && !((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0]).GetProperties()).ContainsKey(maxPropertyName))
		{
			return ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0];
		}
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[1]).GetProperties()).ContainsKey(minPropertyName) && !((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[1]).GetProperties()).ContainsKey(maxPropertyName))
		{
			return ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[1];
		}
		throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs2"));
	}

	protected virtual ITypeDescriptor GetMaxTypeDescriptor()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
		if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors).Count != 2)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs1"), new object[1] { ((IMetadataStruct)base.FilterDescriptor).Id }));
		}
		ITypeDescriptor val = null;
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0]).GetProperties()).ContainsKey(maxPropertyName) && !((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0]).GetProperties()).ContainsKey(minPropertyName))
		{
			return ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0];
		}
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[1]).GetProperties()).ContainsKey(maxPropertyName) && !((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[1]).GetProperties()).ContainsKey(minPropertyName))
		{
			return ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[1];
		}
		throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_RangeFilter_cs2"));
	}
}
