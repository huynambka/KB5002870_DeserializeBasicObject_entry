using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

[Serializable]
[XmlRoot("ConverterLog", Namespace = "", IsNullable = false)]
internal sealed class ConverterLog : List<ConverterLogEntry>, ISolutionComponent, IBinarySerializable
{
	private bool _supressNewEntries;

	internal bool SupressNewEntries
	{
		get
		{
			return _supressNewEntries;
		}
		set
		{
			_supressNewEntries = value;
		}
	}

	internal ConverterLog()
	{
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal void FilterForWebUI()
	{
		List<ConverterLogEntry> list = new List<ConverterLogEntry>();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ConverterLogEntry current = enumerator.Current;
				if (!current.MessageInfo.ShowInWebUI)
				{
					list.Add(current);
				}
			}
		}
		foreach (ConverterLogEntry item in list)
		{
			Remove(item);
		}
	}

	internal List<ConverterLogEntry> GetEntriesByRenderGroupForWebUI(ConverterLogRenderGroup group)
	{
		List<ConverterLogEntry> list = new List<ConverterLogEntry>();
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ConverterLogEntry current = enumerator.Current;
			if (current.MatchesGroup(group))
			{
				list.Add(current);
			}
		}
		return list;
	}

	internal bool Failed()
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ConverterLogEntry current = enumerator.Current;
				if (current.MatchesGroup(ConverterLogRenderGroup.Error))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void Add(ConverterLogId messageId, ConverterLogLocation location, params object[] resourceParameters)
	{
		ConverterLogEntry.ConverterMessageInfo messageInfo = ConverterLogEntry.GetMessageInfo(messageId);
		ConverterLogAction action = messageInfo.Action;
		if (SupressNewEntries && action != ConverterLogAction.FatalError)
		{
			return;
		}
		Add(new ConverterLogEntry(messageInfo, resourceParameters, location));
		if ((action == ConverterLogAction.FatalError || action == ConverterLogAction.FatalErrorNoThrow) && ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			string text = ((!messageInfo.UsesRichClientFormating) ? InfoPathResourceManager.GetString(messageInfo.DetailedMessage) : InfoPathResourceManager.GetString(messageInfo.DetailedMessage, InfoPathResourceManager.Conversion.ConvertToManaged));
			if (text == null)
			{
				text = string.Empty;
			}
			ULS.SendTraceTag(1831876723u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Deployment failed conversion, or design checker found fatal errors: {0}", (resourceParameters == null) ? text : string.Format(CultureInfo.InvariantCulture, text, resourceParameters));
		}
		if (action == ConverterLogAction.FatalError)
		{
			ThrowConverterException();
		}
	}

	internal void ThrowConverterException()
	{
		throw new ConverterException(this);
	}
}
