using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SortingFilter : UserInputFilter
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
				Value = Convert.ToString(value, CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				IMethod method = base.FilterDescriptor.GetMethod();
				IDataClass dataClass = method.GetDataClass();
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterBase_BadType"), ((IMetadataStruct)base.FilterDescriptor).Name, ((IMetadataStruct)method).Name, ((IMetadataStruct)dataClass).Name, dataClass.Namespace));
			}
		}
	}

	public object Value
	{
		get
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			ITypeDescriptor typeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			object obj = base[typeDescriptor];
			string text = obj as string;
			if (text != null || obj == null)
			{
				return text;
			}
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs1"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
		set
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && !(value is string))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_SortingFilter_NonStringValue"), "value");
			}
			ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			Type dotNetType = val.GetParameter().TypeReflector.GetDotNetType(val);
			if (dotNetType.Equals(typeof(string)))
			{
				ValidateSortableField(value);
				base[val] = value;
				return;
			}
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs2"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
	}

	public SortingFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs0"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		if (fd == null)
		{
			throw new ArgumentNullException("fd");
		}
		if (!((IReadOnlyCollection<ITypeDescriptor>)(object)fd.GetTypeDescriptors())[0].IsSortInput)
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs4"), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		if (mi == null)
		{
			throw new ArgumentNullException("mi");
		}
		ValidateSortableField(Value);
	}

	public override Type GetValueType()
	{
		return typeof(string);
	}

	private void ValidateSortableField(object value)
	{
		if (value == null)
		{
			return;
		}
		ITypeDescriptorCollection returnFieldsTypeDescriptors = GetReturnFieldsTypeDescriptors();
		List<SortingUtils.SortType> listOfSortTypesFromXml = SortingUtils.GetListOfSortTypesFromXml(value.ToString());
		if (listOfSortTypesFromXml == null || listOfSortTypesFromXml.Count <= 0)
		{
			return;
		}
		foreach (SortingUtils.SortType item in listOfSortTypesFromXml)
		{
			if (!IsSortableParameterInEntity(returnFieldsTypeDescriptors, item.ColumnName))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SortingFilter_NonSortableField"), new object[2]
				{
					((IMetadataStruct)base.FilterDescriptor.GetMethod()).Name,
					item.ColumnName
				}));
			}
		}
	}

	private ITypeDescriptorCollection GetReturnFieldsTypeDescriptors()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		ITypeDescriptorCollection result = null;
		IMethod method = base.FilterDescriptor.GetMethod();
		IParameterCollection parameters = method.GetParameters();
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction == 4)
			{
				result = GetChildDescriptors(item.GetRootTypeDescriptor());
				break;
			}
		}
		return result;
	}

	private static ITypeDescriptorCollection GetChildDescriptors(ITypeDescriptor rootTypeDescr)
	{
		ITypeDescriptorCollection result = null;
		if (rootTypeDescr != null)
		{
			ITypeDescriptor val = rootTypeDescr;
			if (rootTypeDescr.IsCollection)
			{
				ITypeDescriptorCollection childTypeDescriptors = rootTypeDescr.GetChildTypeDescriptors();
				val = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
			}
			result = val.GetChildTypeDescriptors();
		}
		return result;
	}

	private bool IsSortableParameterInEntity(ITypeDescriptorCollection returnFieldsTypeDescriptors, string fieldName)
	{
		if (returnFieldsTypeDescriptors != null && ((IReadOnlyCollection<ITypeDescriptor>)(object)returnFieldsTypeDescriptors).Count > 0)
		{
			foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)returnFieldsTypeDescriptors)
			{
				if (!string.Equals(((IMetadataStruct)item).Name, fieldName, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				INamedPropertyDictionary properties = ((IMetadataObject)item).GetProperties();
				if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Sortable"))
				{
					bool result = false;
					if (!bool.TryParse(((IReadOnlyDictionary<string, object>)(object)properties)["Sortable"].ToString(), out result))
					{
						return false;
					}
					return result;
				}
				return false;
			}
		}
		return false;
	}
}
