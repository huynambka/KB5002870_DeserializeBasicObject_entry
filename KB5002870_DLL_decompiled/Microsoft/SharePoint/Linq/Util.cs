using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Linq.Rules;

namespace Microsoft.SharePoint.Linq;

internal static class Util
{
	public struct Pair<T, S>
	{
		private T first;

		private S second;

		public T First
		{
			get
			{
				return first;
			}
			private set
			{
				first = value;
			}
		}

		public S Second
		{
			get
			{
				return second;
			}
			private set
			{
				second = value;
			}
		}

		public Pair(T first, S second)
		{
			this.first = first;
			this.second = second;
		}
	}

	public class EnumerableSplitter<T> : IDisposable
	{
		private IEnumerator<T> en;

		private bool currentReturned;

		private bool atEnd;

		public void Dispose()
		{
			if (en != null)
			{
				en.Dispose();
				en = null;
			}
			GC.SuppressFinalize(this);
		}

		public EnumerableSplitter(IEnumerator<T> en)
		{
			this.en = en;
			currentReturned = true;
			atEnd = false;
		}

		public bool HasMore()
		{
			if (atEnd)
			{
				return false;
			}
			if (currentReturned)
			{
				if (!en.MoveNext())
				{
					atEnd = true;
					return false;
				}
				currentReturned = false;
			}
			return true;
		}

		public T Peek()
		{
			return en.Current;
		}

		public void Skip()
		{
			currentReturned = true;
		}

		public IEnumerable<T> ReadList(Func<T, bool> pred)
		{
			while (HasMore() && pred(Peek()))
			{
				yield return Peek();
				Skip();
			}
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct MemberInfoEqualityComparer : IEqualityComparer<MemberInfo>
	{
		public static readonly MemberInfoEqualityComparer Comparer = default(MemberInfoEqualityComparer);

		public bool Equals(MemberInfo x, MemberInfo y)
		{
			if (x.Equals(y))
			{
				return true;
			}
			if (x.Name.Equals(y.Name, StringComparison.Ordinal) && x.MemberType == y.MemberType)
			{
				return GetDeclaringType(x) == GetDeclaringType(y);
			}
			return false;
		}

		public int GetHashCode(MemberInfo obj)
		{
			return obj.Name.GetHashCode() ^ obj.MemberType.GetHashCode() ^ GetDeclaringType(obj).GetHashCode();
		}

		private static Type GetDeclaringType(MemberInfo x)
		{
			switch (x.MemberType)
			{
			case MemberTypes.Property:
			{
				MethodInfo methodInfo = ((PropertyInfo)x).GetAccessors().FirstOrDefault();
				if (null != methodInfo && methodInfo.IsVirtual)
				{
					return methodInfo.GetBaseDefinition().DeclaringType;
				}
				return x.DeclaringType;
			}
			case MemberTypes.Method:
			{
				MethodInfo methodInfo = x as MethodInfo;
				if (null != methodInfo && methodInfo.IsVirtual)
				{
					return methodInfo.GetBaseDefinition().DeclaringType;
				}
				return x.DeclaringType;
			}
			default:
				return x.DeclaringType;
			}
		}
	}

	internal class WDictionary<TKey, TValue> : Dictionary<TKey, TValue>
	{
		public WDictionary()
		{
		}

		public WDictionary(IDictionary<TKey, TValue> d)
			: base(d)
		{
		}

		public WDictionary(IEqualityComparer<TKey> c)
			: base(c)
		{
		}

		public WDictionary(int c)
			: base(c)
		{
		}

		public WDictionary(IDictionary<TKey, TValue> d, IEqualityComparer<TKey> c)
			: base(d, c)
		{
		}

		public WDictionary(int ca, IEqualityComparer<TKey> co)
			: base(ca, co)
		{
		}

		public WDictionary(IEnumerable<KeyValuePair<TKey, TValue>> items)
		{
			foreach (KeyValuePair<TKey, TValue> item in items)
			{
				Add(item.Key, item.Value);
			}
		}
	}

	internal class WList<T> : List<T>
	{
		public WList()
		{
		}

		public WList(IEnumerable<T> collection)
			: base(collection)
		{
		}

		public WList(int capacity)
			: base(capacity)
		{
		}
	}

	internal struct WKeyValuePair<TKey, TValue> : IEquatable<WKeyValuePair<TKey, TValue>>, IComparable<WKeyValuePair<TKey, TValue>>
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct WKeyValuePairComparer : IEqualityComparer<WKeyValuePair<TKey, TValue>>, IComparer<WKeyValuePair<TKey, TValue>>
		{
			private static readonly IEqualityComparer<TKey> KeyEqualityComparer = EqualityComparer<TKey>.Default;

			private static readonly IEqualityComparer<TValue> ValueEqualityComparer = EqualityComparer<TValue>.Default;

			private static readonly IComparer<TKey> KeyComparer = Comparer<TKey>.Default;

			private static readonly IComparer<TValue> ValueComparer = Comparer<TValue>.Default;

			public bool Equals(WKeyValuePair<TKey, TValue> x, WKeyValuePair<TKey, TValue> y)
			{
				if (KeyEqualityComparer.Equals(x.Key, y.Key))
				{
					return ValueEqualityComparer.Equals(x.Value, y.Value);
				}
				return false;
			}

			public int GetHashCode(WKeyValuePair<TKey, TValue> x)
			{
				return KeyEqualityComparer.GetHashCode(x.Key) ^ ValueEqualityComparer.GetHashCode(x.Value);
			}

			public int Compare(WKeyValuePair<TKey, TValue> x, WKeyValuePair<TKey, TValue> y)
			{
				int num = KeyComparer.Compare(x.Key, y.Key);
				if (num == 0)
				{
					num = ValueComparer.Compare(x.Value, y.Value);
				}
				return num;
			}
		}

		private TKey key;

		private TValue value;

		private static readonly WKeyValuePairComparer Comparer = default(WKeyValuePairComparer);

		public TKey Key => key;

		public TValue Value => value;

		public WKeyValuePair(TKey key, TValue value)
		{
			this.key = key;
			this.value = value;
		}

		public bool Equals(WKeyValuePair<TKey, TValue> other)
		{
			return Comparer.Equals(this, other);
		}

		public int CompareTo(WKeyValuePair<TKey, TValue> other)
		{
			return Comparer.Compare(this, other);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is WKeyValuePair<TKey, TValue>))
			{
				return false;
			}
			return Comparer.Equals(this, (WKeyValuePair<TKey, TValue>)obj);
		}

		public static bool operator ==(WKeyValuePair<TKey, TValue> x, WKeyValuePair<TKey, TValue> y)
		{
			return Comparer.Equals(x, y);
		}

		public static bool operator !=(WKeyValuePair<TKey, TValue> x, WKeyValuePair<TKey, TValue> y)
		{
			return !Comparer.Equals(x, y);
		}

		public override int GetHashCode()
		{
			return Comparer.GetHashCode(this);
		}

		public static implicit operator KeyValuePair<TKey, TValue>(WKeyValuePair<TKey, TValue> x)
		{
			return new KeyValuePair<TKey, TValue>(x.Key, x.Value);
		}

		public static implicit operator WKeyValuePair<TKey, TValue>(KeyValuePair<TKey, TValue> x)
		{
			return new WKeyValuePair<TKey, TValue>(x.Key, x.Value);
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			object obj = key;
			if (obj != null)
			{
				stringBuilder.Append(obj.ToString());
			}
			stringBuilder.Append(", ");
			object obj2 = value;
			if (obj2 != null)
			{
				stringBuilder.Append(obj2.ToString());
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}
	}

	public static readonly MethodInfo M_Single = OpUtil.GetMethodOperator(() => Single(0));

	public static readonly MethodInfo M_SelectWiden = OpUtil.GetMethodOperator(() => ((IEnumerable<int>)null).SelectWiden<int, int>());

	public static Expression AndOr(ExpressionType op, Expression left, Expression right)
	{
		if (left == null)
		{
			return right;
		}
		if (right == null)
		{
			return left;
		}
		return Expression.MakeBinary(op, left, right);
	}

	public static IEnumerable<T> Single<T>(T t)
	{
		yield return t;
	}

	public static IEnumerable<T> SelectWiden<S, T>(this IEnumerable<S> en) where S : T
	{
		return en.Select((S s) => (T)(object)s);
	}

	public static IEnumerable<Pair<T, S>> Splice<T, S>(this IEnumerable<T> t, IEnumerable<S> s)
	{
		using IEnumerator<T> ent = t.GetEnumerator();
		using IEnumerator<S> ens = s.GetEnumerator();
		bool moret = ent.MoveNext();
		bool mores = ens.MoveNext();
		while (moret || mores)
		{
			yield return new Pair<T, S>(moret ? ent.Current : default(T), mores ? ens.Current : default(S));
			moret = moret && ent.MoveNext();
			mores = mores && ens.MoveNext();
		}
	}

	public static bool IsISequence(Type sequenceInterface, Type source, out Type element)
	{
		Type type = source.GetInterface(sequenceInterface.Name, ignoreCase: false);
		if (null == type && source.IsGenericType && source.GetGenericTypeDefinition() == sequenceInterface)
		{
			type = source;
		}
		if (null == type)
		{
			element = null;
			return false;
		}
		element = type.GetGenericArguments()[0];
		if (element.IsGenericParameter)
		{
			return false;
		}
		return true;
	}

	public static bool IsIEnumerable(Type source)
	{
		Type element;
		return IsIEnumerable(source, out element);
	}

	public static bool IsIEnumerable(Type source, out Type element)
	{
		return IsISequence(typeof(IEnumerable<>), source, out element);
	}

	public static bool IsIQueryable(Type source)
	{
		Type element;
		return IsIQueryable(source, out element);
	}

	public static bool IsIQueryable(Type source, out Type element)
	{
		return IsISequence(typeof(IQueryable<>), source, out element);
	}

	public static Type GetEnumerableElementType(Type source)
	{
		if (IsIEnumerable(source, out var element))
		{
			return element;
		}
		return null;
	}

	public static bool IsFunc(Type source)
	{
		if (!source.IsGenericType || !source.Name.StartsWith("Func`", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		source = source.GetGenericTypeDefinition();
		if (source == typeof(Func<>))
		{
			return true;
		}
		if (source == typeof(Func<, >))
		{
			return true;
		}
		if (source == typeof(Func<, , >))
		{
			return true;
		}
		if (source == typeof(Func<, , , >))
		{
			return true;
		}
		if (source == typeof(Func<, , , , >))
		{
			return true;
		}
		return false;
	}

	public static bool IsNullable(Type source)
	{
		if (source.IsGenericType)
		{
			return source.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static bool IsExpression(Type source)
	{
		if (source.IsGenericType)
		{
			return source.GetGenericTypeDefinition() == typeof(Expression<>);
		}
		return false;
	}

	public static bool IsNullExpression(Expression e)
	{
		while (ExpressionType.Convert == e.NodeType || ExpressionType.ConvertChecked == e.NodeType)
		{
			UnaryExpression unaryExpression = e as UnaryExpression;
			e = unaryExpression.Operand;
		}
		if (e is ConstantExpression constantExpression)
		{
			return null == constantExpression.Value;
		}
		return false;
	}

	public static bool IsConstantExpression(Expression e, object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (e is ConstantExpression constantExpression)
		{
			return value.Equals(constantExpression.Value);
		}
		return false;
	}

	internal static Expression Invoke(LambdaExpression lambda, params Expression[] arguments)
	{
		return SearchAndReplaceProcessor.Process(lambda.Body, from p in lambda.Parameters.Splice(arguments)
			select new KeyValuePair<Expression, Expression>(p.First, p.Second));
	}

	public static bool TryGetDataBindingFromExpression(Expression e, ParameterExpression selectorParam, out PropertyMap pm, out DataContext dc, out object entity, out JoinPath joinPath)
	{
		pm = null;
		dc = null;
		entity = null;
		joinPath = null;
		if (e is UnaryExpression unaryExpression && (ExpressionType.Convert == unaryExpression.NodeType || ExpressionType.ConvertChecked == unaryExpression.NodeType))
		{
			return TryGetDataBindingFromExpression(unaryExpression.Operand, selectorParam, out pm, out dc, out entity, out joinPath);
		}
		if (e is MemberExpression memberExpression && IsValueMemberExpression(memberExpression))
		{
			return TryGetDataBindingFromExpression(memberExpression.Expression, selectorParam, out pm, out dc, out entity, out joinPath);
		}
		MethodCallExpression methodCallExpression = e as MethodCallExpression;
		if (methodCallExpression != null && IsDataFileNameExpression(methodCallExpression, selectorParam, out pm, out dc, out entity, out joinPath))
		{
			return true;
		}
		if (methodCallExpression != null && IsEntityRefTGetEntityExpression(methodCallExpression, selectorParam, out pm, out dc, out entity, out joinPath))
		{
			return true;
		}
		if (methodCallExpression != null && IsGetFieldValueExpression(methodCallExpression, selectorParam, out pm, out dc, out entity, out joinPath))
		{
			return true;
		}
		return false;
	}

	private static bool IsValueMemberExpression(MemberExpression me)
	{
		if (me.Expression != null && IsNullable(me.Expression.Type))
		{
			return me.Member == me.Expression.Type.GetProperty("Value", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		}
		return false;
	}

	public static bool IsGetFieldValueExpression(MethodCallExpression mce, ParameterExpression selectorParam, out PropertyMap pm, out DataContext dc, out object entity, out JoinPath joinPath)
	{
		return IsGetFieldValueExpression(mce, selectorParam, ignoreSelectorParam: false, out pm, out dc, out entity, out joinPath);
	}

	public static bool IsGetFieldValueExpression(MethodCallExpression mce, ParameterExpression selectorParam, bool ignoreSelectorParam, out PropertyMap pm, out DataContext dc, out object entity, out JoinPath joinPath)
	{
		pm = null;
		dc = null;
		entity = null;
		joinPath = null;
		if (!mce.IsGetSPFieldValueExpression())
		{
			return false;
		}
		if (!ignoreSelectorParam && mce.Arguments[2] != selectorParam)
		{
			return false;
		}
		if (!(mce.Arguments[0] is ConstantExpression constantExpression))
		{
			ULS.SendTraceTag(6877207u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object is not of type ConstantExpression, type is '{0}'", new object[1] { (mce.Arguments[0] == null) ? "null" : mce.Arguments[0].GetType().FullName });
			throw new InvalidOperationException();
		}
		pm = constantExpression.Value as PropertyMap;
		if (!(mce.Arguments[1] is ConstantExpression constantExpression2))
		{
			ULS.SendTraceTag(6877208u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object is not of type ConstantExpression, type is '{0}'", new object[1] { (mce.Arguments[1] == null) ? "null" : mce.Arguments[1].GetType().FullName });
			throw new InvalidOperationException();
		}
		dc = constantExpression2.Value as DataContext;
		if (!(mce.Arguments[3] is ConstantExpression constantExpression3))
		{
			ULS.SendTraceTag(6877209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object is not of type ConstantExpression, type is '{0}'", new object[1] { (mce.Arguments[3] == null) ? "null" : mce.Arguments[3].GetType().FullName });
			throw new InvalidOperationException();
		}
		entity = constantExpression3.Value;
		if (!(mce.Arguments[4] is ConstantExpression constantExpression4))
		{
			ULS.SendTraceTag(6877210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}
		joinPath = constantExpression4.Value as JoinPath;
		return true;
	}

	public static bool IsEntityRefTGetEntityExpression(MethodCallExpression mce, ParameterExpression selectorParam, out PropertyMap pm, out DataContext dc, out object entity, out JoinPath joinPath)
	{
		pm = null;
		dc = null;
		entity = null;
		joinPath = null;
		if (mce.Object == null || !mce.Object.Type.IsGenericType || typeof(EntityRef<>) != mce.Object.Type.GetGenericTypeDefinition() || mce.Method != mce.Object.Type.GetMethod("GetEntity", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public))
		{
			return false;
		}
		return IsGetFieldValueExpression(mce.Object as MethodCallExpression, selectorParam, out pm, out dc, out entity, out joinPath);
	}

	public static bool IsDataFileNameExpression(MethodCallExpression mce, ParameterExpression selectorParam, out PropertyMap pm, out DataContext dc, out object entity, out JoinPath joinPath)
	{
		pm = null;
		dc = null;
		entity = null;
		joinPath = null;
		if (mce.Method != DataFile.M_GetName)
		{
			return false;
		}
		return IsGetFieldValueExpression(mce.Object as MethodCallExpression, selectorParam, out pm, out dc, out entity, out joinPath);
	}

	public static bool IsMaterializeEntityExpression(MethodCallExpression mce, ParameterExpression selectorParam, out Type entityType, out DataContext dc, out SPDataList list, out SPItemMappingInfo itemMappingInfo, out JoinPath joinPath)
	{
		dc = null;
		list = null;
		itemMappingInfo = null;
		joinPath = null;
		entityType = null;
		if (mce.IsMaterializeEntityExpression())
		{
			entityType = mce.Method.GetGenericArguments()[0];
		}
		else
		{
			if (!mce.IsMaterializeDataServiceEntityExpression())
			{
				return false;
			}
			entityType = typeof(DataServiceEntity);
		}
		if (mce.Arguments[2] != selectorParam)
		{
			return false;
		}
		if (!(mce.Arguments[0] is ConstantExpression constantExpression))
		{
			ULS.SendTraceTag(6877211u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}
		dc = constantExpression.Value as DataContext;
		if (!(mce.Arguments[1] is ConstantExpression constantExpression2))
		{
			ULS.SendTraceTag(6877212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}
		list = constantExpression2.Value as SPDataList;
		if (!(mce.Arguments[3] is ConstantExpression constantExpression3))
		{
			ULS.SendTraceTag(6877213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}
		itemMappingInfo = constantExpression3.Value as SPItemMappingInfo;
		if (!(mce.Arguments[4] is ConstantExpression constantExpression4))
		{
			ULS.SendTraceTag(6877214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}
		joinPath = constantExpression4.Value as JoinPath;
		return true;
	}

	public static ParameterExpression GetParameterExpression(LambdaExpression predicate)
	{
		if (1 != predicate.Parameters.Count)
		{
			ULS.SendTraceTag(6877215u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Incorrct number of lambda expression parameters '{0}'", new object[1] { predicate.Parameters.Count });
			throw new InvalidOperationException(Resources.GetString("IncorrectNumberOfLambdaExpressionParameters"));
		}
		return predicate.Parameters[0];
	}

	internal static bool AreValuesDifferent(object val1, object val2)
	{
		if (val1 == null && val2 == null)
		{
			return false;
		}
		if (val1 == null || val2 == null)
		{
			return true;
		}
		IBaseEntityRef baseEntityRef = val1 as IBaseEntityRef;
		IBaseEntityRef baseEntityRef2 = val2 as IBaseEntityRef;
		if (baseEntityRef != null || baseEntityRef2 != null)
		{
			return AreValuesDifferent(baseEntityRef.GetUntypedEntity(), baseEntityRef2.GetUntypedEntity());
		}
		IEnumerable enumerable = val1 as IEnumerable;
		IEnumerable enumerable2 = val2 as IEnumerable;
		if (enumerable != null || enumerable2 != null)
		{
			return AreValuesDifferent<object>(enumerable, enumerable2, ignoreOrder: false, null);
		}
		return !val1.Equals(val2);
	}

	internal static bool AreValuesDifferent<T>(IEnumerable val1, IEnumerable val2, bool ignoreOrder, IEqualityComparer<T> comparer)
	{
		if (val1 == null && val2 == null)
		{
			return false;
		}
		if (val1 == null || val2 == null)
		{
			return true;
		}
		IEnumerable<T> enumerable = val1.AsEnumerable<T>();
		IEnumerable<T> set2 = val2.AsEnumerable<T>();
		if (enumerable.Count() != set2.Count())
		{
			return true;
		}
		if (ignoreOrder)
		{
			if (comparer != null)
			{
				return enumerable.Any((T p) => !set2.Contains(p, comparer));
			}
			return enumerable.Any((T p) => !set2.Contains(p));
		}
		using IEnumerator<T> enumerator = enumerable.GetEnumerator();
		using IEnumerator<T> enumerator2 = set2.GetEnumerator();
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			if (comparer != null)
			{
				if (!comparer.Equals(enumerator.Current, enumerator2.Current))
				{
					return true;
				}
			}
			else if (!enumerator.Current.Equals(enumerator2.Current))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool CanProjectProperty(SPDataFieldType fieldType)
	{
		if (SPDataFieldType.Number != fieldType && SPDataFieldType.Text != fieldType && SPDataFieldType.DateTime != fieldType && SPDataFieldType.Counter != fieldType)
		{
			return SPDataFieldType.ContentTypeId == fieldType;
		}
		return true;
	}

	internal static bool IsAnonymousConstructor(NewExpression ne, out MemberInfo[] members)
	{
		members = null;
		if (!ne.Type.Name.StartsWith("<>f__AnonymousType", StringComparison.OrdinalIgnoreCase) && !ne.Type.Name.StartsWith("VB$AnonymousType", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!ne.Type.IsGenericType || TypeAttributes.Sealed != (ne.Type.Attributes & TypeAttributes.Sealed) || MethodAttributes.SpecialName != (ne.Constructor.Attributes & MethodAttributes.SpecialName) || MethodAttributes.RTSpecialName != (ne.Constructor.Attributes & MethodAttributes.RTSpecialName))
		{
			return false;
		}
		members = (from i in ne.Constructor.GetParameters()
			join j in ne.Type.GetProperties(BindingFlags.Instance | BindingFlags.Public) on i.Name equals j.Name
			select j).ToArray();
		return true;
	}

	public static IEnumerable<IEnumerable<T>> Batcher<T>(this IEnumerable<T> ts, int batchSize)
	{
		List<T> list = new List<T>(batchSize);
		foreach (T t in ts)
		{
			list.Add(t);
			if (list.Count == batchSize)
			{
				yield return list;
				list.Clear();
			}
		}
		if (list.Count != 0)
		{
			yield return list;
		}
	}

	private static IEnumerable<FieldRef> GetMappedFields(Expression e, ParameterExpression selectorParam)
	{
		if (e is MethodCallExpression mce)
		{
			if (IsGetFieldValueExpression(mce, selectorParam, out var pm, out var dc, out var _, out var joinPath))
			{
				yield return pm.ToFieldRef(joinPath);
			}
			if (IsMaterializeEntityExpression(mce, selectorParam, out var _, out dc, out var _, out var itemMappingInfo, out joinPath))
			{
				foreach (FieldRef mappedField in itemMappingInfo.GetMappedFields())
				{
					yield return mappedField;
				}
			}
		}
		foreach (KeyValuePair<object, Expression> node in ExpressionTreeRewriter.Singleton.GetChildren(e))
		{
			KeyValuePair<object, Expression> keyValuePair = node;
			foreach (FieldRef mappedField2 in GetMappedFields(keyValuePair.Value, selectorParam))
			{
				yield return mappedField2;
			}
		}
	}

	internal static IEnumerable<FieldRef> GetDistinctMappedFields(Expression e, ParameterExpression selectorParam)
	{
		return GetMappedFields(e, selectorParam).Distinct(FieldRef.Comparer);
	}

	internal static SPDataQuery BuildFetchEntitiesQuery(FieldRef field, IEnumerable<EntityId> eids)
	{
		SPDataQuery sPDataQuery = new SPDataQuery();
		sPDataQuery.Where = SPDataWhere.In(field, eids.Select((EntityId eid) => eid.Value()));
		sPDataQuery.FetchAllFields = true;
		return sPDataQuery;
	}

	internal static string GetFriendlyName(string name)
	{
		string[] array = Regex.Split(name, "[^\\p{Lu}\\p{Ll}\\p{Lt}\\p{Lm}\\p{Lo}\\p{Nl}\\p{Mn}\\p{Mc}\\p{Nd}\\p{Pc}\\p{Cf}]", RegexOptions.Compiled);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]) && char.IsLower(array[i], 0))
			{
				array[i] = char.ToUpper(array[i][0], CultureInfo.InvariantCulture) + ((array[i].Length > 0) ? array[i].Substring(1) : string.Empty);
			}
		}
		string text = name;
		name = string.Join(string.Empty, array);
		if (string.IsNullOrEmpty(name))
		{
			name = "_";
			ULS.SendTraceTag(6877216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid identifier name '{0}'", new object[1] { text });
		}
		if (Regex.IsMatch(name[0].ToString(), "[^\\p{Lu}\\p{Ll}\\p{Lt}\\p{Lm}\\p{Lo}\\p{Nl}]", RegexOptions.Compiled))
		{
			name = "C_" + name;
		}
		if (name.Length > 128)
		{
			name = name.Substring(0, 128);
		}
		return name;
	}

	internal static string RemoveInvalidChars(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			int num = 0;
			string text = name;
			foreach (char c in text)
			{
				if (char.IsLetterOrDigit(c))
				{
					stringBuilder.Append(c);
				}
				else
				{
					num++;
				}
			}
			if (num > 0)
			{
				string text2 = stringBuilder.ToString();
				ULS.SendTraceTag(7133155u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPLinq: Names '{0}', '{1}' don't match, chars removed '{2}', culture '{3}'", new object[4]
				{
					name,
					text2,
					num,
					Thread.CurrentThread.CurrentUICulture.Name
				});
				name = text2;
			}
		}
		return name;
	}

	internal static IEnumerable<SPDataList> GetLists(SPWeb web)
	{
		if (web == null)
		{
			return null;
		}
		if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)134217728) && web.SiteUserInfoList != null)
		{
			return (from l in ((IEnumerable)web.Lists).AsEnumerable<SPList>()
				where web.SiteUserInfoList.Title != l.Title
				select l).Union((IEnumerable<SPList>)(object)new SPList[1] { web.SiteUserInfoList }).Select((Func<SPList, SPDataList>)((SPList l) => new SPServerDataList(l)));
		}
		return ((IEnumerable)web.Lists).AsEnumerable<SPList>().Select((Func<SPList, SPDataList>)((SPList l) => new SPServerDataList(l)));
	}

	internal static string GetUniqueName(string name, IEnumerable<string> names)
	{
		int num = 0;
		string text = name;
		try
		{
			while (names.Contains(text))
			{
				string text2 = num.ToString(CultureInfo.InvariantCulture);
				if (name.Length + text2.Length > 128)
				{
					name = name.Substring(0, 128 - text2.Length);
				}
				text = name + text2;
				num++;
			}
			return text;
		}
		catch (OverflowException ex)
		{
			LogException(TaggingUtilities.ReserveTag(6877217u), ex);
			throw new InvalidOperationException(Resources.GetString("CannotConvertNameToValidIdentifier", name));
		}
	}

	internal static bool IsValidGuid(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		return Regex.IsMatch(value, "^(\\{){0,1}[0-9a-fA-F]{8}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{12}(\\}){0,1}$", RegexOptions.Compiled);
	}

	internal static bool IsListProperty(PropertyInfo pi)
	{
		string listName;
		return IsListProperty(pi, out listName);
	}

	internal static bool IsListProperty(PropertyInfo pi, out string listName)
	{
		listName = null;
		if (null == pi)
		{
			return false;
		}
		object[] customAttributes = pi.GetCustomAttributes(typeof(ListAttribute), inherit: false);
		if (customAttributes == null || customAttributes.Length == 0)
		{
			return false;
		}
		listName = ((ListAttribute)customAttributes[0]).Name;
		return true;
	}

	internal static bool IsAssociationProperty(PropertyInfo pi)
	{
		if (null == pi)
		{
			return false;
		}
		object[] customAttributes = pi.GetCustomAttributes(typeof(AssociationAttribute), inherit: false);
		if (customAttributes == null || customAttributes.Length == 0)
		{
			return false;
		}
		return true;
	}

	internal static bool IsClosureVariableRef(MemberExpression me)
	{
		if (me == null || me.Expression == null)
		{
			return false;
		}
		if (!(me.Member is FieldInfo))
		{
			return false;
		}
		if (!(me.Expression is ConstantExpression { Value: not null } constantExpression))
		{
			return false;
		}
		object[] customAttributes = constantExpression.Value.GetType().GetCustomAttributes(typeof(CompilerGeneratedAttribute), inherit: false);
		if (customAttributes == null || customAttributes.Length == 0)
		{
			return false;
		}
		return true;
	}

	internal static object GetClosureVariableRefValue(MemberExpression me)
	{
		Func<bool> assumption;
		return GetClosureVariableRefValue(me, out assumption);
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true, RestrictedMemberAccess = true)]
	internal static object GetClosureVariableRefValue(MemberExpression me, out Func<bool> assumption)
	{
		FieldInfo f = (FieldInfo)me.Member;
		object o = ((ConstantExpression)me.Expression).Value;
		object v = f.GetValue(o);
		assumption = () => v == f.GetValue(o);
		return v;
	}

	internal static void LogException(uint tagId, Exception ex)
	{
		while (ex != null)
		{
			ULS.SendTraceTag(tagId, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception: {0}", new object[1] { ex });
			ex = ex.InnerException;
		}
	}
}
