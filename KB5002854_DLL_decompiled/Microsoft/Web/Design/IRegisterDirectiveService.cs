namespace Microsoft.Web.Design;

public interface IRegisterDirectiveService
{
	RegisterDirectiveCollection Directives { get; }

	RegisterDirectiveCollection DefaultASPDirectives { get; }

	bool ConfigHasErrors { get; }
}
