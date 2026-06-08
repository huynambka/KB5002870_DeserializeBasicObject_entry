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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Offlining;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200371E RID: 14110
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class RuntimeHelper : MarshalByRefObject, IRuntimeHelper
	{
		// Token: 0x06020A4A RID: 133706 RVA: 0x00B557F8 File Offset: 0x00B539F8
		private RuntimeHelper()
		{
		}

		// Token: 0x1700A64A RID: 42570
		// (get) Token: 0x06020A4B RID: 133707 RVA: 0x00B55800 File Offset: 0x00B53A00
		public static RuntimeHelper Instance
		{
			get
			{
				if (RuntimeHelper.instance == null)
				{
					lock (RuntimeHelper.syncRoot)
					{
						if (RuntimeHelper.instance == null)
						{
							RuntimeHelper.instance = new RuntimeHelper();
						}
					}
				}
				return RuntimeHelper.instance;
			}
		}

		// Token: 0x06020A4C RID: 133708 RVA: 0x00B55858 File Offset: 0x00B53A58
		internal Identity TryExtractIdentity(IFieldValueDictionary fields)
		{
			object[] array = this.TryExtractIdentifierValues(fields);
			Identity identity = null;
			if (array != null)
			{
				identity = new Identity(array);
			}
			return identity;
		}

		// Token: 0x06020A4D RID: 133709 RVA: 0x00B5587C File Offset: 0x00B53A7C
		internal object[] TryExtractIdentifierValues(IFieldValueDictionary fields)
		{
			if (fields == null)
			{
				throw new ArgumentNullException("fields");
			}
			object[] array = new object[fields.ViewDefinition.Entity.GetIdentifierCount()];
			foreach (IField field in fields.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						if (identifier.GetEntity().Id == fields.ViewDefinition.Entity.Id)
						{
							object obj = field.TypeDescriptor.GetParameter().TypeReflector.Get(typeDescriptor, field.TypeDescriptor, fields[field]);
							array[(int)identifier.OrdinalNumber] = obj;
						}
					}
				}
			}
			object[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i] == null)
				{
					return null;
				}
			}
			return array;
		}

		// Token: 0x06020A4E RID: 133710 RVA: 0x00B559C8 File Offset: 0x00B53BC8
		public Identity ExtractIdentity(IFieldValueDictionary fields)
		{
			object[] array = this.TryExtractIdentifierValues(fields);
			if (array == null)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_ViewDoesNotContainIdentity"), new object[]
				{
					fields.ViewDefinition.Name,
					fields.ViewDefinition.Entity.Namespace,
					fields.ViewDefinition.Entity.Name
				}));
			}
			return new Identity(array);
		}

		// Token: 0x06020A4F RID: 133711 RVA: 0x00B55A44 File Offset: 0x00B53C44
		public T GetFirstItem<T>(IEnumerable collection) where T : class, IMetadataObject
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			for (int i = 0; i < 6; i++)
			{
				IDictionary dictionary = collection as IDictionary;
				if (dictionary != null)
				{
					collection = dictionary.Values;
				}
				else
				{
					IEnumerator enumerator = collection.GetEnumerator();
					if (!enumerator.MoveNext())
					{
						throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionEmpty"), new object[] { collection.GetType().FullName }));
					}
					T t = enumerator.Current as T;
					if (t != null)
					{
						return t;
					}
					collection = enumerator.Current as IEnumerable;
					if (collection == null)
					{
						Type type = enumerator.Current.GetType();
						if (!(type.GetGenericTypeDefinition() == typeof(KeyValuePair<, >)))
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionTypeMismatch"), new object[]
							{
								enumerator.Current.GetType().FullName,
								typeof(T).FullName
							}));
						}
						object obj = type.InvokeMember("Value", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, enumerator.Current, null, CultureInfo.InvariantCulture);
						t = obj as T;
						if (t != null)
						{
							return t;
						}
						collection = obj as IEnumerable;
						if (collection == null)
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionTypeMismatch"), new object[]
							{
								collection.GetType().FullName,
								typeof(T).FullName
							}));
						}
					}
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_CollectionTooDeep"), new object[]
			{
				collection.GetType().FullName,
				6
			}));
		}

		// Token: 0x06020A50 RID: 133712 RVA: 0x00B55C4C File Offset: 0x00B53E4C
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
			foreach (T t in collection)
			{
				INamedPropertyDictionary properties = t.GetProperties();
				if (properties.Count > 0 && properties.Contains(new KeyValuePair<string, object>(propertyName, propertyValue)))
				{
					list.Add(t);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06020A51 RID: 133713 RVA: 0x00B55CF4 File Offset: 0x00B53EF4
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
			foreach (T t in collection)
			{
				INamedPropertyDictionary properties = t.GetProperties();
				if (properties.Count > 0 && properties.ContainsKey(propertyName))
				{
					list.Add(t);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06020A52 RID: 133714 RVA: 0x00B55D88 File Offset: 0x00B53F88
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

		// Token: 0x06020A53 RID: 133715 RVA: 0x00B55E60 File Offset: 0x00B54060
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
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { entityNamespace.Length, entityNamespace }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { entityName.Length, entityName }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { specificFinderName.Length, specificFinderName }));
			return reference.Serialize().StartsWith(stringBuilder.ToString(), StringComparison.Ordinal);
		}

		// Token: 0x06020A54 RID: 133716 RVA: 0x00B55F60 File Offset: 0x00B54160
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
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { entityNamespace.Length, entityNamespace }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { entityName.Length, entityName }));
			return reference.Serialize().StartsWith(stringBuilder.ToString(), StringComparison.Ordinal);
		}

		// Token: 0x06020A55 RID: 133717 RVA: 0x00B5601C File Offset: 0x00B5421C
		public IUserInputFilter GetUserInputFilterByName(IFilterCollection filters, string name)
		{
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			foreach (IFilter filter in filters)
			{
				if (filter.FilterDescriptor.Name == name)
				{
					IUserInputFilter userInputFilter = filter as IUserInputFilter;
					if (userInputFilter != null)
					{
						return userInputFilter;
					}
				}
			}
			throw new ObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_UserInputFilterNotFound"), new object[] { name }));
		}

		// Token: 0x06020A56 RID: 133718 RVA: 0x00B560D0 File Offset: 0x00B542D0
		public IOutputFilter GetOutputFilterByName(IFilterCollection filters, string name)
		{
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			foreach (IFilter filter in filters)
			{
				if (filter.FilterDescriptor.Name == name)
				{
					IOutputFilter outputFilter = filter as IOutputFilter;
					if (outputFilter != null)
					{
						return outputFilter;
					}
				}
			}
			throw new ObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_OutputFilterNotFound"), new object[] { name }));
		}

		// Token: 0x06020A57 RID: 133719 RVA: 0x00B56184 File Offset: 0x00B54384
		internal object ConvertToDynamicType(object source, ITypeDescriptor td)
		{
			if (typeof(IDataReader).IsAssignableFrom(source.GetType()))
			{
				IDataReader dataReader = (IDataReader)source;
				List<object> list = new List<object>();
				ITypeDescriptorCollection childTypeDescriptors = td.GetChildTypeDescriptors();
				ITypeDescriptor typeDescriptor = childTypeDescriptors[0];
				while (dataReader.Read())
				{
					GenericAdapterObject genericAdapterObject = new GenericAdapterObject(childTypeDescriptors.Count);
					for (int i = 0; i < dataReader.FieldCount; i++)
					{
						object obj;
						if (dataReader.IsDBNull(i))
						{
							obj = null;
						}
						else
						{
							obj = dataReader.GetValue(i);
						}
						genericAdapterObject[dataReader.GetName(i)] = obj;
					}
					list.Add(this.ConvertToDynamicType(genericAdapterObject, typeDescriptor, td.GetParameter().TypeReflector));
				}
				dataReader.Close();
				return list.ToArray();
			}
			return this.ConvertToDynamicType(source, td, td.GetParameter().TypeReflector);
		}

		// Token: 0x06020A58 RID: 133720 RVA: 0x00B56258 File Offset: 0x00B54458
		private object ConvertToDynamicType(object source, ITypeDescriptor td, ITypeReflector tr)
		{
			if (td.IsLeaf() || source == null)
			{
				return source;
			}
			ITypeDescriptorCollection childTypeDescriptors = td.GetChildTypeDescriptors();
			if (td.IsCollection)
			{
				ITypeDescriptor firstItem = this.GetFirstItem<ITypeDescriptor>(childTypeDescriptors);
				int collectionSize = tr.GetCollectionSize(td, source);
				IList list = new object[collectionSize];
				for (int i = 0; i < collectionSize; i++)
				{
					object obj = tr.Get(firstItem, td, source, i);
					list[i] = this.ConvertToDynamicType(obj, firstItem, tr);
				}
				return list;
			}
			DynamicType dynamicType = new DynamicType(td.LobName, childTypeDescriptors.Count);
			foreach (ITypeDescriptor typeDescriptor in childTypeDescriptors)
			{
				object obj2 = tr.Get(typeDescriptor, td, source);
				dynamicType.Add(typeDescriptor.LobName, this.ConvertToDynamicType(obj2, typeDescriptor, tr));
			}
			return dynamicType;
		}

		// Token: 0x06020A59 RID: 133721 RVA: 0x00B56340 File Offset: 0x00B54540
		internal object ConvertFromDynamicType(object source, ITypeDescriptor td)
		{
			ITypeReflector typeReflector = td.GetParameter().TypeReflector;
			object obj;
			this.ConvertFromDynamicType(source, td, typeReflector, out obj);
			return obj;
		}

		// Token: 0x06020A5A RID: 133722 RVA: 0x00B56368 File Offset: 0x00B54568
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
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_RuntimeHelper_InvalidDynamicTypeCollection"), new object[]
					{
						list.GetType().FullName,
						td.Id,
						td.Name,
						parameter.Name,
						method.Name,
						dataClass.Name,
						dataClass.Namespace
					}));
				}
				result = tr.Instantiate(td, list.Count);
				ITypeDescriptor firstItem = this.GetFirstItem<ITypeDescriptor>(td.GetChildTypeDescriptors());
				for (int i = 0; i < list.Count; i++)
				{
					object obj;
					this.ConvertFromDynamicType(list[i], firstItem, tr, out obj);
					tr.Set(firstItem, td, ref result, obj, i);
				}
				return;
			}
			else
			{
				DynamicType dynamicType;
				if ((dynamicType = source as DynamicType) != null)
				{
					result = tr.Instantiate(td);
					foreach (ITypeDescriptor typeDescriptor in td.GetChildTypeDescriptors())
					{
						object obj2;
						dynamicType.TryGetValue(typeDescriptor.LobName, out obj2);
						object obj3;
						this.ConvertFromDynamicType(obj2, typeDescriptor, tr, out obj3);
						tr.Set(typeDescriptor, td, ref result, obj3);
					}
					return;
				}
				result = null;
				return;
			}
		}

		// Token: 0x06020A5B RID: 133723 RVA: 0x00B56520 File Offset: 0x00B54720
		internal IList<Pair<IEntity, Identity>> ExtractIdentity(IFieldValueDictionary fields, IAssociation association)
		{
			Dictionary<long, object[]> dictionary = new Dictionary<long, object[]>();
			foreach (IEntity entity in association.GetSources())
			{
				dictionary.Add(entity.Id, new object[entity.GetIdentifierCount()]);
			}
			foreach (IField field in fields.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						if (typeDescriptor.IsAssociationSet && typeDescriptor.GetAssociation().Id == association.Id)
						{
							object obj = field.TypeDescriptor.GetParameter().TypeReflector.Get(typeDescriptor, field.TypeDescriptor, fields[field]);
							dictionary[typeDescriptor.GetIdentifier().GetEntity().Id][(int)identifier.OrdinalNumber] = obj;
						}
					}
				}
			}
			List<Pair<IEntity, Identity>> list = new List<Pair<IEntity, Identity>>();
			foreach (object[] array in dictionary.Values)
			{
				object[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] == null)
					{
						return list;
					}
				}
			}
			foreach (IEntity entity2 in association.GetSources())
			{
				list.Add(new Pair<IEntity, Identity>(entity2, new Identity(dictionary[entity2.Id])));
			}
			return list;
		}

		// Token: 0x06020A5C RID: 133724 RVA: 0x00B5675C File Offset: 0x00B5495C
		internal Identity ExtractIdentity(IFieldValueDictionary fields, IAssociation association, IEntity entity)
		{
			object[] array = new object[entity.GetIdentifierCount()];
			AssociationInfo associationInfo = new AssociationInfo(association);
			foreach (IField field in fields.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						if (typeDescriptor.IsAssociationSet && associationInfo.IsSameAssociation(typeDescriptor.GetAssociation()) && identifier.GetEntity().Id == entity.Id)
						{
							object obj = field.TypeDescriptor.GetParameter().TypeReflector.Get(typeDescriptor, field.TypeDescriptor, fields[field]);
							array[(int)identifier.OrdinalNumber] = obj;
						}
					}
				}
			}
			Identity identity = null;
			object[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i] == null)
				{
					return identity;
				}
			}
			return new Identity(array);
		}

		// Token: 0x06020A5D RID: 133725 RVA: 0x00B568B8 File Offset: 0x00B54AB8
		internal void FixIdentity(IFieldValueDictionary fields, Identity newId)
		{
			IIdentifierCollection identifiers = fields.ViewDefinition.Entity.GetIdentifiers();
			object[] identifierValues = newId.GetIdentifierValues();
			foreach (IIdentifier identifier in identifiers)
			{
			}
			IFieldValueDictionaryInternal fieldValueDictionaryInternal = fields as IFieldValueDictionaryInternal;
			foreach (IField field in fields.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier2 = typeDescriptor.GetIdentifier();
						if (identifier2.GetEntity().Id == fieldValueDictionaryInternal.ViewDefinition.Entity.Id && !typeDescriptor.IsAssociationSet)
						{
							object obj = identifierValues[(int)identifier2.OrdinalNumber];
							string text = field.TypeDescriptor.Name;
							if (field.TypeDescriptor.Id != typeDescriptor.Id)
							{
								text = text + "." + FieldValueHelpers.GetDotNotation(field.TypeDescriptor, typeDescriptor);
							}
							fieldValueDictionaryInternal.SetBypassingReadOnly(text, obj);
						}
					}
				}
			}
		}

		// Token: 0x06020A5E RID: 133726 RVA: 0x00B56A40 File Offset: 0x00B54C40
		internal void FixIdentity(IFieldValueDictionary fields, Identity newId, IAssociation association, string entitynamespace, string entityname)
		{
			this.FixIdentity(fields, newId, new AssociationInfo(association), entitynamespace, entityname);
		}

		// Token: 0x06020A5F RID: 133727 RVA: 0x00B56A54 File Offset: 0x00B54C54
		internal void FixIdentity(IFieldValueDictionary fields, Identity newId, AssociationInfo info, string entitynamespace, string entityname)
		{
			info.GetSources()[entitynamespace][entityname].GetIdentifiers();
			object[] identifierValues = newId.GetIdentifierValues();
			IFieldValueDictionaryInternal fieldValueDictionaryInternal = fields as IFieldValueDictionaryInternal;
			foreach (IField field in fieldValueDictionaryInternal.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						IEntity entity = identifier.GetEntity();
						if (entity.Namespace == entitynamespace && entity.Name == entityname && typeDescriptor.IsAssociationSet && info.IsSameAssociation(typeDescriptor.GetAssociation()))
						{
							object obj = identifierValues[(int)identifier.OrdinalNumber];
							string text = field.TypeDescriptor.Name;
							if (field.TypeDescriptor.Id != typeDescriptor.Id)
							{
								text = text + "." + FieldValueHelpers.GetDotNotation(field.TypeDescriptor, typeDescriptor);
							}
							fieldValueDictionaryInternal.SetBypassingReadOnly(text, obj);
						}
					}
				}
			}
		}

		// Token: 0x06020A60 RID: 133728 RVA: 0x00B56BE0 File Offset: 0x00B54DE0
		internal void FixIdentities(IFieldValueDictionary fields, AssociationEntityInstancesDictionary entityIdentities)
		{
			IFieldValueDictionaryInternal fieldValueDictionaryInternal = fields as IFieldValueDictionaryInternal;
			foreach (IField field in fieldValueDictionaryInternal.ViewDefinition.Fields)
			{
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
				if (typeDescriptorsWithIdentifiers.Count > 0)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						if (typeDescriptor.IsAssociationSet)
						{
							Microsoft.BusinessData.Runtime.EntityInstanceCollection entityInstanceCollection = null;
							IAssociation association = typeDescriptor.GetAssociation();
							if (entityIdentities.TryGetValue(association, out entityInstanceCollection))
							{
								IEntity entity = identifier.GetEntity();
								Identity identity = null;
								if (entityInstanceCollection != null)
								{
									foreach (IEntityInstance entityInstance in entityInstanceCollection)
									{
										if (entity.Id == entityInstance.Entity.Id)
										{
											identity = entityInstance.GetIdentity();
											break;
										}
									}
								}
								object obj;
								if (identity != null && !identity.IsTemporary)
								{
									obj = identity[(int)identifier.OrdinalNumber];
								}
								else
								{
									Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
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
								string text = FieldValueHelpers.Escape(field.TypeDescriptor.Name);
								if (field.TypeDescriptor.Id != typeDescriptor.Id)
								{
									text = text + "." + FieldValueHelpers.GetDotNotation(field.TypeDescriptor, typeDescriptor);
								}
								fieldValueDictionaryInternal.SetBypassingReadOnly(text, obj);
							}
						}
					}
				}
			}
		}

		// Token: 0x06020A61 RID: 133729 RVA: 0x00B56E1C File Offset: 0x00B5501C
		public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource);
			return entityDataTableAdapter.EntitiesAsDataTable;
		}

		// Token: 0x06020A62 RID: 133730 RVA: 0x00B56E44 File Offset: 0x00B55044
		public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, bool createSerializedIdColumn)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, createSerializedIdColumn);
			return entityDataTableAdapter.EntitiesAsDataTable;
		}

		// Token: 0x06020A63 RID: 133731 RVA: 0x00B56E70 File Offset: 0x00B55070
		public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int rowCount)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, rowCount);
			return entityDataTableAdapter.EntitiesAsDataTable;
		}

		// Token: 0x06020A64 RID: 133732 RVA: 0x00B56E9C File Offset: 0x00B5509C
		public DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int rowCount, bool createSerializedIdColumn)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(dataSource, rowCount, createSerializedIdColumn);
			return entityDataTableAdapter.EntitiesAsDataTable;
		}

		// Token: 0x06020A65 RID: 133733 RVA: 0x00B56EC8 File Offset: 0x00B550C8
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

		// Token: 0x06020A66 RID: 133734 RVA: 0x00B56F04 File Offset: 0x00B55104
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

		// Token: 0x0401A9F5 RID: 109045
		private const string LooselyEncodedString = "{0}:{1}";

		// Token: 0x0401A9F6 RID: 109046
		private static object syncRoot = new object();

		// Token: 0x0401A9F7 RID: 109047
		private static RuntimeHelper instance;
	}
}
