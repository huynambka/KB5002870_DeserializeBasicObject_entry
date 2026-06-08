using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web.UI;
using System.Xml;
using Microsoft.Web.Design.Utility;

namespace Microsoft.Web.Design.Server;

public class ReflectionSerializer
{
	private class BaseTypeComparer : IComparer
	{
		private StringComparer _stringComparer = StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: false);

		int IComparer.Compare(object obj1, object obj2)
		{
			Type type = obj1 as Type;
			Type type2 = obj2 as Type;
			if (type == null || type2 == null)
			{
				throw new ArgumentException();
			}
			if (type.Equals(type2))
			{
				return 0;
			}
			if (type.IsSubclassOf(type2))
			{
				return -1;
			}
			if (type2.IsSubclassOf(type))
			{
				return 1;
			}
			return _stringComparer.Compare(type.FullName, type2.FullName);
		}
	}

	private class PropertiesContext
	{
		private IDictionary _cache;

		private int _nextPropertyId;

		private RecursionGuard _recursionGuard;

		private bool _isBound;

		private bool _getRealValues;

		private LinkedList<string> _propTagStack;

		internal RecursionGuard RecursionGuard => _recursionGuard;

		internal bool Bound
		{
			get
			{
				return _isBound;
			}
			set
			{
				_isBound = value;
			}
		}

		internal bool GetRealValues
		{
			get
			{
				return _getRealValues;
			}
			set
			{
				_getRealValues = value;
			}
		}

		internal PropertiesContext(RecursionGuard recursionGuard)
		{
			_cache = new Hashtable();
			_cache[string.Empty] = -1;
			_recursionGuard = recursionGuard;
			_propTagStack = new LinkedList<string>();
		}

		internal bool RecordPropertyValue(object value)
		{
			if (_cache[value] == null)
			{
				_cache[value] = false;
				return false;
			}
			if (_cache[value] is bool)
			{
				_cache[value] = true;
			}
			return true;
		}

		internal string GetPropertyId(object value, out bool asRef)
		{
			if (_cache[value] is bool)
			{
				asRef = false;
				if ((bool)_cache[value])
				{
					_cache[value] = _nextPropertyId++;
					return _cache[value].ToString();
				}
				_cache[value] = null;
				return null;
			}
			if (_cache[value] != null)
			{
				asRef = true;
				return _cache[value].ToString();
			}
			asRef = false;
			return null;
		}

		internal void PushPropertyTag(string tagName)
		{
			_propTagStack.AddLast(tagName);
		}

		internal string PopPropertyTag()
		{
			if (_propTagStack.Count == 0)
			{
				return null;
			}
			string value = _propTagStack.Last.Value;
			_propTagStack.RemoveLast();
			return value;
		}

		internal void WritePropertyTags(XmlWriter xml)
		{
			while (_propTagStack.Count > 0)
			{
				xml.WriteStartElement(XmlInterpretterContext.PROP);
				xml.WriteAttributeString(XmlInterpretterContext.NAME, _propTagStack.First.Value);
				_propTagStack.RemoveFirst();
			}
		}
	}

	private class DefaultSafeTypeProvider : IServerSafeTypeProvider
	{
		bool IServerSafeTypeProvider.IsSafeType(Type type)
		{
			return true;
		}
	}

	private class RecursionGuard
	{
		private class Recursion
		{
			private IList _sequences;

			private IList _cases;

			private bool _multipleSequences;

			private bool _multipleCases;

			internal Recursion(IList sequence, LinkedListNode<Type> tailOfCase)
			{
				_sequences = sequence;
				AddCase(tailOfCase);
			}

			internal void AddCase(IList sequence, LinkedListNode<Type> tailOfCase)
			{
				if (_multipleSequences)
				{
					_sequences.Add(sequence);
				}
				else
				{
					IList list = new List<List<Type>>();
					list.Add(_sequences);
					list.Add(sequence);
					_sequences = list;
					_multipleSequences = true;
				}
				AddCase(tailOfCase);
			}

			private void AddCase(LinkedListNode<Type> tailOfCase)
			{
				List<Type> list = new List<Type>();
				while (tailOfCase != null)
				{
					list.Add(tailOfCase.Value);
					tailOfCase = tailOfCase.Previous;
				}
				if (_cases == null)
				{
					_cases = list;
					return;
				}
				if (_multipleCases)
				{
					_cases.Add(list);
					return;
				}
				IList list2 = new List<List<Type>>();
				list2.Add(_cases);
				list2.Add(list);
				_cases = list2;
				_multipleCases = true;
			}

			internal bool DetectRecursionSequence(LinkedList<Type> currentStack)
			{
				if (_multipleSequences)
				{
					foreach (IList sequence in _sequences)
					{
						if (DetectRecursionSequence(currentStack.Last, sequence))
						{
							return true;
						}
					}
					return false;
				}
				return DetectRecursionSequence(currentStack.Last, _sequences);
			}

			private bool DetectRecursionCase(LinkedListNode<Type> node, IList recursionCase)
			{
				LinkedListNode<Type> tailOfCase;
				return DetectSequenceMatch(node, recursionCase, out tailOfCase);
			}

			private bool DetectRecursionSequence(LinkedListNode<Type> node, IList recursionCase)
			{
				if (!DetectSequenceMatch(node, recursionCase, out var tailOfCase))
				{
					return false;
				}
				AddCase(tailOfCase.Previous);
				return true;
			}

			private bool DetectSequenceMatch(LinkedListNode<Type> node, IList recursionCase, out LinkedListNode<Type> tailOfCase)
			{
				tailOfCase = null;
				_ = node.Value;
				foreach (Type item in recursionCase)
				{
					node = node.Previous;
					if (node == null)
					{
						return false;
					}
					if (node.Value != item)
					{
						return false;
					}
				}
				tailOfCase = node.Previous;
				return true;
			}

			internal bool DetectRecursionCase(LinkedList<Type> currentStack)
			{
				if (_multipleCases)
				{
					foreach (List<Type> @case in _cases)
					{
						if (DetectRecursionCase(currentStack.Last, @case))
						{
							return true;
						}
					}
					return false;
				}
				return DetectRecursionCase(currentStack.Last, _cases);
			}
		}

		private Hashtable _detectedRecursions;

		private Hashtable _detectedTypes = new Hashtable();

		private LinkedList<Type> _typeSequence = new LinkedList<Type>();

		internal void ResetRecursionStack(Type firstType)
		{
			_typeSequence.Clear();
			_detectedTypes.Clear();
			_typeSequence.AddLast(firstType);
			_detectedTypes[firstType] = 1;
		}

		internal bool DetectRecursion(Type nextType)
		{
			_typeSequence.AddLast(nextType);
			object obj = _detectedTypes[nextType];
			if (obj is int)
			{
				obj = (_detectedTypes[nextType] = (int)obj + 1);
				if ((int)obj >= 3 && DetectRecursionWorker())
				{
					return true;
				}
				if (_detectedRecursions != null && (int)obj >= 2 && _detectedRecursions[nextType] is Recursion recursion && recursion.DetectRecursionSequence(_typeSequence))
				{
					return true;
				}
			}
			else
			{
				_detectedTypes[nextType] = 1;
			}
			return false;
		}

		private bool DetectRecursionWorker()
		{
			Type value = _typeSequence.Last.Value;
			int num = (int)_detectedTypes[value] - 1;
			for (int num2 = num / 2 - 1; num2 >= 0; num2--)
			{
				int num3 = num2;
				List<Type> list = new List<Type>();
				LinkedListNode<Type> linkedListNode = _typeSequence.Last;
				while (num3 >= 0)
				{
					linkedListNode = linkedListNode.Previous;
					if (linkedListNode == null)
					{
						throw new Exception();
					}
					if (linkedListNode.Value == value && --num3 < 0)
					{
						break;
					}
					list.Add(linkedListNode.Value);
				}
				bool flag = true;
				foreach (Type item in list)
				{
					linkedListNode = linkedListNode.Previous;
					if (linkedListNode == null)
					{
						throw new Exception();
					}
					if (linkedListNode.Value != item)
					{
						flag = false;
						break;
					}
				}
				if (flag && linkedListNode.Previous != null && linkedListNode.Previous.Value == value)
				{
					Recursion recursion = null;
					if (_detectedRecursions != null)
					{
						recursion = _detectedRecursions[value] as Recursion;
					}
					if (recursion == null)
					{
						if (_detectedRecursions == null)
						{
							_detectedRecursions = new Hashtable();
						}
						_detectedRecursions[value] = new Recursion(list, linkedListNode.Previous.Previous);
					}
					else
					{
						recursion.AddCase(list, linkedListNode.Previous.Previous);
					}
					return true;
				}
			}
			return false;
		}

		internal bool DetectRecursionCase(Type nextType)
		{
			_typeSequence.AddLast(nextType);
			if (_detectedRecursions != null && _detectedRecursions[nextType] is Recursion recursion)
			{
				return recursion.DetectRecursionCase(_typeSequence);
			}
			return false;
		}

		internal void PopTypeFromRecursionStack(Type lastType)
		{
			if (_typeSequence.Last == null || _typeSequence.Last.Value != lastType)
			{
				throw new Exception();
			}
			if (_detectedTypes[lastType] != null && (int)_detectedTypes[lastType] > 0)
			{
				_detectedTypes[lastType] = (int)_detectedTypes[lastType] - 1;
			}
			_typeSequence.RemoveLast();
		}
	}

	private XmlTextWriter _xmlWriter;

	private Type[] _baseTypes;

	private IDictionary _classTable;

	private int _nextClassId;

	private ArrayList _orderedRequiredTypes;

	private IDictionary _requiredTypes;

	private IDictionary _allTypes;

	private IDictionary _topLevelTypes;

	private RecursionGuard _recursionGuard;

	private Hashtable _dependencyProps;

	private IServerSafeTypeProvider _safeTypes;

	private static object[] NoParameters = new object[0];

	private static Type[] NoParamTypes = new Type[0];

	private List<Type> ExtraTypesToInclude = new List<Type>();

	private XmlWriter Xml => _xmlWriter;

	private Hashtable DependencyProperties
	{
		get
		{
			if (_dependencyProps == null)
			{
				_dependencyProps = new Hashtable();
			}
			return _dependencyProps;
		}
	}

	private IServerSafeTypeProvider SafeTypes
	{
		get
		{
			if (_safeTypes == null)
			{
				_safeTypes = new DefaultSafeTypeProvider();
			}
			return _safeTypes;
		}
		set
		{
			_safeTypes = value;
		}
	}

	private Type[] BaseTypes
	{
		get
		{
			if (_baseTypes == null)
			{
				_baseTypes = new Type[1];
				_baseTypes[0] = typeof(Control);
			}
			return _baseTypes;
		}
		set
		{
			_baseTypes = value;
		}
	}

	private ArrayList OrderedRequiredTypes
	{
		get
		{
			if (_orderedRequiredTypes == null)
			{
				_orderedRequiredTypes = new ArrayList();
			}
			return _orderedRequiredTypes;
		}
	}

	private IDictionary RequiredTypes
	{
		get
		{
			if (_requiredTypes == null)
			{
				_requiredTypes = new Hashtable();
			}
			return _requiredTypes;
		}
	}

	private IDictionary AllTypes
	{
		get
		{
			if (_allTypes == null)
			{
				_allTypes = new Hashtable();
			}
			return _allTypes;
		}
	}

	private IDictionary ClassTable
	{
		get
		{
			if (_classTable == null)
			{
				_classTable = new Hashtable();
			}
			return _classTable;
		}
	}

	private RecursionGuard TheRecursionGuard
	{
		get
		{
			if (_recursionGuard == null)
			{
				_recursionGuard = new RecursionGuard();
			}
			return _recursionGuard;
		}
	}

	private ReflectionSerializer(TextWriter writer)
	{
		_xmlWriter = new XmlTextWriter(writer);
		_xmlWriter.QuoteChar = '\'';
	}

	private void SetBaseTypesFromString(string baseTypesString)
	{
		string[] array = baseTypesString.Split(';');
		Type[] array2 = new Type[array.Length];
		int num = 0;
		string[] array3 = array;
		foreach (string typeName in array3)
		{
			try
			{
				Type type = Type.GetType(typeName);
				if (type != null)
				{
					if (typeof(Control).IsAssignableFrom(type))
					{
						array2[num++] = type;
					}
					else if (WorkflowAssembly.Exists && (WorkflowAssembly.Activity.Type.IsAssignableFrom(type) || WorkflowAssembly.WF4Activity.Type.IsAssignableFrom(type) || WorkflowAssembly.WF4Argument.Type.IsAssignableFrom(type)))
					{
						array2[num++] = type;
					}
				}
			}
			catch (FileLoadException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		}
		if (array2.Length != num)
		{
			Array.Resize(ref array2, num);
		}
		Array.Sort(array2, new BaseTypeComparer());
		BaseTypes = array2;
	}

	private string GetIdForClass(Type type)
	{
		if (ClassTable[type] == null)
		{
			ClassTable[type] = _nextClassId++;
		}
		return ClassTable[type].ToString();
	}

	private string GetIdForClass(string typeName)
	{
		Type type = Type.GetType(typeName);
		if (type != null)
		{
			return GetIdForClass(type);
		}
		if (ClassTable[typeName] == null)
		{
			ClassTable[typeName] = _nextClassId++;
		}
		return ClassTable[typeName].ToString();
	}

	private string GetIdForClass(object o)
	{
		if (o is Type)
		{
			return GetIdForClass(o as Type);
		}
		if (o is string)
		{
			return GetIdForClass(o as string);
		}
		throw new ArgumentException("o");
	}

	private bool IsPropertyUsable(PropertyDescriptor pd, PropertiesContext context, out bool useConverter)
	{
		Type useAsType;
		return IsPropertyUsable(pd, context, out useConverter, out useAsType);
	}

	private bool IsPropertyUsable(PropertyDescriptor pd, out bool useConverter, out Type useAsType)
	{
		return IsPropertyUsable(pd, null, out useConverter, out useAsType);
	}

	private bool IsPropertyUsable(PropertyDescriptor pd, PropertiesContext context, out bool useConverter, out Type useAsType)
	{
		useConverter = false;
		useAsType = null;
		if (pd == null)
		{
			return false;
		}
		RecursionGuard recursionGuard;
		if (context == null)
		{
			recursionGuard = TheRecursionGuard;
			recursionGuard.ResetRecursionStack(pd.PropertyType);
		}
		else
		{
			recursionGuard = context.RecursionGuard;
		}
		return IsPropertyUsableWorker(pd, recursionGuard, out useConverter, out useAsType);
	}

	private bool IsPropertyUsableWorker(PropertyDescriptor pd, RecursionGuard guard, out bool useConverter, out Type useAsType)
	{
		useConverter = false;
		useAsType = pd.PropertyType;
		if (pd.PropertyType.IsGenericType)
		{
			return true;
		}
		Type baseType = null;
		if (IsBaseType(pd.PropertyType) || IsTopLevelType(pd.PropertyType, out baseType))
		{
			if (baseType != null)
			{
				useAsType = baseType;
			}
			return true;
		}
		TypeConverter converter;
		if ((converter = pd.Converter) != null && converter.CanConvertTo(typeof(string)) && converter.CanConvertFrom(typeof(string)))
		{
			useConverter = true;
			return true;
		}
		if (pd.PropertyType.IsSerializable)
		{
			return true;
		}
		if (converter.GetPropertiesSupported())
		{
			foreach (PropertyDescriptor childProperty in pd.GetChildProperties())
			{
				bool flag = false;
				if (!guard.DetectRecursion(childProperty.PropertyType))
				{
					bool useConverter2 = false;
					Type useAsType2 = null;
					flag = IsPropertyUsableWorker(childProperty, guard, out useConverter2, out useAsType2);
				}
				guard.PopTypeFromRecursionStack(childProperty.PropertyType);
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsBaseType(Type type)
	{
		Type[] baseTypes = BaseTypes;
		foreach (Type type2 in baseTypes)
		{
			if (type == type2)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsTopLevelType(Type type)
	{
		Type baseType;
		return IsTopLevelType(type, out baseType);
	}

	private bool IsTopLevelType(Type type, out Type baseType)
	{
		if (_topLevelTypes == null)
		{
			_topLevelTypes = new Hashtable();
		}
		else if (_topLevelTypes[type] != null)
		{
			baseType = _topLevelTypes[type] as Type;
			return baseType != null;
		}
		if (SafeTypes.IsSafeType(type))
		{
			Type[] baseTypes = BaseTypes;
			foreach (Type type2 in baseTypes)
			{
				if (type.IsSubclassOf(type2))
				{
					if (type.BaseType.Name.StartsWith("AsyncCodeActivity", StringComparison.Ordinal) || type.BaseType.Name.StartsWith("CodeActivity", StringComparison.Ordinal) || type.BaseType.Name.StartsWith("NativeActivity", StringComparison.Ordinal))
					{
						_topLevelTypes[type] = (baseType = type.BaseType.BaseType);
					}
					else if (type2 == WorkflowAssembly.WF4Activity.Type || type2 == WorkflowAssembly.WF4Argument.Type)
					{
						_topLevelTypes[type] = (baseType = type.BaseType);
					}
					else
					{
						_topLevelTypes[type] = (baseType = type2);
					}
					return true;
				}
			}
			if (type.FullName.StartsWith("Microsoft.Activities.DynamicValue", StringComparison.Ordinal) || type.FullName.StartsWith("Microsoft.Activities.ExternalVariable", StringComparison.Ordinal))
			{
				_topLevelTypes[type] = (baseType = type.BaseType);
				return true;
			}
		}
		baseType = null;
		_topLevelTypes[type] = false;
		return false;
	}

	public static string GetObjectPropertyValues(object targetObject)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		ReflectionSerializer reflectionSerializer = new ReflectionSerializer(stringWriter);
		reflectionSerializer.InternalGetObjectPropertyValues(targetObject);
		return stringWriter.ToString();
	}

	private void InternalGetObjectPropertyValues(object targetObject)
	{
		object obj = null;
		Type type = targetObject.GetType();
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		if (constructor != null)
		{
			obj = constructor.Invoke(new object[0]);
		}
		PropertiesContext context = CreatePropertiesContext(targetObject, obj, findInterestingTypes: false, getRealValues: true);
		WriteProperties(targetObject, obj, ref context);
	}

	public static string GetAssemblyMetadata(Assembly assembly, string interestingTypes, IServerSafeTypeProvider safeTypeProvider)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		ReflectionSerializer reflectionSerializer = new ReflectionSerializer(stringWriter);
		reflectionSerializer.SetBaseTypesFromString(interestingTypes);
		reflectionSerializer.SafeTypes = safeTypeProvider;
		reflectionSerializer.InternalGetAssemblyMetadata(assembly);
		return stringWriter.ToString();
	}

	private void GatherAndAddAssemblyAttributes(Assembly assembly)
	{
		if (assembly == null)
		{
			return;
		}
		foreach (CustomAttributeData customAttributesDatum in assembly.GetCustomAttributesData())
		{
			if (!customAttributesDatum.ToString().StartsWith("[System.Windows.Markup.XmlnsDefinitionAttribute", StringComparison.Ordinal))
			{
				continue;
			}
			Xml.WriteStartElement(XmlInterpretterContext.ATTR);
			Xml.WriteAttributeString(XmlInterpretterContext.NAME, "System.Windows.Markup.XmlnsDefinitionAttribute");
			foreach (CustomAttributeTypedArgument constructorArgument in customAttributesDatum.ConstructorArguments)
			{
				Xml.WriteStartElement(XmlInterpretterContext.PROP);
				Xml.WriteAttributeString(XmlInterpretterContext.TYPE, constructorArgument.ArgumentType.FullName);
				Xml.WriteAttributeString(XmlInterpretterContext.TEXT, constructorArgument.Value.ToString());
				Xml.WriteEndElement();
			}
			foreach (CustomAttributeNamedArgument namedArgument in customAttributesDatum.NamedArguments)
			{
				Xml.WriteStartElement(XmlInterpretterContext.PROP);
				Xml.WriteAttributeString(XmlInterpretterContext.NAME, namedArgument.MemberInfo.ToString());
				Xml.WriteAttributeString(XmlInterpretterContext.TEXT, namedArgument.TypedValue.ToString());
				Xml.WriteEndElement();
			}
			Xml.WriteEndElement();
		}
	}

	private void GatherAndAddRequiredTypes(Assembly assembly)
	{
		ArrayList arrayList = new ArrayList();
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			if (!type.IsAbstract && !(type.GetConstructor(NoParamTypes) == null))
			{
				Type baseType = null;
				if (IsTopLevelType(type, out baseType))
				{
					arrayList.Add(type);
					RequiredTypes[type] = baseType;
					AllTypes[baseType] = baseType.Assembly;
				}
				else if ((NoNameChangeOnRemoteAuthoringAttribute)Attribute.GetCustomAttribute(type, typeof(NoNameChangeOnRemoteAuthoringAttribute)) != null)
				{
					ExtraTypesToInclude.Add(type);
				}
			}
		}
		foreach (Type item in arrayList)
		{
			AddRequiredTypes(item, null);
		}
	}

	private void AddTypeConverterFromProxyTypeConverter(Type type)
	{
		object[] customAttributes = type.GetCustomAttributes(typeof(ProxyTypeConverterAttribute), inherit: true);
		if (customAttributes != null && customAttributes.Length == 1 && customAttributes[0] is ProxyTypeConverterAttribute proxyTypeConverterAttribute && !string.IsNullOrEmpty(proxyTypeConverterAttribute.TypeConverterName))
		{
			Xml.WriteAttributeString("TypeConverter", GetIdForClass(proxyTypeConverterAttribute.TypeConverterName));
		}
	}

	private void WriteTypeDetails(Type type)
	{
		bool flag = null != (NoNameChangeOnRemoteAuthoringAttribute)Attribute.GetCustomAttribute(type, typeof(NoNameChangeOnRemoteAuthoringAttribute));
		if (type.IsEnum)
		{
			Xml.WriteStartElement(XmlInterpretterContext.ENUM);
			Xml.WriteAttributeString("ID", GetIdForClass(type));
			if (flag)
			{
				Xml.WriteAttributeString(XmlInterpretterContext.NAME, type.FullName);
			}
			Type underlyingType = Enum.GetUnderlyingType(type);
			if (underlyingType != typeof(int))
			{
				Xml.WriteAttributeString(XmlInterpretterContext.TYPE, GetIdForClass(underlyingType));
			}
			Array values = Enum.GetValues(type);
			foreach (object item in values)
			{
				Xml.WriteStartElement("Value");
				Xml.WriteAttributeString(XmlInterpretterContext.NAME, Enum.GetName(type, item));
				Xml.WriteString(Enum.Format(type, item, "D"));
				Xml.WriteEndElement();
			}
			Xml.WriteEndElement();
			return;
		}
		Type type2 = RequiredTypes[type] as Type;
		Xml.WriteStartElement(XmlInterpretterContext.TYPE);
		Xml.WriteAttributeString("ID", GetIdForClass(type));
		if (type2 == null)
		{
			if (flag)
			{
				Xml.WriteAttributeString(XmlInterpretterContext.NAME, type.FullName);
			}
		}
		else
		{
			Xml.WriteAttributeString(XmlInterpretterContext.NAME, type.ContainsGenericParameters ? type.ToString() : type.FullName);
			Xml.WriteAttributeString("Base", GetIdForClass(type2));
			if (typeof(IDataSource).IsAssignableFrom(type))
			{
				Xml.WriteAttributeString("DataSource", "True");
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(ProxyDesignerAttribute), inherit: true);
			if (customAttributes != null && customAttributes.Length == 1 && customAttributes[0] is ProxyDesignerAttribute { DesignerTypeName: not null } proxyDesignerAttribute)
			{
				Xml.WriteAttributeString("Designer", GetIdForClass(proxyDesignerAttribute.DesignerTypeName));
			}
		}
		AddTypeConverterFromProxyTypeConverter(type);
		WriteFieldsCollection(type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy), type);
		WriteAttributesCollection(type.GetCustomAttributes(inherit: true));
		if (!type.IsArray && !typeof(ICollection).IsAssignableFrom(type))
		{
			WritePropertiesCollection(type.GetProperties(BindingFlags.Instance | BindingFlags.Public), type, type2);
		}
		Xml.WriteEndElement();
	}

	private void InternalGetAssemblyMetadata(Assembly assembly)
	{
		Xml.WriteStartElement("Assembly");
		Xml.WriteAttributeString(XmlInterpretterContext.NAME, assembly.FullName.ToString());
		GatherAndAddAssemblyAttributes(assembly);
		GatherAndAddRequiredTypes(assembly);
		WriteReferenceAssemblies();
		foreach (Type orderedRequiredType in OrderedRequiredTypes)
		{
			WriteTypeDetails(orderedRequiredType);
		}
		foreach (Type item in ExtraTypesToInclude)
		{
			WriteTypeDetails(item);
		}
		Xml.WriteEndElement();
	}

	private void AddRequiredTypes(Type rootType, TypeConverter rootConverter)
	{
		AddRequiredTypes(rootType, rootConverter, rootUsable: true);
	}

	private void AddRequiredTypes(Type rootType, TypeConverter rootConverter, bool rootUsable)
	{
		if (rootType == null || IsBaseType(rootType))
		{
			return;
		}
		if (AllTypes[rootType] == null)
		{
			AllTypes[rootType] = rootType.Assembly;
		}
		else if (RequiredTypes[rootType] != null)
		{
			return;
		}
		if (!(RequiredTypes[rootType] is Type))
		{
			string text = rootType.ToString();
			if (text.StartsWith("System."))
			{
				if (rootConverter != null)
				{
					AllTypes[rootConverter.GetType()] = rootConverter.GetType().Assembly;
					return;
				}
				if (rootType.IsSerializable || rootType.IsGenericType || rootType.IsSubclassOf(WorkflowAssembly.WF4Argument.Type) || !rootUsable)
				{
					return;
				}
			}
		}
		if (RequiredTypes[rootType] == null)
		{
			RequiredTypes[rootType] = true;
			if (rootType.IsEnum)
			{
				Type underlyingType = Enum.GetUnderlyingType(rootType);
				if (underlyingType != typeof(int))
				{
					AllTypes[underlyingType] = underlyingType.Assembly;
				}
				OrderedRequiredTypes.Add(rootType);
				return;
			}
		}
		object[] customAttributes = rootType.GetCustomAttributes(inherit: true);
		foreach (object attribute in customAttributes)
		{
			AddRequiredAttributeTypes(attribute);
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(rootType);
		PropertyInfo[] properties2 = rootType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties2)
		{
			Type useAsType = propertyInfo.PropertyType;
			if (RequiredTypes[useAsType] == null || !(useAsType != null) || useAsType.FullName == null || !useAsType.FullName.StartsWith("System.", StringComparison.Ordinal))
			{
				bool useConverter = false;
				bool flag = true;
				if (properties[propertyInfo.Name] != null)
				{
					flag = IsPropertyUsable(properties[propertyInfo.Name], out useConverter, out useAsType);
				}
				object[] customAttributes2 = propertyInfo.GetCustomAttributes(inherit: true);
				foreach (object attribute2 in customAttributes2)
				{
					AddRequiredAttributeTypes(attribute2);
				}
				if (!IsBaseType(useAsType))
				{
					TypeConverter rootConverter2 = (useConverter ? properties[propertyInfo.Name].Converter : null);
					AddRequiredTypes(useAsType, rootConverter2, flag && rootUsable);
				}
			}
		}
		OrderedRequiredTypes.Add(rootType);
	}

	private void AddRequiredAttributeTypes(object attribute)
	{
		Type type = attribute.GetType();
		if (type == typeof(SerializableAttribute))
		{
			AddToAllTypes(type);
		}
		else if (type == typeof(CategoryAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(string));
		}
		else if (WorkflowAssembly.Exists && type == WorkflowAssembly.ValidationOptionAttribute.Type)
		{
			AddToAllTypes(type);
			AddToAllTypes(WorkflowAssembly.ValidationOptionAttribute.Type);
		}
		else if (type == typeof(DesignerSerializerAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(Type));
			DesignerSerializerAttribute designerSerializerAttribute = attribute as DesignerSerializerAttribute;
			AddToAllTypes(designerSerializerAttribute.SerializerTypeName);
			AddToAllTypes(designerSerializerAttribute.SerializerBaseTypeName);
		}
		else if (type == typeof(EditorAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(Type));
			EditorAttribute editorAttribute = attribute as EditorAttribute;
			AddToAllTypes(editorAttribute.EditorTypeName);
			AddToAllTypes(editorAttribute.EditorBaseTypeName);
		}
		else if (type == typeof(ProxyDesignerAttribute))
		{
			ProxyDesignerAttribute proxyDesignerAttribute = attribute as ProxyDesignerAttribute;
			if (proxyDesignerAttribute.DesignerTypeName != null)
			{
				AddToAllTypes(proxyDesignerAttribute.DesignerTypeName);
			}
		}
		else if (type == typeof(DesignerSerializationVisibilityAttribute))
		{
			AddToAllTypes(typeof(DesignerSerializationVisibilityAttribute));
			AddToAllTypes(typeof(DesignerSerializationVisibility));
		}
		else if (type == typeof(NonVisualControlAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(bool));
		}
		else if (type == typeof(PersistenceModeAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(PersistenceMode));
		}
		else if (type == typeof(BrowsableAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(bool));
		}
		else if (type == typeof(PersistChildrenAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(bool));
		}
		else if (type == typeof(ParseChildrenAttribute))
		{
			AddToAllTypes(type);
			AddToAllTypes(typeof(bool));
			AddToAllTypes(typeof(string));
		}
	}

	private void AddToAllTypes(string typeName)
	{
		Type type = Type.GetType(typeName);
		if (type != null && AllTypes[type] == null)
		{
			AllTypes[type] = type.Assembly;
		}
		else if (type == null)
		{
			int num = typeName.IndexOf(',');
			if (num < 0)
			{
				AllTypes[typeName] = true;
			}
			else
			{
				AllTypes[typeName] = typeName.Substring(num + 1);
			}
		}
	}

	private void AddToAllTypes(Type type)
	{
		if (AllTypes[type] == null)
		{
			AllTypes[type] = type.Assembly;
		}
	}

	private void WriteReferenceAssemblies()
	{
		Hashtable hashtable = new Hashtable();
		foreach (DictionaryEntry allType in AllTypes)
		{
			if (!(allType.Key is Type) || RequiredTypes[allType.Key] == null)
			{
				ArrayList arrayList = hashtable[allType.Value] as ArrayList;
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					hashtable[allType.Value] = arrayList;
				}
				arrayList.Add(allType.Key);
				if (allType.Key is Type && (Type)allType.Key == WorkflowAssembly.WF4Activity.Type)
				{
					arrayList.Add(WorkflowAssembly.WF4Argument.Type);
					arrayList.Add(WorkflowAssembly.OverloadGroupAttribute.Type);
					arrayList.Add(WorkflowAssembly.RequiredArgumentAttribute.Type);
				}
			}
		}
		foreach (object key in hashtable.Keys)
		{
			Xml.WriteStartElement(XmlInterpretterContext.REF);
			if (key is Assembly)
			{
				Xml.WriteAttributeString(XmlInterpretterContext.NAME, ((Assembly)key).FullName.ToString());
			}
			else if (key is string)
			{
				Xml.WriteAttributeString(XmlInterpretterContext.NAME, (key as string).Trim());
			}
			foreach (object item in hashtable[key] as ArrayList)
			{
				string text = string.Empty;
				if (item is Type)
				{
					Type type = item as Type;
					text = ((!type.ContainsGenericParameters) ? type.FullName : type.ToString());
				}
				else if (item is string)
				{
					text = (string)item;
					int num = text.IndexOf(',');
					if (num != -1)
					{
						text = text.Substring(0, num);
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					Xml.WriteStartElement(XmlInterpretterContext.TYPE);
					Xml.WriteAttributeString(XmlInterpretterContext.NAME, text);
					Xml.WriteAttributeString("ID", GetIdForClass(item));
					Xml.WriteEndElement();
				}
			}
			Xml.WriteEndElement();
		}
	}

	private void WriteFieldsCollection(FieldInfo[] fields, Type type)
	{
		if (!WorkflowAssembly.Exists)
		{
			return;
		}
		DependencyProperties.Clear();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.FieldType == WorkflowAssembly.DependencyProperty.Type && fieldInfo.IsStatic)
			{
				string text = WorkflowAssembly.DependencyProperty.Name.GetValue(fieldInfo.GetValue(null), null) as string;
				DependencyProperties.Add(text, text);
			}
		}
	}

	private void WriteAttributesCollection(object[] attributes)
	{
		foreach (object obj in attributes)
		{
			if (obj is CategoryAttribute)
			{
				WriteAttribute(typeof(CategoryAttribute), ((CategoryAttribute)obj).Category);
			}
			else if (obj is SerializableAttribute)
			{
				WriteAttribute(typeof(SerializableAttribute), null);
			}
			else if (WorkflowAssembly.Exists && WorkflowAssembly.ValidationOptionAttribute.Type.IsAssignableFrom(obj.GetType()))
			{
				WriteAttribute(WorkflowAssembly.ValidationOptionAttribute.Type, WorkflowAssembly.ValidationOptionAttribute.ValidationOption.GetValue(obj, null));
			}
			else if (WorkflowAssembly.Exists && WorkflowAssembly.OverloadGroupAttribute.Type.IsAssignableFrom(obj.GetType()))
			{
				PropertyInfo property = WorkflowAssembly.OverloadGroupAttribute.Type.GetProperty("GroupName", BindingFlags.Instance | BindingFlags.Public);
				if (property != null)
				{
					string parameter = property.GetValue(obj, null) as string;
					WriteAttribute(WorkflowAssembly.OverloadGroupAttribute.Type, parameter);
				}
			}
			else if (WorkflowAssembly.Exists && WorkflowAssembly.RequiredArgumentAttribute.Type.IsAssignableFrom(obj.GetType()))
			{
				WriteAttribute(WorkflowAssembly.RequiredArgumentAttribute.Type, null);
			}
			else if (obj is DesignerSerializerAttribute)
			{
				DesignerSerializerAttribute designerSerializerAttribute = obj as DesignerSerializerAttribute;
				Type[] parameterTypes = new Type[2]
				{
					typeof(Type),
					typeof(Type)
				};
				object[] parameters = new object[2]
				{
					TypeOrTypeName(designerSerializerAttribute.SerializerTypeName),
					TypeOrTypeName(designerSerializerAttribute.SerializerBaseTypeName)
				};
				WriteAttribute(typeof(DesignerSerializerAttribute), parameterTypes, parameters);
			}
			else if (obj is EditorAttribute)
			{
				EditorAttribute editorAttribute = obj as EditorAttribute;
				Type[] parameterTypes2 = new Type[2]
				{
					typeof(Type),
					typeof(Type)
				};
				object[] parameters2 = new object[2]
				{
					TypeOrTypeName(editorAttribute.EditorTypeName),
					TypeOrTypeName(editorAttribute.EditorBaseTypeName)
				};
				WriteAttribute(typeof(EditorAttribute), parameterTypes2, parameters2);
			}
			else if (obj is DesignerSerializationVisibilityAttribute)
			{
				DesignerSerializationVisibilityAttribute designerSerializationVisibilityAttribute = obj as DesignerSerializationVisibilityAttribute;
				WriteAttribute(typeof(DesignerSerializationVisibilityAttribute), designerSerializationVisibilityAttribute.Visibility);
			}
			else if (obj is NonVisualControlAttribute)
			{
				NonVisualControlAttribute nonVisualControlAttribute = obj as NonVisualControlAttribute;
				WriteAttribute(typeof(NonVisualControlAttribute), nonVisualControlAttribute.IsNonVisual);
			}
			else if (obj is PersistChildrenAttribute)
			{
				PersistChildrenAttribute persistChildrenAttribute = obj as PersistChildrenAttribute;
				Type[] parameterTypes3 = new Type[2]
				{
					typeof(bool),
					typeof(bool)
				};
				object[] parameters3 = new object[2] { persistChildrenAttribute.Persist, persistChildrenAttribute.UsesCustomPersistence };
				WriteAttribute(typeof(PersistChildrenAttribute), parameterTypes3, parameters3);
			}
			else if (obj is ParseChildrenAttribute)
			{
				ParseChildrenAttribute parseChildrenAttribute = obj as ParseChildrenAttribute;
				object[] parameters4;
				Type[] parameterTypes4;
				if (!(parseChildrenAttribute.ChildControlType == typeof(Control)))
				{
					parameters4 = new object[1] { parseChildrenAttribute.ChildControlType };
					parameterTypes4 = new Type[1] { typeof(Type) };
				}
				else
				{
					parameters4 = new object[2] { parseChildrenAttribute.ChildrenAsProperties, parseChildrenAttribute.DefaultProperty };
					parameterTypes4 = new Type[2]
					{
						typeof(bool),
						typeof(string)
					};
				}
				WriteAttribute(typeof(ParseChildrenAttribute), parameterTypes4, parameters4);
			}
			else if (obj is PersistenceModeAttribute)
			{
				PersistenceModeAttribute persistenceModeAttribute = obj as PersistenceModeAttribute;
				WriteAttribute(typeof(PersistenceModeAttribute), persistenceModeAttribute.Mode);
			}
			else if (obj is BrowsableAttribute)
			{
				BrowsableAttribute browsableAttribute = obj as BrowsableAttribute;
				WriteAttribute(typeof(BrowsableAttribute), browsableAttribute.Browsable);
			}
		}
	}

	private void WriteAttribute(Type attributeType, object parameter)
	{
		Type parameterType = parameter?.GetType();
		WriteAttribute(attributeType, parameterType, parameter);
	}

	private void WriteAttribute(Type attributeType, Type parameterType, object parameter)
	{
		object[] parameters = ((parameter != null) ? new object[1] { parameter } : new object[0]);
		Type[] parameterTypes = ((!(parameterType == null)) ? new Type[1] { parameterType } : new Type[0]);
		WriteAttribute(attributeType, parameterTypes, parameters);
	}

	private object TypeOrTypeName(string typeName)
	{
		Type type = Type.GetType(typeName);
		if (!(type == null))
		{
			return type;
		}
		return typeName;
	}

	private void WriteAttribute(Type attributeType, Type[] parameterTypes, object[] parameters)
	{
		Xml.WriteStartElement(XmlInterpretterContext.ATTR);
		Xml.WriteAttributeString(XmlInterpretterContext.TYPE, GetIdForClass(attributeType));
		if (parameters != null)
		{
			for (int i = 0; i < parameters.GetLength(0) && i < parameterTypes.GetLength(0); i++)
			{
				object obj = parameters[i];
				Type type = parameterTypes[i];
				Xml.WriteStartElement(XmlInterpretterContext.ARG);
				Xml.WriteAttributeString(XmlInterpretterContext.TYPE, GetIdForClass(type));
				if (type == typeof(Type))
				{
					Xml.WriteAttributeString("ID", GetIdForClass(obj));
				}
				else
				{
					WriteValue(obj, TypeDescriptor.GetConverter(obj), null);
				}
				Xml.WriteEndElement();
			}
		}
		Xml.WriteEndElement();
	}

	private object GetPropertyValue(PropertyInfo property, TypeConverter converter, object valueObject, PropertiesContext context, bool isExclusionValue)
	{
		if (!context.GetRealValues || isExclusionValue)
		{
			object obj = null;
			object[] customAttributes = property.GetCustomAttributes(typeof(DefaultValueAttribute), inherit: true);
			if (customAttributes != null && customAttributes.Length >= 1 && customAttributes[0] is DefaultValueAttribute { Value: not null } defaultValueAttribute)
			{
				obj = defaultValueAttribute.Value;
				if (!property.PropertyType.IsAssignableFrom(obj.GetType()))
				{
					if (converter != null && converter.CanConvertFrom(obj.GetType()))
					{
						if (obj is string { Length: 0 })
						{
							obj = null;
						}
						else
						{
							try
							{
								obj = converter.ConvertFrom(obj);
							}
							catch (Exception)
							{
								obj = null;
							}
						}
					}
					else
					{
						obj = null;
					}
				}
			}
			if (obj != null)
			{
				return obj;
			}
		}
		if (valueObject != null)
		{
			try
			{
				return property.GetValue(valueObject, null);
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	private void WritePropertiesCollection(PropertyInfo[] properties, Type type, Type baseClass)
	{
		if (properties.Length == 0)
		{
			return;
		}
		object obj = null;
		PropertiesContext context = null;
		PropertyDescriptorCollection propertyDescriptorCollection = null;
		bool flag = false;
		if (baseClass != null)
		{
			if (type.IsGenericTypeDefinition)
			{
				Type[] genericArguments = type.GetGenericArguments();
				int num = genericArguments.Length;
				Type[] array = new Type[num];
				int num2 = 0;
				Type[] array2 = genericArguments;
				foreach (Type type2 in array2)
				{
					Type[] array3 = null;
					try
					{
						array3 = type2.GetGenericParameterConstraints();
						if (array3.Length > 0)
						{
							array[num2++] = array3[0];
						}
					}
					finally
					{
						if (array3 == null || array3.Length == 0)
						{
							array[num2++] = typeof(string);
						}
					}
				}
				type = type.MakeGenericType(array);
				flag = true;
			}
			ConstructorInfo constructor = type.GetConstructor(NoParamTypes);
			if (constructor != null)
			{
				try
				{
					obj = constructor.Invoke(NoParameters);
				}
				catch (Exception)
				{
					obj = null;
				}
				if (obj != null)
				{
					propertyDescriptorCollection = ((!flag) ? TypeDescriptor.GetProperties(obj) : TypeDescriptor.GetProperties(type.GetGenericTypeDefinition()));
					context = CreatePropertiesContext(obj, null, findInterestingTypes: false, getRealValues: false);
				}
			}
		}
		if (propertyDescriptorCollection == null)
		{
			propertyDescriptorCollection = TypeDescriptor.GetProperties(type);
		}
		foreach (PropertyInfo propertyInfo in properties)
		{
			PropertyDescriptor propertyDescriptor = propertyDescriptorCollection?[propertyInfo.Name];
			if (propertyDescriptor == null)
			{
				continue;
			}
			bool flag2 = false;
			if (!IsPropertyUsable(propertyDescriptor, context, out var useConverter, out var useAsType))
			{
				flag2 = true;
			}
			if (propertyInfo.GetIndexParameters().Length != 0 || propertyInfo.PropertyType.IsArray || (!type.Assembly.FullName.StartsWith("Microsoft.Activities", StringComparison.Ordinal) && typeof(ICollection).IsAssignableFrom(propertyInfo.PropertyType) && !DependencyProperties.Contains(propertyInfo.Name)))
			{
				flag2 = true;
			}
			if (flag2 && useAsType == null)
			{
				useAsType = propertyInfo.PropertyType;
			}
			bool flag3 = !useAsType.IsGenericType && baseClass != null && baseClass.GetProperty(propertyInfo.Name) != null;
			if (flag3 && flag2)
			{
				continue;
			}
			Xml.WriteStartElement(XmlInterpretterContext.PROP);
			Xml.WriteAttributeString(XmlInterpretterContext.NAME, propertyInfo.Name);
			if (!flag3)
			{
				Xml.WriteAttributeString(XmlInterpretterContext.TYPE, GetIdForClass(useAsType));
			}
			string text = string.Empty;
			if (flag2)
			{
				text += "U";
			}
			else
			{
				if (propertyInfo.CanRead)
				{
					text += "R";
				}
				if (propertyInfo.CanWrite)
				{
					text += "W";
				}
			}
			if (DependencyProperties.Contains(propertyInfo.Name))
			{
				text += "D";
			}
			Xml.WriteAttributeString(XmlInterpretterContext.FLAGS, text);
			if (useConverter && !flag2)
			{
				Xml.WriteAttributeString(XmlInterpretterContext.CONVERT, GetIdForClass(propertyDescriptor.Converter.GetType()));
			}
			if (obj != null && !flag2 && propertyInfo.GetIndexParameters().Length == 0 && !propertyInfo.PropertyType.IsArray && !typeof(ICollection).IsAssignableFrom(propertyInfo.PropertyType) && !propertyInfo.PropertyType.ContainsGenericParameters)
			{
				object propertyValue = GetPropertyValue(propertyInfo, useConverter ? propertyDescriptor.Converter : null, obj, context, isExclusionValue: false);
				WriteValueAndProperties(propertyValue, useConverter ? propertyDescriptor.Converter : null, null, ref context);
			}
			if (!flag3)
			{
				WriteAttributesCollection(propertyInfo.GetCustomAttributes(inherit: true));
			}
			Xml.WriteEndElement();
		}
	}

	private PropertiesContext CreatePropertiesContext(object rootObject, object excludeObject, bool findInterestingTypes, bool getRealValues)
	{
		PropertiesContext context = new PropertiesContext(TheRecursionGuard);
		context.GetRealValues = getRealValues;
		context.RecordPropertyValue(rootObject);
		context.RecordPropertyValue(rootObject);
		if (findInterestingTypes)
		{
			AddRequiredTypes(rootObject.GetType(), null);
		}
		TheRecursionGuard.ResetRecursionStack(rootObject.GetType());
		PrescanProperties(rootObject, excludeObject, ref context);
		context.GetPropertyId(rootObject, out var _);
		return context;
	}

	private void PrescanProperties(object rootObject, object excludeObject, ref PropertiesContext context)
	{
		PropertyInfo[] properties = rootObject.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetIndexParameters().Length > 0 || propertyInfo.PropertyType.IsArray || typeof(ICollection).IsAssignableFrom(propertyInfo.PropertyType))
			{
				continue;
			}
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(rootObject)[propertyInfo.Name];
			if (!IsPropertyUsable(propertyDescriptor, context, out var _))
			{
				continue;
			}
			object obj = null;
			object obj2 = null;
			obj = GetPropertyValue(propertyInfo, propertyDescriptor.Converter, rootObject, context, isExclusionValue: false);
			if (excludeObject != null)
			{
				obj2 = GetPropertyValue(propertyInfo, propertyDescriptor.Converter, excludeObject, context, isExclusionValue: true);
			}
			if (obj != null && (obj2 == null || !obj.Equals(obj2)) && !context.RecordPropertyValue(obj) && RequiredTypes[propertyInfo.PropertyType] != null)
			{
				if (!context.RecursionGuard.DetectRecursion(propertyInfo.PropertyType))
				{
					PrescanProperties(obj, obj2, ref context);
				}
				context.RecursionGuard.PopTypeFromRecursionStack(propertyInfo.PropertyType);
			}
		}
	}

	private void WriteValue(object value, TypeConverter converter, PropertiesContext context)
	{
		Type type = value.GetType();
		if (type.IsEnum)
		{
			context?.WritePropertyTags(Xml);
			Xml.WriteAttributeString(XmlInterpretterContext.ENUM, Enum.Format(type, value, "D"));
		}
		else if (converter != null)
		{
			string text = null;
			try
			{
				text = converter.ConvertToInvariantString(value);
			}
			catch (Exception)
			{
			}
			if (text == null)
			{
				return;
			}
			if (context != null)
			{
				context.WritePropertyTags(Xml);
				if (context.Bound)
				{
					Xml.WriteAttributeString("Bound", "True");
				}
			}
			Xml.WriteAttributeString(XmlInterpretterContext.TEXT, text);
		}
		else if (typeof(Type).IsAssignableFrom(type))
		{
			context?.WritePropertyTags(Xml);
			Xml.WriteAttributeString("AssemblyQualifiedName", ((Type)value).AssemblyQualifiedName);
		}
		else
		{
			if (!type.IsSerializable)
			{
				return;
			}
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, value);
				string text2 = Convert.ToBase64String(memoryStream.GetBuffer());
				int num = text2.Length - 3;
				while (num >= 0 && text2[num] == 'A')
				{
					num--;
				}
				text2 = text2.Substring(0, num + 1);
				context?.WritePropertyTags(Xml);
				Xml.WriteAttributeString("Serial", text2);
			}
			catch (SerializationException)
			{
			}
		}
	}

	private void WriteValueAndProperties(object value, TypeConverter converter, object excludeValue, ref PropertiesContext context)
	{
		if (value == null)
		{
			return;
		}
		Type type = value.GetType();
		if (!type.IsValueType)
		{
			bool asRef;
			string propertyId = context.GetPropertyId(value, out asRef);
			if (asRef)
			{
				if (context != null)
				{
					context.WritePropertyTags(Xml);
				}
				Xml.WriteAttributeString(XmlInterpretterContext.REF, propertyId);
				return;
			}
			if (propertyId != null)
			{
				if (context != null)
				{
					context.WritePropertyTags(Xml);
				}
				Xml.WriteAttributeString("ID", propertyId);
			}
		}
		if (IsTopLevelType(type))
		{
			return;
		}
		WriteValue(value, converter, context);
		if (RequiredTypes[type] != null)
		{
			if (!context.RecursionGuard.DetectRecursionCase(type))
			{
				WriteProperties(value, excludeValue, ref context);
			}
			context.RecursionGuard.PopTypeFromRecursionStack(type);
		}
	}

	private void WriteProperties(object value, object excludeValue, ref PropertiesContext context)
	{
		PropertyInfo[] properties = value.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetIndexParameters().Length > 0 || propertyInfo.PropertyType.IsArray || typeof(ICollection).IsAssignableFrom(propertyInfo.PropertyType) || (typeof(Control).GetProperty(propertyInfo.Name) != null && !typeof(Control).GetProperty(propertyInfo.Name).CanWrite))
			{
				continue;
			}
			context.Bound = false;
			object obj = null;
			object obj2 = null;
			TypeConverter converter = null;
			if (value is IExpressionsAccessor expressionsAccessor && expressionsAccessor.Expressions.Contains(propertyInfo.Name))
			{
				foreach (ExpressionBinding expression in expressionsAccessor.Expressions)
				{
					if (expression.PropertyName.Equals(propertyInfo.Name))
					{
						if (expression.Expression != null)
						{
							obj = expression.ExpressionPrefix + ":" + expression.Expression;
						}
						break;
					}
				}
				if (obj == null)
				{
					continue;
				}
				obj2 = GetPropertyValue(propertyInfo, null, excludeValue, context, isExclusionValue: true);
				converter = TypeDescriptor.GetConverter(typeof(string));
				context.Bound = true;
			}
			else
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(value)[propertyInfo.Name];
				if (!IsPropertyUsable(propertyDescriptor, context, out var useConverter))
				{
					continue;
				}
				obj = GetPropertyValue(propertyInfo, propertyDescriptor.Converter, value, context, isExclusionValue: false);
				if (obj == null)
				{
					continue;
				}
				obj2 = GetPropertyValue(propertyInfo, propertyDescriptor.Converter, excludeValue, context, isExclusionValue: true);
				if (obj2 != null && obj.Equals(obj2))
				{
					continue;
				}
				if (propertyDescriptor != null && useConverter)
				{
					converter = propertyDescriptor.Converter;
				}
			}
			context.PushPropertyTag(propertyInfo.Name);
			WriteValueAndProperties(obj, converter, obj2, ref context);
			if (context.PopPropertyTag() == null)
			{
				Xml.WriteEndElement();
			}
		}
	}
}
