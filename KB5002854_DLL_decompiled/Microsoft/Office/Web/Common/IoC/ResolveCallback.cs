namespace Microsoft.Office.Web.Common.IoC;

public delegate T ResolveCallback<T>(IContainer container, bool onlyResolve);
