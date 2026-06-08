using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class UserInputFilter : FilterBase, IUserInputFilter, IFilter, IUserInputFilterInternal
{
	private Type filterValueType;

	public abstract int ValueCount { get; }

	public abstract object this[int index] { get; set; }

	protected UserInputFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd)
	{
		if (fd == null)
		{
			throw new ArgumentNullException("fd");
		}
		if (mi == null)
		{
			throw new ArgumentNullException("mi");
		}
		((IUserInputFilterInternal)this).SetFilterValues(MethodRuntime.Instance.CreateDefaultParameterInstances(mi.GetMethod(), mi));
	}

	void IUserInputFilterInternal.SetFilterValues(object[] parameterValues)
	{
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)base.FilterDescriptor.GetTypeDescriptors())
		{
			IParameter parameter = item.GetParameter();
			object obj = parameterValues[parameter.OrdinalNumber];
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			if (((IMetadataStruct)rootTypeDescriptor).Id == ((IMetadataStruct)item).Id)
			{
				base[item] = RuleInterpretingTypeReflector.GetParameterRootValue(item, obj);
			}
			else
			{
				base[item] = parameter.TypeReflector.Get(item, rootTypeDescriptor, obj);
			}
		}
	}

	public virtual Type GetFilterValueTypeDescriptorsType()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (filterValueType == null)
		{
			ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors).Count <= 0)
			{
				throw new InvalidMetadataObjectException((IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			filterValueType = ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0].GetParameter().TypeReflector.GetDotNetType(((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0]);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors).Count > 1)
			{
				foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptors)
				{
					if (filterValueType != item.GetParameter().TypeReflector.GetDotNetType(item))
					{
						throw new InvalidMetadataObjectException((IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
					}
				}
			}
		}
		return filterValueType;
	}

	public virtual Type GetValueType()
	{
		return GetFilterValueTypeDescriptorsType();
	}
}
