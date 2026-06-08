using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Annotation))]
[KnownType(typeof(Dashboard))]
[KnownType(typeof(DataSource))]
[KnownType(typeof(Filter))]
[KnownType(typeof(Indicator))]
[KnownType(typeof(Kpi))]
[KnownType(typeof(Scorecard))]
[Serializable]
[XmlInclude(typeof(Annotation))]
[XmlInclude(typeof(Dashboard))]
[XmlInclude(typeof(DataSource))]
[XmlInclude(typeof(Filter))]
[XmlInclude(typeof(Indicator))]
[XmlInclude(typeof(Kpi))]
[XmlInclude(typeof(Scorecard))]
public class BpmMessage
{
	private string name;

	private RepositoryLocation loc;

	private string type;

	private BpmMessageAction action;

	private string login;

	private object element;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[XmlElement]
	public RepositoryLocation Location
	{
		get
		{
			return loc;
		}
		set
		{
			loc = value;
		}
	}

	[XmlAttribute]
	public string Type
	{
		get
		{
			return type;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", Helper.GetString("TypeCanNotBeNull", Helper.GetCurrentUICulture()));
			}
			type = value;
		}
	}

	[XmlAttribute]
	public BpmMessageAction Action
	{
		get
		{
			return action;
		}
		set
		{
			action = value;
		}
	}

	[XmlAttribute]
	public string Login
	{
		get
		{
			return login;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", Helper.GetString("LoginCanNotBeNull", Helper.GetCurrentUICulture()));
			}
			login = value;
		}
	}

	[XmlElement]
	public object Element
	{
		get
		{
			return element;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value", Helper.GetString("ElementCanNotBeNull", Helper.GetCurrentUICulture()));
			}
			element = value;
		}
	}

	public BpmMessage()
	{
	}

	public BpmMessage(string name, RepositoryLocation loc, string type, BpmMessageAction action, string login, object element)
	{
		this.name = name;
		this.loc = loc;
		if (type == null)
		{
			throw new ArgumentNullException("type", Helper.GetString("NullArgumentType", Helper.GetCurrentUICulture()));
		}
		this.type = type;
		this.action = action;
		if (login == null)
		{
			throw new ArgumentNullException("login", Helper.GetString("NullArgumentLogin", Helper.GetCurrentUICulture()));
		}
		this.login = login;
		this.element = element;
	}

	public virtual void Validate()
	{
	}
}
