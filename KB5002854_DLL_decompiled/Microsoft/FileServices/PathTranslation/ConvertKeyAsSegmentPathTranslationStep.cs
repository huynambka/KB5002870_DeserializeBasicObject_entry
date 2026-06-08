using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.PathTranslation;

internal class ConvertKeyAsSegmentPathTranslationStep : PathTranslationStep
{
	private const string GuidRegex = "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";

	private const string CompactGuidRegex = "[0-9a-fA-F]{8}[0-9a-fA-F]{4}[0-9a-fA-F]{4}[0-9a-fA-F]{4}[0-9a-fA-F]{12}";

	private static readonly Regex CustomThumbnailsPattern = new Regex("^c[0-9]+x[0-9]+(_[a-z]*)*$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex DrivesIdentifierPattern = new Regex("^(b![a-zA-Z0-9\\-_]{64}|[A-Z0-9]{2}[A-Z2-7]{32})$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex GuidIdentifierPattern = new Regex("^([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}|[0-9a-fA-F]{8}[0-9a-fA-F]{4}[0-9a-fA-F]{4}[0-9a-fA-F]{4}[0-9a-fA-F]{12})$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex IntegerIdentifierPattern = new Regex("^[0-9]+$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex ItemsIdentifierPattern = new Regex("^([A-Z0-9]{2}[A-Z2-7]{32}|root)$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex OldDrivesIdentifierPattern = new Regex("^([a-zA-Z0-9\\-_]{147}|[A-Z0-9]{2}[A-Z2-7]{32})$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex SiteIdentifierPattern = new Regex("^[a-zA-Z0-9\\.\\-]*(,([0-9a-fA-F]{8}[0-9a-fA-F]{4}[0-9a-fA-F]{4}[0-9a-fA-F]{4}[0-9a-fA-F]{12}|[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}))*$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex ThumbnailsIdentifierPattern = new Regex("^\\d+$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex PermissionsIdentifierPattern = new Regex("^.+$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex AlphaNumericIdentifierPattern = new Regex("^\\w+$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex SubscriptionIdentifierPattern = new Regex("^(push_.*)|^(email_.*)|[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex ItemVersionIdentifierPattern = new Regex("^(published|checkout|draft|current|[0-9]+\\.[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Func<string, bool> Match_BeginsWithThumbnails = (string x) => x.StartsWith("thumbnails(", StringComparison.OrdinalIgnoreCase);

	private static readonly Func<string, bool> Match_IsCustomThumbnailId = (string x) => CustomThumbnailsPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsGuidId = (string x) => GuidIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsItemsId = (string x) => GuidIdentifierPattern.IsMatch(x) || IntegerIdentifierPattern.IsMatch(x) || ItemsIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsSiteId = (string x) => PathTranslationStep.Match_IsRoot(x) || SiteIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsThumbnailsId = (string x) => ThumbnailsIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsPermissionsId = (string x) => PermissionsIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsAlphaNumericId = (string x) => AlphaNumericIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsSubscriptionId = (string x) => SubscriptionIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsItemVersionId = (string x) => ItemVersionIdentifierPattern.IsMatch(x);

	private static readonly Func<string, bool> Match_IsItemStreamId = (string x) => FileItemStreamHelper.ItemStreamIdentifierPattern.IsMatch(x);

	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		CollapseKeyAsSegment(state, PathTranslationStep.Match_IsDrives, PathTranslationStep.Match_True);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_IsShares, PathTranslationStep.Match_True);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_IsItems, Match_IsItemsId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsThumbnails, Match_IsThumbnailsId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsPermissions, Match_IsPermissionsId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsSpecial, Match_IsAlphaNumericId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsSubscriptions, Match_IsSubscriptionId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsVersions, Match_IsItemVersionId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsStreams, PathTranslationStep.Match_True);
		CollapseKeyAsSegment(state, 2, PathTranslationStep.Match_ValueIsSites, Match_IsSiteId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsLists, PathTranslationStep.Match_True);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_IsTrackedItems, Match_IsItemsId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsApps, Match_IsGuidId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsActions, Match_IsAlphaNumericId);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsColumns, PathTranslationStep.Match_True);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsColumnLinks, PathTranslationStep.Match_True);
		CollapseKeyAsSegment(state, PathTranslationStep.Match_ValueIsContentTypes, PathTranslationStep.Match_True);
		LinkedListNode<string> linkedListNode = PathTranslationStep.FindSegments(state.Segments.First, Match_BeginsWithThumbnails, Match_IsCustomThumbnailId);
		if (linkedListNode != null && linkedListNode.Next != null)
		{
			linkedListNode.Next.Value = "getCustomThumbnail(" + ODataUtility.EncodeLiteral(linkedListNode.Next.Value) + ")";
		}
	}

	private static void CollapseKeyAsSegment(PathTranslatorState state, params Func<string, bool>[] criteria)
	{
		CollapseKeyAsSegment(state, 1, criteria);
	}

	private static void CollapseKeyAsSegment(PathTranslatorState state, int maxNumReplacements, params Func<string, bool>[] criteria)
	{
		for (int i = 0; i < maxNumReplacements; i++)
		{
			LinkedListNode<string> linkedListNode = PathTranslationStep.FindSegments(state.Segments.First, criteria);
			if (linkedListNode == null)
			{
				break;
			}
			linkedListNode.Value = linkedListNode.Value + "(" + ODataUtility.EncodeLiteral(linkedListNode.Next.Value) + ")";
			state.Segments.Remove(linkedListNode.Next);
		}
	}
}
