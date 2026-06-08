using System;
using System.Reflection;
using System.Reflection.Emit;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class DynamicBuildPlanGenerationContext
{
	private readonly Type typeToBuild;

	private readonly DynamicMethod buildMethod;

	private readonly ILGenerator il;

	private LocalBuilder existingObjectLocal;

	private static readonly MethodInfo GetTypeFromHandle = StaticReflection.GetMethodInfo(() => typeof(Type));

	private static readonly MethodInfo GetBuildKey = StaticReflection.GetPropertyGetMethodInfo((IBuilderContext ctx) => ctx.BuildKey);

	private static readonly MethodInfo GetExisting = StaticReflection.GetPropertyGetMethodInfo((IBuilderContext ctx) => ctx.Existing);

	private static readonly MethodInfo SetExisting = StaticReflection.GetPropertySetMethodInfo((IBuilderContext ctx) => ctx.Existing);

	private static readonly MethodInfo ResolveDependency = StaticReflection.GetMethodInfo((IDependencyResolverPolicy r) => r.Resolve(null));

	private static readonly MethodInfo GetResolverMethod = StaticReflection.GetMethodInfo(() => GetResolver(null, null, null));

	private static readonly MethodInfo ClearCurrentOperation = StaticReflection.GetMethodInfo(() => DoClearCurrentOperation(null));

	public ILGenerator IL => il;

	public Type TypeToBuild => typeToBuild;

	public DynamicBuildPlanGenerationContext(Type typeToBuild, IDynamicBuilderMethodCreatorPolicy builderMethodCreator)
	{
		Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
		Guard.ArgumentNotNull(builderMethodCreator, "builderMethodCreator");
		this.typeToBuild = typeToBuild;
		buildMethod = builderMethodCreator.CreateBuilderMethod(typeToBuild, BuildMethodName());
		il = buildMethod.GetILGenerator();
		CreatePreamble();
	}

	internal DynamicBuildPlanMethod GetBuildMethod()
	{
		CreatePostamble();
		return (DynamicBuildPlanMethod)buildMethod.CreateDelegate(typeof(DynamicBuildPlanMethod));
	}

	public void EmitLoadContext()
	{
		IL.Emit(OpCodes.Ldarg_0);
	}

	public void EmitLoadBuildKey()
	{
		EmitLoadContext();
		IL.EmitCall(OpCodes.Callvirt, GetBuildKey, null);
	}

	public void EmitLoadExisting()
	{
		IL.Emit(OpCodes.Ldloc, existingObjectLocal);
	}

	public void EmitStoreExisting()
	{
		IL.Emit(OpCodes.Stloc, existingObjectLocal);
	}

	public void EmitLoadTypeOnStack(Type t)
	{
		IL.Emit(OpCodes.Ldtoken, t);
		IL.EmitCall(OpCodes.Call, GetTypeFromHandle, null);
	}

	public void EmitResolveDependency(Type dependencyType, string key)
	{
		Guard.ArgumentNotNull(dependencyType, "dependencyType");
		EmitLoadContext();
		EmitLoadTypeOnStack(dependencyType);
		IL.Emit(OpCodes.Ldstr, key);
		IL.EmitCall(OpCodes.Call, GetResolverMethod, null);
		EmitLoadContext();
		IL.EmitCall(OpCodes.Callvirt, ResolveDependency, null);
		EmitCastOrUnbox(dependencyType);
	}

	public void EmitClearCurrentOperation()
	{
		EmitLoadContext();
		IL.EmitCall(OpCodes.Call, ClearCurrentOperation, null);
	}

	public void EmitCastOrUnbox(Type targetType)
	{
		Guard.ArgumentNotNull(targetType, "targetType");
		if (targetType.IsValueType)
		{
			IL.Emit(OpCodes.Unbox_Any, targetType);
		}
		else
		{
			IL.Emit(OpCodes.Castclass, targetType);
		}
	}

	public static void DoClearCurrentOperation(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		context.CurrentOperation = null;
	}

	public static IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType, string resolverKey)
	{
		IDependencyResolverPolicy overriddenResolver = context.GetOverriddenResolver(dependencyType);
		return overriddenResolver ?? context.Policies.Get<IDependencyResolverPolicy>(resolverKey);
	}

	public MethodInfo GetPropertyGetter<TImplementer, TProperty>(string name)
	{
		return typeof(TImplementer).GetProperty(name, typeof(TProperty)).GetGetMethod();
	}

	public MethodInfo GetMethodInfo<TImplementer>(string name, params Type[] argumentTypes)
	{
		return typeof(TImplementer).GetMethod(name, argumentTypes);
	}

	private string BuildMethodName()
	{
		return "BuildUp_" + typeToBuild.FullName;
	}

	private void CreatePreamble()
	{
		existingObjectLocal = il.DeclareLocal(typeToBuild);
		EmitLoadContext();
		il.EmitCall(OpCodes.Callvirt, GetExisting, null);
		if (!typeToBuild.IsValueType)
		{
			il.Emit(OpCodes.Castclass, typeToBuild);
			EmitStoreExisting();
			return;
		}
		Label label = il.DefineLabel();
		Label label2 = il.DefineLabel();
		il.Emit(OpCodes.Dup);
		il.Emit(OpCodes.Ldnull);
		il.Emit(OpCodes.Beq_S, label);
		il.Emit(OpCodes.Unbox_Any, typeToBuild);
		EmitStoreExisting();
		il.Emit(OpCodes.Br_S, label2);
		il.MarkLabel(label);
		il.Emit(OpCodes.Pop);
		il.MarkLabel(label2);
	}

	private void CreatePostamble()
	{
		EmitLoadContext();
		il.Emit(OpCodes.Ldloc, existingObjectLocal);
		if (typeToBuild.IsValueType)
		{
			il.Emit(OpCodes.Box, typeToBuild);
		}
		il.EmitCall(OpCodes.Callvirt, SetExisting, null);
		il.Emit(OpCodes.Ret);
	}
}
