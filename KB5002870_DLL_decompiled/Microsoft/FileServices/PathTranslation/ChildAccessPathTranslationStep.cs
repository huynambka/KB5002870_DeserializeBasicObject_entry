using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.FileServices.PathTranslation;

internal class ChildAccessPathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		LinkedListNode<string> linkedListNode = PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_BeginsWithChildren);
		if (linkedListNode != null)
		{
			string text = PathTranslationStep.ExtractUnnamedParameterFromFunctionCall(linkedListNode.Value, unescape: true);
			if (text != null)
			{
				state.Segments.AddAfter(linkedListNode, text);
			}
			linkedListNode.Value = "children";
		}
		LinkedListNode<string> linkedListNode2 = PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_IsChildren);
		if (linkedListNode2 != null && linkedListNode2.Next != null && linkedListNode2.Previous != null)
		{
			if (PathTranslationStep.Match_IsPath(linkedListNode2.Previous.Value))
			{
				string text2 = linkedListNode2.Next.Value;
				if (PathTranslationStep.StateBasedMatch_IsAlias(state, text2))
				{
					text2 = PathTranslationStep.DecodeODataLiteral(state.QueryString[text2]);
				}
				LinkedListNode<string> previous = linkedListNode2.Previous;
				previous.Value = previous.Value + "/" + text2;
				state.Segments.Remove(linkedListNode2.Next);
				state.Segments.Remove(linkedListNode2);
			}
			else
			{
				string text3 = linkedListNode2.Next.Value;
				if (!PathTranslationStep.StateBasedMatch_IsAlias(state, text3))
				{
					text3 = "/" + text3;
				}
				linkedListNode2.Next.Value = text3;
				state.Segments.Remove(linkedListNode2);
			}
		}
		if (HttpContext.Current != null && (linkedListNode != null || linkedListNode2 != null))
		{
			HttpContext.Current.Request.ServerVariables["IsExpandChildrenRequest"] = "false";
		}
	}
}
