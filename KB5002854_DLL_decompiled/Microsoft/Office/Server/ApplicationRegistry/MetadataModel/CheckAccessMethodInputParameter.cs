using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class CheckAccessMethodInputParameter
{
	private object instance;

	private Parameter parameter;

	private TypeDescriptorCollection idTds;

	private IdentifierCollection ids;

	private MethodInstance methodInstance;

	private TypeDescriptor collectionTypeDescriptor;

	private ITypeReflector typeReflector;

	internal object ParameterInstance => instance;

	internal bool ExpectsIdentifierValues
	{
		get
		{
			if (idTds.Count > 0)
			{
				return ids.Count > 0;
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
				return ids.Count > 0;
			}
			return false;
		}
	}

	internal CheckAccessMethodInputParameter(Parameter parameter, MethodInstance methodInstance, IdentifierCollection ids)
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
		if (!parameter.GetRootTypeDescriptor().ContainsIdentifier)
		{
			return;
		}
		TypeDescriptorCollection typeDescriptorsWithIdentifiers = parameter.GetRootTypeDescriptor().GetTypeDescriptorsWithIdentifiers();
		bool flag = true;
		foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
		{
			bool flag2 = false;
			foreach (Identifier id in ids)
			{
				if (id.Id == item.GetIdentifier().Id)
				{
					idTds.Add(item);
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				TypeDescriptor typeDescriptor = (item.IsRoot() ? null : item.GetParentTypeDescriptor());
				while (typeDescriptor != null && !typeDescriptor.IsCollection)
				{
					typeDescriptor = (typeDescriptor.IsRoot() ? null : typeDescriptor.GetParentTypeDescriptor());
				}
				if (flag)
				{
					collectionTypeDescriptor = typeDescriptor;
					flag = false;
				}
				else if (typeDescriptor != collectionTypeDescriptor)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8615), typeDescriptor.Name, typeDescriptor.Id, collectionTypeDescriptor.Name, collectionTypeDescriptor.Id));
				}
			}
		}
	}

	internal int SetIdentifierValues(object[] identifierValueArrayArray)
	{
		if (!ExpectsMultipleIdentifierValues && identifierValueArrayArray.Length != 1)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8616), new object[3]
			{
				methodInstance.GetMethod().Name,
				methodInstance.GetMethod().Id,
				identifierValueArrayArray.Length
			}));
		}
		int num = 0;
		checked
		{
			if (ExpectsMultipleIdentifierValues)
			{
				object value = typeReflector.Instantiate(collectionTypeDescriptor, identifierValueArrayArray.Length, methodInstance);
				int num2 = 0;
				for (int i = 0; i < identifierValueArrayArray.Length; i = unchecked(i + 1))
				{
					object[] identifierValueArray = (object[])identifierValueArrayArray[i];
					TypeDescriptor instanceRoot = collectionTypeDescriptor.GetChildTypeDescriptors()[0];
					object value2 = typeReflector.Instantiate(collectionTypeDescriptor.GetChildTypeDescriptors()[0], methodInstance);
					num += SetIdentifierValues(instanceRoot, ref value2, identifierValueArray);
					typeReflector.Set(collectionTypeDescriptor, collectionTypeDescriptor, ref value, value2, num2);
					num2++;
				}
				typeReflector.Set(collectionTypeDescriptor, parameter.GetRootTypeDescriptor(), ref instance, value);
			}
			else
			{
				num += SetIdentifierValues(parameter.GetRootTypeDescriptor(), ref instance, (object[])identifierValueArrayArray[0]);
			}
			return num;
		}
	}

	private int SetIdentifierValues(TypeDescriptor instanceRoot, ref object instance, object[] identifierValueArray)
	{
		int num = 0;
		foreach (TypeDescriptor idTd in idTds)
		{
			Identifier identifier = idTd.GetIdentifier();
			object obj = identifierValueArray[identifier.OrdinalNumber];
			Type dotNetType = typeReflector.GetDotNetType(idTd);
			if (obj == null || !dotNetType.IsAssignableFrom(obj.GetType()) || (obj == null && typeof(ValueType).IsAssignableFrom(dotNetType)) || (obj == null && dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().FullName.Equals("System.Nullable`1")))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8663), new object[3]
				{
					obj,
					(obj != null) ? obj.GetType().FullName : "",
					dotNetType.FullName
				}));
			}
			typeReflector.Set(idTd, instanceRoot, ref instance, obj);
			num = checked(num + 1);
		}
		return num;
	}
}
