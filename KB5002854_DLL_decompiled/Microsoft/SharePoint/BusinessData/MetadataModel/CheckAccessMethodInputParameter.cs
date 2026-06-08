using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal class CheckAccessMethodInputParameter
{
	private object instance;

	private IParameter parameter;

	private TypeDescriptorCollection idTds;

	private IIdentifierCollection ids;

	private IMethodInstance methodInstance;

	private ITypeDescriptor collectionTypeDescriptor;

	private ITypeReflector typeReflector;

	private IDictionary<long, int> valueIndices;

	internal object ParameterInstance => instance;

	internal IParameter UnderlyingParameter => parameter;

	internal bool ExpectsIdentifierValues
	{
		get
		{
			if (idTds.Count > 0)
			{
				return ((IReadOnlyCollection<IIdentifier>)(object)ids).Count > 0;
			}
			return false;
		}
	}

	internal bool ExpectsMultipleIdentifierValues
	{
		get
		{
			if (collectionTypeDescriptor != null)
			{
				return ((IReadOnlyCollection<IIdentifier>)(object)ids).Count > 0;
			}
			return false;
		}
	}

	internal CheckAccessMethodInputParameter(IParameter parameter, IMethodInstance methodInstance, IIdentifierCollection ids)
	{
		this.parameter = parameter;
		this.methodInstance = methodInstance;
		this.ids = ids;
		typeReflector = this.parameter.TypeReflector;
	}

	internal void Initialize()
	{
		idTds = new TypeDescriptorCollection();
		instance = parameter.CreateDefaultInstance(methodInstance);
		if (parameter.GetRootTypeDescriptor().ContainsIdentifier)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = ((ITypeDescriptorInternal)parameter.GetRootTypeDescriptor()).GetTypeDescriptorsWithIdentifiers();
			bool flag = true;
			foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				bool flag2 = false;
				foreach (IIdentifier item2 in (IEnumerable<IIdentifier>)ids)
				{
					if (((IMetadataStruct)item2).Id == ((IMetadataStruct)item.GetIdentifier()).Id)
					{
						idTds.Add(item);
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					ITypeDescriptor val = (item.IsRoot() ? null : item.GetParentTypeDescriptor());
					while (val != null && !val.IsCollection)
					{
						val = (val.IsRoot() ? null : val.GetParentTypeDescriptor());
					}
					if (flag)
					{
						collectionTypeDescriptor = val;
						flag = false;
					}
					else if (val != collectionTypeDescriptor)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CheckAccessMethodInputParameter_MultipleCollectionRoots"), ((IMetadataStruct)val).Name, ((IMetadataStruct)val).Id, ((IMetadataStruct)collectionTypeDescriptor).Name, ((IMetadataStruct)collectionTypeDescriptor).Id));
					}
				}
			}
		}
		valueIndices = new Dictionary<long, int>();
		int num = 0;
		foreach (IIdentifier item3 in (IEnumerable<IIdentifier>)ids)
		{
			valueIndices[((IMetadataStruct)item3).Id] = num++;
		}
	}

	internal int SetIdentifierValues(object[] identifierValueArrayArray)
	{
		if (!ExpectsMultipleIdentifierValues && identifierValueArrayArray.Length != 1)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_CheckAccessMethodInputParameter_TooManyIds"), new object[3]
			{
				((IMetadataStruct)methodInstance.GetMethod()).Name,
				((IMetadataStruct)methodInstance.GetMethod()).Id,
				identifierValueArrayArray.Length
			}));
		}
		int num = 0;
		if (ExpectsMultipleIdentifierValues)
		{
			object obj = typeReflector.Instantiate(collectionTypeDescriptor, identifierValueArrayArray.Length, methodInstance);
			int num2 = 0;
			for (int i = 0; i < identifierValueArrayArray.Length; i++)
			{
				object[] identifierValueArray = (object[])identifierValueArrayArray[i];
				ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)collectionTypeDescriptor.GetChildTypeDescriptors())[0];
				object instanceObject = typeReflector.Instantiate(((IReadOnlyCollection<ITypeDescriptor>)(object)collectionTypeDescriptor.GetChildTypeDescriptors())[0], methodInstance);
				num += SetIdentifierValues(val, ref instanceObject, identifierValueArray);
				typeReflector.Set(val, collectionTypeDescriptor, ref obj, instanceObject, num2);
				num2++;
			}
			typeReflector.Set(collectionTypeDescriptor, parameter.GetRootTypeDescriptor(), ref instance, obj);
		}
		else
		{
			num += SetIdentifierValues(parameter.GetRootTypeDescriptor(), ref instance, (object[])identifierValueArrayArray[0]);
		}
		return num;
	}

	private int SetIdentifierValues(ITypeDescriptor instanceRoot, ref object instanceObject, object[] identifierValueArray)
	{
		int num = 0;
		foreach (ITypeDescriptor idTd in idTds)
		{
			IIdentifier identifier = idTd.GetIdentifier();
			object obj = identifierValueArray[valueIndices[((IMetadataStruct)identifier).Id]];
			Type dotNetType = typeReflector.GetDotNetType(idTd);
			if (obj == null || !dotNetType.IsAssignableFrom(obj.GetType()) || (obj == null && typeof(ValueType).IsAssignableFrom(dotNetType)) || (obj == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Entity_FindSpecificBadIdentifierType"), new object[3]
				{
					obj,
					(obj != null) ? obj.GetType().FullName : "",
					dotNetType.FullName
				}));
			}
			typeReflector.Set(idTd, instanceRoot, ref instanceObject, obj);
			num++;
		}
		return num;
	}
}
