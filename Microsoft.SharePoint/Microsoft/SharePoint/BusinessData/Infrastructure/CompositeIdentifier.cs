using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Offlining;
using Microsoft.SharePoint.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035FE RID: 13822
	internal class CompositeIdentifier
	{
		// Token: 0x06020260 RID: 131680 RVA: 0x00B20E9E File Offset: 0x00B1F09E
		internal CompositeIdentifier(Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] tds, IEntity entity, IParameterCollection parameters, object[] args, IMethod method, IAssociation association)
		{
			this.tds = tds;
			this.args = args;
			this.entity = entity;
			this.method = method;
			this.parameters = parameters;
			if (association != null)
			{
				this.association = new AssociationInfo(association);
			}
		}

		// Token: 0x1700A4CA RID: 42186
		// (get) Token: 0x06020261 RID: 131681 RVA: 0x00B20EDC File Offset: 0x00B1F0DC
		public bool IsForeign
		{
			get
			{
				return this.association != null;
			}
		}

		// Token: 0x1700A4CB RID: 42187
		// (get) Token: 0x06020262 RID: 131682 RVA: 0x00B20EEA File Offset: 0x00B1F0EA
		public IEntity Entity
		{
			get
			{
				return this.entity;
			}
		}

		// Token: 0x06020263 RID: 131683 RVA: 0x00B20EF4 File Offset: 0x00B1F0F4
		public Identity GetIdentity()
		{
			uint num = 0U;
			object[] array = new object[this.entity.GetIdentifierCount()];
			foreach (IParameter parameter in this.parameters)
			{
				foreach (ITypeDescriptor typeDescriptor in this.tds[(int)parameter.OrdinalNumber].Second)
				{
					if (((this.association != null && typeDescriptor.IsAssociationSet && this.association.IsSameAssociation(typeDescriptor.GetAssociation())) || (this.association == null && !typeDescriptor.IsAssociationSet)) && typeDescriptor.IsIdentifierSet && typeDescriptor.GetIdentifier().GetEntity().Id == this.entity.Id)
					{
						object obj = parameter.TypeReflector.Get(typeDescriptor, this.tds[(int)parameter.OrdinalNumber].First, this.args[(int)parameter.OrdinalNumber]);
						if (Util.AreTypesIncompatible(typeDescriptor, obj, parameter.TypeReflector))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_GetIdentityTypemismatch"), new object[]
							{
								(obj != null) ? obj : "null",
								(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
								parameter.TypeReflector.GetDotNetType(typeDescriptor).FullName,
								this.entity.Name,
								this.entity.Namespace,
								parameter.GetMethod().Name,
								parameter.GetMethod().GetDataClass().Name,
								parameter.GetMethod().GetDataClass().Namespace
							}));
						}
						array[(int)typeDescriptor.GetIdentifier().OrdinalNumber] = obj;
						num += 1U;
					}
				}
			}
			if ((ulong)num == (ulong)((long)this.entity.GetIdentifierCount()))
			{
				Identity identity;
				try
				{
					identity = new Identity(array);
				}
				catch (ArgumentException ex)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_NullIdentity"), new object[]
					{
						this.entity.Name,
						this.entity.Namespace,
						this.method.Name,
						this.method.GetDataClass().Name,
						this.method.GetDataClass().Namespace
					}), ex);
				}
				return identity;
			}
			if (this.method.GetDataClass().Id == this.entity.Id)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_GetIdentityPK"), new object[]
				{
					this.method.Name,
					this.method.GetDataClass().Name,
					this.method.GetDataClass().Namespace,
					this.method.GetDataClass().Name,
					this.entity.GetIdentifierCount(),
					num
				}), this.method, "Parameters", ExceptionHelper.Instance);
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_GetIdentityFK"), new object[]
			{
				this.method.Name,
				this.method.GetDataClass().Name,
				this.method.GetDataClass().Namespace,
				this.entity.Name,
				this.entity.Namespace,
				this.entity.GetIdentifierCount(),
				num
			}), this.method, "Parameters", ExceptionHelper.Instance);
		}

		// Token: 0x06020264 RID: 131684 RVA: 0x00B21370 File Offset: 0x00B1F570
		public void ClearIdentity()
		{
			this.SetIdentityValues(null);
		}

		// Token: 0x06020265 RID: 131685 RVA: 0x00B21379 File Offset: 0x00B1F579
		public void SetIdentity(Identity id)
		{
			this.SetIdentityValues(id.GetIdentifierValues());
		}

		// Token: 0x06020266 RID: 131686 RVA: 0x00B21388 File Offset: 0x00B1F588
		private void SetIdentityValues(object[] idValues)
		{
			uint num = 0U;
			foreach (IParameter parameter in this.parameters)
			{
				if (this.tds[(int)parameter.OrdinalNumber].Second != null)
				{
					foreach (ITypeDescriptor typeDescriptor in this.tds[(int)parameter.OrdinalNumber].Second)
					{
						if (((this.association != null && typeDescriptor.IsAssociationSet && this.association.IsSameAssociation(typeDescriptor.GetAssociation())) || (this.association == null && !typeDescriptor.IsAssociationSet)) && typeDescriptor.IsIdentifierSet && typeDescriptor.GetIdentifier().GetEntity().Id == this.entity.Id)
						{
							object obj = ((idValues == null) ? null : idValues[(int)typeDescriptor.GetIdentifier().OrdinalNumber]);
							if (obj != null)
							{
								if (Util.AreTypesIncompatible(typeDescriptor, obj, parameter.TypeReflector))
								{
									bool flag = FieldValueHelpers.IsTypeCsomConversionValid(obj, parameter.TypeReflector.GetDotNetType(typeDescriptor));
									if (flag)
									{
										obj = FieldValueHelpers.ChangeCsomDataType(obj, parameter.TypeReflector.GetDotNetType(typeDescriptor));
									}
									if (!flag)
									{
										throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_SetIdentityTypemismatch"), new object[]
										{
											(obj != null) ? obj : "null",
											(obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"),
											parameter.TypeReflector.GetDotNetType(typeDescriptor).FullName,
											this.entity.Name,
											this.entity.Namespace,
											parameter.GetMethod().Name,
											parameter.GetMethod().GetDataClass().Name,
											parameter.GetMethod().GetDataClass().Namespace
										}));
									}
								}
								ITypeDescriptor first = this.tds[(int)parameter.OrdinalNumber].First;
								ITypeReflector typeReflector = parameter.TypeReflector;
								if (typeDescriptor.Id == first.Id)
								{
									this.args[(int)parameter.OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(first, obj);
								}
								else
								{
									typeReflector.Set(typeDescriptor, first, ref this.args[(int)parameter.OrdinalNumber], obj);
								}
							}
							else
							{
								Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
								if (!typeof(ValueType).IsAssignableFrom(dotNetType) || (dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>))))
								{
									parameter.TypeReflector.Set(typeDescriptor, this.tds[(int)parameter.OrdinalNumber].First, ref this.args[(int)parameter.OrdinalNumber], null);
								}
								else
								{
									object primitiveDefault = DotNetTypeReflector.GetPrimitiveDefault(dotNetType);
									if (primitiveDefault == null)
									{
										parameter.TypeReflector.Set(typeDescriptor, this.tds[(int)parameter.OrdinalNumber].First, ref this.args[(int)parameter.OrdinalNumber], Activator.CreateInstance(dotNetType));
									}
									else
									{
										parameter.TypeReflector.Set(typeDescriptor, this.tds[(int)parameter.OrdinalNumber].First, ref this.args[(int)parameter.OrdinalNumber], primitiveDefault);
									}
								}
							}
							num += 1U;
						}
					}
				}
			}
			if ((ulong)num % (ulong)((long)this.entity.GetIdentifierCount()) == 0UL && num != 0U)
			{
				return;
			}
			if (this.method.GetDataClass().Id == this.entity.Id)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_SetIdentityPK"), new object[]
				{
					this.method.Name,
					this.method.GetDataClass().Name,
					this.method.GetDataClass().Namespace,
					this.method.GetDataClass().Name,
					this.entity.GetIdentifierCount(),
					num
				}), this.method, "Parameters", ExceptionHelper.Instance);
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_SetIdentityFK"), new object[]
			{
				this.method.Name,
				this.method.GetDataClass().Name,
				this.method.GetDataClass().Namespace,
				this.entity.Name,
				this.entity.Namespace,
				this.entity.GetIdentifierCount(),
				num
			}), this.method, "Parameters", ExceptionHelper.Instance);
		}

		// Token: 0x0401A4A7 RID: 107687
		private object[] args;

		// Token: 0x0401A4A8 RID: 107688
		private IEntity entity;

		// Token: 0x0401A4A9 RID: 107689
		private IMethod method;

		// Token: 0x0401A4AA RID: 107690
		private IParameterCollection parameters;

		// Token: 0x0401A4AB RID: 107691
		private Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] tds;

		// Token: 0x0401A4AC RID: 107692
		private AssociationInfo association;
	}
}
