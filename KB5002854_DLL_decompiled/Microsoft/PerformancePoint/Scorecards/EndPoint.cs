using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class EndPoint : ICloneable, IDiffable, IValidate
{
	private string uniqueName;

	private string displayName;

	private bool acceptMultipleFilterLinks;

	private EndPointCategory category;

	[XmlAttribute]
	public EndPointCategory Category
	{
		get
		{
			return category;
		}
		set
		{
			category = value;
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
	public string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
		}
	}

	[XmlAttribute]
	public bool AcceptsMultipleFilterLinks
	{
		get
		{
			return acceptMultipleFilterLinks;
		}
		set
		{
			acceptMultipleFilterLinks = value;
		}
	}

	public EndPoint()
	{
		acceptMultipleFilterLinks = true;
	}

	public EndPoint(string uniqueName, string displayName)
	{
		this.uniqueName = uniqueName;
		this.displayName = displayName;
		acceptMultipleFilterLinks = false;
	}

	public EndPoint(EndPoint endPoint)
	{
		if (endPoint == null)
		{
			throw new ArgumentNullException("endPoint");
		}
		uniqueName = endPoint.uniqueName;
		displayName = endPoint.displayName;
		acceptMultipleFilterLinks = endPoint.acceptMultipleFilterLinks;
		category = endPoint.category;
	}

	public EndPoint(string uniqueName, string displayName, bool acceptsMultipleFilterLinks)
	{
		this.uniqueName = uniqueName;
		this.displayName = displayName;
		acceptMultipleFilterLinks = acceptsMultipleFilterLinks;
	}

	public virtual object Clone()
	{
		EndPoint endPoint = new EndPoint();
		endPoint.CopyFrom(this);
		return endPoint;
	}

	public virtual void CopyFrom(EndPoint clone)
	{
		if (clone == null)
		{
			throw new ArgumentNullException("clone");
		}
		uniqueName = clone.uniqueName;
		displayName = clone.displayName;
		acceptMultipleFilterLinks = clone.acceptMultipleFilterLinks;
		category = clone.category;
	}

	public virtual int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 0;
		}
		if (obj is EndPoint)
		{
			return string.Compare(UniqueName, ((EndPoint)obj).UniqueName, StringComparison.Ordinal);
		}
		throw new ArgumentException(Helper.GetString("ObjMustBeEndPointType", Helper.GetCurrentUICulture()), "obj");
	}

	public virtual void Validate()
	{
		if (UniqueName == null || UniqueName.Trim().Length == 0 || UniqueName.Length > Constants.TextLength)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidEndPoint", Helper.GetCurrentUICulture()), new object[2]
			{
				"UniqueName",
				GetType()
			});
			throw new BpmException(msg, ErrorCode.InvalidEndPoint);
		}
		if (DisplayName == null || DisplayName.Trim().Length == 0 || DisplayName.Length > Constants.TextLength)
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidEndPoint", Helper.GetCurrentUICulture()), new object[2]
			{
				"DisplayName",
				GetType()
			});
			throw new BpmException(msg2, ErrorCode.InvalidEndPoint);
		}
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is EndPoint endPoint))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("EndPoint_UniqueName", Helper.GetCurrentUICulture()), UniqueName, endPoint.UniqueName);
		Helper.CheckDiff(diffCollection, Helper.GetString("EndPoint_DisplayName", Helper.GetCurrentUICulture()), DisplayName, endPoint.DisplayName);
		Helper.CheckDiff(diffCollection, Helper.GetString("EndPoint_AcceptsMultipleFilterLinks", Helper.GetCurrentUICulture()), AcceptsMultipleFilterLinks, endPoint.AcceptsMultipleFilterLinks);
		return diffCollection;
	}

	public override string ToString()
	{
		return displayName;
	}
}
