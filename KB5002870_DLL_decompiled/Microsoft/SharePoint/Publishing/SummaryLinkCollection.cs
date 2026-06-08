using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SummaryLinkCollection : List<SummaryLink>
{
	internal enum relativePlacement
	{
		before,
		after
	}

	public int GroupCount
	{
		get
		{
			int num = 0;
			checked
			{
				for (int i = 0; i < base.Count; i++)
				{
					if (base[i].IsGroupHeader)
					{
						num++;
					}
				}
				return num;
			}
		}
	}

	public SummaryLink this[string id]
	{
		get
		{
			SummaryLink summaryLink = null;
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SummaryLink current = enumerator.Current;
					CommonUtilities.ConfirmNotNull(current, "this[x]");
					if (current.Order.ToString(CultureInfo.InvariantCulture) == id)
					{
						summaryLink = current;
						break;
					}
				}
			}
			if (summaryLink == null)
			{
				throw new IndexOutOfRangeException();
			}
			return summaryLink;
		}
	}

	public SummaryLink Add(string title)
	{
		SummaryLink summaryLink = new SummaryLink(title);
		Add(summaryLink);
		return summaryLink;
	}

	public void Deserialize(XmlReader reader, int deserializedSchemaVersion)
	{
		CommonUtilities.ConfirmNotNull(reader, "reader");
		reader.ReadToDescendant("div");
		SummaryLink summaryLink = null;
		do
		{
			if (reader.IsStartElement() && reader.LocalName == "div" && reader.GetAttribute("title") == "_link")
			{
				summaryLink = new SummaryLink(reader, deserializedSchemaVersion);
				Add(summaryLink);
			}
		}
		while (reader.ReadToNextSibling("div"));
	}

	public void Serialize(XmlWriter writer)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteStartElement("div");
		writer.WriteAttributeString("title", "_links");
		int count = base.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			base[i].Serialize(writer);
		}
		writer.WriteEndElement();
	}

	internal List<SummaryLink> removeRangeFromGroup(string groupName)
	{
		List<SummaryLink> result = new List<SummaryLink>();
		int num = -1;
		int num2 = 0;
		checked
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].IsGroupHeader && string.Compare(base[i].Title, groupName, StringComparison.Ordinal) == 0)
				{
					num = i;
					num2 = 1;
					break;
				}
			}
			if (num >= 0)
			{
				for (int j = num + 1; j < base.Count; j++)
				{
					if (string.Compare(base[j].Group, groupName, StringComparison.Ordinal) == 0)
					{
						num2++;
					}
				}
				result = GetRange(num, num2);
				RemoveRange(num, num2);
			}
			return result;
		}
	}

	internal void insertRangeAdjacentToGroup(List<SummaryLink> links, string groupName, relativePlacement placement)
	{
		checked
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].IsGroupHeader && string.Compare(base[i].Title, groupName, StringComparison.Ordinal) == 0)
				{
					if (placement == relativePlacement.before)
					{
						InsertRange(i, links);
						break;
					}
					int num = groupMemberCount(groupName);
					InsertRange(i + num, links);
					break;
				}
			}
		}
	}

	private int groupMemberCount(string groupName)
	{
		int num = 0;
		checked
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].IsGroupHeader && string.Compare(base[i].Title, groupName, StringComparison.Ordinal) == 0)
				{
					num++;
				}
				if (!base[i].IsGroupHeader && num > 0 && string.Compare(base[i].Group, groupName, StringComparison.Ordinal) == 0)
				{
					num++;
				}
			}
			return num;
		}
	}
}
