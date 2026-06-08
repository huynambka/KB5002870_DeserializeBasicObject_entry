using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002308 RID: 8968
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRibbonPostBackCommand : SPRibbonCommand
	{
		// Token: 0x06016037 RID: 90167 RVA: 0x0086B006 File Offset: 0x00869206
		public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler)
			: this(commandId, eventHandler, null, null, null, null)
		{
		}

		// Token: 0x06016038 RID: 90168 RVA: 0x0086B014 File Offset: 0x00869214
		public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string enabledStatement)
			: this(commandId, eventHandler, null, null, null, enabledStatement)
		{
		}

		// Token: 0x06016039 RID: 90169 RVA: 0x0086B022 File Offset: 0x00869222
		public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, object[] eventArgs)
			: this(commandId, eventHandler, null, eventArgs, null, null)
		{
		}

		// Token: 0x0601603A RID: 90170 RVA: 0x0086B030 File Offset: 0x00869230
		public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, object[] eventArgs, string enabledStatement)
			: this(commandId, eventHandler, null, null, null, enabledStatement)
		{
		}

		// Token: 0x0601603B RID: 90171 RVA: 0x0086B03F File Offset: 0x0086923F
		public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string eventId, object[] eventArgs)
			: this(commandId, eventHandler, eventId, eventArgs, null, null)
		{
		}

		// Token: 0x0601603C RID: 90172 RVA: 0x0086B04E File Offset: 0x0086924E
		public SPRibbonPostBackCommand(string commandId, IPostBackEventHandler eventHandler, string eventId, object[] eventArgs, string enabledStatement)
			: this(commandId, eventHandler, eventId, eventArgs, null, enabledStatement)
		{
		}

		// Token: 0x0601603D RID: 90173 RVA: 0x0086B060 File Offset: 0x00869260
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
			Control control = eventHandler as Control;
			if (control == null)
			{
				throw new ArgumentException("Invalid type", "eventHandler");
			}
			string text = SPRibbonPostBackCommand.SerializePostBackEvent(new SPRibbonPostBackEvent(eventId, eventArgs), knownTypes);
			base.HandlerStatement = control.Page.ClientScript.GetPostBackEventReference(control, text);
		}

		// Token: 0x0601603E RID: 90174 RVA: 0x0086B0D4 File Offset: 0x008692D4
		private static string SerializePostBackEvent(SPRibbonPostBackEvent arguments, IEnumerable<Type> knownTypes)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPRibbonPostBackEvent), knownTypes);
			string @string;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, arguments);
				@string = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			}
			return @string;
		}

		// Token: 0x0601603F RID: 90175 RVA: 0x0086B144 File Offset: 0x00869344
		public static SPRibbonPostBackEvent DeserializePostBackEvent(string postBackEventArgument)
		{
			return SPRibbonPostBackCommand.DeserializePostBackEvent(postBackEventArgument, null);
		}

		// Token: 0x06016040 RID: 90176 RVA: 0x0086B150 File Offset: 0x00869350
		public static SPRibbonPostBackEvent DeserializePostBackEvent(string postBackEventArgument, IEnumerable<Type> knownTypes)
		{
			if (string.IsNullOrEmpty(postBackEventArgument))
			{
				return null;
			}
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPRibbonPostBackEvent), knownTypes);
			byte[] bytes = Encoding.UTF8.GetBytes(postBackEventArgument);
			SPRibbonPostBackEvent spribbonPostBackEvent;
			using (MemoryStream memoryStream = new MemoryStream(bytes))
			{
				spribbonPostBackEvent = dataContractJsonSerializer.ReadObject(memoryStream) as SPRibbonPostBackEvent;
			}
			return spribbonPostBackEvent;
		}
	}
}
