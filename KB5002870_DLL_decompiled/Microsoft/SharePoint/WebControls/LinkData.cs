using System;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class LinkData
{
	public string Id { get; private set; }

	public int MenuGroupId { get; private set; }

	public int Sequence { get; private set; }

	public long SortKey { get; private set; }

	public string Text
	{
		get
		{
			if (!string.IsNullOrEmpty(TextResourceClass))
			{
				return (string)HttpContext.GetGlobalResourceObject(TextResourceClass, TextResourceId, Thread.CurrentThread.CurrentUICulture);
			}
			return TextString;
		}
	}

	private string TextResourceClass { get; set; }

	private string TextResourceId { get; set; }

	private string TextString { get; set; }

	public string Url { get; private set; }

	public LinkData(string id, string textResourceClass, string textResourceId, string url, int menuGroupId, int sequence)
	{
		LinkDataConstructor(id, textResourceClass, textResourceId, null, url, menuGroupId, sequence);
	}

	public LinkData(string id, string text, string url, int menuGroupId, int sequence)
	{
		LinkDataConstructor(id, null, null, text, url, menuGroupId, sequence);
	}

	private void LinkDataConstructor(string id, string textResourceClass, string textResourceId, string text, string url, int menuGroupId, int sequence)
	{
		Id = id;
		TextResourceClass = textResourceClass;
		TextResourceId = textResourceId;
		TextString = text;
		Url = url;
		MenuGroupId = menuGroupId;
		Sequence = sequence;
		SortKey = (long)menuGroupId * 2147483647L + sequence;
	}

	public SerializableLinkData ToSerializableLinkData(SPWeb web)
	{
		string text = Url;
		try
		{
			if (!string.IsNullOrEmpty(text) && !SPUtility.StsStartsWith(text, "/") && !SPUtility.StsStartsWith(text, "http:") && !SPUtility.StsStartsWith(text, "https:"))
			{
				text = web.GetServerRelativeUrlFromUrl(Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19523593u, ULSCat.msoulscat_WSS_General, ex, "ToSerializableLinkData failed for LinkData with Id: {0} and URL: {1}", Id, Url);
			return null;
		}
		return new SerializableLinkData(Id, Text, text);
	}

	public SerializableLinkData ToSerializableLinkData(string webAbsoluteUrl)
	{
		return new SerializableLinkData(Id, Text, SPUrlUtility.CombineUrl(webAbsoluteUrl, Url));
	}
}
