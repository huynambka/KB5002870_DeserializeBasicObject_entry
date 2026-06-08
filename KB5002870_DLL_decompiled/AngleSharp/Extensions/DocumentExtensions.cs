using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Html;
using AngleSharp.Network;
using AngleSharp.Services;

namespace AngleSharp.Extensions;

[DebuggerStepThrough]
internal static class DocumentExtensions
{
	public static void ForEachRange(this Document document, Predicate<Range> condition, Action<Range> action)
	{
		if (document == null)
		{
			return;
		}
		foreach (Range range in document.Ranges)
		{
			if (condition(range))
			{
				action(range);
			}
		}
	}

	public static void AdoptNode(this IDocument document, INode node)
	{
		if (!(node is Node node2))
		{
			throw new DomException(DomError.NotSupported);
		}
		if (node2.Parent != null)
		{
			node2.Parent.RemoveChild(node2, suppressObservers: false);
		}
		node2.Owner = document as Document;
	}

	public static void QueueTask(this Document document, Action action)
	{
		document.Loop.Enqueue(action);
	}

	public static void QueueMutation(this Document document, MutationRecord record)
	{
		if (document == null)
		{
			return;
		}
		MutationObserver[] array = document.Mutations.Observers.ToArray();
		if (array.Length == 0)
		{
			return;
		}
		IEnumerable<INode> inclusiveAncestors = record.Target.GetInclusiveAncestors();
		foreach (MutationObserver mutationObserver in array)
		{
			bool? flag = null;
			foreach (INode item in inclusiveAncestors)
			{
				MutationObserver.MutationOptions mutationOptions = mutationObserver.ResolveOptions(item);
				if (!mutationOptions.IsInvalid && (item == record.Target || mutationOptions.IsObservingSubtree) && (!record.IsAttribute || mutationOptions.IsObservingAttributes) && (!record.IsAttribute || mutationOptions.AttributeFilters == null || (mutationOptions.AttributeFilters.Contains(record.AttributeName) && record.AttributeNamespace == null)) && (!record.IsCharacterData || mutationOptions.IsObservingCharacterData) && (!record.IsChildList || mutationOptions.IsObservingChildNodes) && (!flag.HasValue || flag.Value))
				{
					flag = (record.IsAttribute && !mutationOptions.IsExaminingOldAttributeValue) || (record.IsCharacterData && !mutationOptions.IsExaminingOldCharacterData);
				}
			}
			if (flag.HasValue)
			{
				mutationObserver.Enqueue(record.Copy(flag.Value));
			}
		}
		document.PerformMicrotaskCheckpoint();
	}

	public static void AddTransientObserver(this Document document, INode node)
	{
		if (document == null)
		{
			return;
		}
		IEnumerable<INode> ancestors = node.GetAncestors();
		IEnumerable<MutationObserver> observers = document.Mutations.Observers;
		foreach (INode item in ancestors)
		{
			foreach (MutationObserver item2 in observers)
			{
				item2.AddTransient(item, node);
			}
		}
	}

	public static void ApplyManifest(this Document document)
	{
		if (document.IsInBrowsingContext && document.DocumentElement is IHtmlHtmlElement { Manifest: var manifest })
		{
			Predicate<string> predicate = (string str) => false;
			if (!string.IsNullOrEmpty(manifest))
			{
				predicate(manifest);
			}
		}
	}

	public static void PerformMicrotaskCheckpoint(this Document document)
	{
		document.Mutations.ScheduleCallback();
	}

	public static void ProvideStableState(this Document document)
	{
	}

	public static IEnumerable<Task> GetDownloads<T>(this Document document) where T : INode
	{
		IResourceLoader loader = document.Loader;
		if (loader == null)
		{
			return Enumerable.Empty<Task>();
		}
		return from m in loader.GetDownloads()
			where m.Originator != null && m.Originator is T
			select m.Task;
	}

	public static IEnumerable<Task> GetScriptDownloads(this Document document)
	{
		return document.GetDownloads<HtmlScriptElement>();
	}

	public static IEnumerable<Task> GetStyleSheetDownloads(this Document document)
	{
		return document.GetDownloads<HtmlLinkElement>();
	}

	public static async Task WaitForReadyAsync(this Document document)
	{
		await TaskEx.WhenAll(document.GetScriptDownloads().ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		await TaskEx.WhenAll(document.GetStyleSheetDownloads().ToArray()).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static IBrowsingContext GetTarget(this Document document, string target)
	{
		if (string.IsNullOrEmpty(target) || target.Is("_self"))
		{
			return document.Context;
		}
		if (target.Is("_parent"))
		{
			return document.Context.Parent ?? document.Context;
		}
		if (target.Is("_top"))
		{
			return document.Context;
		}
		return document.Options.FindContext(target);
	}

	public static IBrowsingContext CreateTarget(this Document document, string target)
	{
		Sandboxes security = Sandboxes.None;
		if (target.Is("_blank"))
		{
			return document.Options.NewContext(security);
		}
		return document.NewContext(target, security);
	}

	public static IBrowsingContext NewContext(this Document document, string name, Sandboxes security)
	{
		return document.Options.GetFactory<IContextFactory>().Create(document.Context, name, security);
	}

	public static IBrowsingContext NewChildContext(this Document document, Sandboxes security)
	{
		return document.NewContext(string.Empty, security);
	}

	public static void ReleaseStorageMutex(this Document document)
	{
	}
}
