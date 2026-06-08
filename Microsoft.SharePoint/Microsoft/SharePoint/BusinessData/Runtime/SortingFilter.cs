using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003720 RID: 14112
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public sealed class SortingFilter : UserInputFilter
	{
		// Token: 0x06020A79 RID: 133753 RVA: 0x00B57468 File Offset: 0x00B55668
		public SortingFilter(IFilterDescriptor fd, IMethodInstance mi)
			: base(fd, mi)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			if (fd == null)
			{
				throw new ArgumentNullException("fd");
			}
			if (!fd.GetTypeDescriptors()[0].IsSortInput)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs4"), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			if (mi == null)
			{
				throw new ArgumentNullException("mi");
			}
			this.ValidateSortableField(this.Value);
		}

		// Token: 0x1700A658 RID: 42584
		// (get) Token: 0x06020A7A RID: 133754 RVA: 0x00B5753E File Offset: 0x00B5573E
		public override int ValueCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700A659 RID: 42585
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
					this.Value = Convert.ToString(value, CultureInfo.InvariantCulture);
				}
				catch (Exception)
				{
					IMethod method = base.FilterDescriptor.GetMethod();
					IDataClass dataClass = method.GetDataClass();
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterBase_BadType"), new object[]
					{
						base.FilterDescriptor.Name,
						method.Name,
						dataClass.Name,
						dataClass.Namespace
					}));
				}
			}
		}

		// Token: 0x06020A7D RID: 133757 RVA: 0x00B575FC File Offset: 0x00B557FC
		public override Type GetValueType()
		{
			return typeof(string);
		}

		// Token: 0x1700A65A RID: 42586
		// (get) Token: 0x06020A7E RID: 133758 RVA: 0x00B57608 File Offset: 0x00B55808
		// (set) Token: 0x06020A7F RID: 133759 RVA: 0x00B57664 File Offset: 0x00B55864
		public object Value
		{
			get
			{
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				object obj = base[typeDescriptor];
				string text = obj as string;
				if (text != null || obj == null)
				{
					return text;
				}
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
			set
			{
				if (value != null && !(value is string))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_SortingFilter_NonStringValue"), "value");
				}
				ITypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if (dotNetType.Equals(typeof(string)))
				{
					this.ValidateSortableField(value);
					base[typeDescriptor] = value;
					return;
				}
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SortingFilter_cs2"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020A80 RID: 133760 RVA: 0x00B57700 File Offset: 0x00B55900
		private void ValidateSortableField(object value)
		{
			if (value == null)
			{
				return;
			}
			ITypeDescriptorCollection returnFieldsTypeDescriptors = this.GetReturnFieldsTypeDescriptors();
			List<SortingUtils.SortType> listOfSortTypesFromXml = SortingUtils.GetListOfSortTypesFromXml(value.ToString());
			if (listOfSortTypesFromXml != null && listOfSortTypesFromXml.Count > 0)
			{
				foreach (SortingUtils.SortType sortType in listOfSortTypesFromXml)
				{
					if (!this.IsSortableParameterInEntity(returnFieldsTypeDescriptors, sortType.ColumnName))
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SortingFilter_NonSortableField"), new object[]
						{
							base.FilterDescriptor.GetMethod().Name,
							sortType.ColumnName
						}));
					}
				}
			}
		}

		// Token: 0x06020A81 RID: 133761 RVA: 0x00B577C8 File Offset: 0x00B559C8
		private ITypeDescriptorCollection GetReturnFieldsTypeDescriptors()
		{
			ITypeDescriptorCollection typeDescriptorCollection = null;
			IMethod method = base.FilterDescriptor.GetMethod();
			IParameterCollection parameters = method.GetParameters();
			foreach (IParameter parameter in parameters)
			{
				if (parameter.Direction == DirectionType.Return)
				{
					typeDescriptorCollection = SortingFilter.GetChildDescriptors(parameter.GetRootTypeDescriptor());
					break;
				}
			}
			return typeDescriptorCollection;
		}

		// Token: 0x06020A82 RID: 133762 RVA: 0x00B5783C File Offset: 0x00B55A3C
		private static ITypeDescriptorCollection GetChildDescriptors(ITypeDescriptor rootTypeDescr)
		{
			ITypeDescriptorCollection typeDescriptorCollection = null;
			if (rootTypeDescr != null)
			{
				ITypeDescriptor typeDescriptor = rootTypeDescr;
				if (rootTypeDescr.IsCollection)
				{
					ITypeDescriptorCollection childTypeDescriptors = rootTypeDescr.GetChildTypeDescriptors();
					typeDescriptor = childTypeDescriptors[0];
				}
				typeDescriptorCollection = typeDescriptor.GetChildTypeDescriptors();
			}
			return typeDescriptorCollection;
		}

		// Token: 0x06020A83 RID: 133763 RVA: 0x00B57870 File Offset: 0x00B55A70
		private bool IsSortableParameterInEntity(ITypeDescriptorCollection returnFieldsTypeDescriptors, string fieldName)
		{
			if (returnFieldsTypeDescriptors != null && returnFieldsTypeDescriptors.Count > 0)
			{
				foreach (ITypeDescriptor typeDescriptor in returnFieldsTypeDescriptors)
				{
					if (string.Equals(typeDescriptor.Name, fieldName, StringComparison.OrdinalIgnoreCase))
					{
						INamedPropertyDictionary properties = typeDescriptor.GetProperties();
						if (!properties.ContainsKey("Sortable"))
						{
							return false;
						}
						bool flag = false;
						if (!bool.TryParse(properties["Sortable"].ToString(), out flag))
						{
							return false;
						}
						return flag;
					}
				}
				return false;
			}
			return false;
		}
	}
}
