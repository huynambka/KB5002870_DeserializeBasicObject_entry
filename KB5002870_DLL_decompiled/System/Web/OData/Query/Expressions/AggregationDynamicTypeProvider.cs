using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Web.OData.Formatter;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser.Aggregation;

namespace System.Web.OData.Query.Expressions;

internal class AggregationDynamicTypeProvider
{
	private const string ModuleName = "MainModule";

	private const string DynamicTypeName = "DynamicTypeWrapper";

	private static readonly MethodInfo getPropertyValueMethod = typeof(DynamicTypeWrapper).GetMethod("GetPropertyValue");

	private static readonly MethodInfo setPropertyValueMethod = typeof(DynamicTypeWrapper).GetMethod("SetPropertyValue");

	public static Type GetResultType<T>(IEdmModel model, IEnumerable<GroupByPropertyNode> propertyNodes = null, IEnumerable<AggregateExpression> expressions = null, string typeSuffix = null) where T : DynamicTypeWrapper
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		if ((expressions == null || !expressions.Any()) && (propertyNodes == null || !propertyNodes.Any()))
		{
			return typeof(T);
		}
		TypeBuilder typeBuilder = GetTypeBuilder<T>(("DynamicTypeWrapper" + typeSuffix) ?? string.Empty);
		if (expressions != null && expressions.Any())
		{
			foreach (AggregateExpression expression in expressions)
			{
				if ((int)expression.TypeReference.Definition.TypeKind == 1)
				{
					Type clrType = EdmLibHelpers.GetClrType(expression.TypeReference, model);
					CreateProperty(typeBuilder, expression.Alias, clrType);
				}
			}
		}
		if (propertyNodes != null && propertyNodes.Any())
		{
			foreach (GroupByPropertyNode propertyNode in propertyNodes)
			{
				if (propertyNode.Expression != null && (int)propertyNode.TypeReference.Definition.TypeKind == 1)
				{
					Type clrType2 = EdmLibHelpers.GetClrType(propertyNode.TypeReference, model);
					CreateProperty(typeBuilder, propertyNode.Name, clrType2);
				}
				else
				{
					Type resultType = GetResultType<DynamicTypeWrapper>(model, propertyNode.ChildTransformations, null, propertyNode.Name);
					CreateProperty(typeBuilder, propertyNode.Name, resultType);
				}
			}
		}
		return typeBuilder.CreateType();
	}

	private static TypeBuilder GetTypeBuilder<T>(string typeSignature) where T : DynamicTypeWrapper
	{
		AssemblyName name = new AssemblyName(typeSignature);
		AssemblyBuilder assemblyBuilder = AppDomain.CurrentDomain.DefineDynamicAssembly(name, AssemblyBuilderAccess.RunAndCollect);
		ModuleBuilder moduleBuilder = assemblyBuilder.DefineDynamicModule("MainModule");
		return moduleBuilder.DefineType(typeSignature, TypeAttributes.Public | TypeAttributes.AutoClass | TypeAttributes.BeforeFieldInit, typeof(T));
	}

	private static void CreateProperty(TypeBuilder tb, string propertyName, Type propertyType)
	{
		PropertyBuilder propertyBuilder = tb.DefineProperty(propertyName, PropertyAttributes.HasDefault, propertyType, null);
		MethodBuilder methodBuilder = tb.DefineMethod("get_" + propertyName, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, propertyType, Type.EmptyTypes);
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldstr, propertyName);
		iLGenerator.Emit(OpCodes.Callvirt, getPropertyValueMethod);
		if (propertyType.IsValueType)
		{
			iLGenerator.Emit(OpCodes.Unbox_Any, propertyType);
		}
		else
		{
			iLGenerator.Emit(OpCodes.Castclass, propertyType);
		}
		iLGenerator.Emit(OpCodes.Ret);
		MethodBuilder methodBuilder2 = tb.DefineMethod("set_" + propertyName, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, null, new Type[1] { propertyType });
		ILGenerator iLGenerator2 = methodBuilder2.GetILGenerator();
		iLGenerator2.Emit(OpCodes.Ldarg_0);
		iLGenerator2.Emit(OpCodes.Ldstr, propertyName);
		iLGenerator2.Emit(OpCodes.Ldarg_1);
		if (propertyType.IsValueType)
		{
			iLGenerator2.Emit(OpCodes.Box, propertyType);
		}
		iLGenerator2.Emit(OpCodes.Callvirt, setPropertyValueMethod);
		iLGenerator2.Emit(OpCodes.Ret);
		propertyBuilder.SetGetMethod(methodBuilder);
		propertyBuilder.SetSetMethod(methodBuilder2);
	}
}
