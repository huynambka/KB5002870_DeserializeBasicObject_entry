using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRibbonPostBackCommand : SPRibbonCommand
{
	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler)
		: this(commandId, eventHandler, null, null, null, null)
	{
	}

	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string enabledStatement)
		: this(commandId, eventHandler, null, null, null, enabledStatement)
	{
	}

	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, object[] eventArgs)
		: this(commandId, eventHandler, null, eventArgs, null, null)
	{
	}

	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, object[] eventArgs, string enabledStatement)
		: this(commandId, eventHandler, null, null, null, enabledStatement)
	{
	}

	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string eventId, object[] eventArgs)
		: this(commandId, eventHandler, eventId, eventArgs, null, null)
	{
	}

	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string eventId, object[] eventArgs, string enabledStatement)
		: this(commandId, eventHandler, eventId, eventArgs, null, enabledStatement)
	{
	}

	public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string eventId, object[] eventArgs, Type[] knownTypes, string enabledStatement)
		: base(commandId, null, enabledStatement)
	{
		if (eventHandler == null)
		{
			throw new ArgumentNullException("eventHandler");
		}
		if (string.IsNullOrEmpty(eventId))
		{
			eventId = commandId;
		}
		if (!(eventHandler is Control control))
		{
			throw new ArgumentException("Invalid type", "eventHandler");
		}
		string argument = SerializePostBackEvent(new SPRibbonPostBackEvent(eventId, eventArgs), knownTypes);
		base.HandlerStatement = control.Page.ClientScript.GetPostBackEventReference(control, argument);
	}

	private static string SerializePostBackEvent(SPRibbonPostBackEvent arguments, IEnumerable<Type> knownTypes)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPRibbonPostBackEvent), knownTypes);
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, arguments);
		return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}

	public static SPRibbonPostBackEvent DeserializePostBackEvent(string postBackEventArgument)
	{
		return DeserializePostBackEvent(postBackEventArgument, null);
	}

	public static SPRibbonPostBackEvent DeserializePostBackEvent(string postBackEventArgument, IEnumerable<Type> knownTypes)
	{
		if (string.IsNullOrEmpty(postBackEventArgument))
		{
			return null;
		}
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPRibbonPostBackEvent), knownTypes);
		byte[] bytes = Encoding.UTF8.GetBytes(postBackEventArgument);
		using MemoryStream stream = new MemoryStream(bytes);
		return dataContractJsonSerializer.ReadObject(stream) as SPRibbonPostBackEvent;
	}
}
