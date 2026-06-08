using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.PathTranslation;

internal class AccessRootItemPathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		LinkedListNode<string> linkedListNode = PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_IsSharePoint, PathTranslationStep.Match_IsUrl, PathTranslationStep.Match_IsRoot);
		if (linkedListNode != null)
		{
			linkedListNode.Next.Next.Value = "items('root')";
			return;
		}
		LinkedListNode<string> linkedListNode2 = PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_IsDrive, PathTranslationStep.Match_IsRoot);
		linkedListNode2 = linkedListNode2 ?? PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_BeginsWithDrives, PathTranslationStep.Match_IsRoot);
		if (linkedListNode2 != null && (object.ReferenceEquals(state.Segments.First, linkedListNode2) || (linkedListNode2.Previous != null && (PathTranslationStep.Match_BeginsWithGetBaseItemByUrl(linkedListNode2.Previous.Value) || PathTranslationStep.Match_ValueIsList(linkedListNode2.Previous.Value) || PathTranslationStep.Match_BeginsWithLists(linkedListNode2.Previous.Value) || PathTranslationStep.Match_IsSite(linkedListNode2.Previous.Value) || PathTranslationStep.Match_BeginsWithSites(linkedListNode2.Previous.Value)))))
		{
			linkedListNode2.Next.Value = "items('root')";
		}
	}
}
