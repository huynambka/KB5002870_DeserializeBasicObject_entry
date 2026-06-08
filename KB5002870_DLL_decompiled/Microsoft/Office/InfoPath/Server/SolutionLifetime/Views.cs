using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Views : Dictionary<string, View>, ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private View _defaultView;

	private View[] _orderedItems;

	private View[] _clientOnlyViews;

	private static SqmBucketData<SQMDP>[] _numberOfViewsSqmBuckets = new SqmBucketData<SQMDP>[5]
	{
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSNUMBEROFVIEWSBUCKET1, 1uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSNUMBEROFVIEWSBUCKET2, 2uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSNUMBEROFVIEWSBUCKET6, 6uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSNUMBEROFVIEWSBUCKET11, 11uL),
		new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSNUMBEROFVIEWSBUCKET20, 20uL)
	};

	internal View DefaultView
	{
		get
		{
			return _defaultView;
		}
		set
		{
			_defaultView = value;
		}
	}

	internal View this[int index] => _orderedItems[index];

	internal Views(Solution solution)
	{
		_solution = solution;
		_clientOnlyViews = new View[0];
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:views", solutionNamespaceManager);
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("xsf:view", solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			View view = new View(_solution);
			view.Parse(xPathNodeIterator.Current, solutionNamespaceManager, context);
			Add(view.Name, view);
		}
		string attribute = xPathNavigator.GetAttribute("default", string.Empty);
		_defaultView = base[attribute];
		CreateOrderedItems();
		InfoPathSqm.IncrementBucketCounter(_numberOfViewsSqmBuckets, (ulong)base.Count);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(this);
		writer.Write(_defaultView.Name);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		reader.ReadObjectMap(this, delegate(EnhancedBinaryReader innerReader, out View newObject)
		{
			newObject = new View(_solution);
			newObject.Deserialize(reader);
		});
		_defaultView = base[reader.ReadString()];
		CreateOrderedItems();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return ((ISolutionComponent)DefaultView).ViewIsImmutableForFirstRequest();
	}

	internal IEnumerator<View> GetDisplayableViewsEnumerator(bool alwaysIncludeDefaultView)
	{
		StringComparer comparer = StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true);
		SortedList<string, View> views = new SortedList<string, View>(this, comparer);
		foreach (View view in views.Values)
		{
			if (view.ShowMenuItem || (view.Name == DefaultView.Name && alwaysIncludeDefaultView))
			{
				yield return view;
			}
		}
	}

	internal IEnumerator<View> GetSortedAllViewsEnumerator()
	{
		StringComparer comparer = StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true);
		SortedList<string, View> views = new SortedList<string, View>(this, comparer);
		foreach (View view in views.Values)
		{
			if (view.Name == DefaultView.Name)
			{
				yield return view;
				break;
			}
		}
		foreach (View view2 in views.Values)
		{
			if (view2.Name != DefaultView.Name)
			{
				yield return view2;
			}
		}
	}

	internal int IndexOf(View view)
	{
		return Array.IndexOf(_orderedItems, view);
	}

	private void CreateOrderedItems()
	{
		_orderedItems = new View[base.Count];
		base.Values.CopyTo(_orderedItems, 0);
	}

	internal static List<string> SelectNonClientOnlyViews(XPathNavigator manifest, XmlNamespaceManager namespaceManager)
	{
		List<string> list = new List<string>();
		XPathNodeIterator xPathNodeIterator = manifest.Select("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:viewsExtension/xsf2:viewExtension/@ref[../@clientOnly='yes' and .=/xsf:xDocumentClass/xsf:views/xsf:view/@name]", namespaceManager);
		XPathNodeIterator xPathNodeIterator2 = manifest.Select("/xsf:xDocumentClass/xsf:views/xsf:view/@name", namespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator2)
		{
			bool flag = false;
			string value = item.Value;
			if (string.IsNullOrEmpty(value))
			{
				continue;
			}
			foreach (XPathNavigator item2 in xPathNodeIterator)
			{
				string value2 = item2.Value;
				if (!string.IsNullOrEmpty(value2) && value.Equals(value2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(value);
			}
		}
		return list;
	}

	internal void TrimClientOnlyViews()
	{
		List<View> list = new List<View>();
		foreach (View value in base.Values)
		{
			if (value.ClientOnly || value.DesignMode == DesignMode.Protected)
			{
				ULS.SendTraceTag(1831954790u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Skipping view {0} because it is clientonly or protected.", value.Name);
				list.Add(value);
			}
		}
		foreach (View item in list)
		{
			Remove(item.Name);
		}
		_orderedItems = null;
		CreateOrderedItems();
		if (!ContainsValue(_defaultView))
		{
			if (base.Count > 0)
			{
				_defaultView = this[0];
			}
			else
			{
				_solution.ConverterLog.Add(ConverterLogId.ConverterXsfNoServerView, ConverterLogLocation.NoInformation());
			}
		}
	}
}
