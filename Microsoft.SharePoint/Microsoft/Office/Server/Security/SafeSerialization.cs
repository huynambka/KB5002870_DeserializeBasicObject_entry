using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Server.Security
{
	// Token: 0x02000007 RID: 7
	internal class SafeSerialization
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002692 File Offset: 0x00000892
		public static bool IsSafeBinaryFormatterStreamWithAllowList(Stream serializationStream, IEnumerable<Type> allowList, bool allowAllEnums = false, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback = null, [CallerMemberName] string cacheName = null)
		{
			return SafeSerialization.IsSafeBinaryFormatterStreamCommon(new SafeSerialization.ValidatingBinderWithCache(cacheName, new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(allowList), allowAllEnums, typeEncounteredCallback)), serializationStream);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000026B0 File Offset: 0x000008B0
		private static bool IsSafeBinaryFormatterStreamCommon(SerializationBinder binder, Stream serializationStream)
		{
			serializationStream.Seek(0L, SeekOrigin.Current);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			try
			{
				binaryFormatter.Binder = binder;
				binaryFormatter.Deserialize(serializationStream);
			}
			catch (SafeSerialization.BlockedTypeException)
			{
				return false;
			}
			finally
			{
				serializationStream.Seek(0L, SeekOrigin.Begin);
			}
			return true;
		}

		// Token: 0x02000008 RID: 8
		public class AllowList
		{
			// Token: 0x06000010 RID: 16 RVA: 0x00002718 File Offset: 0x00000918
			public AllowList(IEnumerable<Type> allowList)
			{
				this.List = allowList;
			}

			// Token: 0x04000005 RID: 5
			public readonly IEnumerable<Type> List;
		}

		// Token: 0x02000009 RID: 9
		public class ValidatingSerializationBinder : SerializationBinder
		{
			// Token: 0x06000011 RID: 17 RVA: 0x00002728 File Offset: 0x00000928
			protected ValidatingSerializationBinder(string context, IEnumerable<Type> knownTypes, bool logOnly = false, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback = null)
			{
				if (string.IsNullOrEmpty(context))
				{
					throw new ArgumentException("context must contain a value", "context");
				}
				if (knownTypes == null)
				{
					throw new ArgumentNullException("knownTypes");
				}
				this.m_knownTypes = SafeSerialization.ValidatingSerializationBinder.BuildKnownTypes(knownTypes);
				this.m_allowedTypeCache = new ConcurrentDictionary<SafeSerialization.ValidatingSerializationBinder.TypeName, Type>();
				this.m_context = context;
				this.m_logOnly = logOnly;
				this.m_typeEncounteredCallback = typeEncounteredCallback;
				if (this.m_knownTypes.Count == 0)
				{
					throw new ArgumentException("The binder should contain at least one known type", "knownTypes");
				}
			}

			// Token: 0x06000012 RID: 18 RVA: 0x000027AB File Offset: 0x000009AB
			public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
			{
				assemblyName = serializedType.Assembly.FullName;
				typeName = serializedType.FullName;
				this.ResolveAndValidateType(new SafeSerialization.ValidatingSerializationBinder.TypeName(assemblyName, typeName), serializedType);
			}

			// Token: 0x06000013 RID: 19 RVA: 0x000027D3 File Offset: 0x000009D3
			public override Type BindToType(string assemblyName, string typeName)
			{
				if (assemblyName == null || assemblyName == "" || assemblyName == "0")
				{
					assemblyName = SafeSerialization.ValidatingSerializationBinder.mscorlibAssembly;
				}
				return this.ResolveAndValidateType(new SafeSerialization.ValidatingSerializationBinder.TypeName(assemblyName, typeName), null);
			}

			// Token: 0x06000014 RID: 20 RVA: 0x00002808 File Offset: 0x00000A08
			private Type ResolveAndValidateType(SafeSerialization.ValidatingSerializationBinder.TypeName typeName, Type type = null)
			{
				Type type2 = this.ResolveAllowedType(typeName, type);
				SafeSerialization.FilterDecision filterDecision = ((type2 == null) ? SafeSerialization.FilterDecision.Deny : SafeSerialization.FilterDecision.Allow);
				if (this.m_typeEncounteredCallback != null)
				{
					this.m_typeEncounteredCallback(typeName.typeName, filterDecision);
				}
				if (filterDecision == SafeSerialization.FilterDecision.Deny)
				{
					string text = this.BuildDenyMessage(typeName.typeName);
					ULS.SendTraceTag(594880665U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					if (!this.m_logOnly)
					{
						throw new SafeSerialization.BlockedTypeException(text);
					}
				}
				return type2;
			}

			// Token: 0x06000015 RID: 21 RVA: 0x0000287C File Offset: 0x00000A7C
			private Type ResolveAllowedType(SafeSerialization.ValidatingSerializationBinder.TypeName typeName, Type type)
			{
				Type type2;
				if (this.m_knownTypes.TryGetValue(typeName, out type2))
				{
					return type2;
				}
				if (type != null)
				{
					if (this.IsTypeAllowed(type))
					{
						type2 = type;
					}
				}
				else if (!this.m_allowedTypeCache.TryGetValue(typeName, out type2))
				{
					Type type3 = Type.GetType(string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[] { typeName.typeName, typeName.assemblyName }));
					if (type3 != null && this.IsTypeAllowed(type3))
					{
						this.m_allowedTypeCache.TryAdd(typeName, type3);
						type2 = type3;
					}
				}
				return type2;
			}

			// Token: 0x06000016 RID: 22 RVA: 0x00002915 File Offset: 0x00000B15
			public bool IsTypeAllowed(Type type)
			{
				return type.IsEnum || type.IsPrimitive;
			}

			// Token: 0x06000017 RID: 23 RVA: 0x00002928 File Offset: 0x00000B28
			private static Dictionary<SafeSerialization.ValidatingSerializationBinder.TypeName, Type> BuildKnownTypes(IEnumerable<Type> types)
			{
				Dictionary<SafeSerialization.ValidatingSerializationBinder.TypeName, Type> dictionary = new Dictionary<SafeSerialization.ValidatingSerializationBinder.TypeName, Type>();
				foreach (Type type in types)
				{
					foreach (Type type2 in SafeSerialization.SerializationKnownTypeProvider.GetKnownTypes(type))
					{
						SafeSerialization.ValidatingSerializationBinder.TypeName typeName = new SafeSerialization.ValidatingSerializationBinder.TypeName(type2.Assembly.FullName, type2.FullName);
						dictionary[typeName] = type2;
					}
				}
				return dictionary;
			}

			// Token: 0x06000018 RID: 24 RVA: 0x000029D0 File Offset: 0x00000BD0
			private string BuildDenyMessage(string typeName)
			{
				return string.Format(CultureInfo.InvariantCulture, "SafeSerialization[Context={0}]: type {1} not allowed.", new object[] { this.m_context, typeName });
			}

			// Token: 0x04000006 RID: 6
			private readonly Dictionary<SafeSerialization.ValidatingSerializationBinder.TypeName, Type> m_knownTypes;

			// Token: 0x04000007 RID: 7
			private readonly ConcurrentDictionary<SafeSerialization.ValidatingSerializationBinder.TypeName, Type> m_allowedTypeCache;

			// Token: 0x04000008 RID: 8
			private readonly string m_context;

			// Token: 0x04000009 RID: 9
			private readonly bool m_logOnly;

			// Token: 0x0400000A RID: 10
			private readonly SafeSerialization.TypeEncounteredDelegate m_typeEncounteredCallback;

			// Token: 0x0400000B RID: 11
			private static readonly string mscorlibAssembly = typeof(object).Assembly.FullName;

			// Token: 0x0200000A RID: 10
			private struct TypeName
			{
				// Token: 0x0600001A RID: 26 RVA: 0x00002A1C File Offset: 0x00000C1C
				public TypeName(string assemblyName, string typeName)
				{
					this.assemblyName = assemblyName;
					this.typeName = typeName;
				}

				// Token: 0x0400000C RID: 12
				public readonly string assemblyName;

				// Token: 0x0400000D RID: 13
				public readonly string typeName;
			}
		}

		// Token: 0x0200000B RID: 11
		public sealed class UnsafeValidatingBinder<T> : SafeSerialization.ValidatingSerializationBinder
		{
			// Token: 0x0600001B RID: 27 RVA: 0x00002A2C File Offset: 0x00000C2C
			public UnsafeValidatingBinder(string context, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback = null)
				: base(context, new Type[] { typeof(T) }, true, typeEncounteredCallback)
			{
			}

			// Token: 0x0600001C RID: 28 RVA: 0x00002A58 File Offset: 0x00000C58
			public UnsafeValidatingBinder(string context, IEnumerable<Type> knownTypes, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback = null)
				: base(context, knownTypes.Concat<Type>(new Type[] { typeof(T) }), true, typeEncounteredCallback)
			{
			}
		}

		// Token: 0x0200000C RID: 12
		public sealed class ExplicitReferenceSerializationBinder<T> : SafeSerialization.ValidatingSerializationBinder
		{
			// Token: 0x0600001D RID: 29 RVA: 0x00002A8C File Offset: 0x00000C8C
			public ExplicitReferenceSerializationBinder(string context, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback = null)
				: base(context, new Type[] { typeof(T) }, false, typeEncounteredCallback)
			{
			}

			// Token: 0x0600001E RID: 30 RVA: 0x00002AB8 File Offset: 0x00000CB8
			public ExplicitReferenceSerializationBinder(string context, IEnumerable<Type> knownTypes, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback = null)
				: base(context, knownTypes.Concat<Type>(new Type[] { typeof(T) }), false, typeEncounteredCallback)
			{
			}
		}

		// Token: 0x0200000D RID: 13
		private static class SerializationKnownTypeProvider
		{
			// Token: 0x0600001F RID: 31 RVA: 0x00002AE9 File Offset: 0x00000CE9
			public static IReadOnlyCollection<Type> GetKnownTypes(Type rootType)
			{
				return SafeSerialization.SerializationKnownTypeProvider.binderMap.GetOrAdd(rootType, new Func<Type, SafeSerialization.SerializationKnownTypeProvider.ReadOnlyHashSet<Type>>(SafeSerialization.SerializationKnownTypeProvider.BuildKnownTypes));
			}

			// Token: 0x06000020 RID: 32 RVA: 0x00002B04 File Offset: 0x00000D04
			private static SafeSerialization.SerializationKnownTypeProvider.ReadOnlyHashSet<Type> BuildKnownTypes(Type type)
			{
				HashSet<Type> hashSet = new HashSet<Type>();
				SafeSerialization.SerializationKnownTypeProvider.VisitMember(hashSet, type);
				return new SafeSerialization.SerializationKnownTypeProvider.ReadOnlyHashSet<Type>(hashSet);
			}

			// Token: 0x06000021 RID: 33 RVA: 0x00002B24 File Offset: 0x00000D24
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
				Type genericEnumerableType = SafeSerialization.SerializationKnownTypeProvider.GetGenericEnumerableType(type);
				if (genericEnumerableType != null)
				{
					SafeSerialization.SerializationKnownTypeProvider.VisitMember(visitedTypes, genericEnumerableType);
					Type defaultEqualityComparer = SafeSerialization.SerializationKnownTypeProvider.GetDefaultEqualityComparer(genericEnumerableType);
					SafeSerialization.SerializationKnownTypeProvider.VisitMember(visitedTypes, defaultEqualityComparer);
					List<Type> generatedGenericCollectionTypes = SafeSerialization.SerializationKnownTypeProvider.GetGeneratedGenericCollectionTypes(genericEnumerableType);
					foreach (Type type2 in generatedGenericCollectionTypes)
					{
						visitedTypes.Add(type2);
					}
				}
				if (type.IsSerializable)
				{
					MemberInfo[] recursiveSerializableMembers = SafeSerialization.SerializationKnownTypeProvider.GetRecursiveSerializableMembers(type);
					foreach (MemberInfo memberInfo in recursiveSerializableMembers)
					{
						type = SafeSerialization.SerializationKnownTypeProvider.GetMemberType(memberInfo);
						SafeSerialization.SerializationKnownTypeProvider.VisitMember(visitedTypes, type);
					}
				}
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002BFC File Offset: 0x00000DFC
			public static Type GetMemberType(MemberInfo member)
			{
				MemberTypes memberType = member.MemberType;
				if (memberType == MemberTypes.Field)
				{
					return ((FieldInfo)member).FieldType;
				}
				if (memberType != MemberTypes.Property)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "MemberInfo must be of type FieldInfo, or PropertyInfo but is {0}", new object[] { member.MemberType }));
				}
				return ((PropertyInfo)member).PropertyType;
			}

			// Token: 0x06000023 RID: 35 RVA: 0x00002C60 File Offset: 0x00000E60
			private static Type GetDefaultEqualityComparer(Type type)
			{
				Type type2 = typeof(EqualityComparer<>).MakeGenericType(new Type[] { type });
				object value = type2.GetProperty("Default", BindingFlags.Static | BindingFlags.Public).GetValue(null);
				return value.GetType();
			}

			// Token: 0x06000024 RID: 36 RVA: 0x00002CC8 File Offset: 0x00000EC8
			private static Type[] GetGenericInterfaceTypeArguments(Type type, Type genericInterfaceType)
			{
				Type type2 = (from i in type.GetInterfaces()
					where i.IsGenericType && i.GetGenericTypeDefinition() == genericInterfaceType
					select i).FirstOrDefault<Type>();
				if (type2 == null)
				{
					return null;
				}
				return type2.GetGenericArguments();
			}

			// Token: 0x06000025 RID: 37 RVA: 0x00002D10 File Offset: 0x00000F10
			private static Type GetGenericEnumerableType(Type type)
			{
				Type[] genericInterfaceTypeArguments = SafeSerialization.SerializationKnownTypeProvider.GetGenericInterfaceTypeArguments(type, typeof(IEnumerable<>));
				if (genericInterfaceTypeArguments != null)
				{
					return genericInterfaceTypeArguments[0];
				}
				return null;
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002D38 File Offset: 0x00000F38
			private static List<Type> GetGeneratedGenericCollectionTypes(Type inputType)
			{
				List<Type> list = new List<Type>();
				Type[] array = new Type[] { inputType };
				foreach (Type type in SafeSerialization.SerializationKnownTypeProvider.GenericCollectionTypes)
				{
					if (type.IsGenericType)
					{
						try
						{
							Type type2 = type.MakeGenericType(array);
							list.Add(type2);
						}
						catch (Exception ex)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "SafeSerialization.GetGeneratedGenericCollectionTypes Exception: {0}", new object[] { ex });
							ULS.SendTraceTag(593884870U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
						}
					}
				}
				try
				{
					Type type3 = inputType.MakeArrayType();
					list.Add(type3);
				}
				catch (Exception ex2)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "SafeSerialization.GetGeneratedGenericCollectionTypes Exception: {0}", new object[] { ex2 });
					ULS.SendTraceTag(593884869U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
				}
				return list;
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002E34 File Offset: 0x00001034
			private static MemberInfo[] GetRecursiveSerializableMembers(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("name");
				}
				if (type.IsInterface)
				{
					return new MemberInfo[0];
				}
				if (!SafeSerialization.SerializationKnownTypeProvider.CheckSerializable(type))
				{
					return new MemberInfo[0];
				}
				MemberInfo[] array = SafeSerialization.SerializationKnownTypeProvider.GetSerializableMembers(type);
				Type type2 = type.BaseType;
				if (type2 != null && type2 != typeof(object))
				{
					ArraySegment<Type> parentTypes = SafeSerialization.SerializationKnownTypeProvider.GetParentTypes(type2);
					if (parentTypes.Count > 0)
					{
						List<FieldInfo> list = new List<FieldInfo>();
						for (int i = 0; i < parentTypes.Count; i++)
						{
							type2 = parentTypes.Array[i];
							if (SafeSerialization.SerializationKnownTypeProvider.CheckSerializable(type2))
							{
								FieldInfo[] fields = type2.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
								foreach (FieldInfo fieldInfo in fields)
								{
									if (!fieldInfo.IsNotSerialized)
									{
										list.Add(fieldInfo);
									}
								}
							}
						}
						if (list != null && list.Count > 0)
						{
							MemberInfo[] array3 = new MemberInfo[list.Count + array.Length];
							Array.Copy(array, array3, array.Length);
							((ICollection)list).CopyTo(array3, array.Length);
							array = array3;
						}
					}
				}
				return array;
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002F58 File Offset: 0x00001158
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

			// Token: 0x06000029 RID: 41 RVA: 0x00002FCC File Offset: 0x000011CC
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

			// Token: 0x0600002A RID: 42 RVA: 0x00003050 File Offset: 0x00001250
			private static bool CheckSerializable(Type type)
			{
				return type.IsSerializable;
			}

			// Token: 0x0400000E RID: 14
			private static readonly Type[] GenericCollectionTypes = new Type[]
			{
				typeof(Collection<>),
				typeof(List<>),
				typeof(LinkedList<>),
				typeof(HashSet<>),
				typeof(ReadOnlyCollection<>)
			};

			// Token: 0x0400000F RID: 15
			private static readonly ConcurrentDictionary<Type, SafeSerialization.SerializationKnownTypeProvider.ReadOnlyHashSet<Type>> binderMap = new ConcurrentDictionary<Type, SafeSerialization.SerializationKnownTypeProvider.ReadOnlyHashSet<Type>>();

			// Token: 0x0200000E RID: 14
			private class ReadOnlyHashSet<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
			{
				// Token: 0x0600002C RID: 44 RVA: 0x000030C5 File Offset: 0x000012C5
				public ReadOnlyHashSet(HashSet<T> hashSet)
				{
					if (hashSet == null)
					{
						throw new ArgumentNullException("hashSet");
					}
					this.hashSet = hashSet;
				}

				// Token: 0x17000001 RID: 1
				// (get) Token: 0x0600002D RID: 45 RVA: 0x000030E2 File Offset: 0x000012E2
				public int Count
				{
					get
					{
						return this.hashSet.Count;
					}
				}

				// Token: 0x0600002E RID: 46 RVA: 0x000030EF File Offset: 0x000012EF
				public IEnumerator<T> GetEnumerator()
				{
					return this.hashSet.GetEnumerator();
				}

				// Token: 0x0600002F RID: 47 RVA: 0x00003101 File Offset: 0x00001301
				IEnumerator IEnumerable.GetEnumerator()
				{
					return ((IEnumerable)this.hashSet).GetEnumerator();
				}

				// Token: 0x04000010 RID: 16
				private readonly HashSet<T> hashSet;
			}
		}

		// Token: 0x0200000F RID: 15
		public sealed class ValidatingBinder : SerializationBinder
		{
			// Token: 0x06000030 RID: 48 RVA: 0x0000310E File Offset: 0x0000130E
			public ValidatingBinder(SafeSerialization.AllowList allowList, bool allowAllEnums, SafeSerialization.TypeEncounteredDelegate typeEncounteredCallback)
			{
				this.m_allowList = ((allowList != null) ? new HashSet<Type>(allowList.List) : new HashSet<Type>());
				this.m_allowAllEnums = allowAllEnums;
				this.m_typeEncounteredCallback = typeEncounteredCallback;
			}

			// Token: 0x06000031 RID: 49 RVA: 0x0000313F File Offset: 0x0000133F
			public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00003148 File Offset: 0x00001348
			public override Type BindToType(string assemblyName, string typeName)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[] { typeName, assemblyName });
				Type type = Type.GetType(text);
				string text2 = ((type != null) ? type.FullName : text);
				SafeSerialization.FilterDecision filterDecision = SafeSerialization.FilterDecision.Deny;
				if (type != null && (this.m_allowList.Contains(type) || (this.m_allowAllEnums && type.IsEnum)))
				{
					filterDecision = SafeSerialization.FilterDecision.Allow;
				}
				if (this.m_typeEncounteredCallback != null)
				{
					this.m_typeEncounteredCallback(text2, filterDecision);
				}
				if (filterDecision == SafeSerialization.FilterDecision.Deny)
				{
					ULS.SendTraceTag(594896610U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SafeSerialization: blocked type {0} denied.", new object[] { text2 });
					throw new SafeSerialization.BlockedTypeException(text2);
				}
				return type;
			}

			// Token: 0x04000011 RID: 17
			private HashSet<Type> m_allowList;

			// Token: 0x04000012 RID: 18
			private SafeSerialization.TypeEncounteredDelegate m_typeEncounteredCallback;

			// Token: 0x04000013 RID: 19
			private bool m_allowAllEnums;
		}

		// Token: 0x02000010 RID: 16
		public sealed class ValidatingBinderWithCache : SerializationBinder
		{
			// Token: 0x06000033 RID: 51 RVA: 0x00003204 File Offset: 0x00001404
			public ValidatingBinderWithCache(string cacheName, SerializationBinder binder)
			{
				this._cacheName = cacheName;
				this._binder = binder;
			}

			// Token: 0x06000034 RID: 52 RVA: 0x0000321A File Offset: 0x0000141A
			public override void BindToName(Type serializedType, out string assemblyName, out string typeName)
			{
				this._binder.BindToName(serializedType, out assemblyName, out typeName);
			}

			// Token: 0x06000035 RID: 53 RVA: 0x0000322C File Offset: 0x0000142C
			public override Type BindToType(string assemblyName, string typeName)
			{
				SafeSerialization.ValidatingBinderWithCache.BinderCache binderCache = this.GetBinderCache(this._cacheName);
				SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue binderCacheValue = binderCache.BindToTypeWithCache(assemblyName, typeName, this._binder);
				if (binderCacheValue.Decision == SafeSerialization.FilterDecision.Deny)
				{
					throw binderCacheValue.Exception;
				}
				return binderCacheValue.TypeInstance;
			}

			// Token: 0x06000036 RID: 54 RVA: 0x00003275 File Offset: 0x00001475
			private SafeSerialization.ValidatingBinderWithCache.BinderCache GetBinderCache(string cacheName)
			{
				return SafeSerialization.ValidatingBinderWithCache._caches.GetOrAdd(cacheName, (string _) => new SafeSerialization.ValidatingBinderWithCache.BinderCache());
			}

			// Token: 0x04000014 RID: 20
			private static ConcurrentDictionary<string, SafeSerialization.ValidatingBinderWithCache.BinderCache> _caches = new ConcurrentDictionary<string, SafeSerialization.ValidatingBinderWithCache.BinderCache>();

			// Token: 0x04000015 RID: 21
			private readonly string _cacheName;

			// Token: 0x04000016 RID: 22
			private readonly SerializationBinder _binder;

			// Token: 0x02000011 RID: 17
			private class BinderCache
			{
				// Token: 0x06000039 RID: 57 RVA: 0x000032D4 File Offset: 0x000014D4
				public SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue BindToTypeWithCache(string assemblyName, string typeName, SerializationBinder binder)
				{
					SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey binderCacheKey = new SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey(assemblyName, typeName);
					return this._cache.GetOrAdd(binderCacheKey, (SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey key) => this.BindToType(key.AssemblyName, key.TypeName, binder));
				}

				// Token: 0x0600003A RID: 58 RVA: 0x00003318 File Offset: 0x00001518
				public SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue BindToType(string assemblyName, string typeName, SerializationBinder binder)
				{
					SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue binderCacheValue;
					try
					{
						Type type = binder.BindToType(assemblyName, typeName);
						binderCacheValue = new SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue(type);
					}
					catch (SafeSerialization.BlockedTypeException ex)
					{
						binderCacheValue = new SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue(ex);
					}
					return binderCacheValue;
				}

				// Token: 0x04000018 RID: 24
				private readonly ConcurrentDictionary<SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey, SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue> _cache = new ConcurrentDictionary<SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey, SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheValue>();

				// Token: 0x02000012 RID: 18
				private struct BinderCacheKey : IEquatable<SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey>
				{
					// Token: 0x0600003C RID: 60 RVA: 0x00003367 File Offset: 0x00001567
					public BinderCacheKey(string assemblyName, string typeName)
					{
						this.AssemblyName = assemblyName;
						this.TypeName = typeName;
					}

					// Token: 0x0600003D RID: 61 RVA: 0x00003377 File Offset: 0x00001577
					public override bool Equals(object obj)
					{
						return obj is SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey && this.Equals((SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey)obj);
					}

					// Token: 0x0600003E RID: 62 RVA: 0x0000338F File Offset: 0x0000158F
					public bool Equals(SafeSerialization.ValidatingBinderWithCache.BinderCache.BinderCacheKey other)
					{
						return this.AssemblyName == other.AssemblyName && this.TypeName == other.TypeName;
					}

					// Token: 0x0600003F RID: 63 RVA: 0x000033BC File Offset: 0x000015BC
					public override int GetHashCode()
					{
						int num = 27;
						num = 13 * num + this.AssemblyName.GetHashCode();
						return 13 * num + this.TypeName.GetHashCode();
					}

					// Token: 0x04000019 RID: 25
					public readonly string AssemblyName;

					// Token: 0x0400001A RID: 26
					public readonly string TypeName;
				}

				// Token: 0x02000013 RID: 19
				public struct BinderCacheValue
				{
					// Token: 0x06000040 RID: 64 RVA: 0x000033EF File Offset: 0x000015EF
					public BinderCacheValue(Type typeInstance)
					{
						this.Decision = SafeSerialization.FilterDecision.Allow;
						this.TypeInstance = typeInstance;
						this.Exception = null;
					}

					// Token: 0x06000041 RID: 65 RVA: 0x00003406 File Offset: 0x00001606
					public BinderCacheValue(SafeSerialization.BlockedTypeException exception)
					{
						this.Exception = exception;
						this.TypeInstance = null;
						this.Decision = SafeSerialization.FilterDecision.Deny;
					}

					// Token: 0x0400001B RID: 27
					public readonly SafeSerialization.FilterDecision Decision;

					// Token: 0x0400001C RID: 28
					public readonly Type TypeInstance;

					// Token: 0x0400001D RID: 29
					public readonly SafeSerialization.BlockedTypeException Exception;
				}
			}
		}

		// Token: 0x02000014 RID: 20
		public enum FilterDecision
		{
			// Token: 0x0400001F RID: 31
			Allow,
			// Token: 0x04000020 RID: 32
			Deny
		}

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000043 RID: 67
		public delegate void TypeEncounteredDelegate(string fullName, SafeSerialization.FilterDecision decision);

		// Token: 0x02000016 RID: 22
		[Serializable]
		public sealed class BlockedTypeException : ApplicationException
		{
			// Token: 0x06000046 RID: 70 RVA: 0x0000341D File Offset: 0x0000161D
			public BlockedTypeException(string message)
				: base(message)
			{
			}

			// Token: 0x06000047 RID: 71 RVA: 0x00003426 File Offset: 0x00001626
			private BlockedTypeException(SerializationInfo si, StreamingContext sc)
				: base(si, sc)
			{
			}
		}
	}
}
