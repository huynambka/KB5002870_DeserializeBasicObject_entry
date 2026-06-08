namespace Microsoft.Office.Web.Common.IoC;

public interface ITypeResolver<TService>
{
	TService CreateInstance(IContainer container, bool onlyResolve);
}
