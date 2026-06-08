namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal abstract class ACallstackDeobfuscator : ICallstackDeobfuscator
{
	protected readonly MethodNameResolver MethodNameResolver;

	protected ACallstackDeobfuscator(MethodNameResolver methodNameResolver)
	{
		MethodNameResolver = methodNameResolver;
	}

	public abstract string Deobfuscate(string callstack, bool deobfuscateWithSourceMaps = false);
}
