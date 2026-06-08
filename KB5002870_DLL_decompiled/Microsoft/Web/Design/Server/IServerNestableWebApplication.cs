namespace Microsoft.Web.Design.Server;

internal interface IServerNestableWebApplication
{
	bool CheckMarkupForSafeControls(string controlMarkup, RegisterDirectiveManager registerDirectiveManager, bool blockPropertyTraversal);
}
