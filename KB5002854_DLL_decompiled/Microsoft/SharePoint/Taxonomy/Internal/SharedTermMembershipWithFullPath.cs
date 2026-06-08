using System;
using System.Xml;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedTermMembershipWithFullPath : SharedTermMembership
{
	private static readonly char[] PathDelimiter = new char[2] { ';', '|' };

	private Guid termSetGuid;

	private string termSetAllNames;

	private Guid parentTermGuid;

	private TermSetType termSetType;

	private string pathWithLabels;

	internal string TermSetAllNames => termSetAllNames;

	internal Guid TermSetGuid => termSetGuid;

	internal Guid ParentTermGuid => parentTermGuid;

	private string PathWithLabels => pathWithLabels;

	internal int EstimatedExtraSize
	{
		get
		{
			int num = 0;
			checked
			{
				num += SharedItemWrapper.EstimateSize(termSetGuid);
				num += SharedItemWrapper.EstimateSize(termSetAllNames);
				num += SharedItemWrapper.EstimateSize(parentTermGuid);
				return num + SharedItemWrapper.EstimateSize(pathWithLabels);
			}
		}
	}

	internal SharedTermMembershipWithFullPath(IDataReader reader)
		: base(reader)
	{
		if (!reader.IsNull("a40"))
		{
			pathWithLabels = TrimPath(reader.GetString("a40"));
		}
		if (!reader.IsNull("a43"))
		{
			parentTermGuid = reader.GetGuid("a43");
		}
		termSetAllNames = reader.GetString("a42");
		termSetGuid = reader.GetGuid("a41");
		termSetType = (TermSetType)reader.GetInt("a15");
	}

	internal override void Serialize<T>(XmlWriter writer, SharedItemManager itemManager, SerializationContext<T> context, int clientLcid)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteStartElement("TM");
		writer.WriteAttributeString("a24", XmlConvert.ToString(TermSetGuid));
		writer.WriteAttributeString("a12", SharedTermSet.GetName(TermSetAllNames, clientLcid, itemManager.TermStore.DefaultLanguage));
		writer.WriteAttributeString("a15", XmlConvert.ToString((int)termSetType));
		writer.WriteAttributeString("a25", XmlConvert.ToString(ParentTermGuid));
		writer.WriteAttributeString("a40", PathWithLabels);
		writer.WriteAttributeString("a17", XmlConvert.ToString(base.IsAvailableForTagging));
		writer.WriteEndElement();
	}

	private static string TrimPath(string fullPath)
	{
		if (string.IsNullOrEmpty(fullPath))
		{
			return fullPath;
		}
		int num = fullPath.LastIndexOfAny(PathDelimiter);
		if (num != -1)
		{
			return fullPath.Substring(0, num);
		}
		return string.Empty;
	}
}
