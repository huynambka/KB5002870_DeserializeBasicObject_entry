using System;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;

namespace Microsoft.FileServices.PathTranslation;

internal class UploadSessionPathTranslationStep : PathTranslationStep
{
	private static readonly Func<string, bool> Match_ValueIsCreateUploadSession = (string x) => x.Equals("createUploadSession", StringComparison.OrdinalIgnoreCase);

	private static readonly Func<string, bool> Match_ValueIsCreateSession = (string x) => x.Equals("createSession", StringComparison.OrdinalIgnoreCase);

	private static readonly Func<string, bool> Match_ValueIsUploadSession = (string x) => x.Equals("uploadSession", StringComparison.OrdinalIgnoreCase);

	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		LinkedListNode<string> linkedListNode = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsCreateUploadSession);
		if (linkedListNode != null)
		{
			TranslateCreateUploadSession(state, linkedListNode);
		}
		LinkedListNode<string> linkedListNode2 = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsCreateSession, PathTranslationStep.Match_BeginsWithGetByIdThenPath, PathTranslationStep.Match_IsItems);
		if (linkedListNode2 != null)
		{
			TranslateCreateSessionByIdThenPath(state, linkedListNode2);
			return;
		}
		LinkedListNode<string> linkedListNode3 = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsCreateSession, PathTranslationStep.Match_BeginsWithGetByIdThenPath, PathTranslationStep.Match_ValueIsSpecial);
		if (linkedListNode3 != null)
		{
			TranslateCreateSessionByIdThenPathForSpecial(state, linkedListNode3);
			return;
		}
		LinkedListNode<string> linkedListNode4 = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsCreateSession, PathTranslationStep.Match_BeginsWithGetByPath, PathTranslationStep.Match_IsItems);
		if (linkedListNode4 != null)
		{
			TranslateCreateSessionByPath(state, linkedListNode4);
			return;
		}
		LinkedListNode<string> linkedListNode5 = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsCreateSession, PathTranslationStep.Match_BeginsWithGetByRelativePath);
		if (linkedListNode5 != null)
		{
			LinkedListNode<string> previous = linkedListNode5.Previous;
			state.Segments.Remove(previous);
			linkedListNode5.Value = linkedListNode5.Value + "(path=" + PathTranslationStep.ExtractUnnamedParameterFromFunctionCall(previous.Value) + ")";
			return;
		}
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.AppDataKillSwitch, "02/27/2018", "AppDataKillSwitch"))
		{
			LinkedListNode<string> linkedListNode6 = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsCreateSession, PathTranslationStep.Match_BeginsWithGetByRelativePath, PathTranslationStep.Match_IsAppData);
			if (linkedListNode6 != null)
			{
				TranslateAppDataCreateSessionByRelativePath(state, linkedListNode6);
				return;
			}
		}
		LinkedListNode<string> linkedListNode7 = PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, Match_ValueIsUploadSession);
		if (linkedListNode7 != null)
		{
			TranslateUploadSession(state, linkedListNode7);
		}
	}

	private static void TranslateCreateSessionByIdThenPath(PathTranslatorState state, LinkedListNode<string> createSessionByIdThenPathSegmentNode)
	{
		LinkedListNode<string> previous = createSessionByIdThenPathSegmentNode.Previous;
		string text = PathTranslationStep.ExtractIdFromGetByIdThenPath(previous.Value);
		string text2 = PathTranslationStep.ExtractPathFromGetByIdThenPath(previous.Value);
		previous.Previous.Value = "items('root')";
		state.Segments.Remove(previous);
		string value = createSessionByIdThenPathSegmentNode.Value;
		createSessionByIdThenPathSegmentNode.Value = value + "(id=" + text + ",path=" + text2 + ")";
	}

	private static void TranslateCreateSessionByIdThenPathForSpecial(PathTranslatorState state, LinkedListNode<string> createSessionByIdThenPathForSpecialSegmentNode)
	{
		LinkedListNode<string> previous = createSessionByIdThenPathForSpecialSegmentNode.Previous;
		string text = PathTranslationStep.ExtractIdFromGetByIdThenPath(previous.Value);
		string text2 = PathTranslationStep.ExtractPathFromGetByIdThenPath(previous.Value);
		previous.Previous.Value = "special(" + text + ")";
		state.Segments.Remove(previous);
		createSessionByIdThenPathForSpecialSegmentNode.Value = createSessionByIdThenPathForSpecialSegmentNode.Value + "(path=" + text2 + ")";
	}

	private static void TranslateAppDataCreateSessionByRelativePath(PathTranslatorState state, LinkedListNode<string> createSessionByRelativePathSegmentNode)
	{
		LinkedListNode<string> previous = createSessionByRelativePathSegmentNode.Previous;
		string text = PathTranslationStep.ExtractUnnamedParameterFromFunctionCall(previous.Value);
		state.Segments.Remove(previous);
		createSessionByRelativePathSegmentNode.Value = createSessionByRelativePathSegmentNode.Value + "(path=" + text + ")";
	}

	private static void TranslateCreateSessionByPath(PathTranslatorState state, LinkedListNode<string> createSessionByPathSegmentNode)
	{
		LinkedListNode<string> previous = createSessionByPathSegmentNode.Previous;
		string text = PathTranslationStep.ExtractUnnamedParameterFromFunctionCall(previous.Value);
		previous.Previous.Value = "items('root')";
		state.Segments.Remove(previous);
		createSessionByPathSegmentNode.Value = createSessionByPathSegmentNode.Value + "(path=" + text + ")";
	}

	private static void TranslateCreateUploadSession(PathTranslatorState state, LinkedListNode<string> createUploadSessionSegmentNode)
	{
		createUploadSessionSegmentNode.Value = createUploadSessionSegmentNode.Value.Replace("createUploadSession", "createSession");
	}

	private static void TranslateUploadSession(PathTranslatorState state, LinkedListNode<string> uploadSessionByPathSegmentNode)
	{
		if (state.HttpMethod == "GET")
		{
			uploadSessionByPathSegmentNode.Value = "getUploadStatus(guid=" + PathTranslationStep.GetParameterValueFromQueryString(state, "guid") + ",path=" + PathTranslationStep.GetParameterValueFromQueryString(state, "path") + ")";
			return;
		}
		bool flag = !FeatureHelper.Instance.IsKilled(FileServiceConstants.AllowDeferredCommitKillSwitch, "04/04/2018", "AllowDeferredCommitKillSwitch");
		string text = null;
		if (state.HttpMethod == "DELETE")
		{
			text = "DELETE";
		}
		else if (state.HttpMethod == "PUT")
		{
			text = "PUT";
		}
		else
		{
			if (!flag || !(state.HttpMethod == "POST"))
			{
				throw new NotSupportedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "This api only supports Get/Delete/Put/Post");
			}
			text = "POST";
		}
		state.HttpMethod = "POST";
		string text2;
		try
		{
			text2 = state.Headers["Content-Range"];
		}
		catch (KeyNotFoundException)
		{
			text2 = string.Empty;
		}
		if (flag)
		{
			bool flag2 = PathTranslationStep.GetParameterValueFromQueryString(state, "dc")?.Equals("'1'", StringComparison.OrdinalIgnoreCase) ?? false;
			object value = uploadSessionByPathSegmentNode.Value;
			uploadSessionByPathSegmentNode.Value = string.Concat(value, "(guid=", PathTranslationStep.GetParameterValueFromQueryString(state, "guid"), ",path=", PathTranslationStep.GetParameterValueFromQueryString(state, "path"), ",overwrite=", PathTranslationStep.GetParameterValueFromQueryString(state, "overwrite"), ",rename=", PathTranslationStep.GetParameterValueFromQueryString(state, "rename"), ",requestType='", text, "',contentRange='", text2, "',deferCommit='", flag2, "')");
		}
		else
		{
			string value2 = uploadSessionByPathSegmentNode.Value;
			uploadSessionByPathSegmentNode.Value = value2 + "(guid=" + PathTranslationStep.GetParameterValueFromQueryString(state, "guid") + ",path=" + PathTranslationStep.GetParameterValueFromQueryString(state, "path") + ",overwrite=" + PathTranslationStep.GetParameterValueFromQueryString(state, "overwrite") + ",rename=" + PathTranslationStep.GetParameterValueFromQueryString(state, "rename") + ",requestType='" + text + "',contentRange='" + text2 + "')";
		}
	}
}
