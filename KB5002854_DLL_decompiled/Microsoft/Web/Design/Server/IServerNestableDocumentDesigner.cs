namespace Microsoft.Web.Design.Server;

internal interface IServerNestableDocumentDesigner
{
	IServerElementDesigner CreateNestedElementDesigner(IServerElementMarkup markup, IServerElementDesigner parentElement, int regionIndex, bool forceUseDesigner, bool blockPropertyTraversal);
}
