using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq.Rules;

internal interface ITreeRewriter<TNode>
{
	IEnumerable<KeyValuePair<object, TNode>> GetChildren(TNode node);

	TNode CopyNode(TNode node, IEnumerable<KeyValuePair<object, TNode>> newChildren);
}
