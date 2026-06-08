namespace Microsoft.SharePoint.Linq.Rules;

internal interface INodeRewriter<TNode, TNodeBase> : ITreeRewriter<TNodeBase> where TNode : TNodeBase
{
}
