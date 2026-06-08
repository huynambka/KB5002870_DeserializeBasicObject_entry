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

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class CompositeIdentifier
{
	private object[] args;

	private IEntity entity;

	private IMethod method;

	private IParameterCollection parameters;

	private Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] tds;

	private AssociationInfo association;

	public bool IsForeign => association != null;

	public IEntity Entity => entity;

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

	public Identity GetIdentity()
	{
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected O, but got Unknown
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		uint num = 0u;
		object[] array = new object[entity.GetIdentifierCount()];
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			foreach (ITypeDescriptor item2 in tds[item.OrdinalNumber].Second)
			{
				if (((association != null && item2.IsAssociationSet && association.IsSameAssociation(item2.GetAssociation())) || (association == null && !item2.IsAssociationSet)) && item2.IsIdentifierSet && ((IMetadataStruct)item2.GetIdentifier().GetEntity()).Id == ((IMetadataStruct)entity).Id)
				{
					object obj = item.TypeReflector.Get(item2, tds[item.OrdinalNumber].First, args[item.OrdinalNumber]);
					if (Util.AreTypesIncompatible(item2, obj, item.TypeReflector))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_GetIdentityTypemismatch"), (obj != null) ? obj : "null", (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), item.TypeReflector.GetDotNetType(item2).FullName, ((IMetadataStruct)entity).Name, ((IDataClass)entity).Namespace, ((IMetadataStruct)item.GetMethod()).Name, ((IMetadataStruct)item.GetMethod().GetDataClass()).Name, item.GetMethod().GetDataClass().Namespace));
					}
					array[item2.GetIdentifier().OrdinalNumber] = obj;
					num++;
				}
			}
		}
		if (num != entity.GetIdentifierCount())
		{
			if (((IMetadataStruct)method.GetDataClass()).Id == ((IMetadataStruct)entity).Id)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_GetIdentityPK"), ((IMetadataStruct)method).Name, ((IMetadataStruct)method.GetDataClass()).Name, method.GetDataClass().Namespace, ((IMetadataStruct)method.GetDataClass()).Name, entity.GetIdentifierCount(), num), (IMetadataObject)(object)method, "Parameters", ExceptionHelper.Instance);
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_GetIdentityFK"), ((IMetadataStruct)method).Name, ((IMetadataStruct)method.GetDataClass()).Name, method.GetDataClass().Namespace, ((IMetadataStruct)entity).Name, ((IDataClass)entity).Namespace, entity.GetIdentifierCount(), num), (IMetadataObject)(object)method, "Parameters", ExceptionHelper.Instance);
		}
		try
		{
			return new Identity(array);
		}
		catch (ArgumentException innerException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_NullIdentity"), ((IMetadataStruct)entity).Name, ((IDataClass)entity).Namespace, ((IMetadataStruct)method).Name, ((IMetadataStruct)method.GetDataClass()).Name, method.GetDataClass().Namespace), innerException);
		}
	}

	public void ClearIdentity()
	{
		SetIdentityValues(null);
	}

	public void SetIdentity(Identity id)
	{
		SetIdentityValues(id.GetIdentifierValues());
	}

	private void SetIdentityValues(object[] idValues)
	{
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		uint num = 0u;
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if (tds[item.OrdinalNumber].Second == null)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in tds[item.OrdinalNumber].Second)
			{
				if (((association == null || !item2.IsAssociationSet || !association.IsSameAssociation(item2.GetAssociation())) && (association != null || item2.IsAssociationSet)) || !item2.IsIdentifierSet || ((IMetadataStruct)item2.GetIdentifier().GetEntity()).Id != ((IMetadataStruct)entity).Id)
				{
					continue;
				}
				object obj = ((idValues == null) ? null : idValues[item2.GetIdentifier().OrdinalNumber]);
				if (obj != null)
				{
					if (Util.AreTypesIncompatible(item2, obj, item.TypeReflector))
					{
						bool flag = false;
						flag = FieldValueHelpers.IsTypeCsomConversionValid(obj, item.TypeReflector.GetDotNetType(item2));
						if (flag)
						{
							obj = FieldValueHelpers.ChangeCsomDataType(obj, item.TypeReflector.GetDotNetType(item2));
						}
						if (!flag)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_SetIdentityTypemismatch"), (obj != null) ? obj : "null", (obj != null) ? obj.GetType().FullName : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown"), item.TypeReflector.GetDotNetType(item2).FullName, ((IMetadataStruct)entity).Name, ((IDataClass)entity).Namespace, ((IMetadataStruct)item.GetMethod()).Name, ((IMetadataStruct)item.GetMethod().GetDataClass()).Name, item.GetMethod().GetDataClass().Namespace));
						}
					}
					ITypeDescriptor first = tds[item.OrdinalNumber].First;
					ITypeReflector typeReflector = item.TypeReflector;
					if (((IMetadataStruct)item2).Id == ((IMetadataStruct)first).Id)
					{
						args[item.OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(first, obj);
					}
					else
					{
						typeReflector.Set(item2, first, ref args[item.OrdinalNumber], obj);
					}
				}
				else
				{
					Type dotNetType = item2.GetParameter().TypeReflector.GetDotNetType(item2);
					if (!typeof(ValueType).IsAssignableFrom(dotNetType) || (dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>))))
					{
						item.TypeReflector.Set(item2, tds[item.OrdinalNumber].First, ref args[item.OrdinalNumber], (object)null);
					}
					else
					{
						object primitiveDefault = DotNetTypeReflector.GetPrimitiveDefault(dotNetType);
						if (primitiveDefault == null)
						{
							item.TypeReflector.Set(item2, tds[item.OrdinalNumber].First, ref args[item.OrdinalNumber], Activator.CreateInstance(dotNetType));
						}
						else
						{
							item.TypeReflector.Set(item2, tds[item.OrdinalNumber].First, ref args[item.OrdinalNumber], primitiveDefault);
						}
					}
				}
				num++;
			}
		}
		if (num % entity.GetIdentifierCount() != 0 || num == 0)
		{
			if (((IMetadataStruct)method.GetDataClass()).Id == ((IMetadataStruct)entity).Id)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_SetIdentityPK"), ((IMetadataStruct)method).Name, ((IMetadataStruct)method.GetDataClass()).Name, method.GetDataClass().Namespace, ((IMetadataStruct)method.GetDataClass()).Name, entity.GetIdentifierCount(), num), (IMetadataObject)(object)method, "Parameters", ExceptionHelper.Instance);
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CompositeIdentifier_SetIdentityFK"), ((IMetadataStruct)method).Name, ((IMetadataStruct)method.GetDataClass()).Name, method.GetDataClass().Namespace, ((IMetadataStruct)entity).Name, ((IDataClass)entity).Namespace, entity.GetIdentifierCount(), num), (IMetadataObject)(object)method, "Parameters", ExceptionHelper.Instance);
		}
	}
}
