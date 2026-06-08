using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036F0 RID: 14064
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class OutputFilter : FilterBase, IOutputFilter, IFilter
	{
		// Token: 0x06020865 RID: 133221 RVA: 0x00B43B98 File Offset: 0x00B41D98
		public OutputFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd)
		{
			ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
			if (typeDescriptors.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_BadTDCount"), new object[]
				{
					base.FilterDescriptor.Type,
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.outputTypeDescriptor = typeDescriptors[0];
			IParameter parameter = this.outputTypeDescriptor.GetParameter();
			if (parameter.Direction == DirectionType.In)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_WrongParameterDirection"), new object[]
				{
					base.FilterDescriptor.Type,
					base.FilterDescriptor.Id,
					parameter.Id
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			if (OutputFilter.IsTypedescriptorInCollection(this.outputTypeDescriptor))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OutputFilter_TDInCollection"), new object[]
				{
					base.FilterDescriptor.Type,
					base.FilterDescriptor.Id
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020866 RID: 133222 RVA: 0x00B43D28 File Offset: 0x00B41F28
		internal static bool IsTypedescriptorInCollection(ITypeDescriptor typeDescriptor)
		{
			IParameter parameter = typeDescriptor.GetParameter();
			ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
			ITypeDescriptor typeDescriptor2 = typeDescriptor;
			while (typeDescriptor2.Id != rootTypeDescriptor.Id)
			{
				ITypeDescriptor parentTypeDescriptor = typeDescriptor2.GetParentTypeDescriptor();
				if (parentTypeDescriptor.IsCollection)
				{
					return true;
				}
				typeDescriptor2 = parentTypeDescriptor;
			}
			return false;
		}

		// Token: 0x1700A5F3 RID: 42483
		// (get) Token: 0x06020867 RID: 133223 RVA: 0x00B43D69 File Offset: 0x00B41F69
		public ITypeDescriptor OutputTypeDescriptor
		{
			get
			{
				return this.outputTypeDescriptor;
			}
		}

		// Token: 0x1700A5F4 RID: 42484
		// (get) Token: 0x06020868 RID: 133224 RVA: 0x00B43D74 File Offset: 0x00B41F74
		public object Value
		{
			get
			{
				IParameter parameter = this.outputTypeDescriptor.GetParameter();
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				if (rootTypeDescriptor.Id == this.outputTypeDescriptor.Id)
				{
					return RuleInterpretingTypeReflector.GetParameterRootValue(rootTypeDescriptor, this.outputRootAdapterObject);
				}
				return parameter.TypeReflector.Get(this.outputTypeDescriptor, rootTypeDescriptor, this.outputRootAdapterObject);
			}
		}

		// Token: 0x06020869 RID: 133225 RVA: 0x00B43DCC File Offset: 0x00B41FCC
		internal void SetOutputRootAdapterObject(object rootAdapterObject)
		{
			this.outputRootAdapterObject = rootAdapterObject;
		}

		// Token: 0x0401A972 RID: 108914
		private ITypeDescriptor outputTypeDescriptor;

		// Token: 0x0401A973 RID: 108915
		private object outputRootAdapterObject;
	}
}
