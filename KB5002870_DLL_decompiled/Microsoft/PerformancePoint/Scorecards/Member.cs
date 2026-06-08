using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Member : ICloneable, IDiffable, IComparable<Member>
{
	private string caption = string.Empty;

	private string uniqueName = string.Empty;

	private string hierarchyPath = string.Empty;

	private string levelName = string.Empty;

	private string dimensionName = string.Empty;

	private int levelDepth;

	private long childCount;

	private bool isAllLevel;

	private string dimensionUniqueName = string.Empty;

	private MemberType memberType;

	private MemberOperation memberOperation;

	private string memberOperationDisplayName = string.Empty;

	[XmlIgnore]
	public string DisplayName
	{
		get
		{
			if (MemberOperation != null)
			{
				if (!string.IsNullOrEmpty(memberOperationDisplayName))
				{
					return memberOperationDisplayName;
				}
				return memberOperation.GetDisplayName(Caption);
			}
			if (MemberType.Default == MemberType)
			{
				return string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("DefaultMemberTemplate"), new object[1] { Caption });
			}
			return Caption;
		}
	}

	[XmlAttribute]
	public string Caption
	{
		get
		{
			return caption;
		}
		set
		{
			caption = value;
		}
	}

	[XmlAttribute]
	public string UniqueName
	{
		get
		{
			return uniqueName;
		}
		set
		{
			uniqueName = value;
		}
	}

	[XmlAttribute]
	public string HierarchyPath
	{
		get
		{
			return hierarchyPath;
		}
		set
		{
			hierarchyPath = value;
		}
	}

	[XmlAttribute]
	public string LevelName
	{
		get
		{
			return levelName;
		}
		set
		{
			levelName = value;
		}
	}

	[XmlAttribute]
	public string DimensionName
	{
		get
		{
			return dimensionName;
		}
		set
		{
			dimensionName = value;
		}
	}

	[XmlAttribute]
	public int LevelDepth
	{
		get
		{
			return levelDepth;
		}
		set
		{
			levelDepth = value;
		}
	}

	[XmlAttribute]
	public long ChildCount
	{
		get
		{
			return childCount;
		}
		set
		{
			childCount = value;
		}
	}

	[XmlAttribute]
	public bool IsChildCountReal { get; set; }

	[XmlAttribute]
	public bool IsAllLevel
	{
		get
		{
			return isAllLevel;
		}
		set
		{
			isAllLevel = value;
		}
	}

	[XmlAttribute]
	public string DimensionUniqueName
	{
		get
		{
			return dimensionUniqueName;
		}
		set
		{
			dimensionUniqueName = value;
		}
	}

	[XmlIgnore]
	public string Dimension
	{
		get
		{
			if (!string.IsNullOrEmpty(dimensionName))
			{
				return dimensionName;
			}
			string result = null;
			int num = uniqueName.IndexOf("[", StringComparison.Ordinal);
			int num2 = uniqueName.IndexOf("]", StringComparison.Ordinal);
			if (num >= 0 && num2 > num)
			{
				result = uniqueName.Substring(num + 1, num2 - num - 1);
			}
			return result;
		}
	}

	[XmlAttribute]
	public MemberType MemberType
	{
		get
		{
			return memberType;
		}
		set
		{
			memberType = value;
		}
	}

	[XmlElement]
	public MemberOperation MemberOperation
	{
		get
		{
			return memberOperation;
		}
		set
		{
			if (value != null)
			{
				memberOperation = value;
				memberOperationDisplayName = memberOperation.GetDisplayName(Caption);
			}
		}
	}

	public Member()
	{
	}

	public Member(string uniqueName)
	{
		UniqueName = uniqueName;
	}

	public string CreateKey()
	{
		string text = UniqueName + MemberType;
		if (MemberType.Operation == MemberType && MemberOperation != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.Unicode);
			xmlTextWriter.Formatting = System.Xml.Formatting.Indented;
			xmlTextWriter.Indentation = 0;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(MemberOperation));
			xmlSerializer.Serialize(xmlTextWriter, memberOperation);
			xmlTextWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			using StreamReader streamReader = new StreamReader(memoryStream);
			text += streamReader.ReadToEnd();
		}
		return Helper.CreateHashKey(text);
	}

	protected virtual void CopyFrom(Member element)
	{
		caption = element.caption;
		uniqueName = element.uniqueName;
		levelName = element.levelName;
		dimensionName = element.dimensionName;
		levelDepth = element.levelDepth;
		isAllLevel = element.isAllLevel;
		dimensionUniqueName = element.dimensionUniqueName;
		memberType = element.memberType;
		hierarchyPath = element.hierarchyPath;
		if (element.memberOperation != null)
		{
			memberOperation = (MemberOperation)element.memberOperation.Clone();
		}
		else
		{
			memberOperation = null;
		}
	}

	public virtual object Clone()
	{
		Member member = new Member();
		member.CopyFrom(this);
		return member;
	}

	public override string ToString()
	{
		return DisplayName;
	}

	public virtual void SerializeToXml(XmlTextWriter writer)
	{
		if (writer != null && UniqueName != null)
		{
			writer.WriteStartElement("msf");
			writer.WriteAttributeString("UniqueName", null, UniqueName);
			writer.WriteAttributeString("Caption", null, Caption);
			writer.WriteAttributeString("DimensionName", null, DimensionName);
			writer.WriteAttributeString("DimensionUniqueName", null, DimensionUniqueName);
			writer.WriteAttributeString("MemberType", null, memberType.ToString());
			writer.WriteAttributeString("LevelName", null, LevelName);
			writer.WriteAttributeString("HierarchyPath", null, HierarchyPath);
			if (MemberType.Operation == memberType && memberOperation != null)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(MemberOperation));
				xmlSerializer.Serialize(writer, memberOperation);
			}
			writer.WriteEndElement();
		}
	}

	public virtual void Validate()
	{
		if (DisplayName != null && DisplayName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidMember"), new object[2] { "DisplayName", DisplayName }), ErrorCode.InvalidMember);
		}
		if (UniqueName != null && UniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidMember"), new object[2] { "UniqueName", UniqueName }), ErrorCode.InvalidMember);
		}
		if (LevelName != null && LevelName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidMember"), new object[2] { "LevelName", LevelName }), ErrorCode.InvalidMember);
		}
		if (DimensionName != null && DimensionName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidMember"), new object[2] { "DimensionName", DimensionName }), ErrorCode.InvalidMember);
		}
		if (DimensionUniqueName != null && DimensionUniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidMember"), new object[2] { "DimensionUniqueName", DimensionUniqueName }), ErrorCode.InvalidMember);
		}
		Helper.ValidateLongField(childCount, 0L, "ChildCount", GetType().ToString(), RepositoryLocation.Empty(), ClientResources.GetString("ErrorCode_InvalidMember"), ErrorCode.InvalidMember);
		Helper.ValidateIntField(levelDepth, 0, int.MinValue, int.MaxValue, "LevelDepth", GetType().ToString(), RepositoryLocation.Empty(), ClientResources.GetString("ErrorCode_InvalidMember"), ErrorCode.InvalidMember);
		if (MemberType.Operation == memberType && memberOperation == null)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidMember"), new object[2] { "MemberOperation", MemberOperation }), ErrorCode.InvalidMember);
		}
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Member member))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_DisplayName"), DisplayName, member.DisplayName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_UniqueName"), UniqueName, member.UniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_LevelName"), LevelName, member.LevelName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_DimensionName"), DimensionName, member.DimensionName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_LevelDepth"), LevelDepth, member.LevelDepth);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_ChildCount"), ChildCount, member.ChildCount);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_IsAllLevel"), IsAllLevel, member.IsAllLevel);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_DimensionUniqueName"), DimensionUniqueName, member.DimensionUniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_MemberType"), MemberType, member.MemberType);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_MemberOperation"), MemberOperation, member.MemberOperation);
		return diffCollection;
	}

	public int CompareTo(Member other)
	{
		if (other != null)
		{
			return string.Compare(DisplayName, other.DisplayName, StringComparison.CurrentCulture);
		}
		return 1;
	}
}
