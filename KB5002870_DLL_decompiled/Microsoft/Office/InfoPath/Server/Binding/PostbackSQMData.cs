using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class PostbackSQMData
{
	private static int _nrOfSubmits;

	private static int _counterForSqmTimeLoadToFirstPostBack;

	private static int _counterForSqmCountEventLogEvents;

	internal static Dictionary<PostbackReason, Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>> PostbackInfoMapping = CreatePostbackInfoMapping();

	internal static Dictionary<PostbackReason, SQMDP> PostbackReasonMapping = CreatePostbackReasonMapping();

	private static SqmBucketData<SQMDP>[] BucketPostbacks = new SqmBucketData<SQMDP>[5]
	{
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSWITH1_2POSTBACKS, 1uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSWITH3_5POSTBACKS, 3uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSWITH6_10POSTBACKS, 6uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSWITH11_20POSTBACKS, 11uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSSESSIONSWITHMORETHAN20POSTBACKS, 21uL)
	};

	private static Dictionary<PostbackReason, Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>> CreatePostbackInfoMapping()
	{
		Dictionary<PostbackReason, Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>> dictionary = new Dictionary<PostbackReason, Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>>(EnumComparer.IntValue(PostbackReason.Default));
		dictionary.Add(PostbackReason.Default, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.IDS_Null, XPathAnalysisSQMData.AnalysisType.ViewXPath, 0));
		dictionary.Add(PostbackReason.InnerNodeExpression, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInnerNodeExpression, XPathAnalysisSQMData.AnalysisType.ViewXPath, 29));
		dictionary.Add(PostbackReason.MultipleBinding, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonMultipleBinding, XPathAnalysisSQMData.AnalysisType.DataXPath, 9));
		dictionary.Add(PostbackReason.MultipleBindingParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonMultipleBindingParent, XPathAnalysisSQMData.AnalysisType.DataXPath, 9));
		dictionary.Add(PostbackReason.MultipleBindingSection, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.SnippetRoundtripFixedSectionMessage, XPathAnalysisSQMData.AnalysisType.DataXPath, 9));
		dictionary.Add(PostbackReason.MultipleBindingSectionChildren, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.SnippetRoundtripSectionWithDuplicateControlsMessage, XPathAnalysisSQMData.AnalysisType.DataXPath, 9));
		dictionary.Add(PostbackReason.MultipleBindingSectionRoot, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.SnippetRoundtripSectionBoundToRootMessage, XPathAnalysisSQMData.AnalysisType.DataXPath, 9));
		dictionary.Add(PostbackReason.RulesButton, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.SnippetRoundtripRulesButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 22));
		dictionary.Add(PostbackReason.ComplexMultipleBinding, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonComplexMultipleBinding, XPathAnalysisSQMData.AnalysisType.DataXPath, 15));
		dictionary.Add(PostbackReason.ComplexMultipleBindingAncestor, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonComplexMultipleBindingAncestor, XPathAnalysisSQMData.AnalysisType.DataXPath, 15));
		dictionary.Add(PostbackReason.ListBinding, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonListBinding, XPathAnalysisSQMData.AnalysisType.DataXPath, 16));
		dictionary.Add(PostbackReason.ListBindingParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonListBindingParent, XPathAnalysisSQMData.AnalysisType.DataXPath, 16));
		dictionary.Add(PostbackReason.BigFragment, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonBigFragment, XPathAnalysisSQMData.AnalysisType.DataXPath, 19));
		dictionary.Add(PostbackReason.UnsupportedTarget, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedTarget, XPathAnalysisSQMData.AnalysisType.Sources, 0));
		dictionary.Add(PostbackReason.PartialTarget, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonPartialTarget, XPathAnalysisSQMData.AnalysisType.Sources, 0));
		dictionary.Add(PostbackReason.PartialTargetNoExpression, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonPartialTargetNoExpression, XPathAnalysisSQMData.AnalysisType.Sources, 0));
		dictionary.Add(PostbackReason.PartialTargetParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonPartialTargetParent, XPathAnalysisSQMData.AnalysisType.Sources, 0));
		dictionary.Add(PostbackReason.TargetOfUnsupportedExpression, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonTargetOfUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Sources, 0));
		dictionary.Add(PostbackReason.TargetParentOfUnsupportedExpression, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonTargetParentOfUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Sources, 0));
		dictionary.Add(PostbackReason.NotAllSourcesAreInSnippet, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Sources, 1));
		dictionary.Add(PostbackReason.NotAllSourcesAreSimplePaths, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Sources, 2));
		dictionary.Add(PostbackReason.ExpressionContainingInnerNodes, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonExpressionContainingInnerNodes, XPathAnalysisSQMData.AnalysisType.ViewXPath, 26));
		dictionary.Add(PostbackReason.ExpressionWithOtherFunctions, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 2));
		dictionary.Add(PostbackReason.ExpressionFilterNonAxis, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 3));
		dictionary.Add(PostbackReason.ExpressionMultipleContexts, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 4));
		dictionary.Add(PostbackReason.ExpressionComplexNotInView, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 5));
		dictionary.Add(PostbackReason.ExpressionComplexNoFilter, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 6));
		dictionary.Add(PostbackReason.ExpressionUnrecognizedExtensionFunction, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 7));
		dictionary.Add(PostbackReason.ExpressionFunctionNotSupportedOnClient, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 8));
		dictionary.Add(PostbackReason.ExpressionUnsupportedNestedEval, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnsupportedExpression, XPathAnalysisSQMData.AnalysisType.Expression, 9));
		dictionary.Add(PostbackReason.ExpressionPositionBasedFilters, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonPositionFilter, XPathAnalysisSQMData.AnalysisType.Expression, 10));
		dictionary.Add(PostbackReason.OutOfContextBinding, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonOutOfContextBinding, XPathAnalysisSQMData.AnalysisType.DataXPath, 11));
		dictionary.Add(PostbackReason.OutOfContextParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonOutOfContextParent, XPathAnalysisSQMData.AnalysisType.DataXPath, 11));
		dictionary.Add(PostbackReason.UnprocessedPath, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonUnprocessedPath, XPathAnalysisSQMData.AnalysisType.DataXPath, 12));
		dictionary.Add(PostbackReason.ButtonFormCode, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonServerActionButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 24));
		dictionary.Add(PostbackReason.ButtonNewRecord, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonServerActionButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 25));
		dictionary.Add(PostbackReason.ButtonQuery, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonServerActionButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 26));
		dictionary.Add(PostbackReason.ButtonRefresh, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonServerActionButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 27));
		dictionary.Add(PostbackReason.ButtonSubmit, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonServerActionButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 28));
		dictionary.Add(PostbackReason.ButtonUpdateForm, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonServerActionButton, XPathAnalysisSQMData.AnalysisType.DataXPath, 29));
		dictionary.Add(PostbackReason.KeyOrKeyRef, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonKeyOrKeyRef, XPathAnalysisSQMData.AnalysisType.DataXPath, 14));
		dictionary.Add(PostbackReason.NonGregorianDateFormatting, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonNonGregorianDateFormatting, XPathAnalysisSQMData.AnalysisType.ViewXPath, 30));
		dictionary.Add(PostbackReason.NoSchemaType, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonNoSchemaType, XPathAnalysisSQMData.AnalysisType.ViewXPath, 1));
		dictionary.Add(PostbackReason.ChildAxisIsNotElement, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 2));
		dictionary.Add(PostbackReason.ChildOrAttributeAxisHasEmptyName, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 3));
		dictionary.Add(PostbackReason.SelfIsNotAll, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonGenericBadXPath, XPathAnalysisSQMData.AnalysisType.ViewXPath, 4));
		dictionary.Add(PostbackReason.SelfHasNoParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonNoParent, XPathAnalysisSQMData.AnalysisType.ViewXPath, 5));
		dictionary.Add(PostbackReason.ParentIsNotAll, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonGenericBadXPath, XPathAnalysisSQMData.AnalysisType.ViewXPath, 6));
		dictionary.Add(PostbackReason.ParentHasNoParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonNoParent, XPathAnalysisSQMData.AnalysisType.ViewXPath, 7));
		dictionary.Add(PostbackReason.ParentHasNoGrandParent, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonNoParent, XPathAnalysisSQMData.AnalysisType.ViewXPath, 8));
		dictionary.Add(PostbackReason.UnsupportedAxisNone, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 16));
		dictionary.Add(PostbackReason.UnsupportedAxisAncestor, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 9));
		dictionary.Add(PostbackReason.UnsupportedAxisAncestorOrSelf, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 10));
		dictionary.Add(PostbackReason.UnsupportedAxisDescendant, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 11));
		dictionary.Add(PostbackReason.UnsupportedAxisDescendantOrSelf, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 12));
		dictionary.Add(PostbackReason.UnsupportedAxisFollowing, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 13));
		dictionary.Add(PostbackReason.UnsupportedAxisFollowingSibling, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 14));
		dictionary.Add(PostbackReason.UnsupportedAxisNamespace, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 15));
		dictionary.Add(PostbackReason.UnsupportedAxisPreceding, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 17));
		dictionary.Add(PostbackReason.UnsupportedAxisPrecedingSibling, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonInvalidAxis, XPathAnalysisSQMData.AnalysisType.ViewXPath, 18));
		dictionary.Add(PostbackReason.UnsupportedFunction, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonGenericBadXPath, XPathAnalysisSQMData.AnalysisType.ViewXPath, 27));
		dictionary.Add(PostbackReason.RootAppearsMoreThanOnce, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonGenericBadXPath, XPathAnalysisSQMData.AnalysisType.ViewXPath, 19));
		dictionary.Add(PostbackReason.UnsupportedAstNode, new Tuple3<InfoPathResourceManager.Ids, XPathAnalysisSQMData.AnalysisType, int>(InfoPathResourceManager.Ids.RoundtripReasonGenericBadXPath, XPathAnalysisSQMData.AnalysisType.ViewXPath, 28));
		return dictionary;
	}

	private static Dictionary<PostbackReason, SQMDP> CreatePostbackReasonMapping()
	{
		Dictionary<PostbackReason, SQMDP> dictionary = new Dictionary<PostbackReason, SQMDP>(EnumComparer.IntValue(PostbackReason.Default));
		dictionary.Add(PostbackReason.Default, (SQMDP)0);
		dictionary.Add(PostbackReason.DatatypeValidityUnknown, SQMDP.DATAID_IPFSPOSTBACKCAUSE_DATATYPEVALIDITYUNKNOWN);
		dictionary.Add(PostbackReason.CustomControlPostback, SQMDP.DATAID_IPFSPOSTBACKCAUSE_CONTACTPICKER);
		dictionary.Add(PostbackReason.RemoveSignature, SQMDP.DATAID_IPFSPOSTBACKCAUSE_DISIGRELATED);
		dictionary.Add(PostbackReason.RichTextNonIE, SQMDP.DATAID_IPFSPOSTBACKCAUSE_RICHTEXT);
		dictionary.Add(PostbackReason.NoButton, SQMDP.DATAID_IPFSPOSTBACKCAUSE_CLOSEDOC);
		dictionary.Add(PostbackReason.ToShowDialog, SQMDP.DATAID_IPFSPOSTBACKCAUSE_DIALOG);
		dictionary.Add(PostbackReason.ViewSnippetSync, SQMDP.DATAID_IPFSPOSTBACKCAUSE_NAVIGATION);
		dictionary.Add(PostbackReason.PreSubmitActions, SQMDP.DATAID_IPFSPOSTBACKCAUSE_SUBMIT);
		dictionary.Add(PostbackReason.Save, SQMDP.DATAID_IPFSPOSTBACKCAUSE_SAVEDOC);
		dictionary.Add(PostbackReason.SaveAs, SQMDP.DATAID_IPFSPOSTBACKCAUSE_SAVEDOC);
		dictionary.Add(PostbackReason.Close, SQMDP.DATAID_IPFSPOSTBACKCAUSE_CLOSEDOC);
		dictionary.Add(PostbackReason.PrePrint, SQMDP.DATAID_IPFSPOSTBACKCAUSE_PRINTDIRTYVIEW);
		dictionary.Add(PostbackReason.SwitchView, SQMDP.DATAID_IPFSPOSTBACKCAUSE_VIEWSWITCH);
		dictionary.Add(PostbackReason.StartNewForm, SQMDP.DATAID_IPFSPOSTBACKCAUSE_OPENNEWDOC);
		dictionary.Add(PostbackReason.SignatureComplete, SQMDP.DATAID_IPFSPOSTBACKCAUSE_DISIGRELATED);
		dictionary.Add(PostbackReason.RefreshForSignatures, SQMDP.DATAID_IPFSPOSTBACKCAUSE_DISIGRELATED);
		dictionary.Add(PostbackReason.RefreshBeforeSubmit, SQMDP.DATAID_IPFSPOSTBACKCAUSE_SUBMIT);
		dictionary.Add(PostbackReason.EnsureFormState, SQMDP.DATAID_IPFSPOSTBACKCAUSE_NAVIGATION);
		dictionary.Add(PostbackReason.QueryRule, SQMDP.DATAID_IPFSPOSTBACKCAUSE_QUERY);
		dictionary.Add(PostbackReason.SubmitRule, SQMDP.DATAID_IPFSPOSTBACKCAUSE_SUBMIT);
		dictionary.Add(PostbackReason.CloseDocRule, SQMDP.DATAID_IPFSPOSTBACKCAUSE_CLOSEDOC);
		dictionary.Add(PostbackReason.SwitchViewRule, SQMDP.DATAID_IPFSPOSTBACKCAUSE_VIEWSWITCH);
		dictionary.Add(PostbackReason.ToolbarUpdateForm, SQMDP.DATAID_IPFSPOSTBACKCAUSE_TOOLBARUPDATEFORM);
		dictionary.Add(PostbackReason.BrowserBack, SQMDP.DATAID_IPFSPOSTBACKCAUSE_BROWSERBACK);
		dictionary.Add(PostbackReason.MissingSentinelCookie, SQMDP.DATAID_IPFSPOSTBACKCAUSE_MISSINGSENTINELCOOKIE);
		dictionary.Add(PostbackReason.MultipleBinding, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_MULTIPLEBINDING);
		dictionary.Add(PostbackReason.MultipleBindingParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_MULTIPLEBINDING);
		dictionary.Add(PostbackReason.MultipleBindingSection, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_MULTIPLEBINDING);
		dictionary.Add(PostbackReason.MultipleBindingSectionChildren, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_MULTIPLEBINDING);
		dictionary.Add(PostbackReason.MultipleBindingSectionRoot, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_MULTIPLEBINDINGROOT);
		dictionary.Add(PostbackReason.RulesButton, SQMDP.DATAID_IPFSPOSTBACKRELATEDCAUSE_RULESBUTTON);
		dictionary.Add(PostbackReason.ComplexMultipleBinding, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_ADVANCEDMULTIPLEBINDING);
		dictionary.Add(PostbackReason.ComplexMultipleBindingAncestor, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_ADVANCEDMULTIPLEBINDING);
		dictionary.Add(PostbackReason.BigFragment, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BIGFRAGMENTWITHPOTENTIALSIDEEFFECTS);
		dictionary.Add(PostbackReason.ListBinding, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_LISTBOX_DROPDOWNCOULDNOTPROPERLYLOCATECONTEXT);
		dictionary.Add(PostbackReason.ListBindingParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_LISTBOX_DROPDOWNCOULDNOTPROPERLYLOCATECONTEXT);
		dictionary.Add(PostbackReason.OutOfContextBinding, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_OUTOFCONTEXT);
		dictionary.Add(PostbackReason.OutOfContextParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_OUTOFCONTEXT);
		dictionary.Add(PostbackReason.UnprocessedPath, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNPROCESSEDPATHS);
		dictionary.Add(PostbackReason.ButtonFormCode, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUTTONFORMCODE);
		dictionary.Add(PostbackReason.ButtonNewRecord, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUTTONNEWRECORD);
		dictionary.Add(PostbackReason.ButtonQuery, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUTTONQUERY);
		dictionary.Add(PostbackReason.ButtonRefresh, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUTTONREFRESH);
		dictionary.Add(PostbackReason.ButtonSubmit, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUTTONSUBMIT);
		dictionary.Add(PostbackReason.ButtonUpdateForm, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_BUTTONUPDATEFORM);
		dictionary.Add(PostbackReason.KeyOrKeyRef, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_KEYORKEYREFCONSTRAINT);
		dictionary.Add(PostbackReason.NonGregorianDateFormatting, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_NONGREGORIANDATE);
		dictionary.Add(PostbackReason.UnsupportedTarget, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_COULDNOTLOCATECALCULATIONTARGET);
		dictionary.Add(PostbackReason.PartialTarget, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_PARTIALTARGET);
		dictionary.Add(PostbackReason.PartialTargetNoExpression, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_PARTIALTARGETNOEXPRESSION);
		dictionary.Add(PostbackReason.PartialTargetParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_PARTIALTARGETPARENT);
		dictionary.Add(PostbackReason.TargetOfUnsupportedExpression, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_TARGETFORUNSUPPORTEDEXPRESSION);
		dictionary.Add(PostbackReason.TargetParentOfUnsupportedExpression, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_TARGETPARENTFORUNSUPPORTEDEXPRESSION);
		dictionary.Add(PostbackReason.NotAllSourcesAreInSnippet, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_SOURCESARENOTINSCHEMA);
		dictionary.Add(PostbackReason.NotAllSourcesAreSimplePaths, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_NOTALLSOURCESARESIMPLEXPATHS);
		dictionary.Add(PostbackReason.ExpressionCannotRunOnClient, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_COULDNOTGENERATEEXPRESSION);
		dictionary.Add(PostbackReason.NoSchemaType, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_NOSCHEMATYPE);
		dictionary.Add(PostbackReason.ChildAxisIsNotElement, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_CHILDAXISISNOTELEMENT);
		dictionary.Add(PostbackReason.ChildOrAttributeAxisHasEmptyName, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_CHILDAXISISNOTELEMENT);
		dictionary.Add(PostbackReason.SelfIsNotAll, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_SELFISNOTALL);
		dictionary.Add(PostbackReason.SelfHasNoParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_SELFHASNOPARENT);
		dictionary.Add(PostbackReason.ParentIsNotAll, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_PARENTISNOTALL);
		dictionary.Add(PostbackReason.ParentHasNoParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_PARENTHASNOPARENT);
		dictionary.Add(PostbackReason.ParentHasNoGrandParent, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_PARENTHASNOGRANDPARENT);
		dictionary.Add(PostbackReason.UnsupportedAxisNone, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisAncestor, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisAncestorOrSelf, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisDescendant, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisDescendantOrSelf, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisFollowing, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisFollowingSibling, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisNamespace, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisPreceding, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedAxisPrecedingSibling, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDAXIS);
		dictionary.Add(PostbackReason.UnsupportedFunction, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_COULDNOTRESOLVEFUNCTION);
		dictionary.Add(PostbackReason.RootAppearsMoreThanOnce, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_VIEWXPATHTYPE_ROOTAPPEARSMORETHANONCE);
		dictionary.Add(PostbackReason.UnsupportedAstNode, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNEXPECTEDTYPEOFASTNODE);
		dictionary.Add(PostbackReason.ExpressionContainingInnerNodes, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_EXPRESSIONCONTAININGINNERNODES);
		dictionary.Add(PostbackReason.ExpressionWithOtherFunctions, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_NODESETFUNCTION);
		dictionary.Add(PostbackReason.ExpressionFilterNonAxis, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_FILTERSNON_AXISINPUTS);
		dictionary.Add(PostbackReason.ExpressionMultipleContexts, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_FILTERSMULTIPLECONTEXTS);
		dictionary.Add(PostbackReason.ExpressionComplexNotInView, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_COMPLEXFILTERREFNOTINVIEW);
		dictionary.Add(PostbackReason.ExpressionComplexNoFilter, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_COMPLEXSCENARIONOFILTER);
		dictionary.Add(PostbackReason.ExpressionUnrecognizedExtensionFunction, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNRECOGNIZEDEXTENSIONFUNCTION);
		dictionary.Add(PostbackReason.ExpressionFunctionNotSupportedOnClient, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_EXTENSIONFUNCTIONNOTSUPPORTEDONCLIENT);
		dictionary.Add(PostbackReason.ExpressionUnsupportedNestedEval, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_UNSUPPORTEDNESTEDEXPRESSIONEVAL);
		dictionary.Add(PostbackReason.ExpressionPositionBasedFilters, SQMDP.DATAID_IPFSPOSTBACKCSARELATEDCAUSE_POSITIONBASEDFILTERS);
		dictionary.Add(PostbackReason.DesignerSpecifiedAlways, SQMDP.DATAID_IPFSPOSTBACKCAUSE_USERSPECIFIEDALWAYSROUNDTRIP);
		return dictionary;
	}

	internal static void ProcessPostbackSqm(EventLog eventLog)
	{
		PostbackReason postbackReason = eventLog.StartEntry.PostbackReason;
		if (PostbackReasonMapping.TryGetValue(postbackReason, out var value) && value != 0)
		{
			InfoPathSqm.IncrementOne(value);
		}
		switch (eventLog.StartEntry.PostbackType)
		{
		case PostbackType.Other:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKCAUSE_OTHER);
			break;
		case PostbackType.Leaf:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKCAUSE_CSARELATEDLEAF);
			break;
		case PostbackType.StructuralInsert:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKCAUSE_CSARELATEDSTRUCTUREDINSERT);
			break;
		case PostbackType.StructuralDelete:
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSPOSTBACKCAUSE_CSARELATEDSTRUCTUREDDELETE);
			break;
		}
		RecordTimeLoadToFirstPostBack(eventLog);
		RecordCountEventLogEvents(eventLog);
	}

	private static void RecordTimeLoadToFirstPostBack(EventLog eventLog)
	{
		if (eventLog.StartEntry.EventLogId == 0)
		{
			int num = Interlocked.CompareExchange(ref _counterForSqmTimeLoadToFirstPostBack, 0, 10);
			if (num == 10)
			{
				uint value = Convert.ToUInt32((DateTime.UtcNow - eventLog.StartEntry.TimeOfCreation).TotalMilliseconds / 100.0);
				InfoPathSqm.SetStreamParameters(SQMDP.DATAID_IPFSTIMELOADTOFIRSTPOSTBACK, 250u, preAllocMax: true, 1, SQM.StreamType.Static);
				InfoPathSqm.AddToStream(SQMDP.DATAID_IPFSTIMELOADTOFIRSTPOSTBACK, value);
			}
			Interlocked.Increment(ref _counterForSqmTimeLoadToFirstPostBack);
		}
	}

	private static void RecordCountEventLogEvents(EventLog eventLog)
	{
		int num = Interlocked.CompareExchange(ref _counterForSqmCountEventLogEvents, 0, 10);
		if (num == 10)
		{
			InfoPathSqm.SetStreamParameters(SQMDP.DATAID_IPFSCOUNTEVENTLOGEVENTS, 250u, preAllocMax: true, 1, SQM.StreamType.Static);
			InfoPathSqm.AddToStream(SQMDP.DATAID_IPFSCOUNTEVENTLOGEVENTS, (uint)(eventLog.Events.Count - 1));
		}
		Interlocked.Increment(ref _counterForSqmCountEventLogEvents);
	}

	internal static void OnDocumentEditingSessionBegin()
	{
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSOPENED);
	}

	internal static void OnDocumentEditingSessionEnd(int numberOfPostbacks)
	{
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSCOMPLETED);
		InfoPathSqm.IncrementBucketCounter(BucketPostbacks, (ulong)numberOfPostbacks);
	}

	internal static void OnSubmit(DateTime _dateTimeOfCreation)
	{
		int num = Interlocked.CompareExchange(ref _nrOfSubmits, 0, 10);
		if (num == 10)
		{
			uint value = Convert.ToUInt32((DateTime.UtcNow - _dateTimeOfCreation).TotalMilliseconds / 100.0);
			InfoPathSqm.SetStreamParameters(SQMDP.DATAID_IPFSTIMEEDITINGSESSION, 250u, preAllocMax: true, 1, SQM.StreamType.Static);
			InfoPathSqm.AddToStream(SQMDP.DATAID_IPFSTIMEEDITINGSESSION, value);
		}
		Interlocked.Increment(ref _nrOfSubmits);
	}
}
