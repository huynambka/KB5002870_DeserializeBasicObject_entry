using System;

internal sealed class MDAssemblyCallbackHelper : MarshalByRefObject
{
	public sealed override object InitializeLifetimeService()
	{
		return null;
	}

	internal unsafe void FindFunction(IntPtr in_pAssembly, IntPtr in_pManagedAssembly, IntPtr in_pstrAssemblyPath, IntPtr in_pstrClassName, IntPtr in_pstrFunctionName, IntPtr in_ppspFunction)
	{
		MDAssemblyContext.AppDomainDelegate((PCAssemblyBase*)in_pAssembly.ToPointer(), (MDManagedAssembly*)in_pManagedAssembly.ToPointer(), (PFString*)in_pstrAssemblyPath.ToPointer(), (PFString*)in_pstrClassName.ToPointer(), (PFString*)in_pstrFunctionName.ToPointer(), (MDSpFunction**)in_ppspFunction.ToPointer());
	}
}
