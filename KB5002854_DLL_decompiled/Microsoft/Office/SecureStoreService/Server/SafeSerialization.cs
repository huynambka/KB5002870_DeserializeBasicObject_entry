using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SafeSerialization
{
	public class AllowList
	{
		public readonly IEnumerable<Type> List;

		public AllowList(IEnumerable<Type> allowList)
		{
			List = allowList;
		}
	}

	public sealed class ValidatingBinder : SerializationBinder
	{
		private HashSet<Type> m_allowList;

		private TypeEncounteredDelegate m_typeEncounteredCallback;

		private bool m_allowAllEnums;

		public ValidatingBinder(AllowList allowList, bool allowAllEnums, TypeEncounteredDelegate typeEncounteredCallback)
		{
			m_allowList = ((allowList != null) ? new HashSet<Type>(allowList.List) : new HashSet<Type>());
			m_allowAllEnums = allowAllEnums;
			m_typeEncounteredCallback = typeEncounteredCallback;
		}

		public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			throw new NotImplementedException();
		}

		public override Type BindToType(string assemblyName, string typeName)
		{
			Type type = Type.GetType(string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2] { typeName, assemblyName }));
			string text = ((type != null) ? type.FullName : string.Empty);
			FilterDecision filterDecision = FilterDecision.Deny;
			if (type != null && (m_allowList.Contains(type) || (m_allowAllEnums && type.IsEnum)))
			{
				filterDecision = FilterDecision.Allow;
			}
			if (m_typeEncounteredCallback != null)
			{
				m_typeEncounteredCallback(text, filterDecision);
			}
			if (filterDecision == FilterDecision.Deny)
			{
				throw new BlockedTypeException(text);
			}
			return type;
		}
	}

	public class ValidatingSerializationBinder : SerializationBinder
	{
		private struct TypeName
		{
			public readonly string assemblyName;

			public readonly string typeName;

			public TypeName(string assemblyName, string typeName)
			{
				this.assemblyName = assemblyName;
				this.typeName = typeName;
			}
		}

		private readonly HashSet<Type> m_knownTypes;

		private readonly string m_context;

		private readonly bool m_logOnly;

		private readonly TypeEncounteredDelegate m_typeEncounteredCallback;

		private static readonly string mscorlibAssembly = typeof(object).Assembly.FullName;

		protected ValidatingSerializationBinder(string context, IEnumerable<Type> knownTypes, bool logOnly, TypeEncounteredDelegate typeEncounteredCallback)
		{
			if (string.IsNullOrEmpty(context))
			{
				throw new ArgumentException("context must contain a value", "context");
			}
			if (knownTypes == null)
			{
				throw new ArgumentNullException("knownTypes");
			}
			m_knownTypes = BuildKnownTypes(knownTypes);
			m_context = context;
			m_logOnly = logOnly;
			m_typeEncounteredCallback = typeEncounteredCallback;
			if (m_knownTypes.Count == 0)
			{
				throw new ArgumentException("The binder should contain at least one known type", "knownTypes");
			}
		}

		public override Type BindToType(string assemblyName, string typeName)
		{
			switch (assemblyName)
			{
			case null:
			case "":
			case "0":
				assemblyName = mscorlibAssembly;
				break;
			}
			return ResolveAndValidateType(new TypeName(assemblyName, typeName));
		}

		private Type ResolveAndValidateType(TypeName typeName)
		{
			Type type = ResolveAllowedType(typeName);
			FilterDecision filterDecision = ((type == null) ? FilterDecision.Deny : FilterDecision.Allow);
			if (m_typeEncounteredCallback != null)
			{
				m_typeEncounteredCallback(typeName.typeName, filterDecision);
			}
			if (filterDecision == FilterDecision.Deny)
			{
				string message = BuildDenyMessage(typeName.typeName);
				if (!m_logOnly)
				{
					throw new BlockedTypeException(message);
				}
			}
			return type;
		}

		private Type ResolveAllowedType(TypeName typeName)
		{
			Type type = Type.GetType(typeName.typeName + ", " + typeName.assemblyName);
			if (type == null)
			{
				return type;
			}
			if (m_knownTypes.Contains(type) || IsTypeAllowed(type))
			{
				return type;
			}
			return null;
		}

		public bool IsTypeAllowed(Type type)
		{
			if (!type.IsEnum)
			{
				return type.IsPrimitive;
			}
			return true;
		}

		private static HashSet<Type> BuildKnownTypes(IEnumerable<Type> types)
		{
			HashSet<Type> hashSet = new HashSet<Type>();
			foreach (Type type in types)
			{
				foreach (Type knownType in SerializationKnownTypeProvider.GetKnownTypes(type))
				{
					hashSet.Add(knownType);
				}
			}
			return hashSet;
		}

		private string BuildDenyMessage(string typeName)
		{
			return string.Format(CultureInfo.InvariantCulture, "SafeSerialization[Context={0}]: type {1} not allowed.", new object[2] { m_context, typeName });
		}
	}

	public sealed class ExplicitReferenceSerializationBinder<T> : ValidatingSerializationBinder
	{
		public ExplicitReferenceSerializationBinder(string context)
			: base(context, new Type[1] { typeof(T) }, logOnly: false, null)
		{
		}

		public ExplicitReferenceSerializationBinder(string context, IEnumerable<Type> knownTypes)
			: base(context, knownTypes.Concat(new Type[1] { typeof(T) }), logOnly: false, null)
		{
		}

		public ExplicitReferenceSerializationBinder(string context, TypeEncounteredDelegate typeEncounteredCallback)
			: base(context, new Type[1] { typeof(T) }, logOnly: false, typeEncounteredCallback)
		{
		}

		public ExplicitReferenceSerializationBinder(string context, IEnumerable<Type> knownTypes, TypeEncounteredDelegate typeEncounteredCallback)
			: base(context, knownTypes.Concat(new Type[1] { typeof(T) }), logOnly: false, typeEncounteredCallback)
		{
		}
	}

	private static class SerializationKnownTypeProvider
	{
		private class ReadOnlyHashSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable
		{
			private readonly HashSet<T> hashSet;

			public int Count => hashSet.Count;

			public bool IsReadOnly => true;

			public ReadOnlyHashSet(HashSet<T> hashSet)
			{
				if (hashSet == null)
				{
					throw new ArgumentNullException("hashSet");
				}
				this.hashSet = hashSet;
			}

			public void Add(T item)
			{
				throw new NotSupportedException();
			}

			public void Clear()
			{
				throw new NotSupportedException();
			}

			public bool Contains(T item)
			{
				return hashSet.Contains(item);
			}

			public void CopyTo(T[] array, int arrayIndex)
			{
				hashSet.CopyTo(array, arrayIndex);
			}

			public IEnumerator<T> GetEnumerator()
			{
				return hashSet.GetEnumerator();
			}

			public bool Remove(T item)
			{
				throw new NotSupportedException();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable)hashSet).GetEnumerator();
			}
		}

		private static readonly object binderMapLock = new object();

		private static readonly Type[] GenericCollectionTypes = new Type[5]
		{
			typeof(Collection<>),
			typeof(List<>),
			typeof(LinkedList<>),
			typeof(HashSet<>),
			typeof(ReadOnlyCollection<>)
		};

		private static readonly Dictionary<Type, ReadOnlyHashSet<Type>> binderMap = new Dictionary<Type, ReadOnlyHashSet<Type>>();

		public static ICollection<Type> GetKnownTypes(Type rootType)
		{
			ReadOnlyHashSet<Type> value;
			lock (binderMapLock)
			{
				if (!binderMap.TryGetValue(rootType, out value))
				{
					value = BuildKnownTypes(rootType);
					binderMap.Add(rootType, value);
				}
			}
			return value;
		}

		private static ReadOnlyHashSet<Type> BuildKnownTypes(Type type)
		{
			HashSet<Type> hashSet = new HashSet<Type>();
			VisitMember(hashSet, type);
			return new ReadOnlyHashSet<Type>(hashSet);
		}

		public static void VisitMember(HashSet<Type> visitedTypes, Type type)
		{
			if (visitedTypes.Contains(type))
			{
				return;
			}
			visitedTypes.Add(type);
			if (type.IsPrimitive)
			{
				return;
			}
			Type genericEnumerableType = GetGenericEnumerableType(type);
			if (genericEnumerableType != null)
			{
				VisitMember(visitedTypes, genericEnumerableType);
				Type defaultEqualityComparer = GetDefaultEqualityComparer(genericEnumerableType);
				VisitMember(visitedTypes, defaultEqualityComparer);
				List<Type> generatedGenericCollectionTypes = GetGeneratedGenericCollectionTypes(genericEnumerableType);
				foreach (Type item in generatedGenericCollectionTypes)
				{
					visitedTypes.Add(item);
				}
			}
			if (type.IsSerializable)
			{
				MemberInfo[] recursiveSerializableMembers = GetRecursiveSerializableMembers(type);
				MemberInfo[] array = recursiveSerializableMembers;
				foreach (MemberInfo member in array)
				{
					type = GetMemberType(member);
					VisitMember(visitedTypes, type);
				}
			}
		}

		public static Type GetMemberType(MemberInfo member)
		{
			return member.MemberType switch
			{
				MemberTypes.Field => ((FieldInfo)member).FieldType, 
				MemberTypes.Property => ((PropertyInfo)member).PropertyType, 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "MemberInfo must be of type FieldInfo, or PropertyInfo but is {0}", new object[1] { member.MemberType })), 
			};
		}

		private static Type GetDefaultEqualityComparer(Type type)
		{
			Type type2 = typeof(EqualityComparer<>).MakeGenericType(type);
			object value = type2.GetProperty("Default", BindingFlags.Static | BindingFlags.Public).GetValue(null, null);
			return value.GetType();
		}

		private static Type[] GetGenericInterfaceTypeArguments(Type type, Type genericInterfaceType)
		{
			Type type2 = (from i in type.GetInterfaces()
				where i.IsGenericType && i.GetGenericTypeDefinition() == genericInterfaceType
				select i).FirstOrDefault();
			if (type2 == null)
			{
				return null;
			}
			return type2.GetGenericArguments();
		}

		private static Type GetGenericEnumerableType(Type type)
		{
			Type[] genericInterfaceTypeArguments = GetGenericInterfaceTypeArguments(type, typeof(IEnumerable<>));
			if (genericInterfaceTypeArguments != null)
			{
				return genericInterfaceTypeArguments[0];
			}
			return null;
		}

		private static List<Type> GetGeneratedGenericCollectionTypes(Type inputType)
		{
			List<Type> list = new List<Type>();
			Type[] typeArguments = new Type[1] { inputType };
			Type[] genericCollectionTypes = GenericCollectionTypes;
			foreach (Type type in genericCollectionTypes)
			{
				if (type.IsGenericType)
				{
					try
					{
						Type item = type.MakeGenericType(typeArguments);
						list.Add(item);
					}
					catch (Exception ex)
					{
						string.Format(CultureInfo.InvariantCulture, "SafeSerialization.GetGeneratedGenericCollectionTypes Exception: {0}", new object[1] { ex });
					}
				}
			}
			try
			{
				Type item2 = inputType.MakeArrayType();
				list.Add(item2);
			}
			catch (Exception ex2)
			{
				string.Format(CultureInfo.InvariantCulture, "SafeSerialization.GetGeneratedGenericCollectionTypes Exception: {0}", new object[1] { ex2 });
			}
			return list;
		}

		private static MemberInfo[] GetRecursiveSerializableMembers(Type type)
		{
			List<FieldInfo> list = null;
			if (type == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type.IsInterface)
			{
				return new MemberInfo[0];
			}
			if (!CheckSerializable(type))
			{
				return new MemberInfo[0];
			}
			MemberInfo[] array = GetSerializableMembers(type);
			Type baseType = type.BaseType;
			if (baseType != null && baseType != typeof(object))
			{
				ArraySegment<Type> parentTypes = GetParentTypes(baseType);
				if (parentTypes.Count > 0)
				{
					list = new List<FieldInfo>();
					for (int i = 0; i < parentTypes.Count; i++)
					{
						baseType = parentTypes.Array[i];
						if (!CheckSerializable(baseType))
						{
							continue;
						}
						FieldInfo[] fields = baseType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
						FieldInfo[] array2 = fields;
						foreach (FieldInfo fieldInfo in array2)
						{
							if (!fieldInfo.IsNotSerialized)
							{
								list.Add(fieldInfo);
							}
						}
					}
					if (list != null && list.Count > 0)
					{
						MemberInfo[] array3 = new MemberInfo[list.Count + array.Length];
						Array.Copy(array, array3, array.Length);
						((ICollection)list).CopyTo((Array)array3, array.Length);
						array = array3;
					}
				}
			}
			return array;
		}

		private static ArraySegment<Type> GetParentTypes(Type parentType)
		{
			Type[] array = null;
			int num = 0;
			Type typeFromHandle = typeof(object);
			Type type = parentType;
			while (type != typeFromHandle)
			{
				if (!type.IsInterface)
				{
					if (array == null || num == array.Length)
					{
						Type[] array2 = new Type[Math.Max(num * 2, 12)];
						if (array != null)
						{
							Array.Copy(array, 0, array2, 0, num);
						}
						array = array2;
					}
					array[num++] = type;
				}
				type = type.BaseType;
			}
			return new ArraySegment<Type>(array, 0, num);
		}

		private static MemberInfo[] GetSerializableMembers(Type type)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			int num = 0;
			for (int i = 0; i < fields.Length; i++)
			{
				if ((fields[i].Attributes & FieldAttributes.NotSerialized) != FieldAttributes.NotSerialized)
				{
					num++;
				}
			}
			if (num != fields.Length)
			{
				FieldInfo[] array = new FieldInfo[num];
				num = 0;
				for (int j = 0; j < fields.Length; j++)
				{
					if ((fields[j].Attributes & FieldAttributes.NotSerialized) != FieldAttributes.NotSerialized)
					{
						array[num] = fields[j];
						num++;
					}
				}
				return array;
			}
			return fields;
		}

		private static bool CheckSerializable(Type type)
		{
			if (type.IsSerializable)
			{
				return true;
			}
			return false;
		}
	}

	public enum FilterDecision
	{
		Allow,
		Deny
	}

	public delegate void TypeEncounteredDelegate(string fullName, FilterDecision decision);

	[Serializable]
	public sealed class BlockedTypeException : ApplicationException
	{
		public BlockedTypeException(string message)
			: base(message)
		{
		}

		private BlockedTypeException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}
	}

	public static bool IsSafeBinaryFormatterStreamWithAllowList(Stream serializationStream, IEnumerable<Type> allowList, TypeEncounteredDelegate typeEncounteredCallback = null, bool allowAllEnums = false)
	{
		return IsSafeBinaryFormatterStreamCommon(new ValidatingBinder(new AllowList(allowList), allowAllEnums, typeEncounteredCallback), serializationStream);
	}

	private static bool IsSafeBinaryFormatterStreamCommon(ValidatingBinder binder, Stream serializationStream)
	{
		serializationStream.Seek(0L, SeekOrigin.Current);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		try
		{
			binaryFormatter.Binder = binder;
			binaryFormatter.Deserialize(serializationStream);
		}
		catch (BlockedTypeException)
		{
			return false;
		}
		finally
		{
			serializationStream.Seek(0L, SeekOrigin.Begin);
		}
		return true;
	}
}
