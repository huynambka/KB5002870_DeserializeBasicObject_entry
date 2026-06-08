using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class OutputFilter : FilterBase, IOutputFilter, IFilter
{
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

	public OutputFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
		if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors).Count != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_BadTDCount"), new object[3]
			{
				base.FilterDescriptor.Type,
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		outputTypeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptors)[0];
		IParameter parameter = outputTypeDescriptor.GetParameter();
		if ((int)parameter.Direction == 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_WrongParameterDirection"), new object[3]
			{
				base.FilterDescriptor.Type,
				((IMetadataStruct)base.FilterDescriptor).Id,
				((IMetadataStruct)parameter).Id
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		if (IsTypedescriptorInCollection(outputTypeDescriptor))
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_TDInCollection"), new object[2]
			{
				base.FilterDescriptor.Type,
				((IMetadataStruct)base.FilterDescriptor).Id
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
	}

	internal static bool IsTypedescriptorInCollection(ITypeDescriptor typeDescriptor)
	{
		IParameter parameter = typeDescriptor.GetParameter();
		ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
		ITypeDescriptor val = typeDescriptor;
		while (((IMetadataStruct)val).Id != ((IMetadataStruct)rootTypeDescriptor).Id)
		{
			ITypeDescriptor parentTypeDescriptor = val.GetParentTypeDescriptor();
			if (parentTypeDescriptor.IsCollection)
			{
				return true;
			}
			val = parentTypeDescriptor;
		}
		return false;
	}

	internal void SetOutputRootAdapterObject(object rootAdapterObject)
	{
		outputRootAdapterObject = rootAdapterObject;
	}
}
