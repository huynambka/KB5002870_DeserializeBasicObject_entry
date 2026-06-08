using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AnnotationComment : Comment
{
	private string title;

	[XmlAttribute]
	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			if (value == null || value.Trim().Length == 0)
			{
				throw new ArgumentException(string.Format(Helper.GetCurrentUICulture(), Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
				{
					"Title",
					GetType()
				}));
			}
			title = value;
		}
	}

	public AnnotationComment()
	{
	}

	public AnnotationComment(string title, string createdBy, DateTime createdDate, string annotationComment)
		: base(createdBy, createdDate, annotationComment)
	{
		Title = title;
	}

	public override void Validate()
	{
		base.Validate();
		if (Title == null || Title.Trim().Length == 0 || Title.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
			{
				"Title",
				GetType()
			}));
		}
	}
}
