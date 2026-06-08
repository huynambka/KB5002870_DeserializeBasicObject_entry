using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200370B RID: 14091
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class InputOutputFilter : FilterBase, IInputOutputFilter, IUserInputFilter, IOutputFilter, IFilter, IUserInputFilterInternal
	{
		// Token: 0x060209A6 RID: 133542 RVA: 0x00B5272C File Offset: 0x00B5092C
		public InputOutputFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd)
		{
			this.inputTypeDescriptors = new List<ITypeDescriptor>();
			List<ITypeDescriptor> list = new List<ITypeDescriptor>();
			foreach (ITypeDescriptor typeDescriptor in fd.GetTypeDescriptors())
			{
				IParameter parameter = typeDescriptor.GetParameter();
				switch (parameter.Direction)
				{
				case DirectionType.Out:
				case DirectionType.Return:
					list.Add(typeDescriptor);
					break;
				case DirectionType.InOut:
					this.inputTypeDescriptors.Add(typeDescriptor);
					list.Add(typeDescriptor);
					break;
				default:
					this.inputTypeDescriptors.Add(typeDescriptor);
					break;
				}
			}
			if (list.Count != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InputOutputFilter_BadOutputTDCount"), new object[]
				{
					base.FilterDescriptor.Type,
					base.FilterDescriptor.Id,
					list.Count
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.outputTypeDescriptor = list[0];
			if (this.inputTypeDescriptors.Count == 0)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InputOutputFilter_BadInputTDCount"), new object[]
				{
					base.FilterDescriptor.Type,
					base.FilterDescriptor.Id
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
			((IUserInputFilterInternal)this).SetFilterValues(MethodRuntime.Instance.CreateDefaultParameterInstances(mi.GetMethod(), mi));
		}

		// Token: 0x060209A7 RID: 133543 RVA: 0x00B52954 File Offset: 0x00B50B54
		void IUserInputFilterInternal.SetFilterValues(object[] parameterValues)
		{
			foreach (ITypeDescriptor typeDescriptor in this.inputTypeDescriptors)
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

		// Token: 0x1700A621 RID: 42529
		// (get) Token: 0x060209A8 RID: 133544 RVA: 0x00B529EC File Offset: 0x00B50BEC
		public ITypeDescriptor OutputTypeDescriptor
		{
			get
			{
				return this.outputTypeDescriptor;
			}
		}

		// Token: 0x1700A622 RID: 42530
		// (get) Token: 0x060209A9 RID: 133545 RVA: 0x00B529F4 File Offset: 0x00B50BF4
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

		// Token: 0x1700A623 RID: 42531
		// (get) Token: 0x060209AA RID: 133546 RVA: 0x00B52A4C File Offset: 0x00B50C4C
		public int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A624 RID: 42532
		public object this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return base[this.inputTypeDescriptors[0]];
			}
			set
			{
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				foreach (ITypeDescriptor typeDescriptor in this.inputTypeDescriptors)
				{
					base[typeDescriptor] = value;
				}
			}
		}

		// Token: 0x060209AD RID: 133549 RVA: 0x00B52AD8 File Offset: 0x00B50CD8
		public Type GetValueType()
		{
			return typeof(object);
		}

		// Token: 0x060209AE RID: 133550 RVA: 0x00B52AE4 File Offset: 0x00B50CE4
		internal void SetOutputRootAdapterObject(object rootAdapterObject)
		{
			this.outputRootAdapterObject = rootAdapterObject;
		}

		// Token: 0x0401A9D7 RID: 109015
		private List<ITypeDescriptor> inputTypeDescriptors;

		// Token: 0x0401A9D8 RID: 109016
		private ITypeDescriptor outputTypeDescriptor;

		// Token: 0x0401A9D9 RID: 109017
		private object outputRootAdapterObject;
	}
}
