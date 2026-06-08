using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Microsoft.Office.Server.Search.ClickPredict;

public abstract class SerializerTools
{
	private class Serializer<T> : ISerializer<T>
	{
		private Func<T, string> serialize;

		private Action<BinaryWriter, T> binarySerialize;

		private Func<BinaryReader, T> binaryDeserialize;

		public Serializer(Func<T, string> serialize, Action<BinaryWriter, T> binarySerialize, Func<BinaryReader, T> binaryDeserialize)
		{
			this.serialize = serialize;
			this.binarySerialize = binarySerialize;
			this.binaryDeserialize = binaryDeserialize;
		}

		public string Serialize(T value)
		{
			return serialize(value);
		}

		public void BinarySerialize(BinaryWriter writer, T value)
		{
			binarySerialize(writer, value);
		}

		public T BinaryDeserialize(BinaryReader reader)
		{
			return binaryDeserialize(reader);
		}
	}

	private static CultureInfo culture = new CultureInfo("en-us");

	private static Func<object, string> AnyToString = (object x) => x.ToString();

	private static ISerializer<T> GetBaseTypeSerializer<T>()
	{
		Type ty = typeof(T);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(BinaryWriter), "writer");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(BinaryReader), "reader");
		ParameterExpression parameterExpression3 = Expression.Parameter(ty, "value");
		if (ty == typeof(bool) || ty == typeof(sbyte) || ty == typeof(byte) || ty == typeof(char) || ty == typeof(short) || ty == typeof(ushort) || ty == typeof(int) || ty == typeof(uint) || ty == typeof(long) || ty == typeof(ulong) || ty == typeof(float) || ty == typeof(double) || ty == typeof(string))
		{
			MethodInfo method = typeof(BinaryWriter).GetMethod("Write", new Type[1] { ty });
			Expression<Action<BinaryWriter, T>> expression = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(parameterExpression, method, parameterExpression3), new ParameterExpression[2] { parameterExpression, parameterExpression3 });
			MethodInfo method2 = (from mi in typeof(BinaryReader).GetMethods(BindingFlags.Instance | BindingFlags.Public)
				where mi.Name.StartsWith("Read") && mi.Name.Length > 4 && mi.ReturnType == ty && mi.GetParameters().Length == 0
				select mi).First();
			Expression<Func<BinaryReader, T>> expression2 = Expression.Lambda<Func<BinaryReader, T>>(Expression.Call(parameterExpression2, method2), new ParameterExpression[1] { parameterExpression2 });
			return new Serializer<T>((T x) => x.ToString(), expression.Compile(), expression2.Compile());
		}
		if (ty == typeof(Guid))
		{
			MethodInfo method3 = typeof(BinaryWriter).GetMethod("Write", new Type[1] { typeof(byte[]) });
			MethodInfo method4 = typeof(Guid).GetMethod("ToByteArray", new Type[0]);
			MethodCallExpression methodCallExpression = Expression.Call(parameterExpression3, method4);
			Expression<Action<BinaryWriter, T>> expression3 = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(parameterExpression, method3, methodCallExpression), new ParameterExpression[2] { parameterExpression, parameterExpression3 });
			MethodInfo method5 = typeof(BinaryReader).GetMethod("ReadBytes", new Type[1] { typeof(int) });
			ConstructorInfo constructor = typeof(Guid).GetConstructor(new Type[1] { typeof(byte[]) });
			MethodCallExpression methodCallExpression2 = Expression.Call(parameterExpression2, method5, Expression.Constant(16));
			Expression<Func<BinaryReader, T>> expression4 = Expression.Lambda<Func<BinaryReader, T>>(Expression.New(constructor, methodCallExpression2), new ParameterExpression[1] { parameterExpression2 });
			MethodInfo method6 = typeof(Guid).GetMethod("ToString", new Type[1] { typeof(string) });
			Expression<Func<T, string>> expression5 = Expression.Lambda<Func<T, string>>(Expression.Call(parameterExpression3, method6, Expression.Constant("B")), new ParameterExpression[1] { parameterExpression3 });
			return new Serializer<T>(expression5.Compile(), expression3.Compile(), expression4.Compile());
		}
		if (ty == typeof(DateTime))
		{
			MethodInfo method7 = typeof(BinaryWriter).GetMethod("Write", new Type[1] { typeof(long) });
			MethodInfo method8 = typeof(DateTime).GetMethod("ToBinary", new Type[0]);
			MethodCallExpression methodCallExpression3 = Expression.Call(parameterExpression3, method8);
			Expression<Action<BinaryWriter, T>> expression6 = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(parameterExpression, method7, methodCallExpression3), new ParameterExpression[2] { parameterExpression, parameterExpression3 });
			MethodInfo method9 = typeof(BinaryReader).GetMethod("ReadInt64", new Type[0]);
			MethodInfo method10 = typeof(DateTime).GetMethod("FromBinary", new Type[1] { typeof(long) });
			MethodCallExpression arg = Expression.Call(parameterExpression2, method9);
			Expression<Func<BinaryReader, T>> expression7 = Expression.Lambda<Func<BinaryReader, T>>(Expression.Call(method10, arg), new ParameterExpression[1] { parameterExpression2 });
			MethodInfo method11 = typeof(DateTime).GetMethod("ToString", new Type[2]
			{
				typeof(string),
				typeof(IFormatProvider)
			});
			Expression<Func<T, string>> expression8 = Expression.Lambda<Func<T, string>>(Expression.Call(parameterExpression3, method11, Expression.Constant("s"), Expression.Constant(culture)), new ParameterExpression[1] { parameterExpression3 });
			return new Serializer<T>(expression8.Compile(), expression6.Compile(), expression7.Compile());
		}
		if (ty.IsEnum)
		{
			MethodInfo method12 = typeof(BinaryWriter).GetMethod("Write", new Type[1] { typeof(int) });
			UnaryExpression unaryExpression = Expression.Convert(parameterExpression3, typeof(int));
			Expression<Action<BinaryWriter, T>> expression9 = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(parameterExpression, method12, unaryExpression), new ParameterExpression[2] { parameterExpression, parameterExpression3 });
			MethodInfo method13 = typeof(BinaryReader).GetMethod("ReadInt32", new Type[0]);
			MethodCallExpression expression10 = Expression.Call(parameterExpression2, method13);
			Expression<Func<BinaryReader, T>> expression11 = Expression.Lambda<Func<BinaryReader, T>>(Expression.Convert(expression10, ty), new ParameterExpression[1] { parameterExpression2 });
			return new Serializer<T>((T x) => x.ToString(), expression9.Compile(), expression11.Compile());
		}
		if (ty == typeof(byte[]))
		{
			MethodInfo method14 = typeof(SerializerTools).GetMethod("WriteByteArray", BindingFlags.Static | BindingFlags.NonPublic);
			Expression<Action<BinaryWriter, T>> expression12 = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(method14, parameterExpression, parameterExpression3), new ParameterExpression[2] { parameterExpression, parameterExpression3 });
			MethodInfo method15 = typeof(BinaryReader).GetMethod("ReadBytes", new Type[1] { typeof(int) });
			MethodInfo method16 = typeof(BinaryReader).GetMethod("ReadInt32");
			MethodCallExpression methodCallExpression4 = Expression.Call(parameterExpression2, method16);
			Expression<Func<BinaryReader, T>> expression13 = Expression.Lambda<Func<BinaryReader, T>>(Expression.Call(parameterExpression2, method15, methodCallExpression4), new ParameterExpression[1] { parameterExpression2 });
			MethodInfo method17 = typeof(BitConverter).GetMethod("ToString", new Type[1] { typeof(byte[]) });
			Expression<Func<T, string>> expression14 = Expression.Lambda<Func<T, string>>(Expression.Call(method17, parameterExpression3), new ParameterExpression[1] { parameterExpression3 });
			return new Serializer<T>(expression14.Compile(), expression12.Compile(), expression13.Compile());
		}
		return null;
	}

	private static ISerializer<T> GetStaticMethodsSerializer<T>()
	{
		Type ty = typeof(T);
		Action<BinaryWriter, T> action = (from mi in ty.GetMethods()
			where mi.Name == "WriteBinary" && !mi.IsStatic
			let valueExpr = Expression.Parameter(ty, "value")
			let writerExpr = Expression.Parameter(typeof(BinaryWriter), "writer")
			let e = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(valueExpr, mi, writerExpr), new ParameterExpression[2] { writerExpr, valueExpr })
			select e.Compile()).FirstOrDefault();
		Func<BinaryReader, T> func = (from mi in ty.GetMethods()
			where mi.Name == "ReadBinary" && mi.IsStatic
			let readerExpr = Expression.Parameter(typeof(BinaryReader), "reader")
			let e = Expression.Lambda<Func<BinaryReader, T>>(Expression.Call(mi, readerExpr), new ParameterExpression[1] { readerExpr })
			select e.Compile()).FirstOrDefault();
		if (action != null && func != null)
		{
			return new Serializer<T>((T x) => x.ToString(), action, func);
		}
		return null;
	}

	private static string ArrayToString<T>(T[] array, Func<T, string> toString)
	{
		StringBuilder stringBuilder = new StringBuilder("[");
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(toString(array[i]));
			if (i < array.Length - 1)
			{
				stringBuilder.Append(";");
			}
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	private static void WriteArray<T>(BinaryWriter writer, T[] array, Action<BinaryWriter, T> serialize)
	{
		writer.Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			serialize(writer, array[i]);
		}
	}

	private static void WriteByteArray(BinaryWriter writer, byte[] array)
	{
		writer.Write(array.Length);
		writer.Write(array);
	}

	private static T[] ReadArray<T>(BinaryReader reader, Func<BinaryReader, T> deserialize)
	{
		int num = reader.ReadInt32();
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = deserialize(reader);
		}
		return array;
	}

	private static ISerializer<T> GetArraySerializer<T>()
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsArray)
		{
			Type typeFromHandle2 = typeof(SerializerTools);
			Type elementType = typeFromHandle.GetElementType();
			Func<object> func = Expression.Lambda<Func<object>>(Expression.TypeAs(Expression.Call(typeFromHandle2, "TypeHelper", new Type[1] { elementType }), typeof(object)), new ParameterExpression[0]).Compile();
			object obj = func();
			ConstantExpression instance = Expression.Constant(obj);
			ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "value");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(BinaryWriter), "writer");
			ParameterExpression parameterExpression3 = Expression.Parameter(typeof(BinaryReader), "reader");
			ParameterExpression parameterExpression4 = Expression.Parameter(elementType, "value");
			MethodInfo method = obj.GetType().GetMethod("Serialize");
			LambdaExpression lambdaExpression = Expression.Lambda(Expression.Call(instance, method, parameterExpression4), parameterExpression4);
			MethodInfo method2 = obj.GetType().GetMethod("BinarySerialize");
			LambdaExpression lambdaExpression2 = Expression.Lambda(Expression.Call(instance, method2, parameterExpression2, parameterExpression4), parameterExpression2, parameterExpression4);
			MethodInfo method3 = obj.GetType().GetMethod("BinaryDeserialize");
			LambdaExpression lambdaExpression3 = Expression.Lambda(Expression.Call(instance, method3, parameterExpression3), parameterExpression3);
			MethodCallExpression body = Expression.Call(typeFromHandle2, "WriteArray", new Type[1] { elementType }, parameterExpression2, parameterExpression, lambdaExpression2);
			Expression<Action<BinaryWriter, T>> expression = Expression.Lambda<Action<BinaryWriter, T>>(body, new ParameterExpression[2] { parameterExpression2, parameterExpression });
			MethodCallExpression body2 = Expression.Call(typeFromHandle2, "ReadArray", new Type[1] { elementType }, parameterExpression3, lambdaExpression3);
			Expression<Func<BinaryReader, T>> expression2 = Expression.Lambda<Func<BinaryReader, T>>(body2, new ParameterExpression[1] { parameterExpression3 });
			MethodCallExpression body3 = Expression.Call(typeFromHandle2, "ArrayToString", new Type[1] { elementType }, parameterExpression, lambdaExpression);
			Expression<Func<T, string>> expression3 = Expression.Lambda<Func<T, string>>(body3, new ParameterExpression[1] { parameterExpression });
			return new Serializer<T>(expression3.Compile(), expression.Compile(), expression2.Compile());
		}
		return null;
	}

	private static string DelegatesToString<T>(T value, Func<T, string>[] toStringFunctions)
	{
		StringBuilder stringBuilder = new StringBuilder("{");
		for (int i = 0; i < toStringFunctions.Length; i++)
		{
			stringBuilder.Append(toStringFunctions[i](value));
			if (i < toStringFunctions.Length - 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static void WriteDelegates<T>(BinaryWriter writer, T value, Action<BinaryWriter, T>[] writeFunctions)
	{
		foreach (Action<BinaryWriter, T> action in writeFunctions)
		{
			action(writer, value);
		}
	}

	private static Type GetReturnType(MemberInfo member)
	{
		return member.MemberType switch
		{
			MemberTypes.Field => ((FieldInfo)member).FieldType, 
			MemberTypes.Property => ((PropertyInfo)member).PropertyType, 
			MemberTypes.Method => ((MethodInfo)member).ReturnType, 
			_ => throw new ArgumentException("Only methods, fields, and properties have a return type.", "member"), 
		};
	}

	private static ISerializer<T> GetDotNetSerializer<T>()
	{
		Type typeFromHandle = typeof(T);
		bool flag = (from i in typeFromHandle.GetInterfaces()
			where i.FullName == "System.Collections.IEnumerable" || i.FullName.StartsWith("System.Collections.Generic.IEnumerable", StringComparison.Ordinal)
			select i).Count() > 0;
		bool flag2 = typeFromHandle.IsValueType || (typeFromHandle.GetConstructor(new Type[0]) != null && typeFromHandle.GetConstructor(new Type[0]).IsPublic);
		if (flag)
		{
			throw new SerializerException(string.Format(CultureInfo.InvariantCulture, "Unable to serialize type {0} because it is enumerable.", new object[1] { typeFromHandle.FullName }));
		}
		if (!flag2)
		{
			throw new SerializerException(string.Format(CultureInfo.InvariantCulture, "Unable to serialize type {0} because it does not have a public default constructor.", new object[1] { typeFromHandle.FullName }));
		}
		IEnumerable<MemberInfo> first = ((IEnumerable<PropertyInfo>)(from prop in typeFromHandle.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where prop.GetIndexParameters().Length == 0 && prop.CanRead && prop.CanWrite
			orderby prop.Name
			select prop)).Select((Func<PropertyInfo, MemberInfo>)((PropertyInfo prop) => prop));
		IEnumerable<MemberInfo> second = ((IEnumerable<FieldInfo>)(from field in typeFromHandle.GetFields(BindingFlags.Instance | BindingFlags.Public)
			orderby field.Name
			select field)).Select((Func<FieldInfo, MemberInfo>)((FieldInfo field) => field));
		MemberInfo[] source = first.Concat(second).ToArray();
		ParameterExpression valueParam = Expression.Parameter(typeFromHandle, "value");
		ParameterExpression writerParam = Expression.Parameter(typeof(BinaryWriter), "writer");
		ParameterExpression readerParam = Expression.Parameter(typeof(BinaryReader), "reader");
		Func<T, string>[] toStringDelegates = (from m in source
			let memberType = GetReturnType(m)
			let typeHelperExpr = Expression.Call(typeof(SerializerTools), "TypeHelper", new Type[1] { memberType })
			let boxExpr = Expression.Lambda<Func<object>>(Expression.TypeAs(typeHelperExpr, typeof(object)), new ParameterExpression[0])
			let s = boxExpr.Compile()()
			let toStringMethod = s.GetType().GetMethod("Serialize", new Type[1] { memberType })
			let getExpr = (m.MemberType == MemberTypes.Field) ? Expression.Field(valueParam, (FieldInfo)m) : Expression.Property(valueParam, (PropertyInfo)m)
			let l = Expression.Lambda<Func<T, string>>(Expression.Call(typeof(string), "Format", new Type[0], Expression.Constant("{0}={1}"), Expression.Constant(m.Name), Expression.Call(Expression.Constant(s), toStringMethod, getExpr)), new ParameterExpression[1] { valueParam })
			select l.Compile()).ToArray();
		Action<BinaryWriter, T>[] writeBinaryDelegates = (from m in source
			let memberType = GetReturnType(m)
			let typeHelperExpr = Expression.Call(typeof(SerializerTools), "TypeHelper", new Type[1] { memberType })
			let boxExpr = Expression.Lambda<Func<object>>(Expression.TypeAs(typeHelperExpr, typeof(object)), new ParameterExpression[0])
			let s = boxExpr.Compile()()
			let writeBinaryMethod = s.GetType().GetMethod("BinarySerialize", new Type[2]
			{
				typeof(BinaryWriter),
				memberType
			})
			let getExpr = (m.MemberType == MemberTypes.Field) ? Expression.Field(valueParam, (FieldInfo)m) : Expression.Property(valueParam, (PropertyInfo)m)
			let l = Expression.Lambda<Action<BinaryWriter, T>>(Expression.Call(Expression.Constant(s), writeBinaryMethod, writerParam, getExpr), new ParameterExpression[2] { writerParam, valueParam })
			select l.Compile()).ToArray();
		NewExpression newExpression = Expression.New(typeFromHandle);
		IEnumerable<MemberBinding> bindings = from m in source
			let memberType = GetReturnType(m)
			let typeHelperExpr = Expression.Call(typeof(SerializerTools), "TypeHelper", new Type[1] { memberType })
			let boxExpr = Expression.Lambda<Func<object>>(Expression.TypeAs(typeHelperExpr, typeof(object)), new ParameterExpression[0])
			let s = boxExpr.Compile()()
			let readBinaryMethod = s.GetType().GetMethod("BinaryDeserialize", new Type[1] { typeof(BinaryReader) })
			let bindExpr = Expression.Bind(m, Expression.Call(Expression.Constant(s), readBinaryMethod, readerParam))
			select (MemberBinding)bindExpr;
		Expression<Func<BinaryReader, T>> expression = Expression.Lambda<Func<BinaryReader, T>>(Expression.MemberInit(newExpression, bindings), new ParameterExpression[1] { readerParam });
		return new Serializer<T>((T value) => DelegatesToString(value, toStringDelegates), delegate(BinaryWriter writer, T value)
		{
			WriteDelegates(writer, value, writeBinaryDelegates);
		}, expression.Compile());
	}

	private static ISerializer<T> TypeHelper<T>()
	{
		ISerializer<T> serializer = GetStaticMethodsSerializer<T>();
		if (serializer == null)
		{
			serializer = GetBaseTypeSerializer<T>();
		}
		if (serializer == null)
		{
			serializer = GetArraySerializer<T>();
		}
		if (serializer == null)
		{
			serializer = GetDotNetSerializer<T>();
		}
		return serializer;
	}

	public static ISerializer<object> ComputeExplicitlyTyped(Type ty)
	{
		Expression<Func<object>> expression = Expression.Lambda<Func<object>>(Expression.Convert(Expression.Call(typeof(SerializerTools), "Compute", new Type[1] { ty }), typeof(object)), new ParameterExpression[0]);
		object obj = expression.Compile()();
		ConstantExpression instance = Expression.Constant(obj);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(BinaryReader), "reader");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(BinaryWriter), "writer");
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(object), "value");
		MethodInfo method = obj.GetType().GetMethod("Serialize", new Type[1] { ty });
		MethodInfo method2 = obj.GetType().GetMethod("BinarySerialize", new Type[2]
		{
			typeof(BinaryWriter),
			ty
		});
		MethodInfo method3 = obj.GetType().GetMethod("BinaryDeserialize", new Type[1] { typeof(BinaryReader) });
		UnaryExpression unaryExpression = Expression.Convert(parameterExpression3, ty);
		Expression<Func<object, string>> expression2 = Expression.Lambda<Func<object, string>>(Expression.Call(instance, method, unaryExpression), new ParameterExpression[1] { parameterExpression3 });
		Expression<Action<BinaryWriter, object>> expression3 = Expression.Lambda<Action<BinaryWriter, object>>(Expression.Call(instance, method2, parameterExpression2, unaryExpression), new ParameterExpression[2] { parameterExpression2, parameterExpression3 });
		Expression<Func<BinaryReader, object>> expression4 = Expression.Lambda<Func<BinaryReader, object>>(Expression.Convert(Expression.Call(instance, method3, parameterExpression), typeof(object)), new ParameterExpression[1] { parameterExpression });
		return new Serializer<object>(expression2.Compile(), expression3.Compile(), expression4.Compile());
	}

	public static ISerializer<T> Compute<T>()
	{
		return TypeHelper<T>();
	}
}
