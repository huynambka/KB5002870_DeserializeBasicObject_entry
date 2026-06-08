using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.PathTranslation;

internal class ReplaceOperationNamespacePathTranslationStep : PathTranslationStep
{
	protected static readonly Func<string, bool> StartsWithNamespace = (string x) => x.StartsWith("action.", StringComparison.Ordinal) || x.StartsWith("oneDrive.", StringComparison.Ordinal) || x.StartsWith("upload.", StringComparison.Ordinal) || x.StartsWith("view.", StringComparison.Ordinal);

	private static readonly Guid DoNotTranslateChildNamesKillSwitch = Guid.Parse("e345733d-9564-4b28-b949-221e10f049bd");

	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		LinkedListNode<string> linkedListNode = state.Segments.First;
		while (linkedListNode != null)
		{
			LinkedListNode<string> linkedListNode2 = PathTranslationStep.FindSegments(linkedListNode, StartsWithNamespace);
			if (linkedListNode2 != null)
			{
				if (FeatureHelper.Instance.IsKilled(DoNotTranslateChildNamesKillSwitch, "20180525", "DoNotTranslateChildNamesKillSwitch") || linkedListNode2.Previous == null || !linkedListNode2.Previous.Value.Equals("children", StringComparison.OrdinalIgnoreCase) || (linkedListNode2.Previous.Previous != null && linkedListNode2.Previous.Previous.Value.Equals("children", StringComparison.OrdinalIgnoreCase)))
				{
					linkedListNode2.Value = linkedListNode2.Value.Substring(linkedListNode2.Value.IndexOf(".", StringComparison.Ordinal) + 1);
				}
				linkedListNode = linkedListNode2.Next;
			}
			else
			{
				linkedListNode = null;
			}
		}
	}
}
