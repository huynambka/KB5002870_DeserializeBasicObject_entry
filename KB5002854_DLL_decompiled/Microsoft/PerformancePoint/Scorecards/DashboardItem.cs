using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DashboardItem : DashboardElement
{
	private ParameterMappingCollection inboundParameters = new ParameterMappingCollection();

	private RepositoryLocation underlyingElementLocation = new RepositoryLocation();

	[NonSerialized]
	private Type underlyingElementType;

	private bool autoSizeHeight;

	private bool autoSizeWidth;

	private string cachedUnderlyingElementTypeName;

	[XmlArray]
	public ParameterMappingCollection InboundParameters => inboundParameters;

	[XmlElement]
	public RepositoryLocation UnderlyingElementLocation
	{
		get
		{
			return underlyingElementLocation;
		}
		set
		{
			underlyingElementLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlIgnore]
	public Type UnderlyingElementType
	{
		get
		{
			return underlyingElementType;
		}
		set
		{
			underlyingElementType = value;
		}
	}

	[XmlAttribute]
	public string UnderlyingElementTypeName
	{
		get
		{
			if (Assembly.GetExecutingAssembly().Equals(UnderlyingElementType.Assembly))
			{
				return UnderlyingElementType.FullName;
			}
			return UnderlyingElementType.AssemblyQualifiedName;
		}
		set
		{
			UnderlyingElementType = GetTypeWithPartialNameFallback(value);
		}
	}

	[XmlAttribute]
	public bool AutoSizeWidth
	{
		get
		{
			return autoSizeWidth;
		}
		set
		{
			autoSizeWidth = value;
		}
	}

	[XmlAttribute]
	public bool AutoSizeHeight
	{
		get
		{
			return autoSizeHeight;
		}
		set
		{
			autoSizeHeight = value;
		}
	}

	public bool AllowResetView
	{
		get
		{
			if (!(UnderlyingElementType == typeof(Filter)))
			{
				return true;
			}
			return false;
		}
	}

	public bool AllowOpenNewWindow
	{
		get
		{
			if (!(UnderlyingElementType == typeof(Filter)))
			{
				return true;
			}
			return false;
		}
	}

	public bool AllowExportToExcel
	{
		get
		{
			if (!(UnderlyingElementType == typeof(Filter)))
			{
				return true;
			}
			return false;
		}
	}

	public bool AllowExportToPowerPoint
	{
		get
		{
			if (!(UnderlyingElementType == typeof(Filter)))
			{
				return true;
			}
			return false;
		}
	}

	public override object Clone()
	{
		DashboardItem dashboardItem = new DashboardItem();
		dashboardItem.CopyFrom(this);
		return dashboardItem;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is DashboardItem dashboardItem)
		{
			inboundParameters = (ParameterMappingCollection)dashboardItem.InboundParameters.Clone();
			UnderlyingElementLocation = dashboardItem.UnderlyingElementLocation;
			UnderlyingElementType = dashboardItem.UnderlyingElementType;
			AutoSizeWidth = dashboardItem.AutoSizeWidth;
			AutoSizeHeight = dashboardItem.AutoSizeHeight;
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DashboardItem dashboardItem))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		diffCollection.AddRange(InboundParameters.Diff(dashboardItem.InboundParameters));
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardItem_UnderlyingElementLocation", Helper.GetCurrentUICulture()), UnderlyingElementLocation, dashboardItem.UnderlyingElementLocation);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardItem_UnderlyingElementType", Helper.GetCurrentUICulture()), UnderlyingElementType, dashboardItem.UnderlyingElementType);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardItem_AutoSizeHeight", Helper.GetCurrentUICulture()), AutoSizeHeight, dashboardItem.AutoSizeHeight);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardItem_AutoSizeWidth", Helper.GetCurrentUICulture()), AutoSizeWidth, dashboardItem.AutoSizeWidth);
		return diffCollection;
	}

	private Type GetTypeWithPartialNameFallback(string value)
	{
		Type type = null;
		try
		{
			type = Type.GetType(value);
		}
		catch
		{
		}
		if (type == null && value != null)
		{
			string[] array = value.Split(new char[1] { ',' }, 3);
			if (array.Length > 1)
			{
				type = Type.GetType(array[0] + ", " + array[1]);
			}
			if (type == null)
			{
				type = Type.GetType(array[0]);
			}
		}
		return type;
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext c)
	{
		cachedUnderlyingElementTypeName = UnderlyingElementTypeName;
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext c)
	{
		underlyingElementType = GetTypeWithPartialNameFallback(cachedUnderlyingElementTypeName);
	}
}
