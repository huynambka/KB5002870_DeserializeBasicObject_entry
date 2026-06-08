using System;
using System.Text;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class HyperlinkInfo : IItemInfo
{
	public string Name { get; set; }

	public string Description { get; set; }

	public string Target { get; set; }

	public string PageName { get; set; }

	public string ShapeName { get; set; }

	public string Zoom { get; set; }

	public bool IsDefault { get; set; }

	public int Index { get; set; }

	public string SortKey { get; set; }

	private HyperlinkInfo()
	{
	}

	public static HyperlinkInfo FromHyperlink(Hyperlink hyperlink, int index, Shape shape)
	{
		if (hyperlink.Invisible)
		{
			return null;
		}
		string address = hyperlink.Address;
		if (string.IsNullOrEmpty(address))
		{
			return FromInternalHyperlink(hyperlink, index, shape);
		}
		return FromExternalHyperlink(hyperlink, index, shape, address);
	}

	private static HyperlinkInfo FromInternalHyperlink(Hyperlink hyperlink, int index, Shape shape)
	{
		string subAddress = hyperlink.SubAddress;
		if (string.IsNullOrEmpty(subAddress))
		{
			return null;
		}
		int num = subAddress.LastIndexOf('/');
		HyperlinkInfo hyperlinkInfo;
		if (num >= 0)
		{
			string pageName = subAddress.Substring(0, num);
			if (!ValidateHyperlinkPage(pageName, shape.OwnerDocument))
			{
				return null;
			}
			hyperlinkInfo = new HyperlinkInfo();
			hyperlinkInfo.PageName = pageName;
			hyperlinkInfo.ShapeName = subAddress.Substring(checked(num + 1));
		}
		else
		{
			string pageName2 = subAddress;
			if (!ValidateHyperlinkPage(pageName2, shape.OwnerDocument))
			{
				return null;
			}
			hyperlinkInfo = new HyperlinkInfo();
			hyperlinkInfo.PageName = pageName2;
		}
		hyperlinkInfo.Name = hyperlink.Name;
		hyperlinkInfo.Description = RemoveSingleAmpersand(hyperlink.Description);
		hyperlinkInfo.Zoom = ParseHyperlinkZoom(hyperlink.ExtraInfo);
		hyperlinkInfo.IsDefault = hyperlink.IsDefault;
		hyperlinkInfo.Index = index;
		hyperlinkInfo.SortKey = hyperlink.SortKey;
		return hyperlinkInfo;
	}

	private static HyperlinkInfo FromExternalHyperlink(Hyperlink hyperlink, int index, Shape shape, string address)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (address.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append("http://");
		}
		stringBuilder.Append(address);
		string subAddress = hyperlink.SubAddress;
		if (!string.IsNullOrEmpty(subAddress))
		{
			stringBuilder.Append('#');
			stringBuilder.Append(subAddress);
		}
		string extraInfo = hyperlink.ExtraInfo;
		if (!string.IsNullOrEmpty(extraInfo))
		{
			stringBuilder.Append('?');
			stringBuilder.Append(extraInfo);
		}
		string target = stringBuilder.ToString();
		if (!ValidateHyperlinkTarget(target, shape, out var fullUri))
		{
			return null;
		}
		HyperlinkInfo hyperlinkInfo = new HyperlinkInfo();
		hyperlinkInfo.Name = hyperlink.Name;
		hyperlinkInfo.Description = RemoveSingleAmpersand(hyperlink.Description);
		hyperlinkInfo.Target = fullUri;
		hyperlinkInfo.IsDefault = hyperlink.IsDefault;
		hyperlinkInfo.Index = index;
		hyperlinkInfo.SortKey = hyperlink.SortKey;
		return hyperlinkInfo;
	}

	private static string ParseHyperlinkZoom(string extraInfo)
	{
		if (string.IsNullOrEmpty(extraInfo))
		{
			return null;
		}
		int num = extraInfo.IndexOf("zoom=", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		checked
		{
			num += "zoom=".Length;
			int num2 = extraInfo.IndexOf(' ', num);
			if (num2 < 0)
			{
				num2 = extraInfo.Length;
			}
			int num3 = num2 - num;
			if (num3 == 0)
			{
				return null;
			}
			string text = extraInfo.Substring(num, num3);
			if (!int.TryParse(text, out var _))
			{
				return null;
			}
			return text;
		}
	}

	private static bool ValidateHyperlinkPage(string pageName, Document document)
	{
		NameLookupTable<Page> nameTable = document.Pages.NameTable;
		if (nameTable != null)
		{
			foreach (Page value in nameTable.Items.Values)
			{
				if (string.Compare(pageName, value.DisplayName, StringComparison.OrdinalIgnoreCase) == 0 && value.Shapes != null)
				{
					return value.IsRenderable;
				}
			}
		}
		return false;
	}

	private static bool ValidateHyperlinkTarget(string target, Shape shape, out string fullUri)
	{
		fullUri = string.Empty;
		if (!Uri.TryCreate(target, UriKind.RelativeOrAbsolute, out var result))
		{
			return false;
		}
		if (!result.IsAbsoluteUri)
		{
			string url = shape.OwnerDocument.Info.Url;
			if (!Uri.TryCreate(new Uri(url), target, out var result2))
			{
				return false;
			}
			fullUri = result2.AbsoluteUri;
			return true;
		}
		if (result.Scheme.Equals(Uri.UriSchemeFile, StringComparison.Ordinal) && (result.HostNameType == UriHostNameType.Basic || result.HostNameType == UriHostNameType.Unknown))
		{
			return false;
		}
		fullUri = result.AbsoluteUri;
		return true;
	}

	private static string RemoveSingleAmpersand(string description)
	{
		if (string.IsNullOrEmpty(description))
		{
			return description;
		}
		return description.Replace("&", string.Empty);
	}
}
