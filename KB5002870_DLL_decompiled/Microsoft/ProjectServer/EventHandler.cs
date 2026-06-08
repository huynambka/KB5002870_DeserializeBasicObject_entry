using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "9AA291CC-596F-4B0C-B54A-3965D261835F", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(EventHandlerObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/EventHandlers('{handlerid}')")]
public class EventHandler : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EventHandlers('{handlerid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<Event> _event;

	internal EventHandlersDataSet EventHandlerData { get; set; }

	internal EventHandlersDataSet.EventHandlersRow EventHandlerRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => base.ClientId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal int EventId => EventHandlerRow.EventId;

	[ClientCallableProperty]
	public Event Event => _event.Value;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return EventHandlerRow.Name;
		}
		set
		{
			EventHandlerRow.Name = value;
		}
	}

	[ClientCallableProperty]
	public int Order
	{
		get
		{
			if (EventHandlerRow["Order"] != null)
			{
				return (int)EventHandlerRow["Order"];
			}
			return 0;
		}
		set
		{
			EventHandlerRow["Order"] = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!EventHandlerRow.IsDescriptionNull())
			{
				return EventHandlerRow.Description;
			}
			return null;
		}
		set
		{
			EventHandlerRow.Description = value;
		}
	}

	[ClientCallableProperty]
	public Uri EndpointUrl
	{
		get
		{
			if (!EventHandlerRow.IsEndpointUrlNull())
			{
				return new Uri(EventHandlerRow.EndpointUrl);
			}
			return null;
		}
		set
		{
			EventHandlerRow.EndpointUrl = value.ToString();
		}
	}

	[ClientCallableProperty]
	public string AssemblyName
	{
		get
		{
			if (!EventHandlerRow.IsAssemblyNameNull())
			{
				return EventHandlerRow.AssemblyName;
			}
			return null;
		}
		set
		{
			EventHandlerRow.AssemblyName = value;
		}
	}

	[ClientCallableProperty]
	public string ClassName
	{
		get
		{
			if (!EventHandlerRow.IsClassNameNull())
			{
				return EventHandlerRow.ClassName;
			}
			return null;
		}
		set
		{
			EventHandlerRow.ClassName = value;
		}
	}

	internal EventHandler()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/EventHandlers", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_event = new Lazy<Event>(() => EventCollection.Instance.GetByInt(EventHandlerRow.EventId));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify event handlers.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		EventHandlerCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify event handlers.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (EventHandlerCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
