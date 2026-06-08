using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientWebPartRenderer : IClientWebPartRenderer
{
	private delegate bool TryParseHandler<T>(string value, out T result);

	internal const string InstanceIdPropertyName = "instanceid";

	internal const string WidthPropertyName = "width";

	internal const string HeightPropertyName = "height";

	internal const string EditModePropertyName = "editmode";

	internal const string AutofitPropertyName = "autofit";

	private static readonly Guid InstanceIdAsSpecialPropertyKillSwitch = new Guid("da18bf62-31b7-4906-b75d-cc9d10a74e6b");

	private static readonly ISet<string> SpecialPropertyNames = new HashSet<string> { "instanceid", "width", "height", "editmode", "autofit" };

	private bool isAutofit;

	public string Render(ClientWebPart clientWebPart, Dictionary<string, string> properties)
	{
		if (properties.Count > 0)
		{
			ValidateAndAddProperties(clientWebPart, properties);
		}
		StringWriter stringWriter = new StringWriter();
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		clientWebPart.StandaloneRender(writer);
		return stringWriter.ToString();
	}

	private void ValidateAndAddProperties(ClientWebPart clientWebPart, Dictionary<string, string> properties)
	{
		Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata> propertiesMetadata = clientWebPart.ClientWebPartElement.PropertiesMetadata;
		ClientWebPartPropertyCollection properties2 = clientWebPart.Properties;
		foreach (KeyValuePair<string, string> property in properties)
		{
			if (IsSpecialProperty(property.Key))
			{
				HandleSpecialProperty(clientWebPart, property.Key, property.Value);
			}
			else if (IsPropertyValid(property, propertiesMetadata))
			{
				properties2.Add(new ClientWebPartProperty(clientWebPart, property.Key, property.Value));
			}
		}
	}

	private static bool IsSpecialProperty(string name)
	{
		return SpecialPropertyNames.Contains(name.ToLower());
	}

	private void HandleSpecialProperty(ClientWebPart clientWebPart, string name, string value)
	{
		switch (name.ToLower())
		{
		case "instanceid":
			if (SPKillSwitch.IsActivated(InstanceIdAsSpecialPropertyKillSwitch, "12/18/2017", "Parse instanceId as special property"))
			{
				break;
			}
			ParseAndSetProperty(value, delegate(string strin, out string strout)
			{
				if (!Guid.TryParse(strin, out var result))
				{
					strout = "";
					ULS.SendTraceTag(34420484u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartRenderer.HandleSpecialProperty] Web part instance ID '{0}' is not a valid Guid.", strin);
				}
				else
				{
					strout = Utility.StorageKeyToID(result);
				}
				return true;
			}, delegate(string instanceId)
			{
				clientWebPart.ID = instanceId;
			});
			break;
		case "width":
			ParseAndSetProperty(value, int.TryParse, delegate(int width)
			{
				if (!isAutofit)
				{
					clientWebPart.Width = width;
				}
			});
			break;
		case "height":
			ParseAndSetProperty(value, int.TryParse, delegate(int height)
			{
				clientWebPart.Height = height;
			});
			break;
		case "editmode":
			ParseAndSetProperty(value, delegate(string str1, out string str2)
			{
				str2 = str1;
				return true;
			}, delegate(string isEditModeString)
			{
				clientWebPart.OverrideEditMode(isEditModeString.Equals("1"));
			});
			break;
		case "autofit":
			ParseAndSetProperty(value, bool.TryParse, delegate(bool isAutofit)
			{
				if (isAutofit)
				{
					clientWebPart.Width = Unit.Percentage(100.0);
					this.isAutofit = true;
				}
			});
			break;
		default:
			ULS.SendTraceTag(19752841u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartRenderer.HandleSpecialProperty] Property with name '{0}' couldn't be handled.", name);
			throw new ArgumentException($"'{name}' is not a special property", "name");
		}
	}

	private static void ParseAndSetProperty<T>(string value, TryParseHandler<T> parser, Action<T> propertySetter)
	{
		if (parser(value, out var result))
		{
			propertySetter(result);
			return;
		}
		ULS.SendTraceTag(19752842u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "[SPClientWebPartRenderer.ParseAndSetProperty] Couldn't parse value '{0}' to type '{1}'.", value, typeof(T).ToString());
		throw new Exception();
	}

	private static bool IsPropertyValid(KeyValuePair<string, string> property, Dictionary<string, SPClientWebPartElement.ClientWebPartPropertyMetadata> propertiesMetadata)
	{
		if (!propertiesMetadata.TryGetValue(property.Key, out var value))
		{
			ULS.SendTraceTag(19752843u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartRenderer.IsPropertyValid] Property with name '{0}' doesn't exist.", property.Key);
			return false;
		}
		if (!value.TestIfPropertyValueValid(property.Value))
		{
			ULS.SendTraceTag(19752844u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "[SPClientWebPartRenderer.IsPropertyValid] Property with name '{0}' and value '{1}' is not valid.", property.Key, property.Value);
			return false;
		}
		return true;
	}
}
