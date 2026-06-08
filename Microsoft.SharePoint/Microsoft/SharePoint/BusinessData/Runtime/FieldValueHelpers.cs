using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003706 RID: 14086
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class FieldValueHelpers
	{
		// Token: 0x0602095A RID: 133466 RVA: 0x00B4EEAA File Offset: 0x00B4D0AA
		internal static bool ShouldCheckForDataConversion(Type type)
		{
			return FieldValueHelpers.dataTypeConversionMap.ContainsKey(type);
		}

		// Token: 0x0602095B RID: 133467 RVA: 0x00B4EEB8 File Offset: 0x00B4D0B8
		internal static bool IsDataTypeConversionValid(Type type, Type expectedType)
		{
			bool flag = false;
			if (FieldValueHelpers.dataTypeConversionMap.ContainsKey(type))
			{
				expectedType = ((expectedType.IsGenericType && expectedType.GetGenericTypeDefinition().Equals(typeof(Nullable<>))) ? Nullable.GetUnderlyingType(expectedType) : expectedType);
				flag = FieldValueHelpers.dataTypeConversionMap[type].Contains(expectedType);
			}
			return flag;
		}

		// Token: 0x0602095C RID: 133468 RVA: 0x00B4EF14 File Offset: 0x00B4D114
		internal static bool IsTypeCsomConversionValid(object value, Type expectedType)
		{
			bool flag = false;
			if (value != null && SPAppAdministrationSecurityContext.CheckIfInClientRequest())
			{
				Type type = value.GetType();
				flag = FieldValueHelpers.IsDataTypeConversionValid(type, expectedType);
			}
			return flag;
		}

		// Token: 0x0602095D RID: 133469 RVA: 0x00B4EF40 File Offset: 0x00B4D140
		internal static object ChangeCsomDataType(object value, Type expectedType)
		{
			object obj = value;
			Type type = value.GetType();
			if (!expectedType.Equals(type))
			{
				if (expectedType.IsGenericType && expectedType.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					expectedType = expectedType.GetGenericArguments()[0];
				}
				if (FieldValueHelpers.IsDataTypeConversionValid(type, expectedType))
				{
					if (expectedType.Equals(typeof(Guid)))
					{
						obj = new Guid((string)value);
					}
					else if (expectedType.Equals(typeof(TimeSpan)))
					{
						obj = XmlConvert.ToTimeSpan((string)value);
					}
					else
					{
						obj = Convert.ChangeType(value, expectedType);
					}
				}
			}
			return obj;
		}

		// Token: 0x0602095E RID: 133470 RVA: 0x00B4EFE7 File Offset: 0x00B4D1E7
		public static string Escape(string unescaped)
		{
			return Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(unescaped);
		}

		// Token: 0x0602095F RID: 133471 RVA: 0x00B4EFF0 File Offset: 0x00B4D1F0
		internal static List<string> GetAllFieldsDotNotation(IView view, object[] dataSources)
		{
			View view2 = view as View;
			List<string> list = new List<string>();
			if (view2.IsOfParameters)
			{
				int num = 0;
				using (IEnumerator<ITypeDescriptor> enumerator = view2.RootTypeDescriptors.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ITypeDescriptor typeDescriptor = enumerator.Current;
						object parameterRootValue = RuleInterpretingTypeReflector.GetParameterRootValue(typeDescriptor, dataSources[num++]);
						list.AddRange(FieldValueHelpers.GetAllFieldsDotNotation(typeDescriptor, typeDescriptor.GetParameter().TypeReflector, parameterRootValue, FieldValueHelpers.Escape(typeDescriptor.Name)));
					}
					return list;
				}
			}
			object obj = dataSources[0];
			IEnumerator<ITypeDescriptor> enumerator2 = view2.RootTypeDescriptors.GetEnumerator();
			enumerator2.MoveNext();
			ITypeDescriptor typeDescriptor2 = enumerator2.Current;
			ITypeDescriptorCollection childTypeDescriptors = typeDescriptor2.GetChildTypeDescriptors();
			ITypeReflector typeReflector = typeDescriptor2.GetParameter().TypeReflector;
			foreach (ITypeDescriptor typeDescriptor3 in childTypeDescriptors)
			{
				object obj2 = typeReflector.Get(typeDescriptor3, typeDescriptor2, obj);
				ITypeReflector typeReflector2 = typeDescriptor3.GetParameter().TypeReflector;
				list.AddRange(FieldValueHelpers.GetAllFieldsDotNotation(typeDescriptor3, typeReflector2, obj2, FieldValueHelpers.Escape(typeDescriptor3.Name)));
			}
			return list;
		}

		// Token: 0x06020960 RID: 133472 RVA: 0x00B4F138 File Offset: 0x00B4D338
		internal static List<string> GetAllFieldsDotNotation(ITypeDescriptor td, ITypeReflector tr, object dataSource, string fieldDotNotation)
		{
			List<string> list = new List<string>();
			if (td.IsLeaf())
			{
				list.Add(fieldDotNotation);
			}
			else if (td.IsCollection)
			{
				list.Add(fieldDotNotation);
				IEnumerator<ITypeDescriptor> enumerator = td.GetChildTypeDescriptors().GetEnumerator();
				if (enumerator.MoveNext())
				{
					int collectionSize = tr.GetCollectionSize(td, dataSource);
					ITypeDescriptor typeDescriptor = enumerator.Current;
					for (int i = 0; i < collectionSize; i++)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[] { fieldDotNotation, i });
						object obj = tr.Get(typeDescriptor, td, dataSource, i);
						list.AddRange(FieldValueHelpers.GetAllFieldsDotNotation(typeDescriptor, tr, obj, text));
					}
				}
			}
			else
			{
				list.Add(fieldDotNotation);
				foreach (ITypeDescriptor typeDescriptor2 in td.GetChildTypeDescriptors())
				{
					StringBuilder stringBuilder = new StringBuilder(fieldDotNotation);
					stringBuilder.Append('.');
					stringBuilder.Append(FieldValueHelpers.Escape(typeDescriptor2.Name));
					object obj2 = tr.Get(typeDescriptor2, td, dataSource);
					list.AddRange(FieldValueHelpers.GetAllFieldsDotNotation(typeDescriptor2, tr, obj2, stringBuilder.ToString()));
				}
			}
			return list;
		}

		// Token: 0x06020961 RID: 133473 RVA: 0x00B4F284 File Offset: 0x00B4D484
		public static string GetDotNotation(ITypeDescriptor root, ITypeDescriptor node)
		{
			ITypeDescriptor typeDescriptor = node;
			List<string> list = new List<string>(20);
			while (typeDescriptor.Id != root.Id)
			{
				if (typeDescriptor.IsRoot())
				{
					return null;
				}
				list.Add(typeDescriptor.Name);
				typeDescriptor = typeDescriptor.GetParentTypeDescriptor();
			}
			if (list.Count == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(15 * list.Count);
			for (int i = list.Count - 1; i > 0; i--)
			{
				stringBuilder.Append(FieldValueHelpers.Escape(list[i]));
				stringBuilder.Append('.');
			}
			stringBuilder.Append(FieldValueHelpers.Escape(list[0]));
			return stringBuilder.ToString();
		}

		// Token: 0x06020962 RID: 133474 RVA: 0x00B4F32C File Offset: 0x00B4D52C
		public static object GetValue(object adapter, ITypeDescriptor root, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(root.GetChildTypeDescriptors(), dotNotation, cache);
			ITypeDescriptor typeDescriptor = root;
			ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
			object obj = adapter;
			foreach (FieldValueHelpers.DotNotationAction dotNotationAction in list)
			{
				if (obj == null)
				{
					throw new NullReferenceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_NullReference"), new object[] { dotNotationAction.Name, dotNotation }));
				}
				if (dotNotationAction.IsIndexer)
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj, int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture));
				}
				else
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj);
				}
				typeDescriptor = dotNotationAction.TypeDescriptor;
			}
			return obj;
		}

		// Token: 0x06020963 RID: 133475 RVA: 0x00B4F418 File Offset: 0x00B4D618
		public static void SetValue(object adapter, ITypeDescriptor root, string dotNotation, object value, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			FieldValueHelpers.SetValue(adapter, root, dotNotation, value, true, cache);
		}

		// Token: 0x06020964 RID: 133476 RVA: 0x00B4F428 File Offset: 0x00B4D628
		internal static void SetValue(object adapter, ITypeDescriptor root, string dotNotation, object value, bool honorReadOnly, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(root.GetChildTypeDescriptors(), dotNotation, cache);
			ITypeDescriptor typeDescriptor = root;
			ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
			object obj = adapter;
			FieldValueHelpers.DotNotationAction dotNotationAction;
			for (int i = 0; i < list.Count - 1; i++)
			{
				dotNotationAction = list[i];
				if (obj == null)
				{
					throw new NullReferenceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_NullReference"), new object[] { dotNotationAction.Name, dotNotation }));
				}
				if (honorReadOnly && dotNotationAction.TypeDescriptor.IsReadOnly)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
					{
						dotNotationAction.TypeDescriptor.Id,
						dotNotationAction.TypeDescriptor.Name,
						dotNotationAction.TypeDescriptor.IsReadOnly,
						dotNotationAction.TypeDescriptor.ContainsReadOnly
					}));
				}
				if (dotNotationAction.IsIndexer)
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj, int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture));
				}
				else
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj);
				}
				typeDescriptor = dotNotationAction.TypeDescriptor;
			}
			dotNotationAction = list[list.Count - 1];
			if (obj == null)
			{
				throw new NullReferenceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_NullReference"), new object[] { dotNotationAction.Name, dotNotation }));
			}
			if (honorReadOnly && dotNotationAction.TypeDescriptor.ContainsReadOnly)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
				{
					dotNotationAction.TypeDescriptor.Id,
					dotNotationAction.TypeDescriptor.Name,
					dotNotationAction.TypeDescriptor.IsReadOnly,
					dotNotationAction.TypeDescriptor.ContainsReadOnly
				}));
			}
			if (dotNotationAction.IsIndexer)
			{
				typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor, ref obj, value, int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture));
				return;
			}
			typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor, ref obj, value);
		}

		// Token: 0x06020965 RID: 133477 RVA: 0x00B4F6A0 File Offset: 0x00B4D8A0
		internal static object GetValue(object[] adapters, IEnumerable<ITypeDescriptor> roots, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(roots, dotNotation, cache);
			ITypeDescriptor typeDescriptor = null;
			ITypeReflector typeReflector = null;
			object obj = null;
			foreach (FieldValueHelpers.DotNotationAction dotNotationAction in list)
			{
				if (typeDescriptor == null)
				{
					int num = 0;
					using (IEnumerator<ITypeDescriptor> enumerator2 = roots.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							ITypeDescriptor typeDescriptor2 = enumerator2.Current;
							if (typeDescriptor2.Id == dotNotationAction.TypeDescriptor.Id)
							{
								typeDescriptor = typeDescriptor2;
								typeReflector = typeDescriptor.GetParameter().TypeReflector;
								obj = adapters[num];
								break;
							}
							num++;
						}
						continue;
					}
				}
				if (obj == null)
				{
					throw new NullReferenceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_NullReference"), new object[] { dotNotationAction.Name, dotNotation }));
				}
				if (dotNotationAction.IsIndexer)
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj, int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture));
				}
				else
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj);
				}
				typeDescriptor = dotNotationAction.TypeDescriptor;
			}
			if (list.Count == 1)
			{
				obj = RuleInterpretingTypeReflector.GetParameterRootValue(list[0].TypeDescriptor, obj);
			}
			return obj;
		}

		// Token: 0x06020966 RID: 133478 RVA: 0x00B4F828 File Offset: 0x00B4DA28
		internal static void InstantiatePath(object adapter, ITypeDescriptor root, string dotNotation, IMethodInstance methodInstance, bool honorReadOnly, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(root.GetChildTypeDescriptors(), dotNotation, cache);
			ITypeDescriptor typeDescriptor = null;
			ITypeDescriptor typeDescriptor2 = root;
			ITypeReflector typeReflector = typeDescriptor2.GetParameter().TypeReflector;
			object obj = adapter;
			bool flag = false;
			object obj2 = null;
			object obj3 = null;
			for (int i = 0; i < list.Count; i++)
			{
				obj3 = obj2;
				obj2 = obj;
				FieldValueHelpers.DotNotationAction dotNotationAction = list[i];
				if (honorReadOnly && dotNotationAction.TypeDescriptor.ContainsReadOnly)
				{
					flag = true;
				}
				if (dotNotationAction.IsIndexer)
				{
					int num = int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture);
					int collectionSize = typeReflector.GetCollectionSize(typeDescriptor2, obj);
					if (collectionSize <= num)
					{
						if (flag)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
							{
								dotNotationAction.TypeDescriptor.Id,
								dotNotationAction.TypeDescriptor.Name,
								dotNotationAction.TypeDescriptor.IsReadOnly,
								dotNotationAction.TypeDescriptor.ContainsReadOnly
							}));
						}
						if (typeDescriptor != null)
						{
							object obj4 = typeReflector.Instantiate(typeDescriptor2, num + 1, methodInstance);
							if (obj4 == null)
							{
								obj4 = typeReflector.Instantiate(typeDescriptor2, num + 1);
							}
							for (int j = 0; j < collectionSize; j++)
							{
								object obj5 = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor2, obj, j);
								typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor2, ref obj4, obj5, j);
							}
							typeReflector.Set(typeDescriptor2, typeDescriptor, ref obj3, obj4);
							obj2 = obj4;
						}
					}
					if (i == list.Count - 1)
					{
						return;
					}
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor2, obj2, num);
					if (obj == null)
					{
						if (flag)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
							{
								dotNotationAction.TypeDescriptor.Id,
								dotNotationAction.TypeDescriptor.Name,
								dotNotationAction.TypeDescriptor.IsReadOnly,
								dotNotationAction.TypeDescriptor.ContainsReadOnly
							}));
						}
						obj = typeReflector.Instantiate(dotNotationAction.TypeDescriptor, methodInstance);
						if (obj == null)
						{
							obj = typeReflector.Instantiate(dotNotationAction.TypeDescriptor);
						}
						typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor2, ref obj2, obj, num);
					}
				}
				else
				{
					if (i == list.Count - 1)
					{
						return;
					}
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor2, obj2);
					if (obj == null)
					{
						if (flag)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
							{
								dotNotationAction.TypeDescriptor.Id,
								dotNotationAction.TypeDescriptor.Name,
								dotNotationAction.TypeDescriptor.IsReadOnly,
								dotNotationAction.TypeDescriptor.ContainsReadOnly
							}));
						}
						obj = typeReflector.Instantiate(dotNotationAction.TypeDescriptor, methodInstance);
						if (obj == null)
						{
							obj = typeReflector.Instantiate(dotNotationAction.TypeDescriptor);
						}
						typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor2, ref obj2, obj);
					}
				}
				typeDescriptor = typeDescriptor2;
				typeDescriptor2 = dotNotationAction.TypeDescriptor;
			}
		}

		// Token: 0x06020967 RID: 133479 RVA: 0x00B4FB7D File Offset: 0x00B4DD7D
		internal static void SetValue(object[] adapters, IEnumerable<ITypeDescriptor> roots, string dotNotation, object value, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			FieldValueHelpers.SetValue(adapters, roots, dotNotation, value, true, cache);
		}

		// Token: 0x06020968 RID: 133480 RVA: 0x00B4FB8C File Offset: 0x00B4DD8C
		internal static void SetValue(object[] adapters, IEnumerable<ITypeDescriptor> roots, string dotNotation, object value, bool honorReadOnly, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(roots, dotNotation, cache);
			ITypeDescriptor typeDescriptor = list[0].TypeDescriptor;
			ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
			object obj = null;
			int i = 0;
			foreach (ITypeDescriptor typeDescriptor2 in roots)
			{
				if (typeDescriptor2.Id == typeDescriptor.Id)
				{
					if (list.Count != 1)
					{
						obj = adapters[i];
						break;
					}
					if (honorReadOnly && list[0].TypeDescriptor.ContainsReadOnly)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
						{
							list[0].TypeDescriptor.Id,
							list[0].TypeDescriptor.Name,
							list[0].TypeDescriptor.IsReadOnly,
							list[0].TypeDescriptor.ContainsReadOnly
						}));
					}
					adapters[i] = RuleInterpretingTypeReflector.SetParameterRootValue(list[0].TypeDescriptor, value);
					return;
				}
				else
				{
					i++;
				}
			}
			FieldValueHelpers.DotNotationAction dotNotationAction;
			for (i = 1; i < list.Count - 1; i++)
			{
				dotNotationAction = list[i];
				if (obj == null)
				{
					throw new NullReferenceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_NullReference"), new object[] { dotNotationAction.Name, dotNotation }));
				}
				if (honorReadOnly && dotNotationAction.TypeDescriptor.IsReadOnly)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
					{
						dotNotationAction.TypeDescriptor.Id,
						dotNotationAction.TypeDescriptor.Name,
						dotNotationAction.TypeDescriptor.IsReadOnly,
						dotNotationAction.TypeDescriptor.ContainsReadOnly
					}));
				}
				if (dotNotationAction.IsIndexer)
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj, int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture));
				}
				else
				{
					obj = typeReflector.Get(dotNotationAction.TypeDescriptor, typeDescriptor, obj);
				}
				typeDescriptor = dotNotationAction.TypeDescriptor;
			}
			dotNotationAction = list[list.Count - 1];
			if (obj == null)
			{
				throw new NullReferenceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_NullReference"), new object[] { dotNotationAction.Name, dotNotation }));
			}
			if (honorReadOnly && dotNotationAction.TypeDescriptor.ContainsReadOnly)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ReadOnlyField"), new object[]
				{
					dotNotationAction.TypeDescriptor.Id,
					dotNotationAction.TypeDescriptor.Name,
					dotNotationAction.TypeDescriptor.IsReadOnly,
					dotNotationAction.TypeDescriptor.ContainsReadOnly
				}));
			}
			if (dotNotationAction.IsIndexer)
			{
				typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor, ref obj, value, int.Parse(dotNotationAction.Name, CultureInfo.InvariantCulture));
				return;
			}
			typeReflector.Set(dotNotationAction.TypeDescriptor, typeDescriptor, ref obj, value);
		}

		// Token: 0x06020969 RID: 133481 RVA: 0x00B4FF64 File Offset: 0x00B4E164
		internal static bool VerifyDotNotation(IView view, string dotNotation)
		{
			return FieldValueHelpers.VerifyDotNotation(view, dotNotation, null);
		}

		// Token: 0x0602096A RID: 133482 RVA: 0x00B4FF70 File Offset: 0x00B4E170
		internal static bool VerifyDotNotation(IView view, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IList<ITypeDescriptor> list = new List<ITypeDescriptor>(view.Fields.Count);
			foreach (IField field in view.Fields)
			{
				list.Add(field.TypeDescriptor);
			}
			return FieldValueHelpers.SplitWithTypeDescriptors(list, dotNotation, cache, false) != null;
		}

		// Token: 0x0602096B RID: 133483 RVA: 0x00B4FFE4 File Offset: 0x00B4E1E4
		internal static ITypeDescriptor GetTypeDescriptorByDotNotation(IView view, string dotNotation)
		{
			return FieldValueHelpers.GetTypeDescriptorByDotNotation(view, dotNotation, null);
		}

		// Token: 0x0602096C RID: 133484 RVA: 0x00B4FFF0 File Offset: 0x00B4E1F0
		internal static ITypeDescriptor GetTypeDescriptorByDotNotation(IView view, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			View view2 = view as View;
			IEnumerable<ITypeDescriptor> enumerable;
			if (view2.IsOfParameters)
			{
				enumerable = view2.RootTypeDescriptors;
			}
			else
			{
				IEnumerator<ITypeDescriptor> enumerator = view2.RootTypeDescriptors.GetEnumerator();
				enumerator.MoveNext();
				enumerable = enumerator.Current.GetChildTypeDescriptors();
			}
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(enumerable, dotNotation, cache);
			return list[list.Count - 1].TypeDescriptor;
		}

		// Token: 0x0602096D RID: 133485 RVA: 0x00B50058 File Offset: 0x00B4E258
		internal static ITypeDescriptor GetTypeDescriptorByDotNotation(ITypeDescriptor root, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			IEnumerable<ITypeDescriptor> enumerable = new ITypeDescriptor[] { root };
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.SplitWithTypeDescriptors(enumerable, dotNotation, cache);
			return list[list.Count - 1].TypeDescriptor;
		}

		// Token: 0x0602096E RID: 133486 RVA: 0x00B50094 File Offset: 0x00B4E294
		internal static Type GetTypeByDotNotation(IView view, string dotNotation)
		{
			return FieldValueHelpers.GetTypeByDotNotation(view, dotNotation, null);
		}

		// Token: 0x0602096F RID: 133487 RVA: 0x00B500A0 File Offset: 0x00B4E2A0
		internal static Type GetTypeByDotNotation(IView view, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(view, dotNotation, cache);
			return typeDescriptorByDotNotation.GetParameter().TypeReflector.GetDotNetType(typeDescriptorByDotNotation);
		}

		// Token: 0x06020970 RID: 133488 RVA: 0x00B500C7 File Offset: 0x00B4E2C7
		internal static IList<FieldValueHelpers.DotNotationAction> SplitWithTypeDescriptors(IEnumerable<ITypeDescriptor> roots, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache)
		{
			return FieldValueHelpers.SplitWithTypeDescriptors(roots, dotNotation, cache, true);
		}

		// Token: 0x06020971 RID: 133489 RVA: 0x00B500D4 File Offset: 0x00B4E2D4
		internal static IList<FieldValueHelpers.DotNotationAction> SplitWithTypeDescriptors(IEnumerable<ITypeDescriptor> roots, string dotNotation, IDictionary<string, IList<FieldValueHelpers.DotNotationAction>> cache, bool throwWhenAbsent)
		{
			IList<FieldValueHelpers.DotNotationAction> list = null;
			bool flag = false;
			if (cache != null && cache.TryGetValue(dotNotation, out list))
			{
				flag = true;
			}
			if (!flag)
			{
				list = FieldValueHelpers.SplitWithTypeDescriptorsInternal(roots, dotNotation);
				if (cache != null)
				{
					cache[dotNotation] = list;
				}
			}
			if (list == null && throwWhenAbsent)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TypeDescriptorMismatch"), new object[] { dotNotation }));
			}
			return list;
		}

		// Token: 0x06020972 RID: 133490 RVA: 0x00B50140 File Offset: 0x00B4E340
		private static IList<FieldValueHelpers.DotNotationAction> SplitWithTypeDescriptorsInternal(IEnumerable<ITypeDescriptor> roots, string dotNotation)
		{
			IEnumerable<ITypeDescriptor> enumerable = roots;
			IList<FieldValueHelpers.DotNotationAction> list = FieldValueHelpers.Split(dotNotation);
			for (int i = 0; i < list.Count; i++)
			{
				FieldValueHelpers.DotNotationAction dotNotationAction = list[i];
				bool flag = false;
				foreach (ITypeDescriptor typeDescriptor in enumerable)
				{
					if (dotNotationAction.IsIndexer)
					{
						ITypeDescriptor parentTypeDescriptor = typeDescriptor.GetParentTypeDescriptor();
						if (!parentTypeDescriptor.IsCollection || parentTypeDescriptor.GetChildTypeDescriptors().Count != 1)
						{
							throw new InvalidMetadataObjectException("Type descriptor should have been a collection with a single child");
						}
						flag = true;
					}
					else if (typeDescriptor.Name == dotNotationAction.Name)
					{
						flag = true;
					}
					if (flag)
					{
						enumerable = typeDescriptor.GetChildTypeDescriptors();
						dotNotationAction.TypeDescriptor = typeDescriptor;
						list[i] = dotNotationAction;
						break;
					}
				}
				if (!flag)
				{
					return null;
				}
			}
			return list;
		}

		// Token: 0x06020973 RID: 133491 RVA: 0x00B50230 File Offset: 0x00B4E430
		internal static IList<FieldValueHelpers.DotNotationAction> Split(string dotNotation)
		{
			if (string.IsNullOrEmpty(dotNotation))
			{
				throw new ArgumentNullException(dotNotation);
			}
			List<FieldValueHelpers.DotNotationAction> list = new List<FieldValueHelpers.DotNotationAction>(20);
			FieldValueHelpers.DotNotationAction dotNotationAction = default(FieldValueHelpers.DotNotationAction);
			char[] array = new char[dotNotation.Length];
			bool flag = false;
			int num = 0;
			bool flag2 = false;
			bool flag3 = false;
			for (int i = 0; i < dotNotation.Length; i++)
			{
				char c = dotNotation[i];
				bool flag4 = false;
				if (flag)
				{
					if (c != '.' && c != '\\' && c != '[')
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEscapeChar"), new object[] { dotNotation, c, i }));
					}
					array[num++] = c;
					flag = false;
				}
				else if (c == '\\')
				{
					if (flag3)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_IndexerInvalidFollow"), new object[] { dotNotation, c, i }));
					}
					flag = true;
				}
				else if (!flag2 && c == '[')
				{
					if (i == 0)
					{
						dotNotationAction.IsIndexer = true;
					}
					else
					{
						flag4 = true;
					}
					flag2 = true;
				}
				else if (!flag2 && c == '.')
				{
					flag4 = true;
				}
				else if (flag2 && c == ']')
				{
					flag2 = false;
					flag3 = true;
				}
				else
				{
					if (flag3)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEscapeChar"), new object[] { dotNotation, c, i }));
					}
					if (flag2 && !char.IsDigit(c))
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_CharacterInIndexer"), new object[] { dotNotation, c, i }));
					}
					array[num++] = c;
				}
				if (flag4)
				{
					if (num == 0)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_ZeroLengthToken"), new object[] { dotNotation, i }));
					}
					dotNotationAction.Name = new string(array, 0, num);
					list.Add(dotNotationAction);
					if ((long)list.Count > 20L)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TooDeep"), new object[] { 20U, dotNotation }));
					}
					dotNotationAction = default(FieldValueHelpers.DotNotationAction);
					if (flag2)
					{
						dotNotationAction.IsIndexer = true;
					}
					num = 0;
					flag3 = false;
				}
			}
			if (flag)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEnd"), new object[] { dotNotation, '\\' }));
			}
			if (num == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEnd"), new object[] { dotNotation, '.' }));
			}
			dotNotationAction.Name = new string(array, 0, num);
			list.Add(dotNotationAction);
			if ((long)list.Count > 20L)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_TooDeep"), new object[] { 20U, dotNotation }));
			}
			if (flag2)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_DotNotation_InvalidEnd"), new object[] { dotNotation, '[' }));
			}
			return list;
		}

		// Token: 0x06020974 RID: 133492 RVA: 0x00B50618 File Offset: 0x00B4E818
		private static string GetXmlNamespaceFromTypeDescriptor(ITypeDescriptor td)
		{
			string @namespace = td.GetParameter().GetMethod().GetDataClass()
				.Namespace;
			return Uri.EscapeUriString("http://tempuri.org/XMLSchema.xsd/" + @namespace);
		}

		// Token: 0x06020975 RID: 133493 RVA: 0x00B5064C File Offset: 0x00B4E84C
		private static string GetXmlNamespaceFromView(IView view)
		{
			string @namespace = view.Entity.Namespace;
			return Uri.EscapeUriString("http://tempuri.org/XMLSchema.xsd/" + @namespace);
		}

		// Token: 0x06020976 RID: 133494 RVA: 0x00B50675 File Offset: 0x00B4E875
		public static string GenerateSchema(ITypeDescriptor td)
		{
			return FieldValueHelpers.GenerateSchema(td.GetChildTypeDescriptors(), td.Name, FieldValueHelpers.GetXmlNamespaceFromTypeDescriptor(td), null);
		}

		// Token: 0x06020977 RID: 133495 RVA: 0x00B50690 File Offset: 0x00B4E890
		public static string GenerateSchema(IView view)
		{
			View view2 = view as View;
			if (view2.IsOfParameters)
			{
				return FieldValueHelpers.GenerateSchema(view2.RootTypeDescriptors, view);
			}
			IEnumerator<ITypeDescriptor> enumerator = view2.RootTypeDescriptors.GetEnumerator();
			enumerator.MoveNext();
			ITypeDescriptor typeDescriptor = enumerator.Current;
			ITypeDescriptorCollection childTypeDescriptors = typeDescriptor.GetChildTypeDescriptors();
			return FieldValueHelpers.GenerateSchema(childTypeDescriptors, view);
		}

		// Token: 0x06020978 RID: 133496 RVA: 0x00B506E4 File Offset: 0x00B4E8E4
		internal static string GenerateSchema(IEnumerable<ITypeDescriptor> fieldTds, IView view)
		{
			View view2 = view as View;
			return FieldValueHelpers.GenerateSchema(fieldTds, view.Name, FieldValueHelpers.GetXmlNamespaceFromView(view2), view2.MethodInstance);
		}

		// Token: 0x06020979 RID: 133497 RVA: 0x00B50710 File Offset: 0x00B4E910
		private static string GenerateSchema(IEnumerable<ITypeDescriptor> fieldTds, string rootName, string xmlNamespace, IMethodInstance methodInstance)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriter xmlWriter = FieldValueHelpers.CreateXmlWriter(stringBuilder);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("xs", "schema", "http://www.w3.org/2001/XMLSchema");
			xmlWriter.WriteAttributeString("elementFormDefault", "qualified");
			xmlWriter.WriteAttributeString("targetNamespace", xmlNamespace);
			xmlWriter.WriteStartElement("element", "http://www.w3.org/2001/XMLSchema");
			xmlWriter.WriteAttributeString("name", XmlConvert.EncodeLocalName(rootName));
			xmlWriter.WriteStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
			xmlWriter.WriteStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
			foreach (ITypeDescriptor typeDescriptor in fieldTds)
			{
				FieldValueHelpers.CreateSchemaElement(typeDescriptor, xmlWriter, methodInstance);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
			xmlWriter.Flush();
			xmlWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0602097A RID: 133498 RVA: 0x00B50810 File Offset: 0x00B4EA10
		private static void CreateElementAnnotations(ITypeDescriptor td, XmlWriter xw, IMethodInstance methodInstance)
		{
			ILocalizedNameDictionary localizedNames = td.GetLocalizedNames();
			bool flag = td.IsIdentifierSet || td.IsReadOnly || localizedNames.Count > 0 || (methodInstance != null && td.IsLeaf());
			if (flag)
			{
				xw.WriteStartElement("annotation", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("appinfo", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("source", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
				bool flag2 = false;
				if (td.IsReadOnly)
				{
					xw.WriteStartElement("bdc", "FieldInfo", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
					flag2 = true;
					xw.WriteAttributeString("ReadOnly", "true");
				}
				INamedPropertyDictionary properties = td.GetProperties();
				object obj;
				if (properties.TryGetValue("Size", out obj) && td.GetParameter().TypeReflector.GetDotNetType(td) == typeof(string) && obj is int)
				{
					if (!flag2)
					{
						xw.WriteStartElement("bdc", "FieldInfo", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
						flag2 = true;
					}
					xw.WriteAttributeString("Size", obj.ToString());
				}
				if (properties.TryGetValue("NullEquivalentValueInForms", out obj))
				{
					if (!flag2)
					{
						xw.WriteStartElement("bdc", "FieldInfo", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
						flag2 = true;
					}
					xw.WriteStartAttribute("NullEquivalentValue");
					Type type = obj.GetType();
					FieldValueHelpers.SerializeSimpleElement(obj, type, xw);
					xw.WriteEndAttribute();
				}
				if (flag2)
				{
					xw.WriteEndElement();
				}
				if (td.IsIdentifierSet)
				{
					if (td.IsAssociationSet)
					{
						xw.WriteStartElement("ForeignKeyInfo", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
					}
					else
					{
						xw.WriteStartElement("KeyInfo", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
					}
					IIdentifier identifier = td.GetIdentifier();
					IEntity entity = identifier.GetEntity();
					xw.WriteAttributeString("EntityNamespace", entity.Namespace);
					xw.WriteAttributeString("EntityName", entity.Name);
					xw.WriteStartAttribute("IdentifierIndex");
					xw.WriteValue((int)identifier.OrdinalNumber);
					xw.WriteEndAttribute();
					if (td.IsAssociationSet)
					{
						IAssociation association = td.GetAssociation();
						xw.WriteAttributeString("AssociationName", association.Name);
					}
					xw.WriteEndElement();
				}
				if (localizedNames.Count > 0)
				{
					xw.WriteStartElement("LocalizedNames", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
					foreach (int num in localizedNames.Keys)
					{
						xw.WriteStartElement("LocalizedName", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
						xw.WriteStartAttribute("LCID");
						xw.WriteValue(num);
						xw.WriteEndAttribute();
						xw.WriteString(localizedNames[num]);
						xw.WriteEndElement();
					}
					xw.WriteEndElement();
				}
				if (methodInstance != null && td.IsLeaf())
				{
					ITypeReflector typeReflector = td.GetParameter().TypeReflector;
					Type type2 = typeReflector.GetDotNetType(td);
					if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(Nullable<>))
					{
						type2 = type2.GetGenericArguments()[0];
					}
					if (FieldValueHelpers.simpleTypes.ContainsKey(type2) || type2.IsEnum)
					{
						object obj2 = typeReflector.Instantiate(td, methodInstance);
						xw.WriteStartElement("DefaultValue", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations");
						if (obj2 == null)
						{
							xw.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
						}
						else
						{
							try
							{
								FieldValueHelpers.SerializeSimpleElement(obj2, type2, xw);
							}
							catch (InvalidCastException)
							{
								throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_Serialization_InvalidCast"), new object[]
								{
									(obj2 == null) ? null : obj2.GetType(),
									type2,
									td.Id,
									td.Name
								}));
							}
						}
						xw.WriteEndElement();
					}
				}
				xw.WriteEndElement();
				xw.WriteEndElement();
			}
		}

		// Token: 0x0602097B RID: 133499 RVA: 0x00B50BF4 File Offset: 0x00B4EDF4
		private static void CreateSchemaElement(ITypeDescriptor td, XmlWriter xw, IMethodInstance methodInstance)
		{
			xw.WriteStartElement("element", "http://www.w3.org/2001/XMLSchema");
			xw.WriteAttributeString("name", XmlConvert.EncodeLocalName(td.Name));
			Type type = td.GetParameter().TypeReflector.GetDotNetType(td);
			bool flag = false;
			if (!td.IsRoot())
			{
				flag = td.GetParentTypeDescriptor().IsCollection;
			}
			string text = "0";
			INamedPropertyDictionary properties = td.GetProperties();
			object obj;
			if (properties.TryGetValue("RequiredInForms", out obj) && true.Equals(obj))
			{
				text = "1";
			}
			bool flag2 = !type.IsValueType;
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				flag2 = true;
				type = type.GetGenericArguments()[0];
			}
			xw.WriteAttributeString("minOccurs", text);
			xw.WriteAttributeString("maxOccurs", flag ? "unbounded" : "1");
			xw.WriteAttributeString("nillable", flag2 ? "true" : "false");
			if (td.IsLeaf())
			{
				string xmlTypeDescription = FieldValueHelpers.GetXmlTypeDescription(type);
				if (xmlTypeDescription.Length == 0)
				{
					FieldValueHelpers.CreateElementAnnotations(td, xw, methodInstance);
					FieldValueHelpers.AddExtendedTypeDescription(type, xw, td.GetProperties());
				}
				else
				{
					xw.WriteAttributeString("type", xmlTypeDescription);
					FieldValueHelpers.CreateElementAnnotations(td, xw, methodInstance);
				}
			}
			else
			{
				FieldValueHelpers.CreateElementAnnotations(td, xw, methodInstance);
				xw.WriteStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
				foreach (ITypeDescriptor typeDescriptor in td.GetChildTypeDescriptors())
				{
					FieldValueHelpers.CreateSchemaElement(typeDescriptor, xw, methodInstance);
				}
				xw.WriteEndElement();
				xw.WriteEndElement();
			}
			xw.WriteEndElement();
		}

		// Token: 0x0602097C RID: 133500 RVA: 0x00B50DC4 File Offset: 0x00B4EFC4
		private static string GetXmlTypeDescription(Type type)
		{
			string empty;
			if (!FieldValueHelpers.simpleTypes.TryGetValue(type, out empty))
			{
				empty = string.Empty;
			}
			return empty;
		}

		// Token: 0x0602097D RID: 133501 RVA: 0x00B50DE8 File Offset: 0x00B4EFE8
		private static void AddExtendedTypeDescription(Type type, XmlWriter xw, INamedPropertyDictionary properties)
		{
			if (type == typeof(Guid))
			{
				xw.WriteStartElement("simpleType", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("restriction", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("base", "xs:string");
				xw.WriteStartElement("pattern", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("value", "[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}");
				xw.WriteEndElement();
				xw.WriteEndElement();
				xw.WriteEndElement();
				return;
			}
			if (type == typeof(decimal))
			{
				xw.WriteStartElement("simpleType", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("restriction", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("base", "xs:decimal");
				object obj;
				if (properties.TryGetValue("Decimal Digits", out obj))
				{
					int? num = obj as int?;
					if (num != null)
					{
						xw.WriteStartElement("fractionDigits", "http://www.w3.org/2001/XMLSchema");
						xw.WriteAttributeString("value", XmlConvert.ToString(num.Value));
						xw.WriteEndElement();
					}
				}
				xw.WriteEndElement();
				xw.WriteEndElement();
				return;
			}
			if (!type.IsEnum)
			{
				xw.WriteStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("any", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("minOccurs", "0");
				xw.WriteAttributeString("maxOccurs", "1");
				xw.WriteAttributeString("processContents", "lax");
				xw.WriteEndElement();
				xw.WriteEndElement();
				xw.WriteEndElement();
				return;
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(FlagsAttribute), false);
			if (customAttributes.Length == 0)
			{
				xw.WriteStartElement("simpleType", "http://www.w3.org/2001/XMLSchema");
				xw.WriteStartElement("restriction", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("base", "xs:string");
				foreach (string text in Enum.GetNames(type))
				{
					xw.WriteStartElement("enumeration", "http://www.w3.org/2001/XMLSchema");
					xw.WriteAttributeString("value", text);
					xw.WriteEndElement();
				}
				xw.WriteEndElement();
				xw.WriteEndElement();
				return;
			}
			xw.WriteStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
			xw.WriteStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
			foreach (string text2 in Enum.GetNames(type))
			{
				xw.WriteStartElement("element", "http://www.w3.org/2001/XMLSchema");
				xw.WriteAttributeString("name", XmlConvert.EncodeLocalName(text2));
				xw.WriteAttributeString("type", "xs:boolean");
				xw.WriteEndElement();
			}
			xw.WriteEndElement();
			xw.WriteEndElement();
		}

		// Token: 0x0602097E RID: 133502 RVA: 0x00B510AC File Offset: 0x00B4F2AC
		private static XmlWriter CreateXmlWriter(StringBuilder sb)
		{
			return XmlWriter.Create(sb, new XmlWriterSettings
			{
				CheckCharacters = false,
				Indent = false,
				NewLineHandling = NewLineHandling.None,
				OmitXmlDeclaration = true
			});
		}

		// Token: 0x0602097F RID: 133503 RVA: 0x00B510E2 File Offset: 0x00B4F2E2
		public static string Serialize(ITypeDescriptor td, object dataSource)
		{
			return FieldValueHelpers.Serialize(td, dataSource, false);
		}

		// Token: 0x06020980 RID: 133504 RVA: 0x00B510EC File Offset: 0x00B4F2EC
		private static string Serialize(ITypeDescriptor td, object dataSource, bool ignoreInsignificants)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriter xmlWriter = FieldValueHelpers.CreateXmlWriter(stringBuilder);
			xmlWriter.WriteStartDocument();
			FieldValueHelpers.SerializeElement(td, td.GetParameter().TypeReflector, dataSource, xmlWriter, ignoreInsignificants, FieldValueHelpers.GetXmlNamespaceFromTypeDescriptor(td));
			xmlWriter.WriteEndDocument();
			xmlWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x06020981 RID: 133505 RVA: 0x00B51138 File Offset: 0x00B4F338
		public static string Serialize(IView view, object[] dataSources)
		{
			return FieldValueHelpers.Serialize(view, dataSources, false);
		}

		// Token: 0x06020982 RID: 133506 RVA: 0x00B51144 File Offset: 0x00B4F344
		public static string Serialize(IView view, object[] dataSources, bool ignoreSignificants)
		{
			View view2 = view as View;
			if (view2.IsOfParameters)
			{
				object[] array = new object[dataSources.Length];
				int num = 0;
				foreach (ITypeDescriptor typeDescriptor in view2.RootTypeDescriptors)
				{
					array[num] = RuleInterpretingTypeReflector.GetParameterRootValue(typeDescriptor, dataSources[num]);
					num++;
				}
				return FieldValueHelpers.Serialize(view2.RootTypeDescriptors, array, view, ignoreSignificants);
			}
			object obj = dataSources[0];
			IEnumerator<ITypeDescriptor> enumerator2 = view2.RootTypeDescriptors.GetEnumerator();
			enumerator2.MoveNext();
			ITypeDescriptor typeDescriptor2 = enumerator2.Current;
			ITypeDescriptorCollection childTypeDescriptors = typeDescriptor2.GetChildTypeDescriptors();
			object[] array2 = new object[childTypeDescriptors.Count];
			ITypeReflector typeReflector = typeDescriptor2.GetParameter().TypeReflector;
			int num2 = 0;
			foreach (ITypeDescriptor typeDescriptor3 in childTypeDescriptors)
			{
				array2[num2++] = typeReflector.Get(typeDescriptor3, typeDescriptor2, obj);
			}
			return FieldValueHelpers.Serialize(childTypeDescriptors, array2, view, ignoreSignificants);
		}

		// Token: 0x06020983 RID: 133507 RVA: 0x00B5126C File Offset: 0x00B4F46C
		internal static string Serialize(IEnumerable<ITypeDescriptor> tds, object[] dataSources, IView view)
		{
			return FieldValueHelpers.Serialize(tds, dataSources, view, false);
		}

		// Token: 0x06020984 RID: 133508 RVA: 0x00B51278 File Offset: 0x00B4F478
		private static string Serialize(IEnumerable<ITypeDescriptor> tds, object[] dataSources, IView view, bool ignoreInsignificants)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			string xmlNamespaceFromView = FieldValueHelpers.GetXmlNamespaceFromView(view);
			string name = view.Name;
			XmlWriter xmlWriter = FieldValueHelpers.CreateXmlWriter(stringBuilder);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement(XmlConvert.EncodeLocalName(name), xmlNamespaceFromView);
			foreach (ITypeDescriptor typeDescriptor in tds)
			{
				ITypeReflector typeReflector = typeDescriptor.GetParameter().TypeReflector;
				object obj = dataSources[num];
				FieldValueHelpers.SerializeElement(typeDescriptor, typeReflector, obj, xmlWriter, ignoreInsignificants, xmlNamespaceFromView);
				num++;
			}
			if (xmlWriter != null)
			{
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndDocument();
				xmlWriter.Close();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06020985 RID: 133509 RVA: 0x00B51338 File Offset: 0x00B4F538
		private static void SerializeElement(ITypeDescriptor td, ITypeReflector tr, object dataSource, XmlWriter xw, bool ignoreInsignificants, string ns)
		{
			if (ignoreInsignificants && (short)(td.Flags & TypeDescriptorFlags.Significant) == 0)
			{
				return;
			}
			xw.WriteStartElement(XmlConvert.EncodeLocalName(td.Name), ns);
			if (dataSource != null)
			{
				Type type = tr.GetDotNetType(td);
				if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					type = type.GetGenericArguments()[0];
				}
				if (td.IsLeaf())
				{
					if (!FieldValueHelpers.simpleTypes.ContainsKey(type))
					{
						if (!type.IsEnum)
						{
							goto IL_00DC;
						}
					}
					try
					{
						FieldValueHelpers.SerializeSimpleElement(dataSource, type, xw);
						goto IL_01B7;
					}
					catch (InvalidCastException)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FieldValueDictionary_Serialization_InvalidCast"), new object[]
						{
							(dataSource == null) ? null : dataSource.GetType(),
							type,
							td.Id,
							td.Name
						}));
					}
				}
				IL_00DC:
				if (td.IsLeaf())
				{
					XmlSerializer xmlSerializer = new XmlSerializer(type);
					xmlSerializer.Serialize(xw, dataSource);
					goto IL_01B7;
				}
				if (td.IsCollection)
				{
					IEnumerator<ITypeDescriptor> enumerator = td.GetChildTypeDescriptors().GetEnumerator();
					if (enumerator.MoveNext())
					{
						int collectionSize = tr.GetCollectionSize(td, dataSource);
						ITypeDescriptor typeDescriptor = enumerator.Current;
						for (int i = 0; i < collectionSize; i++)
						{
							object obj = tr.Get(typeDescriptor, td, dataSource, i);
							FieldValueHelpers.SerializeElement(typeDescriptor, tr, obj, xw, ignoreInsignificants, ns);
						}
						goto IL_01B7;
					}
					goto IL_01B7;
				}
				else
				{
					using (IEnumerator<ITypeDescriptor> enumerator2 = td.GetChildTypeDescriptors().GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							ITypeDescriptor typeDescriptor2 = enumerator2.Current;
							FieldValueHelpers.SerializeElement(typeDescriptor2, tr, tr.Get(typeDescriptor2, td, dataSource), xw, ignoreInsignificants, ns);
						}
						goto IL_01B7;
					}
				}
			}
			xw.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			IL_01B7:
			xw.WriteEndElement();
		}

		// Token: 0x06020986 RID: 133510 RVA: 0x00B51520 File Offset: 0x00B4F720
		private static void SerializeSimpleElement(object element, Type type, XmlWriter xw)
		{
			if (type == typeof(bool))
			{
				xw.WriteValue((bool)element);
				return;
			}
			if (type == typeof(byte))
			{
				xw.WriteValue((int)((byte)element));
				return;
			}
			if (type == typeof(char))
			{
				xw.WriteValue((int)((char)element));
				return;
			}
			if (type == typeof(DateTime))
			{
				xw.WriteValue((DateTime)element);
				return;
			}
			if (type == typeof(decimal))
			{
				xw.WriteValue((decimal)element);
				return;
			}
			if (type == typeof(double))
			{
				xw.WriteValue((double)element);
				return;
			}
			if (type == typeof(Guid))
			{
				xw.WriteString(XmlConvert.ToString((Guid)element));
				return;
			}
			if (type == typeof(short))
			{
				xw.WriteValue((int)((short)element));
				return;
			}
			if (type == typeof(int))
			{
				xw.WriteValue((int)element);
				return;
			}
			if (type == typeof(long))
			{
				xw.WriteValue((long)element);
				return;
			}
			if (type == typeof(sbyte))
			{
				xw.WriteValue((int)((sbyte)element));
				return;
			}
			if (type == typeof(float))
			{
				xw.WriteValue((float)element);
				return;
			}
			if (type == typeof(string))
			{
				xw.WriteString((string)element);
				return;
			}
			if (type == typeof(ushort))
			{
				xw.WriteValue((int)((ushort)element));
				return;
			}
			if (type == typeof(uint))
			{
				xw.WriteValue((long)((ulong)((uint)element)));
				return;
			}
			if (type == typeof(ulong))
			{
				xw.WriteValue(XmlConvert.ToString((ulong)element));
				return;
			}
			if (type == typeof(TimeSpan))
			{
				xw.WriteValue(XmlConvert.ToString((TimeSpan)element));
				return;
			}
			if (type == typeof(byte[]))
			{
				xw.WriteValue(Convert.ToBase64String((byte[])element));
				return;
			}
			if (type == typeof(Uri))
			{
				xw.WriteValue(((Uri)element).ToString());
				return;
			}
			if (type.IsEnum)
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(FlagsAttribute), false);
				if (customAttributes.Length == 0)
				{
					string name = Enum.GetName(type, element);
					if (string.IsNullOrEmpty(name))
					{
						throw new InvalidCastException();
					}
					xw.WriteString(name);
					return;
				}
				else
				{
					long num;
					if (Enum.GetUnderlyingType(type) == typeof(ulong))
					{
						num = (long)Convert.ToUInt64(element, CultureInfo.InvariantCulture);
					}
					else
					{
						num = Convert.ToInt64(element, CultureInfo.InvariantCulture);
					}
					using (IEnumerator enumerator = Enum.GetValues(type).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							xw.WriteStartElement(XmlConvert.EncodeLocalName(Enum.GetName(type, obj)));
							long num2;
							if (Enum.GetUnderlyingType(type) == typeof(ulong))
							{
								num2 = (long)Convert.ToUInt64(obj, CultureInfo.InvariantCulture);
							}
							else
							{
								num2 = Convert.ToInt64(obj, CultureInfo.InvariantCulture);
							}
							xw.WriteValue((num2 & num) == num2);
							xw.WriteEndElement();
						}
						return;
					}
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06020987 RID: 133511 RVA: 0x00B518AC File Offset: 0x00B4FAAC
		private static XmlReader CreateXmlReader(StringReader sr)
		{
			return XmlReader.Create(sr, new XmlReaderSettings
			{
				IgnoreComments = true,
				IgnoreProcessingInstructions = true,
				CheckCharacters = false,
				DtdProcessing = DtdProcessing.Prohibit,
				ValidationType = ValidationType.None,
				ValidationFlags = XmlSchemaValidationFlags.None
			});
		}

		// Token: 0x06020988 RID: 133512 RVA: 0x00B518F0 File Offset: 0x00B4FAF0
		public static object Deserialize(ITypeDescriptor td, string xml, object dataSource)
		{
			object obj;
			using (StringReader stringReader = new StringReader(xml))
			{
				XmlReader xmlReader = FieldValueHelpers.CreateXmlReader(stringReader);
				string xmlNamespaceFromTypeDescriptor = FieldValueHelpers.GetXmlNamespaceFromTypeDescriptor(td);
				xmlReader.ReadToFollowing(XmlConvert.EncodeLocalName(td.Name), xmlNamespaceFromTypeDescriptor);
				obj = FieldValueHelpers.DeserializeElement(td, td.GetParameter().TypeReflector, xmlReader, dataSource, xmlNamespaceFromTypeDescriptor);
			}
			return obj;
		}

		// Token: 0x06020989 RID: 133513 RVA: 0x00B51958 File Offset: 0x00B4FB58
		public static object[] Deserialize(IView view, string xml, object[] dataSources)
		{
			View view2 = view as View;
			if (view2.IsOfParameters)
			{
				object[] array = FieldValueHelpers.Deserialize(view2.RootTypeDescriptors, xml, dataSources, view);
				object[] array2 = new object[array.Length];
				int num = 0;
				foreach (ITypeDescriptor typeDescriptor in view2.RootTypeDescriptors)
				{
					array2[num] = RuleInterpretingTypeReflector.SetParameterRootValue(typeDescriptor, array[num]);
					num++;
				}
				return array2;
			}
			object obj = dataSources[0];
			IEnumerator<ITypeDescriptor> enumerator2 = view2.RootTypeDescriptors.GetEnumerator();
			enumerator2.MoveNext();
			ITypeDescriptor typeDescriptor2 = enumerator2.Current;
			ITypeDescriptorCollection childTypeDescriptors = typeDescriptor2.GetChildTypeDescriptors();
			object[] array3 = new object[childTypeDescriptors.Count];
			ITypeReflector typeReflector = typeDescriptor2.GetParameter().TypeReflector;
			int num2 = 0;
			foreach (ITypeDescriptor typeDescriptor3 in childTypeDescriptors)
			{
				array3[num2++] = typeReflector.Get(typeDescriptor3, typeDescriptor2, obj);
			}
			array3 = FieldValueHelpers.Deserialize(childTypeDescriptors, xml, array3, view);
			obj = typeReflector.Instantiate(typeDescriptor2);
			num2 = 0;
			foreach (ITypeDescriptor typeDescriptor4 in childTypeDescriptors)
			{
				typeReflector.Set(typeDescriptor4, typeDescriptor2, ref obj, array3[num2++]);
			}
			return new object[] { obj };
		}

		// Token: 0x0602098A RID: 133514 RVA: 0x00B51AF4 File Offset: 0x00B4FCF4
		internal static object[] Deserialize(IEnumerable<ITypeDescriptor> tds, string xml, object[] dataSources, IView view)
		{
			string name = view.Name;
			XmlReader xmlReader = null;
			StringReader stringReader = null;
			object[] array = new object[dataSources.Length];
			int num = 0;
			string xmlNamespaceFromView = FieldValueHelpers.GetXmlNamespaceFromView(view);
			try
			{
				stringReader = new StringReader(xml);
				xmlReader = FieldValueHelpers.CreateXmlReader(stringReader);
				xmlReader.ReadToFollowing(XmlConvert.EncodeLocalName(name), xmlNamespaceFromView);
				xmlReader.ReadStartElement();
				foreach (ITypeDescriptor typeDescriptor in tds)
				{
					array[num] = FieldValueHelpers.DeserializeElement(typeDescriptor, typeDescriptor.GetParameter().TypeReflector, xmlReader, dataSources[num], xmlNamespaceFromView);
					num++;
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					if (xmlReader.NodeType == XmlNodeType.EndElement)
					{
						xmlReader.ReadEndElement();
					}
					xmlReader.Close();
				}
				if (stringReader != null)
				{
					stringReader.Dispose();
				}
			}
			return array;
		}

		// Token: 0x0602098B RID: 133515 RVA: 0x00B51BD4 File Offset: 0x00B4FDD4
		private static bool SeekElement(XmlReader xr, string localName, string ns)
		{
			while (xr.NodeType != XmlNodeType.Element && xr.NodeType != XmlNodeType.EndElement && xr.Read())
			{
			}
			return xr.IsStartElement(localName, ns);
		}

		// Token: 0x0602098C RID: 133516 RVA: 0x00B51BFC File Offset: 0x00B4FDFC
		private static object DeserializeElement(ITypeDescriptor td, ITypeReflector tr, XmlReader xr, object dataSource, string ns)
		{
			object obj = null;
			string text = XmlConvert.EncodeLocalName(td.Name);
			if (FieldValueHelpers.SeekElement(xr, text, ns))
			{
				bool flag = true;
				if (xr.HasAttributes)
				{
					string attribute = xr.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
					if (attribute != null)
					{
						flag = !XmlConvert.ToBoolean(attribute);
					}
				}
				bool isEmptyElement = xr.IsEmptyElement;
				xr.ReadStartElement();
				if (flag)
				{
					Type type = tr.GetDotNetType(td);
					if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
					{
						type = type.GetGenericArguments()[0];
					}
					if (FieldValueHelpers.simpleTypes.ContainsKey(type) || type.IsEnum)
					{
						obj = FieldValueHelpers.DeserializeSimpleElement(type, xr, ns);
					}
					else if (td.IsLeaf())
					{
						if (!FieldValueHelpers.allowedTypes.Contains(type))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type {0} is not allowed", new object[] { type.Name }));
						}
						XmlSerializer xmlSerializer = new XmlSerializer(type);
						obj = xmlSerializer.Deserialize(xr);
						while (xr.NodeType != XmlNodeType.EndElement || xr.Name != text || xr.NamespaceURI != ns)
						{
							if (!xr.Read())
							{
								break;
							}
						}
					}
					else if (td.IsCollection)
					{
						IEnumerator<ITypeDescriptor> enumerator = td.GetChildTypeDescriptors().GetEnumerator();
						if (enumerator.MoveNext())
						{
							IList list = new ArrayList();
							ITypeDescriptor typeDescriptor = enumerator.Current;
							string text2 = XmlConvert.EncodeLocalName(typeDescriptor.Name);
							while (FieldValueHelpers.SeekElement(xr, text2, ns))
							{
								object obj2 = FieldValueHelpers.DeserializeElement(typeDescriptor, tr, xr, null, ns);
								list.Add(obj2);
							}
							obj = tr.Instantiate(td, list.Count);
							for (int i = 0; i < list.Count; i++)
							{
								tr.Set(typeDescriptor, td, ref obj, list[i], i);
							}
						}
					}
					else
					{
						obj = tr.Instantiate(td);
						foreach (ITypeDescriptor typeDescriptor2 in td.GetChildTypeDescriptors())
						{
							object obj3 = FieldValueHelpers.DeserializeElement(typeDescriptor2, tr, xr, obj, ns);
							tr.Set(typeDescriptor2, td, ref obj, obj3);
						}
					}
				}
				if (!isEmptyElement)
				{
					FieldValueHelpers.SeekElement(xr, text, ns);
					xr.ReadEndElement();
				}
			}
			return obj;
		}

		// Token: 0x0602098D RID: 133517 RVA: 0x00B51E68 File Offset: 0x00B50068
		private static object DeserializeSimpleElement(Type type, XmlReader xr, string ns)
		{
			checked
			{
				object obj;
				if (type == typeof(bool))
				{
					obj = xr.ReadContentAsBoolean();
				}
				else if (type == typeof(byte))
				{
					obj = (byte)xr.ReadContentAsInt();
				}
				else if (type == typeof(char))
				{
					obj = XmlConvert.ToChar(xr.ReadContentAsString());
				}
				else if (type == typeof(DateTime))
				{
					obj = xr.ReadContentAsDateTime();
				}
				else if (type == typeof(decimal))
				{
					obj = xr.ReadContentAsDecimal();
				}
				else if (type == typeof(double))
				{
					obj = xr.ReadContentAsDouble();
				}
				else if (type == typeof(Guid))
				{
					obj = XmlConvert.ToGuid(xr.ReadContentAsString());
				}
				else if (type == typeof(short))
				{
					obj = (short)xr.ReadContentAsInt();
				}
				else if (type == typeof(int))
				{
					obj = xr.ReadContentAsInt();
				}
				else if (type == typeof(long))
				{
					obj = xr.ReadContentAsLong();
				}
				else if (type == typeof(sbyte))
				{
					obj = (sbyte)xr.ReadContentAsInt();
				}
				else if (type == typeof(float))
				{
					obj = xr.ReadContentAsFloat();
				}
				else if (type == typeof(string))
				{
					obj = xr.ReadContentAsString();
				}
				else if (type == typeof(ushort))
				{
					obj = (ushort)xr.ReadContentAsInt();
				}
				else if (type == typeof(uint))
				{
					obj = (uint)xr.ReadContentAsLong();
				}
				else if (type == typeof(ulong))
				{
					obj = XmlConvert.ToUInt64(xr.ReadContentAsString());
				}
				else if (type == typeof(TimeSpan))
				{
					obj = XmlConvert.ToTimeSpan(xr.ReadContentAsString());
				}
				else if (type == typeof(byte[]))
				{
					obj = Convert.FromBase64String(xr.ReadContentAsString());
				}
				else if (type == typeof(Uri))
				{
					obj = new Uri(xr.ReadContentAsString());
				}
				else
				{
					if (!type.IsEnum)
					{
						throw new InvalidOperationException();
					}
					object[] customAttributes = type.GetCustomAttributes(typeof(FlagsAttribute), false);
					if (customAttributes.Length == 0)
					{
						obj = Enum.Parse(type, xr.ReadContentAsString(), false);
					}
					else
					{
						long num = 0L;
						foreach (object obj2 in Enum.GetValues(type))
						{
							if (FieldValueHelpers.SeekElement(xr, XmlConvert.EncodeLocalName(Enum.GetName(type, obj2)), ns))
							{
								xr.ReadStartElement();
								if (xr.ReadContentAsBoolean())
								{
									long num2;
									if (Enum.GetUnderlyingType(type) == typeof(ulong))
									{
										num2 = (long)Convert.ToUInt64(obj2, CultureInfo.InvariantCulture);
									}
									else
									{
										num2 = Convert.ToInt64(obj2, CultureInfo.InvariantCulture);
									}
									num |= num2;
								}
								xr.ReadEndElement();
							}
						}
						if (Enum.GetUnderlyingType(type) == typeof(ulong))
						{
							obj = Enum.ToObject(type, (ulong)num);
						}
						else
						{
							obj = Enum.ToObject(type, num);
						}
					}
				}
				return obj;
			}
		}

		// Token: 0x0602098E RID: 133518 RVA: 0x00B52238 File Offset: 0x00B50438
		public static byte[] CalculateHashCode(ITypeDescriptor td, object dataSource)
		{
			return FieldValueHelpers.GetHashAlgorithm().ComputeHash(Encoding.Unicode.GetBytes(FieldValueHelpers.Serialize(td, dataSource, true)));
		}

		// Token: 0x0602098F RID: 133519 RVA: 0x00B52256 File Offset: 0x00B50456
		public static byte[] CalculateHashCode(IView view, object[] dataSources)
		{
			return FieldValueHelpers.GetHashAlgorithm().ComputeHash(Encoding.Unicode.GetBytes(FieldValueHelpers.Serialize(view, dataSources, true)));
		}

		// Token: 0x06020990 RID: 133520 RVA: 0x00B52274 File Offset: 0x00B50474
		internal static byte[] CalculateHashCode(IEnumerable<ITypeDescriptor> tds, object[] dataSources, IView view)
		{
			return FieldValueHelpers.GetHashAlgorithm().ComputeHash(Encoding.Unicode.GetBytes(FieldValueHelpers.Serialize(tds, dataSources, view, true)));
		}

		// Token: 0x06020991 RID: 133521 RVA: 0x00B52293 File Offset: 0x00B50493
		internal static HashAlgorithm GetHashAlgorithm()
		{
			if (FieldValueHelpers.hashAlgorithm == null)
			{
				FieldValueHelpers.hashAlgorithm = SHA512.Create();
			}
			return FieldValueHelpers.hashAlgorithm;
		}

		// Token: 0x0401A9CE RID: 109006
		private const string XmlSchemaNamespace = "http://www.w3.org/2001/XMLSchema";

		// Token: 0x0401A9CF RID: 109007
		private const string BdcAnnotationNamespace = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Annotations";

		// Token: 0x0401A9D0 RID: 109008
		private static HashSet<Type> allowedTypes = new HashSet<Type> { typeof(CommandType) };

		// Token: 0x0401A9D1 RID: 109009
		[ThreadStatic]
		private static HashAlgorithm hashAlgorithm;

		// Token: 0x0401A9D2 RID: 109010
		private static IDictionary<Type, string> simpleTypes = new Dictionary<Type, string>
		{
			{
				typeof(string),
				"xs:string"
			},
			{
				typeof(sbyte),
				"xs:byte"
			},
			{
				typeof(short),
				"xs:short"
			},
			{
				typeof(int),
				"xs:int"
			},
			{
				typeof(long),
				"xs:long"
			},
			{
				typeof(byte),
				"xs:unsignedByte"
			},
			{
				typeof(ushort),
				"xs:unsignedShort"
			},
			{
				typeof(uint),
				"xs:unsignedInt"
			},
			{
				typeof(ulong),
				"xs:unsignedLong"
			},
			{
				typeof(decimal),
				""
			},
			{
				typeof(bool),
				"xs:boolean"
			},
			{
				typeof(double),
				"xs:double"
			},
			{
				typeof(float),
				"xs:float"
			},
			{
				typeof(DateTime),
				"xs:dateTime"
			},
			{
				typeof(TimeSpan),
				"xs:duration"
			},
			{
				typeof(Guid),
				""
			},
			{
				typeof(byte[]),
				"xs:base64Binary"
			},
			{
				typeof(Uri),
				"xs:anyURI"
			}
		};

		// Token: 0x0401A9D3 RID: 109011
		private static IDictionary<Type, List<Type>> dataTypeConversionMap = new Dictionary<Type, List<Type>>
		{
			{
				typeof(int),
				new List<Type>
				{
					typeof(short),
					typeof(long),
					typeof(byte),
					typeof(sbyte),
					typeof(ushort),
					typeof(uint),
					typeof(ulong),
					typeof(decimal),
					typeof(double),
					typeof(float)
				}
			},
			{
				typeof(double),
				new List<Type>
				{
					typeof(decimal),
					typeof(float)
				}
			},
			{
				typeof(string),
				new List<Type>
				{
					typeof(Guid),
					typeof(TimeSpan)
				}
			}
		};

		// Token: 0x02003707 RID: 14087
		internal struct DotNotationAction
		{
			// Token: 0x1700A61A RID: 42522
			// (get) Token: 0x06020993 RID: 133523 RVA: 0x00B52595 File Offset: 0x00B50795
			// (set) Token: 0x06020994 RID: 133524 RVA: 0x00B5259D File Offset: 0x00B5079D
			public string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					this.name = value;
				}
			}

			// Token: 0x1700A61B RID: 42523
			// (get) Token: 0x06020995 RID: 133525 RVA: 0x00B525A6 File Offset: 0x00B507A6
			// (set) Token: 0x06020996 RID: 133526 RVA: 0x00B525AE File Offset: 0x00B507AE
			public bool IsIndexer
			{
				get
				{
					return this.isIndexer;
				}
				set
				{
					this.isIndexer = value;
				}
			}

			// Token: 0x1700A61C RID: 42524
			// (get) Token: 0x06020997 RID: 133527 RVA: 0x00B525B7 File Offset: 0x00B507B7
			// (set) Token: 0x06020998 RID: 133528 RVA: 0x00B525BF File Offset: 0x00B507BF
			public ITypeDescriptor TypeDescriptor
			{
				get
				{
					return this.typeDescriptor;
				}
				set
				{
					this.typeDescriptor = value;
				}
			}

			// Token: 0x06020999 RID: 133529 RVA: 0x00B525C8 File Offset: 0x00B507C8
			public override string ToString()
			{
				if (this.IsIndexer)
				{
					return "Index: " + this.Name;
				}
				return "Field: " + this.Name;
			}

			// Token: 0x0401A9D4 RID: 109012
			private string name;

			// Token: 0x0401A9D5 RID: 109013
			private bool isIndexer;

			// Token: 0x0401A9D6 RID: 109014
			private ITypeDescriptor typeDescriptor;
		}
	}
}
