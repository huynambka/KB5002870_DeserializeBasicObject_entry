using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Comment : ICloneable
{
	private Guid guid;

	private string createdBy;

	private DateTime createdDate = DateTime.MinValue;

	private string comment;

	[XmlAttribute]
	public Guid Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	[XmlAttribute]
	public string CreatedBy
	{
		get
		{
			return createdBy;
		}
		set
		{
			createdBy = value;
		}
	}

	[XmlAttribute]
	public DateTime CreatedDate
	{
		get
		{
			return createdDate;
		}
		set
		{
			createdDate = value;
		}
	}

	[XmlAttribute]
	public string Message
	{
		get
		{
			return comment;
		}
		set
		{
			comment = value;
		}
	}

	public Comment()
	{
		guid = Guid.NewGuid();
	}

	public Comment(string createdBy, DateTime createdDate, string comment)
		: this()
	{
		this.createdBy = createdBy;
		this.createdDate = createdDate;
		this.comment = comment;
	}

	public override string ToString()
	{
		return createdDate.ToString() + " " + CreatedBy + " " + Message;
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public virtual int CompareTo(object obj, out int location)
	{
		if (obj is Comment)
		{
			int num = DateTime.Compare(CreatedDate, ((Comment)obj).CreatedDate);
			if (num == 0)
			{
				int num2 = string.Compare(CreatedBy, ((Comment)obj).CreatedBy, StringComparison.Ordinal);
				if (num2 == 0)
				{
					location = 2;
					return string.Compare(Message, ((Comment)obj).Message, StringComparison.Ordinal);
				}
				location = 1;
				return num2;
			}
			location = 0;
			return num;
		}
		throw new ArgumentException(Helper.GetString("ObjMustBeCommentType", Helper.GetCurrentUICulture()), "obj");
	}

	public virtual void Validate()
	{
		if (CreatedBy != null && CreatedBy.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidComment", Helper.GetCurrentUICulture()), new object[2]
			{
				"CreatedBy",
				GetType()
			}), ErrorCode.InvalidComment);
		}
		if (Message != null && Message.Length > Constants.LongTextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidComment", Helper.GetCurrentUICulture()), new object[2]
			{
				"Message",
				GetType()
			}), ErrorCode.InvalidComment);
		}
	}
}
