using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Offlining;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RuntimeHelper : MarshalByRefObject, IRuntimeHelper
{
	private const string LooselyEncodedString = "{0}:{1}";

	private static object syncRoot = new object();

	private static RuntimeHelper instance;

	public static RuntimeHelper Instance
	{
		get
		{
			if (instance == null)
			{
				lock (syncRoot)
				{
					if (instance == null)
					{
						instance = new RuntimeHelper();
					}
				}
			}
			return instance;
		}
	}

	private RuntimeHelper()
	{
	}

	internal Identity TryExtractIdentity(IFieldValueDictionary fields)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		object[] array = TryExtractIdentifierValues(fields);
		Identity result = null;
		if (array != null)
		{
			result = new Identity(array);
		}
		return result;
	}

	internal object[] TryExtractIdentifierValues(IFieldValueDictionary fields)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		object[] array = new object[fields.ViewDefinition.Entity.GetIdentifierCount()];
		foreach (IField item in (IEnumerable<IField>)fields.ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item2.GetIdentifier();
				if (((IMetadataStruct)identifier.GetEntity()).Id == ((IMetadataStruct)fields.ViewDefinition.Entity).Id)
				{
					object obj = item.TypeDescriptor.GetParameter().TypeReflector.Get(item2, item.TypeDescriptor, fields[item]);
					array[identifier.OrdinalNumber] = obj;
				}
			}
		}
		object[] array2 = array;
		foreach (object obj2 in array2)
		{
			if (obj2 == null)
			{
				return null;
			}
		}
		return array;
	}

	public Identity ExtractIdentity(IFieldValueDictionary fields)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		object[] array = TryExtractIdentifierValues(fields);
		if (array == null)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_ViewDoesNotContainIdentity"), new object[3]
			{
				fields.ViewDefinition.Name,
				((IDataClass)fields.ViewDefinition.Entity).Namespace,
				((IMetadataStruct)fields.ViewDefinition.Entity).Name
			}));
		}
		return new Identity(array);
	}

	public T GetFirstItem<T>(IEnumerable collection) where T : class, IMetadataObject
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		for (int i = 0; i < 6; i++)
		{
			if (collection is IDictionary dictionary)
			{
				collection = dictionary.Values;
				continue;
			}
			IEnumerator enumerator = collection.GetEnumerator();
			if (enumerator.MoveNext())
			{
				if (enumerator.Current is T result)
				{
					return result;
				}
				collection = enumerator.Current as IEnumerable;
				if (collection == null)
				{
					Type type = enumerator.Current.GetType();
					if (!(type.GetGenericTypeDefinition() == typeof(KeyValuePair<, >)))
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionTypeMismatch"), new object[2]
						{
							enumerator.Current.GetType().FullName,
							typeof(T).FullName
						}));
					}
					object obj = type.InvokeMember("Value", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, enumerator.Current, null, CultureInfo.InvariantCulture);
					if (obj is T result2)
					{
						return result2;
					}
					collection = obj as IEnumerable;
					if (collection == null)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionTypeMismatch"), new object[2]
						{
							collection.GetType().FullName,
							typeof(T).FullName
						}));
					}
				}
				continue;
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionEmpty"), new object[1] { collection.GetType().FullName }));
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionTooDeep"), new object[2]
		{
			collection.GetType().FullName,
			6
		}));
	}

	public T[] FilterMetadataObjectsByProperty<T>(IEnumerable<T> collection, string propertyName, object propertyValue) where T : class, IMetadataObject
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (propertyValue == null)
		{
			throw new ArgumentNullException("propertyValue");
		}
		List<T> list = new List<T>(5);
		foreach (T item in collection)
		{
			INamedPropertyDictionary properties = ((IMetadataObject)item).GetProperties();
			if (((IReadOnlyCollection<KeyValuePair<string, object>>)(object)properties).Count > 0 && ((IReadOnlyCollection<KeyValuePair<string, object>>)(object)properties).Contains(new KeyValuePair<string, object>(propertyName, propertyValue)))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public T[] FilterMetadataObjectsByProperty<T>(IEnumerable<T> collection, string propertyName) where T : class, IMetadataObject
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		List<T> list = new List<T>(5);
		foreach (T item in collection)
		{
			INamedPropertyDictionary properties = ((IMetadataObject)item).GetProperties();
			if (((IReadOnlyCollection<KeyValuePair<string, object>>)(object)properties).Count > 0 && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propertyName))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public bool VerifyEntityInstanceReference(EntityInstanceReference reference, string lobsystemInstanceName)
	{
		if (reference == null)
		{
			throw new ArgumentNullException("reference");
		}
		if (string.IsNullOrEmpty(lobsystemInstanceName))
		{
			throw new ArgumentNullException("lobsystemInstanceName");
		}
		string text = reference.Serialize();
		int num = 0;
		int num2 = text.IndexOf(':', num);
		int num3 = int.Parse(text.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		num = num2 + 1 + num3;
		num2 = text.IndexOf(':', num);
		num3 = int.Parse(text.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		num = num2 + 1 + num3;
		num2 = text.IndexOf(':', num);
		num3 = int.Parse(text.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		num = num2 + 1 + num3;
		num2 = text.IndexOf(':', num);
		num3 = int.Parse(text.Substring(num, num2 - num), CultureInfo.InvariantCulture);
		return lobsystemInstanceName == text.Substring(num2 + 1, num3);
	}

	public bool VerifyEntityInstanceReference(EntityInstanceReference reference, string entityNamespace, string entityName, string specificFinderName)
	{
		if (reference == null)
		{
			throw new ArgumentNullException("reference");
		}
		if (string.IsNullOrEmpty(entityNamespace))
		{
			throw new ArgumentNullException("entityNamespace");
		}
		if (string.IsNullOrEmpty(entityName))
		{
			throw new ArgumentNullException("entityName");
		}
		if (string.IsNullOrEmpty(specificFinderName))
		{
			throw new ArgumentNullException("specificFinderName");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { entityNamespace.Length, entityNamespace }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { entityName.Length, entityName }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { specificFinderName.Length, specificFinderName }));
		return reference.Serialize().StartsWith(stringBuilder.ToString(), StringComparison.Ordinal);
	}

	public bool VerifyEntityInstanceReference(EntityInstanceReference reference, string entityNamespace, string entityName)
	{
		if (reference == null)
		{
			throw new ArgumentNullException("reference");
		}
		if (string.IsNullOrEmpty(entityNamespace))
		{
			throw new ArgumentNullException("entityNamespace");
		}
		if (string.IsNullOrEmpty(entityName))
		{
			throw new ArgumentNullException("entityName");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { entityNamespace.Length, entityNamespace }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { entityName.Length, entityName }));
		return reference.Serialize().StartsWith(stringBuilder.ToString(), StringComparison.Ordinal);
	}

	public IUserInputFilter GetUserInputFilterByName(IFilterCollection filters, string name)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			if (((IMetadataStruct)item.FilterDescriptor).Name == name)
			{
				IUserInputFilter val = (IUserInputFilter)(object)((item is IUserInputFilter) ? item : null);
				if (val != null)
				{
					return val;
				}
			}
		}
		throw new ObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_UserInputFilterNotFound"), new object[1] { name }));
	}

	public IOutputFilter GetOutputFilterByName(IFilterCollection filters, string name)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			if (((IMetadataStruct)item.FilterDescriptor).Name == name)
			{
				IOutputFilter val = (IOutputFilter)(object)((item is IOutputFilter) ? item : null);
				if (val != null)
				{
					return val;
				}
			}
		}
		throw new ObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_OutputFilterNotFound"), new object[1] { name }));
	}

	internal object ConvertToDynamicType(object source, ITypeDescriptor td)
	{
		if (typeof(IDataReader).IsAssignableFrom(source.GetType()))
		{
			IDataReader dataReader = (IDataReader)source;
			List<object> list = new List<object>();
			ITypeDescriptorCollection childTypeDescriptors = td.GetChildTypeDescriptors();
			ITypeDescriptor td2 = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
			while (dataReader.Read())
			{
				GenericAdapterObject genericAdapterObject = new GenericAdapterObject(((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count);
				for (int i = 0; i < dataReader.FieldCount; i++)
				{
					object value = ((!dataReader.IsDBNull(i)) ? dataReader.GetValue(i) : null);
					genericAdapterObject[dataReader.GetName(i)] = value;
				}
				list.Add(ConvertToDynamicType(genericAdapterObject, td2, td.GetParameter().TypeReflector));
			}
			dataReader.Close();
			return list.ToArray();
		}
		return ConvertToDynamicType(source, td, td.GetParameter().TypeReflector);
	}

	private object ConvertToDynamicType(object source, ITypeDescriptor td, ITypeReflector tr)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		if (td.IsLeaf() || source == null)
		{
			return source;
		}
		ITypeDescriptorCollection childTypeDescriptors = td.GetChildTypeDescriptors();
		if (td.IsCollection)
		{
			ITypeDescriptor firstItem = this.GetFirstItem<ITypeDescriptor>((IEnumerable)childTypeDescriptors);
			int collectionSize = tr.GetCollectionSize(td, source);
			IList list = new object[collectionSize];
			for (int i = 0; i < collectionSize; i++)
			{
				object source2 = tr.Get(firstItem, td, source, i);
				list[i] = ConvertToDynamicType(source2, firstItem, tr);
			}
			return list;
		}
		DynamicType val = new DynamicType(td.LobName, ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count);
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
		{
			object source3 = tr.Get(item, td, source);
			val.Add(item.LobName, ConvertToDynamicType(source3, item, tr));
		}
		return val;
	}

	internal object ConvertFromDynamicType(object source, ITypeDescriptor td)
	{
		ITypeReflector typeReflector = td.GetParameter().TypeReflector;
		ConvertFromDynamicType(source, td, typeReflector, out var result);
		return result;
	}

	private void ConvertFromDynamicType(object source, ITypeDescriptor td, ITypeReflector tr, out object result)
	{
		if (source == null)
		{
			result = null;
			return;
		}
		if (td.IsLeaf() || tr.GetDotNetType(td) == source.GetType())
		{
			result = source;
			return;
		}
		if (td.IsCollection)
		{
			IList list = source as IList;
			if (list == null)
			{
				IParameter parameter = td.GetParameter();
				IMethod method = parameter.GetMethod();
				IDataClass dataClass = method.GetDataClass();
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_InvalidDynamicTypeCollection"), list.GetType().FullName, ((IMetadataStruct)td).Id, ((IMetadataStruct)td).Name, ((IMetadataStruct)parameter).Name, ((IMetadataStruct)method).Name, ((IMetadataStruct)dataClass).Name, dataClass.Namespace));
			}
			result = tr.Instantiate(td, list.Count);
			ITypeDescriptor firstItem = this.GetFirstItem<ITypeDescriptor>((IEnumerable)td.GetChildTypeDescriptors());
			for (int i = 0; i < list.Count; i++)
			{
				ConvertFromDynamicType(list[i], firstItem, tr, out var result2);
				tr.Set(firstItem, td, ref result, result2, i);
			}
			return;
		}
		DynamicType val;
		if ((val = (DynamicType)((source is DynamicType) ? source : null)) != null)
		{
			result = tr.Instantiate(td);
			{
				object source2 = default(object);
				foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)td.GetChildTypeDescriptors())
				{
					val.TryGetValue(item.LobName, ref source2);
					ConvertFromDynamicType(source2, item, tr, out var result3);
					tr.Set(item, td, ref result, result3);
				}
				return;
			}
		}
		result = null;
	}

	internal IList<Pair<IEntity, Identity>> ExtractIdentity(IFieldValueDictionary fields, IAssociation association)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<long, object[]> dictionary = new Dictionary<long, object[]>();
		foreach (IEntity item in (IEnumerable<IEntity>)association.GetSources())
		{
			dictionary.Add(((IMetadataStruct)item).Id, new object[item.GetIdentifierCount()]);
		}
		foreach (IField item2 in (IEnumerable<IField>)fields.ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item2.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item3 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item3.GetIdentifier();
				if (item3.IsAssociationSet && ((IMetadataStruct)item3.GetAssociation()).Id == ((IMetadataStruct)association).Id)
				{
					object obj = item2.TypeDescriptor.GetParameter().TypeReflector.Get(item3, item2.TypeDescriptor, fields[item2]);
					dictionary[((IMetadataStruct)item3.GetIdentifier().GetEntity()).Id][identifier.OrdinalNumber] = obj;
				}
			}
		}
		List<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
		foreach (object[] value in dictionary.Values)
		{
			object[] array = value;
			foreach (object obj2 in array)
			{
				if (obj2 == null)
				{
					return list;
				}
			}
		}
		foreach (IEntity item4 in (IEnumerable<IEntity>)association.GetSources())
		{
			list.Add(new Pair<IEntity, Identity>(item4, new Identity(dictionary[((IMetadataStruct)item4).Id])));
		}
		return list;
	}

	internal Identity ExtractIdentity(IFieldValueDictionary fields, IAssociation association, IEntity entity)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		object[] array = new object[entity.GetIdentifierCount()];
		AssociationInfo associationInfo = new AssociationInfo(association);
		foreach (IField item in (IEnumerable<IField>)fields.ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item2.GetIdentifier();
				if (item2.IsAssociationSet && associationInfo.IsSameAssociation(item2.GetAssociation()) && ((IMetadataStruct)identifier.GetEntity()).Id == ((IMetadataStruct)entity).Id)
				{
					object obj = item.TypeDescriptor.GetParameter().TypeReflector.Get(item2, item.TypeDescriptor, fields[item]);
					array[identifier.OrdinalNumber] = obj;
				}
			}
		}
		Identity result = null;
		object[] array2 = array;
		foreach (object obj2 in array2)
		{
			if (obj2 == null)
			{
				return result;
			}
		}
		return new Identity(array);
	}

	internal void FixIdentity(IFieldValueDictionary fields, Identity newId)
	{
		IIdentifierCollection identifiers = fields.ViewDefinition.Entity.GetIdentifiers();
		object[] identifierValues = newId.GetIdentifierValues();
		foreach (IIdentifier item in (IEnumerable<IIdentifier>)identifiers)
		{
			_ = item;
		}
		IFieldValueDictionaryInternal fieldValueDictionaryInternal = fields as IFieldValueDictionaryInternal;
		foreach (IField item2 in (IEnumerable<IField>)fields.ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item2.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item3 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item3.GetIdentifier();
				if (((IMetadataStruct)identifier.GetEntity()).Id == ((IMetadataStruct)((IFieldValueDictionary)fieldValueDictionaryInternal).ViewDefinition.Entity).Id && !item3.IsAssociationSet)
				{
					object value = identifierValues[identifier.OrdinalNumber];
					string text = ((IMetadataStruct)item2.TypeDescriptor).Name;
					if (((IMetadataStruct)item2.TypeDescriptor).Id != ((IMetadataStruct)item3).Id)
					{
						text = text + "." + FieldValueHelpers.GetDotNotation(item2.TypeDescriptor, item3);
					}
					fieldValueDictionaryInternal.SetBypassingReadOnly(text, value);
				}
			}
		}
	}

	internal void FixIdentity(IFieldValueDictionary fields, Identity newId, IAssociation association, string entitynamespace, string entityname)
	{
		FixIdentity(fields, newId, new AssociationInfo(association), entitynamespace, entityname);
	}

	internal void FixIdentity(IFieldValueDictionary fields, Identity newId, AssociationInfo info, string entitynamespace, string entityname)
	{
		((IReadOnlyDictionary<string, IEntity>)(object)((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)info.GetSources())[entitynamespace])[entityname].GetIdentifiers();
		object[] identifierValues = newId.GetIdentifierValues();
		IFieldValueDictionaryInternal fieldValueDictionaryInternal = fields as IFieldValueDictionaryInternal;
		foreach (IField item in (IEnumerable<IField>)((IFieldValueDictionary)fieldValueDictionaryInternal).ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item2.GetIdentifier();
				IEntity entity = identifier.GetEntity();
				if (((IDataClass)entity).Namespace == entitynamespace && ((IMetadataStruct)entity).Name == entityname && item2.IsAssociationSet && info.IsSameAssociation(item2.GetAssociation()))
				{
					object value = identifierValues[identifier.OrdinalNumber];
					string text = ((IMetadataStruct)item.TypeDescriptor).Name;
					if (((IMetadataStruct)item.TypeDescriptor).Id != ((IMetadataStruct)item2).Id)
					{
						text = text + "." + FieldValueHelpers.GetDotNotation(item.TypeDescriptor, item2);
					}
					fieldValueDictionaryInternal.SetBypassingReadOnly(text, value);
				}
			}
		}
	}

	internal void FixIdentities(IFieldValueDictionary fields, AssociationEntityInstancesDictionary entityIdentities)
	{
		IFieldValueDictionaryInternal fieldValueDictionaryInternal = fields as IFieldValueDictionaryInternal;
		foreach (IField item in (IEnumerable<IField>)((IFieldValueDictionary)fieldValueDictionaryInternal).ViewDefinition.Fields)
		{
			ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.TypeDescriptor);
			if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count <= 0)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
			{
				IIdentifier identifier = item2.GetIdentifier();
				if (!item2.IsAssociationSet)
				{
					continue;
				}
				EntityInstanceCollection value = null;
				IAssociation association = item2.GetAssociation();
				if (!((Dictionary<IAssociation, EntityInstanceCollection>)(object)entityIdentities).TryGetValue(association, out value))
				{
					continue;
				}
				IEntity entity = identifier.GetEntity();
				Identity val = null;
				if (value != null)
				{
					foreach (IEntityInstance item3 in (List<IEntityInstance>)(object)value)
					{
						if (((IMetadataStruct)entity).Id == ((IMetadataStruct)item3.Entity).Id)
						{
							val = item3.GetIdentity();
							break;
						}
					}
				}
				object obj = null;
				if (val != null && !val.IsTemporary)
				{
					obj = val[(int)identifier.OrdinalNumber];
				}
				else
				{
					Type dotNetType = item2.GetParameter().TypeReflector.GetDotNetType(item2);
					if (!typeof(ValueType).IsAssignableFrom(dotNetType) || (dotNetType.IsGenericType && dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>))))
					{
						obj = null;
					}
					else
					{
						obj = DotNetTypeReflector.GetPrimitiveDefault(dotNetType);
						if (obj == null)
						{
							obj = Activator.CreateInstance(dotNetType);
						}
					}
				}
				string text = FieldValueHelpers.Escape(((IMetadataStruct)item.TypeDescriptor).Name);
				if (((IMetadataStruct)item.TypeDescriptor).Id != ((IMetadataStruct)item2).Id)
				{
					text = text + "." + FieldValueHelpers.GetDotNotation(item.TypeDescriptor, item2);
				}
				fieldValueDictionaryInternal.SetBypassingReadOnly(text, obj);
			}
		}
	}

	public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource);
		return entityDataTableAdapter.EntitiesAsDataTable;
	}

	public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, bool createSerializedIdColumn)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, createSerializedIdColumn);
		return entityDataTableAdapter.EntitiesAsDataTable;
	}

	public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int rowCount)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, rowCount);
		return entityDataTableAdapter.EntitiesAsDataTable;
	}

	public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int rowCount, bool createSerializedIdColumn)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, rowCount, createSerializedIdColumn);
		return entityDataTableAdapter.EntitiesAsDataTable;
	}

	public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int offsetFromStart, int rowCount)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		if (offsetFromStart < 0)
		{
			throw new ArgumentOutOfRangeException("offsetFromStart");
		}
		EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, (uint)offsetFromStart, rowCount);
		return entityDataTableAdapter.EntitiesAsDataTable;
	}

	public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int offsetFromStart, int rowCount, bool createSerializedIdColumn)
	{
		if (dataSource == null)
		{
			throw new ArgumentNullException("dataSource");
		}
		if (offsetFromStart < 0)
		{
			throw new ArgumentOutOfRangeException("offsetFromStart");
		}
		EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, (uint)offsetFromStart, rowCount, createSerializedIdColumn);
		return entityDataTableAdapter.EntitiesAsDataTable;
	}
}
