using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class InputOutputFilter : FilterBase, IInputOutputFilter, IUserInputFilter, IOutputFilter, IFilter, IUserInputFilterInternal
{
	private List<ITypeDescriptor> inputTypeDescriptors;

	private ITypeDescriptor outputTypeDescriptor;

	private object outputRootAdapterObject;

	public ITypeDescriptor OutputTypeDescriptor => outputTypeDescriptor;

	public object Value
	{
		get
		{
			IParameter parameter = outputTypeDescriptor.GetParameter();
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			if (((IMetadataStruct)rootTypeDescriptor).Id == ((IMetadataStruct)outputTypeDescriptor).Id)
			{
				return RuleInterpretingTypeReflector.GetParameterRootValue(rootTypeDescriptor, outputRootAdapterObject);
			}
			return parameter.TypeReflector.Get(outputTypeDescriptor, rootTypeDescriptor, outputRootAdapterObject);
		}
	}

	public int ValueCount => 1;

	public object this[int index]
	{
		get
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return base[inputTypeDescriptors[0]];
		}
		set
		{
			if (index != 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			foreach (ITypeDescriptor inputTypeDescriptor in inputTypeDescriptors)
			{
				base[inputTypeDescriptor] = value;
			}
		}
	}

	public InputOutputFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected I4, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		inputTypeDescriptors = new List<ITypeDescriptor>();
		List<ITypeDescriptor> list = new List<ITypeDescriptor>();
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)fd.GetTypeDescriptors())
		{
			IParameter parameter = item.GetParameter();
			DirectionType direction = parameter.Direction;
			switch (direction - 2)
			{
			case 1:
				inputTypeDescriptors.Add(item);
				list.Add(item);
				break;
			case 0:
			case 2:
				list.Add(item);
				break;
			default:
				inputTypeDescriptors.Add(item);
				break;
			}
		}
		if (list.Count != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InputOutputFilter_BadOutputTDCount"), new object[3]
			{
				base.FilterDescriptor.Type,
				((IMetadataStruct)base.FilterDescriptor).Id,
				list.Count
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		outputTypeDescriptor = list[0];
		if (inputTypeDescriptors.Count == 0)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InputOutputFilter_BadInputTDCount"), new object[2]
			{
				base.FilterDescriptor.Type,
				((IMetadataStruct)base.FilterDescriptor).Id
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		if (OutputFilter.IsTypedescriptorInCollection(outputTypeDescriptor))
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_TDInCollection"), new object[2]
			{
				base.FilterDescriptor.Type,
				((IMetadataStruct)base.FilterDescriptor).Id
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		((IUserInputFilterInternal)this).SetFilterValues(MethodRuntime.Instance.CreateDefaultParameterInstances(mi.GetMethod(), mi));
	}

	void IUserInputFilterInternal.SetFilterValues(object[] parameterValues)
	{
		foreach (ITypeDescriptor inputTypeDescriptor in inputTypeDescriptors)
		{
			IParameter parameter = inputTypeDescriptor.GetParameter();
			object obj = parameterValues[parameter.OrdinalNumber];
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			if (((IMetadataStruct)rootTypeDescriptor).Id == ((IMetadataStruct)inputTypeDescriptor).Id)
			{
				base[inputTypeDescriptor] = RuleInterpretingTypeReflector.GetParameterRootValue(inputTypeDescriptor, obj);
			}
			else
			{
				base[inputTypeDescriptor] = parameter.TypeReflector.Get(inputTypeDescriptor, rootTypeDescriptor, obj);
			}
		}
	}

	public Type GetValueType()
	{
		return typeof(object);
	}

	internal void SetOutputRootAdapterObject(object rootAdapterObject)
	{
		outputRootAdapterObject = rootAdapterObject;
	}
}
