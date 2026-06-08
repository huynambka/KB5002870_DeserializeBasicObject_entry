using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.PathTranslation;

internal class PathAccessPathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		LinkedListNode<string> linkedListNode = PathTranslationStep.FindSegments(state, state.Segments.First, PathTranslationStep.StateBasedMatch_IsSharePoint);
		if (linkedListNode != null)
		{
			LinkedListNode<string> next = linkedListNode.Next;
			if (next != null && PathTranslationStep.StateBasedMatch_IsUrlOrAlias(state, next.Value))
			{
				next.Value = "getBaseItemByUrl(" + GetAliasOrEncodedPath(UrlHelper.EnsureUrlNotBase64(next.Value)) + ")";
			}
		}
		else
		{
			LinkedListNode<string> linkedListNode2 = PathTranslationStep.FindSegments(state, state.Segments.First, PathTranslationStep.StateBasedMatch_BeginsWithSites, PathTranslationStep.StateBasedMatch_IsUrlOrAlias);
			if (linkedListNode2 != null)
			{
				LinkedListNode<string> next2 = linkedListNode2.Next;
				next2.Value = "getByRelativePath(" + GetAliasOrEncodedPath(UrlHelper.EnsureUrlNotBase64(next2.Value)) + ")";
			}
			else
			{
				linkedListNode2 = PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_BeginsWithSites, PathTranslationStep.Match_BeginsWithGetByPath);
				if (linkedListNode2 != null)
				{
					LinkedListNode<string> next3 = linkedListNode2.Next;
					next3.Value = "getByRelativePath" + next3.Value.Substring("getByPath".Length);
				}
			}
		}
		LinkedListNode<string> linkedListNode3 = PathTranslationStep.FindSegments(state, state.Segments.First, PathTranslationStep.StateBasedMatch_IsPathOrAlias);
		if (linkedListNode3 != null && linkedListNode3.Previous != null && PathTranslationStep.Match_BeginsWithItems(linkedListNode3.Previous.Value))
		{
			string text = PathTranslationStep.ExtractUnnamedParameterFromFunctionCall(linkedListNode3.Previous.Value);
			if (text == "'root'")
			{
				linkedListNode3.Previous.Value = "items";
				linkedListNode3.Value = "getByPath(" + GetAliasOrEncodedPath(linkedListNode3.Value) + ")";
			}
			else
			{
				linkedListNode3.Previous.Value = "items";
				linkedListNode3.Value = "getByIdThenPath(id=" + text + ",path=" + GetAliasOrEncodedPath(linkedListNode3.Value) + ")";
			}
		}
		if (linkedListNode3 != null && linkedListNode3.Previous != null && PathTranslationStep.Match_BeginsWithSpecial(linkedListNode3.Previous.Value))
		{
			string text2 = PathTranslationStep.ExtractUnnamedParameterFromFunctionCall(linkedListNode3.Previous.Value);
			linkedListNode3.Previous.Value = "special";
			linkedListNode3.Value = "getByIdThenPath(id=" + text2 + ",path=" + GetAliasOrEncodedPath(linkedListNode3.Value) + ")";
		}
		if (linkedListNode3 != null && linkedListNode3.Previous != null && PathTranslationStep.Match_IsDriveItem(linkedListNode3.Previous.Value))
		{
			linkedListNode3.Value = "getByRelativePath(" + GetAliasOrEncodedPath(linkedListNode3.Value) + ")";
		}
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AppDataKillSwitch, "02/27/2018", "AppDataKillSwitch") && linkedListNode3 != null && linkedListNode3.Previous != null && PathTranslationStep.Match_IsAppData(linkedListNode3.Previous.Value))
		{
			linkedListNode3.Value = "getByRelativePath(" + GetAliasOrEncodedPath(linkedListNode3.Value) + ")";
		}
	}

	private static string GetAliasOrEncodedPath(string path)
	{
		if (string.IsNullOrEmpty(path) || path[0] != '@')
		{
			return ODataUtility.EncodeLiteral(path);
		}
		return path;
	}
}
