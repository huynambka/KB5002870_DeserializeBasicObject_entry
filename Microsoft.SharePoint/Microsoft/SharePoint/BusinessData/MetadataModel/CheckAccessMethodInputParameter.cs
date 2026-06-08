using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003631 RID: 13873
	internal class CheckAccessMethodInputParameter
	{
		// Token: 0x0602039F RID: 131999 RVA: 0x00B2B4E2 File Offset: 0x00B296E2
		internal CheckAccessMethodInputParameter(IParameter parameter, IMethodInstance methodInstance, IIdentifierCollection ids)
		{
			this.parameter = parameter;
			this.methodInstance = methodInstance;
			this.ids = ids;
			this.typeReflector = this.parameter.TypeReflector;
		}

		// Token: 0x060203A0 RID: 132000 RVA: 0x00B2B510 File Offset: 0x00B29710
		internal void Initialize()
		{
			this.idTds = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection();
			this.instance = this.parameter.CreateDefaultInstance(this.methodInstance);
			if (this.parameter.GetRootTypeDescriptor().ContainsIdentifier)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = ((ITypeDescriptorInternal)this.parameter.GetRootTypeDescriptor()).GetTypeDescriptorsWithIdentifiers();
				bool flag = true;
				foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
				{
					bool flag2 = false;
					foreach (IIdentifier identifier in this.ids)
					{
						if (identifier.Id == typeDescriptor.GetIdentifier().Id)
						{
							this.idTds.Add(typeDescriptor);
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						ITypeDescriptor typeDescriptor2 = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
						while (typeDescriptor2 != null && !typeDescriptor2.IsCollection)
						{
							typeDescriptor2 = (typeDescriptor2.IsRoot() ? null : typeDescriptor2.GetParentTypeDescriptor());
						}
						if (flag)
						{
							this.collectionTypeDescriptor = typeDescriptor2;
							flag = false;
						}
						else if (typeDescriptor2 != this.collectionTypeDescriptor)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CheckAccessMethodInputParameter_MultipleCollectionRoots"), new object[]
							{
								typeDescriptor2.Name,
								typeDescriptor2.Id,
								this.collectionTypeDescriptor.Name,
								this.collectionTypeDescriptor.Id
							}));
						}
					}
				}
			}
			this.valueIndices = new Dictionary<long, int>();
			int num = 0;
			foreach (IIdentifier identifier2 in this.ids)
			{
				this.valueIndices[identifier2.Id] = num++;
			}
		}

		// Token: 0x1700A4FC RID: 42236
		// (get) Token: 0x060203A1 RID: 132001 RVA: 0x00B2B750 File Offset: 0x00B29950
		internal object ParameterInstance
		{
			get
			{
				return this.instance;
			}
		}

		// Token: 0x1700A4FD RID: 42237
		// (get) Token: 0x060203A2 RID: 132002 RVA: 0x00B2B758 File Offset: 0x00B29958
		internal IParameter UnderlyingParameter
		{
			get
			{
				return this.parameter;
			}
		}

		// Token: 0x1700A4FE RID: 42238
		// (get) Token: 0x060203A3 RID: 132003 RVA: 0x00B2B760 File Offset: 0x00B29960
		internal bool ExpectsIdentifierValues
		{
			get
			{
				return this.idTds.Count > 0 && this.ids.Count > 0;
			}
		}

		// Token: 0x1700A4FF RID: 42239
		// (get) Token: 0x060203A4 RID: 132004 RVA: 0x00B2B780 File Offset: 0x00B29980
		internal bool ExpectsMultipleIdentifierValues
		{
			get
			{
				return this.collectionTypeDescriptor != null && this.ids.Count > 0;
			}
		}

		// Token: 0x060203A5 RID: 132005 RVA: 0x00B2B79C File Offset: 0x00B2999C
		internal int SetIdentifierValues(object[] identifierValueArrayArray)
		{
			if (!this.ExpectsMultipleIdentifierValues && identifierValueArrayArray.Length != 1)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CheckAccessMethodInputParameter_TooManyIds"), new object[]
				{
					this.methodInstance.GetMethod().Name,
					this.methodInstance.GetMethod().Id,
					identifierValueArrayArray.Length
				}));
			}
			int num = 0;
			if (this.ExpectsMultipleIdentifierValues)
			{
				object obj = this.typeReflector.Instantiate(this.collectionTypeDescriptor, identifierValueArrayArray.Length, this.methodInstance);
				int num2 = 0;
				foreach (object[] array in identifierValueArrayArray)
				{
					ITypeDescriptor typeDescriptor = this.collectionTypeDescriptor.GetChildTypeDescriptors()[0];
					object obj2 = this.typeReflector.Instantiate(this.collectionTypeDescriptor.GetChildTypeDescriptors()[0], this.methodInstance);
					num += this.SetIdentifierValues(typeDescriptor, ref obj2, array);
					this.typeReflector.Set(typeDescriptor, this.collectionTypeDescriptor, ref obj, obj2, num2);
					num2++;
				}
				this.typeReflector.Set(this.collectionTypeDescriptor, this.parameter.GetRootTypeDescriptor(), ref this.instance, obj);
			}
			else
			{
				num += this.SetIdentifierValues(this.parameter.GetRootTypeDescriptor(), ref this.instance, (object[])identifierValueArrayArray[0]);
			}
			return num;
		}

		// Token: 0x060203A6 RID: 132006 RVA: 0x00B2B910 File Offset: 0x00B29B10
		private int SetIdentifierValues(ITypeDescriptor instanceRoot, ref object instanceObject, object[] identifierValueArray)
		{
			int num = 0;
			foreach (ITypeDescriptor typeDescriptor in this.idTds)
			{
				IIdentifier identifier = typeDescriptor.GetIdentifier();
				object obj = identifierValueArray[this.valueIndices[identifier.Id]];
				Type dotNetType = this.typeReflector.GetDotNetType(typeDescriptor);
				if (obj == null || !dotNetType.IsAssignableFrom(obj.GetType()) || (obj == null && typeof(ValueType).IsAssignableFrom(dotNetType)) || (obj == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_FindSpecificBadIdentifierType"), new object[]
					{
						obj,
						(obj != null) ? obj.GetType().FullName : "",
						dotNetType.FullName
					}));
				}
				this.typeReflector.Set(typeDescriptor, instanceRoot, ref instanceObject, obj);
				num++;
			}
			return num;
		}

		// Token: 0x0401A550 RID: 107856
		private object instance;

		// Token: 0x0401A551 RID: 107857
		private IParameter parameter;

		// Token: 0x0401A552 RID: 107858
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection idTds;

		// Token: 0x0401A553 RID: 107859
		private IIdentifierCollection ids;

		// Token: 0x0401A554 RID: 107860
		private IMethodInstance methodInstance;

		// Token: 0x0401A555 RID: 107861
		private ITypeDescriptor collectionTypeDescriptor;

		// Token: 0x0401A556 RID: 107862
		private ITypeReflector typeReflector;

		// Token: 0x0401A557 RID: 107863
		private IDictionary<long, int> valueIndices;
	}
}
