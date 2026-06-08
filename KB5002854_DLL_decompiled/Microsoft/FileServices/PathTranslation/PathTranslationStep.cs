using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Client;
using Microsoft.Vroom;

namespace Microsoft.FileServices.PathTranslation;

internal abstract class PathTranslationStep
{
	protected static readonly Func<string, bool> Match_True = (string x) => true;

	protected static readonly Func<string, bool> Match_IsPath = (string x) => x.StartsWith("/", StringComparison.Ordinal);

	protected static readonly Func<string, bool> Match_IsUrl = (string x) => x.StartsWith("/", StringComparison.Ordinal) || x.StartsWith("u!", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithChildren = (string x) => x.StartsWith("children(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithDrives = (string x) => x.StartsWith("drives(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithGetBaseItemByUrl = (string x) => x.StartsWith("getBaseItemByUrl(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithGetById = (string x) => x.StartsWith("getById(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithGetByIdThenPath = (string x) => x.StartsWith("getByIdThenPath(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithGetByPath = (string x) => x.StartsWith("getByPath(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithGetByRelativePath = (string x) => x.StartsWith("getByRelativePath(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithItems = (string x) => x.StartsWith("items(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithLists = (string x) => x.StartsWith("lists(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithSites = (string x) => x.StartsWith("sites(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_BeginsWithSpecial = (string x) => x.StartsWith("special(", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsChildren = (string x) => x.Equals("children", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsContent = (string x) => x.Equals("content", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsDrive = (string x) => x.Equals("drive", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsDriveItem = (string x) => x.Equals("driveItem", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsDrives = (string x) => x.Equals("drives", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsItems = (string x) => x.Equals("items", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsInternal = (string x) => x.Equals("internal", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsMe = (string x) => x.Equals("me", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsRoot = (string x) => x.Equals("root", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsAppData = (string x) => x.Equals("appdata", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsRootItem = (string x) => x.Equals("items('root')", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsSharePoint = (string x) => x.Equals("sharePoint", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsSite = (string x) => x.Equals("site", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsList = (string x) => x.Equals("list", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsLists = (string x) => x.Equals("lists", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsShares = (string x) => x.Equals("shares", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsThumbnails = (string x) => x.Equals("thumbnails", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsPermissions = (string x) => x.Equals("permissions", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsSites = (string x) => x.Equals("sites", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsSpecial = (string x) => x.Equals("special", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsSubscriptions = (string x) => x.Equals("subscriptions", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsVersions = (string x) => x.Equals("versions", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsStreams = (string x) => x.Equals("streams", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsTrackedItems = (string x) => x.Equals("trackedItems", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_IsODataValueOption = (string x) => x.Equals("$value", StringComparison.OrdinalIgnoreCase) || x.Equals("%24value", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsApps = (string x) => x.Equals("apps", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsActions = (string x) => x.Equals("actions", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsColumns = (string x) => x.Equals("columns", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsColumnLinks = (string x) => x.Equals("columnLinks", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<string, bool> Match_ValueIsContentTypes = (string x) => x.Equals("contentTypes", StringComparison.OrdinalIgnoreCase);

	protected static readonly Func<PathTranslatorState, string, bool> StateBasedMatch_BeginsWithSites = (PathTranslatorState state, string segment) => Match_BeginsWithSites(segment);

	protected static readonly Func<PathTranslatorState, string, bool> StateBasedMatch_IsAlias = (PathTranslatorState state, string segment) => segment.StartsWith("@", StringComparison.Ordinal) && state.QueryString[segment] != null;

	protected static readonly Func<PathTranslatorState, string, bool> StateBasedMatch_IsPathOrAlias = (PathTranslatorState state, string segment) => segment.StartsWith("/", StringComparison.Ordinal) || (segment.StartsWith("@", StringComparison.Ordinal) && state.QueryString[segment] != null);

	protected static readonly Func<PathTranslatorState, string, bool> StateBasedMatch_IsSharePoint = (PathTranslatorState state, string segment) => Match_IsSharePoint(segment);

	protected static readonly Func<PathTranslatorState, string, bool> StateBasedMatch_IsUrlOrAlias = (PathTranslatorState state, string segment) => segment.StartsWith("/", StringComparison.Ordinal) || segment.StartsWith("u!", StringComparison.OrdinalIgnoreCase) || (segment.StartsWith("@", StringComparison.Ordinal) && state.QueryString[segment] != null);

	private static readonly Func<LinkedListNode<string>, LinkedListNode<string>> GetNextNode_Forward = (LinkedListNode<string> x) => x.Next;

	private static readonly Func<LinkedListNode<string>, LinkedListNode<string>> GetNextNode_Reverse = (LinkedListNode<string> x) => x.Previous;

	private static Regex DecomposeFunctionCall = new Regex("(?<FunctionName>[^\\(]*)\\((?:[\\s,]*(?<Name>[a-zA-Z0-9]*)=(?<Value>'(?:[^']|'')*'))*\\)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex DecomposeFunctionCallKilled = new Regex("(?<FunctionName>[^\\(]*)\\((?:[\\s,]*(?<Name>[a-zA-Z0-9]*)=(?<Value>'(?:[^']|'')*'))*\\)", RegexOptions.Compiled);

	public abstract void Translate(PathTranslatorState state);

	protected static string DecodeODataLiteral(string odataLiteral)
	{
		if (odataLiteral != null && odataLiteral.Length >= 2 && odataLiteral[0] == '\'' && odataLiteral[odataLiteral.Length - 1] == '\'')
		{
			odataLiteral = odataLiteral.Substring(1, odataLiteral.Length - 2);
			odataLiteral = odataLiteral.Replace("''", "'");
		}
		return odataLiteral;
	}

	protected static string ExtractIdFromGetByIdThenPath(string getByIdThenPathSegment)
	{
		return ExtractNamedParameterFromFunctionCall("id", getByIdThenPathSegment);
	}

	protected static string ExtractPathFromGetByIdThenPath(string getByIdThenPathSegment)
	{
		return ExtractNamedParameterFromFunctionCall("path", getByIdThenPathSegment);
	}

	protected static string ExtractUnnamedParameterFromFunctionCall(string functionCall, bool unescape = false)
	{
		string text = null;
		if (!string.IsNullOrEmpty(functionCall))
		{
			int num = functionCall.IndexOf("(");
			if (num >= 0 && functionCall.EndsWith(")"))
			{
				text = functionCall.Substring(num + 1, functionCall.Length - (num + 2));
			}
		}
		if (unescape)
		{
			text = DecodeODataLiteral(text);
		}
		return text;
	}

	protected static LinkedListNode<string> FindSegments(LinkedListNode<string> startingSegment, params Func<string, bool>[] matches)
	{
		return FindSegments(startingSegment, matches, GetNextNode_Forward);
	}

	protected static LinkedListNode<string> FindSegments(PathTranslatorState state, LinkedListNode<string> startingSegment, params Func<PathTranslatorState, string, bool>[] matches)
	{
		return FindSegments(state, startingSegment, matches, GetNextNode_Forward);
	}

	protected static LinkedListNode<string> FindSegmentsInReverse(LinkedListNode<string> startingSegment, params Func<string, bool>[] matches)
	{
		return FindSegments(startingSegment, matches, GetNextNode_Reverse);
	}

	protected static LinkedListNode<string> FindSegmentsInReverse(PathTranslatorState state, LinkedListNode<string> startingSegment, params Func<PathTranslatorState, string, bool>[] matches)
	{
		return FindSegments(state, startingSegment, matches, GetNextNode_Reverse);
	}

	protected static string GetParameterValueFromQueryString(PathTranslatorState state, string parameter)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		string text = state.QueryString[parameter];
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = text.Trim();
			if (text.StartsWith("'", StringComparison.Ordinal))
			{
				text = text.Trim('\'');
			}
			text = ODataUtility.EncodeLiteral(text);
			state.QueryString.Remove(parameter);
		}
		return text;
	}

	private static string ExtractNamedParameterFromFunctionCall(string parameterName, string functionCall)
	{
		string result = null;
		if (!string.IsNullOrEmpty(functionCall))
		{
			Match match = FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", DecomposeFunctionCall, DecomposeFunctionCallKilled).Match(functionCall);
			Group obj = match.Groups["Name"];
			Group obj2 = match.Groups["Value"];
			if (obj != null && obj2 != null && obj.Captures.Count == obj2.Captures.Count)
			{
				for (int i = 0; i < obj.Captures.Count; i++)
				{
					Capture capture = obj.Captures[i];
					Capture capture2 = obj2.Captures[i];
					if (capture != null && capture.Value != null && capture.Value.Equals(parameterName, StringComparison.OrdinalIgnoreCase) && capture2 != null && capture2.Value != null)
					{
						result = capture2.Value;
						break;
					}
				}
			}
		}
		return result;
	}

	private static LinkedListNode<string> FindSegments(LinkedListNode<string> startingSegment, Func<string, bool>[] matches, Func<LinkedListNode<string>, LinkedListNode<string>> getNextNode)
	{
		LinkedListNode<string> linkedListNode = startingSegment;
		LinkedListNode<string> linkedListNode2 = null;
		while (linkedListNode != null && linkedListNode2 == null)
		{
			foreach (Func<string, bool> func in matches)
			{
				if (linkedListNode == null)
				{
					linkedListNode2 = null;
					break;
				}
				if (!func(linkedListNode.Value))
				{
					linkedListNode2 = null;
					linkedListNode = getNextNode(linkedListNode);
					break;
				}
				if (linkedListNode2 == null)
				{
					linkedListNode2 = linkedListNode;
				}
				linkedListNode = getNextNode(linkedListNode);
			}
		}
		return linkedListNode2;
	}

	private static LinkedListNode<string> FindSegments(PathTranslatorState state, LinkedListNode<string> startingSegment, Func<PathTranslatorState, string, bool>[] matches, Func<LinkedListNode<string>, LinkedListNode<string>> getNextNode)
	{
		LinkedListNode<string> linkedListNode = startingSegment;
		LinkedListNode<string> linkedListNode2 = null;
		while (linkedListNode != null && linkedListNode2 == null)
		{
			foreach (Func<PathTranslatorState, string, bool> func in matches)
			{
				if (linkedListNode == null)
				{
					linkedListNode2 = null;
					break;
				}
				if (!func(state, linkedListNode.Value))
				{
					linkedListNode2 = null;
					linkedListNode = getNextNode(linkedListNode);
					break;
				}
				if (linkedListNode2 == null)
				{
					linkedListNode2 = linkedListNode;
				}
				linkedListNode = getNextNode(linkedListNode);
			}
		}
		return linkedListNode2;
	}
}
