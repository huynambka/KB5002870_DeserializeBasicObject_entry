using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036F3 RID: 14067
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public abstract class UserInputFilter : FilterBase, IUserInputFilter, IFilter, IUserInputFilterInternal
	{
		// Token: 0x0602086D RID: 133229 RVA: 0x00B43F01 File Offset: 0x00B42101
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

		// Token: 0x0602086E RID: 133230 RVA: 0x00B43F40 File Offset: 0x00B42140
		void IUserInputFilterInternal.SetFilterValues(object[] parameterValues)
		{
			foreach (ITypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
			{
				IParameter parameter = typeDescriptor.GetParameter();
				object obj = parameterValues[(int)parameter.OrdinalNumber];
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				if (rootTypeDescriptor.Id == typeDescriptor.Id)
				{
					base[typeDescriptor] = RuleInterpretingTypeReflector.GetParameterRootValue(typeDescriptor, obj);
				}
				else
				{
					base[typeDescriptor] = parameter.TypeReflector.Get(typeDescriptor, rootTypeDescriptor, obj);
				}
			}
		}

		// Token: 0x0602086F RID: 133231 RVA: 0x00B43FDC File Offset: 0x00B421DC
		public virtual Type GetFilterValueTypeDescriptorsType()
		{
			if (this.filterValueType == null)
			{
				ITypeDescriptorCollection typeDescriptors = base.FilterDescriptor.GetTypeDescriptors();
				if (typeDescriptors.Count <= 0)
				{
					throw new InvalidMetadataObjectException(base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
				}
				this.filterValueType = typeDescriptors[0].GetParameter().TypeReflector.GetDotNetType(typeDescriptors[0]);
				if (typeDescriptors.Count > 1)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptors)
					{
						if (this.filterValueType != typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor))
						{
							throw new InvalidMetadataObjectException(base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
						}
					}
				}
			}
			return this.filterValueType;
		}

		// Token: 0x1700A5F6 RID: 42486
		// (get) Token: 0x06020870 RID: 133232
		public abstract int ValueCount { get; }

		// Token: 0x1700A5F7 RID: 42487
		public abstract object this[int index] { get; set; }

		// Token: 0x06020873 RID: 133235 RVA: 0x00B440C4 File Offset: 0x00B422C4
		public virtual Type GetValueType()
		{
			return this.GetFilterValueTypeDescriptorsType();
		}

		// Token: 0x0401A978 RID: 108920
		private Type filterValueType;
	}
}
