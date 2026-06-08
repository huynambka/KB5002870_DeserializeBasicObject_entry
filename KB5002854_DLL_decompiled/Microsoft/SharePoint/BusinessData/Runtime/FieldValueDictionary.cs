using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[ClientCallableType(ServerTypeId = "5BC2B16A-0BEE-449A-9EF0-8A504CA2AD22", Name = "EntityFieldValueDictionary", ExpandoFieldsPropertyName = "fieldNames_Client", GetExpandoFieldValueMethodName = "GetFieldValue_Client")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class FieldValueDictionary : MarshalByRefObject, IFieldValueDictionaryInternal, IFieldValueDictionary
{
	private View view;

	private object[] dataSources;

	private HashCode originalHash;

	private HashCode currentHash;

	private IList<ITypeDescriptor> rootTypeDescriptors;

	private bool hasRootTd;

	private bool isDirty;

	private bool honorReadOnly;

	private IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> sharedCachePointer;

	private bool isFdnSpecified;

	private List<string> allFieldsDotNotations;

	internal string[] fieldNames_Client
	{
		get
		{
			if (!isFdnSpecified && allFieldsDotNotations == null)
			{
				allFieldsDotNotations = FieldValueHelpers.GetAllFieldsDotNotation(ViewDefinition, dataSources);
			}
			return allFieldsDotNotations.ToArray();
		}
	}

	public IView ViewDefinition => (IView)(object)view;

	public object this[IField field]
	{
		get
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (hasRootTd)
			{
				ITypeDescriptor val = rootTypeDescriptors[0];
				ITypeReflector typeReflector = val.GetParameter().TypeReflector;
				if (originalHash == (HashCode)null && Util.IsMutable(typeReflector.GetDotNetType(val)))
				{
					originalHash = CalculateHashCode();
				}
				return typeReflector.Get(field.TypeDescriptor, val, dataSources[0]);
			}
			int num = 0;
			foreach (ITypeDescriptor rootTypeDescriptor in rootTypeDescriptors)
			{
				if (((IMetadataStruct)rootTypeDescriptor).Id == ((IMetadataStruct)field.TypeDescriptor).Id)
				{
					if (originalHash == (HashCode)null && Util.IsMutable(rootTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(rootTypeDescriptor)))
					{
						originalHash = CalculateHashCode();
					}
					return RuleInterpretingTypeReflector.GetParameterRootValue(rootTypeDescriptor, dataSources[num]);
				}
				num++;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_FieldNotFound"), field.Name, ((IMetadataStruct)field.TypeDescriptor.GetParameter()).Name, field.TypeDescriptor.GetParameter().GetMethod(), field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
				.Namespace, ((IMetadataStruct)field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()).Name));
			}
			set
			{
				if (field == null)
				{
					throw new ArgumentNullException("field");
				}
				if (honorReadOnly && field.TypeDescriptor.ContainsReadOnly)
				{
					throw new InvalidOperationException("Value is read-only.");
				}
				if (originalHash == (HashCode)null)
				{
					originalHash = CalculateHashCode();
				}
				if (hasRootTd)
				{
					ITypeDescriptor val = rootTypeDescriptors[0];
					val.GetParameter().TypeReflector.Set(field.TypeDescriptor, val, ref dataSources[0], value);
				}
				else
				{
					if (Util.AreTypesIncompatible(field.TypeDescriptor, value, field.TypeDescriptor.GetParameter().TypeReflector))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetTypeReflector_TypeOfValueCannotBeCastToTypeDescriptorType"), ((IMetadataStruct)field.TypeDescriptor).Name, (value == null) ? "<null>" : value.GetType().FullName, field.TypeDescriptor.TypeName, field.TypeDescriptor.GetParameter().TypeReflector.GetDotNetType(field.TypeDescriptor).FullName, ((IMetadataStruct)field.TypeDescriptor.GetParameter()).Name, field.TypeDescriptor.GetParameter().GetMethod(), field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
							.Namespace, ((IMetadataStruct)field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()).Name));
						}
						int num = 0;
						bool flag = false;
						foreach (ITypeDescriptor rootTypeDescriptor in rootTypeDescriptors)
						{
							if (((IMetadataStruct)rootTypeDescriptor).Id == ((IMetadataStruct)field.TypeDescriptor).Id)
							{
								dataSources[num] = RuleInterpretingTypeReflector.SetParameterRootValue(rootTypeDescriptor, value);
								flag = true;
								break;
							}
							num++;
						}
						if (!flag)
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_FieldNotFound"), field.Name, ((IMetadataStruct)field.TypeDescriptor.GetParameter()).Name, field.TypeDescriptor.GetParameter().GetMethod(), field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Namespace, ((IMetadataStruct)field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()).Name));
							}
						}
						SetDirty();
					}
				}

				public object this[string fieldDotNotation]
				{
					get
					{
						if (string.IsNullOrEmpty(fieldDotNotation))
						{
							throw new ArgumentNullException("fieldDotNotation");
						}
						if (isFdnSpecified)
						{
							object obj = dataSources[0];
							DynamicType val = (DynamicType)((obj is DynamicType) ? obj : null);
							if (val == null || !val.ContainsKey(fieldDotNotation))
							{
								return null;
							}
							return val[fieldDotNotation];
						}
						if (originalHash == (HashCode)null && Util.IsMutable(FieldValueHelpers.GetTypeByDotNotation(ViewDefinition, fieldDotNotation, sharedCachePointer)))
						{
							originalHash = CalculateHashCode();
						}
						if (hasRootTd)
						{
							return FieldValueHelpers.GetValue(dataSources[0], rootTypeDescriptors[0], fieldDotNotation, sharedCachePointer);
						}
						return FieldValueHelpers.GetValue(dataSources, rootTypeDescriptors, fieldDotNotation, sharedCachePointer);
					}
					set
					{
						if (string.IsNullOrEmpty(fieldDotNotation))
						{
							throw new ArgumentNullException("fieldDotNotation");
						}
						if (originalHash == (HashCode)null)
						{
							originalHash = CalculateHashCode();
						}
						if (hasRootTd)
						{
							FieldValueHelpers.SetValue(dataSources[0], rootTypeDescriptors[0], fieldDotNotation, value, honorReadOnly, sharedCachePointer);
						}
						else
						{
							FieldValueHelpers.SetValue(dataSources, rootTypeDescriptors, fieldDotNotation, value, honorReadOnly, sharedCachePointer);
						}
						SetDirty();
					}
				}

				internal bool IsDirty => isDirty;

				internal HashCode PreviousHash
				{
					get
					{
						if (originalHash == (HashCode)null)
						{
							originalHash = CalculateHashCode();
						}
						return originalHash;
					}
				}

				internal object AdapterObject => dataSources[0];

				public FieldValueDictionary(View view)
					: this(view, ignoreReadOnly: false)
				{
				}

				internal FieldValueDictionary(View view, object adapterObject)
					: this(view, adapterObject, new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>())
				{
				}

				internal FieldValueDictionary(View view, List<string> fieldDotNotations, object adapterObject)
					: this(view, adapterObject, new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>())
				{
					isFdnSpecified = true;
					allFieldsDotNotations = new List<string>(fieldDotNotations);
				}

				internal FieldValueDictionary(View view, object adapterObject, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> sharedCache)
				{
					if (view == null)
					{
						throw new ArgumentNullException("view");
					}
					this.view = view;
					hasRootTd = !view.IsOfParameters;
					rootTypeDescriptors = new List<ITypeDescriptor>(view.RootTypeDescriptors);
					dataSources = new object[1] { adapterObject };
					honorReadOnly = true;
					if (sharedCache == null)
					{
						sharedCache = new Dictionary<string, IList<FieldValueHelpers.DotNotationAction>>();
					}
					sharedCachePointer = sharedCache;
					view.CacheStructureToUse = sharedCache;
				}

				internal FieldValueDictionary(View view, bool ignoreReadOnly)
				{
					if (view == null)
					{
						throw new ArgumentNullException("view");
					}
					this.view = view;
					hasRootTd = !view.IsOfParameters;
					rootTypeDescriptors = new List<ITypeDescriptor>(view.RootTypeDescriptors);
					honorReadOnly = !ignoreReadOnly;
					sharedCachePointer = view.CacheStructureToUse;
					InitializeDefaultValues();
				}

				private void InitializeDefaultValues()
				{
					ITypeReflector val = null;
					if (hasRootTd)
					{
						val = rootTypeDescriptors[0].GetParameter().TypeReflector;
						object obj = ((!(val is RuleInterpretingTypeReflector ruleInterpretingTypeReflector)) ? val.Instantiate(rootTypeDescriptors[0], view.MethodInstance) : ruleInterpretingTypeReflector.InternalTypeReflector.Instantiate(rootTypeDescriptors[0], view.MethodInstance));
						dataSources = new object[1] { obj };
					}
					else
					{
						dataSources = new object[rootTypeDescriptors.Count];
						int num = 0;
						foreach (ITypeDescriptor rootTypeDescriptor in rootTypeDescriptors)
						{
							val = rootTypeDescriptor.GetParameter().TypeReflector;
							object obj2 = ((!(val is RuleInterpretingTypeReflector ruleInterpretingTypeReflector2)) ? val.Instantiate(rootTypeDescriptor, view.MethodInstance) : ruleInterpretingTypeReflector2.InternalTypeReflector.Instantiate(rootTypeDescriptor, view.MethodInstance));
							dataSources[num] = obj2;
							num++;
						}
					}
					originalHash = CalculateHashCode();
				}

				public HashCode CalculateHashCode()
				{
					//IL_0022: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Expected O, but got Unknown
					if (currentHash == (HashCode)null)
					{
						byte[] array = FieldValueHelpers.CalculateHashCode(ViewDefinition, dataSources);
						currentHash = new HashCode(array);
						if (originalHash == (HashCode)null)
						{
							originalHash = currentHash;
						}
					}
					return currentHash;
				}

				public void FromXml(string xml)
				{
					if (string.IsNullOrEmpty(xml))
					{
						throw new ArgumentNullException("xml");
					}
					if (originalHash == (HashCode)null)
					{
						originalHash = CalculateHashCode();
					}
					dataSources = FieldValueHelpers.Deserialize(ViewDefinition, xml, dataSources);
					SetDirty();
				}

				[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Input xml is null or empty")]
				[ClientCallableMethod(Name = "FromXml")]
				internal void FromXml_Client([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)] string xml)
				{
					FromXml(xml);
				}

				public string ToXml()
				{
					return FieldValueHelpers.Serialize(ViewDefinition, dataSources);
				}

				[ClientCallableMethod(Name = "ToXml")]
				internal string ToXml_Client()
				{
					return ToXml();
				}

				void IFieldValueDictionaryInternal.InstantiateAndSet(string fieldDotNotation, object value)
				{
					if (fieldDotNotation == null)
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					if (originalHash == (HashCode)null)
					{
						originalHash = CalculateHashCode();
					}
					FieldValueHelpers.InstantiatePath(dataSources[0], rootTypeDescriptors[0], fieldDotNotation, view.MethodInstance, honorReadOnly, sharedCachePointer);
					FieldValueHelpers.SetValue(dataSources[0], rootTypeDescriptors[0], fieldDotNotation, value, honorReadOnly, sharedCachePointer);
					SetDirty();
				}

				public object CreateInstance(string fieldDotNotation)
				{
					if (string.IsNullOrEmpty(fieldDotNotation))
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(ViewDefinition, fieldDotNotation, sharedCachePointer);
					return typeDescriptorByDotNotation.GetParameter().TypeReflector.Instantiate(typeDescriptorByDotNotation);
				}

				public object CreateCollectionInstance(string fieldDotNotation, int size)
				{
					if (string.IsNullOrEmpty(fieldDotNotation))
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(ViewDefinition, fieldDotNotation, sharedCachePointer);
					return typeDescriptorByDotNotation.GetParameter().TypeReflector.Instantiate(typeDescriptorByDotNotation, size);
				}

				[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the given field dot notations is null or empty")]
				[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
				[ClientCallableMethod(Name = "CreateInstance")]
				internal void CreateInstance_Client([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string fieldInstanceDotNotation, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "4", Type = ClientCallableConstraintType.NotEmpty)] string fieldDotNotation)
				{
					if (string.IsNullOrEmpty(fieldInstanceDotNotation))
					{
						throw new ArgumentNullException("fieldInstanceDotNotation");
					}
					if (string.IsNullOrEmpty(fieldDotNotation))
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					SetFieldValue_Client(fieldInstanceDotNotation, CreateInstance(fieldDotNotation));
				}

				[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
				[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist")]
				[ClientCallableMethod(Name = "CreateCollectionInstance")]
				internal void CreateCollectionInstance_Client([ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(FixedId = "2", Type = ClientCallableConstraintType.NotEmpty)] string fieldDotNotation, [ClientCallableConstraint(FixedId = "3", Type = ClientCallableConstraintType.MinValue, Value = 0)] int size)
				{
					if (string.IsNullOrEmpty(fieldDotNotation))
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					SetFieldValue_Client(fieldDotNotation, CreateCollectionInstance(fieldDotNotation, size));
				}

				public int GetCollectionSize(string fieldDotNotation)
				{
					if (string.IsNullOrEmpty(fieldDotNotation))
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					object obj = this[fieldDotNotation];
					ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(ViewDefinition, fieldDotNotation, sharedCachePointer);
					return typeDescriptorByDotNotation.GetParameter().TypeReflector.GetCollectionSize(typeDescriptorByDotNotation, obj);
				}

				[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
				[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation doesn't exist.")]
				[ClientCallableMethod(Name = "GetCollectionSize")]
				internal int GetCollectionSize_Client(string fieldDotNotation)
				{
					return GetCollectionSize(fieldDotNotation);
				}

				internal object GetFieldValue_Client(string fieldDotNotation)
				{
					return this[fieldDotNotation];
				}

				[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Field dot notation is null or empty")]
				[ClientCallableExceptionConstraint(FixedId = "invalidoperation", ErrorType = typeof(InvalidOperationException), Condition = "Type descriptor with the given dot notation does not exist.")]
				[ClientCallableMethod(Name = "SetFieldValue", SetExpandoFieldValueIndexer = true)]
				internal void SetFieldValue_Client(string fieldDotNotation, object value)
				{
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0038: Unknown result type (might be due to invalid IL or missing references)
					//IL_0047: Unknown result type (might be due to invalid IL or missing references)
					//IL_0056: Unknown result type (might be due to invalid IL or missing references)
					object value2 = value;
					try
					{
						if (value != null)
						{
							Type typeByDotNotation = FieldValueHelpers.GetTypeByDotNotation((IView)(object)view, fieldDotNotation);
							value2 = FieldValueHelpers.ChangeCsomDataType(value, typeByDotNotation);
						}
						this[fieldDotNotation] = value2;
					}
					catch (FormatException ex)
					{
						throw new RuntimeException(ex.Message);
					}
					catch (InvalidCastException ex2)
					{
						throw new RuntimeException(ex2.Message);
					}
					catch (NullReferenceException ex3)
					{
						throw new RuntimeException(ex3.Message);
					}
					catch (OverflowException ex4)
					{
						throw new RuntimeException(ex4.Message);
					}
				}

				internal void SetDirty()
				{
					isDirty = true;
					if (originalHash == (HashCode)null)
					{
						originalHash = CalculateHashCode();
					}
					currentHash = null;
				}

				internal void AcceptChangesAsOriginal()
				{
					currentHash = null;
					originalHash = null;
					isDirty = false;
				}

				void IFieldValueDictionaryInternal.SetBypassingReadOnly(string fieldDotNotation, object value)
				{
					if (string.IsNullOrEmpty(fieldDotNotation))
					{
						throw new ArgumentNullException("fieldDotNotation");
					}
					if (originalHash == (HashCode)null)
					{
						originalHash = CalculateHashCode();
					}
					if (hasRootTd)
					{
						FieldValueHelpers.SetValue(dataSources[0], rootTypeDescriptors[0], fieldDotNotation, value, honorReadOnly: false, sharedCachePointer);
					}
					else
					{
						FieldValueHelpers.SetValue(dataSources, rootTypeDescriptors, fieldDotNotation, value, honorReadOnly: false, sharedCachePointer);
					}
					SetDirty();
				}

				void IFieldValueDictionaryInternal.SetIgnoringReadOnly(IField field, object value)
				{
					if (originalHash == (HashCode)null)
					{
						originalHash = CalculateHashCode();
					}
					ITypeDescriptor root = rootTypeDescriptors[0];
					SetRecursiveIgnoringReadOnly(root, field.TypeDescriptor, ref dataSources[0], value);
					SetDirty();
				}

				private void SetRecursiveIgnoringReadOnly(ITypeDescriptor root, ITypeDescriptor child, ref object adapter, object value)
				{
					if (originalHash == (HashCode)null)
					{
						originalHash = CalculateHashCode();
					}
					if (child.ContainsReadOnly)
					{
						if (child.IsReadOnly)
						{
							return;
						}
						ITypeReflector typeReflector = root.GetParameter().TypeReflector;
						object adapter2 = typeReflector.Get(child, root, adapter);
						{
							foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)child.GetChildTypeDescriptors())
							{
								object value2 = typeReflector.Get(item, child, value);
								SetRecursiveIgnoringReadOnly(child, item, ref adapter2, value2);
							}
							return;
						}
					}
					root.GetParameter().TypeReflector.Set(child, root, ref adapter, value);
					SetDirty();
				}
			}
